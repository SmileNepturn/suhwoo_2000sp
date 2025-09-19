using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace SwComponent
{
    public class ExMeasurePanel : Panel
    {
        /// <summary>
        /// 전체 포인트 리스트
        /// </summary>
        private List<MeaPoint> _points = new List<MeaPoint>();
        public List<MeaPoint> Points => _points;
        /// <summary>
        /// 기준 포인트
        /// </summary>
        private MeaPoint _refPt;
        public MeaPoint RefPoint => _refPt;
        /// <summary>
        /// 선택된 포인트 리스트
        /// </summary>
        private List<MeaPoint> _selectedPoints = new List<MeaPoint>();
        public List<MeaPoint> SelectedPoints => _selectedPoints;
        /// <summary>
        /// 마우스 오버시 높이값 표시 툴팁
        /// </summary>
        private readonly ToolTip _tip = new ToolTip();
        private int _hoverIndex = -1;

        /// <summary>
        /// 자재의 넓이 [mm]
        /// </summary>
        private double _width;
        /// <summary>
        /// 자재의 높이 [mm]
        /// </summary>
        private double _height;

        // === 드래그 선택 관련 ===
        /// <summary>
        /// 드레그 여부
        /// </summary>
        private bool _isDragSelecting = false;
        /// <summary>
        /// 드레그 시작 포인트
        /// </summary>
        private Point _dragStart;
        /// <summary>
        /// 드레그 종료 포인트
        /// </summary>
        private Point _dragCurrent;
        /// <summary>
        /// 드레그 영역 계산
        /// </summary>
        private Rectangle _DragRect
        {
            get
            {
                return new Rectangle(
                    Math.Min(_dragStart.X, _dragCurrent.X),
                    Math.Min(_dragStart.Y, _dragCurrent.Y),
                    Math.Abs(_dragStart.X - _dragCurrent.X),
                    Math.Abs(_dragStart.Y - _dragCurrent.Y));
            }
        }
        /// <summary>
        /// 포인트 조작에 대한 종류
        /// </summary>
        private enum SelectionOp { REPLACE, ORIGIN, TOGGLE }

        // 필드
        private readonly SolidBrush _brush = new SolidBrush(Color.Red);
        private readonly SolidBrush _selFirstBrush = new SolidBrush(Color.Lime);
        private readonly SolidBrush _selOtherBrush = new SolidBrush(Color.Blue);

        private Image _bgImage;

        // ==== 표시 옵션 ====
        /// <summary>
        /// 라벨 표시여부 
        /// </summary>
        [Browsable(true)] public bool ExShowLabels { get; set; } = true;
        /// <summary>
        /// 라벨 표시시 포멧
        /// </summary>
        [Browsable(true)] public string ExLabelFormat { get; set; } = "{0:0.###}";
        /// <summary>
        /// 라벨 표시 위치 옵셋
        /// </summary>
        [Browsable(true)] public int ExLabelOffsetX { get; set; } = 8;
        /// <summary>
        /// 라벨 표시 위치 옵셋
        /// </summary>
        [Browsable(true)] public int ExLabelOffsetY { get; set; } = -8;
        [Browsable(true)] public bool ExAntiAlias { get; set; } = true;
        /// <summary>
        /// 뷰어 전용 여부 true시 포인트 추가 및 조정 안됨
        /// </summary>
        [Browsable(true)] public bool ExReadOnly { get; set; } = false;

        public event EventHandler<int> PointSelected; // index

        public ExMeasurePanel()
        {
            DoubleBuffered = true;         // 깜빡임 방지
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            BackColor = Color.White;
            //Cursor = Cursors.Cross;

            MouseMove += OnMouseMove;
            MouseLeave += (s, e) => { _tip.Hide(this); _hoverIndex = -1; };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _tip?.Dispose();
                // 캐싱한 SolidBrush만 Dispose (시스템 브러시는 X)
                _brush?.Dispose();
                _selFirstBrush?.Dispose();
                _selOtherBrush?.Dispose();
                _bgImage?.Dispose();
            }
            base.Dispose(disposing);
        }

        /// <summary>
        /// 파일 경로로 배경 이미지를 로드(기존 이미지 참조 해제).
        /// </summary>
        public void SetBackgroundImageFromFile(string path)
        {
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
                return;

            try
            {
                // 새 이미지 미리 준비(예외 발생 시 기존 이미지 유지)
                Bitmap next = ImageHelper.LoadImageNoLock(path);
                // 기존 해제
                if (_bgImage != null)
                {
                    _bgImage.Dispose();
                    _bgImage = null;
                }

                _bgImage = next;
                Invalidate();
            }
            catch (Exception ex)
            {
                // 기존 이미지는 유지
            }
        }

        public void ClearPoints()
        {
            _points.Clear();
            _selectedPoints.Clear();
            Invalidate();
        }

        /// <summary>
        /// X 기준으로 정렬
        /// </summary>
        public void AlignX()
        {
            if (_selectedPoints.Count < 2 || _refPt == null) { return; }

            // 기준 Y값: 첫번째 선택값
            int targetY = _refPt.Pt.Y;

            foreach (var pt in _selectedPoints)
            {
                pt.Pt = new Point(pt.Pt.X, targetY);
                pt.Offset = _ScreenOffsetToMachine(pt.Pt); // Offset 재계산
                pt.IsSelected = false;
            }
            // 선택 포인트 초기화
            _selectedPoints.Clear();

            this.Invalidate();
        }

        /// <summary>
        /// Y 기준으로 정렬
        /// </summary>
        public void AlignY()
        {
            if (_selectedPoints.Count < 2 || _refPt == null) { return; }

            // 기준 X값: 첫번째 선택값
            int targetX = _refPt.Pt.X;

            foreach (var pt in _selectedPoints)
            {
                pt.Pt = new Point(targetX, pt.Pt.Y);
                pt.Offset = _ScreenOffsetToMachine(pt.Pt); // Offset 재계산
                pt.IsSelected = false;
            }
            // 선택 포인트 초기화
            _selectedPoints.Clear();

            this.Invalidate();
        }

        public void Get(IDictionary<double, List<MeaPoint>> list)
        {
            _SortPoints();
            list.Clear();

            double posY = 99999;
            foreach (var pt in _points)
            {
                var temp = pt.Clone();
                temp.Offset = _ScreenOffsetToMachine(pt.Pt);

                if (posY != temp.Offset.Y)
                {
                    posY = temp.Offset.Y;
                    list[posY] = new List<MeaPoint>();
                }
                temp.IsSelected = false;
                list[posY].Add(temp.Clone());
            }
        }

        public void Set(double width, double height, SortedDictionary<double, List<MeaPoint>> list)
        {
            _width = width;
            _height = height;

            _points.Clear();
            _selectedPoints.Clear();

            foreach (var item in list)
            {
                foreach (var data in item.Value)
                {
                    _points.Add(data.Clone());
                }
            }

            _SortPoints();
            Invalidate();
        }

        private int _FindNearestIndex(Point screenPt, int thresholdPixel = 10)
        {
            int best = -1; double bestD2 = double.MaxValue;
            for (int i = 0; i < _points.Count; i++)
            {
                double dx = _points[i].Pt.X - screenPt.X;
                double dy = _points[i].Pt.Y - screenPt.Y;
                double d2 = dx * dx + dy * dy;
                if (d2 < bestD2) { bestD2 = d2; best = i; }
            }
            return (best >= 0 && Math.Sqrt(bestD2) <= thresholdPixel) ? best : -1;
        }

        /// <summary>
        /// 화면 좌표에서 패널 센터 기준 거리 → 머신 XY 거리로 변환
        /// </summary>
        private PointF _ScreenOffsetToMachine(Point screenPoint)
        {
            // 패널 중심 좌표 (화면 기준)
            float centerX = this.Width / 2f;
            float centerY = this.Height / 2f;

            // 화면 픽셀에서 센터 기준 offset
            float offsetX = screenPoint.X - centerX;
            float offsetY = screenPoint.Y - centerY;

            // 화면 → 머신 스케일
            double scaleX = _width / this.Width;
            double scaleY = _height / this.Height;

            // 픽셀 offset → 머신 단위 offset
            double machineOffsetX = -(offsetX * scaleX);
            double machineOffsetY = offsetY * scaleY;

            // X값(테이블 포지션)은 반대이므로 - 를 곱해야함
            return new PointF((float)machineOffsetX, (float)machineOffsetY);
        }

        /// <summary>
        /// 측정 리스트 정렬 Y 축 오름차순 정렬 X축 내림차순 정렬
        /// </summary>
        private void _SortPoints()
        {
            _points = _points
                      .OrderBy(p => p.Pt.Y)             // Y축 오름차순 정렬
                      .ThenByDescending(p => p.Pt.X)    // X축 내림차순 정렬
                      .ToList();
        }

        private void _DrawLabel(Graphics g, string text, float x, float y, Font font, Color color)
        {
            var size = g.MeasureString(text, font);
            var rect = new RectangleF(x, y - size.Height, size.Width, size.Height);

            using (var bg = new SolidBrush(color)) 
            using (var border = new Pen(Color.Gainsboro))
            using (var txt = new SolidBrush((color == Color.Orange || color == Color.LightGreen) ? Color.Black : Color.White))
            {
                // padding
                rect.Inflate(4, 2);
                g.FillRectangle(bg, rect);
                g.DrawRectangle(border, rect.X, rect.Y, rect.Width, rect.Height);
                g.DrawString(text, font, txt, rect.X + 3, rect.Y + 1);
            }
        }

        private Rectangle _GetDestRectForImage(Size imgSz)
        {
            int cw = this.ClientSize.Width;
            int ch = this.ClientSize.Height;
            if (cw <= 0 || ch <= 0 || imgSz.Width <= 0 || imgSz.Height <= 0)
                return Rectangle.Empty;

            // 비율 유지하며 패널 안에 최대
            double rw = (double)cw / imgSz.Width;
            double rh = (double)ch / imgSz.Height;
            double r = Math.Min(rw, rh);

            int w = (int)Math.Round(imgSz.Width * r);
            int h = (int)Math.Round(imgSz.Height * r);
            int x = (cw - w) / 2;
            int y = (ch - h) / 2;
            return new Rectangle(x, y, w, h);
        }

        /// <summary>
        /// 클릭 동작에 대한 처리
        /// </summary>
        /// <param name="location"></param>
        private void _HandleClickSelectionOrCreate(Point location)
        {
            int index = _FindNearestIndex(location, 10);
            if (index >= 0)
            {
                var target = _points[index];

                // Ctrl: 오리진 선택, Shift: 토글, 기본: 단일선택으로 교체
                if ((ModifierKeys & Keys.Control) == Keys.Control)
                {
                    if (target.IsSelected)
                    {
                        _refPt = target;
                    }
                }
                else if ((ModifierKeys & Keys.Shift) == Keys.Shift)
                {
                    target.IsSelected = !target.IsSelected;
                    if (target.IsSelected)
                    {
                        if (!_selectedPoints.Contains(target)) _selectedPoints.Add(target);
                    }
                    else
                    {
                        _selectedPoints.Remove(target);
                    }
                }
                else
                {
                    // 교체
                    foreach (var p in _points) p.IsSelected = false;
                    _selectedPoints.Clear();

                    _refPt = null;
                    target.IsSelected = true;
                    _selectedPoints.Add(target);
                }

                PointSelected?.Invoke(this, index);
                //_RaiseSelectionChanged();
            }
            else if ((ModifierKeys & Keys.Control) != Keys.Control &&
                     (ModifierKeys & Keys.Shift) != Keys.Shift)
            {
                // Ctrl이나 Shift가 안눌린상태에서
                // 근처 포인트 없으면 새 포인트 생성
                var p = new MeaPoint
                {
                    ID = Guid.NewGuid().ToString(),
                    Pt = location,
                    Offset = _ScreenOffsetToMachine(location),
                    IsSelected = false
                };
                _points.Add(p);
                _SortPoints();
            }
        }

        /// <summary>
        /// 드레그로 선택된 영역의 처리
        /// </summary>
        /// <param name="rect"></param>
        /// <param name="op"></param>
        private void _ApplySelectionForRect(Rectangle rect, SelectionOp op)
        {
            // 교체 모드면 먼저 초기화
            if (op == SelectionOp.REPLACE)
            {
                foreach (var p in _points) p.IsSelected = false;
                _selectedPoints.Clear();
                _refPt = null;
            }

            foreach (var p in _points)
            {
                if (rect.Contains(p.Pt))
                {
                    switch (op)
                    {
                        case SelectionOp.ORIGIN:
                            break;
                        case SelectionOp.TOGGLE:
                            p.IsSelected = !p.IsSelected;
                            if (p.IsSelected)
                            {
                                if (!_selectedPoints.Contains(p)) _selectedPoints.Add(p);
                            }
                            else
                            {
                                _selectedPoints.Remove(p);
                            }
                            break;
                        case SelectionOp.REPLACE:
                            p.IsSelected = true;
                            if (!_selectedPoints.Contains(p)) _selectedPoints.Add(p);
                            break;
                    }
                }
            }

            //_RaiseSelectionChanged();
        }

        // === 마우스 처리 ===
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (ExReadOnly) return;

            if (e.Button == MouseButtons.Left)
            {
                _isDragSelecting = true;
                _dragStart = _dragCurrent = e.Location;
                Capture = true; // 드래그 캡처
            }
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragSelecting)
            {
                _dragCurrent = e.Location;
                // 드래그 중에는 툴팁 숨김
                _tip.Hide(this);
                _hoverIndex = -1;
                Invalidate();
                return;
            }

            // 호버 툴팁
            int idx = _FindNearestIndex(e.Location, 10);
            if (idx != _hoverIndex && idx >= 0)
            {
                _hoverIndex = idx;
                var p = _points[idx];
                _tip.Show(
                    $"X={p.Pt.X:0}, Y={p.Pt.Y:0}\n{string.Format(ExLabelFormat, p.Value)}",
                    this, e.Location.X + 12, e.Location.Y + 12, 1000);
            }
            else if (idx < 0)
            {
                _tip.Hide(this);
                _hoverIndex = -1;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (ExReadOnly) return;

            if (e.Button == MouseButtons.Left && _isDragSelecting)
            {
                Capture = false;
                var rect = _DragRect;
                _isDragSelecting = false;

                // 드래그 길이가 작으면 "클릭"으로 처리
                if (rect.Width < 4 && rect.Height < 4)
                {
                    _HandleClickSelectionOrCreate(e.Location);
                }
                else
                {
                    // 박스 선택
                    var op = SelectionOp.REPLACE;
                    if ((ModifierKeys & Keys.Shift) == Keys.Shift) op = SelectionOp.TOGGLE;
                    //else if ((ModifierKeys & Keys.Control) == Keys.Control) op = SelectionOp.Toggle;
                    _ApplySelectionForRect(rect, op);
                }

                Invalidate();
            }
            else if (e.Button == MouseButtons.Right)
            {
                int index = _FindNearestIndex(e.Location, 10);
                if (index >= 0)
                {
                    if (_points[index].Equals(_refPt))
                    {
                        _refPt = null;
                    }
                    _selectedPoints.Remove(_points[index]);
                    _points.RemoveAt(index);

                    Invalidate();
                }
            }
        }

        // === 그리기 ===
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (this.Width <= 0 || this.Height <= 0)
                return;

            var g = e.Graphics;

            // --- 배경 이미지 ---
            if (_bgImage != null)
            {
                // 이미지 확대 시 계단현상 줄이기
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.PixelOffsetMode = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;

                g.DrawImage(_bgImage, _GetDestRectForImage(_bgImage.Size));
            }

            if (ExAntiAlias)
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            }

            // 스냅샷
            MeaPoint[] snapshot = _points.ToArray();

            // 포인트 & 라벨
            using (var font = new Font("Segoe UI", 8f))
            {
                Color color = Color.FromArgb(220, 30, 30, 30);
                foreach (var pt in snapshot)
                {                    
                    bool isOrigin = _refPt != null && ReferenceEquals(pt, _refPt);
                    Brush brush = pt.IsSelected
                    ? (_selectedPoints.Count > 0 && isOrigin ? _selFirstBrush : _selOtherBrush)
                    : _brush;

                    float size = 8f;
                    float x = pt.Pt.X - size / 2f;
                    float y = pt.Pt.Y - size / 2f;
                    // 유효성 체크
                    if (float.IsNaN(x) || float.IsNaN(y) || float.IsInfinity(x) || float.IsInfinity(y))
                        continue;

                    g.FillEllipse(brush, x, y, size, size);
                    // 라벨
                    if (ExShowLabels)
                    {
                        _DrawLabel(g, string.Format(ExLabelFormat, pt.Value),
                                  pt.Pt.X + ExLabelOffsetX, pt.Pt.Y + ExLabelOffsetY, font, color);
                    }
                }

                if (ExShowLabels)
                {
                    // 0이 아닌 값만 필터링
                    var validPoints = snapshot.Where(p => p.Value != 0).ToList();
                    if (validPoints.Count > 0)
                    {
                        // 최소/최대 Value 찾기
                        double min = validPoints.Min(p => p.Value);
                        double max = validPoints.Max(p => p.Value);

                        // 해당 값을 가진 객체들 모두 추출
                        List<MeaPoint> minPoints = validPoints.Where(p => p.Value == min).ToList();
                        List<MeaPoint> maxPoints = validPoints.Where(p => p.Value == max).ToList();

                        // 최소값 드로잉
                        color = Color.Orange;
                        foreach (var pt in minPoints)
                        {
                            _DrawLabel(g, string.Format(ExLabelFormat, pt.Value),
                                         pt.Pt.X + ExLabelOffsetX, pt.Pt.Y + ExLabelOffsetY, font, color);
                        }

                        // 최대값 드로잉
                        color = Color.LightGreen;
                        foreach (var pt in maxPoints)
                        {
                            _DrawLabel(g, string.Format(ExLabelFormat, pt.Value),
                                         pt.Pt.X + ExLabelOffsetX, pt.Pt.Y + ExLabelOffsetY, font, color);
                        }
                    }
                }
            }

            // --- 드래그 선택 박스 ---
            if (_isDragSelecting)
            {
                var r = _DragRect;
                if (r.Width >= 1 && r.Height >= 1)
                {
                    using (var fill = new SolidBrush(Color.FromArgb(40, 0, 120, 215)))
                    using (var pen = new Pen(Color.FromArgb(200, 0, 120, 215), 1))
                    {
                        g.FillRectangle(fill, r);
                        g.DrawRectangle(pen, r);
                    }
                }
            }
        }
    }

    public class MeaPoint
    {
        /// <summary>
        /// 좌표의 아이디 GUID 고유값
        /// </summary>
        public string ID;
        /// <summary>
        /// UI상에서의 좌표 800x800기준
        /// </summary>
        public Point Pt;     // 패널 좌표 (픽셀)
        /// <summary>
        /// 실제사이즈 기준 센터에서의 거리 [mm]
        /// 사용시 센터 위치에서 해당 값을 조정해야함
        /// </summary>
        public PointF Offset;
        public double Value = 0;  // 측정값
        public bool IsSelected = false; // 선택 표시 여부

        public MeaPoint Clone()
        {
            return new MeaPoint
            {
                ID = this.ID,
                Pt = this.Pt,
                Offset = this.Offset,
                Value = this.Value,
                IsSelected = this.IsSelected
            };
        }
    }

    public static class MeaPointExtensions
    {
        public static SortedDictionary<double, List<MeaPoint>> DeepCopyLinq(
            this SortedDictionary<double, List<MeaPoint>> source)
        {
            return new SortedDictionary<double, List<MeaPoint>>(
                source.ToDictionary(
                    kv => kv.Key,
                    kv => kv.Value.Select(p => p.Clone()).ToList()
                )
            );
        }
    }

    static class ImageHelper
    {
        // 파일 잠금 없이 로드 (스트림을 닫고 Bitmap 복제)
        public static Bitmap LoadImageNoLock(string path)
        {
            using (var fs = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            using (var img = Image.FromStream(fs))
                return new Bitmap(img); // 메모리 복제본
        }
    }
}

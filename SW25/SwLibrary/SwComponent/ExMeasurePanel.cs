using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SwComponent
{
    public class ExMeasurePanel : Panel
    {
        private List<MeaPoint> _points = new List<MeaPoint>();
        public List<MeaPoint> Points => _points;
        private List<MeaPoint> _selectedPoints = new List<MeaPoint>();
        public List<MeaPoint> SelectedPoints => _selectedPoints;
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

        // 필드
        private readonly Brush _brush = Brushes.Red;
        private readonly Brush _selFirstBrush = Brushes.Lime;
        private readonly Brush _selOtherBrush = Brushes.Blue;

        // ==== 표시 옵션 ====
        [Browsable(true)] public bool ExShowLabels { get; set; } = true;
        [Browsable(true)] public string ExLabelFormat { get; set; } = "{0:0.###}";
        [Browsable(true)] public int ExLabelOffsetX { get; set; } = 8;
        [Browsable(true)] public int ExLabelOffsetY { get; set; } = -8;
        [Browsable(true)] public bool ExAntiAlias { get; set; } = true;
        [Browsable(true)] public bool ExReadOnly { get; set; } = false;

        public event EventHandler<int> PointSelected; // index

        public ExMeasurePanel()
        {
            DoubleBuffered = true;         // 깜빡임 방지
            SetStyle(ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer, true);

            BackColor = Color.White;
            Cursor = Cursors.Cross;

            MouseClick += OnMouseClick;
            MouseMove += OnMouseMove;
            MouseLeave += (s, e) => { _tip.Hide(this); _hoverIndex = -1; };
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // 캐싱한 SolidBrush만 Dispose (시스템 브러시는 X)
                _brush.Dispose();
                _selFirstBrush.Dispose();
                _selOtherBrush.Dispose();
                // 필요 시 캐싱 폰트가 있다면 여기서 Dispose
            }
            base.Dispose(disposing);
        }

        public void ClearPoints()
        {
            _points.Clear();
            _selectedPoints.Clear();
            Invalidate();
        }

        public void AlignX()
        {
            if (_selectedPoints.Count < 2)
            { return; }

            // 기준 Y값: 첫번째 선택값
            int targetY = _selectedPoints[0].Pt.Y;

            foreach (var pt in _selectedPoints)
            {
                pt.Pt = new Point(pt.Pt.X, targetY);
                pt.IsSelected = false;
            }
            // 선택 포인트 초기화
            _selectedPoints.Clear();

            this.Invalidate();
        }

        public void AlignY()
        {
            if (_selectedPoints.Count < 2)
            { return; }

            // 기준 X값: 첫번째 선택값
            int targetX = _selectedPoints[0].Pt.X;

            foreach (var pt in _selectedPoints)
            {
                pt.Pt = new Point(targetX, pt.Pt.Y);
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
                MeaPoint temp = new MeaPoint
                {
                    ID = pt.ID,
                    Pt = new Point(pt.Pt.X, pt.Pt.Y),
                };
                PointF tempPt = _ScreenOffsetToMachine(pt.Pt);
                temp.Offset = tempPt;

                if (posY != temp.Offset.Y)
                {
                    posY = temp.Offset.Y;
                    list[posY] = new List<MeaPoint>();
                }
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

        private void _DrawLabel(Graphics g, string text, float x, float y, Font font)
        {
            var size = g.MeasureString(text, font);
            var rect = new RectangleF(x, y - size.Height, size.Width, size.Height);

            using (var bg = new SolidBrush(Color.FromArgb(220, 30, 30, 30))) // 어두운 반투명 배경
            using (var border = new Pen(Color.Gainsboro))
            using (var txt = new SolidBrush(Color.White))
            {
                // padding
                rect.Inflate(4, 2);
                g.FillRectangle(bg, rect);
                g.DrawRectangle(border, rect.X, rect.Y, rect.Width, rect.Height);
                g.DrawString(text, font, txt, rect.X + 3, rect.Y + 1);
            }
        }

        // === 마우스 처리 ===
        private void OnMouseClick(object sender, MouseEventArgs e)
        {
            if (ExReadOnly) { return; }

            if (e.Button == MouseButtons.Left)
            {
                // 1) 좌클릭: 새 포인트 추가 / 근처 포인트 있으면 
                int index = _FindNearestIndex(e.Location, 10); // 10픽셀 이내
                if (index >= 0)
                {
                    var target = _points[index];
                    target.IsSelected = !target.IsSelected;

                    if (target.IsSelected)
                    { _selectedPoints.Add(target); }
                    else
                    { _selectedPoints.Remove(target); }
                    PointSelected?.Invoke(this, index);
                }
                else
                {
                    // 근처 포인트 없으면 추가
                    _points.Add(new MeaPoint
                    {
                        ID = Guid.NewGuid().ToString(),
                        Pt = e.Location,
                        Offset = _ScreenOffsetToMachine(e.Location),
                        IsSelected = false
                    });
                }
            }
            else if (e.Button == MouseButtons.Right)
            {
                if (!ExReadOnly)
                {
                    // 포인트 삭제
                    int index = _FindNearestIndex(e.Location, 10); // 10픽셀 이내

                    if (index >= 0)
                    {
                        _selectedPoints.Remove(_points[index]);
                        _points.RemoveAt(index);
                    }
                }
            }

            this.Invalidate();
        }

        private void OnMouseMove(object sender, MouseEventArgs e)
        {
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

        // === 그리기 ===
        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (this.Width <= 0 || this.Height <= 0)
                return;

            // 스냅샷
            MeaPoint[] snapshot;
            lock (_points) // 수정부에도 같은 lock 사용 권장
                snapshot = _points.ToArray();

            var g = e.Graphics;
            if (ExAntiAlias)
            {
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            }

            // (선택) 배경 그리드가 필요하면 여기서 DrawGrid(g) 호출

            // 포인트 & 라벨
            using (var font = new Font("Segoe UI", 9f))
            {
                foreach (var pt in snapshot)
                {
                    Brush brush = pt.IsSelected
                    ? (_selectedPoints.Count > 0 && ReferenceEquals(pt, _selectedPoints[0]) ? _selFirstBrush : _selOtherBrush)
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
                        _DrawLabel(g, string.Format(ExLabelFormat, pt.Value),
                                  pt.Pt.X + ExLabelOffsetX, pt.Pt.Y + ExLabelOffsetY, font);
                }
            }
        }
    }

    public enum EPointType
    {
        /// <summary>
        /// Before 만 측정
        /// </summary>
        BF,
        /// <summary>
        /// After 만 측정
        /// </summary>
        AF,
        /// <summary>
        /// Before/After 둘다 측정
        /// </summary>
        BFAF,
    }

    public class MeaPoint
    {
        /// <summary>
        /// 좌표의 아이디 Pt.X_Pt.Y로 작성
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
}

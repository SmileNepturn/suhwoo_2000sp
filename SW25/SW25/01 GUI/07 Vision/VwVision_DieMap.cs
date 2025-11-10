using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwVision_DieMap : UserControl, IViewControl
    {
        public enum DieStatus
        {
            Unknown,
            Good,
            Bad,
            Selected
        }

        // Die 레이아웃 데이터 클래스
        public class DieLayoutData
        {
            public int Index { get; set; }              // Die 인덱스 (0~9)
            public float PositionX { get; set; }        // 원점으로부터 X 거리 (mm)
            public float PositionY { get; set; }        // 원점으로부터 Y 거리 (mm)
            public float Width { get; set; }            // Die 가로 크기 (mm)
            public float Height { get; set; }           // Die 세로 크기 (mm)

            public DieLayoutData()
            {
                Index = 0;
                PositionX = 0f;
                PositionY = 0f;
                Width = 2.5f;
                Height = 2.5f;
            }

            public DieLayoutData(int index, float posX, float posY, float width, float height)
            {
                Index = index;
                PositionX = posX;
                PositionY = posY;
                Width = width;
                Height = height;
            }
        }

        // 그룹 인스턴스의 개별 설정 (각 복제마다 서로 다른 값 가능)
        public class GroupInstanceSettings
        {
            public float DistanceX { get; set; }        // X축 복사 간격 (mm) - 인스턴스별 개별 설정
            public float DistanceY { get; set; }        // Y축 복사 간격 (mm) - 인스턴스별 개별 설정
            public float OffsetX { get; set; }          // X축 추가 오프셋 (mm) - 인스턴스별 개별 설정
            public float OffsetY { get; set; }          // Y축 추가 오프셋 (mm) - 인스턴스별 개별 설정

            public GroupInstanceSettings()
            {
                DistanceX = 10f;
                DistanceY = 10f;
                OffsetX = 0f;
                OffsetY = 0f;
            }

            public GroupInstanceSettings(float distX, float distY, float offsetX, float offsetY)
            {
                DistanceX = distX;
                DistanceY = distY;
                OffsetX = offsetX;
                OffsetY = offsetY;
            }
        }

        // 그룹 정보를 담는 클래스 (재설계)
        public class DieGroup
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public Point Origin { get; set; }           // 그룹의 원점 (왼쪽 상단) - mm 단위

            // Color는 직렬화하기 복잡하므로 RGB 값으로 저장
            public int ColorR { get; set; }
            public int ColorG { get; set; }
            public int ColorB { get; set; }

            public Color Color
            {
                get { return Color.FromArgb(ColorR, ColorG, ColorB); }
                set
                {
                    ColorR = value.R;
                    ColorG = value.G;
                    ColorB = value.B;
                }
            }

            // Die 레이아웃 데이터 (새로운 구조)
            public int DieCount { get; set; }                          // 그룹 내 Die 개수 (1~10)
            public List<DieLayoutData> DieLayouts { get; set; }       // 각 Die 상세 정보

            // 그룹 복사 설정
            public int ReplicationRows { get; set; }                   // 세로 복사 개수
            public int ReplicationCols { get; set; }                   // 가로 복사 개수
            public float ReplicationDistanceX { get; set; }            // X축 복사 간격 (mm)
            public float ReplicationDistanceY { get; set; }            // Y축 복사 간격 (mm)

            // 그룹 위치 조정 (기본값, 레거시 지원)
            public float OffsetX { get; set; }                         // X축 추가 오프셋 (mm) - 전체 그룹 오프셋 (호환성)
            public float OffsetY { get; set; }                         // Y축 추가 오프셋 (mm) - 전체 그룹 오프셋 (호환성)

            // 각 인스턴스의 개별 설정 (Dist X/Y, Offset X/Y)
            public List<GroupInstanceSettings> InstanceSettings { get; set; }  // 각 복제 인스턴스의 개별 설정

            public DieGroup(int id, string name)
            {
                Id = id;
                Name = name;
                Origin = new Point(0, 0);
                Color = GetRandomGroupColor(id);
                DieCount = 1;
                DieLayouts = new List<DieLayoutData>();
                ReplicationRows = 1;
                ReplicationCols = 1;
                ReplicationDistanceX = 10f;
                ReplicationDistanceY = 10f;
                OffsetX = 0f;
                OffsetY = 0f;
                InstanceSettings = new List<GroupInstanceSettings>();

                // 기본 Die 1개 추가
                DieLayouts.Add(new DieLayoutData(0, 0, 0, 2.5f, 2.5f));

                // 기본 인스턴스 설정 초기화 (1x1 = 1개)
                InstanceSettings.Add(new GroupInstanceSettings(10f, 10f, 0f, 0f));
            }

            private static Color GetRandomGroupColor(int id)
            {
                Color[] colors = { Color.LightBlue, Color.LightGreen, Color.LightYellow,
                                  Color.LightCyan, Color.LightPink, Color.LightCoral,
                                  Color.LightSteelBlue, Color.Khaki, Color.Plum, Color.Wheat };
                return colors[id % colors.Length];
            }
        }

        // Die Map Recipe 데이터 모델
        public class DieMapRecipe
        {
            public string Name { get; set; }
            public DateTime CreatedDate { get; set; }
            public List<DieGroup> Groups { get; set; }
            public float BaseWidth { get; set; }        // 240mm
            public float BaseHeight { get; set; }       // 241mm

            public DieMapRecipe()
            {
                Name = "Untitled Recipe";
                CreatedDate = DateTime.Now;
                Groups = new List<DieGroup>();
                BaseWidth = 240f;   // 240mm
                BaseHeight = 241f;  // 241mm
            }
        }

        // ==================== 멤버 변수 ====================
        // Base 크기 (mm 단위)
        private float _baseWidthMM = 240f;    // 240mm
        private float _baseHeightMM = 241f;   // 241mm

        // 렌더링 관련 변수
        private int _baseWidthPixels = 300;   // Panel에서의 픽셀 크기 (동적으로 조정)
        private int _baseHeightPixels = 300;  // Panel에서의 픽셀 크기 (동적으로 조정)

        // 그룹 관련 변수
        private List<DieGroup> _dieGroups = new List<DieGroup>();
        private int _currentGroupId = 0;
        private int _selectedGroupId = -1;
        private DieMapRecipe _currentRecipe = new DieMapRecipe();

        // 선택 관련 변수
        private int _selectedGroupIndex = -1;
        private DieLayoutData _selectedDieLayout = null;

        // 렌더링 최적화 (리소스 캐싱)
        private Font _dieIndexFont = null;
        private Brush _baseBrush = null;
        private Pen _basePen = null;
        private Pen _diePen = null;

        // 확대/축소 (Zoom) 관련 변수
        private float _zoomLevel = 1.0f;           // 확대/축소 배율 (1.0 = 100%)
        private float _minZoom = 0.5f;             // 최소 축소율 (50%)
        private float _maxZoom = 5.0f;             // 최대 확대율 (500%)
        private float _zoomStep = 0.1f;            // 한 번에 증/감할 배율 (10%)

        // 팬닝 (Panning) 관련 변수
        private Point _panOffset = new Point(0, 0);        // Base 위치 오프셋 (픽셀)
        private Point _lastMousePos = new Point(0, 0);     // 마지막 마우스 위치
        private bool _isPanning = false;                    // 팬닝 진행 중 여부

        // 그룹 선택 하이라이트 관련 변수
        private Color _highlightColor = Color.Gold;         // 선택된 그룹의 Die 하이라이트 색상

        // ==================== 생성자 및 초기화 ====================
        public VwVision_DieMap()
        {
            InitializeComponent();
            InitializeDieMapSystem();
        }

        private void InitializeDieMapSystem()
        {
            // Base 크기 초기화 (mm 단위)
            _baseWidthMM = 240f;
            _baseHeightMM = 241f;

            // Base 픽셀 크기 초기화 (Panel 크기의 99%)
            _baseWidthPixels = (int)(panel_DieMap.Width * 0.99f);
            _baseHeightPixels = (int)(panel_DieMap.Height * 0.99f);

            // 비율 유지 (240mm x 241mm)
            float aspectRatio = _baseHeightMM / _baseWidthMM;
            int calculatedHeight = (int)(_baseWidthPixels * aspectRatio);
            if (calculatedHeight <= _baseHeightPixels)
            {
                _baseHeightPixels = calculatedHeight;
            }
            else
            {
                _baseWidthPixels = (int)(_baseHeightPixels / aspectRatio);
            }

            // 렌더링 리소스 캐싱 (성능 최적화)
            _dieIndexFont = new Font("Arial", 8, FontStyle.Bold);
            _baseBrush = new SolidBrush(Color.FromArgb(64, 64, 64));
            _basePen = new Pen(Color.DarkGray, 2);
            _diePen = new Pen(Color.White, 1);

            // 초기 그룹 1개 추가
            DieGroup initialGroup = new DieGroup(_currentGroupId, "Group1");
            _dieGroups.Add(initialGroup);
            _currentGroupId++;
            _selectedGroupIndex = 0;

            // UI 컨트롤 초기화
            nud_DieCount.Value = initialGroup.DieCount;
            nud_RepRows.Value = initialGroup.ReplicationRows;
            nud_RepCols.Value = initialGroup.ReplicationCols;

            // DataGridView 초기 로드
            UpdateDieLayoutGrid(initialGroup);

            // GroupSettings Grid 초기 로드
            UpdateGroupSettingsGrid();

            // 초기화 후 첫 번째 행 선택 (무한 재귀 방지)
            if (dgv_GroupSettings.Rows.Count > 0)
            {
                dgv_GroupSettings.ClearSelection();
                dgv_GroupSettings.Rows[0].Selected = true;
            }
        }

        // ==================== 렌더링 메서드 ====================
        private void Panel_DieMap_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Base 위치 및 크기 계산 (Zoom + Panning 레벨 적용)
            int baseCenterX = panel_DieMap.Width / 2;
            int baseCenterY = panel_DieMap.Height / 2;

            // 스케일 가져오기 (이미 Zoom 레벨이 포함됨)
            float scale = GetPixelScale();

            // Zoom이 적용된 Base 크기 계산 (mm → 픽셀)
            int zoomedBaseWidthPixels = (int)(_baseWidthMM * scale);
            int zoomedBaseHeightPixels = (int)(_baseHeightMM * scale);

            // Base 위치에 팬닝 오프셋 적용
            int baseStartX = baseCenterX - (zoomedBaseWidthPixels / 2) + _panOffset.X;
            int baseStartY = baseCenterY - (zoomedBaseHeightPixels / 2) + _panOffset.Y;

            // 1. Base 사각형 렌더링 (240×241mm, Zoom 적용)
            Rectangle baseRect = new Rectangle(baseStartX, baseStartY, zoomedBaseWidthPixels, zoomedBaseHeightPixels);
            g.FillRectangle(_baseBrush, baseRect);
            g.DrawRectangle(_basePen, baseRect);

            // 2. 각 Group의 Die 렌더링
            foreach (var group in _dieGroups)
            {
                if (group.DieLayouts == null || group.DieLayouts.Count == 0)
                    continue;

                // Replication을 적용하여 Die 렌더링
                for (int repRow = 0; repRow < group.ReplicationRows; repRow++)
                {
                    for (int repCol = 0; repCol < group.ReplicationCols; repCol++)
                    {
                        foreach (var layout in group.DieLayouts)
                        {
                            // Die 스크린 위치 계산
                            Point diePos = CalculateDieScreenPosition(baseStartX, baseStartY, group, layout, repRow, repCol);

                            // Die 픽셀 크기 계산 (scale은 위에서 이미 계산됨)
                            int diePixelWidth = (int)(layout.Width * scale);
                            int diePixelHeight = (int)(layout.Height * scale);

                            Rectangle dieRect = new Rectangle(diePos.X, diePos.Y, diePixelWidth, diePixelHeight);

                            // Base 범위 내에만 렌더링 (Clipping)
                            if (!baseRect.IntersectsWith(dieRect))
                                continue;

                            // 선택된 그룹인지 확인하여 색상 결정
                            Color dieColor = (group.Id == _selectedGroupId) ? _highlightColor : group.Color;

                            // Die 채우기 및 테두리 (캐싱된 펜 사용)
                            using (Brush dieBrush = new SolidBrush(dieColor))
                            {
                                g.FillRectangle(dieBrush, dieRect);
                                g.DrawRectangle(_diePen, dieRect);
                            }

                            // Index 텍스트 표시 (캐싱된 폰트 사용)
                            string dieText = layout.Index.ToString();
                            SizeF textSize = g.MeasureString(dieText, _dieIndexFont);
                            float textX = dieRect.X + (dieRect.Width - textSize.Width) / 2;
                            float textY = dieRect.Y + (dieRect.Height - textSize.Height) / 2;
                            g.DrawString(dieText, _dieIndexFont, Brushes.Black, textX, textY);
                        }
                    }
                }
            }
        }

        // ==================== 좌표 변환 메서드 ====================
        /// <summary>
        /// mm 단위 좌표를 픽셀 좌표로 변환 (각 인스턴스의 개별 Distance 및 Offset 포함)
        /// </summary>
        private Point CalculateDieScreenPosition(int baseStartX, int baseStartY, DieGroup group, DieLayoutData layout, int repRow, int repCol)
        {
            float scale = GetPixelScale();

            // Group Origin (mm) → Pixel
            int originPixelX = baseStartX + (int)(group.Origin.X * scale);
            int originPixelY = baseStartY + (int)(group.Origin.Y * scale);

            // Die Layout Position (mm) → Pixel
            int layoutPixelX = (int)(layout.PositionX * scale);
            int layoutPixelY = (int)(layout.PositionY * scale);

            // 현재 인스턴스의 개별 설정 가져오기
            int instanceIndex = repRow * group.ReplicationCols + repCol;
            GroupInstanceSettings instanceSettings = null;
            if (instanceIndex < group.InstanceSettings.Count)
            {
                instanceSettings = group.InstanceSettings[instanceIndex];
            }

            // Replication offset (mm) → Pixel (각 인스턴스의 개별 Distance 사용)
            float distanceX = (instanceSettings != null) ? instanceSettings.DistanceX : group.ReplicationDistanceX;
            float distanceY = (instanceSettings != null) ? instanceSettings.DistanceY : group.ReplicationDistanceY;
            int repPixelX = (int)(repCol * distanceX * scale);
            int repPixelY = (int)(repRow * distanceY * scale);

            // 인스턴스 Offset (mm) → Pixel (각 인스턴스의 개별 Offset 사용)
            float offsetX = (instanceSettings != null) ? instanceSettings.OffsetX : group.OffsetX;
            float offsetY = (instanceSettings != null) ? instanceSettings.OffsetY : group.OffsetY;
            int offsetPixelX = (int)(offsetX * scale);
            int offsetPixelY = (int)(offsetY * scale);

            // 최종 위치 (Origin + LayoutPosition + ReplicationOffset + InstanceOffset)
            int finalX = originPixelX + layoutPixelX + repPixelX + offsetPixelX;
            int finalY = originPixelY + layoutPixelY + repPixelY + offsetPixelY;

            return new Point(finalX, finalY);
        }

        /// <summary>
        /// 현재 Panel 크기에 따른 픽셀 스케일 계산
        /// (240mm = _baseWidthPixels) × _zoomLevel
        /// </summary>
        private float GetPixelScale()
        {
            return ((float)_baseWidthPixels / _baseWidthMM) * _zoomLevel;
        }

        // ==================== 이벤트 핸들러 ====================
        private void Panel_DieMap_MouseClick(object sender, MouseEventArgs e)
        {
            // TODO: Die 선택 로직 (Phase 3에서 구현)
        }

        private void Panel_DieMap_Resize(object sender, EventArgs e)
        {
            // Panel 크기 변경 시 Base 크기도 동적으로 조정
            _baseWidthPixels = (int)(panel_DieMap.Width * 0.99f);  // Panel 너비의 99% (거의 꽉참)
            _baseHeightPixels = (int)(panel_DieMap.Height * 0.99f); // Panel 높이의 99% (거의 꽉참)

            // 비율 유지 (240mm x 241mm)
            float aspectRatio = _baseHeightMM / _baseWidthMM;
            int calculatedHeight = (int)(_baseWidthPixels * aspectRatio);
            if (calculatedHeight <= _baseHeightPixels)
            {
                _baseHeightPixels = calculatedHeight;
            }
            else
            {
                _baseWidthPixels = (int)(_baseHeightPixels / aspectRatio);
            }

            panel_DieMap.Invalidate();
        }

        /// <summary>
        /// 마우스 스크롤 이벤트: 확대/축소 (Zoom) 기능 - 마우스 중심점 기반
        /// 마우스 휠을 올리면 확대, 내리면 축소
        /// 마우스 포인터 위치를 중심으로 확대/축소됨
        /// </summary>
        private void Panel_DieMap_MouseWheel(object sender, MouseEventArgs e)
        {
            // 이전 줌 레벨 저장
            float oldZoomLevel = _zoomLevel;

            // Scroll 방향에 따라 줌 레벨 조정
            if (e.Delta > 0)
            {
                // 위로 스크롤: 확대
                _zoomLevel = Math.Min(_zoomLevel + _zoomStep, _maxZoom);
            }
            else if (e.Delta < 0)
            {
                // 아래로 스크롤: 축소
                _zoomLevel = Math.Max(_zoomLevel - _zoomStep, _minZoom);
            }

            // 마우스 중심점 확대/축소 처리
            if (_zoomLevel != oldZoomLevel)
            {
                AdjustPanOffsetForMouseCenteredZoom(e.Location, oldZoomLevel);
            }

            // 줌 레벨 UI 업데이트 (Label이 있으면)
            if (lbl_ZoomLevel != null)
            {
                lbl_ZoomLevel.Text = $"Zoom: {(_zoomLevel * 100):F0}%";
            }

            // 화면 다시 그리기
            panel_DieMap.Invalidate();

            // 스크롤 이벤트 처리 완료
            ((HandledMouseEventArgs)e).Handled = true;
        }

        /// <summary>
        /// 마우스 중심점 확대/축소 시 팬닝 오프셋 조정
        /// 마우스가 항상 같은 위치에 있도록 유지함
        /// </summary>
        private void AdjustPanOffsetForMouseCenteredZoom(Point mousePos, float oldZoomLevel)
        {
            // Panel 중심 좌표
            int panelCenterX = panel_DieMap.Width / 2;
            int panelCenterY = panel_DieMap.Height / 2;

            // 현재 Base 크기 (Zoom 적용 전)
            float oldScale = ((float)_baseWidthPixels / _baseWidthMM) * oldZoomLevel;
            int oldZoomedBaseWidthPixels = (int)(_baseWidthMM * oldScale);
            int oldZoomedBaseHeightPixels = (int)(_baseHeightMM * oldScale);

            // 새 Base 크기 (Zoom 적용 후)
            float newScale = GetPixelScale();
            int newZoomedBaseWidthPixels = (int)(_baseWidthMM * newScale);
            int newZoomedBaseHeightPixels = (int)(_baseHeightMM * newScale);

            // 마우스 위치에서 Base 중심까지의 상대 거리 (이전 줌 레벨 기준)
            int oldBaseStartX = panelCenterX - (oldZoomedBaseWidthPixels / 2) + _panOffset.X;
            int oldBaseStartY = panelCenterY - (oldZoomedBaseHeightPixels / 2) + _panOffset.Y;

            // 마우스의 상대 위치 (Base 중심으로부터의 거리)
            int mouseRelX = mousePos.X - panelCenterX;
            int mouseRelY = mousePos.Y - panelCenterY;

            // 새 줌 레벨에서 Base가 Panel 중심에 있을 때의 마우스 좌표
            int newBaseStartX = panelCenterX - (newZoomedBaseWidthPixels / 2);
            int newBaseStartY = panelCenterY - (newZoomedBaseHeightPixels / 2);

            // 스케일 변환 비율
            float scaleRatio = newScale / oldScale;

            // 조정된 팬 오프셋 계산
            // 마우스 포인트가 같은 화면 위치에 있도록 유지하기 위해
            _panOffset.X = (int)((_panOffset.X + mouseRelX) * scaleRatio - mouseRelX);
            _panOffset.Y = (int)((_panOffset.Y + mouseRelY) * scaleRatio - mouseRelY);
        }

        /// <summary>
        /// Zoom 리셋 버튼 클릭 이벤트
        /// </summary>
        private void Btn_ZoomReset_Click(object sender, EventArgs e)
        {
            // Zoom 레벨을 100%로 리셋
            _zoomLevel = 1.0f;

            // 팬닝 오프셋도 초기화
            _panOffset = new Point(0, 0);

            // UI 업데이트
            if (lbl_ZoomLevel != null)
            {
                lbl_ZoomLevel.Text = "Zoom: 100%";
            }

            // 화면 다시 그리기
            panel_DieMap.Invalidate();
        }

        /// <summary>
        /// 100% Zoom 버튼 클릭 이벤트
        /// </summary>
        private void Btn_Zoom100_Click(object sender, EventArgs e)
        {
            SetZoomLevel(1.0f);
        }

        /// <summary>
        /// 150% Zoom 버튼 클릭 이벤트
        /// </summary>
        private void Btn_Zoom150_Click(object sender, EventArgs e)
        {
            SetZoomLevel(1.5f);
        }

        /// <summary>
        /// 200% Zoom 버튼 클릭 이벤트
        /// </summary>
        private void Btn_Zoom200_Click(object sender, EventArgs e)
        {
            SetZoomLevel(2.0f);
        }

        /// <summary>
        /// Zoom 레벨 설정 (Panel 중심점 기준)
        /// </summary>
        private void SetZoomLevel(float targetZoom)
        {
            // 이전 줌 레벨 저장
            float oldZoomLevel = _zoomLevel;

            // 대상 줌 레벨로 제한
            _zoomLevel = Math.Min(Math.Max(targetZoom, _minZoom), _maxZoom);

            // Panel 중심을 기준으로 팬닝 오프셋 조정
            if (_zoomLevel != oldZoomLevel)
            {
                // Panel 중심점
                Point panelCenter = new Point(panel_DieMap.Width / 2, panel_DieMap.Height / 2);
                AdjustPanOffsetForMouseCenteredZoom(panelCenter, oldZoomLevel);
            }

            // UI 업데이트
            if (lbl_ZoomLevel != null)
            {
                lbl_ZoomLevel.Text = $"Zoom: {(_zoomLevel * 100):F0}%";
            }

            // 화면 다시 그리기
            panel_DieMap.Invalidate();
        }

        /// <summary>
        /// 마우스 버튼 누름: 팬닝 시작
        /// 팬닝 방법:
        /// 1. 마우스 중간 버튼 + 드래그
        /// 2. 마우스 우측 버튼 + 드래그
        /// 3. 마우스 좌측 버튼 + Ctrl 키 + 드래그
        /// </summary>
        private void Panel_DieMap_MouseDown(object sender, MouseEventArgs e)
        {
            // 중간 버튼 또는 우측 버튼으로 팬닝
            bool isMiddleOrRight = (e.Button == MouseButtons.Middle || e.Button == MouseButtons.Left);

            // 좌측 버튼 + Ctrl 키로 팬닝
            bool isLeftWithCtrl = (e.Button == MouseButtons.Left && Control.ModifierKeys == Keys.Control);

            if (isMiddleOrRight || isLeftWithCtrl)
            {
                _isPanning = true;
                _lastMousePos = e.Location;
            }
        }

        /// <summary>
        /// 마우스 이동: 팬닝 적용
        /// </summary>
        private void Panel_DieMap_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isPanning)
            {
                // 마우스 이동량 계산
                int deltaX = e.X - _lastMousePos.X;
                int deltaY = e.Y - _lastMousePos.Y;

                // 팬닝 오프셋 업데이트
                _panOffset.X += deltaX;
                _panOffset.Y += deltaY;

                // 마지막 마우스 위치 업데이트
                _lastMousePos = e.Location;

                // 화면 다시 그리기
                panel_DieMap.Invalidate();
            }
        }

        /// <summary>
        /// 마우스 버튼 떼기: 팬닝 종료
        /// </summary>
        private void Panel_DieMap_MouseUp(object sender, MouseEventArgs e)
        {
            if (_isPanning)
            {
                _isPanning = false;
            }
        }

        // ==================== Save/Load 메서드 ====================
        private void Btn_SaveMap_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveDialog = new SaveFileDialog();
            saveDialog.Filter = "Die Map Recipe Files (*.dmr)|*.dmr|All files (*.*)|*.*";
            saveDialog.Title = "Save Die Map Recipe";
            saveDialog.FileName = $"DieMap_{DateTime.Now:yyyyMMdd_HHmmss}.dmr";

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // 현재 레시피 데이터 생성
                    _currentRecipe.Name = Path.GetFileNameWithoutExtension(saveDialog.FileName);
                    _currentRecipe.CreatedDate = DateTime.Now;
                    _currentRecipe.BaseWidth = _baseWidthMM;
                    _currentRecipe.BaseHeight = _baseHeightMM;
                    _currentRecipe.Groups.Clear();

                    // 현재 그룹 정보 복사
                    foreach (var group in _dieGroups)
                    {
                        DieGroup newGroup = new DieGroup(group.Id, group.Name)
                        {
                            Origin = group.Origin,
                            Color = group.Color,
                            DieCount = group.DieCount,
                            ReplicationRows = group.ReplicationRows,
                            ReplicationCols = group.ReplicationCols,
                            ReplicationDistanceX = group.ReplicationDistanceX,
                            ReplicationDistanceY = group.ReplicationDistanceY,
                            OffsetX = group.OffsetX,
                            OffsetY = group.OffsetY
                        };

                        // Die Layouts 복사
                        foreach (var layout in group.DieLayouts)
                        {
                            newGroup.DieLayouts.Add(new DieLayoutData(layout.Index, layout.PositionX, layout.PositionY, layout.Width, layout.Height));
                        }

                        // Instance Settings 복사 (각 인스턴스의 개별 설정)
                        foreach (var instanceSetting in group.InstanceSettings)
                        {
                            newGroup.InstanceSettings.Add(new GroupInstanceSettings(instanceSetting.DistanceX, instanceSetting.DistanceY, instanceSetting.OffsetX, instanceSetting.OffsetY));
                        }

                        _currentRecipe.Groups.Add(newGroup);
                    }

                    // JSON 파일로 저장
                    string json = SerializeToJson(_currentRecipe);
                    File.WriteAllText(saveDialog.FileName, json);
                }
                catch (Exception ex)
                {
                    MessageManager.ShowNotice(EMessageType.ERROR, $"Error saving Die Map Recipe: {ex.Message}");
                }
            }
        }

        private void Btn_LoadMap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openDialog = new OpenFileDialog();
            openDialog.Filter = "Die Map Recipe Files (*.dmr)|*.dmr|All files (*.*)|*.*";
            openDialog.Title = "Load Die Map Recipe";

            if (openDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    // JSON 파일에서 레시피 로드
                    string json = File.ReadAllText(openDialog.FileName);
                    DieMapRecipe loadedRecipe = DeserializeFromJson(json);

                    if (loadedRecipe != null)
                    {
                        // 레시피 데이터 적용
                        _currentRecipe = loadedRecipe;
                        _baseWidthMM = loadedRecipe.BaseWidth;
                        _baseHeightMM = loadedRecipe.BaseHeight;

                        // 그룹 로드
                        _dieGroups.Clear();
                        _currentGroupId = 0;

                        foreach (var loadedGroup in loadedRecipe.Groups)
                        {
                            DieGroup newGroup = new DieGroup(_currentGroupId, loadedGroup.Name)
                            {
                                Origin = loadedGroup.Origin,
                                Color = loadedGroup.Color,
                                DieCount = loadedGroup.DieCount,
                                ReplicationRows = loadedGroup.ReplicationRows,
                                ReplicationCols = loadedGroup.ReplicationCols,
                                ReplicationDistanceX = loadedGroup.ReplicationDistanceX,
                                ReplicationDistanceY = loadedGroup.ReplicationDistanceY,
                                OffsetX = loadedGroup.OffsetX,
                                OffsetY = loadedGroup.OffsetY
                            };

                            // Die Layouts 복사
                            newGroup.DieLayouts.Clear();
                            foreach (var layout in loadedGroup.DieLayouts)
                            {
                                newGroup.DieLayouts.Add(new DieLayoutData(layout.Index, layout.PositionX, layout.PositionY, layout.Width, layout.Height));
                            }

                            // Instance Settings 복사 (각 인스턴스의 개별 설정)
                            newGroup.InstanceSettings.Clear();
                            foreach (var instanceSetting in loadedGroup.InstanceSettings)
                            {
                                newGroup.InstanceSettings.Add(new GroupInstanceSettings(instanceSetting.DistanceX, instanceSetting.DistanceY, instanceSetting.OffsetX, instanceSetting.OffsetY));
                            }

                            _dieGroups.Add(newGroup);
                            _currentGroupId++;
                        }

                        _selectedGroupIndex = _dieGroups.Count > 0 ? 0 : -1;

                        // 선택된 그룹의 UI 로드
                        if (_selectedGroupIndex >= 0)
                        {
                            LoadGroupToUI(_selectedGroupIndex);
                        }

                        panel_DieMap.Invalidate();
                    }
                }
                catch (Exception ex)
                {
                    MessageManager.ShowNotice(EMessageType.ERROR, $"Error loading Die Map Recipe: {ex.Message}");
                }
            }
        }

        // ==================== JSON 직렬화 메서드 ====================
        private string SerializeToJson(DieMapRecipe recipe)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("{");
            sb.Append($"\"Name\":\"{EscapeJson(recipe.Name)}\",");
            sb.Append($"\"CreatedDate\":\"{recipe.CreatedDate:yyyy-MM-ddTHH:mm:ss}\",");
            sb.Append($"\"BaseWidth\":{recipe.BaseWidth},");
            sb.Append($"\"BaseHeight\":{recipe.BaseHeight},");
            sb.Append("\"Groups\":[");

            for (int i = 0; i < recipe.Groups.Count; i++)
            {
                var group = recipe.Groups[i];
                sb.Append("{");
                sb.Append($"\"Id\":{group.Id},");
                sb.Append($"\"Name\":\"{EscapeJson(group.Name)}\",");
                sb.Append($"\"Origin\":{{\"X\":{group.Origin.X},\"Y\":{group.Origin.Y}}},");
                sb.Append($"\"ColorR\":{group.ColorR},");
                sb.Append($"\"ColorG\":{group.ColorG},");
                sb.Append($"\"ColorB\":{group.ColorB},");
                sb.Append($"\"DieCount\":{group.DieCount},");
                sb.Append($"\"ReplicationRows\":{group.ReplicationRows},");
                sb.Append($"\"ReplicationCols\":{group.ReplicationCols},");
                sb.Append($"\"ReplicationDistanceX\":{group.ReplicationDistanceX},");
                sb.Append($"\"ReplicationDistanceY\":{group.ReplicationDistanceY},");
                sb.Append($"\"OffsetX\":{group.OffsetX},");
                sb.Append($"\"OffsetY\":{group.OffsetY},");
                sb.Append("\"DieLayouts\":[");

                for (int j = 0; j < group.DieLayouts.Count; j++)
                {
                    var layout = group.DieLayouts[j];
                    sb.Append("{");
                    sb.Append($"\"Index\":{layout.Index},");
                    sb.Append($"\"PositionX\":{layout.PositionX},");
                    sb.Append($"\"PositionY\":{layout.PositionY},");
                    sb.Append($"\"Width\":{layout.Width},");
                    sb.Append($"\"Height\":{layout.Height}");
                    sb.Append("}");
                    if (j < group.DieLayouts.Count - 1) sb.Append(",");
                }

                sb.Append("],");
                sb.Append("\"InstanceSettings\":[");

                // 각 인스턴스의 개별 설정 직렬화
                for (int j = 0; j < group.InstanceSettings.Count; j++)
                {
                    var instanceSetting = group.InstanceSettings[j];
                    sb.Append("{");
                    sb.Append($"\"DistanceX\":{instanceSetting.DistanceX},");
                    sb.Append($"\"DistanceY\":{instanceSetting.DistanceY},");
                    sb.Append($"\"OffsetX\":{instanceSetting.OffsetX},");
                    sb.Append($"\"OffsetY\":{instanceSetting.OffsetY}");
                    sb.Append("}");
                    if (j < group.InstanceSettings.Count - 1) sb.Append(",");
                }

                sb.Append("]");
                sb.Append("}");
                if (i < recipe.Groups.Count - 1) sb.Append(",");
            }

            sb.Append("]");
            sb.Append("}");

            return sb.ToString();
        }

        private DieMapRecipe DeserializeFromJson(string json)
        {
            DieMapRecipe recipe = new DieMapRecipe();

            try
            {
                // Name 파싱
                int nameStart = json.IndexOf("\"Name\":") + 8;
                int nameEnd = json.IndexOf("\"", nameStart);
                recipe.Name = json.Substring(nameStart, nameEnd - nameStart);

                // CreatedDate 파싱
                int dateStart = json.IndexOf("\"CreatedDate\":") + 15;
                int dateEnd = json.IndexOf("\"", dateStart + 1);
                string dateStr = json.Substring(dateStart, dateEnd - dateStart);
                recipe.CreatedDate = DateTime.Parse(dateStr);

                // BaseWidth, BaseHeight 파싱
                recipe.BaseWidth = ParseFloatValue(json, "BaseWidth");
                recipe.BaseHeight = ParseFloatValue(json, "BaseHeight");

                // Groups 파싱
                recipe.Groups = new List<DieGroup>();
                int groupsStart = json.IndexOf("\"Groups\":[") + 10;
                int groupsEnd = FindMatchingBracket(json, groupsStart - 1, '[', ']');

                string groupsJson = json.Substring(groupsStart, groupsEnd - groupsStart);
                int pos = 0;

                while (pos < groupsJson.Length && groupsJson[pos] == '{')
                {
                    int groupStart = pos;
                    int groupEnd = FindMatchingBracket(groupsJson, groupStart, '{', '}');

                    if (groupEnd > 0)
                    {
                        string groupJson = groupsJson.Substring(groupStart, groupEnd - groupStart + 1);
                        DieGroup group = ParseGroupFromJson(groupJson);
                        if (group != null)
                        {
                            recipe.Groups.Add(group);
                        }
                    }

                    pos = groupEnd + 1;
                    if (pos < groupsJson.Length && groupsJson[pos] == ',')
                    {
                        pos++;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"JSON 파싱 오류: {ex.Message}");
                return null;
            }

            return recipe;
        }

        private DieGroup ParseGroupFromJson(string groupJson)
        {
            try
            {
                DieGroup group = new DieGroup(0, "");
                group.Id = ParseIntValue(groupJson, "Id");
                group.DieCount = ParseIntValue(groupJson, "DieCount");
                group.ReplicationRows = ParseIntValue(groupJson, "ReplicationRows");
                group.ReplicationCols = ParseIntValue(groupJson, "ReplicationCols");
                group.ReplicationDistanceX = ParseFloatValue(groupJson, "ReplicationDistanceX");
                group.ReplicationDistanceY = ParseFloatValue(groupJson, "ReplicationDistanceY");
                group.OffsetX = ParseFloatValue(groupJson, "OffsetX");
                group.OffsetY = ParseFloatValue(groupJson, "OffsetY");
                group.ColorR = ParseIntValue(groupJson, "ColorR");
                group.ColorG = ParseIntValue(groupJson, "ColorG");
                group.ColorB = ParseIntValue(groupJson, "ColorB");

                // Name 파싱
                int nameStart = groupJson.IndexOf("\"Name\":") + 8;
                int nameEnd = groupJson.IndexOf("\"", nameStart);
                if (nameStart > 7 && nameEnd > nameStart)
                {
                    group.Name = groupJson.Substring(nameStart, nameEnd - nameStart);
                }

                // Origin 파싱
                int originStart = groupJson.IndexOf("\"Origin\":{");
                if (originStart >= 0)
                {
                    originStart += 10;
                    int originEnd = groupJson.IndexOf("}", originStart);
                    if (originEnd > originStart)
                    {
                        string originJson = groupJson.Substring(originStart, originEnd - originStart);
                        int x = ParseIntValue(originJson, "X");
                        int y = ParseIntValue(originJson, "Y");
                        group.Origin = new Point(x, y);
                    }
                }

                // DieLayouts 파싱
                group.DieLayouts.Clear();
                int layoutsStart = groupJson.IndexOf("\"DieLayouts\":[");
                if (layoutsStart >= 0)
                {
                    layoutsStart += 14;
                    int layoutsEnd = FindMatchingBracket(groupJson, layoutsStart - 1, '[', ']');

                    string layoutsJson = groupJson.Substring(layoutsStart, layoutsEnd - layoutsStart);
                    int pos = 0;

                    while (pos < layoutsJson.Length && layoutsJson[pos] == '{')
                    {
                        int layoutStart = pos;
                        int layoutEnd = FindMatchingBracket(layoutsJson, layoutStart, '{', '}');

                        if (layoutEnd > 0)
                        {
                            string layoutJson = layoutsJson.Substring(layoutStart, layoutEnd - layoutStart + 1);
                            int index = ParseIntValue(layoutJson, "Index");
                            float posX = ParseFloatValue(layoutJson, "PositionX");
                            float posY = ParseFloatValue(layoutJson, "PositionY");
                            float width = ParseFloatValue(layoutJson, "Width");
                            float height = ParseFloatValue(layoutJson, "Height");
                            group.DieLayouts.Add(new DieLayoutData(index, posX, posY, width, height));
                        }

                        pos = layoutEnd + 1;
                        if (pos < layoutsJson.Length && layoutsJson[pos] == ',')
                        {
                            pos++;
                        }
                    }
                }

                // InstanceSettings 파싱 (각 인스턴스의 개별 설정)
                group.InstanceSettings.Clear();
                int instanceSettingsStart = groupJson.IndexOf("\"InstanceSettings\":[");
                if (instanceSettingsStart >= 0)
                {
                    instanceSettingsStart += 20;
                    int instanceSettingsEnd = FindMatchingBracket(groupJson, instanceSettingsStart - 1, '[', ']');

                    string instanceSettingsJson = groupJson.Substring(instanceSettingsStart, instanceSettingsEnd - instanceSettingsStart);
                    int pos = 0;

                    while (pos < instanceSettingsJson.Length && instanceSettingsJson[pos] == '{')
                    {
                        int settingStart = pos;
                        int settingEnd = FindMatchingBracket(instanceSettingsJson, settingStart, '{', '}');

                        if (settingEnd > 0)
                        {
                            string settingJson = instanceSettingsJson.Substring(settingStart, settingEnd - settingStart + 1);
                            float distX = ParseFloatValue(settingJson, "DistanceX");
                            float distY = ParseFloatValue(settingJson, "DistanceY");
                            float offsetX = ParseFloatValue(settingJson, "OffsetX");
                            float offsetY = ParseFloatValue(settingJson, "OffsetY");
                            group.InstanceSettings.Add(new GroupInstanceSettings(distX, distY, offsetX, offsetY));
                        }

                        pos = settingEnd + 1;
                        if (pos < instanceSettingsJson.Length && instanceSettingsJson[pos] == ',')
                        {
                            pos++;
                        }
                    }
                }

                return group;
            }
            catch
            {
                return null;
            }
        }

        private int ParseIntValue(string json, string key)
        {
            int start = json.IndexOf($"\"{key}\":") + key.Length + 3;
            if (start > key.Length + 2)
            {
                int end = start;
                while (end < json.Length && (char.IsDigit(json[end]) || json[end] == '-'))
                {
                    end++;
                }

                if (end > start)
                {
                    string valueStr = json.Substring(start, end - start);
                    if (int.TryParse(valueStr, out int result))
                    {
                        return result;
                    }
                }
            }
            return 0;
        }

        private float ParseFloatValue(string json, string key)
        {
            int start = json.IndexOf($"\"{key}\":") + key.Length + 3;
            if (start > key.Length + 2)
            {
                int end = start;
                while (end < json.Length && (char.IsDigit(json[end]) || json[end] == '-' || json[end] == '.'))
                {
                    end++;
                }

                if (end > start)
                {
                    string valueStr = json.Substring(start, end - start);
                    if (float.TryParse(valueStr, out float result))
                    {
                        return result;
                    }
                }
            }
            return 0f;
        }

        private int FindMatchingBracket(string text, int start, char openBracket, char closeBracket)
        {
            int count = 1;
            for (int i = start + 1; i < text.Length; i++)
            {
                if (text[i] == openBracket)
                {
                    count++;
                }
                else if (text[i] == closeBracket)
                {
                    count--;
                    if (count == 0)
                    {
                        return i;
                    }
                }
            }
            return -1;
        }

        private string EscapeJson(string text)
        {
            return text?.Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r") ?? "";
        }

        // ==================== 새로운 이벤트 핸들러 ====================
        /// <summary>
        /// Die Count 변경 이벤트
        /// </summary>
        private void Nud_DieCount_ValueChanged(object sender, EventArgs e)
        {
            // TODO: Phase 3에서 구현 (DataGridView 업데이트)
        }

        /// <summary>
        /// Die Count Update 버튼 클릭
        /// </summary>
        private void Btn_UpdateDieCount_Click(object sender, EventArgs e)
        {
            if (_selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "No group selected.");
                return;
            }

            try
            {
                DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];
                int newDieCount = (int)nud_DieCount.Value;

                // Die Count 업데이트
                selectedGroup.DieCount = newDieCount;

                // DieLayouts 재구성
                selectedGroup.DieLayouts.Clear();
                for (int i = 0; i < newDieCount; i++)
                {
                    selectedGroup.DieLayouts.Add(new DieLayoutData(i, 0, 0, 2.5f, 2.5f));
                }

                // DataGridView 업데이트
                UpdateDieLayoutGrid(selectedGroup);

                // 화면 업데이트
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating die count: {ex.Message}");
            }
        }

        /// <summary>
        /// Die Layout DataGridView 업데이트
        /// </summary>
        private void UpdateDieLayoutGrid(DieGroup group)
        {
            dgv_DieLayout.Rows.Clear();

            if (group == null || group.DieLayouts == null)
                return;

            foreach (var layout in group.DieLayouts)
            {
                int rowIndex = dgv_DieLayout.Rows.Add();
                dgv_DieLayout.Rows[rowIndex].Cells[0].Value = layout.Index;
                dgv_DieLayout.Rows[rowIndex].Cells[0].ReadOnly = true;
                dgv_DieLayout.Rows[rowIndex].Cells[1].Value = layout.PositionX.ToString("F2");
                dgv_DieLayout.Rows[rowIndex].Cells[2].Value = layout.PositionY.ToString("F2");
                dgv_DieLayout.Rows[rowIndex].Cells[3].Value = layout.Width.ToString("F2");
                dgv_DieLayout.Rows[rowIndex].Cells[4].Value = layout.Height.ToString("F2");
            }
        }

        /// <summary>
        /// DieLayout Grid 셀 클릭 이벤트
        /// 클릭한 행을 명시적으로 선택 (SelectionMode가 제대로 작동하도록)
        /// </summary>
        private void Dgv_DieLayout_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // 클릭한 행을 명시적으로 선택
            dgv_DieLayout.ClearSelection();
            dgv_DieLayout.Rows[e.RowIndex].Selected = true;
        }

        /// <summary>
        /// DataGridView 셀 값 변경 이벤트
        /// </summary>
        private void Dgv_DieLayout_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            try
            {
                DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];
                if (e.RowIndex >= selectedGroup.DieLayouts.Count)
                    return;

                DieLayoutData layout = selectedGroup.DieLayouts[e.RowIndex];
                var cell = dgv_DieLayout.Rows[e.RowIndex].Cells[e.ColumnIndex];
                string value = cell.Value?.ToString() ?? "0";

                // Column 0은 Index (읽기 전용)
                if (e.ColumnIndex == 0)
                    return;

                // 숫자 파싱
                if (!float.TryParse(value, out float numValue))
                    numValue = 0f;

                // 각 컬럼별로 값 업데이트
                switch (e.ColumnIndex)
                {
                    case 1: // Pos X
                        layout.PositionX = numValue;
                        break;
                    case 2: // Pos Y
                        layout.PositionY = numValue;
                        break;
                    case 3: // Width
                        layout.Width = Math.Max(0.1f, numValue);
                        break;
                    case 4: // Height
                        layout.Height = Math.Max(0.1f, numValue);
                        break;
                }

                // 화면 업데이트
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating cell: {ex.Message}");
            }
        }

        /// <summary>
        /// 그룹 설정 Grid 셀 값 변경 이벤트
        /// 각 인스턴스(행)별로 개별적으로 Dist X/Y, Offset X/Y를 설정 가능
        /// </summary>
        private void Dgv_GroupSettings_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (_selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            try
            {
                DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];

                // Column 0은 읽기 전용 (Group Name)
                if (e.ColumnIndex == 0)
                    return;

                // 해당 인스턴스 설정 가져오기
                if (e.RowIndex >= selectedGroup.InstanceSettings.Count)
                    return;

                GroupInstanceSettings instanceSettings = selectedGroup.InstanceSettings[e.RowIndex];

                var cell = dgv_GroupSettings.Rows[e.RowIndex].Cells[e.ColumnIndex];
                string value = cell.Value?.ToString() ?? "0";

                // 숫자 파싱
                if (!float.TryParse(value, out float floatValue))
                {
                    floatValue = 0f;
                }

                // 각 컬럼별로 값 업데이트 (모두 개별 적용)
                switch (e.ColumnIndex)
                {
                    case 1: // Dist X - 각 인스턴스의 개별 Distance X
                        instanceSettings.DistanceX = floatValue;
                        dgv_GroupSettings.Rows[e.RowIndex].Cells[1].Value = floatValue.ToString("F3");
                        break;

                    case 2: // Dist Y - 각 인스턴스의 개별 Distance Y
                        instanceSettings.DistanceY = floatValue;
                        dgv_GroupSettings.Rows[e.RowIndex].Cells[2].Value = floatValue.ToString("F3");
                        break;

                    case 3: // Offset X - 각 인스턴스의 개별 Offset X
                        instanceSettings.OffsetX = floatValue;
                        dgv_GroupSettings.Rows[e.RowIndex].Cells[3].Value = floatValue.ToString("F3");
                        break;

                    case 4: // Offset Y - 각 인스턴스의 개별 Offset Y
                        instanceSettings.OffsetY = floatValue;
                        dgv_GroupSettings.Rows[e.RowIndex].Cells[4].Value = floatValue.ToString("F3");
                        break;
                }

                // 화면 업데이트
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating group settings: {ex.Message}");
            }
        }

        /// <summary>
        /// GroupSettings Grid 셀 클릭 이벤트
        /// 클릭한 행을 명시적으로 선택 (SelectionMode가 제대로 작동하도록)
        /// </summary>
        private void Dgv_GroupSettings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            // 클릭한 행을 명시적으로 선택
            dgv_GroupSettings.ClearSelection();
            dgv_GroupSettings.Rows[e.RowIndex].Selected = true;
        }

        /// <summary>
        /// GroupSettings Grid 행 선택 변경 이벤트
        /// Grid의 행을 클릭하면 ListBox에서도 해당 그룹을 선택하도록 동기화
        /// </summary>
        private void Dgv_GroupSettings_SelectionChanged(object sender, EventArgs e)
        {
            if (dgv_GroupSettings.SelectedRows.Count == 0)
                return;

            // 선택된 행의 Tag에서 그룹 인덱스와 인스턴스 인덱스 추출
            DataGridViewRow selectedRow = dgv_GroupSettings.SelectedRows[0];
            if (selectedRow.Tag != null)
            {
                string[] parts = selectedRow.Tag.ToString().Split(',');
                if (parts.Length == 2 &&
                    int.TryParse(parts[0], out int groupIndex) &&
                    int.TryParse(parts[1], out int _))  // instanceIndex는 향후 인스턴스별 설정에 사용 가능
                {
                    // 그룹 인덱스가 유효한지 확인
                    if (groupIndex >= 0 && groupIndex < _dieGroups.Count)
                    {
                        // LoadGroupToUI로 그룹 선택 시 필요한 모든 UI 업데이트 처리
                        // (nud_DieCount, nud_RepRows, nud_RepCols, dgv_DieLayout, _selectedGroupId 등)
                        LoadGroupToUI(groupIndex);
                    }
                }
            }
        }

        /// <summary>
        /// Group Replication 적용 버튼 클릭
        /// </summary>
        private void Btn_ApplyReplication_Click(object sender, EventArgs e)
        {
            if (_selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "No group selected.");
                return;
            }

            try
            {
                DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];

                // Replication 설정 값 파싱
                int repRows = (int)nud_RepRows.Value;
                int repCols = (int)nud_RepCols.Value;

                // Replication 설정 적용
                selectedGroup.ReplicationRows = repRows;
                selectedGroup.ReplicationCols = repCols;

                // 화면 업데이트
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error applying replication: {ex.Message}");
            }
        }

        // ==================== Group Selection 메서드 ====================
        /// <summary>
        /// 그룹을 UI에 로드 (Phase 3-T8 + Phase 10: GroupSettings Grid 동기화)
        /// </summary>
        private void LoadGroupToUI(int groupIndex)
        {
            if (groupIndex < 0 || groupIndex >= _dieGroups.Count)
                return;

            DieGroup selectedGroup = _dieGroups[groupIndex];
            _selectedGroupIndex = groupIndex;
            _selectedGroupId = selectedGroup.Id;  // 선택된 그룹 ID 업데이트 (Die 하이라이트용)

            // UI 컨트롤에 그룹 데이터 로드
            nud_DieCount.Value = selectedGroup.DieCount;
            nud_RepRows.Value = selectedGroup.ReplicationRows;
            nud_RepCols.Value = selectedGroup.ReplicationCols;

            // DataGridView 업데이트
            UpdateDieLayoutGrid(selectedGroup);

            // 화면 업데이트
            panel_DieMap.Invalidate();
        }

        /// <summary>
        /// GroupSettings Grid 업데이트 (모든 그룹의 인스턴스들을 그리드에 표시)
        /// 각 그룹의 ReplicationRows × ReplicationCols 만큼 행 추가
        /// 각 행은 (GroupName_Index, Dist X, Dist Y, Offset X, Offset Y)를 포함
        /// Row.Tag에 그룹 인덱스 저장하여 선택 시 그룹 식별 가능
        /// </summary>
        private void UpdateGroupSettingsGrid()
        {
            // Grid를 초기화
            dgv_GroupSettings.Rows.Clear();

            if (_dieGroups == null || _dieGroups.Count == 0)
                return;

            // 모든 그룹의 인스턴스들을 Grid에 추가
            for (int groupIdx = 0; groupIdx < _dieGroups.Count; groupIdx++)
            {
                DieGroup group = _dieGroups[groupIdx];

                if (group.DieLayouts == null || group.DieLayouts.Count == 0)
                    continue;

                // InstanceSettings 리스트 크기를 ReplicationRows × ReplicationCols로 맞추기
                int expectedInstanceCount = group.ReplicationRows * group.ReplicationCols;
                while (group.InstanceSettings.Count < expectedInstanceCount)
                {
                    // 새 인스턴스는 기본 그룹의 Replication Distance를 상속받음
                    group.InstanceSettings.Add(new GroupInstanceSettings(
                        group.ReplicationDistanceX,
                        group.ReplicationDistanceY,
                        0f, 0f));
                }
                while (group.InstanceSettings.Count > expectedInstanceCount)
                {
                    group.InstanceSettings.RemoveAt(group.InstanceSettings.Count - 1);
                }

                // 각 그룹의 ReplicationRows × ReplicationCols 만큼 행 생성
                int groupInstanceIndex = 0;  // 곱셈 기반 인덱스 (0부터 순차 증가)
                for (int row = 0; row < group.ReplicationRows; row++)
                {
                    for (int col = 0; col < group.ReplicationCols; col++)
                    {
                        int rowIndex = dgv_GroupSettings.Rows.Add();
                        DataGridViewRow gridRow = dgv_GroupSettings.Rows[rowIndex];

                        // 행의 Tag에 그룹 인덱스와 인스턴스 인덱스를 저장 (행 선택 시 그룹과 인스턴스 식별용)
                        // 형식: "groupIdx,instanceIdx"
                        gridRow.Tag = $"{groupIdx},{groupInstanceIndex}";

                        // 각 인스턴스의 설정 가져오기
                        GroupInstanceSettings instanceSettings = group.InstanceSettings[groupInstanceIndex];

                        // 각 셀에 값 설정
                        // Group Name: GroupName_Index 형식 (곱셈 기반 순차 번호)
                        gridRow.Cells[0].Value = $"{group.Name}_{groupInstanceIndex}";
                        // Dist X (편집 가능) - 각 인스턴스의 개별 Distance X
                        gridRow.Cells[1].Value = instanceSettings.DistanceX.ToString("F3");
                        // Dist Y (편집 가능) - 각 인스턴스의 개별 Distance Y
                        gridRow.Cells[2].Value = instanceSettings.DistanceY.ToString("F3");
                        // Offset X (편집 가능) - 각 인스턴스의 개별 Offset X
                        gridRow.Cells[3].Value = instanceSettings.OffsetX.ToString("F3");
                        // Offset Y (편집 가능) - 각 인스턴스의 개별 Offset Y
                        gridRow.Cells[4].Value = instanceSettings.OffsetY.ToString("F3");

                        groupInstanceIndex++;  // 다음 인덱스로 증가
                    }
                }
            }

            // 모든 행의 높이를 명시적으로 설정 (클릭 가능한 영역 확보)
            if (dgv_GroupSettings.Rows.Count > 0)
            {
                foreach (DataGridViewRow row in dgv_GroupSettings.Rows)
                {
                    row.Height = 25;  // 행 높이를 25px로 설정
                }
            }
        }

        /// <summary>
        /// Add Group 버튼 클릭 (Phase 3-T7)
        /// </summary>
        private void Btn_AddGroup_Click(object sender, EventArgs e)
        {
            try
            {
                // 새로운 그룹 생성
                string groupName = $"Group{_currentGroupId}";
                DieGroup newGroup = new DieGroup(_currentGroupId, groupName);
                _dieGroups.Add(newGroup);
                _currentGroupId++;

                // GroupSettings Grid 업데이트
                UpdateGroupSettingsGrid();

                // 새로 추가된 그룹 선택
                _selectedGroupIndex = _dieGroups.Count - 1;
                LoadGroupToUI(_selectedGroupIndex);
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error adding group: {ex.Message}");
            }
        }

        /// <summary>
        /// Remove Group 버튼 클릭 (Phase 3-T7)
        /// </summary>
        private void Btn_RemoveGroup_Click(object sender, EventArgs e)
        {
            if (_selectedGroupIndex < 0)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "No group selected.");
                return;
            }

            // 그룹이 1개뿐이면 삭제 불가
            if (_dieGroups.Count <= 1)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "Cannot remove the last group.");
                return;
            }

            try
            {
                string groupName = _dieGroups[_selectedGroupIndex].Name;
                _dieGroups.RemoveAt(_selectedGroupIndex);

                // GroupSettings Grid 업데이트
                UpdateGroupSettingsGrid();

                // 첫 번째 그룹 선택 (또는 마지막)
                int newIndex = Math.Min(_selectedGroupIndex, _dieGroups.Count - 1);
                _selectedGroupIndex = newIndex;
                LoadGroupToUI(_selectedGroupIndex);
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error removing group: {ex.Message}");
            }
        }

        /// <summary>
        /// Update Group Count 버튼 클릭
        /// nud_RepRows, nud_RepCols 값으로 dgv_GroupSettings 업데이트
        /// </summary>
        private void Btn_UpdateGroupCount_Click(object sender, EventArgs e)
        {
            if (_selectedGroupIndex < 0)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "No group selected.");
                return;
            }

            try
            {
                DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];

                // nud_RepRows와 nud_RepCols 값으로 그룹 설정 업데이트
                selectedGroup.ReplicationRows = (int)nud_RepRows.Value;
                selectedGroup.ReplicationCols = (int)nud_RepCols.Value;

                // 그룹 설정 업데이트 (GroupSettings Grid 재생성 - 모든 그룹 표시)
                UpdateGroupSettingsGrid();

                // 화면 업데이트
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating group count: {ex.Message}");
            }
        }

        // ==================== IViewControl 구현 ====================
        public void SetDieStatus(int row, int col, DieStatus status)
        {
            // TODO: Die 상태 설정 (향후 구현)
        }

        public DieStatus GetDieStatus(int row, int col)
        {
            return DieStatus.Unknown;
        }

        public void Open()
        {
            panel_DieMap.Invalidate();
        }

        public void Close()
        {
        }

        public void Release()
        {
            // 캐싱된 렌더링 리소스 정리 (성능 최적화)
            _dieIndexFont?.Dispose();
            _baseBrush?.Dispose();
            _basePen?.Dispose();
            _diePen?.Dispose();
        }

        public void OnTick()
        {
        }

        public void Get()
        {
        }

        public void Set()
        {
        }
    }
}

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

        // ==================== 모델 색상 팔레트 (최대 8개 모델) ====================
        // 각 모델마다 고정된 색상을 할당 (랜덤 X, 파스텔톤 - 너무 강하지 않은 연한 색상)
        public static readonly Color[] MODEL_COLORS = new Color[]
        {
            Color.FromArgb(255, 179, 179),    // 0: 연한 빨강
            Color.FromArgb(179, 218, 255),    // 1: 연한 파랑
            Color.FromArgb(179, 255, 179),    // 2: 연한 초록
            Color.FromArgb(255, 255, 179),    // 3: 연한 노랑
            Color.FromArgb(255, 204, 179),    // 4: 연한 주황
            Color.FromArgb(220, 179, 255),    // 5: 연한 보라
            Color.FromArgb(179, 255, 230),    // 6: 연한 청록
            Color.FromArgb(255, 220, 220)     // 7: 연한 핑크
        };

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

        // 그룹 정보를 담는 클래스
        //  공통 파라미터를 Model 레벨로 이동 (RowSettings, ColSettings)
        public class DieGroup
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public Point Origin { get; set; }           // 그룹의 원점 (왼쪽 상단) - mm 단위
            public int InstanceIndex { get; set; }      // 이 그룹이 어느 Instance에 속하는지 (0부터 시작)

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

            // 절대 좌표 정보 (JSON에 저장됨)
            public List<DieBoundingBox> DieBoundingBoxes { get; set; }  // 이 그룹의 모든 Die 절대 좌표

            public DieGroup(int id, string name)
            {
                Id = id;
                Name = name;
                Origin = new Point(0, 0);
                InstanceIndex = 0;
                Color = Color.White;  // 모든 그룹을 흰색으로 초기화
                DieBoundingBoxes = new List<DieBoundingBox>();  // 절대 좌표 초기화
            }

            private static Color GetRandomGroupColor(int id)
            {
                Color[] colors = { Color.LightBlue, Color.LightGreen, Color.LightYellow,
                                  Color.LightCyan, Color.LightPink, Color.LightCoral,
                                  Color.LightSteelBlue, Color.Khaki, Color.Plum, Color.Wheat };
                return colors[id % colors.Length];
            }
        }

        // Row 설정 (각 Row의 거리 정보)
        public class RowInstanceSettings
        {
            public int Index { get; set; }              // Row 번호 (0~)
            public float DistanceY { get; set; }        // Y축 거리 (이 Row의 모든 Col이 공유)

            public RowInstanceSettings() { }
            public RowInstanceSettings(int index, float distanceY)
            {
                Index = index;
                DistanceY = distanceY;
            }
        }

        // Col 설정 (각 Col의 거리 정보)
        public class ColInstanceSettings
        {
            public int Index { get; set; }              // Col 번호 (0~)
            public float DistanceX { get; set; }        // X축 거리 (이 Col의 모든 Row가 공유)

            public ColInstanceSettings() { }
            public ColInstanceSettings(int index, float distanceX)
            {
                Index = index;
                DistanceX = distanceX;
            }
        }

        // Die Group을 담는 모델 (최상위)
        public class DieModel
        {
            public int ModelIndex { get; set; }
            public string ModelName { get; set; }

            // ====================  공통 파라미터 (Model 레벨) ====================
            // Die 레이아웃 데이터 (이제 Model 레벨에서 관리)
            public int DieCount { get; set; }                          // 그룹 내 Die 개수 (1~10)
            public List<DieLayoutData> DieLayouts { get; set; }       // 각 Die 상세 정보

            // 모델 복사 설정 (이제 Model 레벨에서 관리)
            public int ReplicationRows { get; set; }                   // 세로 복사 개수
            public int ReplicationCols { get; set; }                   // 가로 복사 개수

            // 각 Row/Col의 독립적 설정 (분리된 구조)
            public List<RowInstanceSettings> RowSettings { get; set; }    // 각 Row의 DistanceY
            public List<ColInstanceSettings> ColSettings { get; set; }    // 각 Col의 DistanceX

            // 그룹 리스트
            public List<DieGroup> Groups { get; set; }

            // 모델의 고정 색상 (ModelIndex에 따라 자동 할당)
            public Color ModelColor
            {
                get
                {
                    // ModelIndex를 8로 나눈 나머지로 색상 선택 (최대 8개 모델)
                    int colorIndex = ModelIndex % MODEL_COLORS.Length;
                    return MODEL_COLORS[colorIndex];
                }
            }

            public DieModel(int modelIndex, string modelName = "Untitled Model")
            {
                ModelIndex = modelIndex;
                ModelName = modelName;
                DieCount = 1;
                DieLayouts = new List<DieLayoutData>();
                ReplicationRows = 1;
                ReplicationCols = 1;
                RowSettings = new List<RowInstanceSettings>();
                ColSettings = new List<ColInstanceSettings>();
                Groups = new List<DieGroup>();
            }
        }

        // Die Map Recipe 데이터 모델
        public class DieMapRecipe
        {
            public string Name { get; set; }
            public DateTime CreatedDate { get; set; }
            public List<DieModel> Models { get; set; }         // Model 계층 데이터
            public float BaseWidth { get; set; }        // 240mm
            public float BaseHeight { get; set; }       // 241mm

            public DieMapRecipe()
            {
                Name = "Untitled Recipe";
                CreatedDate = DateTime.Now;
                Models = new List<DieModel>();
                BaseWidth = 240f;   // 240mm
                BaseHeight = 241f;  // 241mm
            }
        }

        // Die의 절대 좌표 (JSON 직렬화용)
        //  DieLayoutIndex와 InstanceIndex 제거 (배열 인덱스로 관리)
        public class DieBoundingBoxData
        {
            public float MinX { get; set; }              // 왼쪽 경계 (mm)
            public float MinY { get; set; }              // 위쪽 경계 (mm)
            public float MaxX { get; set; }              // 오른쪽 경계 (mm)
            public float MaxY { get; set; }              // 아래쪽 경계 (mm)

            //   LEGACY: 이전 버전 호환성을 위해 유지하지만 JSON 저장에는 사용 안 함
            public int DieLayoutIndex { get; set; }      // LEGACY: DieLayout 배열 인덱스
            public int InstanceIndex { get; set; }       // LEGACY: 인스턴스 인덱스

            public DieBoundingBoxData() { }

            public DieBoundingBoxData(DieBoundingBox box)
            {
                MinX = box.MinX;
                MinY = box.MinY;
                MaxX = box.MaxX;
                MaxY = box.MaxY;
                //    이 필드들은 더 이상 JSON에 저장되지 않음
                // DieLayoutIndex = box.DieLayoutIndex;
                // InstanceIndex = box.InstanceIndex;
            }
        }

        // Die의 절대 좌표 경계 정보  
        //  필드명 개선 (MinX/Y/MaxX/Y → left/top/right/bottom, ModelIndex/GroupId → modelNo/groupNo)
        public class DieBoundingBox
        {
            // Die의 절대 좌표 (Base 위에서의 위치)
            public float left { get; set; }              // 왼쪽 경계 (mm) -  MinX → left
            public float top { get; set; }               // 위쪽 경계 (mm) -  MinY → top
            public float right { get; set; }             // 오른쪽 경계 (mm) -  MaxX → right
            public float bottom { get; set; }            // 아래쪽 경계 (mm) -  MaxY → bottom

            // 소속 정보 (역추적용)
            public int modelNo { get; set; }             //  ModelIndex → modelNo
            public int groupNo { get; set; }             //  GroupId → groupNo
            public int DieLayoutIndex { get; set; }      // DieLayout 배열 인덱스
            public int RowIndex { get; set; }            // 복제 행 인덱스 (Row × Cols 내)
            public int ColIndex { get; set; }            // 복제 열 인덱스 (Row × Cols 내)

            // LEGACY: 하위 호환성을 위한 별칭 속성
            [System.Xml.Serialization.XmlIgnore]
            public float MinX { get { return left; } set { left = value; } }
            [System.Xml.Serialization.XmlIgnore]
            public float MinY { get { return top; } set { top = value; } }
            [System.Xml.Serialization.XmlIgnore]
            public float MaxX { get { return right; } set { right = value; } }
            [System.Xml.Serialization.XmlIgnore]
            public float MaxY { get { return bottom; } set { bottom = value; } }
            [System.Xml.Serialization.XmlIgnore]
            public int ModelIndex { get { return modelNo; } set { modelNo = value; } }
            [System.Xml.Serialization.XmlIgnore]
            public int GroupId { get { return groupNo; } set { groupNo = value; } }
            [System.Xml.Serialization.XmlIgnore]
            public int InstanceIndex
            {
                get { return RowIndex * 100 + ColIndex; }  // 호환성: 1D 인덱스로 변환
                set
                {
                    // 역계산: 1D 인덱스를 2D로 변환 (Note: ReplicationCols 알 수 없어서 근사값)
                    RowIndex = value / 100;
                    ColIndex = value % 100;
                }
            }

            // 원본 데이터 참조
            public DieLayoutData SourceLayout { get; set; }  // 원본 DieLayout

            // 편의 메서드
            public float Width => MaxX - MinX;
            public float Height => MaxY - MinY;
            public float CenterX => (MinX + MaxX) / 2f;
            public float CenterY => (MinY + MaxY) / 2f;

            // 좌표 기반 판정
            public bool Contains(float x, float y)
            {
                return x >= MinX && x <= MaxX && y >= MinY && y <= MaxY;
            }

            public bool Intersects(DieBoundingBox other)
            {
                if (other == null) return false;
                return MinX < other.MaxX && MaxX > other.MinX &&
                       MinY < other.MaxY && MaxY > other.MinY;
            }

            // 디버깅용 ToString
            public override string ToString()
            {
                return $"Box(M:{modelNo}, G:{groupNo}, D:{DieLayoutIndex}, I:{InstanceIndex})" +
                       $" [{left:F2}, {top:F2}] ~ [{right:F2}, {bottom:F2}]";
            }
        }

        // Die 절대 좌표 계산 클래스  
        public static class DieMapCalculator
        {
            /// <summary>
            /// 모든 Die의 절대 좌표를 계산하여 BoundingBox 리스트 반환
            /// </summary>
            public static List<DieBoundingBox> CalculateAllDieBoundingBoxes(DieMapRecipe recipe)
            {
                List<DieBoundingBox> allBoxes = new List<DieBoundingBox>();

                if (recipe == null || recipe.Models == null)
                    return allBoxes;

                foreach (var model in recipe.Models)
                {
                    if (model == null || model.Groups == null)
                        continue;

                    foreach (var group in model.Groups)
                    {
                        var boxes = CalculateGroupDieBoundingBoxes(recipe, model.ModelIndex, group);
                        allBoxes.AddRange(boxes);
                    }
                }

                return allBoxes;
            }

            /// <summary>
            /// 특정 그룹의 모든 Die 절대 좌표 계산 (Row/Col 구조 사용)
            /// </summary>
            public static List<DieBoundingBox> CalculateGroupDieBoundingBoxes(
                DieMapRecipe recipe, int modelIndex, DieGroup group)
            {
                List<DieBoundingBox> boxes = new List<DieBoundingBox>();

                if (group == null || recipe == null)
                    return boxes;

                // recipe에서 해당 model 가져오기
                DieModel model = recipe.Models.FirstOrDefault(m => m.ModelIndex == modelIndex);
                if (model == null || model.DieLayouts == null || model.RowSettings == null || model.ColSettings == null)
                    return boxes;

                // Row/Col 설정 검증
                if (model.RowSettings.Count != model.ReplicationRows || model.ColSettings.Count != model.ReplicationCols)
                {
                    // 데이터 일관성 문제 - 경고하지만 계속 진행
                    System.Diagnostics.Debug.WriteLine(
                        $"경고: Model {modelIndex} Group {group.Id}의 Row/Col 설정 개수 불일치 " +
                        $"(기대 Row: {model.ReplicationRows}, 실제: {model.RowSettings.Count}, " +
                        $"기대 Col: {model.ReplicationCols}, 실제: {model.ColSettings.Count})");
                }

                // 그룹이 속한 Row/Col 가져오기
                int groupRow = group.InstanceIndex / model.ReplicationCols;
                int groupCol = group.InstanceIndex % model.ReplicationCols;

                // 범위 검증
                if (groupRow >= model.ReplicationRows || groupCol >= model.ReplicationCols)
                    return boxes;

                // Row/Col의 거리 가져오기
                float distanceY = (groupRow < model.RowSettings.Count) ? model.RowSettings[groupRow].DistanceY : 10f;
                float distanceX = (groupCol < model.ColSettings.Count) ? model.ColSettings[groupCol].DistanceX : 10f;

                // 각 DieLayout 순회
                for (int dieLayoutIdx = 0; dieLayoutIdx < model.DieLayouts.Count; dieLayoutIdx++)
                {
                    var layout = model.DieLayouts[dieLayoutIdx];

                    // 절대 좌표 계산:
                    // Group.Origin + DieLayout.Position + (Row/Col 복제 오프셋)
                    float absoluteX = group.Origin.X + layout.PositionX + (groupCol * distanceX);
                    float absoluteY = group.Origin.Y + layout.PositionY + (groupRow * distanceY);

                    var box = new DieBoundingBox
                    {
                        //  새 필드명 사용 (left, top, right, bottom)
                        left = absoluteX,
                        top = absoluteY,
                        right = absoluteX + layout.Width,
                        bottom = absoluteY + layout.Height,

                        //  새 필드명 사용 (modelNo, groupNo)
                        modelNo = modelIndex,
                        groupNo = group.Id,
                        DieLayoutIndex = dieLayoutIdx,
                        RowIndex = groupRow,
                        ColIndex = groupCol,

                        SourceLayout = layout
                    };

                    boxes.Add(box);
                }

                return boxes;
            }

            /// <summary>
            /// 특정 좌표에 있는 Die 찾기 (가장 위쪽 Die 반환)
            /// </summary>
            public static DieBoundingBox FindDieAtPosition(
                List<DieBoundingBox> allBoxes, float x, float y)
            {
                if (allBoxes == null || allBoxes.Count == 0)
                    return null;

                // 역순으로 순회 (위쪽 Die부터 찾기)
                for (int i = allBoxes.Count - 1; i >= 0; i--)
                {
                    if (allBoxes[i].Contains(x, y))
                        return allBoxes[i];
                }
                return null;
            }

            /// <summary>
            /// 특정 영역과 겹치는 모든 Die 찾기
            /// </summary>
            public static List<DieBoundingBox> FindDiesInRegion(
                List<DieBoundingBox> allBoxes, float minX, float minY, float maxX, float maxY)
            {
                var result = new List<DieBoundingBox>();

                if (allBoxes == null || allBoxes.Count == 0)
                    return result;

                var region = new DieBoundingBox
                {
                    MinX = minX,
                    MinY = minY,
                    MaxX = maxX,
                    MaxY = maxY
                };

                foreach (var box in allBoxes)
                {
                    if (box.Intersects(region))
                        result.Add(box);
                }

                return result;
            }

            /// <summary>
            /// 특정 모델의 모든 Die 절대 좌표 계산
            /// </summary>
            public static List<DieBoundingBox> CalculateModelDieBoundingBoxes(
                DieMapRecipe recipe, int modelIndex)
            {
                List<DieBoundingBox> boxes = new List<DieBoundingBox>();

                if (recipe == null || recipe.Models == null)
                    return boxes;

                var model = recipe.Models.FirstOrDefault(m => m.ModelIndex == modelIndex);
                if (model == null || model.Groups == null)
                    return boxes;

                foreach (var group in model.Groups)
                {
                    var groupBoxes = CalculateGroupDieBoundingBoxes(recipe, modelIndex, group);
                    boxes.AddRange(groupBoxes);
                }

                return boxes;
            }

            /// <summary>
            /// 특정 그룹 ID의 모든 Die 절대 좌표 계산
            /// </summary>
            public static List<DieBoundingBox> CalculateGroupDieBoundingBoxesByGroupId(
                DieMapRecipe recipe, int modelIndex, int groupId)
            {
                List<DieBoundingBox> boxes = new List<DieBoundingBox>();

                if (recipe == null || recipe.Models == null)
                    return boxes;

                var model = recipe.Models.FirstOrDefault(m => m.ModelIndex == modelIndex);
                if (model == null || model.Groups == null)
                    return boxes;

                var group = model.Groups.FirstOrDefault(g => g.Id == groupId);
                if (group == null)
                    return boxes;

                return CalculateGroupDieBoundingBoxes(recipe, modelIndex, group);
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

        // 파일 관리 관련 변수
        private string _dieMapFolderPath = @"D:\Suhwoo\SG2000SP\DieMap";  // DieMap 저장 폴더
        private string _currentFilePath = "";                             // 현재 열려있는 파일 경로
        private bool _isModified = false;                                 // 수정 여부 플래그
        private bool _isUpdatingUI = false;                               // UI 업데이트 중 이벤트 무시 플래그

        // 상수 정의
        private const string DIEMAP_FOLDER = @"D:\Suhwoo\SG2000SP\DieMap";
        private const string FILE_EXTENSION = ".dmr";
        private const string FILE_FILTER = "DieMap Recipe (*.dmr)|*.dmr|All Files (*.*)|*.*";

        // 그룹 선택 하이라이트 관련 변수
        private Color _highlightColor = Color.Gold;         // 선택된 그룹의 Die 하이라이트 색상

        // Model 관련 변수 (최상위 계층)
        private List<DieModel> _dieModels = new List<DieModel>();          // Model 데이터 리스트
        private int _selectedModelIndex = -1;                                // 현재 선택된 Model 인덱스
        private bool _isUpdatingModelGrid = false;                           // ModelSettings Grid 업데이트 중 플래그

        //  Die 절대 좌표 계산 캐싱 관련 변수
        private List<DieBoundingBox> _cachedAllDieBoundingBoxes = null;      // 전체 Die 절대 좌표 캐시
        private List<DieBoundingBox> _cachedCurrentModelBoxes = null;        // 현재 모델 Die 절대 좌표 캐시
        private bool _isDieBoundingBoxCacheDirty = true;                     // 캐시 무효화 플래그 (true = 재계산 필요)

        // ==================== 생성자 및 초기화 ====================
        public VwVision_DieMap()
        {
            InitializeComponent();
            InitializeDieMapSystem();
        }

        private void InitializeDieMapSystem()
        {
            //   DieMap 폴더 자동 생성
            EnsureDieMapFolderExists();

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

            // ==================== Model 초기화 ====================
            // 초기 Model 1개 생성
            DieModel initialModel = new DieModel(0, "Model 1");
            DieGroup initialGroup = new DieGroup(_currentGroupId, "Group1");
            initialModel.Groups.Add(initialGroup);
            _dieModels.Add(initialModel);

            // 기존 _dieGroups도 Model의 Groups 참조로 설정
            _dieGroups = initialModel.Groups;
            _currentGroupId++;
            _selectedGroupIndex = 0;
            _selectedModelIndex = 0;

            // UI 컨트롤 초기화
            nud_DieCount.Value = initialModel.DieCount;
            nud_RepRows.Value = initialModel.ReplicationRows;
            nud_RepCols.Value = initialModel.ReplicationCols;
            nud_ModelCount.Value = _dieModels.Count;

            // DataGridView 초기 로드
            //  Model의 DieLayouts 전달
            UpdateDieLayoutGrid(initialGroup, initialModel);

            // GroupSettings Grid 초기 로드
            UpdateGroupSettingsGrid();

            // ModelSettings Grid 초기화
            InitializeModelSettingsGrid();
            UpdateModelSettingsGrid();

            // 초기화 후 첫 번째 행 선택 (무한 재귀 방지)
            if (dgv_RepRows.Rows.Count > 0)
            {
                dgv_RepRows.ClearSelection();
                dgv_RepRows.Rows[0].Selected = true;
            }

            if (dgv_ModelSettings.Rows.Count > 0)
            {
                dgv_ModelSettings.ClearSelection();
                dgv_ModelSettings.Rows[0].Selected = true;
            }

            // 파일 목록 새로고침
            RefreshFileList();
        }

        // ====================  Die 절대 좌표 캐시 관리 메서드 ====================
        /// <summary>
        /// Die 절대 좌표 캐시를 무효화합니다. (다음 렌더링 시 재계산)
        /// </summary>
        private void InvalidateDieBoundingBoxCache()
        {
            _isDieBoundingBoxCacheDirty = true;
            _cachedAllDieBoundingBoxes = null;
            _cachedCurrentModelBoxes = null;
        }

        /// <summary>
        /// 전체 Die의 절대 좌표 캐시를 가져옵니다. (필요 시 재계산)
        /// </summary>
        private List<DieBoundingBox> GetCachedAllDieBoundingBoxes()
        {
            if (_isDieBoundingBoxCacheDirty || _cachedAllDieBoundingBoxes == null)
            {
                _cachedAllDieBoundingBoxes = DieMapCalculator.CalculateAllDieBoundingBoxes(_currentRecipe);
                _isDieBoundingBoxCacheDirty = false;
            }
            return _cachedAllDieBoundingBoxes;
        }

        /// <summary>
        /// 현재 선택된 모델의 Die 절대 좌표 캐시를 가져옵니다.
        /// </summary>
        private List<DieBoundingBox> GetCachedCurrentModelDieBoundingBoxes()
        {
            if (_selectedModelIndex < 0 || _selectedModelIndex >= _dieModels.Count)
                return new List<DieBoundingBox>();

            if (_isDieBoundingBoxCacheDirty || _cachedCurrentModelBoxes == null)
            {
                int modelIndex = _dieModels[_selectedModelIndex].ModelIndex;
                _cachedCurrentModelBoxes = DieMapCalculator.CalculateModelDieBoundingBoxes(
                    _currentRecipe, modelIndex);
            }
            return _cachedCurrentModelBoxes;
        }

        /// <summary>
        /// 특정 좌표에 있는 Die를 찾습니다. (mm 단위)
        /// </summary>
        private DieBoundingBox FindDieAtMMPosition(float xMM, float yMM)
        {
            var boxes = GetCachedAllDieBoundingBoxes();
            return DieMapCalculator.FindDieAtPosition(boxes, xMM, yMM);
        }

        /// <summary>
        /// 특정 영역에 있는 모든 Die를 찾습니다. (mm 단위)
        /// </summary>
        private List<DieBoundingBox> FindDiesInMMRegion(float minXMM, float minYMM, float maxXMM, float maxYMM)
        {
            var boxes = GetCachedAllDieBoundingBoxes();
            return DieMapCalculator.FindDiesInRegion(boxes, minXMM, minYMM, maxXMM, maxYMM);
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

            // 2. 절대 좌표 캐싱 기반 Die 렌더링 (최적화)
            // ===== 모든 모델의 모든 그룹 렌더링 =====
            if (_dieModels == null || _dieModels.Count == 0)
                return;

            // Brush 캐시 (모델 색상별로 한 번만 생성)
            Dictionary<Color, Brush> brushCache = new Dictionary<Color, Brush>();

            // 모든 모델의 모든 그룹에서 Die 렌더링
            foreach (var model in _dieModels)
            {
                if (model == null || model.Groups == null || model.Groups.Count == 0)
                    continue;

                // 이 모델의 고정 색상 가져오기
                Color modelColor = model.ModelColor;
                if (!brushCache.ContainsKey(modelColor))
                {
                    brushCache[modelColor] = new SolidBrush(modelColor);
                }
                Brush modelBrush = brushCache[modelColor];

                // 이 모델의 모든 그룹 순회
                foreach (var group in model.Groups)
                {
                    if (group == null || group.DieBoundingBoxes == null || group.DieBoundingBoxes.Count == 0)
                        continue;

                    // 캐싱된 절대 좌표 리스트 반복 (4중 루프 대신 단순 반복)
                    // 루프 횟수: Model × Group × DieCount × (RepRow × RepCol)
                    foreach (var box in group.DieBoundingBoxes)
                    {
                        // 절대 좌표 (mm) → 픽셀 좌표 변환
                        int diePixelX = baseStartX + (int)(box.left * scale);
                        int diePixelY = baseStartY + (int)(box.top * scale);
                        int diePixelWidth = (int)(box.Width * scale);
                        int diePixelHeight = (int)(box.Height * scale);

                        Rectangle dieRect = new Rectangle(diePixelX, diePixelY, diePixelWidth, diePixelHeight);

                        // Base 범위 내에만 렌더링 (Clipping)
                        if (!baseRect.IntersectsWith(dieRect))
                            continue;

                        // Die 채우기 및 테두리 (모델 색상 사용)
                        g.FillRectangle(modelBrush, dieRect);
                        _diePen.Color = Color.Black;
                        g.DrawRectangle(_diePen, dieRect);

                        // Index 텍스트 표시
                        string dieText = (box.DieLayoutIndex+1).ToString();
                        SizeF textSize = g.MeasureString(dieText, _dieIndexFont);
                        float textX = dieRect.X + (dieRect.Width - textSize.Width) / 2;
                        float textY = dieRect.Y + (dieRect.Height - textSize.Height) / 2;
                        g.DrawString(dieText, _dieIndexFont, Brushes.Black, textX, textY);
                    }
                }
            }

            // Brush 캐시 정리
            foreach (var brush in brushCache.Values)
            {
                brush?.Dispose();
            }
        }

        // ==================== 좌표 변환 메서드 ====================
        /// <summary>
        /// mm 단위 좌표를 픽셀 좌표로 변환 (각 인스턴스의 개별 Distance 및 Offset 포함)
        /// </summary>
        private Point CalculateDieScreenPosition(int baseStartX, int baseStartY, DieGroup group, DieModel model, DieLayoutData layout, int repRow, int repCol)
        {
            float scale = GetPixelScale();

            // Group Origin (mm) → Pixel
            int originPixelX = baseStartX + (int)(group.Origin.X * scale);
            int originPixelY = baseStartY + (int)(group.Origin.Y * scale);

            // Die Layout Position (mm) → Pixel
            int layoutPixelX = (int)(layout.PositionX * scale);
            int layoutPixelY = (int)(layout.PositionY * scale);

            // 현재 Row/Col의 거리 설정 가져오기 (새로운 구조)
            float distanceX = 10f;  // 기본값
            float distanceY = 10f;  // 기본값

            // Row의 DistanceY 가져오기
            if (repRow < model.RowSettings.Count)
            {
                distanceY = model.RowSettings[repRow].DistanceY;
            }

            // Col의 DistanceX 가져오기
            if (repCol < model.ColSettings.Count)
            {
                distanceX = model.ColSettings[repCol].DistanceX;
            }

            // Replication offset (mm) → Pixel (Row/Col 거리 사용)
            int repPixelX = (int)(repCol * distanceX * scale);
            int repPixelY = (int)(repRow * distanceY * scale);

            // InstanceOffset은 현재 사용하지 않음 (Row/Col 구조에서는 개별 오프셋이 필요 없음)
            // 만약 필요하다면 RowSettings/ColSettings에 필드 추가 필요
            int offsetPixelX = 0;
            int offsetPixelY = 0;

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
            // TODO: Die 선택 로직 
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

        // ==================== JSON 직렬화 메서드 ====================
        private string SerializeToJson(DieMapRecipe recipe)
        {
            // 사람이 읽기 쉽게 들여쓰기와 줄바꿈을 추가한 JSON 생성
            StringBuilder sb = new StringBuilder();
            string indent1 = "  ";      // 1단계 들여쓰기
            string indent2 = "    ";    // 2단계 들여쓰기
            string indent3 = "      ";  // 3단계 들여쓰기
            string indent4 = "        "; // 4단계 들여쓰기

            sb.AppendLine("{");
            sb.AppendLine($"{indent1}\"Name\": \"{EscapeJson(recipe.Name)}\",");
            sb.AppendLine($"{indent1}\"CreatedDate\": \"{recipe.CreatedDate:yyyy-MM-dd HH:mm:ss}\",");
            sb.AppendLine($"{indent1}\"BaseWidth\": {recipe.BaseWidth:F3},");
            sb.AppendLine($"{indent1}\"BaseHeight\": {recipe.BaseHeight:F3},");

            // ====================  Models 직렬화 (새 구조) ====================
            // Model 레벨에 공통 파라미터 배치
            sb.AppendLine($"{indent1}\"Models\": [");
            for (int modelIdx = 0; modelIdx < recipe.Models.Count; modelIdx++)
            {
                var model = recipe.Models[modelIdx];
                sb.AppendLine($"{indent2}{{");
                sb.AppendLine($"{indent3}\"ModelIndex\": {model.ModelIndex},");
                sb.AppendLine($"{indent3}\"ModelName\": \"{EscapeJson(model.ModelName)}\",");

                //    Model 레벨의 공통 파라미터
                sb.AppendLine($"{indent3}\"DieCount\": {model.DieCount},");
                sb.AppendLine($"{indent3}\"ReplicationRows\": {model.ReplicationRows},");
                sb.AppendLine($"{indent3}\"ReplicationCols\": {model.ReplicationCols},");
                sb.AppendLine($"{indent3}\"DieLayouts\": [");

                for (int j = 0; j < model.DieLayouts.Count; j++)
                {
                    var layout = model.DieLayouts[j];
                    sb.Append($"{indent4}{{ \"Index\": {layout.Index}, \"PositionX\": {layout.PositionX:F3}, \"PositionY\": {layout.PositionY:F3}, \"Width\": {layout.Width:F3}, \"Height\": {layout.Height:F3} }}");
                    if (j < model.DieLayouts.Count - 1) sb.AppendLine(",");
                    else sb.AppendLine();
                }

                sb.AppendLine($"{indent3}],");

                // Rows 저장 (Row settings for each replication row)
                sb.AppendLine($"{indent3}\"Rows\": [");
                for (int j = 0; j < model.RowSettings.Count; j++)
                {
                    var rowSetting = model.RowSettings[j];
                    sb.Append($"{indent4}{{ \"Index\": {rowSetting.Index}, \"DistanceY\": {rowSetting.DistanceY:F3} }}");
                    if (j < model.RowSettings.Count - 1) sb.AppendLine(",");
                    else sb.AppendLine();
                }
                sb.AppendLine($"{indent3}],");

                // Cols 저장 (Column settings for each replication column)
                sb.AppendLine($"{indent3}\"Cols\": [");
                for (int j = 0; j < model.ColSettings.Count; j++)
                {
                    var colSetting = model.ColSettings[j];
                    sb.Append($"{indent4}{{ \"Index\": {colSetting.Index}, \"DistanceX\": {colSetting.DistanceX:F3} }}");
                    if (j < model.ColSettings.Count - 1) sb.AppendLine(",");
                    else sb.AppendLine();
                }
                sb.AppendLine($"{indent3}],");

                sb.AppendLine($"{indent3}\"Groups\": [");

                for (int i = 0; i < model.Groups.Count; i++)
                {
                    var group = model.Groups[i];
                    sb.AppendLine($"{indent4}{{");
                    sb.AppendLine($"{indent4}  \"id\": {group.Id},");
                    sb.AppendLine($"{indent4}  \"name\": \"{EscapeJson(group.Name)}\",");
                    sb.AppendLine($"{indent4}  \"Origin\": {{ \"X\": {group.Origin.X:F3}, \"Y\": {group.Origin.Y:F3} }},");
                    sb.AppendLine($"{indent4}  \"ColorR\": {group.ColorR},");
                    sb.AppendLine($"{indent4}  \"ColorG\": {group.ColorG},");
                    sb.AppendLine($"{indent4}  \"ColorB\": {group.ColorB},");
                    sb.AppendLine($"{indent4}  \"InstanceIndex\": {group.InstanceIndex},");

                    //    DieBoundingBoxes만 저장 (배열 크기 = ReplicationRows × ReplicationCols × DieLayouts 개수)
                    //  새 필드명 사용 (left, top, right, bottom, modelNo, groupNo)
                    sb.AppendLine($"{indent4}  \"DieBoundingBoxes\": [");

                    if (group.DieBoundingBoxes != null && group.DieBoundingBoxes.Count > 0)
                    {
                        for (int j = 0; j < group.DieBoundingBoxes.Count; j++)
                        {
                            var box = group.DieBoundingBoxes[j];
                            sb.Append($"{indent4}    {{ \"left\": {box.left:F3}, \"top\": {box.top:F3}, \"right\": {box.right:F3}, \"bottom\": {box.bottom:F3}, \"modelNo\": {box.modelNo}, \"groupNo\": {box.groupNo} }}");
                            if (j < group.DieBoundingBoxes.Count - 1) sb.AppendLine(",");
                            else sb.AppendLine();
                        }
                    }

                    sb.Append($"{indent4}  ]\n{indent4}}}");
                    if (i < model.Groups.Count - 1) sb.AppendLine(",");
                    else sb.AppendLine();
                }

                sb.Append($"{indent3}]\n{indent2}}}");
                if (modelIdx < recipe.Models.Count - 1) sb.AppendLine(",");
                else sb.AppendLine();
            }

            sb.Append($"{indent1}]\n}}");

            return sb.ToString();
        }

        private string EscapeJson(string text)
        {
            return text?.Replace("\"", "\\\"").Replace("\n", "\\n").Replace("\r", "\\r") ?? "";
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
                if (!DateTime.TryParse(dateStr, out DateTime createdDate))
                {
                    createdDate = DateTime.Now;
                }
                recipe.CreatedDate = createdDate;

                // BaseWidth, BaseHeight 파싱
                recipe.BaseWidth = ParseFloatValue(json, "BaseWidth");
                recipe.BaseHeight = ParseFloatValue(json, "BaseHeight");

                // ==================== Models 파싱 ====================
                recipe.Models = new List<DieModel>();
                int modelsStart = json.IndexOf("\"Models\"");
                if (modelsStart >= 0)
                {
                    // "Models": [ 또는 "Models":[ 형식 모두 지원
                    modelsStart = json.IndexOf("[", modelsStart);
                    if (modelsStart < 0)
                    {
                        modelsStart = -1;
                    }
                }

                if (modelsStart >= 0)
                {
                    int modelsEnd = FindMatchingBracket(json, modelsStart, '[', ']');

                    if (modelsEnd > modelsStart)
                    {
                        string modelsJson = json.Substring(modelsStart + 1, modelsEnd - modelsStart - 1);
                        int pos = 0;

                        // 첫 번째 공백 건너뛰기
                        while (pos < modelsJson.Length && char.IsWhiteSpace(modelsJson[pos]))
                        {
                            pos++;
                        }

                        while (pos < modelsJson.Length && modelsJson[pos] == '{')
                        {
                            int modelStart = pos;
                            int modelEnd = FindMatchingBracket(modelsJson, modelStart, '{', '}');

                            if (modelEnd > 0)
                            {
                                string modelJson = modelsJson.Substring(modelStart, modelEnd - modelStart + 1);
                                DieModel model = ParseModelFromJson(modelJson);
                                if (model != null)
                                {
                                    recipe.Models.Add(model);
                                }
                            }

                            pos = modelEnd + 1;
                            if (pos < modelsJson.Length && modelsJson[pos] == ',')
                            {
                                pos++;
                            }

                            // 공백 건너뛰기
                            while (pos < modelsJson.Length && char.IsWhiteSpace(modelsJson[pos]))
                            {
                                pos++;
                            }
                        }
                    }
                }

            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"JSON 파싱 오류: {ex.Message}\n\nStack: {ex.StackTrace}");
                return null;
            }

            return recipe;
        }

        /// <summary>
        /// JSON에서 DieModel 객체 파싱 ( Model 레벨 공통 파라미터 포함)
        /// </summary>
        private DieModel ParseModelFromJson(string modelJson)
        {
            try
            {
                int modelIndex = ParseIntValue(modelJson, "ModelIndex");
                string modelName = "Model";

                // ModelName 파싱
                int nameStart = modelJson.IndexOf("\"ModelName\":") + 13;
                int nameEnd = modelJson.IndexOf("\"", nameStart);
                if (nameStart > 12 && nameEnd > nameStart)
                {
                    modelName = modelJson.Substring(nameStart, nameEnd - nameStart);
                }

                DieModel model = new DieModel(modelIndex, modelName);

                // ====================  Model 레벨의 공통 파라미터 파싱 ====================
                model.DieCount = ParseIntValue(modelJson, "DieCount");
                model.ReplicationRows = ParseIntValue(modelJson, "ReplicationRows");
                model.ReplicationCols = ParseIntValue(modelJson, "ReplicationCols");

                // DieLayouts 파싱 (Model 레벨)
                model.DieLayouts = new List<DieLayoutData>();
                int layoutsStart = modelJson.IndexOf("\"DieLayouts\"");
                if (layoutsStart >= 0)
                {
                    int bracketPos = modelJson.IndexOf("[", layoutsStart + 1);
                    if (bracketPos >= 0)
                    {
                        int layoutsEnd = FindMatchingBracket(modelJson, bracketPos, '[', ']');
                        if (layoutsEnd > bracketPos)
                        {
                            string layoutsJson = modelJson.Substring(bracketPos + 1, layoutsEnd - bracketPos - 1);
                            int pos = 0;

                            // 공백 건너뛰기
                            while (pos < layoutsJson.Length && char.IsWhiteSpace(layoutsJson[pos]))
                            {
                                pos++;
                            }

                            while (pos < layoutsJson.Length && layoutsJson[pos] == '{')
                            {
                                int objStart = pos;
                                int objEnd = FindMatchingBracket(layoutsJson, objStart, '{', '}');
                                if (objEnd > 0)
                                {
                                    string objJson = layoutsJson.Substring(objStart, objEnd - objStart + 1);
                                    int index = ParseIntValue(objJson, "Index");
                                    float posX = ParseFloatValue(objJson, "PositionX");
                                    float posY = ParseFloatValue(objJson, "PositionY");
                                    float width = ParseFloatValue(objJson, "Width");
                                    float height = ParseFloatValue(objJson, "Height");
                                    model.DieLayouts.Add(new DieLayoutData(index, posX, posY, width, height));
                                }

                                pos = objEnd + 1;
                                if (pos < layoutsJson.Length && layoutsJson[pos] == ',')
                                {
                                    pos++;
                                }

                                while (pos < layoutsJson.Length && char.IsWhiteSpace(layoutsJson[pos]))
                                {
                                    pos++;
                                }
                            }
                        }
                    }
                }

                // RowSettings 파싱 (새로운 분리 구조) - "Rows" 또는 "RowSettings" 키 모두 지원
                model.RowSettings = new List<RowInstanceSettings>();
                int rowStart = modelJson.IndexOf("\"Rows\"");
                if (rowStart < 0) rowStart = modelJson.IndexOf("\"RowSettings\"");
                if (rowStart >= 0)
                {
                    int bracketPos = modelJson.IndexOf("[", rowStart + 1);
                    if (bracketPos >= 0)
                    {
                        int rowEnd = FindMatchingBracket(modelJson, bracketPos, '[', ']');
                        if (rowEnd > bracketPos)
                        {
                            string rowJson = modelJson.Substring(bracketPos + 1, rowEnd - bracketPos - 1);
                            int pos = 0;

                            while (pos < rowJson.Length && char.IsWhiteSpace(rowJson[pos]))
                                pos++;

                            while (pos < rowJson.Length && rowJson[pos] == '{')
                            {
                                int objStart = pos;
                                int objEnd = FindMatchingBracket(rowJson, objStart, '{', '}');
                                if (objEnd > 0)
                                {
                                    string objJson = rowJson.Substring(objStart, objEnd - objStart + 1);
                                    int index = ParseIntValue(objJson, "Index");
                                    float distY = ParseFloatValue(objJson, "DistanceY");
                                    model.RowSettings.Add(new RowInstanceSettings(index, distY));
                                }

                                pos = objEnd + 1;
                                if (pos < rowJson.Length && rowJson[pos] == ',')
                                    pos++;
                                while (pos < rowJson.Length && char.IsWhiteSpace(rowJson[pos]))
                                    pos++;
                            }
                        }
                    }
                }

                // ColSettings 파싱 (새로운 분리 구조) - "Cols" 또는 "ColSettings" 키 모두 지원
                model.ColSettings = new List<ColInstanceSettings>();
                int colStart = modelJson.IndexOf("\"Cols\"");
                if (colStart < 0) colStart = modelJson.IndexOf("\"ColSettings\"");
                if (colStart >= 0)
                {
                    int bracketPos = modelJson.IndexOf("[", colStart + 1);
                    if (bracketPos >= 0)
                    {
                        int colEnd = FindMatchingBracket(modelJson, bracketPos, '[', ']');
                        if (colEnd > bracketPos)
                        {
                            string colJson = modelJson.Substring(bracketPos + 1, colEnd - bracketPos - 1);
                            int pos = 0;

                            while (pos < colJson.Length && char.IsWhiteSpace(colJson[pos]))
                                pos++;

                            while (pos < colJson.Length && colJson[pos] == '{')
                            {
                                int objStart = pos;
                                int objEnd = FindMatchingBracket(colJson, objStart, '{', '}');
                                if (objEnd > 0)
                                {
                                    string objJson = colJson.Substring(objStart, objEnd - objStart + 1);
                                    int index = ParseIntValue(objJson, "Index");
                                    float distX = ParseFloatValue(objJson, "DistanceX");
                                    model.ColSettings.Add(new ColInstanceSettings(index, distX));
                                }

                                pos = objEnd + 1;
                                if (pos < colJson.Length && colJson[pos] == ',')
                                    pos++;
                                while (pos < colJson.Length && char.IsWhiteSpace(colJson[pos]))
                                    pos++;
                            }
                        }
                    }
                }

                // Model 내의 Groups 파싱
                model.Groups = new List<DieGroup>();
                int groupsStart = modelJson.IndexOf("\"Groups\"");
                if (groupsStart >= 0)
                {
                    // "Groups": [ 또는 "Groups":[ 형식 모두 지원
                    groupsStart = modelJson.IndexOf("[", groupsStart);
                    if (groupsStart < 0)
                    {
                        groupsStart = -1;
                    }
                }

                if (groupsStart >= 0)
                {
                    int groupsEnd = FindMatchingBracket(modelJson, groupsStart, '[', ']');

                    string groupsJson = modelJson.Substring(groupsStart + 1, groupsEnd - groupsStart - 1);
                    int pos = 0;

                    // 첫 번째 공백 건너뛰기
                    while (pos < groupsJson.Length && char.IsWhiteSpace(groupsJson[pos]))
                    {
                        pos++;
                    }

                    while (pos < groupsJson.Length && groupsJson[pos] == '{')
                    {
                        int groupStart = pos;
                        int groupEnd = FindMatchingBracket(groupsJson, groupStart, '{', '}');

                        if (groupEnd > 0)
                        {
                            string groupJson = groupsJson.Substring(groupStart, groupEnd - groupStart + 1);
                            //  Model 레벨의 파라미터를 Group 파싱에 전달
                            DieGroup group = ParseGroupFromJson(groupJson, model);
                            if (group != null)
                            {
                                model.Groups.Add(group);
                            }
                        }

                        pos = groupEnd + 1;
                        if (pos < groupsJson.Length && groupsJson[pos] == ',')
                        {
                            pos++;
                        }

                        // 공백 건너뛰기
                        while (pos < groupsJson.Length && char.IsWhiteSpace(groupsJson[pos]))
                        {
                            pos++;
                        }
                    }
                }

                return model;
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Row/Col 값으로부터 Group 이름 생성 (A1, B1, A2, B2, ... Z99)
        /// Row: A(0), B(1), C(2), ... Z(25), AA(26), ...
        /// Col: 1(0), 2(1), 3(2), ...
        /// </summary>
        private string GenerateRowName(int row)
        {
            // Row 문자 생성 (A~Z 반복)
            string rowChar = "";
            int tempRow = row;
            while (tempRow >= 0)
            {
                rowChar = (char)('A' + (tempRow % 26)) + rowChar;
                tempRow = tempRow / 26 - 1;
                if (tempRow < 0) break;
            }
            return rowChar;
        }

        /// <summary>
        /// Row와 Col 번호로 그룹 이름 생성 (호환성 유지)
        /// </summary>
        private string GenerateGroupName(int row, int col)
        {
            // Row 문자 생성 (A~Z 반복)
            string rowChar = "";
            int tempRow = row;
            while (tempRow >= 0)
            {
                rowChar = (char)('A' + (tempRow % 26)) + rowChar;
                tempRow = tempRow / 26 - 1;
                if (tempRow < 0) break;
            }
            // Col 숫자 생성 (1부터 시작)
            string colNum = (col + 1).ToString();
            return rowChar + colNum;
        }

        /// <summary>
        /// _dieGroups 배열을 expectedCount 크기로 재구성
        /// 기존 그룹은 모두 제거 후, 처음부터 expectedCount만큼 생성
        /// Btn_UpdateGroupCount_Click()과 SaveCurrentMap()에서 공용으로 사용
        /// </summary>
        private void SyncDieGroupsToExpectedCount(int expectedCount)
        {
            System.Diagnostics.Debug.WriteLine(
                $"[SyncDieGroupsToExpectedCount] START - _dieGroups.Count: {_dieGroups.Count} → Expected: {expectedCount}");

            // RepCols 가져오기 (현재 선택된 모델에서)
            int repCols = 1;
            if (_selectedModelIndex >= 0 && _selectedModelIndex < _dieModels.Count)
            {
                repCols = _dieModels[_selectedModelIndex].ReplicationCols;
            }

            // 기존 그룹 저장 (속성 복사용)
            DieGroup baseGroup = _dieGroups.Count > 0 ? _dieGroups[0] : null;

            // Step 1: _dieGroups 초기화
            _dieGroups.Clear();

            System.Diagnostics.Debug.WriteLine(
                $"[SyncDieGroupsToExpectedCount] _dieGroups 초기화 완료");

            // Step 2: expectedCount만큼 새로운 그룹 생성
            for (int i = 0; i < expectedCount; i++)
            {
                int row = i / repCols;
                int col = i % repCols;
                string groupName = GenerateGroupName(row, col);

                DieGroup newGroup = new DieGroup(_currentGroupId, groupName);
                newGroup.InstanceIndex = i;

                // 기본 속성을 원본 그룹에서 복사
                if (baseGroup != null)
                {
                    newGroup.Origin = baseGroup.Origin;
                    newGroup.Color = baseGroup.Color;              
                }

                _dieGroups.Add(newGroup);
                _currentGroupId++;

                System.Diagnostics.Debug.WriteLine(
                    $"[SyncDieGroupsToExpectedCount] 그룹 생성: [{i}] {groupName} (ID: {newGroup.Id})");
            }

            System.Diagnostics.Debug.WriteLine(
                $"[SyncDieGroupsToExpectedCount] COMPLETE - _dieGroups.Count: {_dieGroups.Count}");
        }

        /// <summary>
        ///  Group 파싱 (Model 파라미터 포함)
        /// </summary>
        private DieGroup ParseGroupFromJson(string groupJson, DieModel model)
        {
            try
            {
                DieGroup group = new DieGroup(0, "");
                group.Id = ParseIntValue(groupJson, "Id");
                group.InstanceIndex = ParseIntValue(groupJson, "InstanceIndex");  // 그룹이 속한 Instance 인덱스

                //    이제 Model 레벨의 파라미터를 사용
                // Group 레벨의 값은 LEGACY 호환성을 위해서만 읽음 (model로 이동됨)
                int legacyDieCount = ParseIntValue(groupJson, "DieCount");
                int legacyRepRows = ParseIntValue(groupJson, "ReplicationRows");
                int legacyRepCols = ParseIntValue(groupJson, "ReplicationCols");
                //   수정 (2025-11-13): ReplicationDistanceX/Y는 호환성 유지를 위해 파싱만 하고, 무시함
                // (새 파일에서는 JSON 저장 안 함, 로드 시에만 호환성 처리)
                // 실제 거리는 InstanceSettings 배열에서 관리됨
                float legacyDistanceX = ParseFloatValue(groupJson, "ReplicationDistanceX");  // 호환성: 읽기만 함
                float legacyDistanceY = ParseFloatValue(groupJson, "ReplicationDistanceY");  // 호환성: 읽기만 함
                float legacyOffsetX = ParseFloatValue(groupJson, "OffsetX");  // 호환성: 읽기만 함
                float legacyOffsetY = ParseFloatValue(groupJson, "OffsetY");  // 호환성: 읽기만 함
                group.ColorR = ParseIntValue(groupJson, "ColorR");
                group.ColorG = ParseIntValue(groupJson, "ColorG");
                group.ColorB = ParseIntValue(groupJson, "ColorB");

                int namePos = groupJson.IndexOf("\"name\":");
                if (namePos >= 0)
                {
                    int nameStart = groupJson.IndexOf("\"", namePos + 7) + 1;
                    int nameEnd = groupJson.IndexOf("\"", nameStart);
                    if (nameEnd > nameStart)
                    {
                        group.Name = groupJson.Substring(nameStart, nameEnd - nameStart);
                    }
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

                //    DieLayouts와 InstanceSettings은 Model 레벨에서 로드됨
                // Group 레벨에서는 LEGACY 호환성을 위해서만 파싱
                // 새 파일에서는 Group 레벨에 이 필드들이 없으므로 스킵됨

                // Group 레벨 DieLayouts, InstanceSettings 파싱 (LEGACY)
                // 주의: 이제 DieGroup에는 DieLayouts와 InstanceSettings가 없음
                // 레거시 JSON 호환성을 위해 파싱은 하되, model에 직접 할당
                // (이 코드는 제거되었습니다 - 레거시 데이터는 model 레벨에서 처리)

                //  DieBoundingBoxes 파싱 (로드 시)
                group.DieBoundingBoxes = new List<DieBoundingBox>();
                int boundingBoxesStart = groupJson.IndexOf("\"DieBoundingBoxes\"");
                if (boundingBoxesStart >= 0)
                {
                    // "DieBoundingBoxes" 이후의 [ 위치를 찾기 (공백 무시)
                    int bracketPos = groupJson.IndexOf("[", boundingBoxesStart + 1);
                    if (bracketPos >= 0)
                    {
                        int boundingBoxesEnd = FindMatchingBracket(groupJson, bracketPos, '[', ']');

                        if (boundingBoxesEnd > bracketPos)
                        {
                            // bracketPos + 1 부터 boundingBoxesEnd - 1 까지 (괄호 제외)
                            string boundingBoxesJson = groupJson.Substring(bracketPos + 1, boundingBoxesEnd - bracketPos - 1);
                            int pos = 0;

                            //   공백 건너뛰기
                            while (pos < boundingBoxesJson.Length && char.IsWhiteSpace(boundingBoxesJson[pos]))
                            {
                                pos++;
                            }

                            while (pos < boundingBoxesJson.Length && boundingBoxesJson[pos] == '{')
                            {
                                int boxStart = pos;
                                int boxEnd = FindMatchingBracket(boundingBoxesJson, boxStart, '{', '}');

                                if (boxEnd > 0)
                                {
                                    string boxJson = boundingBoxesJson.Substring(boxStart, boxEnd - boxStart + 1);

                                    //  새 필드명 사용 (left, top, right, bottom, modelNo, groupNo)
                                    // LEGACY 호환성: 이전 필드명도 지원
                                    float left = ParseFloatValue(boxJson, "left");
                                    if (left == 0f) left = ParseFloatValue(boxJson, "MinX");  // LEGACY
                                    float top = ParseFloatValue(boxJson, "top");
                                    if (top == 0f) top = ParseFloatValue(boxJson, "MinY");  // LEGACY
                                    float right = ParseFloatValue(boxJson, "right");
                                    if (right == 0f) right = ParseFloatValue(boxJson, "MaxX");  // LEGACY
                                    float bottom = ParseFloatValue(boxJson, "bottom");
                                    if (bottom == 0f) bottom = ParseFloatValue(boxJson, "MaxY");  // LEGACY

                                    int modelNo = ParseIntValue(boxJson, "modelNo");
                                    if (modelNo == 0) modelNo = ParseIntValue(boxJson, "ModelIndex");  // LEGACY
                                    int groupNo = ParseIntValue(boxJson, "groupNo");
                                    if (groupNo == 0) groupNo = ParseIntValue(boxJson, "GroupId");  // LEGACY

                                    int dieLayoutIndex = ParseIntValue(boxJson, "DieLayoutIndex");
                                    int instanceIndex = ParseIntValue(boxJson, "InstanceIndex");

                                    var boundingBox = new DieBoundingBox
                                    {
                                        left = left,
                                        top = top,
                                        right = right,
                                        bottom = bottom,
                                        modelNo = modelNo,
                                        groupNo = groupNo,
                                        DieLayoutIndex = dieLayoutIndex,
                                        InstanceIndex = instanceIndex,
                                        SourceLayout = null  // 로드 시 나중에 설정
                                    };
                                    group.DieBoundingBoxes.Add(boundingBox);
                                }

                                pos = boxEnd + 1;
                                if (pos < boundingBoxesJson.Length && boundingBoxesJson[pos] == ',')
                                {
                                    pos++;
                                }

                                //   공백 건너뛰기
                                while (pos < boundingBoxesJson.Length && char.IsWhiteSpace(boundingBoxesJson[pos]))
                                {
                                    pos++;
                                }
                            }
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
            int keyStart = json.IndexOf($"\"{key}\":");
            if (keyStart >= 0)
            {
                int start = keyStart + key.Length + 3;  // ": 다음부터

                // 공백 건너뛰기
                while (start < json.Length && char.IsWhiteSpace(json[start]))
                {
                    start++;
                }

                if (start < json.Length)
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
            }
            return 0;
        }

        private float ParseFloatValue(string json, string key)
        {
            int keyStart = json.IndexOf($"\"{key}\":");
            if (keyStart >= 0)
            {
                int start = keyStart + key.Length + 3;  // ": 다음부터

                // 공백 건너뛰기
                while (start < json.Length && char.IsWhiteSpace(json[start]))
                {
                    start++;
                }

                if (start < json.Length)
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

        // ==================== 새로운 이벤트 핸들러 ====================
        /// <summary>
        /// Die Count 변경 이벤트
        /// </summary>
        private void Nud_DieCount_ValueChanged(object sender, EventArgs e)
        {
            // TODO: (DataGridView 업데이트)
        }

        /// <summary>
        /// Die Count Update 버튼 클릭
        /// </summary>
        private async void Btn_UpdateDieCount_Click(object sender, EventArgs e)
        {
            if (_selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "No group selected.");
                return;
            }

            //  현재 Model 검증
            if (_selectedModelIndex < 0 || _selectedModelIndex >= _dieModels.Count)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "No model selected.");
                return;
            }

            try
            {
                DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];
                DieModel currentModel = _dieModels[_selectedModelIndex];
                int newDieCount = (int)nud_DieCount.Value;
                int currentCount = currentModel.DieLayouts.Count;

                //  Model 레벨의 DieCount 업데이트
                currentModel.DieCount = newDieCount;

                // 데이터 보존 로직
                // 1. 증가하는 경우: 새 항목만 추가 (기존값 보존)
                if (newDieCount > currentCount)
                {
                    for (int i = currentCount; i < newDieCount; i++)
                    {
                        currentModel.DieLayouts.Add(new DieLayoutData(i, 0, 0, 2.5f, 2.5f));
                    }
                }
                // 2. 감소하는 경우: 초과분만 제거 (기존값 보존)
                else if (newDieCount < currentCount)
                {
                    while (currentModel.DieLayouts.Count > newDieCount)
                    {
                        currentModel.DieLayouts.RemoveAt(currentModel.DieLayouts.Count - 1);
                    }
                }
                // 3. 같은 경우: 아무것도 하지 않음 (완벽한 보존)

                // DataGridView 업데이트
                UpdateDieLayoutGrid(selectedGroup, currentModel);

                // Model Settings Grid 업데이트 (Die Count가 변경되었으므로)
                //UpdateModelSettingsGrid();

                // ===== 절대 좌표 재계산 (Paint에서 사용하기 위해) =====
                ComputeAndStoreDieBoundingBoxes(currentModel);

                // 화면 업데이트
                _isModified = true;
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating die count: {ex.Message}");
            }
        }

        /// <summary>
        /// Die Layout DataGridView 업데이트
        /// DieCount에 정확히 맞춰서 행을 생성하고, Index는 순차적으로 0, 1, 2, ... 설정
        /// </summary>
        private void UpdateDieLayoutGrid(DieGroup group, DieModel model)
        {
            _isUpdatingUI = true;
            try
            {
                // 🔧 DataGridView 완전 초기화
                dgv_DieLayout.Rows.Clear();
                dgv_DieLayout.DataSource = null;

                //  Model의 DieLayouts 사용 (group이 아닌)
                if (model == null || model.DieLayouts == null)
                    return;

                // DieLayouts의 실제 개수만큼 행 추가
                int layoutCount = model.DieLayouts.Count;

                if (layoutCount == 0)
                {
                    // DieLayouts가 비어있으면 DieCount만큼 기본값으로 행 추가
                    int dieCount = model.DieCount;
                    if (dieCount <= 0) dieCount = 1;  // 최소 1개

                    for (int i = 0; i < dieCount; i++)
                    {
                        int rowIndex = dgv_DieLayout.Rows.Add();
                        dgv_DieLayout.Rows[rowIndex].Cells[0].Value = i;
                        dgv_DieLayout.Rows[rowIndex].Cells[0].ReadOnly = true;
                        dgv_DieLayout.Rows[rowIndex].Cells[1].Value = "0";
                        dgv_DieLayout.Rows[rowIndex].Cells[2].Value = "0";
                        dgv_DieLayout.Rows[rowIndex].Cells[3].Value = "2.5";
                        dgv_DieLayout.Rows[rowIndex].Cells[4].Value = "2.5";
                    }
                }
                else
                {
                    //  Model의 DieLayouts 실제 데이터 렌더링
                    for (int i = 0; i < layoutCount; i++)
                    {
                        DieLayoutData layout = model.DieLayouts[i];
                        int rowIndex = dgv_DieLayout.Rows.Add();

                        // Index는 DieLayoutData의 실제 Index 사용
                        dgv_DieLayout.Rows[rowIndex].Cells[0].Value = layout.Index;
                        dgv_DieLayout.Rows[rowIndex].Cells[0].ReadOnly = true;

                        // DieLayouts의 실제 좌표/크기 데이터 사용
                        dgv_DieLayout.Rows[rowIndex].Cells[1].Value = layout.PositionX.ToString("F3");
                        dgv_DieLayout.Rows[rowIndex].Cells[2].Value = layout.PositionY.ToString("F3");
                        dgv_DieLayout.Rows[rowIndex].Cells[3].Value = layout.Width.ToString("F3");
                        dgv_DieLayout.Rows[rowIndex].Cells[4].Value = layout.Height.ToString("F3");
                    }
                }
            }
            finally
            {
                _isUpdatingUI = false;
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
            //dgv_DieLayout.ClearSelection();
            dgv_DieLayout.Rows[e.RowIndex].Selected = true;
        }

        /// <summary>
        /// DataGridView 셀 값 변경 이벤트
        /// </summary>
        private void Dgv_DieLayout_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            // UI 업데이트 중에는 이벤트 무시
            if (_isUpdatingUI)
                return;

            if (_selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
                return;

            if (_selectedModelIndex < 0 || _selectedModelIndex >= _dieModels.Count)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            try
            {
                DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];
                DieModel currentModel = _dieModels[_selectedModelIndex];

                //   DieLayouts 배열이 비어있으면 행 수만큼 생성
                if (currentModel.DieLayouts.Count == 0)
                {
                    // 그리드에 표시된 행 수만큼 DieLayouts 생성
                    for (int i = 0; i < dgv_DieLayout.Rows.Count; i++)
                    {
                        currentModel.DieLayouts.Add(new DieLayoutData(i, 0, 0, 2.5f, 2.5f));
                    }
                }

                //   행 인덱스가 DieLayouts 범위를 벗어나면 반환
                if (e.RowIndex >= currentModel.DieLayouts.Count)
                    return;

                DieLayoutData layout = currentModel.DieLayouts[e.RowIndex];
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

                // ===== 절대 좌표 재계산 (Paint에서 사용하기 위해) =====
                ComputeAndStoreDieBoundingBoxes(currentModel);

                // 화면 업데이트
                _isModified = true;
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
            // UI 업데이트 중에는 이벤트 무시
            if (_isUpdatingUI)
                return;

            if (_selectedModelIndex < 0 || _selectedModelIndex >= _dieModels.Count)
                return;

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            try
            {
                DieModel currentModel = _dieModels[_selectedModelIndex];

                // Row Grid에서 값 변경된 경우
                if (sender == dgv_RepRows)
                {
                    // Column 0은 읽기 전용 (Row Name)
                    if (e.ColumnIndex == 0)
                        return;

                    int rowIdx = e.RowIndex;
                    if (rowIdx >= currentModel.RowSettings.Count)
                        return;

                    var cell = dgv_RepRows.Rows[rowIdx].Cells[e.ColumnIndex];
                    string value = cell.Value?.ToString() ?? "0";

                    if (!float.TryParse(value, out float floatValue))
                        floatValue = 0f;

                    // Column 1: Dist Y
                    if (e.ColumnIndex == 1)
                    {
                        // RowSettings에 값 저장
                        currentModel.RowSettings[rowIdx].DistanceY = floatValue;
                        dgv_RepRows.Rows[rowIdx].Cells[1].Value = floatValue.ToString("F3");
                    }
                }
                // Col Grid에서 값 변경된 경우
                else if (sender == dgv_RepCols)
                {
                    // Column 0은 읽기 전용 (Col Index)
                    if (e.ColumnIndex == 0)
                        return;

                    int colIdx = e.RowIndex;
                    if (colIdx >= currentModel.ColSettings.Count)
                        return;

                    var cell = dgv_RepCols.Rows[colIdx].Cells[e.ColumnIndex];
                    string value = cell.Value?.ToString() ?? "0";

                    if (!float.TryParse(value, out float floatValue))
                        floatValue = 0f;

                    // Column 1: Dist X
                    if (e.ColumnIndex == 1)
                    {
                        // ColSettings에 값 저장
                        currentModel.ColSettings[colIdx].DistanceX = floatValue;
                        dgv_RepCols.Rows[colIdx].Cells[1].Value = floatValue.ToString("F3");
                    }
                }

                // ===== 절대 좌표 재계산 (Paint에서 사용하기 위해) =====
                ComputeAndStoreDieBoundingBoxes(currentModel);

                // 화면 업데이트
                _isModified = true;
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

            // 어느 그리드에서 클릭했는지 확인
            if (sender == dgv_RepRows)
            {
                //dgv_RepRows.ClearSelection();
                dgv_RepRows.Rows[e.RowIndex].Selected = true;
            }
            else if (sender == dgv_RepCols)
            {
                //dgv_RepCols.ClearSelection();
                dgv_RepCols.Rows[e.RowIndex].Selected = true;
            }
        }

        /// <summary>
        /// GroupSettings Grid 행 선택 변경 이벤트
        /// Row/Col Grid의 선택은 간단하므로 별다른 처리 없음
        /// </summary>
        private void Dgv_GroupSettings_SelectionChanged(object sender, EventArgs e)
        {
            // Row/Col Grid는 정보 표시용이므로 특별한 선택 처리 불필요
        }

        /// <summary>
        /// Group Replication 적용 버튼 클릭
        /// </summary>
        private async void Btn_ApplyReplication_Click(object sender, EventArgs e)
        {
            if (_selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "No group selected.");
                return;
            }

            if (_selectedModelIndex < 0 || _selectedModelIndex >= _dieModels.Count)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "No model selected.");
                return;
            }

            try
            {
                DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];
                DieModel currentModel = _dieModels[_selectedModelIndex];

                // Replication 설정 값 파싱
                int repRows = (int)nud_RepRows.Value;
                int repCols = (int)nud_RepCols.Value;
                int newCount = repRows * repCols;
                int oldCount = currentModel.ReplicationRows * currentModel.ReplicationCols;

                // Replication 설정 적용
                currentModel.ReplicationRows = repRows;
                currentModel.ReplicationCols = repCols;

                // GroupSettings Grid 업데이트
                UpdateGroupSettingsGrid();

                // ===== 절대 좌표 재계산 (Paint에서 사용하기 위해) =====
                ComputeAndStoreDieBoundingBoxes(currentModel);

                // 화면 업데이트
                _isModified = true;
                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error applying replication: {ex.Message}");
            }
        }

        // ==================== Group Selection 메서드 ====================
        /// <summary>
        /// 그룹을 UI에 로드 (GroupSettings Grid 동기화)
        /// </summary>
        private void LoadGroupToUI(int groupIndex)
        {
            if (groupIndex < 0 || groupIndex >= _dieGroups.Count)
                return;

            //  현재 선택된 Model에서 공통 파라미터 가져오기
            if (_selectedModelIndex < 0 || _selectedModelIndex >= _dieModels.Count)
                return;

            DieGroup selectedGroup = _dieGroups[groupIndex];
            DieModel currentModel = _dieModels[_selectedModelIndex];

            _selectedGroupIndex = groupIndex;
            _selectedGroupId = selectedGroup.Id;  // 선택된 그룹 ID 업데이트 (Die 하이라이트용)

            // UI 컨트롤에 그룹 데이터 로드
            //  Model 레벨의 공통 파라미터 사용
            nud_DieCount.Value = currentModel.DieCount;
            nud_RepRows.Value = currentModel.ReplicationRows;
            nud_RepCols.Value = currentModel.ReplicationCols;

            // DataGridView 업데이트
            //  Model의 DieLayouts 전달
            UpdateDieLayoutGrid(selectedGroup, currentModel);

            //  GroupSettings Grid 동기화 (InstanceSettings 표시)
            UpdateGroupSettingsGrid();

            // 화면 업데이트
            panel_DieMap.Invalidate();
        }

        /// <summary>
        /// Row Grid 업데이트 (ReplicationRows 개의 행만 표시)
        /// 각 행은 (Row Index, Dist Y)를 포함
        /// </summary>
        private void UpdateGroupRowsGrid()
        {
            _isUpdatingUI = true;
            try
            {
                dgv_RepRows.Rows.Clear();

                if (_dieGroups == null || _dieGroups.Count == 0)
                    return;

                if (_selectedModelIndex < 0 || _selectedModelIndex >= _dieModels.Count)
                    return;

                DieModel currentModel = _dieModels[_selectedModelIndex];

                // RowSettings 정규화 (ReplicationRows 개 생성)
                if (currentModel.RowSettings.Count < currentModel.ReplicationRows)
                {
                    while (currentModel.RowSettings.Count < currentModel.ReplicationRows)
                    {
                        int rowIdx = currentModel.RowSettings.Count;
                        currentModel.RowSettings.Add(new RowInstanceSettings(rowIdx, 0f));
                    }
                }
                else if (currentModel.RowSettings.Count > currentModel.ReplicationRows)
                {
                    while (currentModel.RowSettings.Count > currentModel.ReplicationRows)
                    {
                        currentModel.RowSettings.RemoveAt(currentModel.RowSettings.Count - 1);
                    }
                }

                // ReplicationRows 개의 행 생성
                for (int row = 0; row < currentModel.ReplicationRows; row++)
                {
                    int rowIndex = dgv_RepRows.Rows.Add();
                    DataGridViewRow gridRow = dgv_RepRows.Rows[rowIndex];

                    // Row 이름 생성 (A, B, C, ...)
                    string rowName = GenerateRowName(row);
                    gridRow.Cells[0].Value = rowName;

                    // RowSettings에서 DistanceY 가져오기
                    RowInstanceSettings rowSettings = currentModel.RowSettings[row];
                    gridRow.Cells[1].Value = rowSettings.DistanceY.ToString("F3");

                    // Row 정보를 Tag에 저장
                    gridRow.Tag = row.ToString();
                    gridRow.Height = 25;
                }
            }
            finally
            {
                _isUpdatingUI = false;
            }
        }

        /// <summary>
        /// Col Grid 업데이트 (ReplicationCols 개의 행만 표시)
        /// 각 행은 (Col Index, Dist X)를 포함
        /// </summary>
        private void UpdateGroupColsGrid()
        {
            _isUpdatingUI = true;
            try
            {
                dgv_RepCols.Rows.Clear();

                if (_dieGroups == null || _dieGroups.Count == 0)
                    return;

                if (_selectedModelIndex < 0 || _selectedModelIndex >= _dieModels.Count)
                    return;

                DieModel currentModel = _dieModels[_selectedModelIndex];

                // ColSettings 정규화 (ReplicationCols 개 생성)
                if (currentModel.ColSettings.Count < currentModel.ReplicationCols)
                {
                    while (currentModel.ColSettings.Count < currentModel.ReplicationCols)
                    {
                        int colIdx = currentModel.ColSettings.Count;
                        currentModel.ColSettings.Add(new ColInstanceSettings(colIdx, 0f));
                    }
                }
                else if (currentModel.ColSettings.Count > currentModel.ReplicationCols)
                {
                    while (currentModel.ColSettings.Count > currentModel.ReplicationCols)
                    {
                        currentModel.ColSettings.RemoveAt(currentModel.ColSettings.Count - 1);
                    }
                }

                // ReplicationCols 개의 행 생성
                for (int col = 0; col < currentModel.ReplicationCols; col++)
                {
                    int rowIndex = dgv_RepCols.Rows.Add();
                    DataGridViewRow gridRow = dgv_RepCols.Rows[rowIndex];

                    // Col Index (1부터 시작)
                    gridRow.Cells[0].Value = (col + 1).ToString();

                    // ColSettings에서 DistanceX 가져오기
                    ColInstanceSettings colSettings = currentModel.ColSettings[col];
                    gridRow.Cells[1].Value = colSettings.DistanceX.ToString("F3");

                    // Col 정보를 Tag에 저장
                    gridRow.Tag = col.ToString();
                    gridRow.Height = 25;
                }
            }
            finally
            {
                _isUpdatingUI = false;
            }
        }

        /// <summary>
        /// GroupSettings Grid 업데이트 (호환성 유지)
        /// </summary>
        private void UpdateGroupSettingsGrid()
        {
            UpdateGroupRowsGrid();
            UpdateGroupColsGrid();
        }

        /// <summary>
        /// Add Group 버튼 클릭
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
                _isModified = true;

                //  절대 좌표 캐시 무효화
                InvalidateDieBoundingBoxCache();

                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error adding group: {ex.Message}");
            }
        }

        /// <summary>
        /// Remove Group 버튼 클릭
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
                _isModified = true;

                //  절대 좌표 캐시 무효화
                InvalidateDieBoundingBoxCache();

                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error removing group: {ex.Message}");
            }
        }

        /// <summary>
        /// Update Model Count 버튼 클릭
        /// nud_ModelCount 값으로 Model 목록 생성/삭제
        /// </summary>
        private void Btn_UpdateModelCount_Click(object sender, EventArgs e)
        {
            try
            {
                int newModelCount = (int)nud_ModelCount.Value;
                int currentCount = _dieModels.Count;

                // Model Count 업데이트
                // 증가하는 경우: 새로운 Model 추가
                if (newModelCount > currentCount)
                {
                    for (int i = currentCount; i < newModelCount; i++)
                    {
                        DieModel newModel = new DieModel(i, $"Model {i + 1}");

                        // 각 새로운 Model에 ReplicationRows * ReplicationCols 개수의 Group 추가
                        // 기본값: ReplicationRows=1, ReplicationCols=1 → 1개의 Group 필요
                        // 각 모델마다 Group ID는 0부터 시작
                        int expectedGroupCount = newModel.ReplicationRows * newModel.ReplicationCols;
                        for (int j = 0; j < expectedGroupCount; j++)
                        {
                            DieGroup newGroup = new DieGroup(j, $"Group{j + 1}");
                            newModel.Groups.Add(newGroup);
                        }

                        _dieModels.Add(newModel);
                    }
                }
                // 감소하는 경우: 마지막 Model부터 제거
                else if (newModelCount < currentCount)
                {
                    while (_dieModels.Count > newModelCount)
                    {
                        _dieModels.RemoveAt(_dieModels.Count - 1);
                    }

                    // 현재 선택된 Model이 범위를 벗어나면 조정
                    if (_selectedModelIndex >= _dieModels.Count)
                    {
                        _selectedModelIndex = Math.Max(0, _dieModels.Count - 1);
                    }
                }

                // ModelSettings Grid 업데이트
                UpdateModelSettingsGrid();

                // 첫 번째 Model 선택 (또는 현재 선택 유지)
                if (_dieModels.Count > 0 && _selectedModelIndex >= 0)
                {
                    _dieGroups = _dieModels[_selectedModelIndex].Groups;

                    if (dgv_ModelSettings.Rows.Count > 0)
                    {
                        //dgv_ModelSettings.ClearSelection();
                        dgv_ModelSettings.Rows[_selectedModelIndex].Selected = true;
                    }
                }

                // 화면 업데이트
                _isModified = true;

                // ===== 새로 추가된 모든 모델의 절대 좌표 계산 =====
                // Model Count 변경 후 각 모델의 DieBoundingBoxes를 계산해야 렌더링 가능
                // 먼저 _currentRecipe.Models을 _dieModels과 동기화
                _currentRecipe.Models.Clear();
                _currentRecipe.Models.AddRange(_dieModels);

                // ===== 모든 모델의 DieLayouts 초기화 =====
                // DieCount가 있는데 DieLayouts이 비어있으면, 기본 DieLayouts 생성
                foreach (var model in _dieModels)
                {
                    if (model.DieLayouts == null)
                    {
                        model.DieLayouts = new List<DieLayoutData>();
                    }

                    if (model.DieLayouts.Count < model.DieCount)
                    {
                        for (int i = model.DieLayouts.Count; i < model.DieCount; i++)
                        {
                            // 기본값: 위치(0, 0), 크기(2.5mm × 2.5mm)
                            model.DieLayouts.Add(new DieLayoutData(i, 0, 0, 2.5f, 2.5f));
                        }
                        System.Diagnostics.Debug.WriteLine($"[Btn_UpdateModelCount_Click] Model {model.ModelIndex} DieLayouts initialized: {model.DieLayouts.Count} dies");
                    }
                }

                foreach (var model in _dieModels)
                {
                    ComputeAndStoreDieBoundingBoxes(model);
                }

                //  절대 좌표 캐시 무효화
                InvalidateDieBoundingBoxCache();

                panel_DieMap.Invalidate();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating model count: {ex.Message}");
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
                if (_selectedModelIndex >= 0 && _selectedModelIndex < _dieModels.Count)
                {
                    DieModel currentModel = _dieModels[_selectedModelIndex];

                    int newRepRows = (int)nud_RepRows.Value;
                    int newRepCols = (int)nud_RepCols.Value;
                    int newExpectedCount = newRepRows * newRepCols;

                    // nud_RepRows와 nud_RepCols 값으로 모델 설정 업데이트
                    currentModel.ReplicationRows = newRepRows;
                    currentModel.ReplicationCols = newRepCols;

                    // ===== 공통 함수 호출: _dieGroups를 newExpectedCount 크기로 동기화 =====
                    SyncDieGroupsToExpectedCount(newExpectedCount);
                }

                // 그룹 설정 업데이트 (GroupSettings Grid 재생성 - 모든 그룹 표시)
                UpdateGroupSettingsGrid();

                // Model Settings Grid 업데이트 (Replication이 변경되었으므로)
                UpdateModelSettingsGrid();

                // ===== 절대 좌표 재계산 (Paint에서 사용하기 위해) =====
                if (_selectedModelIndex >= 0 && _selectedModelIndex < _dieModels.Count)
                {
                    DieModel currentModel = _dieModels[_selectedModelIndex];
                    ComputeAndStoreDieBoundingBoxes(currentModel);
                }

                // 화면 업데이트
                _isModified = true;
                panel_DieMap.Invalidate();

                // ===== 디버그: 실제 그룹 개수 로깅 =====
                System.Diagnostics.Debug.WriteLine(
                    $"[Btn_UpdateGroupCount_Click] Complete - _dieGroups.Count: {_dieGroups.Count}, " +
                    $"Expected: {(int)nud_RepRows.Value * (int)nud_RepCols.Value}");
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating group count: {ex.Message}");
            }
        }

        /// <summary>
        /// DieMap 저장 폴더 자동 생성
        /// </summary>
        private void EnsureDieMapFolderExists()
        {
            try
            {
                if (!Directory.Exists(_dieMapFolderPath))
                {
                    Directory.CreateDirectory(_dieMapFolderPath);
                }
            }
            catch (Exception)
            {
                MessageManager.ShowError();
            }
        }

        /// <summary>
        /// 그룹 목록을 UI에 새로고침
        /// </summary>
        private void RefreshGroupListBox()
        {
            // 그룹 ListBox 업데이트 (있다면)
            // 현재 UI에서 그룹 목록을 표시하는 컨트롤이 있다면 여기서 업데이트
            // 예: lbx_Groups.Items.Clear(); 등
        }

        // ====================  New, Open, SaveAs 기능 ====================

        /// <summary>
        /// 새 DieMap 파일 생성
        /// </summary>
        private async void Btn_NewMap_Click(object sender, EventArgs e)
        {
            // 1. 현재 파일 수정 여부 확인
            if (_isModified)
            {
                bool result = await MessageManager.ShowDialogAsync(
                    "There are unsaved changes.\nDo you want to save?");

                if (result)
                {
                    // 현재 파일이 있으면 저장, 없으면 SaveAs
                    if (!string.IsNullOrEmpty(_currentFilePath))
                        SaveCurrentMap();
                    else
                        Btn_SaveAsMap_Click(null, null);
                }
                else
                {
                    // 사용자가 "아니오"를 선택한 경우: 계속 진행 (저장하지 않음)
                    // 사용자가 취소를 선택했었던 경우도 여기서 처리
                }
            }

            // 2. 새 파일명 입력 받기
            string fileName = PromptForFileName("Enter new DieMap file name");
            if (string.IsNullOrWhiteSpace(fileName))
                return;

            // 3. 초기화
            _currentRecipe = new DieMapRecipe { Name = fileName };
            _currentFilePath = Path.Combine(_dieMapFolderPath, fileName + ".dmr");
            _isModified = false;
            _currentGroupId = 1;
            _selectedModelIndex = 0;
            _selectedGroupIndex = 0;

            // Model과 Group 초기화
            _dieModels.Clear();
            DieModel initialModel = new DieModel(0, "Model 1");
            DieGroup initialGroup = new DieGroup(0, "Group1");
            initialModel.Groups.Add(initialGroup);
            _dieModels.Add(initialModel);
            _dieGroups = initialModel.Groups;

            // UI 업데이트
            nud_ModelCount.Value = _dieModels.Count;
            UpdateModelSettingsGrid();
            RefreshGroupListBox();
            //  Model의 DieLayouts 전달
            UpdateDieLayoutGrid(initialGroup, initialModel);
            UpdateGroupSettingsGrid();
            panel_DieMap.Invalidate();

            // 4. 파일 저장
            SaveCurrentMap();

            // 5. 타이틀 업데이트
            UpdateWindowTitle(fileName);

            RefreshFileList();
        }

        /// <summary>
        /// 파일명을 입력받는 다이얼로그 표시
        /// </summary>
        private string PromptForFileName(string prompt)
        {
            // InputDialog 폼 생성 - UI 일관성을 위해 현재 테마 색상 적용
            Form promptForm = new Form()
            {
                Text = "FILE INPUT",
                Width = 520,
                Height = 215,
                StartPosition = FormStartPosition.CenterParent,
                TopMost = true,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.WhiteSmoke,  // 전체 패널과 일치하는 배경색
                Font = new Font("Arial", 10F)
            };

            // 헤더 레이블 추가 - 다른 섹션 헤더와 동일한 스타일
            Label headerLabel = new Label()
            {
                Text = prompt,  // 매개변수로 받은 텍스트가 여기에 표시됨
                Left = 10,
                Top = 10,
                Width = 480,
                Height = 35,
                BackColor = Color.DimGray,
                ForeColor = Color.White,
                Font = new Font("Arial Black", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(10, 0, 5, 0)
            };

            // 파일명 입력 레이블
            Label label = new Label()
            {
                Text = "파일명 (확장자 제외):",
                Left = 20,
                Top = 55,
                Width = 250,
                Height = 25,
                Font = new Font("Arial Black", 15F, FontStyle.Bold),
                ForeColor = Color.Black,
                TextAlign = ContentAlignment.MiddleLeft
            };

            // 텍스트박스 추가 - 버튼과 동일한 스타일의 테두리
            TextBox textBox = new TextBox()
            {
                Left = 20,
                Top = 85,
                Width = 460,
                Height = 30,
                Font = new Font("Arial", 15F),
                BorderStyle = BorderStyle.Fixed3D,
                BackColor = Color.White
            };
            textBox.Focus();

            // OK 버튼 - 기존 버튼 스타일과 일치
            Button okButton = new Button()
            {
                Text = "OK",
                Left = 270,
                Top = 130,
                Width = 100,
                Height = 35,
                DialogResult = DialogResult.OK,
                BackColor = Color.LightGray,
                ForeColor = Color.Black,
                Font = new Font("Arial Black", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };
            okButton.FlatAppearance.BorderColor = Color.Black;
            okButton.FlatAppearance.BorderSize = 2;

            // Cancel 버튼
            Button cancelButton = new Button()
            {
                Text = "Cancel",
                Left = 380,
                Top = 130,
                Width = 100,
                Height = 35,
                DialogResult = DialogResult.Cancel,
                BackColor = Color.LightGray,
                ForeColor = Color.Black,
                Font = new Font("Arial Black", 11F, FontStyle.Bold),
                FlatStyle = FlatStyle.Flat,
                UseVisualStyleBackColor = false
            };
            cancelButton.FlatAppearance.BorderColor = Color.Black;
            cancelButton.FlatAppearance.BorderSize = 2;

            // 폼에 컨트롤 추가
            promptForm.Controls.Add(headerLabel);
            promptForm.Controls.Add(label);
            promptForm.Controls.Add(textBox);
            promptForm.Controls.Add(okButton);
            promptForm.Controls.Add(cancelButton);

            promptForm.AcceptButton = okButton;
            promptForm.CancelButton = cancelButton;

            // 다이얼로그 표시
            return promptForm.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        /// <summary>
        /// 윈도우 타이틀 업데이트 (부모 폼의 타이틀 변경)
        /// </summary>
        private void UpdateWindowTitle(string fileName)
        {
            // 부모 폼 찾기
            Form parentForm = this.FindForm();
            if (parentForm != null)
            {
                parentForm.Text = $"DieMap Editor - {fileName}";
            }

            // label_DieMapTitle에 파일 이름 표시
            if (label_DieMapTitle != null)
            {
                label_DieMapTitle.Text = fileName;
            }
        }

        /// <summary>
        /// DieMap 파일을 메모리에 로드하고 UI 업데이트
        /// </summary>
        private void LoadDieMapFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    MessageManager.ShowNotice(EMessageType.WARNING, $"File not found:\n{filePath}");
                    return;
                }

                // JSON 파일 읽기
                string json = File.ReadAllText(filePath, Encoding.UTF8);
                var recipe = DeserializeFromJson(json);

                if (recipe == null || recipe.Models == null || recipe.Models.Count == 0)
                {
                    MessageManager.ShowNotice(EMessageType.WARNING, "File format is invalid.");
                    return;
                }

                _currentRecipe = recipe;
                _currentFilePath = filePath;
                _isModified = false;
                _selectedGroupIndex = 0;
                _currentGroupId = _dieGroups.Count;

                // 메모리에 로드: 다중 모델 구조에서 첫 번째 모델의 그룹들을 로드
                _dieModels.Clear();
                foreach (var model in recipe.Models)
                {
                   // 로드된 절대 좌표 검증 및 동기화
                    ValidateAndSyncDieBoundingBoxes(model);

                    // 만약 Groups가 비어있으면 기본 Group 1개 생성
                    if (model.Groups == null || model.Groups.Count == 0)
                    {
                        model.Groups = new List<DieGroup>();
                        DieGroup defaultGroup = new DieGroup(0, "Group1");
                        model.Groups.Add(defaultGroup);
                        System.Diagnostics.Debug.WriteLine($"[LoadDieMapFile] Model {model.ModelIndex} had empty Groups, created default Group1");
                    }

                    // ===== RowSettings/ColSettings 정규화 (로드된 데이터가 완전한지 확인) =====
                    // RowSettings 정규화
                    if (model.RowSettings == null)
                    {
                        model.RowSettings = new List<RowInstanceSettings>();
                    }

                    if (model.RowSettings.Count < model.ReplicationRows)
                    {
                        for (int i = model.RowSettings.Count; i < model.ReplicationRows; i++)
                        {
                            // 기본값: DistanceY = 10.0mm (첫 번째는 0)
                            model.RowSettings.Add(new RowInstanceSettings(i, i == 0 ? 0f : 10f));
                        }
                        System.Diagnostics.Debug.WriteLine(
                            $"[LoadDieMapFile] Model {model.ModelIndex} RowSettings normalized: {model.RowSettings.Count}");
                    }
                    else if (model.RowSettings.Count > model.ReplicationRows)
                    {
                        model.RowSettings.RemoveRange(model.ReplicationRows, model.RowSettings.Count - model.ReplicationRows);
                    }

                    // ColSettings 정규화
                    if (model.ColSettings == null)
                    {
                        model.ColSettings = new List<ColInstanceSettings>();
                    }

                    if (model.ColSettings.Count < model.ReplicationCols)
                    {
                        for (int i = model.ColSettings.Count; i < model.ReplicationCols; i++)
                        {
                            // 기본값: DistanceX = 10.0mm (첫 번째는 0)
                            model.ColSettings.Add(new ColInstanceSettings(i, i == 0 ? 0f : 10f));
                        }
                        System.Diagnostics.Debug.WriteLine(
                            $"[LoadDieMapFile] Model {model.ModelIndex} ColSettings normalized: {model.ColSettings.Count}");
                    }
                    else if (model.ColSettings.Count > model.ReplicationCols)
                    {
                        model.ColSettings.RemoveRange(model.ReplicationCols, model.ColSettings.Count - model.ReplicationCols);
                    }

                    // ===== Groups의 InstanceIndex 검증 및 수정 =====
                    // InstanceIndex가 로드되지 않았거나 잘못된 경우 수정
                    int expectedGroupCount = model.ReplicationRows * model.ReplicationCols;
                    if (model.Groups.Count == expectedGroupCount)
                    {
                        for (int i = 0; i < model.Groups.Count; i++)
                        {
                            if (model.Groups[i].InstanceIndex != i)
                            {
                                System.Diagnostics.Debug.WriteLine(
                                    $"[LoadDieMapFile] Model {model.ModelIndex} Group {model.Groups[i].Id}: InstanceIndex corrected {model.Groups[i].InstanceIndex} → {i}");
                                model.Groups[i].InstanceIndex = i;
                            }
                        }
                    }

                    _dieModels.Add(model);

                    //   수정: 이제 Panel_DieMap_Paint에서 model.DieLayouts를 직접 사용하므로
                    // group.DieLayouts로 동기화할 필요 없음 (DieGroup에 DieLayouts 필드 제거됨)
                }

                // 모든 모델의 절대 좌표 캐시 재계산 (파일 로드 후 모든 모델의 DieBoundingBoxes 채우기)
                // 먼저 _currentRecipe.Models을 _dieModels과 동기화 (CalculateGroupDieBoundingBoxes에서 recipe.Models를 참조하기 위해)
                _currentRecipe.Models.Clear();
                _currentRecipe.Models.AddRange(_dieModels);

                foreach (var model in _dieModels)
                {
                    ComputeAndStoreDieBoundingBoxes(model);
                }

                // ===== 로드 후 모든 모델의 Groups ID 리셋 (각 모델마다 0부터 시작) =====
                ResetGroupIdsForAllModels();

                // 첫 번째 모델을 선택
                _dieGroups.Clear();
                if (_dieModels.Count > 0)
                {
                    foreach (var group in _dieModels[0].Groups)
                    {
                        _dieGroups.Add(group);
                    }
                    _selectedModelIndex = 0;
                }

                // UI 업데이트
                RefreshGroupListBox();
                if (_dieGroups.Count > 0)
                {
                    // LoadGroupToUI를 호출하여 NumericUpDown들도 함께 업데이트
                    LoadGroupToUI(0);
                }
                else
                {
                    //  그룹이 없는 경우 Model도 null 전달
                    UpdateDieLayoutGrid(null, null);
                    // NumericUpDown 초기화
                    nud_DieCount.Value = 1;
                    nud_RepRows.Value = 1;
                    nud_RepCols.Value = 1;

                    UpdateGroupSettingsGrid();
                }

                // ===== 추가 수정: 로드된 파일의 Model Count를 nud_ModelCount에 반영 =====
                // 이전 파일의 Model Count가 남아있을 수 있으므로 현재 로드된 모델 개수로 업데이트
                nud_ModelCount.Value = _dieModels.Count;

                // Model Settings Grid 업데이트 (파일 로드 시)
                UpdateModelSettingsGrid();

                //  절대 좌표 캐시 무효화
                InvalidateDieBoundingBoxCache();

                panel_DieMap.Invalidate();

                // 타이틀 업데이트
                UpdateWindowTitle(Path.GetFileNameWithoutExtension(filePath));

            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, $"File load failed:\n{ex.Message}");
            }
        }

        // ==================== Save/Load 메서드 ====================
        private void Btn_SaveMap_Click(object sender, EventArgs e)
        {
            // 현재 로드된 파일이 없으면 메시지 표시
            if (string.IsNullOrEmpty(_currentFilePath))
            {
                MessageManager.ShowNotice(EMessageType.WARNING, "A file has not been selected. Please load or create a file first.");
                return;
            }

            try
            {
                // 현재 레시피 데이터 설정
                _currentRecipe.Name = Path.GetFileNameWithoutExtension(_currentFilePath);
                _currentRecipe.BaseWidth = _baseWidthMM;
                _currentRecipe.BaseHeight = _baseHeightMM;

                // 공통 저장 로직 호출
                SaveCurrentMap();
                MessageManager.ShowNotice(EMessageType.NOTICE, "The file has been saved.");
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.ERROR, $"Error saving Die Map Recipe: {ex.Message}");
            }
        }

        private void Btn_LoadMap_Click(object sender, EventArgs e)
        {
            if (listBox_DieMapFiles.SelectedIndex < 0)
                return;

            string selectedFileName = listBox_DieMapFiles.SelectedItem.ToString();
            string selectedFilePath = Path.Combine(_dieMapFolderPath, selectedFileName);

            LoadDieMapFile(selectedFilePath);

        }
        /// <summary>
        /// SaveAs 기능 (다른 이름으로 저장)
        /// </summary>
        private async void Btn_SaveAsMap_Click(object sender, EventArgs e)
        {
            // 1. 파일명 입력 받기
            string newFileName = PromptForFileName("Enter new file name");
            if (string.IsNullOrWhiteSpace(newFileName))
                return;

            // 2. 파일 경로 생성
            string newFilePath = Path.Combine(
                _dieMapFolderPath,
                newFileName.EndsWith(".dmr") ? newFileName : newFileName + ".dmr");

            // 3. 파일 중복 확인
            if (File.Exists(newFilePath))
            {
                bool result = await MessageManager.ShowDialogAsync(
                    $"'{Path.GetFileName(newFilePath)}' The file already exists.\n" +
                    "Do you want to overwrite it?");

                if (!result)
                    return;
            }

            // 4. 현재 경로 변경 및 저장
            _currentFilePath = newFilePath;
            _currentRecipe.Name = Path.GetFileNameWithoutExtension(newFileName);
            _currentRecipe.BaseWidth = _baseWidthMM;
            _currentRecipe.BaseHeight = _baseHeightMM;
            SaveCurrentMap();

            // 5. UI 업데이트
            UpdateWindowTitle(newFileName);
        }

        /// <summary>
        /// 현재 맵을 파일로 저장 (New/SaveAs에서 사용)
        /// </summary>
        private void SaveCurrentMap()
        {
            try
            {
                if (string.IsNullOrEmpty(_currentFilePath))
                {
                    MessageManager.ShowNotice(EMessageType.WARNING, "The save path has not been set.");
                    return;
                }

                // ===== Step 1: 현재 선택된 모델의 UI 편집 내용 (_dieGroups)을 모델에 동기화 =====
                // UI에서 편집한 Groups 변경사항을 메모리의 모델에 반영
                if (_selectedModelIndex >= 0 && _selectedModelIndex < _dieModels.Count)
                {
                    DieModel selectedModel = _dieModels[_selectedModelIndex];
                    int expectedGroupCount = selectedModel.ReplicationRows * selectedModel.ReplicationCols;

                    // _dieGroups를 expectedGroupCount로 맞추고
                    SyncDieGroupsToExpectedCount(expectedGroupCount);

                    // 동기화된 _dieGroups를 선택된 모델에 적용
                    selectedModel.Groups.Clear();
                    selectedModel.Groups.AddRange(_dieGroups);

                    System.Diagnostics.Debug.WriteLine(
                        $"[SaveCurrentMap] Synced selected Model {_selectedModelIndex} - Groups.Count: {selectedModel.Groups.Count}");
                }

                // ===== Step 2: 모든 모델의 상태 정규화 및 데이터 검증 =====
                foreach (var model in _dieModels)
                {
                    // Groups 개수 정규화: ReplicationRows × ReplicationCols에 맞게
                    int expectedGroupCount = model.ReplicationRows * model.ReplicationCols;

                    if (model.Groups.Count < expectedGroupCount)
                    {
                        for (int i = model.Groups.Count; i < expectedGroupCount; i++)
                        {
                            DieGroup newGroup = new DieGroup(_currentGroupId, $"Group{i + 1}");
                            newGroup.InstanceIndex = i;  // ===== InstanceIndex 설정 (중요!) =====
                            model.Groups.Add(newGroup);
                            _currentGroupId++;
                        }
                    }
                    else if (model.Groups.Count > expectedGroupCount)
                    {
                        model.Groups.RemoveRange(expectedGroupCount, model.Groups.Count - expectedGroupCount);
                    }

                    // ===== 모든 Groups의 InstanceIndex 검증 및 수정 (ReplicationRows/Cols 변경 후) =====
                    for (int i = 0; i < model.Groups.Count; i++)
                    {
                        if (model.Groups[i].InstanceIndex != i)
                        {
                            System.Diagnostics.Debug.WriteLine(
                                $"[SaveCurrentMap] Model {model.ModelIndex} Group {model.Groups[i].Id}: InstanceIndex mismatch - correcting {model.Groups[i].InstanceIndex} → {i}");
                            model.Groups[i].InstanceIndex = i;
                        }
                    }

                    // ===== RowSettings/ColSettings 정규화 (Replication 변경 후 맞춰주기) =====
                    // RowSettings 정규화
                    if (model.RowSettings == null)
                    {
                        model.RowSettings = new List<RowInstanceSettings>();
                    }

                    if (model.RowSettings.Count < model.ReplicationRows)
                    {
                        for (int i = model.RowSettings.Count; i < model.ReplicationRows; i++)
                        {
                            // 기본값: DistanceY = 10.0mm (또는 이전 값 유지)
                            model.RowSettings.Add(new RowInstanceSettings(i, i == 0 ? 0f : 10f));
                        }
                    }
                    else if (model.RowSettings.Count > model.ReplicationRows)
                    {
                        model.RowSettings.RemoveRange(model.ReplicationRows, model.RowSettings.Count - model.ReplicationRows);
                    }

                    // ColSettings 정규화
                    if (model.ColSettings == null)
                    {
                        model.ColSettings = new List<ColInstanceSettings>();
                    }

                    if (model.ColSettings.Count < model.ReplicationCols)
                    {
                        for (int i = model.ColSettings.Count; i < model.ReplicationCols; i++)
                        {
                            // 기본값: DistanceX = 10.0mm (또는 이전 값 유지)
                            model.ColSettings.Add(new ColInstanceSettings(i, i == 0 ? 0f : 10f));
                        }
                    }
                    else if (model.ColSettings.Count > model.ReplicationCols)
                    {
                        model.ColSettings.RemoveRange(model.ReplicationCols, model.ColSettings.Count - model.ReplicationCols);
                    }

                    // DieLayouts 존재 여부 확인 및 초기화
                    if (model.DieLayouts == null)
                    {
                        model.DieLayouts = new List<DieLayoutData>();
                    }

                    if (model.DieLayouts.Count < model.DieCount)
                    {
                        for (int i = model.DieLayouts.Count; i < model.DieCount; i++)
                        {
                            model.DieLayouts.Add(new DieLayoutData(i, 0, 0, 2.5f, 2.5f));
                        }
                    }
                }

                // ===== Step 3: 절대 좌표 계산 (저장 전 최종 계산) =====
                // Recipe에 모든 모델 추가 (절대 좌표 계산에 필요)
                _currentRecipe.Models.Clear();
                _currentRecipe.Models.AddRange(_dieModels);

                // 모든 모델의 DieBoundingBoxes 계산 및 저장
                foreach (var model in _dieModels)
                {
                    ComputeAndStoreDieBoundingBoxes(model);
                }

                // ===== Step 3-1: 저장 전에 모든 모델의 Groups ID 리셋 (각 모델마다 0부터 시작) =====
                ResetGroupIdsForAllModels();

                _currentRecipe.CreatedDate = DateTime.Now;

                // ===== Step 4: JSON 직렬화 및 파일 저장 =====
                string json = SerializeToJson(_currentRecipe);
                File.WriteAllText(_currentFilePath, json, Encoding.UTF8);

                _isModified = false;

                RefreshFileList();
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, $"Save failed :\n{ex.Message}");
            }
        }

        /// <summary>
        ///  모델의 모든 그룹에 대해 절대 좌표(DieBoundingBoxes)를 계산하여 저장
        /// 파일 저장 전에 호출하여 좌표 정보를 JSON에 포함
        /// </summary>
        private void ComputeAndStoreDieBoundingBoxes(DieModel model)
        {
            if (model == null || model.Groups == null)
                return;

            foreach (var group in model.Groups)
            {
                if (group == null)
                    continue;

                // 이 그룹의 절대 좌표 계산
                var boundingBoxes = DieMapCalculator.CalculateGroupDieBoundingBoxes(_currentRecipe, model.ModelIndex, group);

                // 계산된 절대 좌표를 JSON 저장용 형식으로 변환
                group.DieBoundingBoxes = boundingBoxes;

                System.Diagnostics.Debug.WriteLine(
                    $"Model {model.ModelIndex}, Group {group.Id}: {boundingBoxes.Count} Die BoundingBoxes computed and stored");
            }
        }

        /// <summary>
        ///  파일 로드 시 로드된 절대 좌표를 검증하고 동기화
        /// - 저장된 좌표와 현재 계산된 좌표가 일치하는지 확인
        /// - 불일치하면 현재 계산된 좌표로 덮어쓰기
        /// </summary>
        private void ValidateAndSyncDieBoundingBoxes(DieModel model)
        {
            if (model == null || model.Groups == null)
                return;

            foreach (var group in model.Groups)
            {
                if (group == null)
                    continue;

                // 현재 정보로부터 절대 좌표 재계산
                var computedBoxes = DieMapCalculator.CalculateGroupDieBoundingBoxes(_currentRecipe, model.ModelIndex, group);

                // 로드된 좌표가 없거나 개수가 다르면 현재 계산값으로 대체
                if (group.DieBoundingBoxes == null || group.DieBoundingBoxes.Count != computedBoxes.Count)
                {
                    group.DieBoundingBoxes = computedBoxes;
                    System.Diagnostics.Debug.WriteLine(
                        $" Model {model.ModelIndex}, Group {group.Id}: DieBoundingBoxes synchronized (loaded:{group.DieBoundingBoxes.Count}, computed:{computedBoxes.Count})");
                }
                else
                {
                    // 좌표가 일치하는지 검증 (선택사항)
                    bool coordsMatch = true;
                    for (int i = 0; i < group.DieBoundingBoxes.Count; i++)
                    {
                        var loaded = group.DieBoundingBoxes[i];
                        var computed = computedBoxes[i];

                        // 좌표 허용 오차: 0.01mm
                        const float tolerance = 0.01f;
                        if (Math.Abs(loaded.MinX - computed.MinX) > tolerance ||
                            Math.Abs(loaded.MinY - computed.MinY) > tolerance ||
                            Math.Abs(loaded.MaxX - computed.MaxX) > tolerance ||
                            Math.Abs(loaded.MaxY - computed.MaxY) > tolerance)
                        {
                            coordsMatch = false;
                            break;
                        }
                    }

                    if (!coordsMatch)
                    {
                        group.DieBoundingBoxes = computedBoxes;
                        System.Diagnostics.Debug.WriteLine(
                            $" Model {model.ModelIndex}, Group {group.Id}: DieBoundingBoxes mismatch detected, updated to computed values");
                    }
                }
            }
        }

        /// <summary>
        /// 모델의 Groups ID를 0부터 시작하도록 리셋 및 정규화
        /// 각 모델마다 독립적으로 Group ID가 0부터 시작되어야 함
        /// </summary>
        private void ResetGroupIdsForModel(DieModel model)
        {
            if (model == null || model.Groups == null)
                return;

            for (int i = 0; i < model.Groups.Count; i++)
            {
                model.Groups[i].Id = i;
                System.Diagnostics.Debug.WriteLine(
                    $"[ResetGroupIdsForModel] Model {model.ModelIndex}, Group {i} ID reset to {i}");
            }
        }

        /// <summary>
        /// 모든 모델의 Groups ID를 리셋 (각 모델마다 0부터 시작)
        /// </summary>
        private void ResetGroupIdsForAllModels()
        {
            foreach (var model in _dieModels)
            {
                ResetGroupIdsForModel(model);
            }
        }

        // ====================  파일 목록 관리 이벤트 핸들러 ====================

        /// <summary>
        /// ListBox 더블클릭 시 파일 열기
        /// </summary>
        private void ListBox_DieMapFiles_DoubleClick(object sender, EventArgs e)
        {
            if (listBox_DieMapFiles.SelectedIndex < 0)
                return;

            string selectedFileName = listBox_DieMapFiles.SelectedItem.ToString();
            string selectedFilePath = Path.Combine(_dieMapFolderPath, selectedFileName);

            LoadDieMapFile(selectedFilePath);
        }

        /// <summary>
        /// 새 파일 생성 버튼 클릭
        /// </summary>
        private async void Btn_NewFile_Click(object sender, EventArgs e)
        {
            // 현재 파일 수정 여부 확인
            if (_isModified)
            {
                bool result = await MessageManager.ShowDialogAsync("There are unsaved changes.\nDo you want to save?");

                if (result)
                    Btn_SaveMap_Click(null, null);
                else
                {
                    // 사용자가 "아니오"를 선택한 경우: 계속 진행 (저장하지 않음)
                }
            }

            // 새 파일명 입력받기
            string fileName = PromptForFileName("Enter new DieMap file name");
            if (string.IsNullOrWhiteSpace(fileName))
                return;

            // 메모리 초기화
            _currentRecipe = new DieMapRecipe { Name = fileName };
            _currentFilePath = Path.Combine(_dieMapFolderPath, fileName.EndsWith(".dmr") ? fileName : fileName + ".dmr");
            _isModified = false;
            _currentGroupId = 1;
            _selectedModelIndex = 0;
            _selectedGroupIndex = 0;

            // Model과 Group 초기화
            _dieModels.Clear();
            DieModel initialModel = new DieModel(0, "Model 1");
            DieGroup initialGroup = new DieGroup(0, "Group1");
            initialModel.Groups.Add(initialGroup);
            _dieModels.Add(initialModel);
            _dieGroups = initialModel.Groups;

            // UI 초기화
            nud_ModelCount.Value = _dieModels.Count;
            UpdateModelSettingsGrid();
            RefreshGroupListBox();
            //  Model의 DieLayouts 전달
            UpdateDieLayoutGrid(initialGroup, initialModel);
            UpdateGroupSettingsGrid();
            panel_DieMap.Invalidate();

            // 타이틀 업데이트
            UpdateWindowTitle(fileName);

            RefreshFileList();
        }

        /// <summary>
        /// 파일 열기 버튼 클릭
        /// </summary>
        private void Btn_OpenFile_Click(object sender, EventArgs e)
        {
            if (listBox_DieMapFiles.SelectedIndex < 0)
            {
                MessageManager.ShowNotice(EMessageType.NOTICE, "Select a file to open");
                return;
            }

            ListBox_DieMapFiles_DoubleClick(null, null);
        }

        /// <summary>
        /// 다른 이름으로 저장 버튼 클릭
        /// </summary>
        private async void Btn_SaveAsFile_Click(object sender, EventArgs e)
        {
            string newFileName = PromptForFileName("Enter new file name");
            if (string.IsNullOrWhiteSpace(newFileName))
                return;

            string newFilePath = Path.Combine(
                _dieMapFolderPath,
                newFileName.EndsWith(".dmr") ? newFileName : newFileName + ".dmr");

            // 파일 중복 확인
            if (File.Exists(newFilePath))
            {
                bool result = await MessageManager.ShowDialogAsync(
                    $"'{Path.GetFileName(newFilePath)}' The file already exists.\nDo you want overwrite it?");

                if (!result)
                    return;
            }

            // 저장
            _currentFilePath = newFilePath;
            SaveCurrentMap();

            // UI 업데이트
            UpdateWindowTitle(newFileName);
            RefreshFileList();
        }

        /// <summary>
        /// 파일 삭제 버튼 클릭
        /// </summary>
        private async void Btn_DeleteFile_Click(object sender, EventArgs e)
        {
            if (listBox_DieMapFiles.SelectedIndex < 0)
            {
                MessageManager.ShowNotice(EMessageType.NOTICE, "Select the files to delete.");
                return;
            }

            string fileName = listBox_DieMapFiles.SelectedItem.ToString();
            string filePath = Path.Combine(_dieMapFolderPath, fileName);


            bool result = await MessageManager.ShowDialogAsync(
            $"'{fileName}' Would you like to delete the file(s)?\n\n(This action cannot be undone.)");

            if (result)
            {
                try
                {
                    File.Delete(filePath);
                    RefreshFileList();
                    MessageManager.ShowNotice(EMessageType.NOTICE,
                        $"'{fileName}' The file has been deleted.");
                }
                catch (Exception ex)
                {
                    MessageManager.ShowNotice(EMessageType.WARNING,
                        $"File deletion failed :\n{ex.Message}");
                }
            }
        }

        /// <summary>
        /// 파일 목록 새로고침 버튼 클릭
        /// </summary>
        private void Btn_RefreshList_Click(object sender, EventArgs e)
        {
            RefreshFileList();
        }

        /// <summary>
        /// 파일 목록 ListBox 새로고침
        /// </summary>

        // ==================== Model Settings 관련 메서드 ====================
        /// <summary>
        /// dgv_ModelSettings 컬럼 초기화
        /// </summary>
        private void InitializeModelSettingsGrid()
        {
            dgv_ModelSettings.Rows.Clear();
            dgv_ModelSettings.AllowUserToAddRows = false;
            dgv_ModelSettings.AllowUserToDeleteRows = false;

            // 컬럼 설정 (Designer에서 이미 설정했지만, 명시적으로 재설정)
            if (dgv_ModelSettings.Columns.Count > 0)
            {
                dgv_ModelSettings.Columns[0].HeaderText = "Model";
                dgv_ModelSettings.Columns[1].HeaderText = "Die Count";
                dgv_ModelSettings.Columns[2].HeaderText = "Group Rows";
                dgv_ModelSettings.Columns[3].HeaderText = "Group Cols";
                dgv_ModelSettings.Columns[4].HeaderText = "Info";
            }
        }

        /// <summary>
        /// dgv_ModelSettings를 Model 데이터로 갱신
        /// </summary>
        private void UpdateModelSettingsGrid()
        {
            _isUpdatingModelGrid = true;

            // ===== 선택된 모델 인덱스 저장 =====
            int previousSelectedIndex = _selectedModelIndex;

            dgv_ModelSettings.Rows.Clear();

            for (int i = 0; i < _dieModels.Count; i++)
            {
                DieModel model = _dieModels[i];

                // 각 Model의 정보를 계산 (Model 레벨에서 가져옴)
                int totalDieCount = model.DieCount;
                int groupRowCount = model.ReplicationRows;
                int groupColCount = model.ReplicationCols;

                int rowIndex = dgv_ModelSettings.Rows.Add();
                dgv_ModelSettings.Rows[rowIndex].Cells[0].Value = $"Model {i + 1}";
                dgv_ModelSettings.Rows[rowIndex].Cells[1].Value = totalDieCount;
                dgv_ModelSettings.Rows[rowIndex].Cells[2].Value = groupRowCount;
                dgv_ModelSettings.Rows[rowIndex].Cells[3].Value = groupColCount;
                dgv_ModelSettings.Rows[rowIndex].Cells[4].Value = $"{model.Groups.Count} Group(s)";
            }

            // ===== 이전에 선택되었던 모델 행 다시 선택 =====
            if (previousSelectedIndex >= 0 && previousSelectedIndex < dgv_ModelSettings.Rows.Count)
            {
                //dgv_ModelSettings.ClearSelection();
                dgv_ModelSettings.Rows[previousSelectedIndex].Selected = true;
            }

            _isUpdatingModelGrid = false;
        }

        /// <summary>
        /// dgv_ModelSettings 행 선택 이벤트 처리
        /// </summary>
        private void Dgv_ModelSettings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (_isUpdatingModelGrid || e.RowIndex < 0)
                return;

            _selectedModelIndex = e.RowIndex;

            // 선택된 Model의 Groups로 _dieGroups 업데이트
            if (_selectedModelIndex >= 0 && _selectedModelIndex < _dieModels.Count)
            {
                DieModel selectedModel = _dieModels[_selectedModelIndex];
                _dieGroups = selectedModel.Groups;
                _selectedGroupIndex = 0;

                // 첫 번째 Group으로 UI 업데이트
                if (_dieGroups.Count > 0)
                {
                    DieGroup selectedGroup = _dieGroups[0];

                    //  UI 컨트롤 갱신 - Model 레벨의 값 사용
                    nud_DieCount.Value = selectedModel.DieCount;
                    nud_RepRows.Value = selectedModel.ReplicationRows;
                    nud_RepCols.Value = selectedModel.ReplicationCols;

                    //  DataGridView 갱신 - Model 전달
                    UpdateDieLayoutGrid(selectedGroup, selectedModel);
                    UpdateGroupSettingsGrid();

                    // 그룹 선택
                    if (dgv_RepRows.Rows.Count > 0)
                    {
                        //dgv_RepRows.ClearSelection();
                        dgv_RepRows.Rows[0].Selected = true;
                    }

                    // Canvas 갱신
                    panel_DieMap.Invalidate();
                }
            }
        }

        // ====================  InstanceSettings 초기화 로직 ====================

        /// <summary>
        /// 복제 설정 변경 시 InstanceSettings를 자동으로 생성/삭제
        /// ReplicationRows × ReplicationCols 개의 InstanceSettings 유지
        /// </summary>
        /// <param name="model">대상 DieModel</param>
        /// <param name="newRows">새로운 ReplicationRows 값</param>
        /// <param name="newCols">새로운 ReplicationCols 값</param>
        private void InitializeInstanceSettings(DieModel model, int newRows, int newCols)
        {
            if (model == null || newRows < 1 || newCols < 1)
                return;

            // Row/Col 설정 정규화: ReplicationRows × ReplicationCols 만큼만 존재
            // Case 1: Row가 증가한 경우
            if (newRows > model.ReplicationRows)
            {
                for (int row = model.ReplicationRows; row < newRows; row++)
                {
                    model.RowSettings.Add(new RowInstanceSettings(row, 10f));
                }
            }
            // Case 2: Row가 감소한 경우
            else if (newRows < model.ReplicationRows)
            {
                while (model.RowSettings.Count > newRows)
                {
                    model.RowSettings.RemoveAt(model.RowSettings.Count - 1);
                }
            }

            // Case 3: Col이 증가한 경우
            if (newCols > model.ReplicationCols)
            {
                for (int col = model.ReplicationCols; col < newCols; col++)
                {
                    model.ColSettings.Add(new ColInstanceSettings(col, 10f));
                }
            }
            // Case 4: Col이 감소한 경우
            else if (newCols < model.ReplicationCols)
            {
                while (model.ColSettings.Count > newCols)
                {
                    model.ColSettings.RemoveAt(model.ColSettings.Count - 1);
                }
            }

            // ReplicationRows와 ReplicationCols 업데이트
            model.ReplicationRows = newRows;
            model.ReplicationCols = newCols;

            _isModified = true;

            //  절대 좌표 캐시 무효화
            InvalidateDieBoundingBoxCache();
        }

        /// <summary>
        /// nud_RepRows ValueChanged 이벤트
        /// </summary>
        private void Nud_RepRows_ValueChanged(object sender, EventArgs e)
        {
            //if (_isUpdatingUI || _selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
            //    return;

            //try
            //{
            //    DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];
            //    int newRows = (int)nud_RepRows.Value;
            //    int currentCols = selectedGroup.ReplicationCols;

            //    // InstanceSettings 초기화
            //    InitializeInstanceSettings(selectedGroup, newRows, currentCols);

            //    // UI 업데이트
            //    UpdateGroupSettingsGrid();
            //    panel_DieMap.Invalidate();
            //}
            //catch (Exception ex)
            //{
            //    MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating replication rows: {ex.Message}");
            //}
        }

        /// <summary>
        /// nud_RepCols ValueChanged 이벤트
        /// </summary>
        private void Nud_RepCols_ValueChanged(object sender, EventArgs e)
        {
            //if (_isUpdatingUI || _selectedGroupIndex < 0 || _selectedGroupIndex >= _dieGroups.Count)
            //    return;

            //try
            //{
            //    DieGroup selectedGroup = _dieGroups[_selectedGroupIndex];
            //    int currentRows = selectedGroup.ReplicationRows;
            //    int newCols = (int)nud_RepCols.Value;

            //    // InstanceSettings 초기화
            //    InitializeInstanceSettings(selectedGroup, currentRows, newCols);

            //    // UI 업데이트
            //    UpdateGroupSettingsGrid();
            //    panel_DieMap.Invalidate();
            //}
            //catch (Exception ex)
            //{
            //    MessageManager.ShowNotice(EMessageType.ERROR, $"Error updating replication cols: {ex.Message}");
            //}
        }

        /// <summary>
        /// RefreshFileList
        /// </summary>
        private void RefreshFileList()
        {
            listBox_DieMapFiles.Items.Clear();

            try
            {
                EnsureDieMapFolderExists();

                if (Directory.Exists(_dieMapFolderPath))
                {
                    string[] files = Directory.GetFiles(_dieMapFolderPath, "*.dmr");
                    Array.Sort(files);  // 파일명 정렬

                    foreach (string file in files)
                    {
                        listBox_DieMapFiles.Items.Add(Path.GetFileName(file));
                    }
                }
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, $"파일 목록 로드 실패:\n{ex.Message}");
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

        /// <summary>
        /// dgv_DieLayout의 복사/붙여넣기 기능을 구현하는 KeyDown 이벤트 핸들러
        /// </summary>
        private void Dgv_DieLayout_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl+C: 선택된 셀 복사
            if (e.Control && e.KeyCode == Keys.C)
            {
                e.Handled = true;
                CopyCellsToClipboard(dgv_DieLayout);
            }
            // Ctrl+V: 클립보드에서 붙여넣기
            else if (e.Control && e.KeyCode == Keys.V)
            {
                e.Handled = true;
                PasteCellsFromClipboard(dgv_DieLayout);
            }
        }

        /// <summary>
        /// dgv_RepRows의 복사/붙여넣기 기능을 구현하는 KeyDown 이벤트 핸들러
        /// </summary>
        private void Dgv_RepRows_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl+C: 선택된 셀 복사
            if (e.Control && e.KeyCode == Keys.C)
            {
                e.Handled = true;
                CopyCellsToClipboard(dgv_RepRows);
            }
            // Ctrl+V: 클립보드에서 붙여넣기
            else if (e.Control && e.KeyCode == Keys.V)
            {
                e.Handled = true;
                PasteCellsFromClipboard(dgv_RepRows);
            }
        }

        /// <summary>
        /// dgv_RepCols의 복사/붙여넣기 기능을 구현하는 KeyDown 이벤트 핸들러
        /// </summary>
        private void Dgv_RepCols_KeyDown(object sender, KeyEventArgs e)
        {
            // Ctrl+C: 선택된 셀 복사
            if (e.Control && e.KeyCode == Keys.C)
            {
                e.Handled = true;
                CopyCellsToClipboard(dgv_RepCols);
            }
            // Ctrl+V: 클립보드에서 붙여넣기
            else if (e.Control && e.KeyCode == Keys.V)
            {
                e.Handled = true;
                PasteCellsFromClipboard(dgv_RepCols);
            }
        }

        /// <summary>
        /// DataGridView의 선택된 셀들을 클립보드에 복사
        /// </summary>
        private void CopyCellsToClipboard(DataGridView dgv)
        {
            try
            {
                // 선택된 셀이 없으면 반환
                if (dgv.SelectedCells.Count == 0)
                    return;

                // 선택된 셀들의 범위를 찾기
                int minRow = dgv.Rows.Count;
                int maxRow = -1;
                int minCol = dgv.Columns.Count;
                int maxCol = -1;

                foreach (DataGridViewCell cell in dgv.SelectedCells)
                {
                    minRow = Math.Min(minRow, cell.RowIndex);
                    maxRow = Math.Max(maxRow, cell.RowIndex);
                    minCol = Math.Min(minCol, cell.ColumnIndex);
                    maxCol = Math.Max(maxCol, cell.ColumnIndex);
                }

                // StringBuilder를 사용해서 탭으로 구분된 문자열 생성
                StringBuilder sb = new StringBuilder();

                for (int row = minRow; row <= maxRow; row++)
                {
                    for (int col = minCol; col <= maxCol; col++)
                    {
                        // ReadOnly 열은 복사하지 않음 (Index 열)
                        if (dgv.Columns[col].ReadOnly)
                            continue;

                        var cell = dgv.Rows[row].Cells[col];
                        string value = cell.Value?.ToString() ?? "";
                        sb.Append(value);

                        // 마지막 열이 아니면 탭 추가
                        if (col < maxCol)
                            sb.Append("\t");
                    }
                    sb.AppendLine();
                }

                // 클립보드에 복사
                if (sb.Length > 0)
                {
                    Clipboard.SetText(sb.ToString());         
                }
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, $"Copy failed:\n{ex.Message}");
            }
        }

        /// <summary>
        /// 클립보드에서 붙여넣기 (활성화된 셀부터 시작)
        /// </summary>
        private void PasteCellsFromClipboard(DataGridView dgv)
        {
            try
            {
                // 현재 선택된 셀 가져오기
                if (dgv.SelectedCells.Count == 0)
                    return;

                DataGridViewCell startCell = dgv.SelectedCells[0];
                int startRow = startCell.RowIndex;
                int startCol = startCell.ColumnIndex;

                // ReadOnly 열에는 붙여넣기 불가
                if (dgv.Columns[startCol].ReadOnly)
                {
                    MessageManager.ShowNotice(EMessageType.NOTICE, "Cannot paste into read-only column.");
                    return;
                }

                // 클립보드에서 텍스트 가져오기
                string clipboardText = Clipboard.GetText();
                if (string.IsNullOrEmpty(clipboardText))
                    return;

                string[] lines = clipboardText.Split(new[] { "\r\n", "\r", "\n" }, StringSplitOptions.RemoveEmptyEntries);

                // 붙여넣기 진행
                for (int lineIndex = 0; lineIndex < lines.Length; lineIndex++)
                {
                    int currentRow = startRow + lineIndex;
                    if (currentRow >= dgv.Rows.Count)
                        break;

                    string[] values = lines[lineIndex].Split('\t');

                    for (int colIndex = 0; colIndex < values.Length; colIndex++)
                    {
                        int currentCol = startCol + colIndex;
                        if (currentCol >= dgv.Columns.Count)
                            break;

                        // ReadOnly 열은 스킵
                        if (dgv.Columns[currentCol].ReadOnly)
                            continue;

                        try
                        {
                            // 값 유효성 검사 (숫자 필드인 경우)
                            string value = values[colIndex].Trim();

                            // PosX, PosY, Width, Height는 float 타입
                            if (currentCol > 0) // Index 제외
                            {
                                if (float.TryParse(value, out float floatValue))
                                {
                                    dgv.Rows[currentRow].Cells[currentCol].Value = floatValue.ToString("F3");
                                }
                                else
                                {
                                    MessageManager.ShowNotice(EMessageType.WARNING,
                                        $"Row {currentRow + 1}: Invalid numeric value '{value}'");
                                }
                            }
                            else
                            {
                                dgv.Rows[currentRow].Cells[currentCol].Value = value;
                            }
                        }
                        catch (Exception ex)
                        {
                            MessageManager.ShowNotice(EMessageType.WARNING,
                                $"Paste error at Row {currentRow + 1}, Col {currentCol + 1}:\n{ex.Message}");
                        }
                    }
                }     
            }
            catch (Exception ex)
            {
                MessageManager.ShowNotice(EMessageType.WARNING, $"Paste failed:\n{ex.Message}");
            }
        }
    }
}

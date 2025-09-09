using SwComponent;
using SwUtil.Files;
using System.Collections.Generic;

namespace SW25.Files
{
    public enum EPadTarget
    {
        MIN,
        MAX,
        AVG,
    }

    public enum EDirection
    {
        FORWARD,
        BACKWARD,
        BOTH,
    }

    public struct TMeasurePoint
    {
        /// <summary>
        /// 해당 포인트의 ID 
        /// UI상에서의 X좌표 + Y좌표 (300240)
        /// </summary>
        public string ID;
        /// <summary>
        /// UI 상에서 X좌표
        /// </summary>
        public int uiX;
        /// <summary>
        /// UI 상에서 Y좌표
        /// </summary>
        public int uiY;
        /// <summary>
        /// 실제 X축의 좌표
        /// </summary>
        public double axX;
        /// <summary>
        /// 실제 Y축의 좌표
        /// </summary>
        public double axY;
    }

    public struct TRecipeSegment
    {
        /// <summary>
        /// 세그먼트 사용유무
        /// </summary>
        public bool Use;
        /// <summary>
        /// 세그먼트 시작 포지션 (테이블축) [mm]
        /// </summary>
        public double Start;
        /// <summary>
        /// 세그먼트 종료 포지션 (테이블축) [mm]
        /// </summary>
        public double End;
    }

    public struct TMeasureSegment
    {
        /// <summary>
        /// 세그먼트 개수
        /// </summary>
        public int Count;
        /// <summary>
        /// 세그먼트의 높이 [mm]
        /// </summary>
        public double Height;
        /// <summary>
        /// 세그먼트간 사이 거리 [mm]
        /// </summary>
        public double GapHeight;
        /// <summary>
        /// 첫번째 세그먼트 시작 위치 (테이블축) [mm]
        /// </summary>
        public double StartPos;
        /// <summary>
        /// 측정시 세그먼트 내부의 버리는 값 [mm]
        /// </summary>
        public double MeasureGap;
        /// <summary>
        /// 측정시 세그먼트 내부의 실제 측정 거리 [mm]
        /// </summary>
        public double MeasureRange;
        /// <summary>
        /// 세그먼트 배열 (사용유무 및 각 세그먼트별 시작위치)
        /// 크기는 갯수
        /// </summary>
        public TRecipeSegment[] Segments;
    }

    public struct TPadGrdParameter
    {
        public double AirDepth;
        public double AirCycle;
        public double SplLoad;
        public EPadTarget TargetType;
        public EDirection Direction;
        public int Spindle;
        public double Table;
        public double Depth;
        public int Spark;
        public int LoopCnt;
    }

    public class Recipe
    {
        public string Group { get; set; }
        public string Name { get; set; }

        public double Width { get; set; }
        public double Height { get; set; }

        public TPadGrdParameter PadPara { get; set; } = new TPadGrdParameter();

        /// <summary>
        /// Before 측정 포인트 
        /// Key는 테이블축 포지션
        /// Value는 해당포지션에 속한 측정 포인트들
        /// </summary>
        public SortedDictionary<double, List<MeaPoint>> BfPoints { get; set; }
        /// <summary>
        /// After 측정 포인트 
        /// Key는 테이블축 포지션
        /// Value는 해당포지션에 속한 측정 포인트들
        /// </summary>
        public SortedDictionary<double, List<MeaPoint>> AfPoints { get; set; }
        /// <summary>
        /// 레이저 세그먼트 데이터
        /// </summary>
        public TMeasureSegment Segment;
        /// <summary>
        /// 레이저 헤드 갯수
        /// </summary>
        public bool[] LaserHead = new bool[Globals.LASER_HEAD_COUNT];

        /// <summary>
        /// 그라인딩시 시작높이 계산에 사용되는 측정기  true:프로브  false:레이저
        /// </summary>
        public bool IsProbe { get; set; }

        public Recipe()
        {
            BfPoints = new SortedDictionary<double, List<MeaPoint>>();
            AfPoints = new SortedDictionary<double, List<MeaPoint>>();
            Segment = new TMeasureSegment();
        }

        public Recipe(string group, string name) : this()
        {
            Group = group;
            Name = name;
        }

        public void Save()
        {
            string path = $"{Paths.RECIPE}{Group}\\{Name}.rcp";
            var json = new JsonFileSerializer<Recipe>();
            json.Save(path, this);
        }

        public void Load(string group, string name)
        {
            string path = $"{Paths.RECIPE}{group}\\{name}.rcp";
            var serializer = new JsonFileSerializer<Recipe>();
            var loaded = serializer.Load(path);
            this.CopyFieldsAndPropertiesFrom(loaded); // 자동 복사
        }
    }
}

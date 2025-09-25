using SwComponent;
using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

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
        /// 자재 중앙에서 첫번째 세그먼트 시작 까지 거리 [mm]
        /// </summary>
        public double StartOffset;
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

    public class Recipe
    {
        public string Group { get; set; }
        public string Name { get; set; }

        public double Width { get; set; }
        public double Height { get; set; }

        public GrindParm[] Parm { get; set; } = new GrindParm[Globals.GRINDING_PARA_COUNT];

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

        public SortedDictionary<double, List<MeaPoint>> StepPoints { get; set; }

        #region Laser

        /// <summary>
        /// Before 측정값에서 상위 선택한 갯수
        /// 해당 개수만큼 Step에 적용
        /// </summary>
        public int TopCount { get; set; }
        /// <summary>
        /// Before 측정값에서 하위 선택한 갯수
        /// 해당 개수만큼 Step에 적용
        /// </summary>
        public int BottomCount { get; set; }

        /// <summary>
        /// 레이저 세그먼트 데이터
        /// </summary>
        public TMeasureSegment Segment;
        /// <summary>
        /// 레이저 헤드 갯수
        /// </summary>
        public bool[] LaserHead = new bool[Globals.LASER_HEAD_COUNT];

        #endregion


        /// <summary>
        /// 그라인딩시 시작높이 계산에 사용되는 측정기  true:프로브  false:레이저
        /// </summary>
        public bool IsProbe { get; set; } = true;
        /// <summary>
        /// 그라인딩 이후 휠로스를 시작높이에 적용할지 판단
        /// </summary>
        public bool IsWhlLoss { get; set; } = false;

        /// <summary>
        /// 첫번째 그라인딩시 휠 닿는 높이 검출 사용여부
        /// </summary>
        public bool IsContactFirst { get; set; } = false;
        /// <summary>
        /// 스탭마다 휠 닿는 높이 검출 사용여부
        /// </summary>
        public bool IsContactStep { get; set; } = false;




        public Recipe()
        {
            for (int i = 0; i < Globals.GRINDING_PARA_COUNT; i++)
            {
                Parm[i] = new GrindParm();
            }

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

        public void Load()
        {
            Load(Group, Name);
        }

        public void Load(string group, string name)
        {
            string path = $"{Paths.RECIPE}{group}\\{name}.rcp";
            var serializer = new JsonFileSerializer<Recipe>();
            var loaded = serializer.Load(path);
            this.CopyFieldsAndPropertiesFrom(loaded); // 자동 복사

            Group = group;
            Name = name;
        }

        public bool ExistImage()
        {
            string path = GetImagePath();
            return File.Exists(path);
        }

        public string GetImagePath()
        {
            return $"{Paths.RECIPE}{Group}\\{Name}.png";
        }

        public void CopyPoints(EMeasureType src, EMeasureType dst)
        {
            if (src == dst) return;

            if (src == EMeasureType.BEFORE && dst == EMeasureType.AFTER)
            {
                AfPoints = new SortedDictionary<double, List<MeaPoint>>(
                    BfPoints.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Select(p => p.Clone()).ToList()));
            }
            else if (src == EMeasureType.AFTER && dst == EMeasureType.BEFORE)
            {
                BfPoints = new SortedDictionary<double, List<MeaPoint>>(
                        AfPoints.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.Select(p => p.Clone()).ToList()));
            }
        }

        public void CalcStepPoints()
        {
            StepPoints = new SortedDictionary<double, List<MeaPoint>>();
            // 모든 MeaPoint를 평탄화
            var allPoints = BfPoints.Values.SelectMany(list => list).ToList();
            if (allPoints.Count == 0)
                return;
            // 값 기준 정렬
            var ordered = allPoints.OrderBy(p => p.Value).ToList();
            // 하위 10개
            var bottom = ordered.Take(BottomCount).Select(p => p.Clone()).ToList();
            // 상위 10개
            var top = ordered.Reverse<MeaPoint>().Take(TopCount).Select(p => p.Clone()).ToList();

            // 4) ID 기준 중복 제거 (상/하위 합칠 때)
            var seen = new HashSet<string>(StringComparer.Ordinal);
            var merged = new List<MeaPoint>(BottomCount + TopCount);

            // 하위 먼저
            foreach (var p in bottom)
                if (seen.Add(p.ID)) merged.Add(p.Clone());

            // 상위 다음
            foreach (var p in top)
                if (seen.Add(p.ID)) merged.Add(p.Clone());

            // 5) Y(Offset.Y) 기준으로 그룹화하여 StepPoints에 저장
            foreach (var pt in merged)
            {
                double key = pt.Offset.Y;
                // 키 없을 때 리스트 생성
                if (!StepPoints.ContainsKey(key))
                    StepPoints[key] = new List<MeaPoint>();

                // 같은 Y 그룹 내에서도 ID 중복 방지
                var list = StepPoints[key];
                if (!list.Any(x => x.ID == pt.ID))
                    list.Add(pt);
            }
        }
    }
}

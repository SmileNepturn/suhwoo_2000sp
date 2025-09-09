using SW25.Files;
using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Linq;

namespace SW25
{
    public enum EMeasureType
    {
        BEFORE,
        AFTER,
        STEP
    }

    public enum EMeasureTbl
    {
        LEFT1_TOP,
        LEFT2_TOP,
        CENTER_TOP,
        RIGHT2_TOP,
        RIGHT1_TOP,
        RIGHT1_BTM,
        RIGHT2_BTM,
        CENTER_BTM,
        LEFT2_BTM,
        LEFT1_BTM,

        END,
    }

    /// <summary>
    /// 그라인딩(휠)/드레싱/테이블그라인딩 시 사용하는 파라메터 양식
    /// </summary>
    public class GrindParm
    {
        /// <summary>
        /// 해당 스탭 사용 유무
        /// </summary>
        public bool Use = true;
        /// <summary>
        /// 그라인딩 양 [mm]
        /// </summary>
        public double Depth;
        /// <summary>
        /// 그라인딩 사이클 양 [mm]
        /// </summary>
        public double Cycle;
        /// <summary>
        /// 스핀들 속도 [rpm]
        /// </summary>
        public int Spindle;
        /// <summary>
        /// 테이블 속도 [mm/s]
        /// </summary>
        public double Table;
        /// <summary>
        /// 그라인딩 현재 진행 횟수
        /// </summary>
        public int Index = 0;
        /// <summary>
        /// 그라인딩 총 진행 횟수
        /// </summary>
        public int Count = 0;
        /// <summary>
        /// 테이블 시작 포지션
        /// </summary>
        public double StartPos;
        /// <summary>
        /// 테이블 종료 포지션
        /// </summary>
        public double EndPos;
    }

    public struct TProbeValue
    {
        /// <summary>
        /// 기준 테이블 레퍼런스 키:테이블 Y좌표  값:테이블 측정값
        /// </summary>
        public Dictionary<double, double> Ref;
        /// <summary>
        /// 프로브의 측정 값,  키:측정위치ID  값:프로브측정값
        /// </summary>
        public Dictionary<string, double> Values;
        /// <summary>
        /// 프로브의 두께 값(테이블값과 계산한 순수두께),  키:측정위치ID  값:자재두께
        /// </summary>
        public Dictionary<string, double> Thickness;
        /// <summary>
        /// 두께의 최소값
        /// </summary>
        public double Min;
        /// <summary>
        /// 두께의 최대값
        /// </summary>
        public double Max;
        /// <summary>
        /// 두께의 평균값
        /// </summary>
        public double Avg;
    }

    public struct TMesureResult
    {
        public double Min;
        public double Max;
        public double Avg;
    }

    public class DataGrind
    {
        public bool IsMeca = false;

        public bool IsInitDrs = true;
        public string StripID;
        /// <summary>
        /// 프로브 측정값 기준으로 툴세터와 테이블의 차이값 [mm]
        /// </summary>
        public double GapTs2Tbl = 0;
        /// <summary>
        /// 프로브 측정값 기준으로 툴세터와 드레셔의 차이값 [mm]
        /// </summary>
        public double GapTs2Drs = 0;

        /// <summary>
        /// 그라인딩 혹은 드레싱 현재 진행중인 스탭 번호
        /// </summary>
        public int CurrentStep;
        /// <summary>
        /// 그라인딩 혹은 드레싱 중 사이클 횟수
        /// </summary>
        public int CycleCount;
        /// <summary>
        /// 그라인딩 혹은 드레싱 중 사이클 총횟수
        /// </summary>
        public int CycleTotalCount;
        /// <summary>
        /// 패드 그라인딩이 진행된 횟수 (1부터 시작)
        /// </summary>
        public int PadGrindCount;
        /// <summary>
        /// 패드 그라인딩 시 반복중 현재 인덱스
        /// </summary>
        public int PadLoopIndex;
        /// <summary>
        /// 패드 그라인딩 시 총 반복 횟수
        /// </summary>
        public int PadLoopCount;
        /// <summary>
        /// 그라인딩시 스파크 현재 횟수
        /// </summary>
        public int SparkIndex;
        /// <summary>
        /// 대표 두께 이전값 [mm]
        /// </summary>
        public double StdThicknessPre = 0;
        /// <summary>
        /// 그랑인딩 동작전 측정한 값중 대표값 [mm]
        /// </summary>
        public double StdThickness = 0;

        public bool IsContinue;
        public bool IsFinish;

        public DateTime WarmUpStart = DateTime.MinValue;
        /// <summary>
        /// 웜업 완료 시간
        /// </summary>
        public DateTime WarmUpTarget = DateTime.MinValue;
        /// <summary>
        /// 테이블 10포인트 이전 프로브값
        /// </summary>
        public Dictionary<EMeasureTbl, double> TblValueBf;
        /// <summary>
        /// 테이블 10포인트 현재 프로브값
        /// </summary>
        public Dictionary<EMeasureTbl, double> TblValueAf;
        /// <summary>
        /// 프로브 측정 데이터  키:측정키  값:해당측정시점의 데이터
        /// </summary>
        public Dictionary<string, TProbeValue> PrbData;
        /// <summary>
        /// 측정 값들의 키값
        /// </summary>
        public List<string> MeaKey = new List<string>();
        #region Laser
        public Dictionary<string, TMesureResult[]> LsrThicknessArray;
        public Dictionary<string, TMesureResult> LsrThickness;
        private List<string> _lsrInsertOrder = new List<string>();
        /// <summary>
        /// 레이저 측정 데이터. Key는 레이저 측정 시점, ex)BEFORE/AFTER/MEASURE01/MEASURE02...
        /// 하위 int 키는 헤드번호
        /// </summary>
        public Dictionary<string, SortedDictionary<int, THeadData>> LsrData = new Dictionary<string, SortedDictionary<int, THeadData>>();
        
        /// <summary>
        /// 레이저 필터 클래스
        /// </summary>
        public Filter LsrFilter = new Filter();
        #endregion

        #region Table
        public int[] TblGrdCount = new int[Globals.TGRINDING_PARA_COUNT];
        public int[] TblDrsCount = new int[Globals.DRESSING_PARA_COUNT];
        #endregion

        /// <summary>
        /// 장비에서 사용하는 메인 레시피
        /// </summary>
        public Recipe Recipe = new Recipe();
        public Wheel Wheel = new Wheel();
        public Wheel Pad = new Wheel();

        public DataGrind()
        {
            PrbData = new Dictionary<string, TProbeValue>();
            LsrThicknessArray = new Dictionary<string, TMesureResult[]>();
            LsrThickness = new Dictionary<string, TMesureResult>();
            TblValueBf = new Dictionary<EMeasureTbl, double>();
            TblValueAf = new Dictionary<EMeasureTbl, double>();
        }

        /// <summary>
        /// 테이블 상단과 하단의 높이차를 계산후 출력(값은 절대값으로 변환) [mm]
        /// </summary>
        /// <returns></returns>
        public double GetTblTTV()
        {
            return Math.Abs(SwMath.Sub(TblValueAf[EMeasureTbl.CENTER_TOP], TblValueAf[EMeasureTbl.CENTER_BTM]));
        }

        /// <summary>
        /// 측정 데이터 초기화
        /// 테이블 측정 컬럼 기준으로 배열 생성
        /// </summary>
        /// <param name="type"></param>
        /// <param name="columnCount"></param>
        public void InitProbeData(string key)
        {
            if (!MeaKey.Contains(key))
                MeaKey.Add(key);
            PrbData[key] = new TProbeValue
            {
                Min = 999,
                Ref = new Dictionary<double, double>(),
                Values = new Dictionary<string, double>(),
                Thickness = new Dictionary<string, double>(),
            };
        }

        /// <summary>
        /// 측정 데이터 테이블 레퍼런스 등록
        /// </summary>
        /// <param name="type"></param>
        /// <param name="columnIndex"></param>
        /// <param name="value"></param>
        public void SetMeaRef(string key, double yPos, double value)
        {
            PrbData[key].Ref[yPos] = value;
        }

        /// <summary>
        /// 측정 데이테 자재 두께 등록
        /// </summary>
        /// <param name="type"></param>
        /// <param name="columnIndex"></param>
        /// <param name="value"></param>
        public void SetMeaVal(string key, double yPos, string id, double value)
        {
            var temp = PrbData[key];

            // 2) 값/두께 저장
            temp.Values[id] = value;
            double tbl = temp.Ref[yPos];
            double val = SwMath.Sub(value, tbl);
            temp.Thickness[id] = val;

            // 전체 Min / Max / Avg 계산
            double min = double.MaxValue;
            double max = double.MinValue;
            double sum = 0;
            int count = 0;

            foreach (var dic in temp.Thickness.Values)
            {
                if (dic < min) min = dic;
                if (dic > max) max = dic;
                sum += dic;
                count++;
            }

            temp.Min = min;
            temp.Max = max;
            temp.Avg = SwMath.Div(sum, count);
            PrbData[key] = temp;
        }

        /// <summary>
        /// 테이블 레퍼런스 값 반환 [mm]
        /// </summary>
        /// <param name="type"></param>
        /// <param name="columnIndex"></param>
        /// <returns></returns>
        public double GetProbeRef(string key, double yPos)
        {
            return PrbData[key].Ref[yPos];
        }

        /// <summary>
        /// 자재 측정값(프로브값) 반환 [mm]
        /// id로 검색시 첫번째 검색되는 값 반환
        /// </summary>
        /// <param name="id"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public double GetProbeVal(string key, string id)
        {
            if (PrbData == null)
                return 0;

            if (!PrbData.TryGetValue(key, out var probe))
                return 0;

            foreach (var item in probe.Values)
            {
                if (item.Key.Contains(id))
                    return item.Value; // 첫 발견값 반환
            }

            return 0;
        }

        /// <summary>
        /// 자재 두께값(테이블을 뺀값) 반환 [mm]
        /// id로 검색시 첫번째 검색되는 값 반환
        /// </summary>
        /// <param name="id"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public double GetProbeThickness(string key, string id)
        {
            if (PrbData == null)
                return 0;

            if (!PrbData.TryGetValue(key, out var probe))
                return 0;

            foreach (var item in probe.Thickness)
            {
                if (item.Key.Contains(id))
                    return item.Value; // 첫 발견값 반환
            }

            return 0;
        }

        /// <summary>
        /// Before측정시 혹은 새로운 자재 측정시 초기화
        /// </summary>
        public void InitLaserData()
        {
            LsrData.Clear();
            LsrThickness.Clear();
            LsrThicknessArray.Clear();
            _lsrInsertOrder.Clear();
        }

        /// <summary>
        /// 레이저 측정값 획득 전 데이터 초기화
        /// </summary>
        /// <param name="key"></param>
        /// <param name="cnt"></param>
        public void InitLaserData(string key, int cnt)
        {
            if (!MeaKey.Contains(key))
                MeaKey.Add(key);

            LsrData[key] = new SortedDictionary<int, THeadData>();
            for (int i = 0; i < Globals.LASER_HEAD_COUNT; i++)
            {
                LsrData[key].Add(i, new THeadData
                {
                    IsUse = Recipe.LaserHead[i],
                    Datas = new TLaserPoint[cnt],
                    UiTable = new List<double>(),
                    UiStrip = new List<double>(),
                    Results = new TCalcResult[2],
                });
            }
        }

        /// <summary>
        /// 레이저 측정값에서 대표 두께 추출 [mm]
        /// 레퍼런스는 평균값.
        /// 스트립은 최대값.
        /// 헤더중 최대값이 대표두께.
        /// </summary>
        /// <param name="key"></param>
        /// <returns></returns>
        public void SetLaserThickness(string key)
        {
            LsrThicknessArray.Add(key, new TMesureResult[Globals.LASER_HEAD_COUNT]);

            double min = 9999;
            double max = 0;
            double sum = 0;
            int cnt = 0;


            for (int i = 0; i < Globals.LASER_HEAD_COUNT; i++)
            {
                if (LsrData[key][i].IsUse)
                {
                    cnt++;
                    double tbl = LsrData[key][i].Results[0].Avg;
                        min = Math.Min(min, SwMath.Sub(LsrData[key][i].Results[1].Min, tbl));
                        max = Math.Max(max, SwMath.Sub(LsrData[key][i].Results[1].Max, tbl));
                    sum += SwMath.Sub(LsrData[key][i].Results[1].Avg, tbl);
                }
            }

            LsrThickness[key] = new TMesureResult
            {
                Min = min,
                Max = max,
                Avg = SwMath.Div(sum, cnt),
            };
            _lsrInsertOrder.Add(key);
        }

        public TMesureResult GetLaserThicknessPre()
        {
            return LsrThickness[_lsrInsertOrder[_lsrInsertOrder.Count - 2]];
        }

        public TMesureResult GetLaserThickness()
        {
            return LsrThickness[_lsrInsertOrder.Last()];
        }

        public TMesureResult GetLaserThickness(string key)
        {
            return LsrThickness[key];
        }

        public void InitTblData()
        {
            TblValueBf = new Dictionary<EMeasureTbl, double>();
            TblValueBf = TblValueAf.ToDictionary(entry => entry.Key, entry => entry.Value);
            TblValueAf = new Dictionary<EMeasureTbl, double>();
        }

        public void SetTblData(EMeasureTbl point, double val)
        {
            TblValueAf[point] = val;
        }
    }
}

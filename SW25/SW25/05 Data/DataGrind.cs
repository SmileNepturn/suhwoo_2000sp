using SW25.Files;
using SwComponent;
using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Text;

namespace SW25
{
    public enum EMeasureType
    {
        BEFORE,
        AFTER,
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

        #region Pad Parameter
        public EPadTarget TargetType;
        public EDirection Direction;
        public int Spark;
        public int LoopCnt = 1;
        public double AirSplLoad;
        #endregion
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

        /// <summary>
        /// 깊은 복사 메서드
        /// </summary>
        public GrindParm Clone()
        {
            return new GrindParm
            {
                Use = this.Use,
                Depth = this.Depth,
                Cycle = this.Cycle,
                Spindle = this.Spindle,
                Table = this.Table,
                TargetType = this.TargetType,
                Direction = this.Direction,
                Spark = this.Spark,
                LoopCnt = this.LoopCnt,
                AirSplLoad = this.AirSplLoad,
                Index = this.Index,
                Count = this.Count,
                StartPos = this.StartPos,
                EndPos = this.EndPos
            };
        }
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
        /// 프로브의 테이블 포지션
        /// </summary>
        public Dictionary<string, double> TblPosition;
        /// <summary>
        /// 측정시 사용한 테이블 축 포지션 리스트
        /// </summary>
        public List<double> TblPosList;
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
        /// 현재 패드 그라인딩시 사용되는 파라메터
        /// 패드그라인딩 반복 실행시 중간에 값이 바뀌는것 대비
        /// </summary>
        public GrindParm Para = new GrindParm();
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
        /// <summary>
        /// 그라인딩 이후 자재 소모량 [mm]
        /// </summary>
        public double StripLoss = 0;
        /// <summary>
        /// 그라인딩 이후 휠 로스량 [mm]
        /// </summary>
        public double WheelLoss = 0;
        /// <summary>
        /// 패드 그라인딩시 이어서 할지 여부 (대기창에서 사용)
        /// </summary>
        public bool IsContinue;
        /// <summary>
        /// 패드 그라인딩시 종료할지 여부 (대기창에서 사용)
        /// </summary>
        public bool IsFinish;
        /// <summary>
        /// 그라인딩/드레싱 도중 스핀들 커런트 최대 값 [A]
        /// </summary>
        public double SplCurrPeak;
        /// <summary>
        /// 그라인딩/드레싱 도중 스핀들 로드 최대 값 [%]
        /// </summary>
        public double SplLoadPeak;
        /// <summary>
        /// 스핀들 관련 로그를 실시간으로 남길건지 판단
        /// </summary>
        public bool IsSplLog = false;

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
        /// 측정 값들의 키값
        /// </summary>
        public List<string> MeaKey = new List<string>();

        #region Probe
        public string PrbTactTime;

        /// <summary>
        /// 프로브 측정 데이터  키:측정키  값:Raw 데이터
        /// </summary>
        public Dictionary<string, TProbeValue> PrbRaw;
        /// <summary>
        /// 프로브 측정 결과  키:측정키  값:결과 데이터
        /// </summary>
        public Dictionary<string, TMesureResult> PrbResult;
     
        #endregion

        #region Laser
        /// <summary>
        /// 레이저 측정 데이터. Key는 레이저 측정 시점, ex)BEFORE/AFTER/MEASURE01/MEASURE02...
        /// 하위 int 키는 헤드번호
        /// </summary>
        public Dictionary<string, SortedDictionary<int, THeadData>> LsrRaw;
        /// <summary>
        /// 레이저 헤드별 결과
        /// </summary>
        public Dictionary<string, TMesureResult[]> LsrResultArray;
        /// <summary>
        /// 레이저 통합 결과
        /// </summary>
        public Dictionary<string, TMesureResult> LsrResult;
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
            PrbRaw = new Dictionary<string, TProbeValue>();
            PrbResult = new Dictionary<string, TMesureResult>();
            LsrRaw = new Dictionary<string, SortedDictionary<int, THeadData>>();
            LsrResultArray = new Dictionary<string, TMesureResult[]>();
            LsrResult = new Dictionary<string, TMesureResult>();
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
        /// 측정 완전 초기화 신규자재나 재시작시 진행
        /// </summary>
        /// <param name="type"></param>
        /// <param name="columnCount"></param>
        public void InitPrbData()
        {
            PrbRaw.Clear();
            PrbResult.Clear();
        }

        /// <summary>
        /// 측정 데이터 초기화
        /// 테이블 측정 컬럼 기준으로 배열 생성
        /// </summary>
        /// <param name="type"></param>
        /// <param name="columnCount"></param>
        public void InitPrbData(string key)
        {
            if (!MeaKey.Contains(key))
                MeaKey.Add(key);
            PrbRaw[key] = new TProbeValue
            {
                Ref = new Dictionary<double, double>(),
                Values = new Dictionary<string, double>(),
                Thickness = new Dictionary<string, double>(),
                TblPosition = new Dictionary<string, double>(),
                TblPosList = new List<double>(),
            };

            PrbResult[key] = new TMesureResult
            {
                Min = 9999,
                Max = 0,
            };
        }

        /// <summary>
        /// 측정 데이터 테이블 레퍼런스 등록
        /// </summary>
        /// <param name="type"></param>
        /// <param name="columnIndex"></param>
        /// <param name="value"></param>
        public void SetPrbRef(string key, double yPos, double value)
        {
            PrbRaw[key].Ref[yPos] = value;
        }

        /// <summary>
        /// 측정 데이테 자재 두께 등록
        /// </summary>
        /// <param name="type"></param>
        /// <param name="columnIndex"></param>
        /// <param name="value"></param>
        public void SetPrbVal(string key, double yPos, double xPos, string id, double value)
        {
            var temp = PrbRaw[key];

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
            temp.TblPosition[id] = xPos;

            if (!temp.TblPosList.Contains(xPos))
                temp.TblPosList.Add(xPos);

            PrbRaw[key] = temp;
            PrbResult[key] = new TMesureResult
            {
                Min = min,
                Max = max,
                Avg = Math.Round(SwMath.Div(sum, count), 3),
            };

        }

        /// <summary>
        /// 자재 두께값(테이블을 뺀값) 반환 [mm]
        /// id로 검색시 첫번째 검색되는 값 반환
        /// </summary>
        /// <param name="id"></param>
        /// <param name="id"></param>
        /// <returns></returns>
        public double GetPrbThickness(string key, string id)
        {
            if (PrbRaw == null)
                return 0;

            if (!PrbRaw.TryGetValue(key, out var probe))
                return 0;

            foreach (var item in probe.Thickness)
            {
                if (item.Key.Contains(id))
                    return item.Value; // 첫 발견값 반환
            }

            return 0;
        }

        /// <summary>
        /// 측정 완전 초기화 신규자재나 재시작시 진행
        /// </summary>
        public void InitLsrData()
        {
            LsrRaw.Clear();
            LsrResult.Clear();
            LsrResultArray.Clear();
        }

        /// <summary>
        /// 레이저 측정값 획득 전 데이터 초기화
        /// </summary>
        /// <param name="key"></param>
        /// <param name="cnt"></param>
        public void InitLsrData(string key, int cnt)
        {
            if (!MeaKey.Contains(key))
                MeaKey.Add(key);

            LsrRaw[key] = new SortedDictionary<int, THeadData>();
            for (int i = 0; i < Globals.LASER_HEAD_COUNT; i++)
            {
                LsrRaw[key].Add(i, new THeadData
                {
                    IsUse = Recipe.LaserHead[i],
                    Datas = new TLaserPoint[cnt],
                    UiStrip = new List<double>(),
                    UiFiltered = new List<double>(),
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
            //if (!LsrResultArray.ContainsKey(key))
            //{ LsrResultArray.Add(key, new TMesureResult[Globals.LASER_HEAD_COUNT]); }
            //else
            //{ LsrResultArray[key] = new TMesureResult[Globals.LASER_HEAD_COUNT]; }

            double min = 9999;
            double max = 0;
            double sum = 0;
            int cnt = 0;


            for (int i = 0; i < Globals.LASER_HEAD_COUNT; i++)
            {
                if (LsrRaw[key][i].IsUse)
                {
                    cnt++;
                    double tbl = LsrRaw[key][i].Results[0].Avg;
                        min = Math.Min(min, SwMath.Sub(LsrRaw[key][i].Results[1].Min, tbl));
                        max = Math.Max(max, SwMath.Sub(LsrRaw[key][i].Results[1].Max, tbl));
                    sum += SwMath.Sub(LsrRaw[key][i].Results[1].Avg, tbl);
                }
            }

            LsrResult[key] = new TMesureResult
            {
                Min = min,
                Max = max,
                Avg = SwMath.Div(sum, cnt),
            };
        }

        public TMesureResult GetLaserThickness(string key)
        {
            return LsrResult[key];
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

        public void SaveProbeCSV(string id, string key, SortedDictionary<double, List<MeaPoint>> points)
        {
            if (PrbRaw[key].Thickness.Count <= 0) return;

            List<double> rowList = new List<double>(PrbRaw[key].Ref.Values.ToList());   // 행 리스트
            List<double> colList = new List<double>();  // 열 리스트
            rowList.Sort();
            
            // 열은 포인트들의  X축 옵셋을 다 모아 내림차순 정렬
            foreach (var row in points.Values)
                foreach(var col in row)
                {
                    if (!colList.Contains(col.Offset.X))
                        colList.Add(col.Offset.X);
                }
            colList.Sort(); // 오름차순정렬
            if (!Data.Mst.IsProbeCsvReverse)
            {
                colList.Reverse(); // 내림차순정렬을 위해 반전
            }

            string line = "";
            line += $"Min:{PrbResult[key].Min}mm\r\n";
            line += $"Max:{PrbResult[key].Max}mm\r\n";
            line += $"Avg:{PrbResult[key].Avg}mm\r\n";
            line += $"TTV:{SwMath.Sub(PrbResult[key].Max, PrbResult[key].Min)}mm\r\n";

            // 열 숫자 표시 
            // 장비에 놓인 자재로 표시하기에 우측부터 시작임
            int cnt = colList.Count;
            line += ",";
            for (int i = cnt; i > 0; i--)
            {
                int idx = Data.Mst.IsProbeCsvReverse ? (cnt - i + 1) : i;
                line += $"{idx},";
            }
            line += "\r\n";

            int index = 1;  // 행 숫자 표시
            foreach (var row in points.Values)
            {
                line += $"{index},";
                foreach (var colRef in colList)
                {
                    foreach(var val in row)
                    {
                        if (val.Offset.X == colRef)
                        {
                            line += PrbRaw[key].Thickness[val.ID];
                            break;
                        }                        
                    }
                    line += ",";
                }
                line += "\r\n";
                index++;
            }            

            // Raw데이터 저장 경로
            string path = Path.Combine(Paths.SPC,
                                           Paths.GetDatePath(DateTime.Now),
                                           id,
                                           "Probe",
                                           $"{key}_Data.csv");
            string folder = Path.GetDirectoryName(path);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);
            using (StreamWriter writer = new StreamWriter(path))
            {
                writer.Write(line);
                writer.Close();
                writer.Dispose();
            }
        }

        /// <summary>
        /// 프리필터 결과 데이터 CSV로 저장
        /// </summary>
        /// <param name="datas"></param>
        public void SaveLaserRaw(string id, string key)
        {
            // Raw데이터 및 필터링 데이터 배열 저장
            string path = Path.Combine(Paths.SPC,
                                       Paths.GetDatePath(DateTime.Now),
                                       id,
                                       "Laser",
                                       $"{key}_Data.csv");

            var datas = LsrRaw[key];
            int cnt = datas[0].Datas.Length;
            // 기준이되는 데이터 추출
            TLaserPoint[] stdArr = new TLaserPoint[cnt];
            foreach (var arr in datas.Values)
            {
                if (arr.IsUse)
                {
                    stdArr = arr.Datas;
                    break;
                }
            }

            string folder = Path.GetDirectoryName(path);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            using (StreamWriter writer = new StreamWriter(path))
            {
                StringBuilder data = new StringBuilder();
                data.AppendLine(",,Out1,,,,Out2,,,,Out3,,,");
                data.AppendLine("Segment,No,Out1,Valid,1stPre,2ndPre,Out2,Valid,1stPre,2ndPre,Out3,Valid,1stPre,2ndPre");

                for (int i = 0; i < cnt; i++)
                {
                    int area = stdArr[i].Area;
                    string seg = area == 0 ? "" : (area == -1 ? "Ref" : $"Seg {area}");
                    data.Append($"{seg},{stdArr[i].Index},");
                    for (int j = 0; j < datas.Keys.Count; j++)
                    {
                        TLaserPoint[] arr = datas[j].Datas;
                        data.Append($"{arr[i].Value},{arr[i].IsValid},{arr[i].IsPre1st},{arr[i].IsFilter},");
                    }
                    data.AppendLine();
                }

                writer.Write(data.ToString());
                writer.Close();
                writer.Dispose();
            }
        }

        public void SaveLaserResult(string id, string key)
        {
            string path = Path.Combine(Paths.SPC,
                                       Paths.GetDatePath(DateTime.Now),
                                       id,
                                       "Laser",
                                       $"{key}_Result.csv");
            var datas = LsrRaw[key];
            string folder = Path.GetDirectoryName(path);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            using (StreamWriter writer = new StreamWriter(path))
            {
                StringBuilder text = new StringBuilder();
                text.AppendLine(",Out1,,,,,,,Out2,,,,,,,Out3,,,,,,");
                text.AppendLine("Segment,ND Min,ND Max,Min,Min Probe,Max,Max Porbe,Avg,Count,Result,ND Min,ND Max,Min,Min Probe,Max,Max Porbe,Avg,Count,Result,ND Min,ND Max,Min,Min Probe,Max,Max Porbe,Avg,Count,Result");

                int cnt = datas[0].Results.Length;
                for (int i = 0; i < cnt; i++)
                {
                    string seg = i == 0 ? "Ref" : $"Strip";
                    text.Append($"{seg},");
                    for (int j = 0; j < datas.Keys.Count; j++)
                    {
                        TCalcResult[] arr = datas[j].Results;
                        text.Append($"{arr[i].NDLvMin},{arr[i].NDLvMax},{arr[i].Min},{arr[i].MinPrb},{arr[i].Max},{arr[i].MaxPrb},{arr[i].Avg},{arr[i].Count},{arr[i].Result},");
                    }
                    text.AppendLine();
                }

                writer.Write(text.ToString());

                text.AppendLine();
                text.AppendLine("Out1,Out2,Out3");

                cnt = Math.Max(datas[0].UiStrip.Count, datas[1].UiStrip.Count);
                cnt = Math.Max(cnt, datas[2].UiStrip.Count);

                for (int i = 0; i < cnt; i++)
                {
                    string out1 = i < datas[0].UiStrip.Count ? datas[0].UiStrip[i].ToString() : "";
                    string out2 = i < datas[1].UiStrip.Count ? datas[1].UiStrip[i].ToString() : "";
                    string out3 = i < datas[2].UiStrip.Count ? datas[2].UiStrip[i].ToString() : "";
                    text.AppendLine($"{out1},{out2},{out3}");
                }

                writer.Write(text.ToString());
                writer.Close();
                writer.Dispose();
            }
        }
    }
}

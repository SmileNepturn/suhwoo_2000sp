using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SwTools.Laser
{
    public struct TFilterOption
    {
        /// <summary>
        /// 정규분포 필터링 시 단위 구간의 두께 범위
        /// </summary>
        public double BinRange;
        /// <summary>
        /// 정규분포 필터링 시 BIN 구간 선택 옵션
        /// </summary>
        public EBinSelection BinSelect;
        /// <summary>
        /// 가장 많은 데이터 구간의 데이터 수량 기준, 두 번째 많은 데이터 구간에 포함된 데이터 수 유효 비율
        /// </summary>
        public double Bin2ndDataRate;
        /// <summary>
        /// 변동성 심한 데이터 무효 처리 시 변동 허용 범위 (0~1)
        /// </summary>
        public double PreFilterRange;
        /// <summary>
        /// Pre-Filter 적용 시 연속 안정화 데이터 수량 (2~15)
        /// </summary>
        public int PreFilterNumber;
        /// <summary>
        /// 2중 필터링 적용 시 선 필터링 변동 허용 범위 (0~1)
        /// </summary>
        public double DoublePreFilterRange;
        /// <summary>
        /// 2중 필터링 적용 시 선 필터링 연속 안정화 데이터 수량 (2~15)
        /// </summary>
        public int DoublePreFilterNumber;

        public int MinValidData;
    }

    public class FilterOption
    {
        /// <summary>
        /// 0:Reference  1:Strip
        /// </summary>
        public TFilterOption[] Data { get; set; }

        /// <summary>
        /// 2중 필터링 사용 여부 결정. true:사용  false:미사용
        /// </summary>
        public bool IsDoublePreFilter;
        /// <summary>
        /// 데이터 그룹화 구간 분류 결정방식
        /// </summary>
        public ENdLevelReference NdLevelRef { get; set; }
        /// <summary>
        /// 영역 설정시 테이블레퍼런스의 측정 영역
        /// 테이블 측정포인트에서 ±Area
        /// </summary>
        public double RefArea { get; set; }

        public bool bFwd = true;

        public FilterOption()
        {
            Data = new TFilterOption[2];
            for (int i = 0; i < 2; i++)
            {
                Data[i] = new TFilterOption();
            }
        }
    }

    public class Filter
    {
        /// <summary>
        /// 초기 로우데이터 선별시 계산용 스레드
        /// </summary>
        private Thread _thCalc;

        private bool[] _preFilterResult2;
        private bool[] _preFilterResult;

        public ECalcState State { get; private set; } = ECalcState.NONE;

        public EError Error { get; private set; } = EError.NONE;

        public void Stop()
        {
            if (_thCalc != null)
            {
                _thCalc.Abort();
            }

            State = ECalcState.NONE;
        }

        /// <summary>
        /// Storage 취득 데이터 => 구획별 분할 => 첫 번째 구획(index 0)과 나머지 구획들(index 1 ~ n)의 대표 데이터 분할 연산
        /// Strip 측정 시 일부 Chip 측정 후 (Strip Ref. 데이터)와 (Chip 별 데이터 하나로 취합 후 대표 데이터) 분할하여 연산/저장 방식
        /// 실시간 스트립 두께 측정 시 사용할 목적의 function
        /// </summary>
        /// <returns></returns>
        public EError BeginFiltering(ref TLaserPoint[] data, TSegment[] segments, FilterOption option)
        {
            if (_thCalc != null)
            {
                try
                {
                    _thCalc.Abort();
                }
                catch (Exception ex)
                {
                    Error = EError.CALC_THREAD_ABORT_FAIL;
                    State = ECalcState.ERROR;
                    return Error;
                }
            }

            Error = EError.NONE;
            State = ECalcState.CALCULATING;

            try
            {
                if (segments.Length <= 0)
                {
                    Error = EError.CALC_INVALID_PARMETER;
                    State = ECalcState.ERROR;
                    return Error;
                }
                else
                {
                    //_results = new TCalcResult[segments.Length];
                    //_thCalc = new Thread(() => _dataProcess(ref data, segments, option));
                    _thCalc.Start();
                }
            }
            catch (Exception ex)
            {
                Error = EError.CALC_DATA_PROCESS_THREAD_START_FAIL;
                State = ECalcState.ERROR;
                return Error;
            }

            Error = EError.NONE;
            return Error;
        }

        public  void Process(ref TLaserPoint[] raws, ref TCalcResult[] results, TSegment[] segments, FilterOption option)
        {
            int segCount = segments.Length;
            int segRefIndex = 0;                    // Strip Ref. 세그먼트 인덱스 (= 0)
            int seg1stChipIndex = 1;                // 칩 영역 첫 측정 칩의 세그먼트 인덱스 (= 1)
            int segLastChipIndex = segCount - 1;    // 칩 영역 마지막 측정 칩의 세그먼트 인덱스 (= 맨 마지막 세그먼트의 인덱스)

            List<TLaserPoint> filterFinalList = new List<TLaserPoint>();
            List<TLaserPoint> filter1stList = new List<TLaserPoint>();

            List<TLaserPoint> tempPreList = new List<TLaserPoint>();   // 프리필터시 임시로 담아두는 리스트

            int totalDataCount = 0; // Ref./Target 별 샘플링된 총 데이터 수량

            int dataBegin;
            int dataEnd;
            int dataCount;
            int dataMinCount;

            // 프리필터 결과용 변수 초기화
            _preFilterResult2 = new bool[raws.Length];
            _preFilterResult = new bool[raws.Length];

            for (int seg = 0; seg < segCount; seg++)
            {
                // seg 0 : Strip Ref.
                // seg 1 ~ (segCount - 1) : 측정 가능 첫 칩 ~ 마지막 칩
                int index = (seg == segRefIndex) ? 0 : 1;
                // Raw 데이터 취합 시작 세그먼트인지 여부 여부 => Strip Ref. segment : true, Chip 영역 시작 세그먼트 : true, 그 외 : false
                bool isStartGathering = seg == segRefIndex || seg == seg1stChipIndex;
                // 현재 raw 데이터 세그먼트로 필터링 계산할지(true), 더 취합하여 계산할지(false) 여부
                bool isStartFiltering = seg == segRefIndex || seg == segLastChipIndex;
                // 이중 필터링 사용 시 세그먼트 별로 Pre Data 초기화 필요
                bool isStartPreGathering = option.IsDoublePreFilter && (seg == segRefIndex || seg >= seg1stChipIndex);

                // 1) 데이터 리스트 클리어
                if (isStartGathering || isStartPreGathering)
                {
                    filterFinalList.Clear();
                    filter1stList.Clear();
                    totalDataCount = 0;
                }

                // 2) 데이터 수량 조건 체크
                dataBegin = option.bFwd ? segments[seg].Begin : raws.Length - segments[seg].End;
                dataEnd = option.bFwd ? segments[seg].End : raws.Length - segments[seg].Begin;
                dataCount = segments[seg].Count;
                dataMinCount = option.Data[index].MinValidData;

                // 획득된 raw 데이터 중 나머지 구간에 대해 처리할 남은 잔량
                int remain = raws.Length - dataBegin;
                if (seg == segRefIndex && remain <= 0)
                {
                    // Strip Ref. raw 데이터 없음 => Error
                    // Chip 구간은 모두 취합 후의 데이터 수량으로 체크하기에 여기서는 생략                    
                    Error = EError.CALC_INSUFFICIENT_RAW_DATA;
                    State = ECalcState.ERROR;
                    return;
                }

                if (remain < 0)
                { remain = 0; }

                if (remain < dataCount)
                {
                    // 잔여 raw 데이터 수량이 부족하면 계산 대상 데이터 수량 조정
                    dataCount = remain;
                    dataEnd = dataBegin + dataCount - 1;
                }

                if (seg == segRefIndex && dataCount < dataMinCount)
                {
                    // Strip Ref. raw 데이터 최소 수량 부족 => Error
                    // Chip 구간은 취합 데이터 합계 수량으로 체크하기에 여기서는 생략
                    State = ECalcState.ERROR;
                    Error = EError.CALC_INSUFFICIENT_RAW_DATA;
                    return;
                }

                totalDataCount += dataCount; // Ref./Target 구간별 샘플링된 총 데이터 수량 누적

                // 3) 유효 데이터만 연산 대상으로 취득
                
                double preFilterRange = option.Data[index].PreFilterRange; // 레이저 샘플링 데이터 -> 사전 필터링 옵션
                int preFilterNum = option.Data[index].PreFilterNumber;
                bool isPreFiltering = preFilterRange >= 0.0001; // 유의미한 설정값인 경우(= 0이 아닌 경우) 사전 필터링 적용함
                double val = 0;
                bool isLast;
                bool isValid;

                tempPreList.Clear();

                int cnt = dataBegin + dataCount;
                for (int i = dataBegin; i < cnt; i++)
                {
                    val = raws[i].Value;
                    isLast = i == (cnt - 1);
                    isValid = raws[i].IsValid;

                    // 정규분포 필터링 : 최다 데이터 분포 구간의 데이터만 취득 -> 평균값 산출
                    if (isPreFiltering)
                    {
                        EError err = PreFilter(ref tempPreList, preFilterNum, preFilterRange, raws[i], isLast, ref filter1stList);
                        if (err != EError.NONE)
                        {
                            State = ECalcState.ERROR;
                            Error = err;
                            return;
                        }
                    }
                    else if (isValid)
                    {
                        filter1stList.Add(raws[i]);
                    }

                    raws[i].Area = (index == 0) ? -1 : seg; 
                }

                cnt = filter1stList.Count;
                for (int i = 0; i < cnt; i++)
                {
                    raws[filter1stList[i].Index].IsPre1st = true;
                }

                // 2중 필터링 사용시 다시한번 필터링 
                double preFilterRangeDouble = option.Data[index].DoublePreFilterRange;
                if (isPreFiltering && (preFilterRangeDouble >= 0.0001) && option.IsDoublePreFilter)
                {
                    int preFilterNumDouble = option.Data[index].DoublePreFilterNumber;
                    int cnt1st = filter1stList.Count;
                    if (cnt1st <= 0 || cnt1st < dataMinCount)
                    {
                        Error = EError.CALC_INSUFFICIENT_VALID_DATA;
                        State = ECalcState.ERROR;
                        return;
                    }

                    cnt = dataBegin + dataCount;
                    for (int i = dataBegin; i < cnt; i++)
                    {
                        isValid = _preFilterResult2[i];
                        isLast = i == (cnt - 1);

                        EError err = PreFilter(ref tempPreList, preFilterNumDouble, preFilterRangeDouble, raws[i], isLast, ref filterFinalList, true);
                        if (err != EError.NONE)
                        {
                            State = ECalcState.ERROR;
                            Error = err;
                            return;
                        }
                    }
                }
                else
                {
                    // 2중 필터 안쓸시 final에 값 복사
                    filterFinalList = new List<TLaserPoint>(filter1stList);
                }

                cnt = filterFinalList.Count;
                for (int i = 0; i < cnt; i++)
                {
                    raws[filterFinalList[i].Index].IsFilter = true;
                }

                // 4) 데이터 필터링
                if (isStartFiltering)
                {
                    // 4-1) 유효 raw 데이터 수량 체크
                    if (filterFinalList.Count <= 0 || filterFinalList.Count < dataMinCount)
                    {
                        Error = EError.CALC_INSUFFICIENT_VALID_DATA;
                        State = ECalcState.NG;
                        return;
                    }

                    // 4-2) 데이터 필터링 : 정규분포 필터링
                    // 레이저 샘플링 데이터 -> 최종 측정값 결정 방식 확장(ND Filter 적용에 한함)
                    double binRange = option.Data[index].BinRange;
                    EBinSelection binSelect = option.Data[index].BinSelect;
                    double bin2ndRate = option.Data[index].Bin2ndDataRate;

                    if (binSelect != EBinSelection.NONE)
                    {
                        TCalcResult result = new TCalcResult();
                        EError err = NdFilter(filterFinalList, binRange, option.NdLevelRef, binSelect, bin2ndRate, ref result);
                        if (err != EError.NONE)
                        {
                            Error = err;
                            State = ECalcState.ERROR;
                            return;
                        }

                        // 세그맨트별 최종 결과 전역변수에 저장
                        results[index].NDLvMax = result.NDLvMax;
                        results[index].NDLvMin = result.NDLvMin;
                        results[index].Max = result.Max;
                        results[index].Min = result.Min;
                        results[index].Avg = result.Avg;
                        results[index].Count = result.Count;
                        results[index].Result = result.Result;
                    }
                    else
                    {
                        // 세그맨트별 최종 결과 전역변수에 저장
                        results[index].NDLvMax = 0;
                        results[index].NDLvMin = 0;
                        results[index].Avg = filterFinalList.Average(x => x.Value);
                        results[index].Count = filterFinalList.Count;
                        results[index].Result = ECalcResult.VALID;

                        // 최소값 최대값 서치 후 선정, 선정시 인덱스 같이 추출
                        bool isFirst = true;
                        foreach(TLaserPoint point in filterFinalList)
                        {
                            if (isFirst)
                            {
                                results[index].Max = point.Value;
                                results[index].MaxIndex = point.Index;
                                results[index].Min = point.Value;
                                results[index].MinIndex = point.Index;
                                isFirst = false;
                            }
                            else
                            {
                                if (point.Value > results[index].Max)
                                {
                                    results[index].Max = point.Value;
                                    results[index].MaxIndex = point.Index;
                                }
                                if (point.Value < results[index].Min)
                                {
                                    results[index].Min = point.Value;
                                    results[index].MinIndex = point.Index;
                                }
                            }
                        }
                    }
                }
                else
                {
                    continue;
                }
            }

            int total = raws.Length;
            for (int i = 0; i < total; i++)
            {
                raws[i].IsPre1st = _preFilterResult[i];
                raws[i].IsFilter = _preFilterResult2[i];
            }

            // 프리필터 결과데이터 파일저장
            //_SavePreFilterResult(raws, option);

            State = ECalcState.OK;
        }

        private EError PreFilter(ref List<TLaserPoint> samplingDatas, int num, double range, TLaserPoint raw, bool isLast, ref List<TLaserPoint> validList, bool isDouble = false)
        {
            if (samplingDatas == null)
            { return EError.PFILTER_LIST_NULL; }


            // 1. 검사할 현재 데이터를 Working 리스트에 추가
            samplingDatas.Add(raw);

            double max = samplingDatas.Max(x => x.Value);
            double min = samplingDatas.Min(x => x.Value);
            double ttv = Math.Round(max - min, 4);

            // 2. TTV(Min ~ Max) 검사
            if (raw.IsValid && (ttv <= range))
            {
                //////////////////////////////////////////////////////////////////////
                // OK (변화량 범위 내) 또는 Working 리스트에 데이터가 오직 1개만 등록됨 //

                // 마지막 데이터 여부 체크
                if (isLast)
                {
                    //////////////////////////////////////////////////////////
                    // 리스트 내 모든 데이터 편차 유효 범위 내 -> 마지막 데이터 //

                    // 연속 유효 데이터 수량 체크
                    if (samplingDatas.Count() >= num)
                    {
                        ///////////////////////////////////////////////////////////////////////////////////////////////////////
                        // Working 리스트 내 모든 데이터 편차 유효 범위 내 -> 마지막 데이터 -> 데이터 수량 Pre-Filter Number 이상 //

                        // -> Working 리스트 내 모든 데이터를 유효 데이터로 등록
                        while (samplingDatas.Count() > 0)
                        {
                            validList.Add(samplingDatas[0]);          // 1) 유효 데이터 등록                           
                            if (isDouble)
                            { _preFilterResult2[samplingDatas[0].Index] = true; }
                            else
                            { _preFilterResult[samplingDatas[0].Index] = true; }


                            samplingDatas.RemoveAt(0);                    // 3) 등록한 데이터 리스트에서 삭제
                        }
                    }
                }
                else
                {
                    /////////////////////////////////////////////////////////////////////////////////////
                    // Working리스트 내 모든 데이터 편차 유효 범위 내 -> 아직 체크 대상 데이터 더 남아 있음 //

                    // 무효 데이터 발생 전까지의 모든 데이터를 한꺼번에 유효 등록하기 위해 현 Working 리스트 데이터를 유지하고 그냥 리턴 => 다음 데이터 체크
                    // => 아무 것도 할 것이 없음
                }
            }
            else
            {
                //////////////////////////////////////////////
                // 연속 데이터 중 변화량 범위 초과 데이터 등장 //

                // 여기에서는, 현재 데이터 직전까지의 데이터에 대해 유/무효 판정 및 처리(유효데이터 등록)하고,
                //            현재 데이터 직전까지의 데이터를 Working 리스트에서 삭제해야 함

                // 직전까지의 연속 유효데이터 수량 파악
                int validCount = samplingDatas.Count() - 1; // Working 리스트 내 마지막 데이터 직전까지만 유효함

                if (validCount >= num)
                {
                    //////////////////////////////////////////////////////////
                    // 직전까지 연속 유효 데이터 수량이 Pre-Filter Number 이상 //

                    // -> 마지막 데이터(범위 초과 유발 데이터)만 제외, 직전 데이터까지 모두 유효데이터로 등록

                    for (int i = 0; i < validCount; i++)
                    {
                        validList.Add(samplingDatas[i]);          // 1) 유효 데이터 등록
                        if(isDouble)
                        { _preFilterResult2[samplingDatas[0].Index] = true; }
                        else
                        { _preFilterResult[samplingDatas[0].Index] = true; }
                    }
                }

                if (!raw.IsValid)
                {
                    // Invalid Data가 검사값으로 입력된 경우 => Working 리스트 클리어
                    samplingDatas.Clear();
                }
                else
                {
                    // Valid Data가 검사값으로 입력된 경우 => 직전 데이터까지만 Working 리스트에서 삭제
                    samplingDatas.RemoveRange(0, samplingDatas.Count() - 1); // 마지막 데이터(범위 초과 유발 데이터)만 남기고 직전 데이터까지 모두 리스트에서 삭제
                }
            }

            return EError.NONE;
        }

        private EError NdFilter(List<TLaserPoint> datas, double binRange, ENdLevelReference levelReference, EBinSelection binSelection, double bin2ndRate, ref TCalcResult result)
        {
            // 0) 정규분포 구간별 데이터 클리어
            List<TNdLevel> ndList = new List<TNdLevel>();

            // 0) 정규 분포 구간 기준 설정
            // ND 필터링 이전 수집된 유효 Data 기준으로 Level 구간 Reference 값 선정
            double lvRef = 0;
            if (levelReference != ENdLevelReference.ZERO)
            {
                lvRef = (levelReference == ENdLevelReference.AVG) ? datas.Average(x => x.Value) : (datas.Max(x => x.Value) + datas.Min(x => x.Value)) / 2;
                // 선정된 값 기준으로 정규 분포 Gap 만큼 Offset 적용
                lvRef = Math.Round(lvRef, 4, MidpointRounding.AwayFromZero) - Math.Round(binRange / 2, 4, MidpointRounding.AwayFromZero);
            }

            // 1) 획득 raw 데이터 구간별 분류/저장
            int cnt = datas.Count();
            for (int i = 0; i < cnt; i++)
            {
                _ndFilter_AddList(ref ndList, datas[i], binRange, lvRef);
            }

            // 2) 옵션/조건에 따른 데이터 분포 구간의 데이터 획득
            if (ndList.Count < 1)
            {
                return EError.ND_PILTER_LIST_COUNT_LOW;
            }

            TNdLevel tempLv = _ndFilter_Select(ndList, binSelection, bin2ndRate);
            result.NDLvMax = tempLv.LvMax;
            result.NDLvMin = tempLv.LvMin;
            result.Max = tempLv.Max;
            result.MaxIndex = tempLv.MaxIndex;
            result.Min = tempLv.Min;
            result.MinIndex = tempLv.MinIndex;
            result.Avg = Math.Round(tempLv.Sum / tempLv.Count, 4);
            result.Count = tempLv.Count;
            result.Result = ECalcResult.VALID;

            return EError.NONE;
        }

        /// <summary>
        /// 새로운 laser raw 데이터를 정규분포 구간(Level) 정보에 분류하여 저장,
        /// 기존 구간에 포함되지 않을 경우 신규 구간 생성하여 저장
        /// </summary>
        /// <param name="list"></param>
        /// <param name="val"></param>
        /// <param name="binRange"></param>
        /// <param name="lvRef"></param>
        private void _ndFilter_AddList(ref List<TNdLevel> list, TLaserPoint point, double binRange, double lvRef)
        {
            double val = point.Value;

            int cnt = list.Count;
            for (int i = 0; i < cnt; i++)
            {
                if (list[i].LvMin <= val && val < list[i].LvMax)
                {
                    // 해당 구간 발견 => 데이터 누적 및 카운트 증가
                    // 0) 해당 구간 정보 복제
                    TNdLevel lv = new TNdLevel();
                    lv = list[i];
                    lv.Count++;
                    // 2) 해당 구간 min 값 업데이트 필요시 업데이트
                    if (val < lv.Min)
                    {
                        lv.Min = val;
                        lv.MinIndex = point.Index;
                    }
                    // 3) 해당 구간 max 값 업데이트 필요시 업데이트
                    if (lv.Max < val)
                    {
                        lv.Max = val;
                        lv.MaxIndex = point.Index;
                    }
                    // 4) 해당 구간 데이터 합계 누적 => Average 계산 위함
                    lv.Sum += val;
                    // 5) 리스트 중 해당 구간 데이터 업데이트
                    list[i] = lv;

                    return; // 여기서 리턴해야 함
                }
            }

            TNdLevel lvNew = new TNdLevel();
            // 해당 구간 미발견 => 신규 레벨 데이터 생성 및 리스트에 추가            
            if (binRange > 0)
            {
                double lvRefVal = Math.Round(lvRef, 4);

                double temp;
                double min;
                double max;
                double remain;

                if (val > lvRefVal)
                {
                    temp = (val - lvRefVal) / binRange;
                    cnt = (int)Math.Truncate(temp);

                    min = lvRefVal + (cnt * binRange);
                    max = lvRefVal + ((cnt + 1) * binRange);
                }
                else if (val < lvRefVal)
                {
                    temp = (lvRefVal - val) / binRange;
                    remain = (lvRefVal - val) % binRange;
                    cnt = (int)Math.Truncate(temp);
                    if (remain == 0) { cnt--; }

                    min = lvRefVal - ((cnt + 1) * binRange);
                    max = lvRefVal - (cnt * binRange);
                }
                else
                {
                    min = lvRefVal;
                    max = lvRefVal + binRange;
                }

                lvNew.LvMin = min;
                lvNew.LvMax = max;

                lvNew.Level = cnt;
                lvNew.Count = 1;
                lvNew.Min = val;
                lvNew.Max = val;
                lvNew.Sum = val;
                lvNew.MinIndex = point.Index;
                lvNew.MaxIndex = point.Index;
            }

            list.Add(lvNew);
            return;
        }

        /// <summary>
        /// Laser raw 데이터 분류하여 저장 완료된 정규분포 구간(Level) 리스트에서 지정된 옵션에 의한 데이터 BIN 구간 정보 획득
        /// </summary>
        /// <param name="list"></param>
        /// <param name="binSelection">정규분포구간 선택 옵션</param>
        /// <param name="bin2ndRate">최다 데이터 정규분포구간의 데이터 수량 대비 2nd 데이터 수량 정규분포구간의 데이터 수량 비율</param>
        /// <returns>최다 데이터 정규분포구간정보</returns>
        private TNdLevel _ndFilter_Select(List<TNdLevel> list, EBinSelection binSelection, double bin2ndRate)
        {
            int cnt = list.Count;

            // 가장 많은 데이터 분포 레벨 (동률인 경우 큰 값 구간의 레벨로)
            List<TNdLevel> tempList = list.OrderByDescending(x => x.Count).ThenByDescending(y => y.LvMax).ToList();

            if (binSelection == EBinSelection.MAX_DATA)
            {
                // 최다 데이터 구간 데이터 선택
                return tempList[0];
            }
            else
            {
                // 데이터 수량 조건 만족(최다 데이터 구간의 데이터 수량 기준으로 설정 비율 이상)하는 모든 데이터 구간 중 선택 옵션으로 선택

                if (cnt < 2)
                {
                    // BIN 분류된 구간이 오직 1 개 뿐인 경우, 옵션/조건 무관하게 해당 구간(최다 데이터 구간) 정보로 계산
                    return tempList[0];
                }
                else
                {
                    // BIN 분류된 구간 2 개 이상
                    if (0 <= bin2ndRate && bin2ndRate < 100)
                    {
                        int cnt2ndLimit = (int)Math.Ceiling((double)(bin2ndRate * tempList[0].Count) / 100);

                        // 데이터 수량 상위 2 개 --> 조건 만족하는 모든 데이터 구간 중에서 선택
                        // 1) 데이터 수량 기준 미달 레벨 삭제
                        for (int i = 1; i < cnt; i++)
                        {
                            if (tempList[i].Count < cnt2ndLimit)
                            {
                                // 설정 기준 수량 미만의 데이터 BIN 구간 LEVEL은 리스트에서 모두 삭제
                                tempList.RemoveRange(i, cnt - i);
                                break;
                            }
                        }

                        // 2) 데이터 선택 옵션에 의한 소팅
                        List<TNdLevel> finalList = (binSelection == EBinSelection.HIGH_VALUE) ? tempList.OrderByDescending(x => x.LvMax).ToList() : tempList.OrderBy(x => x.LvMax).ToList();
                        return finalList[0];
                    }
                    else
                    {
                        // 2nd 데이터 수량 설정값 비정상 --> 옵션/조건 무관하게 최다 데이터 구간 정보로 계산 (UI 설정 상 이 경우 없음)
                        return tempList[0];
                    }
                }
            }
        }

        /// <summary>
        /// 프리필터 결과 데이터 CSV로 저장
        /// </summary>
        /// <param name="datas"></param>
        public void SaveData(string path, SortedDictionary<int, THeadData> datas)
        {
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

        public void SaveResult(string path, SortedDictionary<int, THeadData> datas)
        {
            string folder = Path.GetDirectoryName(path);
            if (!Directory.Exists(folder))
                Directory.CreateDirectory(folder);

            using (StreamWriter writer = new StreamWriter(path))
            {
                StringBuilder data = new StringBuilder();
                data.AppendLine(",Out1,,,,,,,Out2,,,,,,,Out3,,,,,,");
                data.AppendLine("Segment,ND Min,ND Max,Min,Min Probe,Max,Max Porbe,Avg,Count,Result,ND Min,ND Max,Min,Min Probe,Max,Max Porbe,Avg,Count,Result,ND Min,ND Max,Min,Min Probe,Max,Max Porbe,Avg,Count,Result");

                int cnt = datas[0].Results.Length;
                for (int i = 0; i < cnt; i++)
                {
                    string seg = i == 0 ? "Ref" : $"Strip";
                    data.Append($"{seg},");
                    for (int j = 0; j < datas.Keys.Count; j++)
                    {
                        TCalcResult[] arr = datas[j].Results;
                        data.Append($"{arr[i].NDLvMin}{arr[i].NDLvMax},{arr[i].Min},{arr[i].MinPrb},{arr[i].Max},{arr[i].MaxPrb},{arr[i].Avg},{arr[i].Count},{arr[i].Result}");
                    }
                    data.AppendLine();
                }

                writer.Write(data.ToString());
                writer.Close();
                writer.Dispose();
            }
        }
    }
}

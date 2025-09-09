using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Laser
{
    public enum EMeaResult
    {
        ERR = -1,
        VALID,
        INVALID,
    }

    public enum ECalcState
    {
        /// <summary>
        /// 계산 시작전
        /// </summary>
        NONE = 0,
        /// <summary>
        /// 계산 진행 중
        /// </summary>
        CALCULATING,
        /// <summary>
        /// 계산 완료 : 결과 성공
        /// </summary>
        OK,
        /// <summary>
        /// 계산 완료 : 결과 실패
        /// </summary>
        NG,
        /// <summary>
        /// 계산 실패
        /// </summary>
        ERROR,
    }

    /// <summary>
    /// 레이저 샘플링 데이터에서 BIN 구간 선택 옵션
    /// </summary>
    public enum EBinSelection
    {
        /// <summary>
        /// 가장 많은 데이터 분포 구간의 값들의 평균값 취득 (기존 방식)
        /// </summary>
        MAX_DATA = 0,
        /// <summary>
        /// 가장 많은 데이터 분포 구간 2 개 중 더 큰 구간 값들의 평균값 취득
        /// (단, 두 번째 많은 데이터 구간에 포함된 데이터 수는 가장 많은 데이터 구간에 포한됨 데이터 수의 설정된 비율 이상이어야 함)
        /// 테이블 측정값처럼 안정적인 측정값들로 분포될 경우 이 옵션 권장
        /// </summary>
        HIGH_VALUE,
        /// <summary>
        /// 가장 많은 데이터 분포 구간 2 개 중 더 작은 구간 값들의 평균값 취득
        /// (단, 두 번째 많은 데이터 구간에 포함된 데이터 수는 가장 많은 데이터 구간에 포한됨 데이터 수의 설정된 비율 이상이어야 함)
        /// Strip 영역 측정의 경우 더 두껍게 측정될 경우 과절삭(overgrinded)될 가능성이 있으므로 이 옵션 권장
        /// </summary>
        LOW_VALUE,
        /// <summary>
        /// ND Filter 사용 안함
        /// </summary>
        NONE
    }

    public enum ECalcResult
    {
        /// <summary>
        /// 계산 결과 에러
        /// </summary>
        ERROR = -1,
        /// <summary>
        /// 계산 결과 정상
        /// </summary>
        VALID = 0,
        /// <summary>
        /// 계산 결과 갯수 부족
        /// </summary>
        LOW_DATA = 1,
    }

    /// <summary>
    /// 데이터 그룹화 구간 분류 결정방식
    /// </summary>
    public enum ENdLevelReference
    {
        /// <summary>
        /// 0에서 부터 데이터 그룹화 구간 분류 시작
        /// </summary>
        ZERO = 0,
        /// <summary>
        /// Pre-Filter Data의 평균값을 기준으로 데이터 그룹화 구간 분류 시작 값 결정방식
        /// </summary>
        AVG,
        /// <summary>
        /// Pre-Filter Data의 중간값을 기준으로 데이터 그룹화 구간 분류 시작 값 결정방식
        /// </summary>
        MEAN
    }

    public enum EArea
    {
        NONE,
        REFERENCE,
        STRIP,
    }

    public enum EError
    {
        NONE = 0,
        CALC_THREAD_ABORT_FAIL,

        CALC_INVALID_PARMETER,
        CALC_DATA_PROCESS_THREAD_START_FAIL,
        CALC_INSUFFICIENT_RAW_DATA,
        CALC_INSUFFICIENT_VALID_DATA,
        CALC_INSUFFICIENT_LASER_DATA_BUFFER,
        CALC_DATA_FILTERING_FAILURE,

        PFILTER_LIST_NULL,

        ND_PILTER_LIST_COUNT_LOW,
    }

    /// <summary>
    /// Raw 데이터 구조체
    /// </summary>
    public struct TRawData
    {
        /// <summary>
        /// 레이저 측정값
        /// </summary>
        public double Value;
        /// <summary>
        /// 레이저 측정시 결과
        /// </summary>
        public EMeaResult Result;
    }

    /// <summary>
    /// 레이저 측정값 1개에 대한 구조체
    /// </summary>
    public struct TLaserPoint
    {
        /// <summary>
        /// 데이터의 인덱스
        /// </summary>
        public int Index;
        /// <summary>
        /// 데이터의 로우값 [mm]
        /// </summary>
        public double Value;
        public bool IsPre1st;
        /// <summary>
        /// 데이터의 필터 유무
        /// </summary>
        public bool IsFilter;
        /// <summary>
        /// 데이터 정상 유무
        /// </summary>
        public bool IsValid;
        /// <summary>
        /// 해당 값이 어느 영역인지 표시
        /// -1:테이블  1:스트립  0:그외
        /// </summary>
        public int Area;
    }

    /// <summary>
    /// 헤드기준으로 측정한 데이터
    /// </summary>
    public struct THeadData
    {
        /// <summary>
        /// 헤드 사용 유무
        /// </summary>
        public bool IsUse;
        /// <summary>
        /// Value의 배열 크기는 데이터 개수
        /// </summary>
        public TLaserPoint[] Datas;
        /// <summary>
        /// 차트 그리는 용도의 테이블 데이터 배열
        /// </summary>
        public List<double> UiTable;
        /// <summary>
        /// 차트 그리는 용도의 스트립 데이터 배열
        /// </summary>
        public List<double> UiStrip;
        /// <summary>
        /// Value의 배열 크기 2. 0:Referenc  1:Strip
        /// </summary>
        public TCalcResult[] Results;

        // 깊은 복사 (배열/리스트/결과까지 전체 복제)
        public THeadData DeepClone()
        {
            var cloned = this; // 값 복사(얕은 복사)
            if (Datas != null)
            {
                var arr = new TLaserPoint[Datas.Length];
                Array.Copy(Datas, arr, Datas.Length);
                cloned.Datas = arr;
            }
            if (UiTable != null)
                cloned.UiTable = new List<double>(UiTable);
            if (UiStrip != null)
                cloned.UiStrip = new List<double>(UiStrip);
            if (Results != null)
            {
                var r = new TCalcResult[Results.Length];
                Array.Copy(Results, r, Results.Length);
                cloned.Results = r;
            }
            return cloned;
        }

        public void CopyDatas(TLaserPoint[] arr)
        {
            if (arr == null) return;

            // 새로운 배열 생성 후 값 복사
            Datas = new TLaserPoint[arr.Length];
            Array.Copy(arr, Datas, arr.Length);
        }

        public void CopyResult(TCalcResult[] arr)
        {
            if (arr == null) return;

            Results = new TCalcResult[arr.Length];
            Array.Copy(arr, Results, arr.Length);
        }
    }

    /// <summary>
    /// 세그먼트 구조체
    /// </summary>
    public struct TSegment
    {
        /// <summary>
        /// Raw 데이터 중 현 분할 데이터 시작 인덱스
        /// </summary>
        public int Begin;
        /// <summary>
        /// Raw 데이터 중 현 분할 데이터 끝 인덱스
        /// </summary>
        public int End;
        /// <summary>
        /// Raw 데이터 중 현 분할 데이터 수량 (= end - begin + 1)
        /// </summary>
        public int Count;
    }

    public struct TSamplingData
    {
        public double val; // Laser 측정값 (Normal)
        public int idx;    // Laser 측정 순서에 기인한 0 based 인덱스
    }

    /// <summary>
    /// 계산 완료된 결과
    /// </summary>
    public struct TCalcResult
    {
        /// <summary>
        /// 정규 분포 필터링 구간 최소 값(최종 선택 구간)
        /// </summary>
        public double NDLvMin;
        /// <summary>
        /// 정규 분포 필터링 구간 최대 값(최종 선택 구간)
        /// </summary>
        public double NDLvMax;
        /// <summary>
        /// 최소값
        /// </summary>
        public double Min;
        /// <summary>
        /// 최소값 (프로브 측정값) [mm]
        /// </summary>
        public double MinPrb;
        /// <summary>
        /// 최소값으로 지정된 데이터 번호
        /// </summary>
        public int MinIndex;
        /// <summary>
        /// 최대값
        /// </summary>
        public double Max;
        /// <summary>
        /// 최대값 (프로브 측정값) [mm]
        /// </summary>
        public double MaxPrb;
        /// <summary>
        /// 최대값으로 지정된 데이터 번호
        /// </summary>
        public int MaxIndex;
        /// <summary>
        /// 평균
        /// </summary>
        public double Avg;
        /// <summary>
        /// 데이터 개수
        /// </summary>
        public int Count;
        /// <summary>
        /// 결과
        /// </summary>
        public ECalcResult Result;
    }

    public struct TNdLevel
    {
        /// <summary>
        /// 정규분포 구간의 절대 level 등급 : ..., -2, -1, 0, 1, 2, ... (당장 비사용, 예비용 데이터)
        /// </summary>
        public int Level;
        /// <summary>
        /// 정규분포 구간 최소값
        /// </summary>
        public double LvMin;
        /// <summary>
        /// 정규분포 구간 최대값
        /// </summary>
        public double LvMax;
        /// <summary>
        /// 정규분포 구간내 데이터 수량
        /// </summary>
        public int Count;
        /// <summary>
        /// 정규분포 구간내 데이터 합계
        /// </summary>
        public double Sum;
        /// <summary>
        /// 정규분포 구간내 데이터 중 최소값
        /// </summary>
        public double Min;
        /// <summary>
        /// 정규분포 구간내 데이터 중 최소값 인덱스
        /// </summary>
        public int MinIndex;
        /// <summary>
        /// 정규분포 구간내 데이터 중 최대값
        /// </summary>
        public double Max;
        /// <summary>
        /// 정규분포 구간내 데이터 중 최대값 인덱스
        /// </summary>
        public int MaxIndex;
    }
}

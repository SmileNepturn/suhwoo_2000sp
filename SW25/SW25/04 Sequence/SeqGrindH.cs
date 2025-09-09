using SW25.Files;
using SwTools.Laser;
using SwTools.Probe;
using SwTools.Spindle;
using SwUtil;
using System;
using System.Collections.Generic;

namespace SW25.Sequence
{
    public enum EStageUnit
    {
        NONE = 0,
        //IPG,
        //IPG_COOLANT,

        TCLEAN_MOVE,
        TCLEAN_SPONGE,
        TCLEAN_WKNIFE,
        TCLEAN_AKNIFE,

        SPINDLE_WATER,
        WHEEL_CLEANER,
        BOTTOM_WATER,

        TABLE_WATER,
        TABLE_EJECT,
        TABLE_VACCUM,

        PUMP,

        LASER_AIR,

        PROBE_SUHTTER,
    }

    public enum EStageClean
    {
        STRIP = 0,
        TABLE,
    }

    public enum EGrdType
    {
        NONE,
        GRINDING,
        DRESSING,
        TABLEGRD,
    }

    public partial class SeqStage: SeqBase
    {
        private const string BEFORE = "BEFORE";
        private const string AFTER = "AFTER";
        private const string MEASURE = "MEASURE";
        private const string MENUAL = "MANUAL";

        private readonly int _number;

        private readonly DataGrind _data;

        private readonly EAx _axPrb = EAx.STAGE1_PX;
        private readonly EAx _axTbl = EAx.STAGE1_Y;
        private readonly EAx _axSpl = EAx.STAGE1_Z;
        private readonly EAx _axPZ = EAx.STAGE1_PZ;
        private readonly EAx _axDZ = EAx.STAGE1_DZ;
        private readonly ISpl _spl;
        private readonly IProbe _prb;
        private readonly ILaser _lsr;

        private readonly SwTimer _timerSpl = new SwTimer();
        private readonly SwTimer _timerPrb = new SwTimer();

        /// <summary>
        /// 웜업 진행시 방향설정  true:E->S  false:S->E
        /// </summary>
        private bool _warmDirection = false;
        
        #region Grinding/Dressing/TableGrinding

        /// <summary>
        /// 그라인딩/드레싱/테이블그라인딩 동작을 수행중인지 파악
        /// 해당 동작 수행중이면 동작 사전/사후 사이클 수행후 진행 파악을 위해 사용
        /// </summary>
        private EGrdType _grdType;

        /// <summary>
        /// 그라인딩 진행시 진행 방향
        /// </summary>
        private bool _isForward = false;
        /// <summary>
        /// 테이블 그라인딩에서 호출한지 확인 드레싱/휠측정/드레셔측정 시 분기 필요
        /// </summary>
        private bool _isTable = false;

        private GrindParm[] _parmArr = new GrindParm[Globals.DRESSING_PARA_COUNT];
        private GrindParm _parm = new GrindParm();
        private TPadGrdParameter _padParm = new TPadGrdParameter();

        private double _padContactPos = 0;
        private double _padFinalPos = 0;
        private double _currentMax = 0;
        #endregion

        #region Measure
        /// <summary>
        /// 서브 사이클에서 프로브 측정 값 [mm]
        /// </summary>
        private double _prbValue = 0;

        private SortedDictionary<double, List<SwComponent.MeaPoint>> _tempPoints;
        private int _meaColIndex = 0;
        private int _meaRowIndex = 0;
        /// <summary>
        /// 프로브로 자재 측정시 테이블 레퍼런스 포지션값 (프로브축) [mm]
        /// </summary>
        private double _meaTblRefPos = 0;
        private List<SwComponent.MeaPoint> _meaList;

        private double LASER_OFFSET = 10;
        private double _lsrStartPosition;
        private double _lsrEndPosition;
        /// <summary>
        /// 레이저 측정시 측정영역 세그먼트
        /// </summary>
        private TSegment[] _segment;
        private int _lsrHeadIndex = 0;
        /// <summary>
        /// 레이저 측정시 측정값 저장 키
        /// BEFORE/AFTER/MEASURE1/MEASURE2/....
        /// </summary>
        private string _meaKey = "";
        /// <summary>
        /// 그라인딩 이후 측정 시 측정 횟수
        /// 1부터 시작되며 그라인딩이 진행될수록 숫자가 증가함 ex)MEASURE01, MEASURE02
        /// </summary>
        private int _meaNumbr = 0;

        /// <summary>
        /// 테이블 측정시 사용되는 인덱스 변수
        /// </summary>
        private EMeasureTbl _meaTblIndex = 0;
        /// <summary>
        /// 휠 측정 하강 인덱스 
        /// </summary>
        private int _whlIndex = 0;
        /// <summary>
        /// 휠 측정시 휠 턴하며 측정하는 카운트 (현재값)
        /// </summary>
        private int _whlCount = 0;
        /// <summary>
        /// 휠 측정시 하강 값 [mm]
        /// </summary>
        private double[] _whlDown = new double[3] { 1, 0.02, 0.001 };
        /// <summary>
        /// 휠 측정시 상승 값 [mm]
        /// </summary>
        private double[] _whlUp = new double[3] { 0.1, 0.001, 0.001 };
        #endregion

        #region Cleaning 
        /// <summary>
        /// 스펀지 동작시 진행된 현재 카운트
        /// </summary>
        private int _cleanSponge = 0;
        /// <summary>
        /// 워터나이프 동작시 진행된 현재 카운트
        /// </summary>
        private int _cleanWKnife = 0;
        /// <summary>
        /// 메어나이프 동작시 진행된 현재 카운트
        /// </summary>
        private int _cleanAKnife = 0;
        /// <summary>
        /// 현재 동작중인 크리닝의 진행해야할 목표 카운트
        /// </summary>
        private double _cleanCnt = 0;
        /// <summary>
        /// 현재 동작중인 크리닝의 테이블 속도 [mm/s]
        /// </summary>
        private double _cleanVel = 0;
        /// <summary>
        /// 현재 동작중인 크리닝의 테이블 시작 위치 [mm]
        /// </summary>
        private double _cleanPosS = 0;
        /// <summary>
        /// 현재 동작중인 크리닝의 테이블 종료 위치 [mm]
        /// </summary>
        private double _cleanPosE = 0;
        #endregion

        public SeqStage(ESequence stage, int Idx)
        {
            _seq = stage;
            _number = (int)Idx;

            _data = Data.Grind[_number];

            _io = Io.Manager;
            _spl = Spindle.Manager.GetSpl(_number);
            _prb = Probe.Manager.GetProbe(_number);
            _lsr = Laser.Manager.GetLaser(_number);

            _axes = new Dictionary<EAx, SwTools.Motion.IAxis>();
            _timerAxes = new Dictionary<EAx, SwTimer>();
            _pos = new Dictionary<EAx, double>();
            foreach (EAx axis in SeqManager.Axes[stage])
            {
                if (axis == EAx.NONE) continue; 
                _axes.Add(axis, Motion.Manager.GetAxis((int)axis));
                _timerAxes.Add(axis, new SwTimer());
                _pos.Add(axis, 0);
            }

            _part = "Stage 1";

            // 시퀀스 관련 초기화
            _Null();
        }
    }
}

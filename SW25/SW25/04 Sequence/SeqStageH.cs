using SW25.Files;
using SwTools.Laser;
using SwTools.Probe;
using SwTools.Spindle;
using SwUtil;
using System;
using System.Collections.Generic;

namespace SW25.Sequence
{
    public partial class SeqStage : SeqBase
    {
        public enum ECleanType { STRIP, TABLE, }
        public enum EGrdType { NONE, GRINDING, DRESSING, TABLEGRD, }
        public enum EReplaceType { NONE, WHEEL, DRESSER }
        private const string BEFORE = "BEFORE";
        private const string AFTER = "AFTER";
        private const string MEASURE = "MEASURE";
        private const string MENUAL = "MANUAL";
        private const int SPL_DELAY = 3000;

        private readonly int _number;

        private readonly DataGrind _data;

        private readonly EAx _axPrb = EAx.STAGE1_PX;
        private readonly EAx _axTbl = EAx.STAGE1_Y;
        private readonly EAx _axSpl = EAx.STAGE1_Z;
        private readonly EAx _axPZ = EAx.STAGE1_PZ;
        private readonly EAx _axDZ = EAx.STAGE1_DZ;
        private readonly EAx _axVX = EAx.STAGE1_VX;     // Vision X
        private readonly ISpl _spl;
        private readonly IProbe _prb;
        private readonly ILaser _lsr;

        private readonly SwTimer _timerSpl = new SwTimer();
        private readonly SwTimer _timerPrb = new SwTimer();


        // SeqBase에서 선언
        /// <summary>
        ///  IO 유닛 상태 변화 추적용
        /// </summary>
        // private readonly Dictionary<EIoUnitID, EIoUnitStatus> _ioLast = new Dictionary<EIoUnitID, EIoUnitStatus>();

        private bool _isPumpCheck;


        /// <summary>
        /// 웜업 진행시 방향설정  true:E->S  false:S->E
        /// </summary>
        private bool _warmDirection = false;
        /// <summary>
        /// 교체 시퀀스 타입  1:휠 2:드레셔
        /// </summary>
        private EReplaceType _replaceType;

        #region Grinding/Dressing/TableGrinding

        /// <summary>
        /// 그라인딩/드레싱/테이블그라인딩 동작을 수행중인지 파악
        /// 해당 동작 수행중이면 동작 사전/사후 사이클 수행후 진행 파악을 위해 사용
        /// </summary>
        private EGrdType _grdType;
        /// <summary>
        /// PAD 그라인딩시 Contact 시퀀스를 수행할지 여부 
        /// </summary>
        private bool _isContact = false;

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

        /// <summary>
        /// 찾은 패드 닿는높이 [mm]
        /// </summary>
        private double _padContactPos = 0;
        /// <summary>
        /// 
        /// </summary>
        private double _padStartPos = 0;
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
        /// <summary>
        /// 패드 측정시 레퍼런스 측정인지 확인
        /// </summary>
        private bool _isPadRef = false;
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


        #region I/O Define

        private EIo _ioX_PowerControl   = EIo.X_MAIN_GPS1_CONTROL_POWER;    // = 1344,     //X278    [A] GPS1 Control Power On Check (G-MC01)
        private EIo _ioX_PowerMotor     = EIo.X_MAIN_GPS1_MOTOR_POWER;      // = 1345,     //X279    [A] GPS1 Servo Motor Power On Check (G-MC100)
        private EIo _ioX_PowerServo     = EIo.X_MAIN_GPS1_SERVO_POWER;      // = 1346,     //X27A    [A] GPS1 Servo Control Power On Check (G-MC200)
        private EIo _ioX_PowerSpindleZ  = EIo.X_MAIN_GPS1_SPINDLEZ_POWER;   // = 1347,     //X27B    [A] GPS1 Spindle-Z Power On Check (G-MC300)

        private EIo _ioX_PowerSpindle   = EIo.X_MAIN_GPS2_SPINDLE_POWER;    // = 1492,     //X37C    [A] GPS2 Spindle Power On Check (G-MC600)
        private EIo _ioX_PowerPump      = EIo.X_MAIN_GPS2_PUMP_POWER;       // = 1493,     //X37D    [A] GPS2 Pump Power On Check (G-MC700)

        private EIo _ioX_PumpRun        = EIo.X_MAIN_PUMP1_RUN;             //  = 1512,     //X390    [A] PUMP#1 Run Check
        private EIo _ioX_PumpFlowLow    = EIo.X_MAIN_PUMP1_FLOW_LOW;       // = 1513,     //X391    [B] PUMP#1 Flow Low Check
        private EIo _ioX_PumpTempHigh   = EIo.X_MAIN_PUMP1_TEMP_HIGH;      // = 1514,     //X392    [B] PUMP#1 Temp. High Check
        private EIo _ioX_PumpOverload   = EIo.X_MAIN_PUMP1_OVERLOAD;       // = 1515,     //X393    [B] PUMP#1 Overload Check


        private EIo _ioX_VShutterL_Open     = EIo.X_STAGE1_VSHUTTER_L_OPEN    ; // 1240,     //[A] Stage-1 Vision Shutter-L Open Check
        private EIo _ioX_VShutterL_Close    = EIo.X_STAGE1_VSHUTTER_L_CLOSE   ; // 1241,     //[A] Stage-1 Vision Shutter-L Close Check
        private EIo _ioX_VShutterR_Open     = EIo.X_STAGE1_VSHUTTER_R_OPEN    ; // 1242,     //[A] Stage-1 Vision Shutter-R Open Check
        private EIo _ioX_VShutterRClose     = EIo.X_STAGE1_VSHUTTER_R_CLOSE   ; // 1243,     //[A] Stage-1 Vision Shutter-R Close Check
        private EIo _ioX_TopCleanUp         = EIo.X_STAGE1_TOP_CLEANER_UP     ; // 1248,     //[A] Stage-1 Top Cleaner Cylinder Up Check
        private EIo _ioX_TopCleanDown       = EIo.X_STAGE1_TOP_CLEANER_DOWN   ; // 1249,     //[A] Stage-1 Top Cleaner Cylinder Down Check
        
        private EIo _ioX_WaterCoverOpen     = EIo.X_STAGE1_WATER_COVER_OPEN   ; // 1256,     //X220    [A] Stage-1 Water Cover Open Check
        private EIo _ioX_TableVacuumValveOn = EIo.X_STAGE1_TABLE_VAC_VALVE_ON ; // 1260,     //X224    [A] Stage-1 Chuck Table Pilot Vacuum Valve On Check
        private EIo _ioX_TableVacuumValveOff= EIo.X_STAGE1_TABLE_VAC_VALVE_OFF; // 1261,     //X225    [A] Stage-1 Chuck Table Pilot Vacuum Valve Off Check
        private EIo _ioX_TableVacumm        = EIo.X_STAGE1_TABLE_VACUUM       ; // 1264,     //X228    [A] Stage-1 Chuck Table Vacuum Press Check
        private EIo _ioX_TableTempAlarm     = EIo.X_STAGE1_TABLE_TEMP_ALARM   ; // 1270,     //X22E    [A] Stage-1 Table #1 Temp' Alarm
        
        private EIo _ioX_WheelCleanFlow     = EIo.X_STAGE1_WHEEL_CLEAN_WATER_FLOW ; // 1272, //X230    [A] Stage-1 Wheel Clean Water Flow Check
        private EIo _ioX_TopCleanFlow       = EIo.X_STAGE1_TOP_CLEANER_FLOW   ; // 1273,     //X231    [A] Stage-1 Top Cleaner Water Flow Check
        private EIo _ioX_IPGCoolingFlow     = EIo.X_STAGE1_IPG_COOLING_FLOW   ; // 1274,     //X232    [A] Stage-1 IPG Cooling Water Flow Check
        private EIo _ioX_GrindingWaterFlow  = EIo.X_STAGE1_GRINDING_WATER_FLOW; // 1275,     //X233    [A] Stage-1 Grinding Water Flow Check
        private EIo _ioX_SpindleWaterFlow   = EIo.X_STAGE1_SPINDLE_WATER_FLOW ; // 1276,     //X234    [A] Stage-1 Spindle Water Flow Check
        private EIo _ioX_TableCleanFlow     = EIo.X_STAGE1_TABLE_CLEAN_FLOW   ; // 1277,     //X235    [A] Stage-1 Chuck Table Cleaning Flow Check
        private EIo _ioX_SpindlePCWFlow     = EIo.X_STAGE1_SPINDLE_PCW_FLOW   ; // 1278,     //X236    [A] Stage-1 Spindle PCW Water Out Flow Check
        
        private EIo _ioX_MainAir1           = EIo.X_STAGE1_MAIN_AIR1          ; // 1280,     //X238    [A] Stage-1 Main Air 1 Press Check
        private EIo _ioX_MainAir2           = EIo.X_STAGE1_MAIN_AIR2          ; // 1281,     //X239    [A] Stage-1 Main Air 2 Press Check

        //private EIo _ioX_IPGAlarm           = EIo.X_STAGE1_IPG_AMP_ALARM      ; // 1288,     //X240    [A] Stage-1 IPG Gauge Amplifier Alarm

        private EIo _ioX_ToolSetter         = EIo.X_STAGE1_TOOL_SETTER        ; // 1296,     //X248    [A] Stage-1 Right Tool Setter Check
        private EIo _ioX_ToolSetterOver     = EIo.X_STAGE1_TOOL_SETTER_OVER   ; // 1297,     //X249    [A] Stage-1 Right Tool Setter OVER LOAD Check
        
        private EIo _ioX_ProbeLL            = EIo.X_STAGE1_PROBE_LL           ; // 1304,     //X250    [A] Stage-1 AMP 신호 - Probe AMP_LL
        private EIo _ioX_ProbeHH            = EIo.X_STAGE1_PROBE_HH           ; // 1305,     //X251    [A] Stage-1 AMP 신호 - Probe AMP_HH
        private EIo _ioX_BalancerHigh       = EIo.X_STAGE1_BALANCER_HIGH      ; // 1312,     //X258    [A] Stage-1 Weight Balancer Pressure_H
       // private EIo _ioX_BalancerLow        = EIo.X_STAGE1_BALANCER_LOW       ; // 1313,     //X259    [A] Stage-1 Weight Balancer Pressure_L

        private EIo _ioX_JigDetect          = EIo.X_STAGE1_JIG_DETECT;          // 1316,     //X25C	[A] Stage-1 Jig Detector Check
        private EIo _ioX_WheelDetect        = EIo.X_STAGE1_WHEEL_DETECT;        // 1318,     //X25E	[A] Stage-1 Spindle Wheel Detector Check

        private EIo _ioX_LeftLeak           = EIo.X_STAGE1_LEFT_LEAK          ; // 1320,     //X260    [A] Stage-1 Grind Left Leak Check
        private EIo _ioX_RightLeak          = EIo.X_STAGE1_RIGHT_LEAK         ; // 1320,     //X261    [A] Stage-1 Grind Right Leak Check
        private EIo _ioX_WaterCoverLeak1    = EIo.X_STAGE1_WATER_COVER_LEAK1  ; // 1324,     //X264    [A] Stage-1 Water Cover#1 Leak Check
        private EIo _ioX_WaterCoverLeak2    = EIo.X_STAGE1_WATER_COVER_LEAK2  ; // 1325,     //X265    [A] Stage-1 Water Cover#2 Leak Check
        private EIo _ioX_WaterCoverLeak3    = EIo.X_STAGE1_WATER_COVER_LEAK3  ; // 1326,     //X266    [A] Stage-1 Water Cover#3 Leak Check
        private EIo _ioX_SmokeDetect        = EIo.X_STAGE1_SMOKE_DETECT       ; // 1336,     //X270    [A] Grinder Box1 Smoke Detect Check
        private EIo _ioX_BoxTemp            = EIo.X_STAGE1_BOX_TEMP           ; // 1337,     //X271    [A] Grinder Box1 Temp 40℃ Alarm Check
        private EIo _ioX_BoxDoorOpen        = EIo.X_STAGE1_BOX_DOOR_OPEN      ; // 1338,     //X272    [A] Grinder Box1 Door Open Check

        // 출력
        private EIo _ioY_LaserStorage       = EIo.Y_STAGE1_NCG_START;           // 10234,    //Y23A    [A] Stage-1 NCG Storage Start/Stop



        #endregion //of I/O Define


        #region IO Unit Define

        private EIoUnitID _TCLEANER_DOWN     = EIoUnitID.TCLEANER1_DOWN;             // Top Cleaner down
        private EIoUnitID _TCLEANER_SPONGE  = EIoUnitID. TCLEANER1_SPONGE;
        private EIoUnitID _TCLEANER_WKNIFE  = EIoUnitID. TCLEANER1_WKNIFE;
        private EIoUnitID _TCLEANER_AKNIFE  = EIoUnitID. TCLEANER1_AKNIFE;
        private EIoUnitID _SPINDLE_COOLANT  = EIoUnitID. SPINDLE1_COOLANT;
        private EIoUnitID _SPINDLE_WATER    = EIoUnitID. SPINDLE1_WATER;
        private EIoUnitID _GRINDING_WATER   = EIoUnitID. GRINDING1_WATER;
        private EIoUnitID _WHEEL_CLEANER    = EIoUnitID. WHEEL1_CLEANER;
        private EIoUnitID _TABLE_WATER      = EIoUnitID. TABLE1_WATER;
        private EIoUnitID _TABLE_EJECT      = EIoUnitID. TABLE1_EJECT;
        private EIoUnitID _TABLE_VACCUM     = EIoUnitID. TABLE1_VACCUM;
        private EIoUnitID _PUMP_RUN         = EIoUnitID. PUMP1_RUN;
        private EIoUnitID _LASER_AIR1       = EIoUnitID. LASER1_AIR1;
        private EIoUnitID _LASER_AIR2       = EIoUnitID. LASER1_AIR2;
        private EIoUnitID _LASER_AIR3       = EIoUnitID. LASER1_AIR3;
        private EIoUnitID _LASER_PURGE1     = EIoUnitID. LASER1_PURGE1;
        private EIoUnitID _LASER_PURGE2     = EIoUnitID. LASER1_PURGE2;
        private EIoUnitID _LASER_PURGE3     = EIoUnitID. LASER1_PURGE3;
        private EIoUnitID _PROBE_BLOWER     = EIoUnitID. PROBE1_BLOWER;
        private EIoUnitID _VISION_SHUTTER   = EIoUnitID.VISION1_SHUTTER;            // Vision 영역 셔터 동작


        #endregion //of IO Unit Define




        public SeqStage(int nStage)
        {
            _number = nStage;                   // Stage 번호 0 or 1


            // 시퀀스 module index
            if (nStage == Globals.STAGE_2)
            {
                _seq = ESequence.STAGE2; // Stage 시퀀스 index
                _part = "Stage 2";

                //_ioX_PowerControl       = EIo.X_MAIN_GPS2_CONTROL_POWER;        // = 1488,     //X378    [A] GPS2 Control Power On Check (G-MC01)
                _ioX_PowerMotor         = EIo.X_MAIN_GPS2_MOTOR_POWER;          // = 1489,     //X379    [A] GPS2 Servo Motor Power On Check (G-MC100)
                _ioX_PowerServo         = EIo.X_MAIN_GPS2_SERVO_POWER;          // = 1490,     //X37A    [A] GPS2 Servo Control Power On Check (G-MC200)
                _ioX_PowerSpindleZ      = EIo.X_MAIN_GPS2_SPINDLEZ_POWER;       // = 1491,     //X37B    [A] GPS2 Spindle-Z Power On Check (G-MC300)
                _ioX_PowerSpindle       = EIo.X_MAIN_GPS2_SPINDLE_POWER;        // = 1492,     //X37C    [A] GPS2 Spindle Power On Check (G-MC600)
                _ioX_PowerPump          = EIo.X_MAIN_GPS2_PUMP_POWER;           // = 1493,     //X37D    [A] GPS2 Pump Power On Check (G-MC700)

                _ioX_PumpRun            = EIo.X_MAIN_PUMP2_RUN;                 // = 1516,     //X394    [A] PUMP#2 Run Check
                _ioX_PumpFlowLow        = EIo.X_MAIN_PUMP2_FLOW_LOW;            // = 1517,     //X395    [B] PUMP#2 Flow Low Check
                _ioX_PumpTempHigh       = EIo.X_MAIN_PUMP2_TEMP_HIGH;           // = 1518,     //X396    [B] PUMP#2 Temp. High Check
                _ioX_PumpOverload       = EIo.X_MAIN_PUMP2_OVERLOAD;            // = 1519,     //X397    [B] PUMP#2 Overload Check


                _ioX_VShutterL_Open     = EIo.X_STAGE2_VSHUTTER_L_OPEN;     // = 1384,     //[A] Stage-2 Vision Shutter-L Open Check
                _ioX_VShutterL_Close    = EIo.X_STAGE2_VSHUTTER_L_CLOSE   ;     // = 1385,     //[A] Stage-2 Vision Shutter-L Close Check
                _ioX_VShutterR_Open     = EIo.X_STAGE2_VSHUTTER_R_OPEN    ;     // = 1386,     //[A] Stage-2 Vision Shutter-R Open Check
                _ioX_VShutterRClose     = EIo.X_STAGE2_VSHUTTER_R_CLOSE   ;     // = 1387,     //[A] Stage-2 Vision Shutter-R Close Check
                _ioX_TopCleanUp         = EIo.X_STAGE2_TOP_CLEANER_UP     ;     // = 1392,     //[A] Stage-2 Top Cleaner Cylinder Up Check
                _ioX_TopCleanDown       = EIo.X_STAGE2_TOP_CLEANER_DOWN   ;     // = 1393,     //[A] Stage-2 Top Cleaner Cylinder Down Check
                
                _ioX_WaterCoverOpen     = EIo.X_STAGE2_WATER_COVER_OPEN   ;     // = 1400,     //X320    [A] Stage-2 Water Cover Open Check
                _ioX_TableVacuumValveOn = EIo.X_STAGE2_TABLE_VAC_VALVE_ON ;     // = 1404,     //X324    [A] Stage-2 Chuck Table Pilot Vacuum Valve On Check
                _ioX_TableVacuumValveOff= EIo.X_STAGE2_TABLE_VAC_VALVE_OFF;     // = 1405,     //X325    [A] Stage-2 Chuck Table Pilot Vacuum Valve Off Check
                _ioX_TableVacumm        = EIo.X_STAGE2_TABLE_VACUUM       ;     // = 1408,     //X328    [A] Stage-2 Chuck Table Vacuum Press Check
                _ioX_TableTempAlarm     = EIo.X_STAGE2_TABLE_TEMP_ALARM   ;     // = 1414,     //X32E    [A] Stage-2 Table #1 Temp' Alarm
                
                _ioX_WheelCleanFlow     = EIo.X_STAGE2_WHEEL_CLEAN_WATER_FLOW ; // LOW   = 1416,//X330   [A] Stage-2 Wheel Clean Water Flow Check
                _ioX_TopCleanFlow       = EIo.X_STAGE2_TOP_CLEANER_FLOW   ;     // = 1417,     //X331    [A] Stage-2 Top Cleaner Water Flow Check
                _ioX_IPGCoolingFlow     = EIo.X_STAGE2_IPG_COOLING_FLOW   ;     // = 1418,     //X332    [A] Stage-2 IPG Cooling Water Flow Check
                _ioX_GrindingWaterFlow  = EIo.X_STAGE2_GRINDING_WATER_FLOW;     // = 1419,     //X333    [A] Stage-2 Grinding Water Flow Check
                _ioX_SpindleWaterFlow   = EIo.X_STAGE2_SPINDLE_WATER_FLOW ;     // = 1420,     //X334    [A] Stage-2 Spindle Water Flow Check
                _ioX_TableCleanFlow     = EIo.X_STAGE2_TABLE_CLEAN_FLOW   ;     // = 1421,     //X335    [A] Stage-2 Chuck Table Cleaning Flow Check
                _ioX_SpindlePCWFlow     = EIo.X_STAGE2_SPINDLE_PCW_FLOW   ;     // = 1422,     //X336    [A] Stage-2 Spindle PCW Water Out Flow Check
                
                _ioX_MainAir1           = EIo.X_STAGE2_MAIN_AIR1          ;     // = 1424,     //X338    [A] Stage-2 Main Air 1 Press Check
                _ioX_MainAir2           = EIo.X_STAGE2_MAIN_AIR2          ;     // = 1425,     //X339    [A] Stage-2 Main Air 2 Press Check

                //_ioX_IPGAlarm           = EIo.X_STAGE2_IPG_AMP_ALARM      ;     // = 1432,     //X340    [A] Stage-2 IPG Gauge Amplifier Alarm
                _ioX_ToolSetter         = EIo.X_STAGE2_TOOL_SETTER        ;     // = 1440,     //X348    [A] Stage-2 Right Tool Setter Check
                _ioX_ToolSetterOver     = EIo.X_STAGE2_TOOL_SETTER_OVER   ;     // = 1441,     //X349    [A] Stage-2 Right Tool Setter OVER LOAD Check
                
                _ioX_ProbeLL            = EIo.X_STAGE2_PROBE_LL           ;     // = 1448,     //X350    [A] Stage-2 AMP - Probe AMP_LL
                _ioX_ProbeHH            = EIo.X_STAGE2_PROBE_HH           ;     // = 1449,     //X351    [A] Stage-2 AMP - Probe AMP_HH
                _ioX_BalancerHigh       = EIo.X_STAGE2_BALANCER_HIGH      ;     // = 1456,     //X358    [A] Stage-2 Weight Balancer Pressure_H
               // _ioX_BalancerLow        = EIo.X_STAGE2_BALANCER_LOW       ;     // = 1457,     //X359    [A] Stage-2 Weight Balancer Pressure_L

                _ioX_JigDetect          = EIo.X_STAGE2_JIG_DETECT;              // = 1460,     //X26C	[A] Stage-2 Jig Detector Check
                _ioX_WheelDetect        = EIo.X_STAGE2_WHEEL_DETECT;            // = 1461,     //X26E	[A] Stage-2 Spindle Wheel Detector Check

                _ioX_LeftLeak           = EIo.X_STAGE2_LEFT_LEAK          ;     // = 1464,     //X360    [A] Stage-2 Grind Left Leak Check
                _ioX_RightLeak          = EIo.X_STAGE2_RIGHT_LEAK         ;     // = 1465,     //X361    [A] Stage-2 Grind Right Leak Check
                _ioX_WaterCoverLeak1    = EIo.X_STAGE2_WATER_COVER_LEAK1  ;     // = 1468,     //X364    [A] Stage-2 Water Cover#1 Leak Check
                _ioX_WaterCoverLeak2    = EIo.X_STAGE2_WATER_COVER_LEAK2  ;     // = 1469,     //X365    [A] Stage-2 Water Cover#2 Leak Check
                _ioX_WaterCoverLeak3    = EIo.X_STAGE2_WATER_COVER_LEAK3  ;     // = 1470,     //X366    [A] Stage-2 Water Cover#3 Leak Check
                _ioX_SmokeDetect        = EIo.X_STAGE2_SMOKE_DETECT       ;     // = 1480,     //X370    [A] Grinder Box1 Smoke Detect Check
                _ioX_BoxTemp            = EIo.X_STAGE2_BOX_TEMP           ;     // = 1481,     //X371    [A] Grinder Box1 Temp 40℃ Alarm Check
                _ioX_BoxDoorOpen        = EIo.X_STAGE2_BOX_DOOR_OPEN      ;     // = 1482,     //X372    [A] Grinder Box1 Door Open Check

                _ioY_LaserStorage       = EIo.Y_STAGE2_NCG_START;               // Y33A    [A] Stage-2 NCG1 Storage Start/Stop


                // IO Unit
                _TCLEANER_DOWN    = EIoUnitID.TCLEANER2_DOWN;             // Top Cleaner down
                _TCLEANER_SPONGE  = EIoUnitID. TCLEANER2_SPONGE;
                _TCLEANER_WKNIFE  = EIoUnitID. TCLEANER2_WKNIFE;
                _TCLEANER_AKNIFE  = EIoUnitID. TCLEANER2_AKNIFE;
                _SPINDLE_COOLANT  = EIoUnitID. SPINDLE2_COOLANT;
                _SPINDLE_WATER    = EIoUnitID. SPINDLE2_WATER;
                _GRINDING_WATER   = EIoUnitID. GRINDING2_WATER;
                _WHEEL_CLEANER    = EIoUnitID. WHEEL2_CLEANER;
                _TABLE_WATER      = EIoUnitID. TABLE2_WATER;
                _TABLE_EJECT      = EIoUnitID. TABLE2_EJECT;
                _TABLE_VACCUM     = EIoUnitID. TABLE2_VACCUM;
                _PUMP_RUN         = EIoUnitID. PUMP2_RUN;
                _LASER_AIR1       = EIoUnitID. LASER2_AIR1;
                _LASER_AIR2       = EIoUnitID. LASER2_AIR2;
                _LASER_AIR3       = EIoUnitID. LASER2_AIR3;
                _LASER_PURGE1     = EIoUnitID. LASER2_PURGE1;
                _LASER_PURGE2     = EIoUnitID. LASER2_PURGE2;
                _LASER_PURGE3     = EIoUnitID. LASER2_PURGE3;
                _PROBE_BLOWER     = EIoUnitID. PROBE2_BLOWER;

            }
            else
            {
                _seq = ESequence.STAGE1; // Stage 시퀀스 index
                _part = "Stage 1";
            }

            _data = Data.Grind[_number];                // Grinding Data

            _io = Io.Manager;
            _spl = Spindle.Manager.GetSpl(_number);
            _prb = Probe.Manager.GetProbe(_number);
            _lsr = Laser.Manager.GetLaser(_number);

            _axes = new Dictionary<EAx, SwTools.Motion.IAxis>();
            _timerAxes = new Dictionary<EAx, SwTimer>();
            _pos = new Dictionary<EAx, double>();

            // 기존에 정의된 축을 불러온다.
            foreach (EAx axis in SeqManager.Axes[_seq])
            {
                if (axis == EAx.NONE) continue;

                _axes.Add(axis, Motion.GetAxis(axis));
                _timerAxes.Add(axis, new SwTimer());
                _pos.Add(axis, 0);
                _axisReached.Add(axis, false);
            }


            // 시퀀스 관련 초기화
            _Null();
        }
    }
}

using SW25.Sequence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SW25
{
    public enum ESequence
    {
        INCONV = 0,         // In Conveyor
        INRAIL = 1,         // In Rail
        PICKER1 = 2,        // Picker 1
        STAGE1 = 3,         // Stage 1
        STAGE2 = 4,         // Stage 2
        PICKER2 = 5,        // Picker 2
        DRYER = 6,          // Dryer
        OUTCONV = 7,        // Cout Conveyor

        //LOADER = 10,
        //INRAIL = 11,

        //PICKER1 = 20,
        //PICKER2 = 21,

        //DRYER = 30,
        //UNLOADER = 31,
    }

    public enum EManual
    {
        NONE,

        // Stage Manual function
        GRD_SERVO_ON = 100,
        GRD_SERVO_OFF,
        GRD_INITIAL,
        GRD_WAIT,
        GRD_WARMUP,
        GRD_CLEAN_TABLE,
        GRD_CLEAN_STRIP,
        GRD_GRINDING,
        GRD_DRESSING,
        GRD_DRESSING_TBL,
        GRD_TABLE_GRINDING,
        GRD_MEASURE_PROBE,
        GRD_MEASURE_PROBE_REPEAT,
        GRD_MEASURE_PAD,
        GRD_MEASURE_PAD_REF,
        GRD_MEASURE_WHEEL,
        GRD_MEASURE_WHEEL_TBL,
        GRD_MEASURE_DRESSER,
        GRD_MEASURE_DRESSER_TBL,
        GRD_MEASURE_TABLE,
        GRD_MEASURE_LASER,
        GRD_MEASURE_ORIGIN,
        GRD_REPLACE_WHEEL,
        GRD_REPLACE_DRESSER,

        // In-Conveyor
        INCONV_WAIT,            // In-Conveyor 대기 위치로 이동
        INCONV_MOVE_UNLOAD,     // In-Conveyor 배출 위치로 이동
        INCONV_LOADING,         // In-Conveyor 제품 Loadding
        INCONV_UNLOADING,       // In-Conveyor 제품 InRail로 Unloading
        INCONV_BARCODE,         // In-Conveyor 제품의 바코드를 읽는 작업

        // In-Rail
        INRAIL_WAIT,            // InRail 대기 위치로 이동
        INRAIL_MOVE_LOAD,       // InRail 제품을 받아들이는 위치로 이동
        INRAIL_LOADING,         // InRail 제품을 받는 동장
        INRAIL_ALIGN,           // InRail 제품을 정위치로 정렬
        INRAIL_BARCODE,         // InRail 제품의 바코드를 읽는 작업
        //INRAIL_UNLOADING,       // InRail 제품을 배출 위치로 이동 

        // Picker 1
        PICKER1_WAIT,               // Picker 1 대기 위치로 이동
        PICKER1_PICK_RAIL,          // Picker 1 InRail에서 제품을 집어 올린다.
        PICKER1_PLACE_STAGE1,       // Picker 1 Stage1에 제품을 내려놓는다.
        PICKER1_PLACE_STAGE2,       // Picker 1 Stage2에 제품을 내려놓는다.
        PICKER1_PICK_STAGE1,        // Picker 1 Stage1에서 제품을 집어올린다.

        // Picker 2
        PICKER2_WAIT,               // Picker 2 대기 위치로 이동
        PICKER2_PICK_STAGE1,        // Picker 2 Stage1에서 제품을 집어올린다.
        PICKER2_PICK_STAGE2,        // Picker 2 Stage2에서 제품을 집어올린다.
        PICKER2_PLACE_STAGE1,       // Picker 2 Stage1에 제품을 내려놓는다.
        PICKER2_PLACE_STAGE2,       // Picker 2 Stage2에 제품을 내려놓는다.
        PICKER2_PLACE_DRYER,        // Picker 2 Dryer에 제품을 내려놓는다.
        PICKER2_BEFORE_CHECK,       // Picker 2 Dryer에 제품을 내려놓기전 Vision 검사
        PICKER2_AFTER_CHECK,        // Picker 2 Dryer에 제품을 내려놓은 후 Vision 검사
        PICKER2_SPONGE_STRIP,       // Picker 2 Strip 밑면 Sponge Clean
        PICKER2_SPONGE_PICKER,      // Picker 2 Pickker 밑면 Sponge Clean
        PICKER2_BOTTOM_CLEAN,       // Picker 2 Strip Bottom clean 

        // Dryer
        DRYER_WAIT,             // Dryer 대기 위치로 이동
        DRYER_DRY,              // Dryer 건조 기능 수행
        DRYER_SENDOUT,          // Dryer 자재를 Out Conveyor로 Unloading 한다.

        // Out Conveyor
        OUTCONV_WAIT,           // Out-Conveyor 대기 위치로 이동
        OUTCONV_MOVE_UNLOAD,    // Out-Conveyor 배출 위치로 이동
        OUTCONV_LOADING,        // Out-Conveyor 제품을 Conveyor에 받아들인다.
        OUTCONV_UNLOADING,      // Out-Conveyor 제품을 다음 설비로 내보낸다.



    }


    // Sequence module 관리자
    public static class SeqManager
    {
        //private static SeqGrind _grind;
        private static Dictionary<ESequence, ISequence> _seqMap = new Dictionary<ESequence, ISequence>();
        private static Dictionary<ESequence, List<EAx>> _seqAxes = new Dictionary<ESequence, List<EAx>>();
        public static Dictionary<ESequence, List<EAx>> Axes => _seqAxes;
        private static Thread _thread;
        private static bool _isExit = false;
        private static bool _isChekcFinish = false;
        private static EManual _preManual = EManual.NONE;
        /// <summary>
        /// 현재 메뉴얼 동작중인 시퀀스
        /// </summary>
        private static ESequence _manSeq;

        private static bool _isShow = false;

        private static int _nManualSeq = -1;
        public static int CurrentManualSeq => _nManualSeq;     // 현재 Manual 실행중인 Sequence


        /// <summary>
        /// 지정 시퀀스에서 사용하는 축의 List를 조회한다.
        /// </summary>
        /// <param name="nKey">시퀀스 key</param>
        /// <returns>지정 시퀀스내에서 사용하는 축 List</returns>
        public static List<EAx> GetAxesList(ESequence nKey)
        {
            if (_seqAxes.ContainsKey(nKey) )
            {
                return _seqAxes[nKey];
            }

            return new List<EAx>();
        }

        /// <summary>
        /// 지정한 시퀀스 인스턴스를 조회한다.
        /// </summary>
        /// <param name="nKey">시퀀스 Key</param>
        /// <returns>지정 시퀀스의 인스턴스</returns>
        public static ISequence GetSeq(ESequence nKey)
        {
            if (_seqMap.ContainsKey(nKey))
            {
                return _seqMap[nKey];
            }

            return null;
        }


        public static void Initialize()
        {
            // 각 Module unit별 초기화
            _seqAxes[ESequence.INCONV] = new List<EAx>
            {
                EAx.IN_CONV_R1,         // In Conveyor 회전 R축 Master
                EAx.IN_CONV_R2,         // In Conveyor 회전 R축 Slave
                EAx.IN_CONV_Y1,         // In Conveyor 폭 조정 Y축
                EAx.IN_CONV_Y2,         // In Conveyor 위치 이동 Y축
                EAx.IN_CONV_BY,         // In Conveyor BCR Y축// Barcode Y
            };

            _seqAxes[ESequence.INRAIL] = new List<EAx>
            {
                EAx.IN_RAIL_Y,          // In rail 자재 폭 조절 Y축
                EAx.IN_RAIL_X,          // In Rail Feeder X축
                EAx.IN_RAIL_Z,          // In Rail Lifter Z축
                // EAx.IN_CONV_R1,         // In Conveyor R축 축 -> IN_RAIL_X 축으로 제품을 Loading시 동시에 회전을 시키도록 한다. (중복지정)
            };

            _seqAxes[ESequence.PICKER1] = new List<EAx>
            {
                EAx.PICKER1_X,          // Picker 1 X축
                EAx.PICKER1_Z,          // Picker 1 Z축
                EAx.PICKER1_R,          // Picker 1 R축
            };

            _seqAxes[ESequence.PICKER2] = new List<EAx>
            {
                EAx.PICKER2_X,          // Picker 2 X축
                EAx.PICKER2_Z,          // Picker 2 Z축
                EAx.PICKER2_R,          // Picker 2 R축
            };

            _seqAxes[ESequence.DRYER] = new List<EAx>
            {
                EAx.DRYER_X,            // Dryer Pusher X축
                EAx.DRYER_Z,            // Dryer Z축
                EAx.DRYER_R,            // Dryer Rotate R축
                EAx.DRYER_SR,           // Dryer Swing R축
            };


            _seqAxes[ESequence.OUTCONV] = new List<EAx>
            {
                EAx.OUT_CONV_R1,          // Out Conveyor 회전 R축 Master
                EAx.OUT_CONV_R2,          // Out Conveyor 회전 R축 Slave
                EAx.OUT_CONV_Y1,          // Out Conveyor 폭 조정 Y축
                EAx.OUT_CONV_Y2,          // Out Conveyor 위치 이동 Y축
            };


            _seqAxes[ESequence.STAGE1] = new List<EAx>
            {
                EAx.STAGE1_Y,           // Stage 1 Y축 (Table) 
                EAx.STAGE1_Z,           // Stage 1 Z축 (Spindle)
                EAx.STAGE1_PX,          // Stage 1 Probe X축
                EAx.STAGE1_PZ,          // Stage 1 Probe Z축
                EAx.STAGE1_DZ,          // Stage 1 Dresser Z축
                //삭제 EAx.STAGE1_R,           // Stage 1 Spindle R축
                EAx.STAGE1_VX,          // Stage 1 Vision X축
            };


            _seqAxes[ESequence.STAGE2] = new List<EAx>
            {
                EAx.STAGE2_Y,           // Stage 2 Y축 (Table) 
                EAx.STAGE2_Z,           // Stage 2 Z축 (Spindle)
                EAx.STAGE2_PX,          // Stage 2 Probe X축
                EAx.STAGE2_PZ,          // Stage 2 Probe Z축
                EAx.STAGE2_DZ,          // Stage 2 Dresser Z축
                // 삭제 EAx.STAGE2_R,           // Stage 2 Spindle R축
            };


            // 등록된 모든 축 정보에 EAx 값을 대입시킨다.
            foreach (List<EAx> axList in _seqAxes.Values)
            {
                for (int i = 0; i < axList.Count; i++)
                {

                }
            }


            // 각 Sequence들의 instance를 생성한다.

            _seqMap[ESequence.INCONV]   = new SeqInConv(ESequence.INCONV);      // 0,         // In Conveyor
            _seqMap[ESequence.INRAIL]   = new SeqInRail(ESequence.INRAIL);      // 1,         // In Rail
            _seqMap[ESequence.PICKER1]  = new SeqPicker1(ESequence.PICKER1);    // 2,        // Picker 1

            _seqMap[ESequence.STAGE1] = new SeqStage(Globals.STAGE_1);  // 3, Stage 1
            _seqMap[ESequence.STAGE2] = new SeqStage(Globals.STAGE_2);  // 4, Stage 2

            _seqMap[ESequence.PICKER2]  = new SeqPicker2(ESequence.PICKER2);    // 5,        // Picker 2
            _seqMap[ESequence.DRYER]    = new SeqDryer(ESequence.DRYER);        // 6,          // Dryer
            _seqMap[ESequence.OUTCONV]  = new SeqOutConv(ESequence.OUTCONV);    // 7,        // Cout Conveyor


            // 소속된 시퀀스들의 Data 초기화를 수행한다.,
            foreach (ISequence seq in _seqMap.Values)
            {
                seq.Initialize();
            }


            _thread = new Thread(new ThreadStart(_Loop));
            _thread.IsBackground = true;
            _thread.Priority = ThreadPriority.Normal;
            _thread.Start();
        }

        public static void Dispose()
        {
            _isExit = true;

            if (_thread != null && _thread.IsAlive)
            {
                _thread.Join(1000); // 최대 1초 기다림
            }

            _thread = null;
        }

        public static void Auto()
        {
            if (Data.State != EState.IDLE)
            { return; }

            foreach (var seq in _seqMap.Values)
            {
                seq.Start();
            }
        }

        public static void Manual(ESequence seq, EManual manual)
        {
            if (Data.State != EState.IDLE)
            { return; }

            EErr err = _seqMap[seq].PreCheck(manual);
            if (err != EErr.NONE)
            {
                Error.Set(err, "");
                return;
            }

            _nManualSeq = (int)seq;             // 현재 Manual 수행중인 시퀀스

            _seqMap[seq].Start(manual);
            _isChekcFinish = true;
            _preManual = manual;
            _manSeq = seq;
        }

        public static string GetManualName()
        {
            return GetManualName(_preManual);
        }

        public static string GetManualName(EManual seg)
        {
            if (Data.State == EState.AUTO) return "RUNNING";
            else if (Data.State == EState.MANUAL)
            {
                switch (seg)
                {
                    case EManual.GRD_SERVO_ON: return "SERVO ON";
                    case EManual.GRD_INITIAL: return "INITIAL";
                    case EManual.GRD_WAIT: return "MOVE WAIT";
                    case EManual.GRD_WARMUP: return "WARM UP";
                    case EManual.GRD_CLEAN_TABLE: return "TABLE CLEANING";
                    case EManual.GRD_CLEAN_STRIP: return "STRIP CLEANING";
                    case EManual.GRD_GRINDING: return "GRINDING";
                    case EManual.GRD_DRESSING: return "PAD DRESSING";
                    case EManual.GRD_DRESSING_TBL: return "TABLE WHEEL DRESSING";
                    case EManual.GRD_TABLE_GRINDING: return "TABLE GRINDING";
                    case EManual.GRD_MEASURE_PROBE: return "MEASURE PROBE";
                    case EManual.GRD_MEASURE_PROBE_REPEAT: return "REPEAT MEASURE PROBE";
                    case EManual.GRD_MEASURE_PAD: return "MEASURE PAD";
                    case EManual.GRD_MEASURE_WHEEL: return "MEASURE WHEEL";
                    case EManual.GRD_MEASURE_WHEEL_TBL: return "MEASURE TABLE WHEEL";
                    case EManual.GRD_MEASURE_DRESSER: return "MEASURE DRESSER";
                    case EManual.GRD_MEASURE_DRESSER_TBL: return "MEASURE TABLE DRESSER";
                    case EManual.GRD_MEASURE_TABLE: return "MEASURE TABLE";
                    case EManual.GRD_MEASURE_LASER: return "MEASURE LASER";
                    case EManual.GRD_MEASURE_ORIGIN: return "MEASURE ORIGIN";


                        // In-Conveyor
                    case EManual.INCONV_WAIT:           return "IN-CONVEYOR MOVE WAIT";         // In-Conveyor 대기 위치로 이동
                    case EManual.INCONV_MOVE_UNLOAD:    return "IN-CONVEYOR MOVEE UNLOAD";      // In-Conveyor 배출 위치로 이동
                    case EManual.INCONV_LOADING:        return "IN-CONVEYOR LOADING";           // In-Conveyor 제품 Loadding
                    case EManual.INCONV_UNLOADING:      return "IN-CONVEYOR UNLOADING";         // In-Conveyor 제품 InRail로 Unloading
                    case EManual.INCONV_BARCODE:        return "IN-CONVEYOR READ BARCODE";      // In-Conveyor 제품의 바코드를 읽는 작업
                    
                    // In-Rail
                    case EManual.INRAIL_WAIT:           return "INRAIL MOVE WAIT";          // InRail 대기 위치로 이동
                    case EManual.INRAIL_MOVE_LOAD:      return "INRAIL MOVE LOAD";          // InRail 제품을 받아들이는 위치로 이동
                    case EManual.INRAIL_LOADING:        return "INRAIL LOADING";            // InRail 제품을 받는 동작
                    case EManual.INRAIL_ALIGN:          return "INRAIL ALIGN";              // InRail 제품을 정위치로 정렬
                    case EManual.INRAIL_BARCODE:        return "INRAIL READ BARCODE";       // InRail 제품의 바코드를 읽는 작업
                    
                    // Picker 1
                    case EManual.PICKER1_WAIT:          return "PICKER1 MOVE WAIT";             // Picker 1 대기 위치로 이동
                    case EManual.PICKER1_PICK_RAIL:     return "PICKER1 PICKUP RAIL";           // Picker 1 InRail에서 제품을 집어 올린다.
                    case EManual.PICKER1_PLACE_STAGE1:  return "PICKER1 PLACE STAGE1";          // Picker 1 Stage1에 제품을 내려놓는다.
                    case EManual.PICKER1_PLACE_STAGE2:  return "PICKER1 PLACE STAGE2";          // Picker 1 Stage2에 제품을 내려놓는다.
                    case EManual.PICKER1_PICK_STAGE1:   return "PICKER1 PICKUP STAGE1";         // Picker 1 Stage1에서 제품을 집어올린다.
                    
                    // Picker 2
                    case EManual.PICKER2_WAIT:          return "PICKER2 MOVE WAIT";             // Picker 2 대기 위치로 이동
                    case EManual.PICKER2_PICK_STAGE1:   return "PICKER2 PICKUP STAGE1";         // Picker 2 Stage1에서 제품을 집어올린다.
                    case EManual.PICKER2_PICK_STAGE2:   return "PICKER2 PICKUP STAGE2";         // Picker 2 Stage2에서 제품을 집어올린다.
                    case EManual.PICKER2_PLACE_STAGE1:  return "PICKER2 PLACE STAGE1";          // Picker 2 Stage1에 제품을 내려놓는다.
                    case EManual.PICKER2_PLACE_STAGE2:  return "PICKER2 PLACE STAGE2";          // Picker 2 Stage2에 제품을 내려놓는다.
                    case EManual.PICKER2_PLACE_DRYER:   return "PICKER2 PLACE DRYER";           // Picker 2 Dryer에 제품을 내려놓는다.
                    case EManual.PICKER2_BEFORE_CHECK:  return "PICKER2 BEFORE VISION CHECK";   // Picker 2 Dryer에 제품을 내려놓기전 Vision 검사
                    case EManual.PICKER2_AFTER_CHECK:   return "PICKER2 AFTER VISON CHECK";     // Picker 2 Dryer에 제품을 내려놓은 후 Vision 검사
                    case EManual.PICKER2_SPONGE_STRIP:  return "PICKER2 STRIP SPONGE CLEAN";    // Picker 2 Strip 밑면 Sponge Clean
                    case EManual.PICKER2_SPONGE_PICKER: return "PICKER2 PICKER SPONGE CLEAN";   // Picker 2 Pickker 밑면 Sponge Clean
                    case EManual.PICKER2_BOTTOM_CLEAN:  return "PICKER2 BOTTOM CLEAN";          // Picker 2 Strip Bottom clean 

                    // Dryer
                    case EManual.DRYER_WAIT:            return "DRYER MOVE WAIT";               // Dryer 대기 위치로 이동
                    case EManual.DRYER_DRY:             return "DRYER DRYING";                  // Dryer 건조 기능 수행
                    case EManual.DRYER_SENDOUT:         return "DRYER SEND OUT";                // Dryer 자재를 Out Conveyor로 Unloading 한다.
                    
                    // Out Conveyor
                    case EManual.OUTCONV_WAIT:          return "OUT-CONVEYOR MOVE WAIT";        // Out-Conveyor 대기 위치로 이동
                    case EManual.OUTCONV_MOVE_UNLOAD:   return "OUT-CONVEYOR MOVE UNLOADING";   // Out-Conveyor 배출 위치로 이동
                    case EManual.OUTCONV_LOADING:       return "OUT-CONVEYOR LOADING";          // Out-Conveyor 제품을 Conveyor에 받아들인다.
                    case EManual.OUTCONV_UNLOADING:     return "OUT-CONVEYOR UNLOADING";        // Out-Conveyor 제품을 다음 설비로 내보낸다.

                    default: return seg.ToString();
                }
            }
            else
            { return ""; }
        }

        private static void _Start()
        {
            if (Data.State != EState.IDLE)
            { return; }

            if (!Data.IsButton[0])
                return;

            try
            {
                TInputMessage parm = new TInputMessage
                {
                    IsVisible2 = false,
                    Title1 = "Strip ID"
                };

                // 입력 루프: 취소하거나 유효값이 나올 때까지
                string stripId = "";
                while (true)
                {
                    var (ok, v1, _) = MessageManager.ShowInputBlocking(parm);
                    if (!ok)
                    {
                        MessageManager.ShowNotice(EMessageType.NOTICE, "시작이 취소되었습니다.");
                        return; // 시작 중단
                    }

                    if (string.IsNullOrWhiteSpace(v1))
                    {
                        MessageManager.ShowNotice(EMessageType.ERROR, "The strip ID has not been assigned.");
                        return;
                    }
                    else
                    {
                        stripId = v1;
                        break;
                    }
                }

                Data.Grind[0].StripID = stripId;

                EErr err = _seqMap[ESequence.STAGE1].PreCheck(EManual.GRD_GRINDING);
                if (err != EErr.NONE)
                {
                    Error.Set(err, "");
                    return;
                }

                _seqMap[ESequence.STAGE1].Start(EManual.GRD_GRINDING);
            }
            finally
            { 
                Data.IsButton[0] = false; 
            }
        }

        private static void _Stop()
        {
            if (Data.IsButton[1])
            {
                if (Data.State == EState.AUTO || Data.State == EState.MANUAL)
                {
                    foreach (var seq in _seqMap.Values)
                    {
                        seq.Stop();
                    }
                }
                Data.IsButton[1] = false;
            }
            else
            {
                // 스탑버튼이 안눌린상태에서 메인상태가 에러면 남은 시퀀스도 스탑으로 조정
                if (Data.State == EState.ERROR)
                {
                    foreach (var seq in _seqMap.Values)
                    {
                        if (seq.State == EState.AUTO || seq.State == EState.MANUAL)
                        { seq.Stop(); }
                    }
                }
            }
        }

        private static void _Reset()
        {
            if (Data.IsButton[2])
            {
                if (Data.State == EState.IDLE 
                 || Data.State == EState.ERROR)
                {
                    bool isReset = true;
                    foreach (var seq in _seqMap.Values)
                    {
                        seq.Reset();
                        if (seq.State == EState.ERROR)
                        { isReset = false; }
                    }

                    if (isReset)
                        Data.State = EState.IDLE;
                }
                Error.Reset();
                Data.IsButton[2] = false;
            }
        }

        private static void _Error()
        {
            if (Data.State == EState.ERROR)
            {
                foreach (var seq in _seqMap.Values)
                {
                    if (seq.State == EState.AUTO)
                    { seq.Stop(); }
                }
            }
        }

        private static void _Loop()
        {
            while(!_isExit)
            {
                _Monitoring();

                _Start();
                _Stop();
                _Reset();
                _Error();
                foreach (var seq in _seqMap.Values)
                {
                    seq.Run();
                }

                _CheckState();
                _CheckFinish();
                Thread.Sleep(1);
            }
        }

        /// <summary>
        /// 상시로 점검해야하는 경우
        /// </summary>
        private static void _Monitoring()
        {
            if ((DateTime.Now - Data.WarmLastTime).TotalMinutes > Option.General.WarmUp_Interval)
            { Data.IsWarm = false; }

            if (Data.State == EState.ERROR) { return; }

            if (!Io.Get(EIo.X_STAGE1_MAIN_AIR1))
            {
                Error.Set(EErr.MAIN_PRESSURE1_ERROR, "Air pressure #1 is low.");
            }
            else if (!Io.Get(EIo.X_STAGE1_MAIN_AIR2))
            {
                Error.Set(EErr.MAIN_PRESSURE2_ERROR, "Air pressure #2 is low.");
            }
            else if (!Io.Get(EIo.X_MAIN_GPS1_CONTROL_POWER))
            {
                Error.Set(EErr.MAIN_POWER_CONTROL_OFF, "The main control unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_GPS1_MOTOR_POWER))
            {
                Error.Set(EErr.MAIN_POWER_SERVO_OFF, "The servo unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_GPS1_SERVO_POWER))
            {
                Error.Set(EErr.MAIN_POWER_SERVO_CONTROL_OFF, "The servo control unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_GPS1_SPINDLEZ_POWER))
            {
                Error.Set(EErr.MAIN_POWER_SPINDLE_Z_OFF, "The spindle Z-axis unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_GPS2_SPINDLE_POWER))
            {
                Error.Set(EErr.MAIN_POWER_SPINDLE_OFF, "The spindle unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_GPS2_PUMP_POWER))
            {
                Error.Set(EErr.MAIN_POWER_PUMP_OFF, "The pump unit is not receiving power.");
            }
            //old else if (!Io.Get(EIo.X_STAGE1_SPINDLE_PCW_FLOW))
            else if (IoUnitManager.Get(EIoUnitID.SPINDLE1_COOLANT).Check(true, 3000) == EIoUnitStatus.ERROR)
            {
                // if (Data.State == EState.IDLE)
                // { 
                Spindle.Manager.GetSpl(0).Stop(); 
                // }

                Error.Set(EErr.STAGE1_SPINDLE_COOLANT_ERROR, "Spindle coolant low.");
            }
            else if (IoUnitManager.Get(EIoUnitID.SPINDLE2_COOLANT).Check(true, 3000) == EIoUnitStatus.ERROR)
            {
                // if (Data.State == EState.IDLE)
                // { 
                Spindle.Manager.GetSpl(1).Stop();
                // }

                Error.Set(EErr.STAGE2_SPINDLE_COOLANT_ERROR, "Spindle coolant low.");
            }
            else if (Data.State == EState.IDLE)
            {
                for (int i = 0; i < 2; i++)
                {
                    bool isOk = true;
                    EPump pump = IoUnitManager.PumpState(i);
                    if (pump == EPump.FLOW_LOW)
                    {
                        isOk = false;
                        EErr err = i == 0 ? EErr.STAGE1_PUMP_FLOW_LOW : EErr.STAGE2_PUMP_FLOW_LOW;
                        Error.Set(err, $"Pump{i + 1} flow low.");
                    }
                    else if (pump == EPump.TEMP_HIGH)
                    {
                        isOk = false;
                        EErr err = i == 0 ? EErr.STAGE1_PUMP_TEMP_HIGH : EErr.STAGE2_PUMP_TEMP_HIGH;
                        Error.Set(err, $"Pump{i + 1} temp. high.");
                    }
                    else if (pump == EPump.OVERLOAD)
                    {
                        isOk = false;
                        EErr err = i == 0 ? EErr.STAGE1_PUMP_OVERLOAD : EErr.STAGE2_PUMP_OVERLOAD;
                        Error.Set(err, $"Pump{i + 1} overload.");
                    }

                    if (!isOk)
                    {
                        Io.Set(i == 0 ? EIo.Y_MAIN_PUMP1_RUN : EIo.Y_MAIN_PUMP2_RUN, false);
                    }
                }
            }
        }

        private static void _CheckState()
        {
            if (Data.State == EState.ERROR) { return; }

            if (_seqMap.Values.Any(s => s.State == EState.ERROR)) Data.State = EState.ERROR;
            else if (_seqMap.Values.Any(s => s.State == EState.AUTO)) Data.State = EState.AUTO;
            else if (_seqMap.Values.Any(s => s.State == EState.MANUAL)) Data.State = EState.MANUAL;
            else if (_seqMap.Values.Any(s => s.State == EState.ToSTOP)) Data.State = EState.ToSTOP;
            else Data.State = EState.IDLE;
        }

        private static void _CheckFinish()
        {
            if (_isChekcFinish && Data.State == EState.IDLE && Data.CurSequence[_manSeq] == EManual.NONE)
            {
                _isChekcFinish = false;
                MessageManager.ShowNotice(EMessageType.NOTICE, $"{_preManual} Sequence Finish.");
            }

            if (Data.State == EState.ERROR)
            {
                _isChekcFinish = false;
            }
        }

    }
}

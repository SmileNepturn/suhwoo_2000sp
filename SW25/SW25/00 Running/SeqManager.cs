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
        GRD_MEASURE_WHEEL,
        GRD_MEASURE_WHEEL_TBL,
        GRD_MEASURE_DRESSER,
        GRD_MEASURE_DRESSER_TBL,
        GRD_MEASURE_TABLE,
        GRD_MEASURE_LASER,
        GRD_MEASURE_MECA,
    }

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



            _seqMap[ESequence.STAGE1] = new SeqStage(ESequence.STAGE1, 0);

            //_seqMap[ESequence.LOADER] = new SeqLoader(ESequence.LOADER);
            //_seqMap[ESequence.INRAIL] = new SeqInrail(ESequence.INRAIL);
            //_seqMap[ESequence.PICKER1] = new SeqInrail(ESequence.PICKER1);
            //_seqMap[ESequence.PICKER2] = new SeqInrail(ESequence.PICKER2);
            //_seqMap[ESequence.DRYER] = new SeqInrail(ESequence.DRYER);
            //_seqMap[ESequence.UNLOADER] = new SeqInrail(ESequence.UNLOADER);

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

            _seqMap[seq].Start(manual);
            _isChekcFinish = true;
            _preManual = manual;
            _manSeq = seq;
        }

        private async static void _Start()
        {
            if (Data.State != EState.IDLE)
            { return; }

            if (Data.IsButton[0] && !_isShow)
            {
                _isShow = true;
                TInputMessage parm = new TInputMessage
                {
                    IsVisible2 = false,
                    Title1 = "Strip ID"
                };
                var (isOk, value1, value2) = await MessageManager.ShowInputAsync(parm);
                if (isOk)
                {
                    Data.Grind[0].StripID = value1;
                    _seqMap[ESequence.STAGE1].Start(EManual.GRD_GRINDING);
                }
                _isShow = false;
            }
            Data.IsButton[0] = false;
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

            if (!Io.Get(EIo.X_MAIN_AIR1))
            {
                Error.Set(EErr.MAIN_PRESSURE1_ERROR, "Air pressure #1 is low.");
            }
            else if (!Io.Get(EIo.X_MAIN_AIR2))
            {
                Error.Set(EErr.MAIN_PRESSURE2_ERROR, "Air pressure #2 is low.");
            }
            else if (!Io.Get(EIo.X_MAIN_CONTROL_POWER_ON))
            {
                Error.Set(EErr.MAIN_POWER_CONTROL_OFF, "The main control unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_SERVO_POWER_ON))
            {
                Error.Set(EErr.MAIN_POWER_SERVO_OFF, "The servo unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_SERVO_CONTROL_POWER_ON))
            {
                Error.Set(EErr.MAIN_POWER_SERVO_CONTROL_OFF, "The servo control unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_SPINDLE_Z_POWER_ON))
            {
                Error.Set(EErr.MAIN_POWER_SPINDLE_Z_OFF, "The spindle Z-axis unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_SPINDLE_POWER_ON))
            {
                Error.Set(EErr.MAIN_POWER_SPINDLE_OFF, "The spindle unit is not receiving power.");
            }
            else if (!Io.Get(EIo.X_MAIN_PUMP_POWER_ON))
            {
                Error.Set(EErr.MAIN_POWER_PUMP_OFF, "The pump unit is not receiving power.");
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

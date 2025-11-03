using SwTools;
using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25.Sequence
{
    public partial class SeqStage
    {
        protected override void _Log(string msg, ELogLevel level = ELogLevel.INFO)
        {
            string line = LogManager.Instance.SeqLogLine(
                            State.ToString(),
                            Data.CurSequence[_seq].ToString(),
                            _step,
                            _stepSub,
                            msg);
            LogManager.Instance.Log(ELogType.SEQUENCE, level, line);
        }
        protected override void _Log(string msg, double pos)
        {
            string line = LogManager.Instance.SeqLogLine(
                           State.ToString(),
                           Data.CurSequence[_seq].ToString(),
                           _step,
                           _stepSub,
                           msg,
                           pos);
            LogManager.Instance.Log(ELogType.SEQUENCE, ELogLevel.INFO, line);
        }

        #region Spindle

        private void _SplRun(int rpm)
        {
            _timerSpl.Restart(TIMEOUT_SPL);

            if (IoUnitManager.Get(_SPINDLE_COOLANT).Check(false))
            { 
                IoUnitManager.Get(_SPINDLE_COOLANT).Set(true); 
            }

            _spl.Run(rpm);
            _Log($"Spindle run.  RPM:{rpm}");
        }

        private void _SplStop()
        {
            _timerSpl.Restart(TIMEOUT_SPL);
            _spl.Stop();
            _Log($"Spindle stop.");
        }

        private bool _IsSplReach(int rpm = 0)
        {
            if (_timerSpl.Check())
            {
                _Error(EErr.STAGE1_SPINDLE_ERROR, "Spindle run timeout.");
                return false;
            }

            bool busy = (rpm == 0 && !_spl.GetBusy()) || (rpm > 0 && _spl.GetBusy());

            if (busy && _spl.IsReach(rpm))
            {
                _Log($"Spindle has reached speed {rpm}.");
                return true;
            }

            return false;
        }

        #endregion

        #region Probe

        private EErr _PrbMeasure()
        {
            _prb.Measure();
            _timerPrb.Restart(TIMEOUT);
            _Log("Probe measure start.");
            return EErr.NONE;
        }

        private bool _IsPrbRecv(ref double val, ref EErr err)
        {
            err = EErr.NONE;
            if (_timerPrb.Check())
            {
                err = EErr.STAGE1_PROBE_ERROR;
                _Log("ERROR : Probe measure timeout.");
                return false;
            }

            if (_prb.IsRecv)
            {
                val = _prb.Value;
                _Log($"Probe measure finish.  Value:{val}mm");
                return true;
            }

            return false;
        }

        #endregion

        /// <summary>
        /// 탑클리너 업다운 동작
        /// </summary>
        /// <param name="act">UP/DOWN</param>
        /// <returns></returns>
        private bool _Func_TCleanDown(bool act)
        {
            string text = $"Top cleaner {(act ? "down" : "up")} ";
            return _ExecIoUnit(_TCLEANER_DOWN, act, EErr.STAGE1_TOPCLEANER_ERROR, text);
        }

        /// <summary>
        /// 탑클리너 스펀지 워터 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_TCleanSpongeOn(bool act)
        {
            string text = $"Top cleaner sponge water {(act ? "on" : "off")} ";
            return _ExecIoUnit(_TCLEANER_SPONGE, act, EErr.STAGE1_TOPCLEANER_SPONGE_WATER_ERROR, text);
        }

        /// <summary>
        /// 탑클리너 워터나이프 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_TCleanWKnifeOn(bool act)
        {
            string text = $"Top cleaner water knife {(act ? "on" : "off")} ";
            return _ExecIoUnit(_TCLEANER_WKNIFE, act, EErr.STAGE1_TOPCLEANER_WATER_KNIFE_ERROR, text);
        }

        /// <summary>
        /// 탑클리너 에어나이프 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_TCleanAKnifeOn(bool act)
        {
            string text = $"Top cleaner air knife {(act ? "on" : "off")} ";
            return _ExecIoUnit(_TCLEANER_AKNIFE, act, EErr.STAGE1_TOPCLEANER_AIR_KNIFE_ERROR, text);
        }

        /// <summary>
        /// 휠 냉각수 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_SplCoolantOn(bool act)
        {
            string text = $"Spindle coolant {(act ? "on" : "off")} ";
            return _ExecIoUnit(_SPINDLE_COOLANT, act, EErr.STAGE1_SPINDLE_COOLANT_ERROR, text);
        }

        /// <summary>
        /// 휠 절삭수 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_SplWaterOn(bool act)
        {
            string text = $"Spindle water {(act ? "on" : "off")} ";
            return _ExecIoUnit(_SPINDLE_WATER, act, EErr.STAGE1_SPINDLE_WATER_ERROR, text);
        }

        /// <summary>
        /// 휠 크리너 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_WCleanerOn(bool act)
        {
            string text = $"Wheel cleaner {(act ? "on" : "off")} ";
            return _ExecIoUnit(_WHEEL_CLEANER, act, EErr.STAGE1_WHEEL_CLEANER_ERROR, text);
        }

        /// <summary>
        /// 바닥 워터 온오프 동작 (워터 + 에어 믹스)
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_GrdWaterOn(bool act)
        {
            string text = $"Grinding water {(act ? "on" : "off")} ";
            return _ExecIoUnit(_GRINDING_WATER, act, EErr.STAGE1_GRINDING_WATER_ERROR, text);
        }

        /// <summary>
        /// 테이블 흡착 동작
        /// </summary>
        /// <param name="num">0:1번테이블  1:2번테이블</param>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_TableVacuumOn(int num, bool act)
        {
            string text = $"Table vacuum {num + 1} {(act ? "on" : "off")} ";
            return _ExecIoUnit(_TABLE_VACCUM + num, act, EErr.STAGE1_TABLE_VACUUM_TIMEOUT, text);
        }

        private bool _Func_TableEjectOn(bool act)
        {
            string text = $"Table eject {(act ? "on" : "off")} ";
            return _ExecIoUnit(_TABLE_EJECT, act, EErr.STAGE1_TABLE_EJECT_TIMEOUT, text);
        }

        private bool _Func_TableWaterOn(bool act)
        {
            string text = $"Table water {(act ? "on" : "off")} ";
            return _ExecIoUnit(_TABLE_WATER, act, EErr.STAGE1_TABLE_WATER_TIMEOUT, text);
        }

        /// <summary>
        /// 펌프 온오프 동작
        /// </summary>
        /// <param name="num">0:1번펌프  1:2번펌프</param>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_PumpRun(int num, bool act)
        {
            string text = $"Pump {num + 1} {(act ? "run" : "stop")} ";
            return _ExecIoUnit(_PUMP_RUN, act, EErr.STAGE1_PUMP_ERROR, text);
        }

        /// <summary>
        /// 레이저 에어(측정시 사용) 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_LaserAirOn(int head, bool act)
        {
            string text = $"Laser head {head + 1} air blower {(act ? "on" : "off")} ";
            return _ExecIoUnit(_LASER_AIR1 + head, act, EErr.STAGE1_LASER_ERROR, text);
        }

        private bool _Func_LaserAirAllOn(bool act)
        {
            bool result = _Func_LaserAirOn(0, act);
            result &= _Func_LaserAirOn(1, act);
            result &= _Func_LaserAirOn(2, act);
            return result;
        }

        /// <summary>
        /// 레이저 퍼지(측정시 사용) 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_LaserPurgeOn(int head, bool act)
        {
            string text = $"Laser head {head + 1} purge {(act ? "on" : "off")} ";
            return _ExecIoUnit(EIoUnitID.LASER1_PURGE1 + head, act, EErr.STAGE1_LASER_ERROR, text);
        }

        private bool _Func_LaserPurgeAllOn(bool act)
        {
            bool result = _Func_LaserPurgeOn(0, act);
            result &= _Func_LaserPurgeOn(1, act);
            result &= _Func_LaserPurgeOn(2, act);
            return result;
        }

        /// <summary>
        /// 프로브 블로우 온/오프
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_PrbBlowerOn(bool act)
        {
            string text = $"Probe blower {(act ? "on" : "off")} ";
            return _ExecIoUnit(_PROBE_BLOWER, act, EErr.STAGE1_PROBE_ERROR, text);
        }

        /// <summary>
        /// 바닥 워터 온오프 동작 (워터 + 에어 믹스)
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_PrbShutterOpen(bool act)
        {
            return true;

            //string text = $"Probe shutter {(act ? "open" : "close")} ";
            //EIoUnitStatus stat = IoUnitManager.Get(_PROBE_SHUTTER_OPEN).Set(act);
            //if (stat == EIoUnitStatus.ERROR)
            //{
            //    // 에러발생
            //    _Error(EErr.STAGE1_PROBE_SHUTTER_TIMEOUT, text + "timeout");
            //    return false;
            //}
            //else if (stat == EIoUnitStatus.DONE)
            //{
            //    _Log(text + "complete.");
            //    return true;
            //}

            //return false;
        }

        private bool _Func_AllWater(bool act)
        {
            bool result = _Func_TCleanSpongeOn(act);
            result &= _Func_TCleanWKnifeOn(act);
            result &= _Func_TableWaterOn(act);
            result &= _Func_SplWaterOn(act);
            result &= _Func_GrdWaterOn(act);
            result &= _Func_WCleanerOn(act);
            return result;
        }

        // IO Unit 동작 지령 및 조회
        private bool _ExecIoUnit(EIoUnitID id, bool act, EErr timeoutErr, string label)
        {
            // 동작 지시 + 상태 읽기
            var stat = IoUnitManager.Get(id).Set(act);

            // 상태가 바뀔 때만 로그/에러 남김
            EIoUnitStatus prev;
            if (!_ioLast.TryGetValue(id, out prev) || prev != stat)
            {
                switch (stat)
                {
                    case EIoUnitStatus.RUN:
                        _Log($"{label}running...");
                        break;

                    case EIoUnitStatus.DONE:
                        _Log($"{label}complete.");
                        break;

                    case EIoUnitStatus.ERROR:
                        _Error(timeoutErr, $"{label} timeout.");
                        break;
                }
                _ioLast[id] = stat;
            }

            // 완료일 때만 true, 그 외(false)면 계속 호출하여 진행/감시
            return stat == EIoUnitStatus.DONE;
        }

        #region Check


        /// <summary>
        /// 진공 흡착 상태인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_Vacuum()
        {
            return _io.Get((int)_ioX_TableVacumm);                  // Vacuum이 흡착된 상태인지여부
        }


        /// <summary>
        /// Strip Data가 존재하는가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_ExistStrip()
        {
            return false;
        }


        public bool Check_TSetterDetect()
        {
            if (Data.IsVirtual) { return false; }

            return !_io.Get((int)_ioX_ToolSetter);
        }

        public bool Check_TSetterOverloadDetect()
        {
            if (Data.IsVirtual) { return false; }

            return !_io.Get((int)_ioX_ToolSetterOver);
        }

        #endregion

        private void _Calc_Segment(out TSegment[] segs, int dataCount)
        {
            int cnt = _data.Recipe.Segment.Count + 1;    // 지정된 세그먼트 + 레퍼런스
            segs = new TSegment[cnt];

            // 레이저 측정시 총 이동거리
            double startTotal = PosSystem.GetTblPos_LsrStart(_number);
            double endTotal = PosSystem.GetTblPos_LsrEnd(_number);
            double distance = SwMath.Sub(endTotal, startTotal, 4);
            // 1mm 당 카운트 개수
            double cpm = SwMath.Div(dataCount, distance);  // count per mm

            // 레퍼런스 시작 위치선정
            double start = startTotal;
            double end = SwMath.Add(start, Option.Measures[_number].Laser.RefArea);

            segs[0].Begin = 0;  // 계산값보다 올림, 인덱스 벗어남 방지를 위해
            segs[0].End = (int)Math.Floor(SwMath.Sub( end,start) * cpm);   // 계산값보다 내림, 인덱스 벗어남 방지를 위해
            segs[0].Count = segs[0].End - segs[0].Begin + 1;

            for (int i = 1; i < cnt; i++)
            {
                int index = i - 1;
                 if (_data.Recipe.Segment.Segments[index].Use)
                 {
                    start = _data.Recipe.Segment.Segments[index].Start;
                    end = _data.Recipe.Segment.Segments[index].End;

                    segs[i].Begin = (int)Math.Ceiling(SwMath.Sub(start, startTotal) * cpm);  // 계산값보다 올림, 인덱스 벗어남 방지를 위해
                    segs[i].End = (int)Math.Floor(SwMath.Sub(end, startTotal) * cpm);   // 계산값보다 내림, 인덱스 벗어남 방지를 위해
                    segs[i].Count = segs[i].End - segs[i].Begin + 1;
                }
            }
        }

        /// <summary>
        /// 레이저 인덱스로 테이블축 포지션 위치 반환
        /// </summary>
        /// <param name="dataCount"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private double _Calc_LsrTablePos(int dataCount, int index)
        {
            // 레이저 측정시 총 이동거리
            double startTotal = PosSystem.GetTblPos_LsrStart(_number);
            double endTotal = PosSystem.GetTblPos_LsrEnd(_number);
            double distance = SwMath.Sub(endTotal, startTotal, 4);

            // X -> 시작점에서부터 인덱스
            // 전체길이 : 전체 개수 = X : 측정 인덱스
            // X = (전체길이 * 측정인덱스) / 전체개수
            double temp = SwMath.Mul(distance, index);
            temp = SwMath.Div(temp, dataCount);
            // 시작위치에서 인덱스 길이만큼 더해줘서 절대 좌표 획득
            return SwMath.Add(startTotal + PosBase.GetVal_Prb2Lsr(_number), temp);
        }

        /// <summary>
        /// 그라인딩/드레싱/테이블그라인딩 시작 높이 계산
        /// </summary>
        /// <param name="type"></param>
        /// <param name="isTable"></param>
        /// <returns></returns>
        private double _Calc_StartPos(EGrdType type, bool isTable = false)
        {
            double pos = 0;
            double contact = 0;

            if (Data.Mst.IsVirtualGrinding)
            {
                pos = Data.Mst.VirtualGrindingDepth;
                _Log($"Virtual grinding.  Depth:{Data.Mst.VirtualGrindingDepth}mm");
                return pos;
            }

            switch (type)
            {
                case EGrdType.GRINDING:
                    {
                        // 휠이 툴세터 닿는 위치
                        contact = _data.Pad.TipPosList.Min();
                        // 툴세터와 테이블의 차이값만큼 이동
                        pos = SwMath.Sub(contact, _data.GapTs2Tbl); // 휠이 테이블에 닿는 위치 게산
                        pos = SwMath.Sub(pos, _data.PrbResult[BEFORE].Max); // 휠이 테이블에 닿는 위치에서 자재 두꼐만큼 뺌
                        break;
                    }
                case EGrdType.DRESSING:
                    {
                        contact = isTable ? Data.Table[_number].Wheel.TipPosList.Min()
                                                        : _data.Pad.TipPosList.Min();  // 휠 툴세터 컨텍 위치
                        pos = SwMath.Sub(contact, _data.GapTs2Drs); // 휠 툴세터 컨텍 위치에서 툴세터와 드레셔와의 차이값 뺌
                        if (!isTable)
                        {
                            // 드레셔 측정시 다운상태에서 측정하기때문에 드레싱 시작위치에서는 Up 포지션 값만큼 들어줘야함
                            double dist = SwMath.Sub(PosBase.Grinds[_number].DrsZ_Up, PosBase.Grinds[_number].DrsZ_Wait);
                            pos = SwMath.Sub(pos, dist);
                        }
                        break;
                    }
                case EGrdType.TABLEGRD:
                    {
                        contact = Data.Table[_number].Wheel.TipPosList.Min();  // 휠 툴세터 컨텍 위치
                        pos = SwMath.Sub(contact, _data.GapTs2Tbl); // 휠 툴세터 컨텍 위치에서 툴세터와 테이블의 차이값 
                        break;
                    }
            }
            
            _Log($"Pad contact tool setter position:{contact}mm");
            _Log($"Start position:{pos}mm");

            return pos;
        }
    }
}

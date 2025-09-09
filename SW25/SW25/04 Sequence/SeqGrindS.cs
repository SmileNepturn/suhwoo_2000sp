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
            if (IoUnitManager.Get(EIoUnitID.SPINDLE_COOLANT).Check(false))
            { IoUnitManager.Get(EIoUnitID.SPINDLE_COOLANT).Set(true); }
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
                _Error(EErr.GRIND_SPINDLE_RUN_TIMEOUT);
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
                err = EErr.GRIND_PROBE_READ_TIMEOUT;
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
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.TCLEANER_DOWN).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_TOPCLEANER_MOVE_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Top cleaner {(act ? "down" : "up")} complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 탑클리너 스펀지 워터 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_TCleanSpongeOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.TCLEANER_SPONGE).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_TOPCLEANER_SPONGE_WATER_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Top cleaner sponge water {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 탑클리너 워터나이프 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_TCleanWKnifeOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.TCLEANER_WKNIFE).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_TOPCLEANER_WATER_KNIFE_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Top cleaner water knife {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 탑클리너 에어나이프 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_TCleanAKnifeOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.TCLEANER_AKNIFE).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_TOPCLEANER_AIR_KNIFE_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Top cleaner air knife {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 휠 냉각수 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_SplCoolantOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.SPINDLE_COOLANT).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_SPINDLE_COOLANT_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Spindle coolant {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 휠 절삭수 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_SplWaterOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.SPINDLE_WATER).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_SPINDLE_WATER_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Spindle water {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 휠 크리너 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_WCleanerOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.WHEEL_CLEANER).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_WHEEL_CLEANER_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Wheel cleaner {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 바닥 워터 온오프 동작 (워터 + 에어 믹스)
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_GrdWaterOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.GRINDING_WATER).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_GRINDING_WATER_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Grinding water {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 테이블 흡착 동작
        /// </summary>
        /// <param name="num">0:1번테이블  1:2번테이블</param>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_TableVacuum1On(int num, bool act)
        {
            string text = $"Table vacuum {num + 1} {(act ? "on" : "off")} ";
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.TABLE_VACCUM1 + num).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_TABLE_VACUUM_TIMEOUT, text + "timeout");
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log(text + "complete.");
                return true;
            }

            return false;
        }

        private bool _Func_TableEjectOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.TABLE_EJECT).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_TABLE_EJECT_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Table eject {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
        }

        private bool _Func_TableWaterOn(bool act)
        {
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.TABLE_WATER).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_TABLE_WATER_TIMEOUT);
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log($"Table water {(act ? "on" : "off")} complete.");
                return true;
            }

            return false;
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
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.PUMP1_RUN + num).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_PUMP_ERROR, text + "timeout");
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log(text + "complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 레이저 에어(측정시 사용) 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_LaserAirOn(int head, bool act)
        {
            string text = $"Laser head {head + 1} air blower {(act ? "on" : "off")} ";
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.LASER1_AIR + head).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_LASER_ERROR, text + "timeout");
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log(text + "complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 레이저 퍼지(측정시 사용) 온오프 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_LaserPurgeOn(int head, bool act)
        {
            string text = $"Laser head {head + 1} purge {(act ? "on" : "off")} ";
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.LASER1_PURGE + head).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_LASER_ERROR, text + "timeout");
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log(text + "complete.");
                return true;
            }

            return false;
        }

        /// <summary>
        /// 프로브 블로우 온/오프
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_PrbBlowerOn(bool act)
        {
            string text = $"Probe blower {(act ? "on" : "off")} ";
            EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.PROBE_BLOWER).Set(act);
            if (stat == EIoUnitStatus.ERROR)
            {
                // 에러발생
                _Error(EErr.GRIND_PROBE_BLOWER_TIMEOUT, text + "timeout");
                return false;
            }
            else if (stat == EIoUnitStatus.DONE)
            {
                _Log(text + "complete.");
                return true;
            }

            return false;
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
            //EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.PROBE_SHUTTER_OPEN).Set(act);
            //if (stat == EIoUnitStatus.ERROR)
            //{
            //    // 에러발생
            //    _Error(EErr.GRIND_PROBE_SHUTTER_TIMEOUT, text + "timeout");
            //    return false;
            //}
            //else if (stat == EIoUnitStatus.DONE)
            //{
            //    _Log(text + "complete.");
            //    return true;
            //}

            //return false;
        }

        public bool Func_AllWater(bool act)
        {
            bool result = false;
            if (_Func_TCleanSpongeOn(act) &&
                _Func_TCleanWKnifeOn(act) &&
                _Func_TableWaterOn(act) &&
                _Func_SplWaterOn(act) &&
                _Func_GrdWaterOn(act) &&
                _Func_WCleanerOn(act))
            { result = true; }
            return result;
        }

        #region Check

        public bool Check_TSetterDetect()
        {
            if (Data.IsVirtual) { return false; }

            return !_io.Get((int)EIo.X_GRIND_TOOLSETTER_DETECT);
        }

        public bool Check_TSetterOverloadDetect()
        {
            if (Data.IsVirtual) { return false; }

            return !_io.Get((int)EIo.X_GRIND_TOOLSETTER_OVERLOAD);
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
            distance = SwMath.Mul(distance, 1000);
            // 1um 당 카운트 개수
            double cpu = SwMath.Div(dataCount, distance);  // count per um

            // 레퍼런스 시작 위치선정
            double temp =  SwMath.Add(PosBase.Grinds[_number].Dim_Ts2TblCenter, PosBase.Grinds[_number].Dim_TblCenter2Insp);
            temp = SwMath.Add(PosBase.Grinds[_number].Tbl_Ts2Lsr, temp);

            double start = SwMath.Sub(temp, Option.Measures[_number].Laser.RefArea);
            double end = SwMath.Add(temp, Option.Measures[_number].Laser.RefArea);

            segs[0].Begin = (int)Math.Ceiling(start * cpu);  // 계산값보다 올림, 인덱스 벗어남 방지를 위해
            segs[0].End = (int)Math.Floor(end * cpu);   // 계산값보다 내림, 인덱스 벗어남 방지를 위해
            segs[0].Count = segs[0].End - segs[0].Begin + 1;

            for (int i = 1; i < cnt; i++)
            {
                int index = i - 1;
                 if (_data.Recipe.Segment.Segments[index].Use)
                 {
                    start = _data.Recipe.Segment.Segments[index].Start;
                    end = _data.Recipe.Segment.Segments[index].End;

                    segs[i].Begin = (int)Math.Ceiling(start * cpu);  // 계산값보다 올림, 인덱스 벗어남 방지를 위해
                    segs[i].End = (int)Math.Floor(end * cpu);   // 계산값보다 내림, 인덱스 벗어남 방지를 위해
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
            return SwMath.Add(startTotal, temp);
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
            switch (type)
            {
                case EGrdType.GRINDING:
                    {
                        // 휠이 툴세터 닿는 위치
                        contact = _data.Pad.TipPosList.Min();
                        // 툴세터와 테이블의 차이값만큼 이동
                        pos = SwMath.Sub(contact, _data.GapTs2Tbl); // 휠이 테이블에 닿는 위치 게산
                        SwMath.Sub(pos, _data.PrbData[BEFORE].Max); // 휠이 테이블에 닿는 위치에서 자재 두꼐만큼 뺌
                        break;
                    }
                case EGrdType.DRESSING:
                    {
                        contact = isTable ? Data.Table[_number].Wheel.TipPosList.Min()
                                                        : _data.Pad.TipPosList.Min();  // 휠 툴세터 컨텍 위치
                        pos = SwMath.Sub(contact, _data.GapTs2Drs); // 휠 툴세터 컨텍 위치에서 툴세터와 드레셔와의 차이값 뺌
                        break;
                    }
                case EGrdType.TABLEGRD:
                    {
                        contact = Data.Table[_number].Wheel.TipPosList.Min();  // 휠 툴세터 컨텍 위치
                        pos = SwMath.Sub(contact, _data.GapTs2Tbl); // 휠 툴세터 컨텍 위치에서 툴세터와 테이블의 차이값 
                        break;
                    }
            }
            if (Data.Mst.IsVirtualGrinding && pos > Data.Mst.VirtualGrindingDepth)
            {
                pos = SwMath.Sub(pos, Data.Mst.VirtualGrindingDepth);
                _Log($"Virtual grinding.  Depth:{Data.Mst.VirtualGrindingDepth}mm");
            }
            _Log($"Pad contact tool setter position:{contact}mm");
            _Log($"Start position:{pos}mm");

            return pos;
        }

        /// <summary>
        /// 측정 이후 대표값 산출
        /// </summary>
        /// <param name="key"></param>
        /// <param name="isPrb"></param>
        private void _Calc_StandardThickness(string key, bool isPrb)
        {
            double val = isPrb ? _data.PrbData[key].Max : _data.LsrThickness[key].Max;
            if (key == BEFORE)
            { _data.StdThicknessPre = val; }
            else
            { _data.StdThicknessPre = _data.StdThickness; }
            _data.StdThickness = val;

            _Log($"{(isPrb ? "Probe" : "Laser")} standard data.  Thickness-> Pre:{_data.StdThicknessPre}mm  Now:{val}mm");
        }
    }
}

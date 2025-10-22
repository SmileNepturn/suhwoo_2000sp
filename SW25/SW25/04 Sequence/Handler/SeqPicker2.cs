using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


// Picker 2 : Unload Pick and Place

namespace SW25.Sequence
{
    public partial class SeqPicker2
    {
        /// <summary>
        /// 시퀀스 런 동장 도중 항시 체크해야하는 항목 검사
        /// 에러 발생시 자체적으로 에러 발생
        /// </summary>
        protected override void _ContinuousCheck()
        {



        }

        protected override void _Error(EAx axis, string txt)
        {
            EErr err = EErr.NONE;

            switch (axis)
            {
                case EAx.PICKER2_X:          // Picker 2 X축
                    err = EErr.PICKER2_X_AXIS_ERROR;
                    break;

                case EAx.PICKER2_Z:          // Picker 2 Z축
                    err = EErr.PICKER2_Z_AXIS_ERROR;
                    break;

                case EAx.PICKER2_R:          // Picker 2 R축
                    err = EErr.PICKER2_R_AXIS_ERROR;
                    break;
            }

            txt = $"[{_axes[axis].GetName()}] " + txt;
            _Error(err, txt);
        }


        protected override void _Error(EErr err, string txt = "")
        {
            _step = 0;
            _stepSub = 0;
            _timer.Stop();

            _EStop();
            _done = EDone.Error;
            _seqSet = EManual.NONE;
            State = EState.ERROR;
            _work = null;
            _Log($"{err}:{txt}", ELogLevel.ERROR);
            Error.Set(err, txt);
        }

        protected override void _Null()
        {
            _step = 0;
            _stepSub = 0;
            _timer.Stop();

            _seqSet = EManual.NONE;
            Data.CurSequence[_seq] = EManual.NONE;
            State = EState.IDLE;

            _work = null;
        }

        protected override void _EStop()
        {
            // 모든축 긴급정지
            foreach (var axis in _axes.Values)
            {
                axis.EStop();
            }

            _Null();
        }

        protected override void _Init_First()
        {
            Data.CurSequence[_seq] = EManual.NONE;

            // 메뉴얼로 서보 오프 동작시에만 서보 오프, 그외에는 모두 서보 온
            if (State == EState.MANUAL && _seqSet == EManual.GRD_SERVO_OFF)
            { _isServo = false; }
            else { _isServo = true; }

            _Log("[WORK] Init First -> Init Servo");
            _done = EDone.Empty;
            _work = _Init_Servo;
        }

        protected override void _Init_Servo()
        {
            _Log("[WORK] Init Servo -> Init Initial");
            _work = _Init_Initial;
        }

        protected override void _Init_Initial()
        {
            _Log("[WORK] Init Initial -> Init End");
            _work = _Init_End;
        }

        protected override void _Init_End()
        {
            if (State == EState.AUTO)
            {
                _work = _Work_Standby;
            }
            else if (State == EState.MANUAL)
            {
                _Log("[WORK] Init Initial -> Manual");
                _work = _Work_Manual;
            }
            else
            {
                _Null();
            }
        }

        #region Work

        private void _Work_Standby()
        {
            if (State == EState.ToSTOP)
            {
                _Null();
                return;
            }
        }

        private void _Work_Manual()
        {
            switch (_seqSet)
            {
                default:
                    _Null();
                    break;
            }
        }

        /// <summary>
        /// 대기 위치로 이동한다.
        /// </summary>
        private void _Work_Wait()
        {
            Cycle_Wait();
            if (_done == EDone.Finish)
            {
                _Log("[WORK] Wait -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// 지정 Stage에서 제품을 집어올린다.
        /// </summary>
        private void _Work_PickupStage()
        {
            _nPickupStage = Globals.STAGE_1;        // 임시로 고정

            Cycle_PickupStage(_nPickupStage);
            if (_done == EDone.Finish)
            {
                _Log($"[WORK] PickupStage({_nPickupStage}) -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// 지정 Stage로 제품을 내려놓는다.
        /// </summary>
        private void _Work_PlaceStage()
        {
            _nPlaceStage = Globals.STAGE_1;        // 임시로 고정

            Cycle_PickupStage(_nPlaceStage);
            if (_done == EDone.Finish)
            {
                _Log($"[WORK] PlaceStage({_nPlaceStage}) -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// Sponge를 통한 Clean 작업을 수행한다.
        /// </summary>
        private void _Work_SpongeClean()
        {
            _nSpongeType = 0;           // 임시로 고정

            Cycle_SpongeClean(_nSpongeType);
            if (_done == EDone.Finish)
            {
                _Log($"[WORK] SpongeClean({_nSpongeType}) -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// Air/Water를 통한 바닥 청소를 수행한다.
        /// </summary>
        private void _Work_BottomClean()
        {
            Cycle_BottomClean();
            if (_done == EDone.Finish)
            {
                _Log("[WORK] BottomClean -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// IV를 통해 Dryer의 상태를 check한다.
        /// </summary>
        private void _Work_CheckDryer()
        {
            _nCheckType = 0; // 임시로 고정

            Cycle_CheckDryer(_nCheckType);
            if (_done == EDone.Finish)
            {
                _Log($"[WORK] CheckDryer({_nCheckType}) -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// Dryer에 제품을 내려놓는다.
        /// </summary>
        private void _Work_PlaceDryer()
        {
            Cycle_PlaceDryer();
            if (_done == EDone.Finish)
            {
                _Log($"[WORK] PlaceDryer -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        #endregion //of Work


        #region Cycle Sequence

        // Servo On/Off를 수행한다.
        public void Cycle_Servo(bool val)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        // 타이머 시작
                        _timer.Restart();
                        _done = EDone.Run;
                        if (_Check_Servo(val))
                        {
                            _Log($"Already all axes servo : {val}");
                            _step = STEP_FINISH;
                        }
                        else
                        {
                            _Init_AxesTimer();
                            _Log($"All axes set servo : {val}");
                            _step++;
                        }
                        break;
                    }

                case STEP_START + 1:
                    {
                        if (_Servo(val))
                        {
                            _Log("All axes set servo success.");
                            _step = STEP_FINISH;
                        }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log("Finish. Tack time : " + _Get_TactTime());
                        _step = 0;
                        break;
                    }
            }
        }

        /// <summary>
        /// 초기화를 수행한다.
        /// </summary>
        /// <param name="isForce">true : 모든절차 강제로 진행 </param>
        public void Cycle_Initial(bool isForce = false)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== INITIAL START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step = STEP_FINISH; }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }

        /// <summary>
        /// 대기 위치로 이동한다.
        /// </summary>
        public void Cycle_Wait()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== MOVE WAIT START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary>
        /// 지정 STAGE에 제품을 내려놓는다.
        /// </summary>
        /// <param name="nStage"> 0:Stage1, 1:Stage2</param>
        public void Cycle_PlaceStage(int nStage)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== PLACE STAGE START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== PLACE STAGE FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary>
        /// 지정 STAGE에서 제품을 집어올린다.
        /// </summary>
        /// <param name="nStage">0:Stage1, 1:Stage2</param>
        public void Cycle_PickupStage(int nStage)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== PICKUP STAGE START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== PICKUP STAGE FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }



        /// <summary>
        /// Sponge를 통해 바닥 청소를 한다.
        /// </summary>
        /// <param name="nType"> 0 : 자재, 1 : Picker</param>
        public void Cycle_SpongeClean(int nType)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== SPONGE CLEAN START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== SPONGE CLEAN FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary>
        /// Air/Water로 Bottom 청소를 한다.
        /// </summary>
        public void Cycle_BottomClean()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== BOTTOM CLEAN START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== BOTTOM CLEAN FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary>
        /// Dryer에 제품을 내려놓는다.
        /// </summary>
        public void Cycle_PlaceDryer()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== PLACE DRYER START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== PLACE DRYER FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary>
        /// Dryer에 제품안착 여부를 체크한다.
        /// </summary>
        /// <param name="nType"> 0 : Place전 안전여부 확인, 1 : Place 후 정상 안착 확인</param>
        public void Cycle_CheckDryer(int nType)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== CHECK DRYER START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== CHECK DRYER FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }



        /// <summary>
        /// 사이클 함수의 종료 루틴
        /// </summary>
        /// <param name="err"></param>
        /// <returns></returns>
        public EDone Sub_Final(out EErr err)
        {
            err = EErr.NONE;
            switch (_stepSub)
            {
                default:
                    {
                        err = EErr.PICKER2_INVALID_SEQUENCE_NUMBER;
                        return EDone.Error;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log("===== FINAL START =====");
                        // 타이머 시작
                        _timerSub.Restart();
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 1:    // [동작] 전체 축 정지
                    {
                        _MoveStop();
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 2:    // [동작] 전체 축 정지 확인
                    {
                        if (_IsStop())
                        { _stepSub++; }
                        return EDone.Run;
                    }

                case STEP_FINISH:   // 마무리
                    {
                        _timerSub.Stop();
                        _Log($"Tact time : {_Get_TactTime(true)}");
                        _Log("===== FINISH =====");
                        _stepSub = 0;
                        return (err == EErr.NONE) ? EDone.Finish : EDone.Error;
                    }
            }
        }

        #endregion
    }
}

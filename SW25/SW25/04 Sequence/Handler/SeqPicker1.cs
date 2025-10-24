using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


// Picker 1 : Load Pick and Place

namespace SW25.Sequence
{
    public partial class SeqPicker1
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
                case EAx.PICKER1_X:          // Picker 1 X축
                    err = EErr.PICKER1_X_AXIS_ERROR;
                    break;

                case EAx.PICKER1_Z:          // Picker 1 Z축
                    err = EErr.PICKER1_Z_AXIS_ERROR;
                    break;

                case EAx.PICKER1_R:          // Picker 1 R축
                    err = EErr.PICKER1_R_AXIS_ERROR;
                    break;

                case EAx.IN_RAIL_Z:          // InRail Z축
                    err = EErr.IN_RAIL_Z_AXIS_ERROR;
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

        // 대기 위치로 이동한다.
        private void _Work_Wait()
        {
            Cycle_Wait();
            if (_done == EDone.Finish)
            {
                _Log("[WORK] Wait -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { 
                _work = null; 
            }
        }

        /// <summary>
        /// InRail에서 제품을 집어올린다.
        /// </summary>
        private void _Work_PickupRail()
        {
            Cycle_PickupRail();
            if (_done == EDone.Finish)
            {
                _Log("[WORK] PickupRail -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            { 
                _work = null; 
            }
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
            { 
                _work = null; 
            }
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
            { 
                _work = null; 
            }
        }

        #endregion //of work -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --



        #region Cycle sequence

        // Motor Servo On/Off 진행
        public void Cycle_Servo(bool val)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER1_INVALID_SEQUENCE_NUMBER);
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

        // 초기화 수행
        public void Cycle_Initial(bool isForce = false)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER1_INVALID_SEQUENCE_NUMBER);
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
                        _Error(EErr.PICKER1_INVALID_SEQUENCE_NUMBER);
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
                        { _step = STEP_READY; }
                        break;
                    }



                case STEP_READY:  // Interlock check
                    {
                        // 1. 제품이 존재하는가 ? -> 진공 흡착중이면 절대로 진공을 끄면 않된다. (제품 파손 우려)
                        // 2. 

                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1:          // Z축을 대기 위치로 이동시킨다.
                    {
                       
                        _MoveF(_axZ, PosSystem.Handler.Picker1_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 1:  // Z축 이동완료 확인
                    {
                       
                        if ( _IsReach(_axZ) )
                        {
                            _step++; 
                        }
                        break;
                    }


                case STEP_ACTION1 + 2:          // R축과 X축을 대기 위치로 이동시킨다.
                    {

                        _MoveF(_axR, PosSystem.Handler.Picker1_Wait_R);          // 대기위치로 회전 시킨다.
                        _MoveF(_axX, PosSystem.Handler.Picker1_Wait_X);          // 대기위치로 회전 시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 3:  // R, X축 이동완료 확인
                    {

                        if (_IsReach(_axR) && _IsReach(_axX) )
                        {
                            _step= STEP_FINAL;
                        }
                        break;
                    }


                case STEP_FINAL:  // 완료 처리
                    {
                        //
                        // 

                        _step = STEP_FINISH;
                        break;
                    }



                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== MOVE WAIT FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }



        /// <summary>
        /// In Rail에서 제품을 집어올린다.
        /// </summary>
        public void Cycle_PickupRail()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== PICKUP RAIL START =====");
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
                        { _step = STEP_READY; }
                        break;
                    }


                case STEP_READY:  // Interlock check
                    {
                        // 1. Picker에 제품 정보가 존재하는가 ? -> 작업 불가능
                        if ( Check_StripExist(false) )
                        {
                            _Log("Detected Vacuum on, Already Exist Strip");
                            _Error(EErr.PICKER1_VACUUM_DETECT_ERROR, "Already Exist Strip");       // Picker 1 진공이 흡착된 상태 에러, 제품이 없어야 되는데 진공이 흡착되어있다.
                            break;
                        }

                        // 2. Picker에 제품이 존재하는가 ? -> 작업 불가능, Alarm 발생
                        if ( Check_Vacuum() )
                        {
                            _Log("Detected Vacuum on, Already Exist Strip");
                            _Error(EErr.PICKER1_VACUUM_DETECT_ERROR, "Already Exist Strip");       // Picker 1 진공이 흡착된 상태 에러, 제품이 없어야 되는데 진공이 흡착되어있다.
                            break;
                        }

                        // 3. In-Rail에 제품이 감지되고 있는가 ? -> 없으면 작업 불가능
                        if (!_pSeqInRail.Check_OnRailDetect())
                        {
                            _Log("Detected Vacuum on, Already Exist Strip");
                            _Error(EErr.PICKER1_VACUUM_DETECT_ERROR, "Already Exist Strip");       // Picker 1 진공이 흡착된 상태 에러, 제품이 없어야 되는데 진공이 흡착되어있다.
                            break;
                        }

                        _step = STEP_ACTION1;
                        break;
                    }

                case STEP_ACTION1:          // Z축을 대기 위치로 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker1_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 1:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 2:  // R축과 X축을 대기 위치로 이동시킨다.
                    {

                        _MoveF(_axX, PosSystem.Handler.Picker1_PickupRail_X);          // Rail 위치로 이동한다.
                        _MoveF(_axR, PosSystem.Handler.Picker1_PickupRail_R);          // 회전
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 3:  // R축, X축 이동완료 확인
                    {

                        if (_IsReach(_axX) && _IsReach(_axR))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 4:      // InRail Lifter Z 축과 Picker Z축을 동시에 이동 시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker1_PickupRail_Z - 10.0);       // Rail 위치 직전까지 Down 시킨다.
                        _MoveSingleF(_axisRailZ, PosSystem.Handler.InRail_LiftUp_Z);       // Lifter Up
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 5:  // R축, X축 이동완료 확인
                    {

                        if (_IsReach(_axX) && _IsReachSingle(_axisRailZ, PosSystem.Handler.InRail_LiftUp_Z))
                        {
                            _step++;
                        }
                        break;
                    }



                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== PICKUP RAIL FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary>
        /// 지정한 STAGE로 제품을 내려놓는다. 
        /// </summary>
        /// <param name="nStage">0:Stage1, 1:Stage2</param>
        public void Cycle_PlaceStage(int nStage)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER1_INVALID_SEQUENCE_NUMBER);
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
        /// 지정한 STAGE에서 제품을 집어올린다. 
        /// </summary>
        /// <param name="nStage">0:Stage1, 1:Stage2</param>
        public void Cycle_PickupStage(int nStage)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.PICKER1_INVALID_SEQUENCE_NUMBER);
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
                        err = EErr.PICKER1_INVALID_SEQUENCE_NUMBER;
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

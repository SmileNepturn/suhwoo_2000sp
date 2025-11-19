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

            _ioSponge.Set(false);           // Sponge Water off
            _ioBTCleanAir.Set(false);        // Air Blower off
            _ioBTCleanWater.Set(false);      // 물을 중지시킨다.
            _ioBTCleanSwing.Set(false);      // 초기 상태로 이동시킨다.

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


            if (State == EState.AUTO)               // Auto Run이면
            {
                // Strip Data가 존재하는가 ?
                if (StripMgr.IsStripExist((int)_seq))
                {
                    //
                    // Sensor 감지 상태를 확인한다.
                    //

                    // 제품을 Stage1에 내려놓도록 처리하도록 한다.
                    _work = _Work_WaitExist;
                    _Log("[WORK] Standby -> WaitExist");
                }
                else
                {
                    // 자재 데이터가 없는 경우

                    // Gripper X축과 Lifter Z축의 위치가 대기 위치인가 ?
                    if ( Check_WaitPosition() )
                    {
                        _work = _Work_WaitEmpty;                    // 자재가 존재하지않는 대기 상태로 간다.
                        _Log("[WORK] Standby -> WaitEmpty");
                    }
                    else
                    {
                        _work = _Work_Wait;                         // Loading 대기 위치로 이동시킨다.
                        _Log("[WORK] Standby -> Wait");
                    }
                }
            }
        }


        // Manual 
        private void _Work_Manual()
        {
            _workReturn = null;

            switch (_seqSet)
            {
                case EManual.PICKER2_WAIT:               // Picker 2 대기 위치로 이동
                    _work = _Work_Wait;
                    break;

                case EManual.PICKER2_PICK_STAGE1:           // Picker 2 Stage1에서 제품을 집어올린다.
                    _nPickupStage = Globals.STAGE_1;        // Stage 1을 작업대상으로 삼는다.
                    _work = _Work_PickupStage;
                    break;

                case EManual.PICKER2_PICK_STAGE2:           // Picker 2 Stage2에서 제품을 집어올린다.
                    _nPickupStage = Globals.STAGE_2;        // Stage 2을 작업대상으로 삼는다.
                    _work = _Work_PickupStage;
                    break;

                case EManual.PICKER2_PLACE_STAGE1:          // Picker 2 Stage1에 제품을 내려놓는다.
                    _nPlaceStage = Globals.STAGE_1;         // Stage 1을 작업대상으로 삼는다.
                    _work = _Work_PlaceStage;
                    break;

                case EManual.PICKER2_PLACE_STAGE2:          // Picker 2 Stage2에 제품을 내려놓는다.
                    _nPlaceStage = Globals.STAGE_2;         // Stage 2을 작업대상으로 삼는다.
                    _work = _Work_PickupStage;
                    break;

                case EManual.PICKER2_PLACE_DRYER:           // Picker 2 Dryer에 제품을 내려놓는다.
                    _work = _Work_PlaceDryer;
                    break;

                case EManual.PICKER2_BEFORE_CHECK:              // Picker 2 Dryer에 제품을 내려놓기전 Vision 검사
                    _nCheckType = EDryerCheckType.BeforePlace;  // IV를 통한 Vision check 종류
                    _work = _Work_CheckDryer;
                    break;

                case EManual.PICKER2_AFTER_CHECK:               // Picker 2 Dryer에 제품을 내려놓은 후 Vision 검사
                    _nCheckType = EDryerCheckType.AfterPlace;   // IV를 통한 Vision check 종류
                    _work = _Work_CheckDryer;
                    break;

                case EManual.PICKER2_SPONGE_STRIP:          // Picker 2 Strip 밑면 Sponge Clean
                    _nSpongeType = ESpongeType.Strip;       // Sponge를 통한 clean 작업의 종류
                    _work = _Work_SpongeClean;
                    break;

                case EManual.PICKER2_SPONGE_PICKER:         // Picker 2 Pickker 밑면 Sponge Clean
                    _nSpongeType = ESpongeType.Picker;       // Sponge를 통한 clean 작업의 종류
                    _work = _Work_SpongeClean;
                    break;

                case EManual.PICKER2_BOTTOM_CLEAN:          // Picker 2 Strip Bottom clean 
                    _work = _Work_BottomClean;
                    break;

                default:
                    _Null();
                    break;
            }
        }




        /// <summary>
        /// 자재가 없을 때 대기
        /// </summary>
        private void _Work_WaitEmpty()
        {
            // 1. Stage1에 자재가 있고, Stage2에 자재가 없다면 -> PickupStage1
            // 2. Stage2에 자재가 있다면 -> PickupStage2


            if (_pSeqStage1.GetUnloadRequest() && StripMgr.IsStripExist((int)ESequence.STAGE1)          // Stage1에서는 Unload 요청
                && _pSeqStage2.GetLoadRequest() && !StripMgr.IsStripExist((int)ESequence.STAGE2) )      // Stage2에서는 Load 요청
            {
                _LoadComplete = false;                      // Load 완료여부를 초기화 한다.

                _nPickupStage = Globals.STAGE_1;            // Stage1에서 자재를 집어올린다.
                _work = _Work_PickupStage;                  
                _Log($"[WORK] WaitEmpty -> PickupStage({_nPickupStage})");
            }
            else if (_pSeqStage2.GetUnloadRequest() && StripMgr.IsStripExist((int)ESequence.STAGE2) )   // Stage2에서 Unload 요청
            {
                _LoadComplete = false;                // Load 완료를 초기화 한다.

                _nPickupStage = Globals.STAGE_2;            // Stage2에서 자재를 집어올린다.
                _work = _Work_PickupStage;
                _Log($"[WORK] WaitEmpty -> PickupStage({_nPickupStage})");
            }

            // InConveyor에서 loading 가능하다는 신호가 감지되면
            //if (_pSeqInConv.GetUnloadRequest())
            //{
            //    _work = _Work_Loading;                          // 자재를 받아들이는 곳으로 간다.
            //    _Log("[WORK] WaitEmpty -> Loading");
            //}


        }


        /// <summary>
        /// 자재가 존재할 때 대기
        /// </summary>
        private void _Work_WaitExist()
        {
            _myStripItem = StripMgr.GetStripItem((int)_seq);            // Strip 데이터 조회

            if ( _myStripItem == null)          // 데이터가 존재하는 않는다면 예외상황 발생
            {
                // 실제 진공흡착도 파기되었는가 ?
                if ( !Check_Vacuum() )
                {
                    // 제품이 사라졌다.

                    _work = _Work_Wait;
                    _Log($"Removed stip Exception, WaitExist -> Wait");
                    return;
                }

                // 진공은 살아있는데, 제품 데이터가 사라졌을 경우 Alarm 처리
                _Log($"Removed strip data, but Hold on vacuum");
                _Error(EErr.PICKER1_DATA_MISSING_ERROR, "Removed strip data, but Hold on vacuum");
                return;
            }


            // Stage 2에서 Grinding 작업을 마치지 않았다면 Stage2로 보낸다.
            if ( _myStripItem.IsEventEnd((int)EStripEvent.Picker2_PickupStage2) == false )
            {
                _UnloadComplete = false;                // Unload 완료를 초기화 한다.

                _nPlaceStage = Globals.STAGE_2;            // Stage2로 자재를 내려놓도록 한다.
                _work = _Work_PlaceStage;
                _Log($"[WORK] _Work_WaitExist -> PlaceStage({_nPlaceStage})");
                return;
            }

            // Sponge Clean 작업을 마치지 않았는가 ?
            if ( _myStripItem.IsEventEnd((int)EStripEvent.Picker2_SpongeClean) == false )            // Picker 2로 Sponge Clean 수행
            {
                _nSpongeType = ESpongeType.Strip;       // Sponge를 통한 clean 작업의 종류 : 자재 clean
                _work = _Work_SpongeClean;
                _Log($"[WORK] _Work_WaitExist -> SpongeClean({_nSpongeType})");
                return;
            }

            // Bottom Clean 작업을 마치지 않았는가 ?
            if (_myStripItem.IsEventEnd((int)EStripEvent.Picker2_BottomClean) == false)            // Picker 2로 Bottom Clean 수행
            {
                _work = _Work_BottomClean;
                _Log($"[WORK] _Work_WaitExist -> BottomClean");
                return;
            }


            // Bottom Clean 작업을 마치지 않았는가 ?
            if (_myStripItem.IsEventEnd((int)EStripEvent.Picker2_BottomClean) == false)            // Picker 2로 Bottom Clean 수행
            {
                _work = _Work_BottomClean;
                _Log($"[WORK] _Work_WaitExist -> BottomClean");
                return;
            }

            // Dryer에 제품이 존재하지않고, 받을 준비가 되어있는가 ?
            if ( _pSeqDryer.GetLoadRequest() && StripMgr.IsStripExist((int)ESequence.DRYER) )
            {
                // Dryer에 내려 놓기전에 제품 유무를 확인하도록 한다.
                _nCheckType = EDryerCheckType.BeforePlace;
                _work = _Work_CheckDryer;
                _Log($"[WORK] _Work_WaitExist -> BottomClean");
                return;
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
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitEmpty;                        // 제품이 없을때 대기 상태로 간다.
                _Log("[WORK] Wait -> WaitEmpty");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }



        /// <summary>
        /// 지정 Stage에서 제품을 집어올린다.
        /// </summary>
        private void _Work_PickupStage()
        {
            Cycle_PickupStage(_nPickupStage);

            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitExist;                        // 제품이 존재할때 대기 상태로 간다.
                _Log($"[WORK] PickupStage({_nPickupStage}) -> WaitExist");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// 지정 Stage로 제품을 내려놓는다.
        /// </summary>
        private void _Work_PlaceStage()
        {
            Cycle_PickupStage(_nPlaceStage);

            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitEmpty;                        // 제품이 존재하지 않을때 대기 상태로 간다.
                _Log($"[WORK] PlaceStage({_nPlaceStage}) -> WaitEmpty");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }




        /// <summary>
        /// Sponge를 통한 Clean 작업을 수행한다.
        /// </summary>
        private void _Work_SpongeClean()
        {
            Cycle_SpongeClean(_nSpongeType);

            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                // 자재없이 Picker clean mode였다면 
                if ( _nSpongeType == ESpongeType.Picker )
                {
                    _work = _Work_WaitEmpty;                        // 제품이 존재하지 않을때 대기 상태로 간다.
                    _Log($"[WORK] SpongeClean({_nSpongeType}) -> WaitEmpty");
                }
                else
                {
                    // Dryer가 제품을 받을 수 있는 상황인재 제품을 들고 대기 하는 곳으로 간다.
                    _work = _Work_WaitExist;                        // 제품이 존재하는 대기 상태로 간다.
                    
                    _Log($"[WORK] SpongeClean({_nSpongeType}) -> WaitEmpty");
                }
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
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitExist;                        // 제품이 존재하는 대기 상태로 간다.
                _Log($"[WORK] BottomClean -> WaitExist");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// IV를 통해 Dryer의 상태를 check한다.
        /// </summary>
        private void _Work_CheckDryer()
        {
            Cycle_CheckDryer(_nCheckType);

            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 

                // 자재를 Dryer에 내려놓기전에 체크하여 통과하였다면
                if (_nCheckType == EDryerCheckType.BeforePlace)
                {
                    _work = _Work_PlaceDryer;                        // Dryer에 제품을 내려놓는다.
                    _Log($"[WORK] SpongeClean({_nSpongeType}) -> WaitEmpty");
                }
                else
                {

                    // Option에 따라서 Picker Clean을 수행한다.
                    _nSpongeType = ESpongeType.Picker;                  // Picker Clean
                    _work = _Work_SpongeClean;                          // 제품이 존재하지 않을때 대기 상태로 간다.
                    _Log($"[WORK] SpongeClean({_nSpongeType}) -> WaitEmpty");
                }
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
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 

                // Place 이후 자재 놓여진 상태를 화인하는 After checkk를 수행한다.\
                _nCheckType = EDryerCheckType.AfterPlace;
                _work = _Work_CheckDryer;                        // 제품이 제대로 놓여졌는지 Chceck하는 순서로 간다.
                _Log($"[WORK] PlaceDryere -> CheckDryer({_nCheckType})");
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
        /// 
        /// 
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
                        Data.CurSequence[_seq] = EManual.PICKER2_WAIT; // FmMain 화면에 표시하기 위함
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


                case STEP_ACTION1 + 2:          // R축과 X축을 대기 위치로 이동시킨다.
                    {

                        _MoveF(_axR, PosSystem.Handler.Picker1_Wait_R);          // 대기위치로 회전 시킨다.
                        _MoveF(_axX, PosSystem.Handler.Picker1_Wait_X);          // 대기위치로 회전 시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 3:  // R, X축 이동완료 확인
                    {

                        if (_IsReach(_axR) && _IsReach(_axX))
                        {
                            _step = STEP_FINAL;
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
        /// 지정한 STAGE로 제품을 내려놓는다. 
        /// </summary>
        /// <param name="nStage">0:Stage1, 1:Stage2</param>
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
                        // Place Stage1 Event 시작
                        StripMgr.SetEventStart((int)_seq, (nStage == Globals.STAGE_1) ? (int)EStripEvent.Picker2_PlaceStage1 : (int)EStripEvent.Picker2_PlaceStage2);            // Picker 1에서 Stage로 제품을 내려놓음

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
                        { _step = STEP_READY; }
                        break;
                    }



                case STEP_READY:  // Interlock check
                    {
                        // Target 대상 지정
                        if (nStage == Globals.STAGE_1)
                        {
                            _pTargetStage = _pSeqStage1;                    // Pickup / Place의 대상이되는 Stage, 기본값으로 Stage 1 지정
                            _nPlaceStage = Globals.STAGE_1;                 // Place 작업을 진행중인 대상 Stage

                            _dbPosX = PosSystem.Handler.Picker2_PickupS1_X;                 // X축 목표 위치 = Stage 1 X축 위치
                            _dbPosZ = PosSystem.Handler.Picker2_PickupS1_Z;                 // Z축 목표 위치 = Stage 1 Z축 위치
                            _dbPosR = PosSystem.Handler.Picker2_PickupS1_R;                 // R축 목표 위치 = Stage 1 R축 위치
                        }
                        else
                        {
                            _pTargetStage = _pSeqStage2;
                            _nPlaceStage = Globals.STAGE_2;                 // Place 작업을 진행중인 대상 Stage

                            _dbPosX = PosSystem.Handler.Picker2_PickupS2_X;                 // X축 목표 위치 = Stage 2 X축 위치
                            _dbPosZ = PosSystem.Handler.Picker2_PickupS2_Z;                 // Z축 목표 위치 = Stage 2 Z축 위치
                            _dbPosR = PosSystem.Handler.Picker2_PickupS2_R;                 // R축 목표 위치 = Stage 2 R축 위치
                        }


                        // 1. Picker에 제품 정보가 존재하지 않는가 ? -> 작업 불가능
                        if (!Check_StripExist(false))
                        {
                            _Log("Not Exist Strip data");
                            _Error(EErr.PICKER2_DATA_MISSING_ERROR, "Not Exist Strip data");    // Picker 2 진공이 흡착된 상태와 제품 데이터의 상태와 일치하지 않음
                            break;
                        }

                        // 2. Picker에 제품이 존재하지 않는가 ? -> 작업 불가능, Alarm 발생
                        if (!Check_Vacuum())
                        {
                            _Log("Not Detected Vacuum on");
                            _Error(EErr.PICKER2_VACUUM_NOT_DETECT_ERROR, "Not Vacuum state, Not Exist Strip");  // Picker 1 진공이 파기된된 상태 에러, 제품이 존재하지 않는다.
                            break;
                        }

                        // 3. 지정 Stage에 제품이 감지되고 있는가 ? -> 존재하면 작업 불가능
                        if (_pTargetStage.Check_Vacuum()) // _pTargetStage.Check_ExistStrip() // Data도 확인 필요
                        {
                            _Log("Detected Vacuum on, Already Exist Strip");
                            _Error(EErr.PICKER2_VACUUM_DETECT_ERROR, "Already Exist Strip");       // Picker 1 진공이 흡착된 상태 에러, 제품이 없어야 되는데 진공이 흡착되어있다.
                            break;
                        }

                        _LastError = EErr.NONE;             // 아직 밝생된 알람이 없다.

                        _step = STEP_ACTION1;
                        break;
                    }

                case STEP_ACTION1:          // Z축을 대기 위치로 상승 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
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

                case STEP_ACTION1 + 2:  // R축과 X축을 지정한 Stage 위치로 이동시킨다.
                    {

                        _MoveF(_axX, _dbPosX);          // 지정 Stage 위치로 이동한다.
                        _MoveF(_axR, _dbPosR);          // 회전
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


                case STEP_ACTION1 + 4:  // Stage 상태 확인
                    {
                        // Y축이 정상 위치인가 ?
                        // 자재가 없고, 진공이 파기 상태인가 ?

                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 5:  // Z축을 Stage 위치로 이동시킨다.
                    {
                        Data.CurSequence[_seq] = (_nPlaceStage == Globals.STAGE_1) ? EManual.PICKER2_PLACE_STAGE1 : EManual.PICKER2_PLACE_STAGE2; // FmMain 화면에 표시하기 위함
                        _MoveF(_axZ, _dbPosZ - 10);         // 지정 Stage 위치로 이동한다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 6:  // Z축 고속 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 7:  // Z축을 Stage 위치로 저속 이동시킨다.
                    {
                        // Load Cell 압력 감지를 시작한다.
                        // Table Vacuum을 시도한다.
                        _Func_StageVacuum(_nPlaceStage, true, false);           // Table 흡착을 시작한다.

                        _MoveS(_axZ, _dbPosZ);         // 지정 Stage 위치로 이동한다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 8:  // Z축 저속 이동완료 확인
                    {
                        // Load-Cell 감지를 모니터링 한다.
                        if (Check_LoadCellHigh() || Check_LoadCellNormal() || Check_StageVacuum(_nPlaceStage))
                        {
                            _EStop();               // 축 이동을 긴급 정지 시킨다.
                            _tmrAction.Restart();     // 축 정지 Timer

                            // 진공압이 형성되었다면 정상 처리
                            if (Check_StageVacuum(_nPlaceStage))
                            {
                                _Log($"Detected Table {_nPlaceStage} Vacuum On");
                                _step++;
                                break;
                            }

                            // 진공흡착없이 Load 초과가 발생하였다.
                            if (Check_LoadCellHigh() || Check_LoadCellNormal())
                            {
                                _Log("Detected Load-Cell Limit Sensor");
                                // _Log("Detected Load-Cell Limit error, goto Exception process");
                                // _step = STEP_EXCEPTION1;            // 예외 처리로 간다.
                                _step++;
                                break;
                            }


                        }

                        // 진공이 형성되지 않거나 Load-Cell의 Alarm이 으면 지정 위치까지 내려간다.
                        if (_IsReach(_axZ))
                        {
                            _tmrVacuum.Restart();                          // 진공 흡착 Timer를 재기 시작한다.
                            _step = STEP_ACTION1 + 10;                     // 축이 완전히 정지된 후에는 축 정지 확인 Step은 건너뛴다.
                        }
                        break;
                    }


                case STEP_ACTION1 + 9:  // Z축이 완전히 정지하였는가 ?
                    {
                        // 축 이동이 확실히 멈추었다면
                        if (_IsStop(_axZ))
                        {
                            _tmrVacuum.Restart();                          // 진공 흡착 Timer를 재기 시작한다.
                            _step++;
                            break;
                        }

                        // 이곳에 올 일은 없지만 논리적 빈틈을 방지하기 위한 처리, EStop이후 Z축이 정지 상태가 되지 않을경우 알람처리
                        if (_tmrAction.Elapsed.TotalMilliseconds > (3 * 1000))   // 
                        {
                            _Log($"Picker-Z Axis E-Stop timeout : {_tmrAction.Elapsed.TotalMilliseconds} of { 3 } sec");          // 소요시간 기록
                            _Error(_axZ, "Z-Axis EStop Timeover");
                            break;
                        }


                    }
                    break;


                case STEP_ACTION1 + 10:  // 진공 흡착이 되었는가 ?
                    {
                        // 진공압이 형성되었다면 정상 처리
                        if (Check_StageVacuum(_nPlaceStage))
                        {
                            _Log("Detected Table Vacuum On");

                            //
                            // Data 이동
                            //

                            // Place Stage Event 종료
                            StripMgr.SetEventEnd((int)_seq, (nStage == Globals.STAGE_1) ? (int)EStripEvent.Picker2_PlaceStage1 : (int)EStripEvent.Picker2_PlaceStage2);            // Picker 1에서 Stage로 제품을 내려놓음

                            // Picker1의 Data를 Target Stage로 이동시킨다.
                            _Log($"Strip Data Move : {StripMgr.GetInnerID((int)_seq)}, Picker2 -> Stage({nStage})");
                            StripMgr.DataMove((int)_seq, (nStage == Globals.STAGE_1) ? (int)ESequence.STAGE1 : (int)ESequence.STAGE2);

                            _Func_PickerVacuum(false, false);               // 진공을 꺼준다.
                            _step++;
                            break;
                        }

                        // 지정 시간이 경과되었다면 
                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrVacuum.Elapsed.TotalMilliseconds > (5 * 1000))   // 
                        {
                            _LastError = (_nPlaceStage == Globals.STAGE_1) ? EErr.STAGE1_TABLE_VACUUM_TIMEOUT : EErr.STAGE1_TABLE_VACUUM_TIMEOUT;     // Table Vacuum On 실패

                            _Log($"Stage {_nPlaceStage} Vacuum timeout : {_tmrVacuum.Elapsed.TotalMilliseconds} of { 5 } sec");          // 소요시간 기록

                            // 예외 처리로 간다.
                            _step = STEP_EXCEPTION1;        // Place를 포기학고 다시 제품을 집어올린다.
                            break;
                        }
                    }
                    break;


                case STEP_ACTION1 + 11:  // Table의 Vacuum 형성이 되었다. Picker의 진공을 파기한다.
                    {
                        // Stage Table 진공 파기
                        if (_Func_PickerEject(true, true))
                        {
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 12:      // Z축을 살짝 들어올린다.
                    {
                        _MoveS(_axZ, _dbPosZ - 10);         // 천천히 Picker를 들어올린다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 13:      // Z축 이동이 완료되면 
                    {
                        // 진공이 형성되지 않거나 Load-Cell의 Alarm이 으면 지정 위치까지 내려간다.
                        if (_IsReach(_axZ))
                        {
                            _Func_PickerEject(false, false);            // Picker Eject를 꺼준다.
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 14:          // Z축을 대기 위치로 상승 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 15:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step = STEP_FINAL;
                        }
                        break;
                    }


                // 예외 처리, Stage Table의 진공 흡착 실패시 처리
                case STEP_EXCEPTION1:
                    {
                        // Table의 진공을 파기한다.
                        _Func_StageVacuum(_nPlaceStage, false, false);           // Table 흡착을 파기한다.
                        _step++;
                    }
                    break;

                case STEP_EXCEPTION1 + 1:
                    {
                        // Table의 진공을 파기하기위해 Eject를 진행한다.
                        if (_Func_StageEject(_nPlaceStage, true, true))          // Table Eject를 실행하여 잔압을 제거한다.\
                        {
                            _step++;
                        }
                    }
                    break;


                case STEP_EXCEPTION1 + 2:      // Z축을 살짝 들어올린다.
                    {
                        _MoveS(_axZ, _dbPosZ - 10);         // 천천히 Picker를 들어올린다.
                        _step++;
                    }
                    break;


                case STEP_EXCEPTION1 + 3:      // Z축 이동이 완료되면 
                    {
                        // 들어 올리는 동안 Picker의 진공이 파기되지 않는지 감시한다.
                        if (!Check_Vacuum())
                        {
                            //  Picker의 진공이 파기되었다면 즉시 중지
                            _EStop();               // 축 이동을 긴급 정지 시킨다.
                            _Log($"Place stage {_nPlaceStage} Exception process error : Picker vacuumm off - in Slow move up");       // Exception 처리중에 오류발생
                            _Error(EErr.PICKER2_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPlaceStage} place Exception process");
                            break;
                        }

                        // 진공이 형성되지 않거나 Load-Cell의 Alarm이 으면 지정 위치까지 내려간다.
                        if (_IsReach(_axZ))
                        {
                            _Func_PickerEject(false, false);            // Picker Eject를 꺼준다.
                            _step++;
                        }
                    }
                    break;


                case STEP_EXCEPTION1 + 4:          // Z축을 대기 위치로 상승 이동시킨다.
                    {
                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;


                case STEP_EXCEPTION1 + 5:  // Z축 이동완료 확인
                    {
                        // 들어 올리는 동안 Picker의 진공이 파기되지 않는지 감시한다.
                        if (!Check_Vacuum())
                        {
                            //  Picker의 진공이 파기되었다면 즉시 중지
                            _EStop();               // 축 이동을 긴급 정지 시킨다.
                            _Log($"Place stage {_nPlaceStage} Exception process error : Picker vacuumm off - in Fast move up");       // Exception 처리중에 오류발생
                            _Error(EErr.PICKER2_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPlaceStage} place Exception process");
                            break;
                        }

                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_EXCEPTION1 + 6:  // Z축 이동완료 확인
                    {
                        // 들어 올리는 동안 Picker의 진공이 파기되지 않는지 감시한다.
                        if (!Check_Vacuum())
                        {
                            //  Picker의 진공이 파기되었다면 즉시 중지

                            //
                            //
                            //

                            _Log($"Place stage {_nPlaceStage} Exception process error : Picker vacuumm off - at Move finished");       // Exception 처리중에 오류발생
                            _Error(EErr.PICKER2_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPlaceStage} place Exception process");
                            break;
                        }

                        //
                        // 
                        //

                        _Log($"Place stage {_nPlaceStage} Exception process end, Set Alarm : {_LastError}");       // Exception 처리, Eror 
                        _Error(_LastError, $"Error on Stage {_nPlaceStage} place process");
                        break;
                    }





                case STEP_FINAL:  // 정상 완료 처리
                    {

                        //
                        //
                        //

                        _step = STEP_FINISH;
                        break;
                    }


                case STEP_FINISH:
                    {
                        // End Event 처리를 데이터 이동시 처리해준다.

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
                        _Error(EErr.PICKER2_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        // Pickup Stage Event 시작
                        if (nStage == Globals.STAGE_1)
                        {
                            StripMgr.SetEventStart((int)ESequence.STAGE1, (int)EStripEvent.Picker2_PickupStage1);            // Picker로 Stage1에서 제품을 집어올림
                        }
                        else
                        {
                            StripMgr.SetEventStart((int)ESequence.STAGE2, (int)EStripEvent.Picker2_PickupStage2);            // Picker로 Stage1에서 제품을 집어올림
                        }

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


                case STEP_READY:  // Interlock check
                    {
                        // Target 대상 지정
                        if (nStage == Globals.STAGE_1)
                        {
                            _pTargetStage = _pSeqStage1;                        // Pickup / Place의 대상이되는 Stage, 기본값으로 Stage 1 지정
                            _nPickupStage = Globals.STAGE_1;                    // Pickup 작업을 진행중인 대상 Stage

                            _dbPosX = PosSystem.Handler.Picker2_PickupS1_X;      // X축 목표 위치 = Stage 1 X축 위치
                            _dbPosZ = PosSystem.Handler.Picker2_PickupS1_Z;      // Z축 목표 위치 = Stage 1 Z축 위치
                            _dbPosR = PosSystem.Handler.Picker2_PickupS1_R;      // R축 목표 위치 = Stage 1 R축 위치
                        }
                        else
                        {
                            _pTargetStage = _pSeqStage2;
                            _nPickupStage = Globals.STAGE_2;                     // Pickup 작업을 진행중인 대상 Stage

                            _dbPosX = PosSystem.Handler.Picker2_PickupS2_X;       // X축 목표 위치 = Stage 2 X축 위치
                            _dbPosZ = PosSystem.Handler.Picker2_PickupS2_Z;       // Z축 목표 위치 = Stage 2 Z축 위치
                            _dbPosR = PosSystem.Handler.Picker2_PickupS2_R;       // R축 목표 위치 = Stage 2 R축 위치
                        }


                        // 1. Picker에 제품 정보가 존재하는가 ? -> 작업 불가능
                        if (Check_StripExist(false))
                        {
                            _Log("Already Exist Strip data");
                            _Error(EErr.PICKER2_DATA_MISSING_ERROR, "Already Exist Strip data");    // Picker 2 진공이 흡착된 상태와 제품 데이터의 상태와 일치하지 않음
                            break;
                        }

                        // 2. Picker에 제품이 존재하는가 ? -> 작업 불가능, Alarm 발생
                        if (Check_Vacuum())
                        {
                            _Log("Already Detected Vacuum on");
                            _Error(EErr.PICKER2_VACUUM_DETECT_ERROR, "Vacuum state, Already Exist Strip");  // Picker 1 진공이 흡착된 상태 에러, 이미 제품이 존재한다.
                            break;
                        }

                        // 3. 지정 Stage에 제품이 감지되지 않는가 ? -> 존재하지 않으면 작업 불가능
                        if (!_pTargetStage.Check_Vacuum()) // _pTargetStage.Check_ExistStrip() // Data도 확인 필요
                        {
                            _Log("Detected Vacuum off, Not Exist Strip on Table");

                            _Error((_nPickupStage == Globals.STAGE_1) ? EErr.STAGE1_TABLE_VACUUM_ERROR : EErr.STAGE2_TABLE_VACUUM_ERROR, $"Not Exist Strip on Stage Table {_nPickupStage}");
                            break;
                        }

                        _LastError = EErr.NONE;             // 아직 밝생된 알람이 없다.

                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1:          // Z축을 대기 위치로 상승 이동시킨다.
                    {
                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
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

                case STEP_ACTION1 + 2:  // R축과 X축을 지정한 Stage 위치로 이동시킨다.
                    {
                        _MoveF(_axX, _dbPosX);          // 지정 Stage 위치로 이동한다.
                        _MoveF(_axR, _dbPosR);          // 회전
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


                case STEP_ACTION1 + 4:  // Stage 상태 확인
                    {
                        // Y축이 정상 위치인가 ?
                        // 자재가 존재하고, 진공이 흡착 상태인가 ?

                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 5:  // Z축을 Stage 위치로 이동시킨다.
                    {
                        Data.CurSequence[_seq] = (_nPlaceStage == Globals.STAGE_1) ? EManual.PICKER2_PICK_STAGE1 : EManual.PICKER2_PICK_STAGE2; // FmMain 화면에 표시하기 위함
                        _MoveF(_axZ, _dbPosZ - 10);         // 지정 Stage 위치로 이동한다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 6:  // Z축 고속 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 7:  // Z축을 Stage 위치로 저속 이동시킨다.
                    {
                        // Load Cell 압력 감지를 시작한다.
                        // Table Vacuum을 시도한다.
                        _Func_PickerVacuum(true, false);           // Pickerr 흡착을 시작한다.

                        _MoveS(_axZ, _dbPosZ);         // 지정 Stage 위치로 이동한다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 8:  // Z축 저속 이동완료 확인
                    {
                        // Load-Cell 감지를 모니터링 한다.
                        if (Check_LoadCellHigh() || Check_LoadCellNormal())
                        {
                            // Load-Cell 초과가 발생하였다.
                            // Load-Cell이 지정한 Load를 넘어섰다면, 지정된 Teaching 위치가 아니더라도 정지 시킨다.

                            _EStop();               // 축 이동을 긴급 정지 시킨다.
                            _tmrAction.Restart();     // 축 정지 Timer

                            _Log("Detected Load-Cell Limit Sensor");
                            // _Log("Detected Load-Cell Limit error, goto Exception process");
                            // _step = STEP_EXCEPTION1;            // 예외 처리로 간다.
                            _step++;
                            break;
                        }

                        // 진공이 형성되지 않거나 Load-Cell의 Alarm이 으면 지정 위치까지 내려간다.
                        if (_IsReach(_axZ))
                        {
                            _tmrVacuum.Restart();                          // 진공 흡착 Timer를 재기 시작한다.
                            _step = STEP_ACTION1 + 10;                     // 축이 완전히 정지된 후에는 축 정지 확인 Step은 건너뛴다.
                        }
                        break;
                    }


                case STEP_ACTION1 + 9:  // _EStop()에 의해 긴급 정지 후 Z축이 완전히 정지하였는가 ?
                    {
                        // 축 이동이 확실히 멈추었다면
                        if (_IsStop(_axZ))
                        {
                            _tmrVacuum.Restart();                          // 진공 흡착 Timer를 재기 시작한다.
                            _step++;
                        }

                        // 이곳에 올 일은 없지만 논리적 빈틈을 방지하기 위한 처리, EStop이후 Z축이 정지 상태가 되지 않을경우 알람처리
                        if (_tmrAction.Elapsed.TotalMilliseconds > (3 * 1000))   // 
                        {
                            _Log($"Picker-Z Axis E-Stop timeout : {_tmrAction.Elapsed.TotalMilliseconds} of { 3 } sec");          // 소요시간 기록
                            _Error(_axZ, "Z-Axis EStop Timeover");
                            break;
                        }

                    }
                    break;


                case STEP_ACTION1 + 10:  // 진공 흡착이 되었는가 ?
                    {
                        // Picker 진공압이 형성되었다면 정상 처리
                        if (Check_Vacuum())
                        {
                            _Log($"Detected Picker Vacuum On, Turn off stage {_nPickupStage} Vacuum");

                            _tmrVacuum.Restart();                                           // Stage 진공 파기 timeout 타이머 동작 시작
                            _Func_StageVacuum(_nPickupStage, false, false);               // Stage Table의 진공을 꺼준다.
                            _step++;
                            break;
                        }

                        // 지정 시간이 경과되었다면 
                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrVacuum.Elapsed.TotalMilliseconds > (5 * 1000))   // 
                        {
                            // Picker 1 Stage 1에서 자재를 집어올리는 동작 실패
                            _LastError = (_nPickupStage == Globals.STAGE_1) ? EErr.PICKER2_PICKUP_STAGE1_ERROR : EErr.PICKER2_PICKUP_STAGE2_ERROR;

                            _Log($"Picker Vacuum timeout on Stage {_nPlaceStage} : {_tmrVacuum.Elapsed.TotalMilliseconds} of { 5 } sec");          // 소요시간 기록

                            // 예외 처리로 간다.
                            _step = STEP_EXCEPTION1;        // Place를 포기학고 다시 제품을 집어올린다.
                            break;
                        }
                    }
                    break;


                case STEP_ACTION1 + 11:  // Picker의 Vacuum 형성 후 Stage Table의 진공을 파기한다.
                    {
                        // Stage Table 진공 파기, 진공이 파기되지 않으면 예외 처리로 간다.
                        // Table Eject 수행시 Timeout check Alarm은 발생시키지 않도록 하여 예외 처리로 유도시킨다.
                        if (_Func_StageEject(_nPickupStage, true, false))
                        {
                            // Stage Table의 진공 흡착 파기 성공

                            //
                            // Data 이동
                            //

                            // Place Stage1 Event 종료
                            if (nStage == Globals.STAGE_1)
                            {
                                StripMgr.SetEventEnd((int)ESequence.STAGE1, (int)EStripEvent.Picker2_PickupStage1);     // Picker로 Stage1에서 제품을 집어올림
                                StripMgr.DataMove((int)ESequence.STAGE1, (int)_seq);                                    // Stage에서 Picker1로 데이터를 가져온다.
                            }
                            else
                            {
                                StripMgr.SetEventEnd((int)ESequence.STAGE2, (int)EStripEvent.Picker2_PickupStage2);            // Picker로 Stage1에서 제품을 집어올림
                                StripMgr.DataMove((int)ESequence.STAGE2, (int)_seq);
                            }

                            _Log($"Strip Data Move : {StripMgr.GetInnerID((int)_seq)}, Stage({nStage}) -> Picker2");

                            _step++;
                            break;
                        }

                        // Table 진공 파기를 못하고 지정 시간이 경과되었다면 
                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrVacuum.Elapsed.TotalMilliseconds > (5 * 1000))   // 
                        {
                            // Picker 1 Stage 1에서 자재를 집어올리는 동작 실패
                            _LastError = (_nPickupStage == Globals.STAGE_1) ? EErr.PICKER2_PICKUP_STAGE1_ERROR : EErr.PICKER2_PICKUP_STAGE2_ERROR;

                            _Log($"Picker Vacuum timeout on Stage {_nPlaceStage} : {_tmrVacuum.Elapsed.TotalMilliseconds} of { 5 } sec");          // 소요시간 기록

                            // 예외 처리로 간다.
                            _step = STEP_EXCEPTION1;        // Place를 포기학고 다시 제품을 집어올린다.
                            break;
                        }

                    }
                    break;


                case STEP_ACTION1 + 12:      // Z축을 살짝 들어올린다.
                    {
                        _MoveS(_axZ, _dbPosZ - 10);         // 천천히 Picker를 들어올린다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 13:      // Z축 이동이 완료되면 
                    {
                        // 들어 올리는 동안 Picker의 진공이 파기되지 않는지 감시한다.
                        if (!Check_Vacuum())
                        {
                            //  Picker의 진공이 파기되었다면 즉시 중지
                            _EStop();               // 축 이동을 긴급 정지 시킨다.

                            _Log($"Pickup stage {_nPlaceStage} Exception process error : Picker vacuumm off - in Slow move up");       // Exception 처리중에 오류발생
                            _Error(EErr.PICKER2_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPickupStage} pickup Exception process");
                            break;
                        }

                        if (_IsReach(_axZ))
                        {
                            _Func_StageEject(_nPickupStage, false, false);            // Stage Table Eject를 꺼준다.
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 14:          // Z축을 대기 위치로 상승 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 15:  // Z축 이동완료 확인
                    {

                        // 들어 올리는 동안 Picker의 진공이 파기되지 않는지 감시한다.
                        if (!Check_Vacuum())
                        {
                            //  Picker의 진공이 파기되었다면 즉시 중지
                            _EStop();               // 축 이동을 긴급 정지 시킨다.

                            _Log($"Pickup stage {_nPlaceStage} Exception process error : Picker vacuumm off - in Slow move up");       // Exception 처리중에 오류발생
                            _Error(EErr.PICKER2_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPickupStage} pickup Exception process");
                            break;
                        }

                        if (_IsReach(_axZ))
                        {
                            _step = STEP_FINAL;
                        }
                        break;
                    }


                // 예외 처리, Stage Table의 진공 흡착 실패시 처리 -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

                case STEP_EXCEPTION1:
                    {
                        // Table의 진공을 흡착한다.
                        if (_Func_StageVacuum(_nPlaceStage, true, true))           // Table 흡착을 시도한다.
                        {
                            _Func_PickerVacuum(false, false);                       // Picker의 진공을 파기한다.
                            _step++;
                        }
                    }
                    break;

                case STEP_EXCEPTION1 + 1:
                    {
                        // Picker 진공을 파기하기위해 Eject를 진행한다.
                        if (_Func_PickerEject(true, true))          // Picker Eject를 실행하여 잔압을 제거한다.
                        {
                            _step++;
                        }
                    }
                    break;


                case STEP_EXCEPTION1 + 2:      // Z축을 살짝 들어올린다.
                    {
                        _MoveS(_axZ, _dbPosZ - 10);         // 천천히 Picker를 들어올린다.
                        _step++;
                    }
                    break;


                case STEP_EXCEPTION1 + 3:      // Z축 이동이 완료되면 
                    {
                        if (_IsReach(_axZ))
                        {
                            _Func_PickerEject(false, false);            // Picker Eject를 꺼준다.
                            _step++;
                        }
                    }
                    break;


                case STEP_EXCEPTION1 + 4:          // Z축을 대기 위치로 상승 이동시킨다.
                    {
                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;


                case STEP_EXCEPTION1 + 5:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_EXCEPTION1 + 6:  // Z축 이동완료 확인, 비정상 예외 처리 종료
                    {
                        //
                        // 
                        //

                        _Log($"Place stage {_nPlaceStage} Exception process end, Set Alarm : {_LastError}");       // Exception 처리, Eror 
                        _Error(_LastError, $"Error on Stage {_nPlaceStage} place process");
                        break;
                    }


                case STEP_FINAL:  // 정상 완료 처리
                    {

                        //
                        //
                        //

                        _step = STEP_FINISH;
                        break;
                    }


                case STEP_FINISH:
                    {
                        // Pickup Stage Event 종료
                        StripMgr.SetEventEnd((int)_seq, (nStage == Globals.STAGE_1) ? (int)EStripEvent.Picker2_PickupStage1 : (int)EStripEvent.Picker2_PickupStage2);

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
        public void Cycle_SpongeClean(ESpongeType nType)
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
                        // Strip Sponge clean 시작
                        if (nType == ESpongeType.Strip)     // 자재 clean인 경우에만 해당 자재의 clean event 지정
                        {
                            StripMgr.SetEventStart((int)_seq, (int)EStripEvent.Picker2_SpongeClean);
                        }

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
                        { _step = STEP_READY; }
                        break;
                    }


                case STEP_READY:
                    {
                        // 작업 종류별 위치 지정
                        if (nType == ESpongeType.Picker)
                        {
                            // 1. Picker에 제품 정보가 존재 하는가 ? -> 작업 불가능
                            if (Check_StripExist(false))
                            {
                                _Log("Picker Clean error : Exist Strip data");
                                _Error(EErr.PICKER2_DATA_MISSING_ERROR, "Exist Strip data");    // Picker 2 제품 데이터가 있으면 않된다ㅏ.
                                break;
                            }

                            // 2. Picker에 제품이 존재하는가 ? -> 작업 불가능, Alarm 발생
                            if ( Check_Vacuum() )
                            {
                                _Log("Pickerr Clean error : Detected Vacuum on");
                                _Error(EErr.PICKER2_VACUUM_DETECT_ERROR, "Picker2 Vacuum state, Exist Strip");  // Picker 2 진공 흡착상태 = 제품이 존재하는 상태
                                break;
                            }

                            _dbPosX = PosSystem.Handler.Picker2_SpongePicker_X;         // PICKER2_X   Picker Sponge 청소 시작 위치
                            _dbPosZ = PosSystem.Handler.Picker2_SpongePicker_Z;         // PICKER2_Z Picker Sponge 청소 위치
                            _dbPosR = PosSystem.Handler.Picker2_Clean_R;                // R축 목표 위치 = Clean 작업 위치
                            _dbPosEndX = PosSystem.Handler.Picker2_SpongePickerEnd_X;   // X축 기능 종료 위치 - Sponge Clean

                        }
                        else
                        {
                            // Strip 바닥 청소

                            // 1. Picker에 제품 정보가 존재하지 하는가 ? -> 작업 불가능
                            if (Check_StripExist(false))
                            {
                                _Log("Not Exist Strip data");
                                _Error(EErr.PICKER2_DATA_MISSING_ERROR, "Not Exist Strip data");    // Picker 2 진공이 흡착된 상태와 제품 데이터의 상태와 일치하지 않음
                                break;
                            }

                            // 2. Picker에 제품이 존재하지 않는가 ? -> 작업 불가능, Alarm 발생
                            if (!Check_Vacuum())
                            {
                                _Log("Not Detected Vacuum on");
                                _Error(EErr.PICKER2_VACUUM_NOT_DETECT_ERROR, "Not Vacuum state, Not Exist Strip");  // Picker 1 진공이 파기된된 상태 에러, 제품이 존재하지 않는다.
                                break;
                            }

                            // Strip Clean이다. 
                            _dbPosX = PosSystem.Handler.Picker2_SpongeStrip_X;          // PICKER2_X  자재 Sponge 청소 시작 위치
                            _dbPosZ = PosSystem.Handler.Picker2_SpongeStrip_Z;          // PICKER2_Z 자재 Sponge 청소 위치
                            _dbPosR = PosSystem.Handler.Picker2_Clean_R;                // R축 목표 위치 = Clean 작업 위치
                            _dbPosEndX = PosSystem.Handler.Picker2_SpongeStrip_X;       // PICKER2_X  자재 Sponge 청소 시작 위치
                        }

                        _nCleanCount = 0;                   // Sponge Clean Count
                        _bDirFlag = false;                  // Clean 왕복 운동시 현재 진행중인 방향, false:초기위치, true:1회 수행후 완료 위치
                        _LastError = EErr.NONE;             // 아직 밝생된 알람이 없다.

                        _ioSponge.Set(true);                // Sponge Water on

                        _step = STEP_ACTION1;
                    }
                    break;

                case STEP_ACTION1:          // Z축을 대기 위치로 상승 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 1:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                    }
                    break;

                case STEP_ACTION1 + 2:  // R축과 X축을 Sponge Clean 시작 위치로 이동시킨다.
                    {

                        _MoveF(_axX, _dbPosX);          // 지정 Stage 위치로 이동한다.
                        _MoveF(_axR, _dbPosR);          // 회전
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 3:          // R축, X축 이동완료 확인
                    {

                        if (_IsReach(_axX) && _IsReach(_axR))
                        {
                            _step++;
                        }
                    }
                    break;

                case STEP_ACTION1 + 4:      // Z축을 Clean 위치로 하강 이동시킨다.
                    {

                        _MoveF(_axZ, _dbPosZ);      // Clean위치로 하강 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 5:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step = STEP_LOOP;          // 지정횟수 반복으로 간다.
                        }
                    }
                    break;


                // 지정 횟수만큼 반복한다.
                case STEP_LOOP:     // X축 이동 반복 시작
                    {
                        // Start -> End 위치로 이동 차례인 경우
                        if ( _bDirFlag == false )          // Clean 왕복 운동시 현재 진행중인 방향,)
                        {
                            _MoveF(_axX, _dbPosEndX);      // Clean 시작 -> 종료 위치로 X축 이동 시킨다.
                        }
                        else
                        {
                            _MoveF(_axX, _dbPosX);      // Clean 종료 -> 시작 위치로 X축 이동 시킨다.
                        }
                        _step++;
                    }
                    break;


                case STEP_LOOP + 1:  // X축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _nCleanCount++;             // Clean 횟수 증가

                            if ( _nCleanCount >= 2 )    // 지정된 회수를 수행하였다.
                            {
                                _Log($"Clean count : {_nCleanCount}, Fnish");
                                _step = STEP_ACTION2;
                            }
                            else
                            {
                                 // 아직 지정 횟수 미만인 경우 반복 수행한다.
                                _Log($"Clean count : {_nCleanCount}, Repeat");

                                _bDirFlag = !_bDirFlag;     // 수행 방향을 반전시켜준다.
                                _step = STEP_LOOP;          // 지정횟수 반복으로 간다.
                            }
                        }
                    }
                    break;


                case STEP_ACTION2:          // Z축을 대기 위치로 상승 이동시킨다.
                    {
                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION2 + 1:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step = STEP_FINAL;
                        }
                    }
                    break;

                // 데이터 처리
                case STEP_FINAL:   
                    {
                        //
                        // Sponge Clean 완료 처리
                        //

                        _ioSponge.Set(false);                // Sponge Water off

                        _step++;
                    }
                    break;


                case STEP_FINISH:
                    {
                        // Strip Sponge clean 종료
                        if (nType == ESpongeType.Strip)     // 자재 clean인 경우에만 해당 자재의 clean event 지정
                        {
                            StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.Picker2_SpongeClean);
                        }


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
                        // Bottom Clean Event 시작
                        StripMgr.SetEventStart((int)_seq, (int)EStripEvent.Picker2_BottomClean);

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
                        { _step = STEP_READY; }
                        break;
                    }


                case STEP_READY:
                    {
                        // 작업 종류별 위치 지정

                        //// 1. Picker에 제품 정보가 존재 하는가 ? -> 작업 불가능
                        //if (Check_StripExist(false))
                        //{
                        //    _Log("Picker Clean error : Exist Strip data");
                        //    _Error(EErr.PICKER2_DATA_MISSING_ERROR, "Exist Strip data");    // Picker 2 제품 데이터가 있으면 않된다ㅏ.
                        //    break;
                        //}

                        //// 2. Picker에 제품이 존재하는가 ? -> 작업 불가능, Alarm 발생
                        //if (Check_Vacuum())
                        //{
                        //    _Log("Pickerr Clean error : Detected Vacuum on");
                        //    _Error(EErr.PICKER2_VACUUM_DETECT_ERROR, "Picker2 Vacuum state, Exist Strip");  // Picker 2 진공 흡착상태 = 제품이 존재하는 상태
                        //    break;
                        //}

                        _dbPosX = PosSystem.Handler.Picker2_BtmClean_X;        // PICKER2_X Picker Sponge 청소 종료 위치
                        _dbPosZ = PosSystem.Handler.Picker2_BtmClean_Z;        // PICKER2_Z 자재 바닥 청소 위치
                        _dbPosR = PosSystem.Handler.Picker2_Clean_R;           // R축 목표 위치 = Clean 작업 위치

                        _nCleanCount = 0;                   // Sponge Clean Count
                        _bDirFlag = false;                  // Clean 왕복 운동시 현재 진행중인 방향, false:초기위치, true:1회 수행후 완료 위치
                        _LastError = EErr.NONE;             // 아직 밝생된 알람이 없다.

                        _step = STEP_ACTION1;
                    }
                    break;

                case STEP_ACTION1:          // Z축을 대기 위치로 상승 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 1:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                    }
                    break;

                case STEP_ACTION1 + 2:  // R축과 X축을 Bottom Clean 위치로 이동시킨다.
                    {

                        _MoveF(_axX, _dbPosX);          // 지정 Stage 위치로 이동한다.
                        _MoveF(_axR, _dbPosR);          // 회전
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 3:          // R축, X축 이동완료 확인
                    {

                        if (_IsReach(_axX) && _IsReach(_axR))
                        {
                            _step++;
                        }
                    }
                    break;

                case STEP_ACTION1 + 4:      // Z축을 Clean 위치로 하강 이동시킨다.
                    {

                        _MoveF(_axZ, _dbPosZ);      // Clean위치로 하강 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 5:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            //
                            // 물과 Air를 사용한다.
                            //
                            _ioBTCleanAir.Set(true);        // Air Blower on
                            _ioBTCleanWater.Set(true);      // 물을 뿜어준다.

                            _step = STEP_LOOP;          // 지정횟수 반복으로 간다.
                        }
                    }
                    break;


                // 지정 횟수만큼 반복한다.
                case STEP_LOOP:     // X축 이동 반복 시작
                    {
                        // Swing 이동 지령
                        _ioBTCleanSwing.Set(!_bDirFlag);    // true : ON,  false : OFF
                        _tmrAction.Restart();                 // Swing 이동 완료를 감지하기 위한 시간 
                     
                        _step++;
                    }
                    break;


                case STEP_LOOP + 1:  // X축 이동완료 확인
                    {
                        // Swing 동작이 완료되는 시간을 기다렸다가 다음 동작으로 넘어간다.
                        if (_tmrAction.Elapsed.TotalMilliseconds > (3 * 1000))   // 
                        {
                            _nCleanCount++;                 // Clean 횟수 증가

                            if (_nCleanCount >= 4)          // 지정된 회수를 수행하였다.
                            {
                                _Log($"Bottom Clean count : {_nCleanCount}, Fnish");
                                _step = STEP_ACTION2;
                            }
                            else
                            {
                                // 아직 지정 횟수 미만인 경우 반복 수행한다.
                                _Log($"Bottom Clean count : {_nCleanCount}, Repeat");

                                _bDirFlag = !_bDirFlag;     // 수행 방향을 반전시켜준다.
                                _step = STEP_LOOP;          // 지정횟수 반복으로 간다.
                            }
                        }
                    }
                    break;


                case STEP_ACTION2:          // Air와 Water를 꺼주고
                    {
                        
                        _ioBTCleanAir.Set(false);        // Air Blower off
                        _ioBTCleanWater.Set(false);      // 물을 중지시킨다.
                        _ioBTCleanSwing.Set(false);      // 초기 상태로 이동시킨다.
                        _tmrAction.Restart();              // 물이 완전히 Off 되는 시간을 대기하기위해 

                        _step++;
                    }
                    break;


                case STEP_ACTION2 + 1:          // Air와 Water를 꺼주고 대기
                    {
                        // Swing 동작 대기시간만큼 Air + Water가 중지되는 시간으로 삼아서 대기한다.
                        if (_tmrAction.Elapsed.TotalMilliseconds > (3 * 1000))   // 
                        {

                            _step++;
                        }
                    }
                    break;

                case STEP_ACTION2 + 2:          // Z축을 대기 위치로 상승 이동시킨다.
                    {
                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION2 + 3:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step = STEP_FINAL;
                        }
                    }
                    break;

                // 데이터 처리
                case STEP_FINAL:
                    {
                        //
                        // Sponge Clean 완료 처리
                        //

                        _step++;
                    }
                    break;

                case STEP_FINISH:
                    {
                        // Bottom Clean Event 종료
                        StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.Picker2_BottomClean);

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
                        // Place Dryer 시작
                        StripMgr.SetEventStart((int)_seq, (int)EStripEvent.Picker2_PlaceDryer);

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
                        { _step = STEP_READY; }
                        break;
                    }



                case STEP_READY:  // Interlock check
                    {

                        // 1. Dryer에 이미 자재 데이터가 존재한다면 수행 불가
                        if ( _pSeqDryer.Check_StripExist() )
                        {
                            _Log("Already Exist Strip data in Dryer");
                            _Error(EErr.DRYER_DATA_MISSING_ERROR, "Already Exist Strip data in Dryer");    // Dryer 상황과 자재 데이터간에 일치하지 않는다.
                            break;
                        }

                        // 2. Picker에 제품 정보가 존재하지 않는가 ? -> 작업 불가능
                        if (!Check_StripExist(false))
                        {
                            _Log("Not Exist Strip data");
                            _Error(EErr.PICKER2_DATA_MISSING_ERROR, "Not Exist Strip data");    // Picker 2 진공이 흡착된 상태와 제품 데이터의 상태와 일치하지 않음
                            break;
                        }

                        // 3. Picker에 제품이 존재하지 않는가 ? -> 작업 불가능, Alarm 발생
                        if (!Check_Vacuum())
                        {
                            _Log("Not Detected Vacuum on");
                            _Error(EErr.PICKER2_VACUUM_NOT_DETECT_ERROR, "Not Vacuum state, Not Exist Strip");  // Picker 1 진공이 파기된된 상태 에러, 제품이 존재하지 않는다.
                            break;
                        }


                        // 4. Dryer Z축이 Wait 위치가 아니면 수행 불가
                        if ( !_pSeqDryer.Check_ZWaitPos() )
                        {
                            _Log("Dryer Z axis is Not Wait position");
                            _Error(EErr.DRYER_Z_AXIS_NOT_WAIT_ERROR, "Z-Axis Not Saftey wait position");    // Dryer Z축이 대기 위치가 아니다.
                            break;
                        }

                        // 5. Dryer Swing축이 Wait 위치가 아니면 수행 불가
                        if (!_pSeqDryer.Check_SwingWaitPos())
                        {
                            _Log("Dryer Swing axis is Not Wait position");
                            _Error(EErr.DRYER_SWING_NOT_WAIT_ERROR, "Swing-Axis Not Saftey wait position");    // Dryer Swing 축이 대기 위치가 아니다.
                            break;
                        }

                        // 6. Dryer Pusher축이 Wait 위치가 아니면 수행 불가
                        if (!_pSeqDryer.Check_PusherWaitPos())
                        {
                            _Log("Dryer Pusherr axis is Not Wait position");
                            _Error(EErr.DRYER_PUSHER_NOT_WAIT_ERROR, "Pusher-Axis Not Saftey wait position");    // Dryer Pusher 축이 대기 위치가 아니다.
                            break;
                        }


                        // 7. Dryer Shutter가 Open 상태가 아니면 수행 불가
                        if (!_pSeqDryer.Check_ShutterOpen(true))
                        {
                            _Log("Dryer Shutter is Not Open");
                            _Error(EErr.DRYER_SHUTTER_OPEN_ERROR, "Dryer Shutter Not Open state");    // Dryer Shutter가 Open 상태가 아니다.
                            break;
                        }

                        // 8. Dryer Pickup Guide가 Open 되지 않은면 수행 불가
                        if (!_pSeqDryer.Check_GuideOpen(true))
                        {
                            _Log("Dryer Pickup Guide is Not Open");
                            _Error(EErr.DRYER_SHUTTER_OPEN_ERROR, "Dryer Pickup Guide Not Open state");    // Dryer Shutter가 Open 상태가 아니다.
                            break;
                        }


                        // 이동 위치 지정
                        _dbPosX = PosSystem.Handler.Picker2_PlaceDry_X;       // PICKER2_X Dryer 내려놓는 위치
                        _dbPosZ = PosSystem.Handler.Picker2_PlaceDry_Z;       // PICKER2_Z Dryer 내려놓는 위치
                        _dbPosR = PosSystem.Handler.Picker2_PlaceDry_R;       // PICKER2_R Dryer에 내려놓을 때 회전 위치

                        _LastError = EErr.NONE;             // 아직 밝생된 알람이 없다.

                        _step = STEP_ACTION1;
                        break;
                    }

                case STEP_ACTION1:          // Z축을 대기 위치로 상승 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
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

                case STEP_ACTION1 + 2:  // R축과 X축을 Dryer 위치로 이동시킨다.
                    {

                        _MoveF(_axX, _dbPosX);          // 지정 Stage 위치로 이동한다.
                        _MoveF(_axR, _dbPosR);          // 회전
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


                case STEP_ACTION1 + 4:  // Dryer 상태 확인
                    {
                        // Z축이 정상 위치인가 ?
                        // 자재가 없고, 진공이 파기 상태인가 ?

                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 5:  // Z축을 Stage 위치로 이동시킨다.
                    {
                        Data.CurSequence[_seq] = EManual.PICKER2_PLACE_DRYER; // FmMain 화면에 표시를 위함
                        _MoveF(_axZ, _dbPosZ - 10);         // 지정 Stage 위치로 이동한다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 6:  // Z축 고속 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 7:  // Z축을 Dyer 위치로 저속 이동시킨다.
                    {
                        _MoveS(_axZ, _dbPosZ);         // dryer 위치로 이동한다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 8:  // Z축 저속 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _Func_PickerVacuum(false, false);           // 제품을 잡고있던 진공을 파기한다.
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 9:  // Picker 진공파기
                    {
                        // Picker의 진공이 완전히 파기되었으면 
                        if ( _Func_PickerEject(true, true) )
                        {
                            _step++;
                        }

                    }
                    break;


                case STEP_ACTION1 + 10:  // Dryer Pickup Guide를 Close 시킨다.
                    {
                        // Picker의 진공이 완전히 파기되었으면 
                        if (_Func_DryerGuide(false, true))          // Dryer의 PickupGuder를 CLose 시켜서 제품을 고정시킨다.
                        {
                            // Guide Close 동작이 완료되면 
                            _Func_PickerEject(false, false);        // Pickker의 Eject를 꺼준다.

                            _step++;
                        }

                    }
                    break;


                case STEP_ACTION1 + 11:      // Z축을 살짝 들어올린다.
                    {
                        _MoveS(_axZ, _dbPosZ - 10);         // 천천히 Picker를 들어올린다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 12:      // Z축 이동이 완료되면 
                    {
                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 13:          // Z축을 대기 위치로 상승 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 15:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ))
                        {
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_FINISH:
                    {


                        // Place Dryer 종료
                        StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.Picker2_PlaceDryer);

                        //
                        // Data 이동 : Picker2 -> Dryer
                        // 
                        StripMgr.DataMove((int)_seq, (int)ESequence.DRYER);
                        _Log($"Strip Data Move : {StripMgr.GetInnerID((int)ESequence.DRYER)}, Picker2 -> Dryer");

                        // Dryer에 제품을 내려 놓은 뒤 Check를 마쳤다.
                        _NeedAfterCheck = true;       // Dryer에 제품을 내려놓은 뒤 Vision check가 필요한 상황인가 ?
                        _NeedPickerClean = true;      // Dryer에 제품을 내려놓은 뒤 Picker Clean이 필요한 상태인가 ?, Empty 상태일때 수행 CHeck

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
        public void Cycle_CheckDryer(EDryerCheckType nType)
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
                        // IV Vision check 시작
                        if (nType == EDryerCheckType.BeforePlace)     // 자재 clean인 경우에만 해당 자재의 clean event 지정
                        {
                            StripMgr.SetEventStart((int)_seq, (int)EStripEvent.Picker2_BeforeCheck);
                            _Log("===== BEFORE CHECK DRYER START =====");
                        }
                        else
                        {
                            // Dryer로 Place 이후 After Vision check인 경우에는 이미 Dryerr로 Strip Data가 넘어간 상태이다.
                            StripMgr.SetEventStart((int)ESequence.DRYER, (int)EStripEvent.Picker2_AfterCheck);
                            _Log("===== AFTER CHECK DRYER START =====");
                        }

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


                case STEP_READY:
                    {
                        // 작업 종류별 위치 지정
                        _nCheckType = nType;                // IV를 통한 Vision check 종류

                        _dbPosX = PosSystem.Handler.Picker2_VisionDry1_X;     // PICKER2_X Dryer 제품 안착 IV 체크 위치1
                        _dbPosZ = PosSystem.Handler.Picker2_VisionDry_Z;      // PICKER2_Z Dryer 제품 안착 IV 체크 Z축 위치
                        _dbPosR = PosSystem.Handler.Picker2_VisionDry_R;      // PICKER2_R Dryer 제품 안착 IV 체크 R축 위치
                        _dbPosEndX = PosSystem.Handler.Picker2_VisionDry1_X;  // PICKER2_X Dryer 제품 안착 IV 체크 위치2

                        _LastError = EErr.NONE;             // 아직 밝생된 알람이 없다.




                        _step = STEP_ACTION1;
                    }
                    break;


                case STEP_ACTION1:          // Z축을 대기 위치로 상승 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Picker2_Wait_Z);          // 대기위치로 상승 시킨다.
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

                case STEP_ACTION1 + 2:  // R축과 X축을 1번째 Vision Check 위치로 이동시킨다.
                    {

                        // Dryer에 자재를 내려놓기전에 자재 존재 여부를 확인하는 기능인가 ?
                        if (_nCheckType == EDryerCheckType.BeforePlace)
                        {
                            // IV를 통한 Vision check 종류 별로 IV에게 Program를 지정한다.
                            Set_IV_Program(EIVProgramType.Exist);           // 자재 존재여부 검사 프로그램 지정
                        }
                        else
                        {
                            Set_IV_Program(EIVProgramType.Front);           // 제대로 안착하였는지 앞쪽 검사 프로그램 지정
                        }

                        _Log($"Set IV Program : {_nCheckType}, {EIVProgramType.Exist}");


                        _MoveF(_axX, _dbPosX);          // 지정 Vision 검사 위치로 이동한다.
                        _MoveF(_axR, _dbPosR);          // 회전
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 3:  // R축, X축 이동완료 확인
                    {

                        if (_IsReach(_axX) && _IsReach(_axR))
                        {
                            // Step 변경 
                            if (_nCheckType == EDryerCheckType.AfterPlace)
                            {
                                _step = STEP_ACTION2;                           // 별도의 처리로 이동한다.
                                break;
                            }

                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 4:  // 설정  IV program 확인
                    {
                        // IV에 설정된 Vision check 종류를 확인한다.
                        int nValue = Get_IV_Program();
                        _Log($"Check apply IV Program : {nValue}");

                        if (nValue < 0 || nValue != (int)EIVProgramType.Exist)
                        {
                            _Log($"Set IV Program Fail : {nValue}, {EIVProgramType.Exist} ");

                            _Error(EErr.PICKER2_VISION_PROGRAM_ERROR, $"Set IV Vision program ({EIVProgramType.Exist}) Fail");  // Picker 2 IV Vision program 지정 오류)
                            break;
                        }

                        // Vision 검사 Trigger를 보낸다.
                        Set_IV_Trigger(true);               // Trigger ON
                        _tmrAction.Restart();               // IV Vision 동작완료 Timeout 처리용

                        _Log("Set IV Vision Trigger");
                        _step++;
                        break;
                    }


                case STEP_ACTION1 + 5:  // IV Vision에게 실행 Trigger를 전송한다.
                    {
                        // 지정 시간뒤 Trigger를 OFF 시켜준다.
                        if (_tmrAction.Elapsed.TotalMilliseconds > (0.5 * 1000))   // 
                        {
                            Set_IV_Trigger(false);               // Trigger OFF

                            // Vision 처리 결과를 기다릴 Timer를 기동시킨다.
                            _tmrAction.Restart();
                            _step++;
                        }

                        break;
                    }

                case STEP_ACTION1 + 6:  // 검사 프로그램 지정 확인
                    {

                        // 지정 시간동안 2개의 IV Camera에서 실행완료를 기다린다.
                        if (Check_IV_Response( 0 ) && Check_IV_Response( 1 ))
                        {
                            // 응답이 도착하였다.
                            _step++;
                            break;
                        }

                        double dbDryerVisionTimeout = 5.0;

                        // 지정 시간동안 응답이 오지 않는다면 알람 표시
                        if (_tmrAction.Elapsed.TotalMilliseconds > (dbDryerVisionTimeout * 1000))   // 
                        {
                            _Log($"IV Vision response timeout, [0]:{Check_IV_Response(0)}, [1]:{Check_IV_Response(1)} ");

                             // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_BEFORE_CHECK_ERROR, "IV Vision Response Timeout");
                            break;
                        }
                    }
                    break;


                case STEP_ACTION1 + 7:  // 검사 결과 확인
                    {
                        // 첫번째 IV Camera check가 성공하지 못하였다면,
                        if ( !Check_IV_OK(0) )
                        {
                            _Log($"IV-1 Camera check result MG");

                            // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_BEFORE_CHECK_ERROR, "IV-1 Vision Check NG");
                            break;
                        }

                        // 두번째 IV Camera check가 성공하지 못하였다면,
                        if ( !Check_IV_OK(1) )
                        {
                            _Log($"IV-2 Camera check result MG");

                            // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_BEFORE_CHECK_ERROR, "IV-2 Vision Check NG");
                            break;
                        }

                        _Log($"IV Camera Before check result OK");


                        //
                        // Before Check OK 처리
                        //

                        _step = STEP_FINISH;
                    }
                    break;


                // -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --
                // Dryer에 Place 후 안착 정상여부 확인

                case STEP_ACTION2:  // 설정  IV program 확인
                    {
                        // IV에 설정된 Vision check 종류를 확인한다.
                        int nValue = Get_IV_Program();
                        _Log($"Check apply IV Program : {nValue}");

                        if (nValue < 0 || nValue != (int)EIVProgramType.Front)
                        {
                            _Log($"Set IV Program Fail : {nValue}, Not {EIVProgramType.Front} ");

                            _Error(EErr.PICKER2_VISION_PROGRAM_ERROR, $"Set IV Front-Check Vision program Fail");  // Picker 2 IV Vision program 지정 오류)
                            break;
                        }

                        // Vision 검사 Trigger를 보낸다.
                        Set_IV_Trigger(true);               // Trigger ON
                        _tmrAction.Restart();               // IV Vision 동작완료 Timeout 처리용

                        _Log("Set IV Vision Trigger");
                        _step++;
                        break;
                    }


                case STEP_ACTION2 + 1:  // IV Vision에게 실행 Trigger를 전송한다.
                    {
                        double dbDryerVisionTrigger = 0.5;

                        // 지정 시간뒤 Trigger를 OFF 시켜준다.
                        if (_tmrAction.Elapsed.TotalMilliseconds > (dbDryerVisionTrigger * 1000))   // 
                        {
                            Set_IV_Trigger(false);               // Trigger OFF

                            // Vision 처리 결과를 기다릴 Timer를 기동시킨다.
                            _tmrAction.Restart();
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION2 + 2:  // 검사 프로그램 지정 확인
                    {

                        // 지정 시간동안 2개의 IV Camera에서 실행완료를 기다린다.
                        if (Check_IV_Response(0) && Check_IV_Response(1))
                        {
                            // 응답이 도착하였다.
                            _step++;
                            break;
                        }

                        double dbDryerVisionTimeout = 5.0;

                        // 지정 시간동안 응답이 오지 않는다면 알람 표시
                        if (_tmrAction.Elapsed.TotalMilliseconds > (dbDryerVisionTimeout * 1000))   // 
                        {
                            _Log($"IV Vision response timeout, [0]:{Check_IV_Response(0)}, [1]:{Check_IV_Response(1)} ");

                            // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_AFTER_CHECK_ERROR, "IV Vision Front-Check Response Timeout");
                            break;
                        }
                    }
                    break;


                case STEP_ACTION2 + 3:  // 검사 결과 확인
                    {
                        // 첫번째 IV Camera check가 성공하지 못하였다면,
                        if (!Check_IV_OK(0))
                        {
                            _Log($"IV-1 Camera check result MG");

                            // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_AFTER_CHECK_ERROR, "IV-1 Vision Front-Check NG");
                            break;
                        }

                        // 두번째 IV Camera check가 성공하지 못하였다면,
                        if (!Check_IV_OK(1))
                        {
                            _Log($"IV-2 Camera check result MG");

                            // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_AFTER_CHECK_ERROR, "IV-2 Vision Front-Check NG");
                            break;
                        }

                        _Log($"IV Camera After place Front-Check result OK");

                        _step++;
                    }
                    break;



                case STEP_ACTION2 + 4:  // R축과 X축을 2번째 Vision Check 위치로 이동시킨다.
                    {

                         Set_IV_Program(EIVProgramType.Rear);           // 제대로 안착하였는지 뒤쪽 검사 프로그램 지정
                        _Log($"Set IV Program : {_nCheckType}, {EIVProgramType.Rear}");

                        _MoveF(_axX, _dbPosEndX);       // 지정 Vision 검사 위치로 이동한다.
                        _MoveF(_axR, _dbPosR);          // 회전
                        _step++;
                    }
                    break;


                case STEP_ACTION2 + 5:  // R축, X축 이동완료 확인
                    {

                        if (_IsReach(_axX) && _IsReach(_axR))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION2 + 6:  // 설정  IV program 확인
                    {
                        // IV에 설정된 Vision check 종류를 확인한다.
                        int nValue = Get_IV_Program();
                        _Log($"Check apply IV Program : {nValue}");

                        if (nValue < 0 || nValue != (int)EIVProgramType.Rear)
                        {
                            _Log($"Set IV Program Fail : {nValue}, Not {EIVProgramType.Rear} ");

                            _Error(EErr.PICKER2_VISION_PROGRAM_ERROR, $"Set IV Rear-Check Vision program Fail");  // Picker 2 IV Vision program 지정 오류)
                            break;
                        }

                        // Vision 검사 Trigger를 보낸다.
                        Set_IV_Trigger(true);               // Trigger ON
                        _tmrAction.Restart();               // IV Vision 동작완료 Timeout 처리용

                        _Log("Set IV Vision Trigger");
                        _step++;
                        break;
                    }


                case STEP_ACTION2 + 7:  // IV Vision에게 실행 Trigger를 전송한다.
                    {
                        double dbDryerVisionTrigger = 0.5;

                        // 지정 시간뒤 Trigger를 OFF 시켜준다.
                        if (_tmrAction.Elapsed.TotalMilliseconds > (dbDryerVisionTrigger * 1000))   // 
                        {
                            Set_IV_Trigger(false);               // Trigger OFF

                            // Vision 처리 결과를 기다릴 Timer를 기동시킨다.
                            _tmrAction.Restart();
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION2 + 8:  // 검사 프로그램 지정 확인
                    {

                        // 지정 시간동안 2개의 IV Camera에서 실행완료를 기다린다.
                        if ( Check_IV_Response(0) && Check_IV_Response(1) )
                        {
                            // 응답이 도착하였다.
                            _step++;
                            break;
                        }

                        double dbDryerVisionTimeout = 5.0;

                        // 지정 시간동안 응답이 오지 않는다면 알람 표시
                        if (_tmrAction.Elapsed.TotalMilliseconds > (dbDryerVisionTimeout * 1000))   // 
                        {
                            _Log($"IV Vision response timeout, [0]:{Check_IV_Response(0)}, [1]:{Check_IV_Response(1)} ");

                            // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_AFTER_CHECK_ERROR, "IV Vision Rear-Check Response Timeout");
                            break;
                        }
                    }
                    break;


                case STEP_ACTION2 + 9:  // 검사 결과 확인
                    {
                        // 첫번째 IV Camera check가 성공하지 못하였다면,
                        if (!Check_IV_OK(0))
                        {
                            _Log($"IV-1 Camera check result MG");

                            // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_AFTER_CHECK_ERROR, "IV-1 Vision Rear-Check NG");
                            break;
                        }

                        // 두번째 IV Camera check가 성공하지 못하였다면,
                        if (!Check_IV_OK(1))
                        {
                            _Log($"IV-2 Camera check result MG");

                            // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
                            _Error(EErr.PICKER2_VISION_AFTER_CHECK_ERROR, "IV-2 Vision Rear-Check NG");
                            break;
                        }

                        _Log($"IV Camera After place Rear-Check result OK");


                        //
                        // After Check OK 처리
                        //
                        _NeedAfterCheck = false;       // Dryer에 제품을 내려놓은 뒤 Vision check가 필요한 상황인가 ? -> 초기화
                        _step = STEP_FINISH;
                    }
                    break;


                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _Log($"Tact time : {_Get_TactTime()}");

                        // IV Vision check 종료
                        if (nType == EDryerCheckType.BeforePlace)     // 자재 clean인 경우에만 해당 자재의 clean event 지정
                        {
                            StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.Picker2_BeforeCheck);
                            _Log("===== BEFORE CHECK DRYER FINISH =====");
                        }
                        else
                        {
                            // Dryer로 Place 이후 After Vision check인 경우에는 이미 Dryerr로 Strip Data가 넘어간 상태이다.
                            StripMgr.SetEventEnd((int)ESequence.DRYER, (int)EStripEvent.Picker2_AfterCheck);
                            _Log("===== AFTER CHECK DRYER FINISH =====");
                        }

                        _done = EDone.Finish;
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

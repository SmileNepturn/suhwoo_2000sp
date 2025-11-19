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
                    if (Check_WaitPosition())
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

        private void _Work_Manual()
        {
            _workReturn = null;

            switch (_seqSet)
            {
                case EManual.PICKER1_WAIT:               // Picker 1 대기 위치로 이동
                    _work = _Work_Wait;
                    break;

                case EManual.PICKER1_PICK_RAIL:          // Picker 1 InRail에서 제품을 집어 올린다.
                    _work = _Work_PickupRail;
                    break;

                case EManual.PICKER1_PLACE_STAGE1:          // Picker 1 Stage1에 제품을 내려놓는다.
                    _nPlaceStage = Globals.STAGE_1;         // Stage 1을 작업대상으로 삼는다.
                    _work = _Work_PlaceStage;
                    break;

                case EManual.PICKER1_PLACE_STAGE2:          // Picker 1 Stage2에 제품을 내려놓는다.
                    _nPlaceStage = Globals.STAGE_2;         // Stage 2를 작업대상으로 삼는다.
                    _work = _Work_PlaceStage;
                    break;

                case EManual.PICKER1_PICK_STAGE1:           // Picker 1 Stage1에서 제품을 집어올린다.
                    _nPickupStage = Globals.STAGE_1;        // Stage 1을 작업대상으로 삼는다.
                    _work = _Work_PickupStage;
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
            // InRail에 제품이 존재하고, Unloading 해줄것을 요청하였다면,
            if (_pSeqInRail.GetUnloadRequest() && StripMgr.IsStripExist((int)ESequence.INRAIL))
            {
                _UnloadComplete = false;                // Unload 완료를 초기화 한다.

                _work = _Work_PickupRail;               // InRail에서 자재를 들어올리는 곳으로 간다.
                _Log($"[WORK] WaitEmpty -> PickupRail");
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
            // Stage 1에 제품이 존재하지 않고, 제품을 Loading해 달라고 요청이 확인되었다면
            if ( _pSeqStage1.GetLoadRequest() && !StripMgr.IsStripExist((int)ESequence.STAGE1) )
            {
                _UnloadComplete = false;                // Unload 완료를 초기화 한다.

                _nPlaceStage = Globals.STAGE_1;            // Place 작업을 진행중인 대상 Stage
                _work = _Work_PlaceStage;                  // 자재를 Stage에 내려놓는 곳으로 간다.
                _Log($"[WORK] WaitExist -> PlaceStage({_nPlaceStage})");
            }


            // Strip Data가 더이상 존재하지 않는다면
            if ( !StripMgr.IsStripExist((int)_seq) )
            {
                _Log("Detected Remove Strip data !");

                _work = _Work_Wait;                         // 대기 위치로 이동하는 곳으로 간다.
                _Log("[WORK] WaitExist -> Wait");
            }
        }


        // 대기 위치로 이동한다.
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
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitExist;                        // 제품이 없을때 대기 상태로 간다.
                _Log("[WORK] PickupRail -> WaitExist");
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
            // _nPickupStage = Globals.STAGE_1;        // 임시로 고정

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
                _work = _Work_WaitExist;                        // 제품이 없을때 대기 상태로 간다.
                _Log("[WORK] PickupStage -> WaitExist");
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
            // _nPlaceStage = Globals.STAGE_1;        // 임시로 고정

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
                _work = _Work_WaitEmpty;                        // 제품이 없을때 대기 상태로 간다.
                _Log("[WORK] PlaceStage -> WaitEmpty");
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
                        Data.CurSequence[_seq] = EManual.PICKER1_WAIT; // FmMain 화면에 표시하기 위함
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
                        // Pickup rail Event 시작
                        StripMgr.SetEventStart((int)ESequence.INRAIL, (int)EStripEvent.Picker1_Pickup);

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

                        _dbPosX = PosSystem.Handler.Picker1_PickupRail_X;                 // X축 목표 위치 = InRail Pickeru X축 위치
                        _dbPosZ = PosSystem.Handler.Picker1_PickupRail_Z;                 // Z축 목표 위치 = InRail Pickeru Z축 위치
                        _dbPosR = PosSystem.Handler.Picker1_PickupRail_R;                 // R축 목표 위치 = InRail Pickeru R축 위치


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

                        _LastError = EErr.NONE;             // 아직 밝생된 알람이 없다.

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
                        _Func_LifterVacuum(true, false);            // Lifter Plate 진공 흡착 시도. 완전히 흡착이 않될것이라 예상되어 흡착 완료 여부 및 알람 체크 무시

                        _MoveF(_axZ, PosSystem.Handler.Picker1_PickupRail_Z - 10.0);       // Rail 위치 직전까지 Down 시킨다.
                        _MoveSingleF(_axisRailZ, PosSystem.Handler.InRail_LiftUp_Z);       // Lifter Up
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 5:  // Picker Z축, Lifter Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ) && _IsReachSingle(_axisRailZ, PosSystem.Handler.InRail_LiftUp_Z))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 6:      // Picker Z축을 저속으로 내린다.
                    {
                        _Func_PickerVacuum(true, false);                            // Picker 진공 흡착

                        _MoveS(_axZ, PosSystem.Handler.Picker1_PickupRail_Z);       // Rail 위치로 저속으로 Down 시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 7:  // Z축 이동완료 확인
                    {
                        if (_IsReach(_axZ) )
                        {
                            _tmrVacuum.Restart();                                  // 진공 흡착 시간재기 시작
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 8:  // Picker Vacuum 흡착 확인
                    {
                        if ( Check_Vacuum() )                                       // Picker 진공 흡착 완료
                        {
                            _Func_LifterEject(true, false);                         // Lifter plate 진공을 파기한다.
                            _step++;
                            break;
                        }

                        // Timeout을 체크한다.
                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrVacuum.Elapsed.TotalMilliseconds > (10 * 1000) )   // 
                        {
                            _LastError = EErr.PICKER1_VACUUM_ON_ERROR;              // Picker Vacuum On 실패

                            //_MoveStop(_axR1);       // 이동 정지
                            _Log($"Picker Vacuum timeout : {_tmrVacuum.Elapsed.TotalMilliseconds} of { 5 } sec");          // 소요시간 기록

                            // 예외 처리로 간다.
                            _step = STEP_EXCEPTION1;
                            break;
                        }
                    }
                    break;



                case STEP_ACTION1 + 9:      // Lifter 진공을 파기시키고 완료를 대기한다.
                    {
                        // Lifter의 진공이 파기되었다면 
                        if ( _Func_LifterEject(true, true) )
                        {
                            // _Func_LifterEject(false, false);                         // Lifter Ejector 중지
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 10:      // Lifter Z축을 저속으로 올린다.
                    {
                        _MoveS(_axZ, PosSystem.Handler.Picker1_PickupRail_Z - 10.0);       //  저속 Up
                        _step++;
                    }
                    break;



                case STEP_ACTION1 + 11:  // Z축 저속 이동완료 확인
                    {
                        // Picker Vacuum이 유지되는지 상시 체크한다.
                        if ( !Check_Vacuum() )      // 진공압이 
                        {
                            _MoveStop(_axZ);        // 이동을 즉시 정지 시킨다.

                            _Error(EErr.PICKER1_VACUUM_OFF_ERROR, "The vacuum was broken while lifting from Rail.");

                            // 곧바로 정지 ?
                            break;
                        }

                        if (_IsReach(_axZ))
                        {
                            _Func_LifterEject(false, false);                         // Lifter Ejector 중지
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 12:      // InRail Lifter Z 축과 Picker Z축을 동시에 이동 시킨다.
                    {
                        Data.CurSequence[_seq] = EManual.PICKER1_PICK_RAIL; // FmMain 화면에  표시하기 위함
                        _MoveF(_axZ, PosSystem.Handler.Picker1_Wait_Z);                 // 대기 위치로 올린다.
                        _MoveSingleF(_axisRailZ, PosSystem.Handler.InRail_Wait_Z);      // Lifter Down
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 13:     // Picker Z축, Lifter Z축 이동완료 확인
                    {
                        // Picker Vacuum이 유지되는지 상시 체크한다.
                        if (!Check_Vacuum())      // 진공압이 
                        {
                            _MoveStop(_axZ);        // 이동을 즉시 정지 시킨다.

                            _Error(EErr.PICKER1_VACUUM_OFF_ERROR, "The vacuum was broken while fast lifting from Rail.");

                            // 곧바로 정지 ?
                            break;
                        }


                        if (_IsReach(_axZ) && _IsReachSingle(_axisRailZ, PosSystem.Handler.InRail_Wait_Z))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 14:     // Picker Z축 이동 완료 후 제품이 제대로 흡착되어있는지 체크한다.
                    {
                        // Picker Vacuum이 유지되는지 상시 체크한다.
                        if (!Check_Vacuum())      // 진공압이 
                        {
                            _Error(EErr.PICKER1_VACUUM_OFF_ERROR, "The vacuum was broken while fast lifting from Rail.");
                            break;
                        }

                        _step = STEP_FINAL;
                        break;
                    }


                case STEP_FINAL:
                    {
                        // Data 처리
                        _step = STEP_FINISH;
                    }
                    break;


                case STEP_FINISH:
                    {

                        // Inrail의 Data를 Picker1로 이동시켜온다.
                        StripMgr.DataMove((int)ESequence.INRAIL, (int)ESequence.PICKER1);
                        _Log($"Strip Data Move : {StripMgr.GetInnerID((int)ESequence.PICKER1)}, InRail -> Picker1");


                        // Pickup rail Event 종료
                        StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.Picker1_Pickup);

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
                        // Place Stage1 Event 시작
                        StripMgr.SetEventStart((int)_seq, (nStage == Globals.STAGE_1) ? (int)EStripEvent.Picker1_PlaceStage1 : (int)EStripEvent.Picker1_PlaceStage2);            // Picker 1에서 Stage로 제품을 내려놓음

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

                            _dbPosX = PosSystem.Handler.Picker1_PlaceS1_X;                 // X축 목표 위치 = Stage 1 X축 위치
                            _dbPosZ = PosSystem.Handler.Picker1_PlaceS1_Z;                 // Z축 목표 위치 = Stage 1 Z축 위치
                            _dbPosR = PosSystem.Handler.Picker1_PlaceS1_R;                 // R축 목표 위치 = Stage 1 R축 위치
                        }
                        else
                        {
                            _pTargetStage = _pSeqStage2;
                            _nPlaceStage = Globals.STAGE_2;                 // Place 작업을 진행중인 대상 Stage

                            _dbPosX = PosSystem.Handler.Picker1_PlaceS2_X;                 // X축 목표 위치 = Stage 2 X축 위치
                            _dbPosZ = PosSystem.Handler.Picker1_PlaceS2_Z;                 // Z축 목표 위치 = Stage 2 Z축 위치
                            _dbPosR = PosSystem.Handler.Picker1_PlaceS2_R;                 // R축 목표 위치 = Stage 2 R축 위치
                        }


                        // 1. Picker에 제품 정보가 존재하지 않는가 ? -> 작업 불가능
                        if (!Check_StripExist(false))
                        {
                            _Log("Not Exist Strip data");
                            _Error(EErr.PICKER1_DATA_MISSING_ERROR, "Not Exist Strip data");    // Picker 1 진공이 흡착된 상태와 제품 데이터의 상태와 일치하지 않음
                            break;
                        }

                        // 2. Picker에 제품이 존재하지 않는가 ? -> 작업 불가능, Alarm 발생
                        if (!Check_Vacuum())
                        {
                            _Log("Not Detected Vacuum on");
                            _Error(EErr.PICKER1_VACUUM_NOT_DETECT_ERROR, "Not Vacuum state, Not Exist Strip");  // Picker 1 진공이 파기된된 상태 에러, 제품이 존재하지 않는다.
                            break;
                        }

                        // 3. 지정 Stage에 제품이 감지되고 있는가 ? -> 존재하면 작업 불가능
                        if (_pTargetStage.Check_Vacuum()) // _pTargetStage.Check_ExistStrip() // Data도 확인 필요
                        {
                            _Log("Detected Vacuum on, Already Exist Strip");
                            _Error(EErr.PICKER1_VACUUM_DETECT_ERROR, "Already Exist Strip");       // Picker 1 진공이 흡착된 상태 에러, 제품이 없어야 되는데 진공이 흡착되어있다.
                            break;
                        }

                        _LastError = EErr.NONE;             // 아직 밝생된 알람이 없다.

                        _step = STEP_ACTION1;
                        break;
                    }

                case STEP_ACTION1:          // Z축을 대기 위치로 상승 이동시킨다.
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
                        Data.CurSequence[_seq] = (_nPlaceStage == Globals.STAGE_1) ? EManual.PICKER1_PLACE_STAGE1 : EManual.PICKER1_PLACE_STAGE2; //FmMain 화면에 표시하기 위함
                        _MoveF(_axZ, _dbPosZ - 10);         // 지정 Stage 위치로 이동한다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 6:  // Z축 고속 이동완료 확인
                    {
                        if ( _IsReach(_axZ) )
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
                        if ( Check_LoadCellHigh() || Check_LoadCellNormal() || Check_StageVacuum(_nPlaceStage) )
                        {
                            _EStop();               // 축 이동을 긴급 정지 시킨다.
                            _tmrMove.Restart();     // 축 정지 Timer

                            // 진공압이 형성되었다면 정상 처리
                            if ( Check_StageVacuum(_nPlaceStage) )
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
                        if ( _IsStop(_axZ) )
                        {
                            _tmrVacuum.Restart();                          // 진공 흡착 Timer를 재기 시작한다.
                            _step++;
                            break;
                        }

                        // 이곳에 올 일은 없지만 논리적 빈틈을 방지하기 위한 처리, EStop이후 Z축이 정지 상태가 되지 않을경우 알람처리
                        if (_tmrMove.Elapsed.TotalMilliseconds > (3 * 1000))   // 
                        {
                            _Log($"Picker-Z Axis E-Stop timeout : {_tmrMove.Elapsed.TotalMilliseconds} of { 3 } sec");          // 소요시간 기록
                            _Error(_axZ, "Z-Axis EStop Timeover");
                            break;
                        }


                    }
                    break;


                case STEP_ACTION1 + 10:  // 진공 흡착이 되었는가 ?
                    {
                        // 진공압이 형성되었다면 정상 처리
                        if ( Check_StageVacuum(_nPlaceStage) )
                        {
                            _Log("Detected Table Vacuum On");

                            //
                            // Data 이동
                            //

                            // Place Stage Event 종료
                            StripMgr.SetEventEnd((int)_seq, (nStage == Globals.STAGE_1) ? (int)EStripEvent.Picker1_PlaceStage1 : (int)EStripEvent.Picker1_PlaceStage2);            // Picker 1에서 Stage로 제품을 내려놓음

                            // Picker1의 Data를 Target Stage로 이동시킨다.
                            _Log($"Strip Data Move : {StripMgr.GetInnerID((int)_seq)}, Picker1 -> Stage({nStage})");
                            StripMgr.DataMove((int)_seq, (nStage == Globals.STAGE_1) ? (int)ESequence.STAGE1 : (int)ESequence.STAGE2);

                            _Func_PickerVacuum(false, false);               // 진공을 꺼준다.
                            _step++;
                            break;
                        }

                        // 지정 시간이 경과되었다면 
                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrVacuum.Elapsed.TotalMilliseconds > (5 * 1000))   // 
                        {
                            _LastError = (_nPlaceStage == Globals.STAGE_1) ?   EErr.STAGE1_TABLE_VACUUM_TIMEOUT : EErr.STAGE1_TABLE_VACUUM_TIMEOUT;     // Table Vacuum On 실패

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
                        if ( _Func_PickerEject(true, true) )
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

                        _MoveF(_axZ, PosSystem.Handler.Picker1_Wait_Z);          // 대기위치로 상승 시킨다.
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
                        if ( _Func_StageEject(_nPlaceStage, true, true) )          // Table Eject를 실행하여 잔압을 제거한다.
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
                        if ( !Check_Vacuum() )
                        {
                            //  Picker의 진공이 파기되었다면 즉시 중지
                            _EStop();               // 축 이동을 긴급 정지 시킨다.
                            _Log($"Place stage {_nPlaceStage} Exception process error : Picker vacuumm off - in Slow move up");       // Exception 처리중에 오류발생
                            _Error(EErr.PICKER1_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPlaceStage} place Exception process");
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
                        _MoveF(_axZ, PosSystem.Handler.Picker1_Wait_Z);          // 대기위치로 상승 시킨다.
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
                            _Error(EErr.PICKER1_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPlaceStage} place Exception process");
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
                            _Error(EErr.PICKER1_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPlaceStage} place Exception process");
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
                        // 종료 Event는 데이터 이동하는 곳에서 미리 처리함.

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
        /// 지정한 STAGE에서 제품을 집어올린다. : 현재 사용할 일이 없다 ?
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
                        // Place Stage1 Event 시작
                        if (nStage == Globals.STAGE_1)
                        {
                            StripMgr.SetEventStart((int)ESequence.STAGE1, (int)EStripEvent.Picker1_PickupStage1);            // Picker로 Stage1에서 제품을 집어올림
                        }
                        else
                        {
                            StripMgr.SetEventStart((int)ESequence.STAGE2, (int)EStripEvent.Picker1_PickupStage2);            // Picker로 Stage1에서 제품을 집어올림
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

                            _dbPosX = PosSystem.Handler.Picker1_PlaceS1_X;      // X축 목표 위치 = Stage 1 X축 위치
                            _dbPosZ = PosSystem.Handler.Picker1_PlaceS1_Z;      // Z축 목표 위치 = Stage 1 Z축 위치
                            _dbPosR = PosSystem.Handler.Picker1_PlaceS1_R;      // R축 목표 위치 = Stage 1 R축 위치
                        }
                        else
                        {
                            _pTargetStage = _pSeqStage2;
                            _nPickupStage = Globals.STAGE_2;                     // Pickup 작업을 진행중인 대상 Stage

                            _dbPosX = PosSystem.Handler.Picker1_PlaceS2_X;       // X축 목표 위치 = Stage 2 X축 위치
                            _dbPosZ = PosSystem.Handler.Picker1_PlaceS2_Z;       // Z축 목표 위치 = Stage 2 Z축 위치
                            _dbPosR = PosSystem.Handler.Picker1_PlaceS2_R;       // R축 목표 위치 = Stage 2 R축 위치
                        }


                        // 1. Picker에 제품 정보가 존재하는가 ? -> 작업 불가능
                        if (Check_StripExist(false))
                        {
                            _Log("Already Exist Strip data");
                            _Error(EErr.PICKER1_DATA_MISSING_ERROR, "Already Exist Strip data");    // Picker 1 진공이 흡착된 상태와 제품 데이터의 상태와 일치하지 않음
                            break;
                        }

                        // 2. Picker에 제품이 존재하는가 ? -> 작업 불가능, Alarm 발생
                        if (Check_Vacuum())
                        {
                            _Log("Already Detected Vacuum on");
                            _Error(EErr.PICKER1_VACUUM_DETECT_ERROR, "Vacuum state, Already Exist Strip");  // Picker 1 진공이 흡착된 상태 에러, 이미 제품이 존재한다.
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
                        if ( Check_LoadCellHigh() || Check_LoadCellNormal() )
                        {
                            // Load-Cell 초과가 발생하였다.
                            // Load-Cell이 지정한 Load를 넘어섰다면, 지정된 Teaching 위치가 아니더라도 정지 시킨다.

                            _EStop();               // 축 이동을 긴급 정지 시킨다.
                            _tmrMove.Restart();     // 축 정지 Timer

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
                        if (_tmrMove.Elapsed.TotalMilliseconds > (3 * 1000))   // 
                        {
                            _Log($"Picker-Z Axis E-Stop timeout : {_tmrMove.Elapsed.TotalMilliseconds} of { 3 } sec");          // 소요시간 기록
                            _Error(_axZ, "Z-Axis EStop Timeover");
                            break;
                        }

                    }
                    break;


                case STEP_ACTION1 + 10:  // 진공 흡착이 되었는가 ?
                    {
                        // Picker 진공압이 형성되었다면 정상 처리
                        if ( Check_Vacuum() )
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
                            _LastError = (_nPickupStage == Globals.STAGE_1) ? EErr.PICKER1_PICKUP_STAGE1_ERROR : EErr.PICKER1_PICKUP_STAGE2_ERROR; 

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
                        if ( _Func_StageEject(_nPickupStage, true, false) )
                        {
                            // Stage Table의 진공 흡착 파기 성공

                            //
                            // Data 이동
                            //

                            // Place Stage1 Event 종료
                            if (nStage == Globals.STAGE_1)
                            {
                                StripMgr.SetEventEnd((int)ESequence.STAGE1, (int)EStripEvent.Picker1_PickupStage1);     // Picker로 Stage1에서 제품을 집어올림
                                StripMgr.DataMove((int)ESequence.STAGE1, (int)_seq);                                    // Stage에서 Picker1로 데이터를 가져온다.
                            }
                            else
                            {
                                StripMgr.SetEventEnd((int)ESequence.STAGE2, (int)EStripEvent.Picker1_PickupStage2);            // Picker로 Stage1에서 제품을 집어올림
                                StripMgr.DataMove((int)ESequence.STAGE2, (int)_seq);
                            }

                            _Log($"Strip Data Move : {StripMgr.GetInnerID((int)_seq)}, Stage({nStage}) -> Picker1");
                            _step++;
                            break;
                        }

                        // Table 진공 파기를 못하고 지정 시간이 경과되었다면 
                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrVacuum.Elapsed.TotalMilliseconds > (5 * 1000))   // 
                        {
                            // Picker 1 Stage 1에서 자재를 집어올리는 동작 실패
                            _LastError = (_nPickupStage == Globals.STAGE_1) ? EErr.PICKER1_PICKUP_STAGE1_ERROR : EErr.PICKER1_PICKUP_STAGE2_ERROR;

                            _Log($"Picker Vacuum timeout on Stage {_nPlaceStage} : {_tmrVacuum.Elapsed.TotalMilliseconds} of { 5 } sec");          // 소요시간 기록

                            // 예외 처리로 간다.
                            _step = STEP_EXCEPTION1;        // Place를 포기학고 다시 제품을 집어올린다.
                            break;
                        }

                    }
                    break;


                case STEP_ACTION1 + 12:      // Z축을 살짝 들어올린다.
                    {
                        Data.CurSequence[_seq] = EManual.PICKER1_PICK_STAGE1; // FmMain 화면에 표시를 위함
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
                            _Error(EErr.PICKER1_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPickupStage} pickup Exception process");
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

                        _MoveF(_axZ, PosSystem.Handler.Picker1_Wait_Z);          // 대기위치로 상승 시킨다.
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
                            _Error(EErr.PICKER1_VACUUM_NOT_DETECT_ERROR, $"Error on Stage {_nPickupStage} pickup Exception process");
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
                        _MoveF(_axZ, PosSystem.Handler.Picker1_Wait_Z);          // 대기위치로 상승 시킨다.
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
                        // 실물이 이동하는 시퀀스에서 이미 데이터 이동 및 event 지정을 마침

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

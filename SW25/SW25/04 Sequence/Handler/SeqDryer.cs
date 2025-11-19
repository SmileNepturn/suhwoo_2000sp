using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



// Dryer handler class

namespace SW25.Sequence
{
    public partial class SeqDryer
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
                case EAx.DRYER_X:           // Dryer Pusher X축
                    err = EErr.DRYER_X_AXIS_ERROR;
                    break;

                case EAx.DRYER_Z:            // Dryer Z축
                    err = EErr.DRYER_Z_AXIS_ERROR;
                    break;

                case EAx.DRYER_R:            // Dryer Rotate R축
                    err = EErr.DRYER_R_AXIS_ERROR;
                    break;

                case EAx.DRYER_SR:           // Dryer Swing R축
                    err = EErr.DRYER_SR_AXIS_ERROR;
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

                    // 대기위치인가 ?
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

        // Manual 동작 분류 실행
        private void _Work_Manual()
        {
            _workReturn = null;

            switch (_seqSet)
            {
                case EManual.DRYER_WAIT:             // Dryer 대기 위치로 이동:
                    _work = _Work_Wait;
                    break;

                case EManual.DRYER_DRY:              // Dryer 건조 기능 수행
                    _work = _Work_RunDry;
                    break;

                case EManual.DRYER_SENDOUT:          // Dryer 자재를 Out Conveyor로 Unloading 한다.
                    _work = _Work_SendOut;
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
            // 자재가 발생할 때 까지 대기한다.
            if (StripMgr.IsStripExist((int)_seq))
            {
                // Pickeer 2에서 Loading을 마쳤다고 지정해주면
                if (_LoadComplete)
                {
                    _LoadComplete = false;                // Load 완료를 초기화 한다.

                    _work = _Work_RunDry;                 // 자재를 건조시키는 곳으로 간다.
                    _Log("[WORK] WaitEmpty -> Loading");
                }
            }


        }


        /// <summary>
        /// 자재가 존재할 때 대기
        /// </summary>
        private void _Work_WaitExist()
        {
            _myStripItem = StripMgr.GetStripItem((int)_seq);            // Strip 데이터 조회

            if (_myStripItem == null)          // 데이터가 존재하는 않는다면 예외상황 발생
            {
                // 제품이 사라졌다.

                _work = _Work_Wait;
                _Log($"Removed stip Exception, WaitExist -> Wait");
                return;

                //// 진공은 살아있는데, 제품 데이터가 사라졌을 경우 Alarm 처리
                //_Log($"Removed strip data, but Hold on vacuum");
                //_Error(EErr.PICKER1_DATA_MISSING_ERROR, "Removed strip data, but Hold on vacuum");
                //return;
            }


            // 건조 동작을 마치지 않았다면 동작 수행
            if (_myStripItem.IsEventEnd((int)EStripEvent.Dryer_RunDry) == false)
            {
                _work = _Work_RunDry;
                _Log($"[WORK] _WaitExist -> RunDry");
                return;
            }


            // Dry를 마쳤다면 Out Conveyor에서 제품 Loading을 원하고 배출이 가능한 위치라면
            if ( _pSeqOutConv.GetLoadRequest() && _pSeqOutConv.Check_WaitPosition() && !StripMgr.IsStripExist((int)ESequence.OUTCONV))
            { 
                _UnloadComplete = false;                // Unload 완료를 초기화 한다.

                _work = _Work_SendOut;                  // 자재를 배출하는 곳으로 간다.
                _Log("[WORK] _WaitExist -> SendOut");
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

                if (StripMgr.IsStripExist((int)_seq))
                {
                    _work = _Work_WaitExist;                        // 제품이 존재할 때 대기 상태로 간다.
                    _Log("[WORK] Wait -> WaitExist");
                }
                else
                {
                    _work = _Work_WaitEmpty;                        // 제품이 없을때 대기 상태로 간다.
                    _Log("[WORK] Wait -> WaitEmpty");
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// 건조 작업을 진행한다.
        /// </summary>
        private void _Work_RunDry()
        {
            Cycle_RunDry();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitExist;                        // 제품이 존재할 때 대기 상태로 간다.
                _Log("[WORK] Wait -> WaitExist");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        /// <summary>
        /// 자재를 Out Conveyor로 내보낸다.
        /// </summary>
        private void _Work_SendOut()
        {
            Cycle_SendOut();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_Wait;                        // Dry 대기위치로 이동한다.
                _Log("[WORK] SendOut -> Wait");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }


        #endregion


        #region Cycle

        public void Cycle_Servo(bool val)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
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

        public void Cycle_Initial(bool isForce = false)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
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

        // 대기 위치로 이동한다.
        public void Cycle_Wait()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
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

                        // 1. Dryer에 제품 정보가 존재하는가 ? -> 작업 불가능
                        if ( Check_StripExist() )
                        {
                            _Log("Already Exist Strip");
                            _Error(EErr.DRYER_STRIP_EXIST_ERROR, "Already Exist Strip");  // Dryer에 제품이 존재한다.
                            break;
                        }


                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1:          // Shutter를Open 시켜준다.
                    {
                        _MoveF(_axSR, PosSystem.Handler.Dry_Wait_SR);       // Swing 축ㄱ 대기 위치로 이동
                        _MoveF(_axX, PosSystem.Handler.Dry_Wait_X);         // Pusher X축을 대기위치로 이동 시킨다.
                        _step++;
                    }
                    break;



                //case STEP_ACTION1:          // Pusher X축을 대기 위치로 이동시킨다.
                //    {
                //        _MoveF(_axSR, PosSystem.Handler.Dry_Wait_SR);       // Swing 축ㄱ 대기 위치로 이동
                //        _MoveF(_axX, PosSystem.Handler.Dry_Wait_X);         // Pusher X축을 대기위치로 이동 시킨다.
                //        _step++;
                //    }
                //    break;


                case STEP_ACTION1 + 1:  // X축 이동완료 확인
                    {

                        if (_IsReach(_axSR) && _IsReach(_axX))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 2:          // R축과 X축을 대기 위치로 이동시킨다.
                    {
                        Data.CurSequence[_seq] = EManual.DRYER_WAIT; //FmMain 화면에 표시되는 내용

                        _MoveF(_axR, PosSystem.Handler.Dry_Wait_R);          // 회전축을 대기위치로 회전 시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 3:  // R 이동완료 확인
                    {

                        if (_IsReach(_axR) )
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 4:          // Z축을 대기 위치로 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Dry_Wait_Z);          // Z축을 대기위치로 회전 시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 5:  // R, X축 이동완료 확인
                    {

                        if (_IsReach(_axZ))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 6:          // Z축을 대기 위치로 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Dry_Wait_Z);          // Z축을 대기위치로 회전 시킨다.
                        _step++;
                    }
                    break;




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
                        _Log("===== FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        // 건조 동작을 수행한다.
        public void Cycle_RunDry()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        // Dry Event 시작
                        StripMgr.SetEventStart((int)_seq, (int)EStripEvent.Dryer_RunDry);

                        _Log("===== RUN DRY START =====");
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

                case STEP_READY: // Interlock check
                    {



                        _step = STEP_ACTION1;
                    }
                    break;


                case STEP_ACTION1:
                    {

                        // Guide를 Close 한 것을 확인한다.
                        if ( _Func_Guide(true, true) ) 
                        {
                            _step++;
                        }

                    }
                    break;



                case STEP_ACTION1 + 1:  // Swing R축을 대기 위치로 이동시킨다.
                    {

                        _MoveF(_axSR, PosSystem.Handler.Dry_Wait_SR);          // Swing R축을 대기 위치로 이동시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 2:  // Swing R축 이동완료 확인
                    {

                        if (_IsReach(_axSR))
                        {
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:  // Z축을 Dry 실행시킬 위치로 이동시킨다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Dry_DryRun_Z);          // Dry 위치로 Down 시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 4:  // Z축 이동완료 확인
                    {

                        if (_IsReach(_axZ))
                        {
                            _step++;           // 회전 동작으로 간다.
                        }
                        break;
                    }


                case STEP_ACTION1 + 5:      // Shutter 닫기
                    {
                        if (_Func_Shutter(true, true))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 6:              // 회전을 시키도록 한다.
                    {
                        Data.CurSequence[_seq] = EManual.DRYER_DRY; //FmMain 화면에 표시하기 위함
                        _tmrMove.Restart();     // Timer

                        _MoveJog(_axR);         // 회전을 시작한다.
                        _Log("Dry run start");
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 7:   // Dry R축이 회전하는 동안 Swing R축 이동을 지령한다.
                    {
                        // Dry 종료 여부 확인 
                        double dbDryRunTime = 10.0;

                        // 지정한 시간 동안 Dry 회전을 시켜준다.
                        if (_tmrMove.Elapsed.TotalSeconds > dbDryRunTime)
                        {
                            //_MoveStop(_axR1);       // 이동 정지
                            _Log($"Dry run finish : {_tmrMove.Elapsed.TotalSeconds} of { dbDryRunTime } sec");          // 소요시간 기록

                            _tmrMove.Restart();             // 회전 정지 Timer 구동

                            _MoveStop(_axR);                // 회전을 정지 시킨다.
                            _MoveStop(_axSR);               // Swing을 정지 시킨다.

                            _step = STEP_ACTION2;           // 종료 처리로 간다.
                            break;
                        }

                        _step++;            // Swing 동작으로 간다.
                    }
                    break;


                case STEP_ACTION1 + 8:      // Swing 동작
                    {

                        // Swing R축의 동작이 멈추었다면
                        if (_IsStop(_axSR))
                        {
                            // Start -> End 위치로 이동 할 차례인가 ?
                            if (_bDirFlag == false)
                            {
                                _bDirFlag = true;           // 다음에는 End -> Start 위치로 이동 순서

                                // Swing R축을 기동시켜준다.
                                _MoveF(_axSR, PosSystem.Handler.Dry_End_SR);          // Swing 동작 지령
                            }
                            else
                            {
                                _bDirFlag = false;           // 다음에는 Start -> end 위치로 이동 순서

                                // Swing R축을 기동시켜준다.
                                _MoveF(_axSR, PosSystem.Handler.Dry_Start_SR);          // Swing 동작 지령
                            }
                        }


                        _step = STEP_ACTION1 + 6;       // 종료 시간을 재는 곳으로 되돌아간다.
                    }
                    break;



                    // Dry 회전을 정지하고 종료 처리하니다.
                case STEP_ACTION2:  // R축 회전완료 확인
                    {
                        // 회전 축이 정지 하였다면 
                        if (_IsStop(_axR) && _IsStop(_axSR))
                        {
                            _step++;        
                            break;
                        }

                        // Timeout을 체크한다.
                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrMove.Elapsed.TotalMilliseconds > (3 * 1000))   // 
                        {
                            //_MoveStop(_axR1);       // 이동 정지
                            _Log($"Dry Rotate R-Axis Stop timeout : {_tmrMove.Elapsed.TotalMilliseconds} of { 3 } sec");          // 소요시간 기록

                            _Error(_axR, "Roate R-Axis Stop timout");               // 지정 시간동안 정지를 하지 못하였다고 Alarm을 일으켜준다.
                        }
                    }
                    break;


                case STEP_ACTION2 + 1:  // R축을 대기 위치로 이동시킨ㅏ.
                    {

                        _MoveF(_axR, PosSystem.Handler.Dry_Wait_R);         // 회전축을 대기 위치로 이동시킨다.
                        _MoveF(_axSR, PosSystem.Handler.Dry_Wait_SR);       // Swing 축을 대기 위치로 
                        _step++;
                    }
                    break;


                case STEP_ACTION2 + 2:  // R, SR축 이동완료 확인
                    {

                        if (_IsReach(_axR) && _IsReach(_axSR))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION2 + 3:  // Shutter 개방
                    {
                        if ( _Func_Shutter(false, true) )
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION2 + 4:  // Z축을 대기 위치로 올린다.
                    {

                        _MoveF(_axZ, PosSystem.Handler.Dry_Wait_Z);          // 대기 위치로 Up
                        _step++;
                    }
                    break;


                case STEP_ACTION2 + 5:  // Z축 이동완료 확인
                    {

                        if (_IsReach(_axZ))
                        {
                            _step = STEP_FINAL;           // 완료 처리로 간다.
                        }
                    }
                    break;


                case STEP_FINAL:  // 완료 처리
                    {

                        _step = STEP_FINISH; 
                    }
                    break;

                case STEP_FINISH:
                    {
                        // Dry Event 종료
                        StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.Dryer_RunDry);

                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== RUN DRY FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }

        // 자재를 Out Converyor쪽으로 배출시킨다.
        public void Cycle_SendOut()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        // Send out Event 시작
                        StripMgr.SetEventStart((int)_seq, (int)EStripEvent.Dryer_SendOut);

                        _Log("===== SEND OUT START =====");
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

                case STEP_READY: // Interlock check
                    {
                        // 1. 자재 데이터가 없다면 수행 불가
                        // 2. Out Conveyr가 받을 준비가 되지 않았다면 수행 불가
                        // 3. Out Convyer에 제품이 존재하면 수행불가
                        // 4. Out Conveyr Rail Shift 축이 Dryer 위치가 아니라면 수행 불가

                        _step = STEP_ACTION1;
                    }
                    break;


                case STEP_ACTION1:
                    {
                        // Guide를 Open 한 것을 확인한다.
                        if (_Func_Guide(false, true))
                        {
                            _step++;
                        }
                    }
                    break;



                case STEP_ACTION1 + 1:  // Pusher X축을 대기 위치로 이동시킨다.
                    {

                        _MoveF(_axX, PosSystem.Handler.Dry_Wait_X);          // X축을 대기 위치로 이동시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 2:  // X축 이동완료 확인
                    {
                        if (_IsReach(_axX))
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 3:  // Pusher X축을 고속 배출 위치로 보낸다.
                    {
                        Data.CurSequence[_seq] = EManual.DRYER_SENDOUT; // FmMain 화면에 표시를 위해 지정

                        _MoveF(_axX, PosSystem.Handler.Dry_PushFast_X);         // X축을 고속 Push 위치로 이동시킨다.
                        _MoveJog(_axConvR);                                     // Out Conveyor를 가동 시킨다.            
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 4:  // X축 이동완료 확인
                    {
                        // Overload 센서가 감짇되면 즉시 중지 하도록 한다.
                        if ( Check_PusherOverload() )
                        {
                            _MoveStop(_axX, true);                // Pusher X를 비상 정지 시킨다.
                            _Log("Detected Dry Pusher Overload sensor");

                            _Error(EErr.DRYER_PUSHER_OVERLOAD_ERROR, "Detected pusher overload on Fast move");
                            break;
                        }


                        // Dryer Out 센서가 감지되면 Push를 정지시키고

                        if ( Check_OutDetect() )
                        {
                            _MoveStop(_axX);                // Pusher X를 정지 시킨다.
                            _Log("Detected Dry out sensor");
                            _step++;
                            break;
                        }

                        // 혹은 지정된 위치에 도달하였다면
                        if (_IsReach(_axX))
                        {
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 5:
                    {
                        // 축이 정지하였다면,

                        if ( _IsStop(_axX) )
                        {
                            _MoveS(_axX, PosSystem.Handler.Dry_PushEnd_X);          // 끝까지 저속으로 밀어준다.
                            _step++;
                        }
                    }
                    break;



                case STEP_ACTION1 + 6:  // X축 이동완료 확인
                    {

                        // Overload 센서가 감짇되면 즉시 중지 하도록 한다.
                        if (Check_PusherOverload())
                        {
                            _MoveStop(_axX, true);                // Pusher X를 비상 정지 시킨다.
                            _MoveStop(_axConvR);                  // Out Conveyor R축을 정지 시킨다.
                            _Log("Detected Dry Pusher Overload sensor");

                            _Error(EErr.DRYER_PUSHER_OVERLOAD_ERROR, "Detected pusher overload on Slow move");
                            break;
                        }

                        // 지정된 Push 종료 위치에 도달하였다면
                        if (_IsReach(_axX))
                        {
                            _MoveStop(_axConvR);                // Out Conveyor R축을 정지 시킨다.
                            _Log("Pusher X-Axis move End, Out-Conveyor R-Axis Stop");


                            // Send out Event 종료
                            StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.Dryer_SendOut);

                            //
                            // Data 이동 : Picker2 -> Dryer
                            // 
                            StripMgr.DataMove((int)_seq, (int)ESequence.OUTCONV);
                            _Log($"Strip Data Move : {StripMgr.GetInnerID((int)ESequence.OUTCONV)}, Dryer -> OutConveyor");

                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 7:  // X축을 원래 위치로 이동 시킨다.
                    {
                        //
                        // Out Conveyor에게 제품을 Loading 하라는 신호를 보낸다.
                        // 


                        _MoveF(_axX, PosSystem.Handler.Dry_Wait_X);         // X축을 대기 위치로 이동시킨다.
                        _step++;
                    }
                    break;



                case STEP_ACTION1 + 8:  // X축 이동완료 확인
                    {
                        // 지정된 Push 종료 위치에 도달하였다면
                        if (_IsReach(_axX))
                        {
                            _step = STEP_FINISH;
                        }
                    }
                    break;


                case STEP_FINISH:
                    {

                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== SEND OUT FINISH =====");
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
                        err = EErr.STAGE1_INVALID_SEQUENCE_NUMBER;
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

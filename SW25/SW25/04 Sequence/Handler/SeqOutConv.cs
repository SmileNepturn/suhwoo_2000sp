using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



// Out Conveyor handler class

namespace SW25.Sequence
{
    public partial class SeqOutConv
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
                case EAx.OUT_CONV_Y1:          // Y1 : Conveyor 폭 조절 출
                    err = EErr.OUT_CONV_Y1_AXIS_ERROR;
                    break;

                case EAx.OUT_CONV_Y2:          // Y2 : Conveyor 위치 Shift 이동 축
                    err = EErr.OUT_CONV_Y2_AXIS_ERROR;
                    break;

                case EAx.OUT_CONV_R1:          // R1 : Conveyor 회전 Master 축
                    err = EErr.OUT_CONV_R1_AXIS_ERROR;
                    break;

                case EAx.OUT_CONV_R2:          // R2 : Conveyor 회전 Slave 축
                    err = EErr.OUT_CONV_R2_AXIS_ERROR;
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

        private void _Work_Manual()
        {
            _workReturn = null;

            switch (_seqSet)
            {
                case EManual.OUTCONV_WAIT:           // Out-Conveyor 대기 위치로 이동
                    _work = _Work_Wait;
                    break;

                case EManual.OUTCONV_MOVE_UNLOAD:    // Out-Conveyor 배출 위치로 이동
                    _work = _Work_Loading;
                    break;

                case EManual.OUTCONV_LOADING:        // Out-Conveyor 제품을 Conveyor에 받아들인다.
                    _work = _Work_Loading;
                    break;

                case EManual.OUTCONV_UNLOADING:      // Out-Conveyor 제품을 다음 설비로 내보낸다.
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
            // Dryer에서 자재를 전달받은 신호 감지

            if ( _LoadRequest && StripMgr.IsStripExist((int)_seq) )
            {
                _work = _Work_Loading;                 // 자재를 건조시키는 곳으로 간다.
                _Log("[WORK] WaitEmpty -> Loading");
            }
        }


        /// <summary>
        /// 자재가 존재할 때 대기
        /// </summary>
        private void _Work_WaitExist()
        {
            _myStripItem = StripMgr.GetStripItem((int)_seq);            // Strip 데이터 조회

            if (_myStripItem == null || !StripMgr.IsStripExist((int)_seq))          // 데이터가 존재하는 않는다면 예외상황 발생
            {
                // 제품이 사라졌다.

                // 센서도 감지가 되지 않는다
                if (!Check_InDetect() && !Check_ArriveDetect())
                {
                    // 실제 자재가 사라졌다.
                    _work = _Work_Wait;
                    _Log($"Removed stip Exception, WaitExist -> Wait");
                    return;
                }

                // 제품 감지는 되는데  제품 데이터가 사라졌을 경우 Alarm 처리
                _Log($"Removed strip data, but Senssing on rail");

                // Out Conveyor 상황과 자재 데이터간에 일치하지 않는다.
                _Error(EErr.OUT_CONV_DATA_MISSING_ERROR, "Removed strip data, but Senssing on rail");
                return;
            }


            // Dryer로부터 제품을 Loading 하라는 요청을 받았다면 Loading 동작을 수행한다.
            if ( GetLoadRequest() && StripMgr.IsStripExist((int)_seq))
            {
                _work = _Work_Loading;
                _Log($"[WORK] _WaitExist -> Loading");
                return;
            }


            // 
            if ( !Check_UnloadPosition() )
            {
                _work = _Work_MoveUnloadPos;
                _Log($"[WORK] _WaitExist -> MoveUnloadPos");
                return;
            }


            // 배출 요청을 받았고 배출이 가능한 위치라면
            if ( GetUnloadRequest() && StripMgr.IsStripExist((int)ESequence.OUTCONV))
            {
                _UnloadComplete = false;                // Unload 완료를 초기화 한다.

                _work = _Work_SendOut;                  // 자재를 배출하는 곳으로 간다.
                _Log("[WORK] _WaitExist -> SendOut");
            }

        }







        /// <summary>
        /// 대기 위치로 이동시킨다.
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
        /// 배출 위치로 이동시킨다.
        /// </summary>        
        private void _Work_MoveUnloadPos()
        {
            Cycle_MoveUnloadPos();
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
        /// 제품을 Dryer로부터 받아온다.   -> Out Conveyor가 능동적으로 받아오지 않고, Dryer가 Pusher로 전달해준다.
        /// </summary>
        private void _Work_Loading()
        {
            Cycle_Loading();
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
                _Log("[WORK] Loading -> WaitExist");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        /// <summary>
        /// 제품을 다음 설비로 내보낸다.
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
                _work = _Work_Wait;                        // 제품을 받을 수 있는 대기 위치로 이동한다.
                _Log("[WORK] Wait -> WaitExist");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        #endregion

        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -


        #region Cycle Sequence

        // Servo On/Off 제어
        public void Cycle_Servo(bool val)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.OUT_CONV_INVALID_SEQUENCE_NUMBER);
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
        /// 초기화 수행
        /// </summary>
        /// <param name="isForce"></param>
        public void Cycle_Initial(bool isForce = false)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.OUT_CONV_INVALID_SEQUENCE_NUMBER);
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
                        _Log("===== INITIAL FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary> 
        /// 대기위치 (Dryer Rail 위치)로 이동한다.
        /// </summary> 
        public void Cycle_Wait()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.OUT_CONV_INVALID_SEQUENCE_NUMBER);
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



                case STEP_START + 2:  // 실린더 및 유틸리티 초기화
                    {
                        //
                        // 안전관련 Interlock을 조사한다.
                        //
                        // 1. 제품 센서가 감지되고 있으면 동작 불가
                        // 2. 제품 데이터가 존재한다면 동작 불가
                        //

                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1:  // 투입 Conveyor 쪽으로 축을 이동시킨다.
                    {
                        Data.CurSequence[_seq] = EManual.OUTCONV_WAIT; //FmMain 화면에 표시하기 위함
                        // 이동 명령 지령
                        _MoveF(_axY1, PosSystem.Handler.OutConv_Wait_Y1);
                        _MoveF(_axY2, PosSystem.Handler.OutConv_Wait_Y2);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:  // 지정 대기 위치로 이동 확인
                    {
                        // 축 이동 완료 확인
                        if ( _IsReach(_axY1) && _IsReach(_axY2) )
                        {
                            _step = STEP_FINAL;
                        }
                        break;
                    }


                case STEP_FINAL:  // 완료 확인
                    {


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
        /// 배출 위치 (다음 설비의 Conveyor 위치)로 이동한다.
        /// </summary> 
        public void Cycle_MoveUnloadPos()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.OUT_CONV_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== MOVE UNLOADING START =====");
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



                case STEP_START + 2:  // 실린더 및 유틸리티 초기화
                    {
                        //
                        // 안전관련 Interlock을 조사한다.

                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1:  // 배출 Conveyor 쪽으로 축을 이동시킨다.
                    {
                        Data.CurSequence[_seq] = EManual.OUTCONV_MOVE_UNLOAD; //FmMain 화면에 표시하기 위함
                        // 이동 명령 지령
                        _MoveF(_axY2, PosSystem.Handler.OutConv_OutPass_Y2);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:  // 지정 대기 위치로 이동 확인
                    {
                        // 축 이동 완료 확인
                        if ( _IsReach(_axY2) )
                        {
                            _step = STEP_FINAL;
                        }
                        break;
                    }


                case STEP_FINAL:  // 완료 확인
                    {


                        _step = STEP_FINISH;
                        break;
                    }

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== MOVE UNLOADING FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }

        /// <summary>
        /// 자재를 받아들인다. 
        /// </summary>
        public void Cycle_Loading()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.OUT_CONV_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== LOADING START =====");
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
                        {
                            _step = STEP_READY;
                        }
                        break;
                    }


                case STEP_READY: // 동작 준비 , 상태 확인용
                    {
                        // 이동전 설정
                        // Arrived Sensor의 감지에 의해 축을 정지시키도록 설정한다.
                        // 일정 시간이 흐르면 회전을 정지하고 알람을 울리도록 한다.

                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1: // Conveyor 이동을 지령한다.
                    {
                        Data.CurSequence[_seq] = EManual.OUTCONV_LOADING; //FmMain 화면에 표시하기 위함
                        // Jog 이동을 지령한다. 

                        _tmrLoading.Restart();        // 자재 받을때 Arrive 센서가 감지될때가지 Conveyor가동 제한 시간

                        _MoveJog(_axR1);            // Jog 이동을 지령한다.

                        _step++;
                        break;
                    }


                case STEP_ACTION1 + 1:                  // 완료 조건을 검사한다.
                    {
                        // 1. Arrive 센서가 감지되면 정지
                        if (Check_ArriveDetect())
                        {
                            _MoveStop(_axR1);       // 이동 정지
                            _Log($"Detected arrive sensor : {_tmrLoading.Elapsed.TotalSeconds}");          // 소요시간 기록

                            _step++;
                            break;
                        }

                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrLoading.Elapsed.TotalSeconds > (PosSystem.Handler.OutConv_LoadTimeout * 1000))
                        {
                            _MoveStop(_axR1);       // 이동 정지
                            _Log($"Loading timeout : {_tmrLoading.Elapsed.TotalSeconds} of {PosSystem.Handler.OutConv_LoadTimeout:F1} sec");          // 소요시간 기록

                            _Error(EErr.OUT_CONV_LOADING_TIMEOUT, "Not detected Arrive-Sensor"); // 제품 Loading 제한 시간 초과, Arrive 센서 미감지)
                        }

                        break;
                    }


                case STEP_ACTION1 + 2:                  // 완료  데이터 처리
                    {

                        // Loading 요청을 Clear 한다.
                        SetLoadRequest(false);
                        SetLoadComplete(true);          // Loading을 완료하였다고 지정한다.
                        _Log("Set Load-complete and Reset LoadRequest");

                        _step = STEP_FINISH;
                    }
                    break;


                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== LOADING FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary>
        /// 다음 설비로 제품을 내보낸다.
        /// </summary>
        public void Cycle_SendOut()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.OUT_CONV_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        Data.CurSequence[_seq] = EManual.OUTCONV_UNLOADING; //FmMain 화면에 표시하기 위함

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
                        { _step++; }
                        break;
                    }


                case STEP_START + 2:  // 
                    {
                        //
                        // 안전관련 Interlock을 조사한다.
                        //
                        // 1. Arrive 센서가 감지되지 않는다면 동작 불가

                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1:  // 투입 Conveyor 쪽으로 축을 이동시킨다.
                    {
                        // 이동 명령 지령
                        _MoveF(_axY2, PosSystem.Handler.OutConv_OutPass_Y2);          // 배출 Conveyor 위치에 맞춘다.
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:  // 지정 대기 위치로 이동 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axY2))
                        {
                            _step = STEP_ACTION2;       // 2번째 단계로 이동한다.
                        }
                        break;
                    }


                case STEP_ACTION2: // Arrive 센서가 감지되지 않을 때까지 Conveyor를 동작시킨다.
                    {
                        Data.CurSequence[_seq] = EManual.OUTCONV_MOVE_UNLOAD; //FmMain 화면에 표시하기 위함
                        // Jog 이동을 지령한다. 

                        _tmrLoading.Restart();        // Arrive 센서가 감지되지않을때가지 Conveyor가동 제한 시간

                        _MoveJog(_axR1);            // Jog 이동을 지령한다.

                        _step++;
                        break;
                    }


                case STEP_ACTION2 + 1:                  // 완료 조건을 검사한다.
                    {
                        // 1. Arrive 센서가 감지되지 않으면 정지
                        if ( !Check_ArriveDetect() )
                        {
                            _MoveStop(_axR1);       // 이동 정지
                            _Log($"Detected arrive sensor : {_tmrLoading.Elapsed.TotalSeconds}");          // 소요시간 기록

                            _step++;
                            break;
                        }

                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrLoading.Elapsed.TotalSeconds > (PosSystem.Handler.OutConv_UnloadTimeout))
                        {
                            _MoveStop(_axR1);       // 이동 정지
                            _Log($"Loading timeout : {_tmrLoading.Elapsed.TotalSeconds} of {PosSystem.Handler.OutConv_UnloadTimeout:F1} sec");          // 소요시간 기록

                            _Error(EErr.OUT_CONV_UNLOADING_TIMEOUT, "Still detected Conveyor Arrive Sensor"); // 제품 Unloading 제한 시간 초과, Gripper In 센서 미감지)
                        }

                        break;
                    }


                case STEP_ACTION2 + 2:
                    {
                                                                            // 동작 완료 처리

                        //
                        // Data 삭제
                        // 

                        _Log($"Strip Data Delete : {StripMgr.GetInnerID((int)ESequence.OUTCONV)}, OutConveyor -> SendOut");
                        StripMgr.Delete((int)ESequence.OUTCONV);




                        _step = STEP_FINISH;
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
                        err = EErr.OUT_CONV_INVALID_SEQUENCE_NUMBER;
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

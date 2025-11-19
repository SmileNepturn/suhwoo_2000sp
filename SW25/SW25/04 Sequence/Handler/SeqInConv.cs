using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;



// In Conveyor handler class

namespace SW25.Sequence
{
    public partial class SeqInConv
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
                case EAx.IN_CONV_Y1:          // Y1 : Conveyor 폭 조절 출
                    err = EErr.IN_CONV_Y1_AXIS_ERROR;
                    break;

                case EAx.IN_CONV_Y2:          // Y2 : Conveyor 위치 Shift 이동 축
                    err = EErr.IN_CONV_Y2_AXIS_ERROR;
                    break;

                case EAx.IN_CONV_R1:          // R1 : Conveyor 회전 Master 축
                    err = EErr.IN_CONV_R1_AXIS_ERROR;
                    break;

                case EAx.IN_CONV_R2:          // R2 : Conveyor 회전 Slave 축
                    err = EErr.IN_CONV_R2_AXIS_ERROR;
                    break;

                case EAx.IN_CONV_BY:          // BY : BCR 이동 Y축
                    err = EErr.IN_CONV_BY_AXIS_ERROR;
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
            if (State == EState.ToSTOP)             // Stop 상태면 진행하는 작업이 없다.
            {
                _Null();
                return;
            }

            if (State == EState.AUTO)               // Auto Run이면
            {
                // Strip Data가 존재하는가 ?
                if ( StripMgr.IsStripExist((int)_seq)  )
                {
                    //
                    // 현재 Conveyor Rail의 위치가 InRail 위치가 아니라면 InRail 위치로 이동 시켜준다. (Interlock check 필요)
                    if (Check_InRailPosition())
                    {
                        _work = _Work_WaitExist;                    // 이미 Inrail 위치라면 대기 상태로 간다.
                        _Log("[WORK] Standby -> WaitExist");
                    }
                    else
                    {
                        _work = _Work_MoveUnload;                   // InRail로 Unloading 하는 위치로 이동시킨다.
                        _Log("[WORK] Standby -> MovUnload");
                    }
                }
                else
                {
                    // 현재 Conveyor Rail의 위치가 Loading 받는 위치가 아니라면  Loading 위치로 이동 시켜준다. (Interlock check 필요)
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
                case EManual.INCONV_WAIT:            // In-Conveyor 대기 위치로 이동
                    _work = _Work_Wait;
                    break;

                case EManual.INCONV_MOVE_UNLOAD:     // In-Conveyor 배출 위치로 이동
                    _work = _Work_MoveUnload;
                    break;

                case EManual.INCONV_LOADING:         // In-Conveyor 제품 Loadding
                    _work = _Work_Loading;
                    break;

                case EManual.INCONV_UNLOADING:       // In-Conveyor 제품 InRail로 Unloading
                    _work = _Work_SendInRail;
                    break;

                case EManual.INCONV_BARCODE:         // In-Conveyor 제품의 바코드를 읽는 작업
                    _work = _Work_BarcodeRead;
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
            // 상위 물류에서 loading 가능하다는 신호가 감지되면
            if ( Check_EnableLoading() )
            {
                _work = _Work_Loading;                  // 자재를 받아들이는 곳으로 간다.
                _Log("[WORK] WaitEmpty -> Loading");
            }

        }


        /// <summary>
        /// 자재가 존재할 때 대기
        /// </summary>
        private void _Work_WaitExist()
        {

            // Strip Data가 더이상 존재하지 않는다면
            if ( !StripMgr.IsStripExist((int)_seq) )
            {
                // InRail 에서 Unloading을 마쳤다고 지정해주면
                if ( _UnloadComplete )
                {
                    _UnloadComplete = false;                // Unload 완료를 초기화 한다.

                    _work = _Work_Wait;                  // 자재를 받아들이는 위치로 이동하는 곳으로 간다.
                    _Log("[WORK] WaitEmpty -> Loading");
                }
            }
        }




        /// <summary>
        /// 대기위치로 이동
        /// </summary>
        private void _Work_Wait()
        {
            Cycle_Wait();
            if (_done == EDone.Finish)
            {
                //_Log("[WORK] Wait -> Stop");
                //Stop();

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
        /// Conveyor로 자재를 받아온다.
        /// </summary>
        private void _Work_Loading()
        {
            Cycle_Loading();
            if (_done == EDone.Finish)
            {
                //_Log("[WORK] Loading -> Stop");
                //Stop();

                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_MoveUnload;                        // Unloading하는 InRail 위치로 이동시킨다.
                _Log("[WORK] Loading -> MoveUnload");

            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }


        /// <summary>
        /// Barcode를 읽는다.
        /// </summary>
        private void _Work_BarcodeRead()
        {
            Cycle_BarcodeRead();
            if (_done == EDone.Finish)
            {
                _Log("[WORK] BarcodeRead -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }


        /// <summary>
        /// In-Rail로 제품을 보낸다. (현재 미사용)
        /// </summary>
        private void _Work_SendInRail()
        {
            Cycle_SendInRail();
            if (_done == EDone.Finish)
            {
                _Log("[WORK] SendInRail -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }

        /// <summary>
        /// Conveyor를 Unloaind하는 In-Rail 위치로 이동시켜준다.
        /// </summary>
        private void _Work_MoveUnload()
        {
            Cycle_MoveUnload();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitExist;                        // 제품이 존재할대 댁기 상태로 간다.
                _Log("[WORK] MoveUnload -> WaitExist");


                //if (State == EState.AUTO)
                //{
                //    _work = _Work_WaitExist;
                //    _Log("[WORK] MoveUnload -> WaitExist");
                //    return;
                //}
                
                //if (State == EState.MANUAL)
                //{
                //    State = EState.ToSTOP;
                //}

                // Stop();
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }


        #endregion // of Work -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --



        #region Cycle Sequence

        /// <summary>
        /// Motor Servo On/Off 제어
        /// </summary>
        /// <param name="val"></param>
        public void Cycle_Servo(bool val)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_CONV_INVALID_SEQUENCE_NUMBER);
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
                        _Error(EErr.IN_CONV_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== INITIAL START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _done = EDone.Run;
                        _step++;
                    }
                    break;

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step = STEP_FINISH; }
                    }
                    break;

                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== FINISH =====");
                        _step = 0;
                    }
                    break;
            }
        }


        /// <summary>
        /// 대기 위치로 이동시킨다. 
        /// </summary>
        public void Cycle_Wait()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_CONV_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        Data.CurSequence[_seq] = EManual.INCONV_WAIT; // FmMain 화면 표시를 위함

                        _Log("===== MOVE WAIT START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                    }
                    break;

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                    }
                    break;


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

                        // 이동 명령 지령
                        _MoveF(_axY1, PosSystem.Handler.InConv_Wait_Y1);    // Rail 폭
                        _MoveF(_axY2, PosSystem.Handler.InConv_Wait_Y2);    // Rail 위치
                        _MoveF(_axBY, PosSystem.Handler.InConv_Wait_BY);    // Barcode Y축 대기위치
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:  // 지정 대기 위치로 이동 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axY1) &&
                            _IsReach(_axY2) &&
                            _IsReach(_axBY) )
                        { 
                            _step = STEP_FINAL; 
                        }
                        break;
                    }


                case STEP_FINAL :  // 완료 확인
                    {


                        _step = STEP_FINISH;
                        break;
                    }


                case STEP_FINISH:           // 완료 처리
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
        /// 자재를 받아들인다. 
        /// </summary>
        public void Cycle_Loading()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_CONV_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        Data.CurSequence[_seq] = EManual.INCONV_LOADING; // FmMain 화면에 표시하기 위함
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
                        // Jog 이동을 지령한다. 

                        _tmrLoading.Restart();        // 자재 받을때 Arrive 센서가 감지될때가지 Conveyor가동 제한 시간

                        _MoveJog(_axR1);            // Jog 이동을 지령한다.

                        _step++;
                        break;
                    }


                case STEP_ACTION1 + 1:                  // 완료 조건을 검사한다.
                    {
                        // 1. Arrive 센서가 감지되면 정지
                        if ( Check_ArriveDetect() )
                        {
                            _MoveStop(_axR1);       // 이동 정지
                            _Log($"Detected arrive sensor : {_tmrLoading.Elapsed.TotalMilliseconds}");          // 소요시간 기록

                            _step++;
                            break;
                        }

                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrLoading.Elapsed.TotalMilliseconds > (PosSystem.Handler.InConv_LoadTimeout * 1000))
                        {
                            _MoveStop(_axR1);       // 이동 정지
                            _Log($"Loading timeout : {_tmrLoading.Elapsed.TotalMilliseconds} of {(PosSystem.Handler.InConv_LoadTimeout * 1000):F1} sec");          // 소요시간 기록

                            _Error(EErr.IN_CONV_LOADING_TIMEOUT, "Not detected Arrive-Sensor"); // 제품 Loading 제한 시간 초과, Arrive 센서 미감지)
                        }

                    }
                    break;


                case STEP_ACTION1 + 2:                  // 완료  데이터 처리
                    {
                        // 새로운 Strip 정보를 생성한다.
                        _myStripItem = StripMgr.CreateStripItem((int)_seq);

                        _myStripItem.SetEventStart((int)EStripEvent.InConv_Loading);        // Loading을 시작하였다고 지정한다.
                        _myStripItem.SetEventEnd((int)EStripEvent.InConv_Loading);          // Loading을 마쳤다고 지정한다.

                        _Log($"Create New Strip Item : {_myStripItem.InnerID}");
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
        /// 바코드를 읽는다. 
        /// </summary>
        public void Cycle_BarcodeRead()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_CONV_INVALID_SEQUENCE_NUMBER, $"Cycle_BarcodeRead() Step:{_step}");
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== BARCODE READ START =====");
                        Data.CurSequence[_seq] = EManual.INCONV_BARCODE;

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
                        _myStripItem = StripMgr.CreateStripItem((int)_seq);

                        // _myStripItem.SetEventStart((int)EStripEvent.InConv_Loading);        // Loading을 시작하였다고 지정한다.
                        // _myStripItem.SetEventEnd((int)EStripEvent.InConv_Loading);          // Loading을 마쳤다고 지정한다.

                        StripMgr.SetEventStart((int)_seq, (int)EStripEvent.InConv_Loading);      // Loading을 시작하였다고 지정한다.
                        StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.InConv_Loading);        // Loading을 마쳤다고 지정한다.

                        _step = STEP_ACTION1;
                        break;
                    }



                case STEP_ACTION1:  // Barcode를 읽는 위치로 이동시킨다.
                    {
                        // 이동 명령 지령
                        _MoveF(_axBY, PosSystem.Handler.InConv_Barcode_BY);
                        _Log($"Move to Barcode reading position : {_axBY}");
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:  // 지정 대기 위치로 이동 확인
                    {
                        // 축 이동 완료 확인
                        if ( _IsReach(_axBY) )
                        {
                            _step++;
                        }
                        break;
                    }


                case STEP_ACTION1 + 2:  // Barcode 읽도록 지령한다.
                    {
                        // 축 이동 완료 확인
                        Send_BarcodeRead();

                        _Log("Send barcode read triger");
                        _tmrLoading.Restart();                  // Reading Timeout을 재기 시작한다.

                        _step++;
                        break;
                    }


                case STEP_ACTION1 + 3:  // Barcode 결과를 조회한다.
                    {
                        // 응답 회신 확인
                        if ( Check_BarcodeRead() > EVisionResult.Run)         // 결과가 도착하였다면
                        {
                            _Log($"Receive barcode result : {_BCRReasult}");

                            if (_BCRReasult == EVisionResult.OK)
                            {
                                _step++;
                            }
                            else
                            {
                                _Error(EErr.IN_CONV_BARCODE_READ_ERROR, "Read Fail"); // barcode를 정상적으로 읽지 못하였다.
                            }

                            break;
                        }

                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrLoading.Elapsed.TotalMilliseconds > (3 * 1000))
                        {
                            _Log($"Barcode read timeout : {_tmrLoading.Elapsed.TotalMilliseconds} of {3} sec");          // 소요시간 기록

                            _Error(EErr.IN_CONV_BARCODE_READ_ERROR, "Read Timeout"); // barcode를 정상적으로 읽지 못하였다.
                        }

                        break;
                    }



                case STEP_ACTION1 + 4:                  // 완료  데이터 처리
                    {


                        _step = STEP_FINISH;
                    }
                    break;



                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== BARCODE READ FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        
        /// <summary>
        /// In-Rail로 자재를 보낸다.
        /// </summary>
        public void Cycle_SendInRail()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_CONV_INVALID_SEQUENCE_NUMBER, $"Cycle_SendInRail() Step:{_step}");
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== SEND INRAIL START =====");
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
                        // 1. InRail의 자재 감지센서가 감지중이면 동작 불가
                        // 2. InRail의 Gripper가 Loading 위치에 있는지 확인 

                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1:  // 투입 Conveyor 쪽으로 축을 이동시킨다.
                    {
                        // 이동 명령 지령
                        _MoveF(_axY2, PosSystem.Handler.InConv_InRail_Y2);          // InRail 위치에 맞춘다.
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:  // 지정 대기 위치로 이동 확인
                    {
                        // 축 이동 완료 확인
                        if ( _IsReach(_axY2) )
                        {
                            _step = STEP_ACTION2;       // 2번째 단계로 이동한다.
                        }
                        break;
                    }



                case STEP_ACTION2: // Gripper 센서가 감지될 때 까지 Conveyor를 동작시킨다.
                    {
                        Data.CurSequence[_seq] = EManual.INCONV_UNLOADING; //FmMain 화면 표시를 위함
                        // Jog 이동을 지령한다. 

                        _tmrLoading.Restart();        // Gripper 센서가 감지될때가지 Conveyor가동 제한 시간

                        _MoveJog(_axR1);            // Jog 이동을 지령한다.

                        _step++;
                        break;
                    }


                case STEP_ACTION2 + 1:                  // 완료 조건을 검사한다.
                    {
                        // 1. Arrive 센서가 감지되면 정지
                        if (Check_GripperDetect())
                        {
                            _MoveStop(_axR1);       // 이동 정지
                            _Log($"Detected arrive sensor : {_tmrLoading.Elapsed.TotalMilliseconds}");          // 소요시간 기록

                            _step++;
                            break;
                        }

                        // 시간을 초과하였다면 정지하고 Alarm을 일으켜준다.
                        if (_tmrLoading.Elapsed.TotalMilliseconds > (PosSystem.Handler.InConv_UnloadTimeout * 1000))
                        {
                            _MoveStop(_axR1);       // 이동 정지
                            _Log($"Loading timeout : {_tmrLoading.Elapsed.TotalMilliseconds} of {(PosSystem.Handler.InConv_UnloadTimeout * 1000):F1} sec");          // 소요시간 기록

                            _Error(EErr.IN_CONV_UNLOADING_TIMEOUT, "Not detected InRail Griper-Sensor"); // 제품 Unloading 제한 시간 초과, Gripper In 센서 미감지)
                        }

                        break;
                    }


                case STEP_ACTION2 + 2:
                    {

                        // InRail에게 제품 Loading 요청을 보낸다.

                        _step = STEP_FINISH;
                    }
                    break;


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
        /// Unload 위치인 In-Rail 위치로 Rail을 이동시킨다.
        /// </summary>
        public void Cycle_MoveUnload()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_CONV_INVALID_SEQUENCE_NUMBER, $"Cycle_MoveUnload() Step:{_step}");
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== MOVE UNLOAD START =====");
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
                        // 1. InRail의 자재 감지센서가 감지중이면 동작 불가
                        // 2. InRail의 Gripper가 Loading 위치에 있는지 확인 

                        _step = STEP_ACTION1;
                        break;
                    }


                case STEP_ACTION1:  // 투입 Conveyor 쪽으로 축을 이동시킨다.
                    {
                        Data.CurSequence[_seq] = EManual.INCONV_MOVE_UNLOAD;
                        // 이동 명령 지령
                        _MoveF(_axY2, PosSystem.Handler.InConv_InRail_Y2);          // InRail 위치에 맞춘다.
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:  // 지정 대기 위치로 이동 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axY2))
                        {
                            _step = STEP_FINISH;      // 종료단계
                        }
                        break;
                    }


                case STEP_FINISH:
                    {
                        _UnloadComplete = false;                // Unload 완료를 초기화 한다.
                        _UnloadRequest = true;                  // Unload 요청
                        _pSeqInRail.SetLoadRequest(true);       // Loading 동작을 요청한다.
                        _Log("Set UnloadRequest and Send LoadRequest to InRail");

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

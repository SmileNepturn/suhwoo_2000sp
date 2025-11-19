using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


// In Rail Handler class

namespace SW25.Sequence
{
    public partial class SeqInRail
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
                case EAx.IN_RAIL_Y:          // In rail 자재 폭 조절 Y축
                    err = EErr.IN_CONV_Y1_AXIS_ERROR;
                    break;

                case EAx.IN_RAIL_X:          // In Rail Feeder X축
                    err = EErr.IN_CONV_Y2_AXIS_ERROR;
                    break;

                case EAx.IN_RAIL_Z:          // In Rail Lifter Z축
                    err = EErr.IN_CONV_R1_AXIS_ERROR;
                    break;

                case EAx.IN_CONV_R1:        // In Conveyor R축 축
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

                    // Picker 1이 집어갈때까지 대기한다.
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



        private void _Work_Manual()
        {
            _workReturn = null;

            switch (_seqSet)
            {
                case EManual.INRAIL_WAIT:            // InRail 대기 위치로 이동
                    _work = _Work_Wait;
                    break;

                case EManual.INRAIL_MOVE_LOAD:       // InRail 제품을 받아들이는 위치로 이동
                    _work = _Work_LoadWait;
                    break;

                case EManual.INRAIL_LOADING:         // InRail 제품을 받는 동장
                    _work = _Work_Loading;
                    break;

                case EManual.INRAIL_ALIGN:           // InRail 제품을 정위치로 정렬
                    _work = _Work_Align;
                    break;

                case EManual.INRAIL_UNLOADING:       // InRail 제품을 배출 위치로 이동 
                    _work = _Work_Unloading;
                    break;


                case EManual.INRAIL_BARCODE:         // InRail 제품의 바코드를 읽는 작업
                    _work = _Work_ReadBarcode;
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
            // InConveyor에서 loading 가능하다는 신호가 감지되면
            if ( _pSeqInConv.GetUnloadRequest() )
            {
                _work = _Work_Loading;                          // 자재를 받아들이는 곳으로 간다.
                _Log("[WORK] WaitEmpty -> Loading");
            }

        }


        /// <summary>
        /// 자재가 존재할 때 대기
        /// </summary>
        private void _Work_WaitExist()
        {

            // Strip Data가 더이상 존재하지 않는다면
            if (!StripMgr.IsStripExist((int)_seq))
            {
                // InRail 에서 Unloading을 마쳤다고 지정해주면
                if (_UnloadComplete)
                {
                    _UnloadComplete = false;                // Unload 완료를 초기화 한다.

                    _work = _Work_Wait;                  // 자재를 받아들이는 위치로 이동하는 곳으로 간다.
                    _Log("[WORK] WaitEmpty -> Loading");
                }
            }
        }



        /// <summary>
        /// 대기위치로 이동시킨다.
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
            { 
                _work = null; 
            }
        }


        /// <summary>
        /// 제품을 받을 수 있도록 Gripper를 Load 대기위치로 이동시킨다.
        /// </summary>
        private void _Work_LoadWait()
        {
            Cycle_LoadWait();
            if (_done == EDone.Finish)
            {
                _Log("[WORK] LoadWait -> Stop");
                Stop();
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }



        /// <summary>
        /// In Conveyor에서 제품을 가져온다.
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
                _work = _Work_WaitExist;                        // Picker1이 Loading 해가도록 대기하는 곳으로 간다.
                _Log("[WORK] Loading -> WaitExist");
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }


        /// <summary>
        /// 제품을 집어갈 수 있는 위치에 정렬한다.
        /// </summary>
        private void _Work_Align()
        {
            Cycle_Align();

            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitExist;                        // Picker1이 Loading 해가도록 지정한다.
                _Log("[WORK] Align -> WaitExist");
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }


        /// <summary>
        /// Picker 1이 집어갈 수 있도록 동작한다.
        /// </summary>
        private void _Work_Unloading()
        {
            Cycle_Unloading();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitExist;                        // Picker1이 Loading 해가도록 지정한다.
                _Log("[WORK] Align -> WaitExist");
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }


        /// <summary>
        /// 제품의 바코드를 읽는 처리를 수행한다.
        /// </summary>
        private void _Work_ReadBarcode()
        {
            Cycle_ReadBarcode();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP || State == EState.MANUAL)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                // AutoRun 수행중이라면 
                _work = _Work_WaitExist;                        // Picker1이 Loading 해가도록 지정한다.
                _Log("[WORK] Align -> WaitExist");
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }


        #endregion //of work -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --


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
                        _Error(EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER);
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
        /// <param name="isForce">강제로 재실행 여부 </param>
        public void Cycle_Initial(bool isForce = false)
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER);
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
        /// 대기 위치로 이동 
        /// </summary>
        public void Cycle_Wait()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER);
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

                case STEP_START + 2:  // Interlock check
                    {
                        // 1. 제품이 존재하는가 ? -> 제품이 존재하면 Rail 폭 조정이 불가능하다
                        // 2. 




                        if (_Check_ReadyAxes())
                        { _step = STEP_ACTION1; }
                        break;
                    }

                case STEP_ACTION1:          // Lifter 진공을 파기한다.
                    {
                        // Lifter plate의 진고이을 파기한다. 지공 상태로 Down 시키면 자재 파손가능성 있음.
                        if (_Func_LifterVacuum(false, true))
                        {
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 1:          // Lifter Z축을 내린다.
                    {
                        // 이동 명령 지령
                        _MoveF(_axZ, PosSystem.Handler.InRail_Wait_Z);          // Lifter 대기위치로 하강시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 2:  // Lifter Down 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axZ))
                        {
                            _step++;       // Gripper를 
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:  // Gripper Unclamp 지령
                    {
                        // Unclamp 완료가 되면 다음 Step으로 넘어간다.
                        if ( _Func_GripperClamp(false, true) )
                        { 
                            _step++;       // Gripper를 Unclamp 하였다.
                        }
                        break;
                    }


                case STEP_ACTION1 + 4:  // Gripper Wait 위치로 이동
                    {
                        Data.CurSequence[_seq] = EManual.INRAIL_WAIT; // FmMain 화면에 표시를 위함

                        // 이동 명령 지령
                        _MoveF(_axX, PosSystem.Handler.InRail_Wait_X);          // Gripper  대기위치로 복귀시킨다.
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 5:  // Gripper Wait 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step = STEP_FINAL;       // 완료 처리로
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
        /// In Conveyor로 부터 제품을 loading하는 위치로 이동한여 기다린다.
        /// </summary>
        public void Cycle_LoadWait()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== LOADING WAIT START =====");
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

                case STEP_READY:            // 작업 전 Interlock check
                    {
                        // 1. Lifter 진공이 흡착되어있는가 ? 제품이 존재하는가 ?
                        // 2. Lifter 가 Wait 위치에 있는가 ?
                        // 3. Gripper에 자재가 존재하는가 ?

                        _step = STEP_ACTION1;
                    }
                    break;


                case STEP_ACTION1:
                    {
                        // Lifter Plate의 진공을 끄고 Lifter를 Down 시킨다.
                        _Func_LifterVacuum(false, false);

                        // 이동 명령 지령
                        _MoveF(_axZ, PosSystem.Handler.InRail_Wait_Z);     // Lifter를 Down (대기) 위치로 이동시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 1:  // Lifter 대기 위치로 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axZ))
                        {
                            _step++; 
                        }
                    }
                    break;


                case STEP_ACTION1 + 2:  // Gripper Unclamp 지령
                    {
                        // Unclamp 완료가 되면 다음 Step으로 넘어간다.
                        if (_Func_GripperClamp(false, true))
                        {
                            _step++;       // Gripper를 Unclamp 하였다.
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:
                    {
                        // 이동 명령 지령
                        _MoveF(_axX, PosSystem.Handler.InRail_Ready_X);          // Gripper를 Loading을 기다리는 위치로 이동 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 4:  // Gripper Loading Ready 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step = STEP_FINAL;       // 완료 처리로
                        }
                    }
                    break;



                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== LOADING WAIT FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }



        /// <summary>
        /// In Conveyor로 부터 제품을 loading 한다.
        /// </summary>
        public void Cycle_Loading()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        Data.CurSequence[_seq] = EManual.INRAIL_LOADING;         // InRail 제품을 받는 동작

                        // Loading Event 시작
                        StripMgr.SetEventStart((int)ESequence.INCONV, (int)EStripEvent.InRail_Loading);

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
                        { _step = STEP_READY; }
                        break;
                    }


                case STEP_READY:            // 작업 전 Interlock check
                    {
                        // 1. Lifter 진공이 흡착되어있는가 ? 제품이 존재하는가 ?
                        // 2. Lifter 가 Wait 위치에 있는가 ?
                        //
                        // 3. Gripper에 자재가 감지되는가 ? 감지가 되어야 수행가능

                        _step = STEP_ACTION1;
                    }
                    break;


                case STEP_ACTION1:
                    {
                        // Option에 따라 약간의 이동 명령 지령 -> 필요시 수행,

                        //old _MoveS(_axX, PosSystem.Handler.InRail_Ready_X + 2.0);          // Gripper를 Loading을 기다리는 위치에서 지정한 offet 만큼 전진시킨다.
                        _MoveSI(_axX, 2.0);          // Gripper를 Loading을 기다리는 위치에서 지정한 offet 만큼 전진시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 1:  // Gripper Loading Ready 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step++;
                        }
                    }
                    break;


               case STEP_ACTION1 + 2:  // Gripper Clamp 지령
                    {
                        // Clamp 완료가 되면 다음 Step으로 넘어간다.
                        if (_Func_GripperClamp(true, true))
                        {
                            _step++;       // Gripper를 Clamp 하였다.
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:
                    {
                        Data.CurSequence[_seq] = EManual.INRAIL_LOADING; //FmMain 화면에 표시를 위함
                        // 이동 명령 지령
                        _MoveF(_axX, PosSystem.Handler.InRail_Align_X);     // Gripper를 Unloading이 가능한 위치로 이동 시킨다.
                        _MoveJog(_axConvR);                                  // In Conveyor의 R축을 Jog 이동을 지령한다.

                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 4:  // Gripper Loading Ready 위치 이동 완료 확인
                    {

                        //
                        // Gripper의 자재 감지센서가 지속적으로 감지되고 있는지 Check한다./
                        if ( !Check_GripperDetect() )
                        {
                            _MoveStop();                            // 모든 축을 정지 시킨다.

                            _Log("Gripper In-Sensor Not Detect error");

                            // 제품 Loading 중 In Rail의 Gripper에 제품 감지가 되지 않는다.
                            _Error(EErr.IN_RAIL_LOADING_ERROR, "Gripper In Sensor Not Detected");                  // In Rail에서 제품 Loading에 실패
                            break;
                        }

                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _MoveStop(_axConvR);                            // Conveyor도 정지 시킨다.
                            _step++;                             // 완료 처리로
                        }
                    }
                    break;


                case STEP_ACTION1 + 5:  // Gripper Align 위치 이동 완료 확인
                    {

                        //
                        // Gripper의 자재 감지센서가 지속적으로 감지되고 있는지 Check한다./
                        if (!Check_GripperDetect())
                        {
                            _Log("Gripper In-Sensor Not Detect error");

                            // 제품 Loading 중 In Rail의 Gripper에 제품 감지가 되지 않는다.
                            _Error(EErr.IN_RAIL_LOADING_ERROR, "Gripper In Sensor Not Detected");                  // In Rail에서 제품 Loading에 실패
                            break;
                        }

                        // 제품이 감지되고 있으면 정상으로 Loading 되었다.
                        _step++;                          
                    }
                    break;


                case STEP_ACTION1 + 6:  // Gripper Unclamp 지령
                    {
                        // UnClamp 완료가 되면 다음 Step으로 넘어간다.
                        if (_Func_GripperClamp(false, true))
                        {
                            _step++;       // Gripper를 UnClamp 하였다.
                        }
                        break;
                    }


                case STEP_ACTION1 + 7:
                    {
                        _MoveF(_axX, PosSystem.Handler.InRail_Wait_X);          // Gripper를 대기 위치로 이동시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 8:  // Gripper Wait 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step = STEP_FINAL;
                        }
                    }
                    break;


                case STEP_FINAL:  // 제품 Loading 완료 처리
                    {
                        // Data를 InRail로 이동시켜온다.
                        StripMgr.DataMove((int)ESequence.INCONV, (int)ESequence.INRAIL);
                        _Log($"Strip Data Move : {StripMgr.GetInnerID((int)ESequence.INRAIL)}, InConv -> InRail");

                        _step = STEP_FINISH;
                    }
                    break;



                case STEP_FINISH:
                    {

                        // Loading Event 종료
                        StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.InRail_Loading);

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
        /// 제품을 Pickup 대기 위치로 이동시키다. 
        /// </summary>
        public void Cycle_Align()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        // Align Event 시작
                        StripMgr.SetEventStart((int)_seq, (int)EStripEvent.InRail_Align);

                        _Log("===== ALIGN START =====");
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


                case STEP_READY:            // 작업 전 Interlock check
                    {
                        // 1. Lifter 진공이 흡착되어있는가 ? 제품이 존재하는가 ?
                        // 2. Lifter 가 Wait 위치에 있는가 ?
                        //

                        _step = STEP_ACTION1;
                    }
                    break;



                case STEP_ACTION1:  // Gripper Unclamp 지령
                    {
                        // UnClamp 완료가 되면 다음 Step으로 넘어간다.
                        if (_Func_GripperClamp(false, true))
                        {
                            // Gripper에 자재가 감지되고 있다면, 자재 감지시까지 전진하는 Step을 skip한다.

                            if ( Check_GripperDetect() )
                            {
                                _Log("Detected Grinpper In-Sensor, Skip Gripper forward moving");
                                _step = STEP_ACTION2;
                                break;
                            }

                            _step++;       // Gripper를 UnClamp 하였다.
                        }
                        break;
                    }


                case STEP_ACTION1 + 1:
                    {
                        // Gripper에 자재가 감지될 때 까지 Loading Ready 위치로 전진한다.
                        _MoveF(_axX, PosSystem.Handler.InRail_Ready_X);          // Gripper를 대기 위치로 이동시킨다.
                        _step++;
                    }
                    break;



                case STEP_ACTION1 + 2:
                    {
                        //
                        // Gripper의 자재 감지센서가 지속적으로 감지되고 있는지 Check한다./
                        if ( Check_GripperDetect() )
                        {
                            _MoveStop(_axX);                    // Gripper X축 이동 정지
                            _step++;
                            break;
                        }

                        // 지정한 위치까지 이동을 완료 하였는지 Check
                        if ( _IsReach(_axX) )
                        {
                            _step++;
                        }

                    }
                    break;


                case STEP_ACTION1 + 3:  // Gripper X축이 완전히 정지한 후 Gripper In Sensor가 감지되는지 체크한다.
                    {
                        // 축이 완전히 정지하였다면 
                        if (_IsStop(_axX))
                        {
                            // 제품이 감지되는지 체크한다.
                            if (Check_GripperDetect())
                            {
                                // 제품이 감지되면 다음 동작을 실행하니다.
                                _Log("Detected Gripper In-Sensor");
                                _step = STEP_ACTION2;
                            }
                            else
                            {
                                // 만약 제품이 감지되지 않는다면, 대기위치로 되돌아가서 Alarm 처리한다.
                                _Log("Reached target position, but Not detected In-Sensor");
                                _step = STEP_EXCEPTION1;            // 예외 처리로 간다.
                                break;
                            }
                        }
                    }
                    break;


                    // 제품을 집고 Align 위치까지 이동시킨다.
                case STEP_ACTION2:
                    {
                        Data.CurSequence[_seq] = EManual.INRAIL_ALIGN; // FmMain 화면에 표시를 위함
                        // Option에 따라 약간의 이동 명령 지령 -> 필요시 수행,

                        _MoveSI(_axX, 2.0);          // Gripper를  지정한 offet 만큼 전진시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION2 + 1:  // Gripper Loading Ready 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION2 + 2:  // Gripper Clamp 지령
                    {
                        // Clamp 완료가 되면 다음 Step으로 넘어간다.
                        if (_Func_GripperClamp(true, true))
                        {
                            _step++;       // Gripper를 Clamp 하였다.
                        }
                        break;
                    }

                case STEP_ACTION2 + 3:
                    {
                        // 이동 명령 지령
                        _MoveF(_axX, PosSystem.Handler.InRail_Align_X);     // Gripper를 Unloading이 가능한 위치로 이동 시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION2 + 4:  // Gripper Loading Ready 위치 이동 완료 확인
                    {

                        //
                        // Gripper의 자재 감지센서가 지속적으로 감지되고 있는지 Check한다./
                        if ( !Check_GripperDetect() )
                        {
                            _MoveStop();                            // 모든 축을 정지 시킨다.

                            _Log("Gripper In-Sensor Not Detect error");

                            // 제품 Loading 중 In Rail의 Gripper에 제품 감지가 되지 않는다.
                            _Error(EErr.IN_RAIL_ALIGN_ERROR, "Gripper In Sensor Not Detected");                  // In Rail에서 제품 Loading에 실패
                            break;
                        }

                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step++;                             // 완료 처리로
                        }
                    }
                    break;


                case STEP_ACTION2 + 5:  // Gripper Align 위치 이동 완료 확인
                    {

                        //
                        // Gripper의 자재 감지센서가 지속적으로 감지되고 있는지 Check한다./
                        if (!Check_GripperDetect())
                        {
                            _Log("Gripper In-Sensor Not Detect error");

                            // 제품 Loading 중 In Rail의 Gripper에 제품 감지가 되지 않는다.
                            _Error(EErr.IN_RAIL_LOADING_ERROR, "Gripper In Sensor Not Detected");                  // In Rail에서 제품 Loading에 실패
                            break;
                        }

                        // 제품이 감지되고 있으면 정상으로 Loading 되었다.
                        _step++;
                    }
                    break;


                case STEP_ACTION2 + 6:  // Gripper Unclamp 지령
                    {
                        // UnClamp 완료가 되면 다음 Step으로 넘어간다.
                        if (_Func_GripperClamp(false, true))
                        {
                            _step++;       // Gripper를 UnClamp 하였다.
                        }
                        break;
                    }


                case STEP_ACTION2 + 7:
                    {
                        _MoveF(_axX, PosSystem.Handler.InRail_Wait_X);          // Gripper를 대기 위치로 이동시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION2 + 8:  // Gripper Wait 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {

                            _step = STEP_FINAL;
                        }
                    }
                    break;



                case STEP_EXCEPTION1:            // 예외 처리
                    {
                        // Gripper에 자재가 감지되지 않는다.
                        // UnClamp 동작 시키고
                        if (_Func_GripperClamp(false, true))
                        {
                            _step++;
                        }
                    }
                    break;

                case STEP_EXCEPTION1 + 1:            // 예외 처리
                    {
                        _MoveF(_axX, PosSystem.Handler.InRail_Wait_X);          // Gripper를 대기 위치로 이동시킨다.
                        _step++;
                    }
                    break;


                case STEP_EXCEPTION1 + 2:  // Gripper Wait 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step++;                            
                        }
                    }
                    break;


                case STEP_EXCEPTION1 + 3:  // Gripper Wait 위치 이동 완료 확인
                    {
                        // 오류 처리를 한다.
                        _Error(EErr.IN_RAIL_ALIGN_ERROR, "Not Detected Gripper In-Sensor");
                    }
                    break;


                case STEP_FINAL:  // 제품 Algin 완료 처리
                    {

                        _step = STEP_FINISH;
                    }
                    break;


                case STEP_FINISH:
                    {
                        // Align Event 종료
                        StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.InRail_Align);

                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== ALIGN FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }


        /// <summary>
        /// Picker가 가져갈 수 있도록 준비한다. 
        /// </summary>
        public void Cycle_Unloading()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        _Log("===== UNLOADING START =====");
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
                        //
                        // 1. Gripper X축이 Wait 위치인지 Check한다.
                        if (  _IsStop(_axX, PosSystem.Handler.InRail_Wait_X) )
                        {
                            _Error(EErr.IN_RAIL_X_AXIS_ERROR, "Gripper X-Axis not WAIT Position");    // In Rail Feeder X축이 대기 위치가 아니다.
                            break;
                        }


                        // 2. 제품이 감지되는지 Check한다.
                        if ( !Check_OnRailDetect() )
                        {
                            // 제품이 감지되지 않는다면 수행 불가
                            _Error(EErr.IN_RAIL_STRIP_NOT_DETECT_ERROR, "The strip is not detected");       // In Rail의 제품 감지센서 미감지 에러
                            break;
                        }


                        //
                        // Gripper의 자재 감지센서가 감지되고 있는지 Check한다. 자재가 감지되면 동작시 문제가 될 수 있다.
                        if ( Check_GripperDetect() )
                        {
                            _Log("Gripper In-Sensor Detect error");

                            // 제품 Loading 중 In Rail의 Gripper에 제품 감지가 되지 않는다.
                            _Error(EErr.IN_RAIL_GRIPPER_DETECT, "Gripper Strip Sensor Detected");                  // Gripper에서 제품이 감지되고 있음
                            break;
                        }

                        // Rail에서만 제품이 감지되고 있으면 정상으로 준비 되어있다.
                        _step = STEP_ACTION1;
                    }
                    break;


                case STEP_ACTION1:
                    {
                        // Lifter Plate의 진공을 켜면서 Lifter를 Up 시킨다. 진공 흡착 싫패 Alarm은 조사하지 않는다.
                        _Func_LifterVacuum(true, false);

                        // 이동 명령 지령
                        _MoveF(_axZ, PosSystem.Handler.InRail_LiftUp_Z);     // Lifter를 Up 위치로 이동시킨다.
                        _step++;
                    }
                    break;



                case STEP_ACTION1 + 1:  // Gripper Loading Ready 위치 이동 완료 확인
                    {
                        if (_IsReach(_axZ) )          // 축 이동 완료 확인
                        {
                            _step = STEP_FINAL;
                        }
                    }
                    break;


                case STEP_FINAL:
                    {
                        // 
                        // 이동을 마쳤다고 처리한디ㅏ. -> Picker 1
                        //

                        _Log("Move Unloading position finish");

                        _step = STEP_FINISH;
                    }
                    break;


                case STEP_FINISH:
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== UNLOADING FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }





        // 아직 미구현, 바코드가 어던식으로 인쇄되는지 미정으로 스펙이 확정되면 그에맞게 구현 필요 2025-11-05

        /// <summary>
        /// In Conveyor와 연계동작으로 Barcode를 읽는다.
        /// </summary>
        public void Cycle_ReadBarcode()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:
                    {
                        // Barcode Read Event 시작
                        StripMgr.SetEventStart((int)_seq, (int)EStripEvent.InRail_Barcode);

                        _Log("===== READ BARCODE START =====");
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


                case STEP_READY:            // 작업 전 Interlock check
                    {
                        // 1. Lifter 진공이 흡착되어있는가 ? 제품이 존재하는가 ?
                        // 2. Lifter 가 Wait 위치에 있는가 ?
                        //
                        // 3. Gripper에 자재가 감지되는가 ? 감지가 되어야 수행가능

                        _step = STEP_ACTION1;
                    }
                    break;


                case STEP_ACTION1:
                    {
                        // Option에 따라 약간의 이동 명령 지령 -> 필요시 수행,

                        //old _MoveS(_axX, PosSystem.Handler.InRail_Ready_X + 2.0);          // Gripper를 Loading을 기다리는 위치에서 지정한 offet 만큼 전진시킨다.
                        _MoveSI(_axX, 2.0);          // Gripper를 Loading을 기다리는 위치에서 지정한 offet 만큼 전진시킨다.
                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 1:  // Gripper Loading Ready 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step++;
                        }
                    }
                    break;


                case STEP_ACTION1 + 2:  // Gripper Clamp 지령
                    {
                        // Clamp 완료가 되면 다음 Step으로 넘어간다.
                        if (_Func_GripperClamp(true, true))
                        {
                            _step++;       // Gripper를 Clamp 하였다.
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:
                    {
                        // 이동 명령 지령
                        _MoveF(_axX, PosSystem.Handler.InRail_Align_X);     // Gripper를 Unloading이 가능한 위치로 이동 시킨다.
                        _MoveJog(_axConvR);                                  // In Conveyor의 R축을 Jog 이동을 지령한다.

                        _step++;
                    }
                    break;

                case STEP_ACTION1 + 4:  // Gripper Loading Ready 위치 이동 완료 확인
                    {

                        //
                        // Gripper의 자재 감지센서가 지속적으로 감지되고 있는지 Check한다./
                        if (!Check_GripperDetect())
                        {
                            _MoveStop();                            // 모든 축을 정지 시킨다.

                            _Log("Gripper In-Sensor Not Detect error");

                            // 제품 Loading 중 In Rail의 Gripper에 제품 감지가 되지 않는다.
                            _Error(EErr.IN_RAIL_LOADING_ERROR, "Gripper In Sensor Not Detected");                  // In Rail에서 제품 Loading에 실패
                            break;
                        }

                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _MoveStop(_axConvR);                            // Conveyor도 정지 시킨다.
                            _step++;                             // 완료 처리로
                        }
                    }
                    break;


                case STEP_ACTION1 + 5:  // Gripper Align 위치 이동 완료 확인
                    {

                        //
                        // Gripper의 자재 감지센서가 지속적으로 감지되고 있는지 Check한다./
                        if (!Check_GripperDetect())
                        {
                            _Log("Gripper In-Sensor Not Detect error");

                            // 제품 Loading 중 In Rail의 Gripper에 제품 감지가 되지 않는다.
                            _Error(EErr.IN_RAIL_LOADING_ERROR, "Gripper In Sensor Not Detected");                  // In Rail에서 제품 Loading에 실패
                            break;
                        }

                        // 제품이 감지되고 있으면 정상으로 Loading 되었다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 6:  // Gripper Unclamp 지령
                    {
                        // UnClamp 완료가 되면 다음 Step으로 넘어간다.
                        if (_Func_GripperClamp(false, true))
                        {
                            _step++;       // Gripper를 UnClamp 하였다.
                        }
                        break;
                    }


                case STEP_ACTION1 + 7:
                    {
                        _MoveF(_axX, PosSystem.Handler.InRail_Wait_X);          // Gripper를 대기 위치로 이동시킨다.
                        _step++;
                    }
                    break;


                case STEP_ACTION1 + 8:  // Gripper Wait 위치 이동 완료 확인
                    {
                        // 축 이동 완료 확인
                        if (_IsReach(_axX))
                        {
                            _step = STEP_FINAL;
                        }
                    }
                    break;


                case STEP_FINAL:  // 제품 Loading 완료 처리
                    {

                        _step = STEP_FINISH;
                    }
                    break;



                case STEP_FINISH:
                    {
                        // Barcode Read Event 종료
                        StripMgr.SetEventEnd((int)_seq, (int)EStripEvent.InRail_Barcode);

                        _timer.Stop();
                        _done = EDone.Finish;
                        _Log($"Tact time : {_Get_TactTime()}");
                        _Log("===== READ BARCODE FINISH =====");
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
                        err = EErr.IN_RAIL_INVALID_SEQUENCE_NUMBER;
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

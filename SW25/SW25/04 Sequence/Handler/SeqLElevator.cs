using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SW25.Sequence
{
    public partial class SeqLElevator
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

        private void _Work_Pick()
        {

        }

        private void _Work_Place()
        {

        }

        private void _Work_Entry()
        {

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

        public void Cycle_Pick()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log("===== PICK START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // [공통] 축 점검
                    {
                        if (_Check_MgzDetect1() || _Check_MgzDetect2())
                        {
                            // 매거진 이미 감지 에러
                            _Error(EErr.NONE);
                            break;
                        }

                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:  // [공통] 실린더 및 유틸리티 초기화
                    {
                        if (_Func_PusherForward(false) &&
                            _Func_MgzClamp(false) &&
                            _Func_TopBeltRun(false) &&
                            _Func_BtmBeltRun(false))
                        { _step = STEP_READY; }
                        break;
                    }

                case STEP_READY:    // [준비] Y 축 대기위치 이동
                    {
                        _MoveF(_axY, 0);
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] 축 이동 확인
                    {
                        if (_IsReach(_axY))
                        { _step = STEP_ACTION1; }
                        break;
                    }

                case STEP_ACTION1:    // [동작] Z축 이동
                    {
                        _MoveF(_axZ, 0); // 픽 진입위치
                        _step++; 
                        break;
                    }

                case STEP_ACTION1 + 1:    // [동작] Z축 이동 확인
                    {
                        if (_IsReach(_axZ))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [동작] Y축 이동
                    {
                        _MoveF(_axY, 0); // 픽 위치
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 3:    // [동작] Y축 이동 확인
                    {
                        if (_IsReach(_axY))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 4:    // [동작] 바닥 벨트 런
                    {
                        if (_Func_BtmBeltRun(true))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 5:    // [동작] 딜레이설정
                    {
                        _tmrStepDelay.Start(1000); // 사용자 지정 딜레이필요
                        _Log($"Magazine detect delay start.  Delay:{1000}ms");
                         _step++; 
                        break;
                    }

                case STEP_ACTION1 + 6:    // [동작] 딜레이 체크 및 메거진 감지 체크
                    {
                        if (_tmrStepDelay.Check())
                        {
                            if (_Check_MgzDetect1() || _Check_MgzDetect2())
                            {
                                // error 메거진이 클램프에 안착이 잘못되었음
                                _Log($"Magazine detect abnormal.");
                                _err = EErr.NONE;
                                _step = STEP_FINAL;
                                break;
                            }
                            else if (!_Check_MgzDetect1() && !_Check_MgzDetect2())
                            {
                                // error 벨트에 메거진 없음
                                _Log($"Magazine empty.");
                                _err = EErr.NONE;
                                _step = STEP_FINAL;
                                break;
                            }
                        }
                        
                        if (_Check_MgzDetect1() && _Check_MgzDetect2())
                        {
                            // 정상 확인
                            _Log($"Magazine detect success.");
                            _step++;
                        }

                        break;
                    }

                case STEP_ACTION1 + 7:    // [동작] Z축 클램프 위치로 이동
                    {
                        _MoveF(_axZ, 0); // 클램프 위치
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 8:    // [동작] Z축 이동 확인
                    {
                        if (_IsReach(_axZ))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 9:    // [동작] 매거진 클램프
                    {
                        if (_Func_MgzClamp(true))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 10:    // [동작] Z축 클램프업 위치로 이동
                    {
                        _MoveF(_axZ, 0); // 클램프업 위치
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 11:    // [동작] Z축 이동 확인
                    {
                        if (_IsReach(_axZ))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 12:    // [동작] 벨트 정지
                    {
                        if (_Func_BtmBeltRun(false))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 13:    // [동작] 마무리
                    {
                        
                         _step = STEP_FINAL; 
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작, 바닥 벨트 역회전
                    {
                        if (_Func_BtmBeltRun(true, false))
                        {
                            _tmrStepDelay.Start(100);
                            _step++;
                        }
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 벨트 역회전 대기시간 체크
                    {
                        if (_tmrStepDelay.Check())
                        {
                            _step++;
                        }
                        break;
                    }

                case STEP_FINAL + 2:   // [정리] 벨트 정지
                    {
                        if (_Func_BtmBeltRun(false))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_FINAL + 3:   // [정리] 서브시퀀스 런
                    {
                        EErr err = EErr.NONE;
                        EDone done = Sub_Final(out err);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _Error(err);
                            break;
                        }
                        break;
                    }

                case STEP_FINAL + 4:   // [정리] 에러 확인
                    {
                        if (_err != EErr.NONE)
                        {
                            _Error(_err);
                            break;
                        }
                        else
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

        public void Cycle_Place()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log("===== PLACE START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // [공통] 매거진 감지 / 축 점검
                    {
                        if (_Check_MgzDetect1(false) || _Check_MgzDetect2(false))
                        {
                            // 매거진 감지상태 위험 
                            _Error(EErr.NONE);
                            break;
                        }

                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:  // [공통] 실린더 및 유틸리티 초기화
                    {
                        if (_Func_PusherForward(false) &&
                            _Func_MgzClamp(true) &&
                            _Func_TopBeltRun(false) &&
                            _Func_BtmBeltRun(false))
                        { _step = STEP_READY; }
                        break;
                    }

                case STEP_READY:    // [준비] 배출 레일 매거진 상태 체크
                    {
                        if (_Check_TopBeltDetect())
                        {
                            _step++;
                        }
                        else
                        { _step += 4; }
                        break;
                    }

                case STEP_READY + 1:    // [준비] 벨트 동작하여 매거진 뒤로 땡김
                    {
                        if (_Func_TopBeltRun(true))
                        {
                            _tmrStepDelay.Start(2000);
                            _step++;
                        }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 대기시간 이후에 배출 레일에 매거진 상태 체크
                    {
                        if (_tmrStepDelay.Check())
                        {
                            _Func_TopBeltRun(false);

                            if (_Check_TopBeltDetect() && _Check_TopBeltFull())
                            {
                                // 매거진 Full에러
                                _Error(EErr.NONE);
                                break;
                            }
                            else if (_Check_TopBeltDetect())
                            {
                                // 매거진 걸림등 알수없는상태 점검필요
                                _Error(EErr.NONE);
                                break;
                            }

                            _step++;
                        }
                        break;
                    }

                case STEP_READY + 3:    // [준비] 벨트 정지 점검
                    {
                        if (_Func_TopBeltRun(false))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:    // [준비] Y 축 대기위치 이동
                    {
                        _MoveF(_axY, 0);
                        _step++;
                        break;
                    }

                case STEP_READY + 5:    // [준비] 축 이동 확인
                    {
                        if (_IsReach(_axY))
                        { _step = STEP_ACTION1; }
                        break;
                    }

                case STEP_ACTION1:    // [동작] Z축 이동
                    {
                        _MoveF(_axZ, 0); // 플레이스 진입위치
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:    // [동작] Z축 이동 확인
                    {
                        if (_IsReach(_axZ))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [동작] Y축 이동
                    {
                        _MoveF(_axY, 0); // 플레이스 위치
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 3:    // [동작] Y축 이동 확인
                    {
                        if (_IsReach(_axY))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 4:    // [동작] 상단 벨트 런
                    {
                        if (_Func_TopBeltRun(true))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 5:    // [동작] Z축 언클램프 위치로 이동
                    {
                        _MoveF(_axZ, 0); // 언클램프 위치
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 6:    // [동작] Z축 이동 확인
                    {
                        if (_IsReach(_axZ))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 7:    // [동작] 매거진 언클램프
                    {
                        if (_Func_MgzClamp(false))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 8:    // [동작] Z축 플레이스 다운 위치로 이동
                    {
                        _MoveF(_axZ, 0); // 플레이스 다운 위치
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 9:    // [동작] Z축 이동 확인. 딜레이 설정
                    {
                        if (_IsReach(_axZ))
                        {
                            _tmrStepDelay.Start(2000);
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 10:    // [동작] 딜레이 대기
                    {
                        if (_tmrStepDelay.Check())
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 11:    // [동작] 벨트 정지
                    {
                        if (_Func_TopBeltRun(false))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 12:    // [동작] 마무리
                    {

                        _step = STEP_FINAL;
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작, 바닥 벨트 역회전
                    {
                        if (_Func_BtmBeltRun(true, false))
                        {
                            _tmrStepDelay.Start(100);
                            _step++;
                        }
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 벨트 역회전 대기시간 체크
                    {
                        if (_tmrStepDelay.Check())
                        {
                            _step++;
                        }
                        break;
                    }

                case STEP_FINAL + 2:   // [정리] 벨트 정지
                    {
                        if (_Func_BtmBeltRun(false))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_FINAL + 3:   // [정리] 서브시퀀스 런
                    {
                        EErr err = EErr.NONE;
                        EDone done = Sub_Final(out err);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _Error(err);
                            break;
                        }
                        break;
                    }

                case STEP_FINAL + 4:   // [정리] 에러 확인
                    {
                        if (_err != EErr.NONE)
                        {
                            _Error(_err);
                            break;
                        }
                        else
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

        public void Cycle_MoveEntry()
        {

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

                case STEP_START + 3:    // [동작] IO동작 초기화
                    {
                        if (_Func_PusherForward(false) &&
                            _Func_TopBeltRun(false) &&
                            _Func_BtmBeltRun(false))
                        { _stepSub = STEP_FINISH; }
                        return EDone.Run;
                    }

                case STEP_START + 4:    // [동작] Y 축 대기위치 이동
                    {
                        _MoveF(_axY, 0);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 5:    // [동작 Y 축 대기위치 이동 확인
                    {
                        if (_IsReach(_axY))
                        { _stepSub = STEP_FINISH; }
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

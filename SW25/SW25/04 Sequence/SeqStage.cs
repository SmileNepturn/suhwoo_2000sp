using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SW25.Sequence
{
    public partial class SeqStage : ISequence
    {

        // 각종 변수 초기화
        public void Initialize()
        {
            // 연계된 Sequence module과의 작업을 위해 참조 포인터 초기화

            // _pSeqInRail = (SeqInRail)SeqManager.GetSeq(ESequence.INRAIL);              // InRail 참조용

        }


        // Manual 동작 전 Interlock check
        public EErr PreCheck(EManual manual)
        {
            EErr err = EErr.NONE;

            switch (manual)
            {
                case EManual.GRD_WARMUP:
                    {

                        if (Io.Get(_ioX_TableVacumm))
                        { 
                            err = EErr.STAGE1_STRIP_DETECT; 
                        }
                        break;
                    }

                case EManual.GRD_CLEAN_TABLE:
                    {
                        if (Io.Get(_ioX_TableVacumm) || Io.Get(_ioX_TableVacuumValveOn))
                        { err = EErr.STAGE1_STRIP_DETECT; }
                        break;
                    }

                case EManual.GRD_CLEAN_STRIP:
                    {
                        if (!Io.Get(_ioX_TableVacumm) || !Io.Get(_ioX_TableVacuumValveOn))
                        { err = EErr.STAGE1_STRIP_NOT_DETECT; }
                        break;
                    }

                case EManual.GRD_GRINDING:
                    {
                        if (Io.Get(_ioX_WheelDetect))
                        { 
                            err = EErr.STAGE1_WHEEL_NOT_DETECT; 
                        }
                        else if (!Io.Get(_ioX_TableVacumm) || !Io.Get(_ioX_TableVacuumValveOn))
                        { 
                            err = EErr.STAGE1_STRIP_NOT_DETECT; 
                        }
                        break;
                    }

                case EManual.GRD_DRESSING:
                    {
                        if (!Io.Get(_ioX_WheelDetect))
                        { 
                            err = EErr.STAGE1_WHEEL_NOT_DETECT; 
                        }
                        break;
                    }

                case EManual.GRD_DRESSING_TBL:
                    {
                        if (!Io.Get(_ioX_WheelDetect))
                        {
                            err = EErr.STAGE1_WHEEL_NOT_DETECT; 
                        }
                        break;
                    }

                case EManual.GRD_TABLE_GRINDING:
                    {
                        if (!Io.Get(_ioX_WheelDetect))
                        { 
                            err = EErr.STAGE1_WHEEL_NOT_DETECT; 
                        }
                        break;
                    }

                case EManual.GRD_MEASURE_PROBE:
                    {
                        if (!Io.Get(_ioX_TableVacumm) || !Io.Get(_ioX_TableVacuumValveOn))
                        { 
                            err = EErr.STAGE1_STRIP_NOT_DETECT; 
                        }
                        break;
                    }

                case EManual.GRD_MEASURE_PROBE_REPEAT:
                    {
                        break;
                    }

                case EManual.GRD_MEASURE_PAD:
                    {
                        if (!Io.Get(_ioX_WheelDetect))
                        {
                            err = EErr.STAGE1_WHEEL_NOT_DETECT;
                        }
                        break;
                    }

                case EManual.GRD_MEASURE_WHEEL:
                    {
                        if (!Io.Get(_ioX_WheelDetect))
                        {
                            err = EErr.STAGE1_WHEEL_NOT_DETECT;
                        }
                        break;
                    }

                case EManual.GRD_MEASURE_WHEEL_TBL:
                    {
                        if (!Io.Get(_ioX_WheelDetect))
                        {
                            err = EErr.STAGE1_WHEEL_NOT_DETECT;
                        }
                        break;
                    }

                case EManual.GRD_MEASURE_DRESSER:
                    {
                        if (Io.Get(_ioX_TableVacumm) || Io.Get(_ioX_TableVacuumValveOn))
                        {
                            err = EErr.STAGE1_STRIP_DETECT;
                        }
                        break;
                    }

                case EManual.GRD_MEASURE_DRESSER_TBL:
                    {
                        if (Io.Get(_ioX_TableVacumm) || Io.Get(_ioX_TableVacuumValveOn))
                        {
                            err = EErr.STAGE1_STRIP_DETECT;
                        }
                        break;
                    }

                case EManual.GRD_MEASURE_TABLE:
                    {
                        break;
                    }

                case EManual.GRD_MEASURE_LASER:
                    {
                        if (!Io.Get(_ioX_TableVacumm) || !Io.Get(_ioX_TableVacuumValveOn))
                        {
                            err = EErr.STAGE1_STRIP_NOT_DETECT;
                        }
                        break;
                    }
                case EManual.GRD_MEASURE_ORIGIN:
                    {
                        break;
                    }
            }

            return err;
        }

        /// <summary>
        /// 시퀀스 런 동작 도중 항시 체크해야하는 항목 검사
        /// 에러 발생시 자체적으로 에러 발생
        /// </summary>
        protected override void _ContinuousCheck()
        {
            if (Data.State == EState.ERROR) { return; }

            if (Io.Get(_ioX_LeftLeak))
            {
                _Error(EErr.STAGE1_LEAK_SENSOR_ERROR, "Grind table Left leak sensor.");
            }
            else if (Io.Get(_ioX_RightLeak))
            {
                _Error(EErr.STAGE1_LEAK_SENSOR_ERROR, "Grind table Right leak sensor.");
            }
            //else if (Io.Get(EIo.X_GRIND_PUMP_LEAK))
            //{
            //    _Error(EErr.GRIND_PUMP_LEAK, "Pump inside leak sensor.");
            //}
            //else if (Io.Get(EIo.X_GRIND_PUMP_WATERBOX_LEAK))
            //{
            //    _Error(EErr.GRIND_PUMP_WATERBOX_LEAK, "Pump water box leak sensor.");
            //}

            //if (_isPumpCheck)
            //{
            //    for (int i = 0; i < 2; i++)
            //    {
            //        EPump pump = IoUnitManager.PumpState(i);
            //        if (pump == EPump.IDLE)
            //        {
            //            EErr err = i == 0 ? EErr.GRIND_PUMP1_OFF : EErr.GRIND_PUMP2_OFF;
            //            _Error(err, $"Pump{i + 1} off.");
            //        }
            //        else if (pump == EPump.FLOW_LOW)
            //        {
            //            EErr err = i == 0 ? EErr.GRIND_PUMP1_FLOW_LOW : EErr.GRIND_PUMP2_FLOW_LOW;
            //            _Error(err, $"Pump{i + 1} flow low.");
            //        }
            //        else if (pump == EPump.TEMP_HIGH)
            //        {
            //            EErr err = i == 0 ? EErr.GRIND_PUMP1_TEMP_HIGH : EErr.GRIND_PUMP2_TEMP_HIGH;
            //            _Error(err, $"Pump{i + 1} temp. high.");
            //        }
            //        else if (pump == EPump.OVERLOAD)
            //        {
            //            EErr err = i == 0 ? EErr.GRIND_PUMP1_OVERLOAD : EErr.GRIND_PUMP2_OVERLOAD;
            //            _Error(err, $"Pump{i + 1} overload.");
            //        }
            //    }
            //}
        }

        protected override void _Error(EAx axis, string txt)
        {
            EErr err = EErr.NONE;
            switch (axis)
            {
                case EAx.STAGE1_Y:
                    err = EErr.STAGE1_Y_AXIS_ERROR;
                    break;

                case EAx.STAGE1_Z:
                    err = EErr.STAGE1_Z_AXIS_ERROR;
                    break;

                case EAx.STAGE1_PX:
                    err = EErr.STAGE1_PX_AXIS_ERROR;
                    break;

                case EAx.STAGE1_PZ:
                    err = EErr.STAGE1_PZ_AXIS_ERROR;
                    break;

                case EAx.STAGE1_DZ:
                    err = EErr.STAGE1_DZ_AXIS_ERROR;
                    break;

                case EAx.STAGE1_VX:
                    err = EErr.STAGE1_VX_AXIS_ERROR;
                    break;

                // Stage 2
                case EAx.STAGE2_Y:
                    err = EErr.STAGE2_Y_AXIS_ERROR;
                    break;

                case EAx.STAGE2_Z:
                    err = EErr.STAGE2_Z_AXIS_ERROR;
                    break;

                case EAx.STAGE2_PX:
                    err = EErr.STAGE2_PX_AXIS_ERROR;
                    break;

                case EAx.STAGE2_PZ:
                    err = EErr.STAGE2_PZ_AXIS_ERROR;
                    break;

                case EAx.STAGE2_DZ:
                    err = EErr.STAGE2_DZ_AXIS_ERROR;
                    break;

                //case EAx.STAGE2_VX:
                //    err = EErr.STAGE2_VX_AXIS_ERROR;
                //    break;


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


            // Stage1과 Stage2구분하여 Alarm을 발생시켜준다.
            if (_number == Globals.STAGE_2)
            {
                // Stage 2 Error code로 변경시켜준다.
                err = err + (EErr.STAGE2_ERROR - EErr.STAGE1_ERROR);
            }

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
                axis.Stop();
            }

            _spl.Stop();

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
            Data.CurSequence[_seq] = _isServo ? EManual.GRD_SERVO_ON : EManual.GRD_SERVO_OFF;
            Cycle_Servo(_isServo);

            if (_done == EDone.Finish)
            {
                if (State == EState.MANUAL && (_seqSet == EManual.GRD_SERVO_ON || _seqSet == EManual.GRD_SERVO_OFF))
                {
                    _Log("[WORK] Init Servo End.");
                    _Null();
                }
                else
                {
                    // 다음동작 홈을 강제로 잡을지 아닐지 판단
                    _isReHome = (State == EState.MANUAL && _seqSet == EManual.GRD_INITIAL);
                    _Log("[WORK] Init Servo -> Init Initial");
                    _work = _Init_Initial;
                }
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }

        protected override void _Init_Initial()
        {
            Data.CurSequence[_seq] = EManual.GRD_INITIAL;
            Cycle_Initial(_isReHome);

            if (_done == EDone.Finish)
            {
                if (State == EState.MANUAL && _seqSet == EManual.GRD_INITIAL)
                {
                    _Log("[WORK] Init Initial end.");
                    _Null();
                }
                else
                {
                    _Log("[WORK] Init Initial -> Init End");
                    _work = _Init_End;
                }
            }
            else if (_done == EDone.Error)
            {
                _work = null;
            }
        }

        protected override void _Init_End()
        {
            Data.CurSequence[_seq] = EManual.NONE;
            _isTable = false;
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
            _workReturn = null;
            _isPumpCheck = false;
            switch (_seqSet)
            {
                case EManual.GRD_WAIT:
                    _work = _Work_Wait;
                    break;
                case EManual.GRD_WARMUP:
                    _work = _Work_WarmUp;
                    break;

                case EManual.GRD_CLEAN_TABLE:
                    _work = _Work_CleanTable;
                    break;
                case EManual.GRD_CLEAN_STRIP:
                    _isPumpCheck = true;
                    _work = _Work_CleanStrip;
                    break;

                case EManual.GRD_GRINDING:
                    _isPumpCheck = true;
                    _workStep = 0;
                    _work = _Work_GrindPre;
                    break;
                case EManual.GRD_DRESSING:
                case EManual.GRD_DRESSING_TBL:
                    _isTable = _seqSet == EManual.GRD_DRESSING_TBL;
                    _isPadRef = false;
                    _workStep = 0;
                    _work = _Work_DressingPre;
                    break;
                case EManual.GRD_TABLE_GRINDING:
                    _workStep = 0;
                    _work = _Work_TableGrindPre;
                    break;

                case EManual.GRD_MEASURE_PROBE:
                    _isPumpCheck = true;
                    _meaKey = MENUAL;
                    _work = _Work_MeasureProbe;
                    break;
                case EManual.GRD_MEASURE_PROBE_REPEAT:
                    _meaKey = MENUAL;
                    _work = _Work_MeasureProbeRepeat;
                    break;
                case EManual.GRD_MEASURE_PAD:
                case EManual.GRD_MEASURE_PAD_REF:
                case EManual.GRD_MEASURE_WHEEL:
                case EManual.GRD_MEASURE_WHEEL_TBL:
                    _isTable = _seqSet == EManual.GRD_MEASURE_WHEEL_TBL;
                    _isPadRef = _seqSet == EManual.GRD_MEASURE_PAD_REF;
                    _work = _Work_MeasureWheel;
                    break;

                case EManual.GRD_MEASURE_DRESSER:
                case EManual.GRD_MEASURE_DRESSER_TBL:
                    _isTable = _seqSet == EManual.GRD_MEASURE_DRESSER_TBL;
                    _work = _Work_MeasureDresser;
                    break;
                case EManual.GRD_MEASURE_TABLE:
                    _work = _Work_MeasureTable;
                    break;
                case EManual.GRD_MEASURE_LASER:
                    _isPumpCheck = true;
                    _meaKey = MENUAL;
                    _work = _Work_MeasureLaser;
                    break;
                case EManual.GRD_MEASURE_ORIGIN:
                    _work = _Work_MeasureOrigin;
                    break;
                case EManual.GRD_REPLACE_WHEEL:
                case EManual.GRD_REPLACE_DRESSER:
                    _replaceType = _seqSet == EManual.GRD_REPLACE_WHEEL ? EReplaceType.WHEEL : EReplaceType.DRESSER;
                    _work = _Work_Replace;
                    break;

                default:
                    _Null();
                    break;
            }
        }

        private void _Work_Wait()
        {
            Data.CurSequence[_seq] = EManual.GRD_WAIT;
            Cycle_Wait();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Wait -> Stop");
                    Stop();
                }
                else
                {
                    _workStep++;
                    _Log("[WORK] Wait -> Work Return");
                    _work = _workReturn;
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_WarmUp()
        {
            Data.CurSequence[_seq] = EManual.GRD_WARMUP;
            Cycle_WarmUp();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                _Log("[WORK] Warm Up -> Wait");
                _work = _Work_Wait;
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_CleanTable()
        {
            Data.CurSequence[_seq] = EManual.GRD_CLEAN_TABLE;
            Cycle_Clean(ECleanType.TABLE);
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Clean Table -> Wait");
                    _work = _Work_Wait;
                }
                else
                {
                    _workStep++;
                    _Log("[WORK] Clean Table -> Work Return");
                    _work = _workReturn;
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_CleanStrip()
        {
            Data.CurSequence[_seq] = EManual.GRD_CLEAN_STRIP;
            Cycle_Clean(ECleanType.STRIP);
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Clean Strip -> Wait");
                    _work = _Work_Wait;
                }
                else
                {
                    _workStep++;
                    _Log("[WORK] Clean Strip -> Work Return");
                    _work = _workReturn;
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_GrindPre()
        {
            switch (_workStep)
            {
                case 0: // 초기화
                    {
                        _workReturn = _Work_GrindPre;
                        _meaKey = BEFORE;
                        _data.MeaKey.Clear();
                        _meaNumbr = 0;
                        // 레시피 복사
                        _data.Para = _data.Recipe.Parm[1].Clone();
                        _isContact = _data.Recipe.IsContactFirst;
                        _data.PadGrindCount = 1;
                        _data.PadLoopIndex = 1;
                        _workStep++;
                        break;
                    }
                case 1: // 메카측정
                    {
                        if (!_data.IsMeca)
                        {
                            _Log("[WORK] Grinding Pre -> Measure Meca");
                            _work = _Work_MeasureOrigin;
                        }
                        else { _workStep++; }
                        break;
                    }
                case 2: // 휠 측정
                    {
                        if (_data.Recipe.IsWhlLoss)
                        {
                            _Log("[WORK] Grinding Pre -> Measure Pad");
                            _work = _Work_MeasureWheel;
                        }
                        else{ _workStep++; }
                        break;
                    }
                case 3: // 자재측정
                    {
                        _Log("[WORK] Grinding Pre -> Measure Probe Before");
                        _work = _Work_MeasureProbe;
                        break;
                    }
                case 4: // 레이저측정
                    {
                        _Log("[WORK] Grinding Pre -> Measure Laser Before");
                        _work = _Work_MeasureLaser;
                        break;
                    }
                case 5: // 그라인딩
                    {
                        _data.WheelLoss = 0;
                        _data.CurrentStep = 0;
                        _data.CycleCount = 0;
                        _Log("[WORK] Grinding Pre -> Grind");
                        _work = _Work_Grind;
                        break;
                    }
            }
        }

        private void _Work_Grind()
        {
            Data.CurSequence[_seq] = EManual.GRD_GRINDING;
            Cycle_GrindPad();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                _workStep = 0;
                _Log("[WORK] Grinding -> Grind Wait");
                _work = _Work_GrindWait;
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_GrindWait()
        {
            switch (_workStep)
            {
                case 0: // 초기화
                    {
                        _workReturn = _Work_GrindWait;
                        _data.PadLoopIndex++;
                        _meaNumbr++;
                        _meaKey = $"{MEASURE}{_meaNumbr:D2}";
                        _workStep++;
                        break;
                    }
                case 1: // 휠 측정
                    {
                        if (_data.Recipe.IsWhlLoss)
                        {
                            _Log("[WORK] Grinding Wait -> Measure Pad");
                            _work = _Work_MeasureWheel;
                        }
                        else { _workStep++; }
                        break;
                    }
                case 2: // 스트립 크리닝
                    {
                        if (Option.Grinds[_number].CleanStr_WKnifeCount == 0 &&
                            Option.Grinds[_number].CleanStr_AKnifeCount == 0)
                        { _workStep++; }
                        else
                        {
                            _Log("[WORK] Grinding Wait -> Clean Strip");
                            _work = _Work_CleanStrip;
                        }
                        break;
                    }
                case 3: // 프로브측정
                    {
                        //_Log("[WORK] Grinding Wait -> Measure Probe");
                        //_work = _Work_MeasureProbe;
                        _workStep++;
                        break;
                    }
                case 4: // 레이저측정
                    {
                        _Log("[WORK] Grinding Wait -> Measure Laser");
                        _work = _Work_MeasureLaser;
                        break;
                    }
                case 5: // 횟수 분기
                    {
                        // 횟수 남았으면반복 동작
                        // 횟수 완료 하였으면 창 띄우고 대기
                        if (_data.PadLoopIndex <= _data.Para.LoopCnt)
                        {
                            _Log($"[WORK] Pad loop count:{_data.PadLoopIndex}/{_data.Para.LoopCnt}");
                            _workStep = 100;
                        }
                        else { _workStep++; }
                        break;
                    }
                case 6: // 대기위치
                    {
                        _Log("[WORK] Grinding Wait -> Move Wait");
                        _work = _Work_Wait;
                        break;
                    }                
                case 7: // 대기 창 출력
                    {
                        _data.IsContinue = false;
                        _data.IsFinish = false;
                        MessageManager.ShowWait();
                        _workStep++;
                        break;
                    }
                case 8: // 대기 결과값 획득
                    {
                        if (_data.IsFinish)
                        {
                            // 마침
                            _workStep = 999;
                        }
                        else if (_data.IsContinue)
                        {
                            // 다시 그라인딩
                            _data.PadLoopIndex = 1;
                            _workStep = 100;
                        }
                        break;
                    }
                case 100:
                    {
                        _isContact = _data.Recipe.IsContactStep;
                        _workStep = 0;
                        _data.CycleCount = 0;
                        _Log("[WORK] Grinding Wait -> Grind");
                        _work = _Work_Grind;
                        break;
                    }

                case 999:
                    {
                        _workStep = 0;
                        _Log("[WORK] Grinding Wait -> Grind Post");
                        _work = _Work_GrindPost;
                        break;
                    }
            }
        }

        private void _Work_GrindPost()
        {
            switch (_workStep)
            {
                case 0:
                    {
                        _workReturn = _Work_GrindPost;
                        _meaKey = AFTER;
                        _workStep++;
                        break;
                    }
                //case 1:
                //    {
                //        _Log("[WORK] Grinding Post -> Clean Strip");
                //        _work = _Work_CleanStrip;
                //        break;
                //    }

                case 1:
                    {
                        _Log("[WORK] Grinding Post -> Measure Probe After");
                        _work = _Work_MeasureProbe;
                        break;
                    }

                case 2:
                    {
                        _Log("[WORK] Grinding Post -> Measure Laser After");
                        _work = _Work_MeasureLaser;
                        break;
                    }

                case 3:
                    {
                        _workReturn = null;
                        _data.CurrentStep = 0;
                        _Log("[WORK] Grinding Post -> Wait");
                        _work = _Work_Wait;
                        break;
                    }
            }
        }

        private void _Work_DressingPre()
        {
            switch (_workStep)
            {
                case 0:
                    {
                        _workReturn = _Work_DressingPre;
                        _meaKey = BEFORE;
                        _workStep++;
                        break;
                    }
                case 1:
                    {
                        if (!_data.IsMeca)
                        {
                            _Log("[WORK] Dressing Pre -> Measure Meca");
                            _work = _Work_MeasureOrigin;
                        }
                        else
                        { _workStep++; }
                        break;
                    }
                case 2:
                    {
                        _Log("[WORK] Dressing Pre -> Measure Wheel");
                        _work = _Work_MeasureWheel;
                        break;
                    }
                case 3:
                    {
                        _Log("[WORK] Dressing Pre -> Measure Dresser");
                        _work = _Work_MeasureDresser;
                        break;
                    }
                case 4:
                    {
                        _Log("[WORK] Dressing Pre -> Dressing");
                        _work = _Work_Dressing;
                        break;
                    }
            }
        }

        private void _Work_Dressing()
        {
            Data.CurSequence[_seq] = EManual.GRD_DRESSING;
            Cycle_Dressing(_isTable);
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                _workStep = 0;
                _Log("[WORK] Dressing -> Dressing Post");
                _work = _Work_DressingPost;
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_DressingPost()
        {
            switch (_workStep)
            {
                case 0:
                    {
                        _workReturn = _Work_DressingPost;
                        _meaKey = AFTER;
                        _workStep++;
                        break;
                    }
                case 1:
                    {
                        _Log("[WORK] Dressing Post -> Measure Wheel");
                        _work = _Work_MeasureWheel;
                        break;
                    }
                case 2:
                    {
                        _Log("[WORK] Dressing Post -> Measure Dresser");
                        _work = _Work_MeasureDresser;
                        break;
                    }
                case 3:
                    {
                        _Log("[WORK] Dressing Post -> Table Clean");
                        _work = _Work_CleanTable;
                        break;
                    }
                case 4:
                    {
                        _workReturn = null;
                        _Log("[WORK] Dressing Post -> Wait");
                        _work = _Work_Wait;
                        break;
                    }
            }
        }

        private void _Work_TableGrindPre()
        {
            switch (_workStep)
            {
                case 0:
                    {
                        _workReturn = _Work_TableGrindPre;
                        _isTable = true;
                        _meaKey = BEFORE;
                        _data.IsMeca = false;
                        _workStep++;
                        break;
                    }
                case 1:
                    {
                        if (!_data.IsMeca)
                        {
                            _Log("[WORK] Dressing Pre -> Measure Meca");
                            _work = _Work_MeasureOrigin;
                        }
                        else
                        { _workStep++; }
                        break;
                    }
                case 2:
                    {
                        _Log("[WORK] Table Pre -> Measure Table");
                        _work = _Work_MeasureTable;
                        break;
                    }
                case 3:
                    {
                        _Log("[WORK] Table Pre -> Measure Wheel");
                        _work = _Work_MeasureWheel;
                        break;
                    }
                case 4:
                    {
                        _Log("[WORK] Table Pre -> Table Grinding");
                        _work = _Work_TableGrind;
                        break;
                    }
            }
        }

        private void _Work_TableGrind()
        {
            Data.CurSequence[_seq] = EManual.GRD_TABLE_GRINDING;
            Cycle_GrindingTable();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                _workStep = 0;
                _Log("[WORK] Table Gridning -> Table Post");
                _work = _Work_TableGrindPost;
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_TableGrindPost()
        {
            switch (_workStep)
            {
                case 0:
                    {
                        _workReturn = _Work_TableGrindPost;
                        _meaKey = AFTER;
                        _data.IsMeca = false;
                        _workStep++;
                        break;
                    }
                case 1:
                    {
                        _Log("[WORK] Table Post -> Measure Wheel");
                        _work = _Work_MeasureWheel;
                        break;
                    }
                case 2:
                    {
                        if (!_data.IsMeca)
                        {
                            _Log("[WORK] Dressing Pre -> Measure Meca");
                            _work = _Work_MeasureOrigin;
                        }
                        else
                        { _workStep++; }
                        break;
                    }
                case 3:
                    {
                        _Log("[WORK] Table Post -> Measure Table");
                        _work = _Work_MeasureTable;
                        break;
                    }
                case 4:
                    {
                        _Log("[WORK] Table Post -> Clean Table");
                        _work = _Work_CleanTable;
                        break;
                    }
                case 5:
                    {
                        _workReturn = null;
                        _Log("[WORK] Table Post -> Wait");
                        _work = _Work_Wait;
                        break;
                    }
            }
        }

        private void _Work_MeasureProbe()
        {
            Data.CurSequence[_seq] = EManual.GRD_MEASURE_PROBE;
            Cycle_MeasureProbe(_meaKey);
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Measure Origin -> Wait");
                    _work = _Work_Wait;
                }
                else
                {
                    _workStep++;
                    _Log("[WORK] Measure Origin -> Work Return");
                    _work = _workReturn;
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_MeasureProbeRepeat()
        {
            Data.CurSequence[_seq] = EManual.GRD_MEASURE_PROBE_REPEAT;
            Cycle_MeasureProbeRepeat();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                _work = _Work_Wait;
                _Log("[WORK] Measure Probe Repeat -> Wait");
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_MeasureWheel()
        {
            Data.CurSequence[_seq] = EManual.GRD_MEASURE_WHEEL;
            if (_isTable) { Cycle_MeasureWheel(_isTable); }
            else { Cycle_MeasurePad(); }

            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Measure Wheel -> Wait");
                    _work = _Work_Wait;
                }
                else
                {
                    _workStep++;
                    _Log("[WORK] Measure Wheel -> Work Return");
                    _work = _workReturn;
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_MeasureDresser()
        {
            Data.CurSequence[_seq] = EManual.GRD_MEASURE_DRESSER;
            Cycle_MeasureDress(_isTable);
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Measure Dresser -> Wait");
                    _work = _Work_Wait;
                }
                else
                {
                    _workStep++;
                    _Log("[WORK] Measure Dresser -> Work Return");
                    _work = _workReturn;
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_MeasureTable()
        {
            Data.CurSequence[_seq] = EManual.GRD_MEASURE_TABLE;
            Cycle_MeasureTable();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Measure Table -> Wait");
                    _work = _Work_Wait;
                }
                else
                {
                    _workStep++;
                    _Log("[WORK] Measure Table -> Work Return");
                    _work = _workReturn;
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_MeasureLaser()
        {
            Data.CurSequence[_seq] = EManual.GRD_MEASURE_LASER;
            Cycle_MeasureLaser(_meaKey);
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Measure Laser -> Wait");
                    _work = _Work_Wait;
                }
                else
                {
                    _workStep++;
                    _Log("[WORK] Measure Laser -> Work Return");
                    _work = _workReturn;
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_MeasureOrigin()
        {
            Data.CurSequence[_seq] = EManual.GRD_MEASURE_ORIGIN;
            Cycle_MeasureOrigin();
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                if (_workReturn == null)
                {
                    _Log("[WORK] Measure Origin -> Wait");
                    _work = _Work_Wait; 
                }
                else
                {
                    _Log("[WORK] Measure Origin -> Work Return");
                    _work = _workReturn; 
                }
            }
            else if (_done == EDone.Error)
            { _work = null; }
        }

        private void _Work_Replace()
        {
            Data.CurSequence[_seq] = _replaceType == EReplaceType.WHEEL ? EManual.GRD_REPLACE_WHEEL :
                                                                          EManual.GRD_REPLACE_DRESSER;
            Cycle_Replace(_replaceType);
            if (_done == EDone.Finish)
            {
                if (State == EState.ToSTOP)
                {
                    _Log("[WORK] To Stop -> Null");
                    _Null();
                    return;
                }

                _Log("[WORK] Replace -> Stop");
                Stop();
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
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:
                    {
                        foreach (var axis in _axes.Values)
                        {
                            axis.SetClear();
                        }
                        _spl.SetClear();
                        _Log("Axes, Spindle clear.");
                        _step++;
                        break;
                    }

                case STEP_START + 2:
                    {
                        _spl.SetServo(true);
                        IoUnitManager.Get(EIoUnitID.SPINDLE1_COOLANT).Init();
                        _Log("Spindle servo on.");
                        _step++;
                        break;
                    }

                case STEP_START + 3:
                    {
                        if (_Func_SplCoolantOn(true))
                        { _step++; }
                        break;
                    }

                case STEP_START + 4:
                    {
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

                case STEP_START + 5:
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

                case STEP_START + 2:  // 축 점검
                    {
                        foreach (var key in IoUnitManager.Keys)
                        {
                            IoUnitManager.Get(key).Init();
                            _Log("Io unit initialize.");
                        }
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

                case STEP_START + 2:  // 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:  // Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosBase.Grinds[_number].SplZ_Wait);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:
                    {
                        _MoveF(_axTbl, PosBase.Grinds[_number].Tbl_Wait);
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Wait);
                        _step++;
                        break;
                    }

                case STEP_READY + 3:
                    {
                        if (_IsReach(_axTbl) &&
                            _IsReach(_axPrb))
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

        public void Cycle_WarmUp()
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
                        _Log("===== WARM-UP START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_TCleanSpongeOn(true);
                        result &= _Func_TCleanAKnifeOn(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] 축 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 테이블, 프로브 축 대기위치 이동
                    {
                        _MoveF(_axTbl, PosSystem.Grinds[_number].Tbl_GrdS);
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Wait);
                        _step++;
                        break;
                    }

                case STEP_READY + 3:    // [준비] 축 이동 확인
                    {
                        if (_IsReach(_axTbl) &&
                            _IsReach(_axPrb))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:    // [준비] 워터 온
                    {
                        bool result = _Func_SplWaterOn(true);
                        result &= _Func_GrdWaterOn(true);
                        result &= _Func_WCleanerOn(true);
                        if (result)
                            _step++;
                        break;
                    }

                case STEP_READY + 5:    // [준비] 스핀들 런
                    {
                        _SplRun(Option.General.WarmUp_Vel);
                        _step++;
                        break;
                    }

                case STEP_READY + 6:    // [준비] 스핀들 동작 확인
                    {
                        if (_IsSplReach(Option.General.WarmUp_Vel))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 7:    // [준비] 시작 전 파라메터 세팅
                    {
                        _data.WarmUpStart = DateTime.Now;
                        // 진행 방향 초기화
                        _warmDirection = false;
                        // 완료 시간 설정
                        _data.WarmUpTarget = _data.WarmUpStart.AddMinutes(Option.General.WarmUp_Time);
                        _Log($"Warm-up time set.  Time:{ Option.General.WarmUp_Time}min");
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_LOOP:    // [반복] 완료 여부 판단
                    {
                        // 완료 시간 판단
                        if (DateTime.Now >= _data.WarmUpTarget)
                        {
                            Data.IsWarm = true;
                            Data.WarmLastTime = DateTime.Now;
                            _Log("Warm-up finish.");
                            _step = STEP_FINAL;
                        }
                        else
                        {
                            _step++;
                        }
                        break;
                    }

                case STEP_LOOP + 1:    // [반복] 테이블 이동
                    {
                        _pos[_axTbl] = _warmDirection ? PosSystem.Grinds[_number].Tbl_GrdS
                                                      : PosSystem.Grinds[_number].Tbl_GrdE;
                        _MoveF(_axTbl, _pos[_axTbl]);
                        _step++;
                        break;
                    }

                case STEP_LOOP + 2:    // [반복] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        {
                            _warmDirection = !_warmDirection;
                            _step = STEP_LOOP;
                        }
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _data.WarmUpTarget = DateTime.MinValue;
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

                case STEP_FINISH:   // 마무리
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

        public void Cycle_Clean(ECleanType type)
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
                        _Log($"===== CLEANING {(type == ECleanType.TABLE ? "TABLE" : "STRIP")} START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:  // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] 축 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 변수 초기화
                    {
                        _cleanSponge = 0;
                        _cleanWKnife = 0;
                        _cleanAKnife = 0;
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_LOOP:    // [준비] 동작 구분 (스폰지, 워터나이프, 에어나이프), 종료 체크
                    {
                        int sponge = (type == ECleanType.TABLE) ? Option.Grinds[_number].CleanTbl_SpongeCount : 0;
                        int wknife = (type == ECleanType.TABLE) ? Option.Grinds[_number].CleanTbl_WKnifeCount : Option.Grinds[_number].CleanStr_WKnifeCount;
                        int aknife = (type == ECleanType.TABLE) ? Option.Grinds[_number].CleanTbl_AKnifeCount : Option.Grinds[_number].CleanStr_AKnifeCount;
                        if (sponge > 0 && _cleanSponge == 0)
                        {
                            _cleanCnt = sponge;
                            _cleanVel = Option.Grinds[_number].CleanTbl_SpongeSpeed;
                            _cleanPosS = PosSystem.Grinds[_number].Tbl_CleanS;
                            _cleanPosE = PosSystem.Grinds[_number].Tbl_CleanE;
                            _Log($"Sponge cleaning start.  Count : {sponge}");
                            _step = STEP_ACTION1;
                        }
                        else if (wknife > 0 && _cleanWKnife == 0)
                        {
                            _cleanCnt = wknife;
                            _cleanVel = (type == ECleanType.TABLE) ? Option.Grinds[_number].CleanTbl_WKnifeSpeed : Option.Grinds[_number].CleanStr_WKnifeSpeed;
                            _cleanPosS = PosSystem.Grinds[_number].Tbl_CleanS;
                            _cleanPosE = PosSystem.Grinds[_number].Tbl_CleanE;
                            _Log($"Water Knife cleaning start.  Count : {wknife}");
                            _step = STEP_ACTION2;
                        }
                        else if (aknife > 0 && _cleanAKnife == 0)
                        {
                            _cleanCnt = aknife;
                            _cleanVel = (type == ECleanType.TABLE) ? Option.Grinds[_number].CleanTbl_AKnifeSpeed : Option.Grinds[_number].CleanStr_AKnifeSpeed;
                            _cleanPosS = PosSystem.Grinds[_number].Tbl_CleanS;
                            _cleanPosE = PosSystem.Grinds[_number].Tbl_CleanE;
                            _Log($"Air knife cleaning start.  Count : {aknife}");
                            _step = STEP_ACTION3;
                        }
                        else
                        {
                            _Log($"All cleaning finish.");
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                #region Sponge cleaning
                case STEP_ACTION1:    // [Sponge] 테이블 시작위치 이동
                    {
                        _MoveF(_axTbl, _cleanPosS);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:    // [Sponge] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [Sponge] 스펀지 다운 및 워터 온
                    {
                        bool result = _Func_TCleanDown(true);
                        result &= _Func_TCleanSpongeOn(true);
                        if (result)
                            _step++;
                        break;
                    }

                case STEP_ACTION1 + 3:    // [Sponge 반복] 테이블 이동 명령
                    {
                        _pos[_axTbl] = (_cleanSponge % 2 == 0) ? _cleanPosE : _cleanPosS;
                        _MoveV(_axTbl, _pos[_axTbl], _cleanVel);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 4:    // [Sponge 반복] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 5:    // [Sponge 반복] 카운트 증가, 완료 판단
                    {
                        _cleanSponge++;
                        string log = $"Count : {_cleanSponge}/{_cleanCnt}";
                        if (_cleanSponge >= _cleanCnt)
                        {
                            _Log($"Sponge cleaning finish.  {log}");
                            _step++;
                        }
                        else
                        {
                            _Log($"Sponge cleaning in progress.  {log}");
                            _step = STEP_ACTION1 + 3;
                        }
                        break;
                    }

                case STEP_ACTION1 + 6:    // [Sponge] 완료 후 유틸리디 종료
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_TCleanSpongeOn(false);
                        if (result)
                            _step = STEP_LOOP;
                        break;
                    }
                #endregion

                #region Water knife cleaning
                case STEP_ACTION2:    // [WKnife] 스펀지 다운 및 워터 온
                    {
                        if (_Func_TCleanWKnifeOn(true))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION2 + 1:    // [WKnife] 테이블 시작위치 이동
                    {
                        _MoveF(_axTbl, _cleanPosS);
                        _step++;
                        break;
                    }

                case STEP_ACTION2 + 2:    // [WKnife] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION2 + 3:    // [WKnife 반복] 테이블 이동 명령
                    {
                        _pos[_axTbl] = (_cleanWKnife % 2 == 0) ? _cleanPosE : _cleanPosS;
                        _MoveV(_axTbl, _pos[_axTbl], _cleanVel);
                        _step++;
                        break;
                    }

                case STEP_ACTION2 + 4:    // [WKnife 반복] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION2 + 5:    // [WKnife 반복] 카운트 증가, 완료 판단
                    {
                        _cleanWKnife++;
                        string log = $"Count : {_cleanWKnife}/{_cleanCnt}";
                        if (_cleanWKnife >= _cleanCnt)
                        {
                            _Log($"Water knife cleaning finish.  {log}");
                            _step++;
                        }
                        else
                        {
                            _Log($"Water knife cleaning in progress.  {log}");
                            _step = STEP_ACTION2 + 3;
                        }
                        break;
                    }

                case STEP_ACTION2 + 6:    // [WKnife] 완료 후 유틸리디 종료
                    {
                        if (_Func_TCleanWKnifeOn(false))
                        { _step = STEP_LOOP; }
                        break;
                    }
                #endregion

                #region Air knife cleaning
                case STEP_ACTION3:   // [AKnife] 에어 나이프 온
                    {
                        if (_Func_TCleanAKnifeOn(true))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION3 + 1:   // [AKnife] 테이블 시작위치 이동
                    {
                        _MoveF(_axTbl, _cleanPosS);
                        _step++;
                        break;
                    }

                case STEP_ACTION3 + 2:   // [AKnife] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION3 + 3:   // [AKnife 반복] 테이블 이동 명령
                    {
                        _pos[_axTbl] = (_cleanAKnife % 2 == 0) ? _cleanPosE : _cleanPosS;
                        _MoveV(_axTbl, _pos[_axTbl], _cleanVel);
                        _step++;
                        break;
                    }

                case STEP_ACTION3 + 4:   // [AKnife 반복] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION3 + 5:   // [AKnife 반복] 카운트 증가, 완료 판단
                    {
                        _cleanAKnife++;
                        string log = $"Count : {_cleanAKnife}/{_cleanCnt}";
                        if (_cleanAKnife >= _cleanCnt)
                        {
                            _Log($"Air knife cleaning finish.  {log}");
                            _step++;
                        }
                        else
                        {
                            _Log($"Air knife cleaning in progress.  {log}");
                            _step = STEP_ACTION3 + 3;
                        }
                        break;
                    }

                case STEP_ACTION3 + 6:   // [AKnife] 완료 후 유틸리티 종료
                    {
                        if (_Func_TCleanAKnifeOn(false))
                        { _step = STEP_LOOP; }
                        break;
                    }
                #endregion

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

                case STEP_FINISH:   // [공통] 마무리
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

        public void Cycle_Grinding()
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
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _Log("Move wait position start.");
                        _step++;
                        break;
                    }

                case STEP_START + 1:  // 사전 점검
                    {
                        if (!Io.Get(_ioX_WheelDetect))
                        {
                            _Error(EErr.STAGE1_WHEEL_NOT_DETECT, "Wheel is not installed.");
                        }
                        else if (!Io.Get(_ioX_TableVacumm) || !Io.Get(_ioX_TableVacuumValveOn))
                        {
                            _Error(EErr.STAGE1_STRIP_NOT_DETECT, "No material loaded.");
                        }
                        else
                        {
                            _Log("Pre-check completed.");
                            _step++;
                        }
                        break;
                    }

                case STEP_START + 2:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        {
                            _Log("All axes state ready.");
                            _step++;
                        }
                        break;
                    }

                case STEP_START + 3:  // 실린더 및 유틸리티 초기화
                    {
                        if (_Func_TCleanDown(false))
                        {
                            _Log("Cylinder, Utility initialize.");
                            _step = STEP_READY;
                        }
                        break;
                    }

                case STEP_READY:  // Z, PZ, DZ 축 홈
                    {

                        _step++;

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

        public void Cycle_GrindPad()
        {
            // 동작중 실시간 체크
            if (!Data.Mst.IsVirtualGrinding && STEP_ACTION1 <= _step && _step < STEP_FINAL)
            {
                if (IoUnitManager.Get(EIoUnitID.SPINDLE1_WATER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_SPINDLE_WATER_ERROR;
                    _errTxt = "A problem has occurred with the spindle water flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_SPINDLE_FLOW)} l/min");
                }
                if (IoUnitManager.Get(EIoUnitID.GRINDING1_WATER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_SPINDLE_WATER_ERROR;
                    _errTxt = "A problem has occurred with the grinding water flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_GRINDING_FLOW)} l/min");
                }
                if (IoUnitManager.Get(EIoUnitID.WHEEL1_CLEANER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_WHEEL_CLEANER_ERROR;
                    _errTxt = "A problem has occurred with the wheel cleaner flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_WHEEL_CLEANER_FLOW)} l/min");
                }

                if (!IoUnitManager.Get(EIoUnitID.TABLE1_VACCUM).Check(true) )
                    //|| !IoUnitManager.Get(EIoUnitID.TABLE_VACCUM2).Check(true))
                {
                    _err = EErr.STAGE1_TABLE_VACUUM_ERROR;
                    _errTxt = "A problem has occurred with the table vacuum during grinding.";
                    _Log($"Vacuum 1 : {Io.GetAnalog(EIo.AI_TABLE_VACUUM1)} MPa  Vacuum 2 : {Io.GetAnalog(EIo.AI_TABLE_VACUUM2)} MPa");
                }

                if (_err != EErr.NONE)
                {
                    _step = STEP_FINAL;
                }
            }

            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START: // [공통] 시작
                    {
                        _Log($"===== PAD GRIND START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _errTxt = "";
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 테이블 시작위치 이동
                    {
                        _MoveF(_axTbl, PosSystem.Grinds[_number].Tbl_GrdS);
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Wait);
                        _step++;
                        break;
                    }

                case STEP_READY + 3:    // [준비] 테이블 시작위치 이동 확인
                    {
                        if (_IsReach(_axTbl) &&
                            _IsReach(_axPrb))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:    // [준비] 워터 온
                    {
                        // 가상모드면 워터 끄고 진행
                        bool result = _Func_SplWaterOn(!Data.Mst.IsVirtualGrinding);
                        result &= _Func_GrdWaterOn(!Data.Mst.IsVirtualGrinding);
                        result &= _Func_WCleanerOn(!Data.Mst.IsVirtualGrinding);
                        result &= _Func_LaserPurgeAllOn(!Data.Mst.IsVirtualGrinding);
                        result &= _Func_LaserAirAllOn(!Data.Mst.IsVirtualGrinding);
                        if (result)
                            _step++;
                        break;
                    }

                case STEP_READY + 5:    // [그라인딩 준비] 시작위치 계산
                    {
                        _data.SplCurrPeak = 0;
                        _data.SplLoadPeak = 0;
                        _data.SparkIndex = 0;
                        _data.Para.StartPos = PosSystem.Grinds[_number].Tbl_GrdS;
                        _data.Para.EndPos = PosSystem.Grinds[_number].Tbl_GrdE;
                        
                        if (_isContact)
                        {
                            // 첫번째 일때는 시작높이를 계산
                            // 두번째부터는 직전 시작 높이 사용
                            if (_data.PadGrindCount == 1)
                            {
                                _padStartPos = _Calc_StartPos(EGrdType.GRINDING);
                            }
                            else
                            {
                                _padStartPos = _padContactPos;
                            }
                            _Log($"Spindle load contact start.  Start position:{_padStartPos}mm");
                            _parm = _data.Recipe.Parm[0].Clone();   // 에어컷 파라 복사
                            _parm.StartPos = PosSystem.Grinds[_number].Tbl_GrdS;
                            _parm.EndPos = PosSystem.Grinds[_number].Tbl_GrdE;
                            _data.CycleTotalCount = (int)SwMath.Div(_parm.Depth, _parm.Cycle);
                            _Log($"Air-cut total count:{_data.CycleTotalCount}");
                            _step = STEP_ACTION1;
                        }
                        else
                        {
                            _padStartPos = _Calc_StartPos(EGrdType.GRINDING);
                            _padContactPos = _padStartPos;
                            _Log($"Wheel strip contact position:{_padContactPos}mm(Calc)");
                            _step = STEP_ACTION2;
                        }
                        break;
                    }

                case STEP_ACTION1:    // [시작위치 검출] 스핀들 시작위치 이동
                    {
                        // 계산된 시작높이에서 Air-cut 두께만큼 빼줌
                        // 두번째부터는 직전 시작높이
                        _padStartPos = SwMath.Sub(_padStartPos, _parm.Depth);
                        _MoveF(_axSpl, _padStartPos);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:    // [시작위치 검출] 스핀들 시작위치 이동 확인
                    {
                        if (_IsReach(_axSpl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [시작위치 검출] 파라메터 셋팅
                    {
                        _padContactPos = 0;
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 3:    // [시작위치 검출] 부하량 위치 검색
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Contact(out _err, _parm, ref _padContactPos);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            // 에러 발생시 종료 루틴으로
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_ACTION1 + 4:    // [시작위치 검출] 마무리
                    {
                        _Log($"Wheel strip contact position:{_padContactPos}mm(Current contact)");
                        _step = STEP_ACTION2;
                        break;
                    }

                case STEP_ACTION2:    // [그라인딩 준비] 준비
                    {
                        _Log("Final position calculate.");
                        double loss = (_data.Recipe.IsWhlLoss) ? _data.WheelLoss : 0;
                        _Log($">> Wheel loss:{loss}mm");

                        // 대표 두께 산출
                        TMesureResult result;
                        if (_data.PadGrindCount == 1)
                        {
                            result = _data.Recipe.IsProbe ? _data.PrbResult[_meaKey] : _data.LsrResult[_meaKey];
                            _Log($">> Standard :{(_data.Recipe.IsProbe ? "Probe" : "Laser")}");
                            _data.StdThicknessPre = result.Max;
                        }
                        else
                        {
                            // 스탭 측정시 레이저 측정후 찍은 데이터만 사용
                            result = new TMesureResult();
                            result.Max = _data.LsrRaw[_meaKey][0].Results[1].Max;
                            result.Min = _data.LsrRaw[_meaKey][0].Results[1].Min;
                            for (int i = 1; i< Globals.LASER_HEAD_COUNT; i++)
                            {
                                if (_data.LsrRaw[_meaKey][i].Results[1].Max > result.Max)
                                { result.Max = _data.LsrRaw[_meaKey][i].Results[1].Max; }
                                if (_data.LsrRaw[_meaKey][i].Results[1].Min < result.Min)
                                { result.Min = _data.LsrRaw[_meaKey][i].Results[1].Min; }
                            }
                            _data.StdThicknessPre = _data.StdThickness;
                        }
                        
                        double val = result.Max;
                        _data.StdThickness = val;
                        _Log($">> Thickness Pre:{_data.StdThicknessPre}mm");
                        _Log($">> Thickness Current:{_data.StdThickness}mm");

                        // 타겟 기준에 따른 타겟 조정
                        double offset = 0;
                        if (_data.PadGrindCount == 1 || _isContact)
                        {                            
                            switch (_data.Para.TargetType)
                            {
                                // 타겟계산 방식에 따라 내려갈 양이 더 추가됨
                                // 기본값은 Max값을 기준으로 하며, Avg/Min에 따라 내려갈 양이 늘어남
                                case Files.EPadTarget.AVG:
                                    offset = SwMath.Sub(result.Max, result.Avg);
                                    break;
                                case Files.EPadTarget.MIN:
                                    offset = SwMath.Sub(result.Max, result.Min);
                                    break;
                            }
                            
                            _data.Para.Cycle = SwMath.Add(_data.Para.Depth, offset);
                            _padFinalPos = SwMath.Add(_padContactPos, _data.Para.Cycle);
                            _padFinalPos = SwMath.Add(_padFinalPos, loss);
                            _Log($">> Target type:{_data.Para.TargetType}");
                        }
                        else
                        {
                            offset = SwMath.Sub(_data.StdThicknessPre, _data.StdThickness);
                            _data.StripLoss = offset;
                            _padFinalPos = SwMath.Add(_padFinalPos, offset);
                            _padFinalPos = SwMath.Add(_padFinalPos, loss);

                        }

                        _Log($">> Offset:{offset}mm");
                        _Log($">> Final position:{_padFinalPos}mm");

                        // 진행 방향에 따른 진행 방향 설정
                        if (_data.Para.Direction == Files.EDirection.BACKWARD)
                        {
                            _data.Para.StartPos = PosSystem.Grinds[_number].Tbl_GrdE;
                            _data.Para.EndPos = PosSystem.Grinds[_number].Tbl_GrdS;
                            _step++;
                        }
                        else
                        {
                            _step = STEP_ACTION3;
                        }
                        _Log($">> Direction:{_data.Para.Direction}");
                        break;
                    }

                case STEP_ACTION2 + 1:    // [그라인딩 준비] 스핀들 회피위치 이동
                    {
                        _pos[_axSpl] = SwMath.Sub(_padContactPos, 3);
                        _MoveF(_axSpl, _pos[_axSpl]);
                        _step++;
                        break;
                    }

                case STEP_ACTION2 + 2:    // [그라인딩 준비] 스핀들 회피위치 이동 확인
                    {
                        if (_IsReach(_axSpl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION2 + 3:    // [그라인딩 준비] 테이블 시작위치 이동
                    {
                        _MoveF(_axTbl, _data.Para.StartPos);
                        _step++;
                        break;
                    }

                case STEP_ACTION2 + 4:    // [그라인딩 준비] 테이블 시작위치 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step = STEP_ACTION3; }
                        break;
                    }

                case STEP_ACTION3:    // [그라인딩] 스핀들 런
                    {
                        _SplRun(_data.Para.Spindle);
                        _step++;
                        break;
                    }

                case STEP_ACTION3 + 1:    // [그라인딩] 스핀들 런 확인
                    {
                        if (_IsSplReach(_data.Para.Spindle))
                        {
                            _Log($"Spindle stabilization time:{SPL_DELAY}ms");
                            _timerSpl.Restart(SPL_DELAY);
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION3 + 2:    // [그라인딩] 스핀들 안정화
                    {
                        if (_timerSpl.Check())
                        {
                            _Log("Spindle stabilization complete.");
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION3 + 3:    // [그라인딩] 스핀들 타겟위치 이동
                    {
                        _MoveF(_axSpl, _padFinalPos);
                        _step++;
                        break;
                    }

                case STEP_ACTION3 + 4:    // [그라인딩] 스핀들 타겟위치 이동 확인
                    {
                        if (_IsReach(_axSpl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION3 + 5:    // [그라인딩] 테이블 종료위치 이동
                    {
                        _data.IsSplLog = true;
                        _MoveV(_axTbl, _data.Para.EndPos, _data.Para.Table);
                        _step++;
                        break;
                    }

                case STEP_ACTION3 + 6:    // [그라인딩] 테이블 종료위치 이동 확인
                    {
                        if (_spl.GetCurrent() > _data.SplCurrPeak) _data.SplCurrPeak = _spl.GetCurrent();
                        if (_spl.GetLoad() > _data.SplLoadPeak) _data.SplLoadPeak = _spl.GetLoad();

                        if (_IsReach(_axTbl))
                        {
                            if (_data.Para.Direction == Files.EDirection.BOTH)
                            { _step++; }
                            else
                            { _step = STEP_ACTION4; }
                        }
                        break;
                    }

                case STEP_ACTION3 + 7:    // [그라인딩] 테이블 시작위치 이동
                    {
                        _MoveF(_axTbl, _data.Para.StartPos);
                        _step++;
                        break;
                    }

                case STEP_ACTION3 + 8:    // [그라인딩] 테이블 시작위치 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        {
                            _step = STEP_ACTION4;
                        }
                        break;
                    }

                case STEP_ACTION4:    // [스파크] 준비
                    {
                        if (_data.SparkIndex < _data.Para.Spark)
                        {
                            _Log($"Spark.  Count:{_data.SparkIndex}/{_data.Para.Spark}");
                            _step++;
                        }
                        else
                        {
                            _Log($"Spark finish.  Count:{_data.SparkIndex}/{_data.Para.Spark}");
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_ACTION4 + 1:    // [스파크] 테이블 이동방향 선정
                    {
                        _isForward = _axes[_axTbl].GetEncRange(_data.Para.StartPos, 0.1);
                        _step++;
                        break;
                    }

                case STEP_ACTION4 + 2:    // [스파크] 테이블 왕복이동
                    {
                        double pos = _isForward ? _data.Para.EndPos
                                                : _data.Para.StartPos;
                        _MoveV(_axTbl, pos, _data.Para.Table);
                        _step++;
                        break;
                    }

                case STEP_ACTION4 + 3:    // [스파크] 테이블 왕복이동 확인
                    {
                        if (_IsReach(_axTbl))
                        {
                            _data.SparkIndex++;
                            _step = STEP_ACTION4;
                        }
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _data.IsSplLog = false;
                        _data.PadGrindCount++;
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
                    {
                        if (_err != EErr.NONE)
                        {
                            _Error(_err, _errTxt);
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

        public void Cycle_Dressing(bool isTable)
        {
            // 동작중 실시간 체크
            if (STEP_ACTION1 <= _step && _step < STEP_FINAL)
            {
                if (IoUnitManager.Get(EIoUnitID.SPINDLE1_WATER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_SPINDLE_WATER_ERROR;
                    _errTxt = "A problem has occurred with the spindle water flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_SPINDLE_FLOW)} l/min");
                }
                if (IoUnitManager.Get(EIoUnitID.GRINDING1_WATER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_SPINDLE_WATER_ERROR;
                    _errTxt = "A problem has occurred with the grinding water flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_GRINDING_FLOW)} l/min");
                }
                if (IoUnitManager.Get(EIoUnitID.WHEEL1_CLEANER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_WHEEL_CLEANER_ERROR;
                    _errTxt = "A problem has occurred with the wheel cleaner flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_WHEEL_CLEANER_FLOW)} l/min");
                }

                if (_err != EErr.NONE)
                {
                    _step = STEP_FINAL;
                }
            }

            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log($"===== {(isTable ? "TABLE" : "")} DRESSING START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _errTxt = "";
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 테이블 시작위치 이동
                    {
                        double pos = isTable ? PosSystem.Grinds[_number].Tbl_DrsWhlS : PosSystem.Grinds[_number].Tbl_DrsPadS;
                        _MoveF(_axTbl, pos);
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Wait);
                        _step++;
                        break;
                    }

                case STEP_READY + 3:    // [준비] 테이블 시작위치 이동 확인
                    {
                        if (_IsReach(_axTbl) &&
                            _IsReach(_axPrb))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:    // [준비] 드레싱 파라메터 획득
                    {
                        if (isTable)
                        {
                            _parmArr = Data.Table[_number].Wheel.ParmInit;
                        }
                        else
                        {
                            _parmArr = _data.IsInitDrs ? _data.Pad.ParmInit : _data.Pad.ParmPrd;
                        }

                        foreach (var p in _parmArr)
                        { p.Index = 0; }

                        _step++;
                        break;
                    }

                case STEP_READY + 5:    // [준비] Z축, 드레셔 Z축 시작위치 이동
                    {
                        double air = _parmArr[0].Depth;
                        double pos = _Calc_StartPos(EGrdType.DRESSING, isTable);
                        pos = SwMath.Sub(pos, air); // 최종 위치에서 에어컷 두께만큼 뺌

                        _Log($"Air cut depth:{air}mm");
                        _Log($"Start position:{pos}mm");
                        _MoveF(_axSpl, pos);
                        _MoveF(_axDZ, isTable ? PosBase.Grinds[_number].DrsZ_Wait : PosBase.Grinds[_number].DrsZ_Up);
                        _step++;
                        break;
                    }

                case STEP_READY + 6:    // [준비] Z축, 드레셔 Z축 시작위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axDZ))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 7:    // [준비] 워터 온
                    {
                        bool result = _Func_SplWaterOn(true);
                        result &= _Func_GrdWaterOn(true);
                        result &= _Func_WCleanerOn(true);
                        if (result)
                            _step++;
                        break;
                    }

                case STEP_READY + 8:    // [준비] 스탭 반복 준비
                    {
                        _data.CurrentStep = 0;
                        _data.SplCurrPeak = 0;
                        _data.SplLoadPeak = 0;
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_LOOP:    // [동작] 카운트 계산
                    {
                        if (_data.CurrentStep >= Globals.DRESSING_PARA_COUNT)
                        {
                            _Log("Dressing all steps have been completed.");
                            _data.IsInitDrs = false;
                            _step = STEP_ACTION1;
                        }
                        else
                        {
                            _parm = _parmArr[_data.CurrentStep];
                            _parm.Index = 0;

                            if (!_parm.Use)
                            {
                                _parm.Count = 0;

                                // 사용안하는 스탭일때는 스킵
                                _Log($"{_data.CurrentStep} Step not used.");
                                _data.CurrentStep++;
                            }
                            else
                            {
                                _parm.StartPos = isTable ? PosSystem.Grinds[_number].Tbl_DrsWhlS : PosSystem.Grinds[_number].Tbl_DrsPadS;  // 드레싱 시작 위치 등록
                                _parm.EndPos = isTable ? PosSystem.Grinds[_number].Tbl_DrsWhlE : PosSystem.Grinds[_number].Tbl_DrsPadE;    // 드레싱 종료 위치 등록
                                _parm.Count = (int)SwMath.Div(_parm.Depth, _parm.Cycle);// 드레싱 카운트 등록

                                _Log($"{_data.CurrentStep} Step start.");
                                _Log($">> Depth:{_parm.Depth}mm");
                                _Log($">> Cycle:{_parm.Cycle}mm");
                                _Log($">> Table:{_parm.Table}mm/s");
                                _Log($">> Spindle:{_parm.Spindle}rpm");
                                _Log($">> Table Start:{_parm.StartPos}mm");
                                _Log($">> Table End:{_parm.EndPos}mm");
                                _Log($">> Count:{_parm.Count}");
                                _stepSub = STEP_START;
                                _step++;
                            }
                        }
                        break;
                    }

                case STEP_LOOP + 1:    // [동작] 드레싱
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Grind(out _err, _parm);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            // 에러 발생시 종료 루틴으로
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_LOOP + 2:    // [동작] 드레싱 스탭 완료
                    {
                        _data.CurrentStep++;
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_ACTION1:    // [종료] 휠 크리닝
                    {
                        int time = Option.Grinds[_number].WheelCleanTime * 1000;
                        if (time == 0)
                        {
                            _Log($"Wheel cleaning skip.");
                            _step = STEP_FINAL;
                        }
                        else
                        {
                            _Log($"Wheel cleaning start.  Time:{time}ms");
                            _tmrStepDelay.Start(time);
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 1:   // [종료] 휠 크리닝 완료 확인
                    {
                        if (_tmrStepDelay.Check())
                        {
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
                    {
                        if (_err != EErr.NONE)
                        {
                            _Error(_err, _errTxt);
                            break;
                        }
                        else
                        { _step = STEP_FINISH; }
                        break;
                    }

                case STEP_FINISH:   // [공통] 마무리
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

        public void Cycle_GrindingTable()
        {
            // 동작중 실시간 체크
            if (STEP_ACTION1 <= _step && _step < STEP_FINAL)
            {
                if (IoUnitManager.Get(EIoUnitID.SPINDLE1_WATER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_SPINDLE_WATER_ERROR;
                    _errTxt = "A problem has occurred with the spindle water flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_SPINDLE_FLOW)} l/min");
                }
                if (IoUnitManager.Get(EIoUnitID.GRINDING1_WATER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_SPINDLE_WATER_ERROR;
                    _errTxt = "A problem has occurred with the grinding water flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_GRINDING_FLOW)} l/min");
                }
                if (IoUnitManager.Get(EIoUnitID.WHEEL1_CLEANER).Check(true, 5000) == EIoUnitStatus.ERROR)
                {
                    _err = EErr.STAGE1_WHEEL_CLEANER_ERROR;
                    _errTxt = "A problem has occurred with the wheel cleaner flow during grinding.";
                    _Log($"Spindel flow : {Io.GetAnalog(EIo.AI_WHEEL_CLEANER_FLOW)} l/min");
                }

                if (_err != EErr.NONE)
                {
                    _step = STEP_FINAL;
                }
            }

            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log("===== TABLE GRINDING START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _errTxt = "";
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 테이블 시작위치 이동
                    {
                        _MoveF(_axTbl, PosBase.Grinds[_number].Tbl_TblGrdStart);
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Wait);
                        _step++;
                        break;
                    }

                case STEP_READY + 3:    // [준비] 테이블 시작위치 이동 확인
                    {
                        if (_IsReach(_axTbl) &&
                            _IsReach(_axPrb))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:    // [준비] 파라메터 준비
                    {
                        _parmArr = Data.Table[_number].GrdParm;
                        foreach (var p in _parmArr)
                        { p.Index = 0; }
                        _step++;
                        break;
                    }

                case STEP_READY + 5:    // [준비] Z축 시작위치 이동
                    {
                        double contact = Data.Table[_number].Wheel.TipPosList.Min();  // 휠 툴세터 컨텍 위치
                        double pos = _Calc_StartPos(EGrdType.TABLEGRD);
                        pos = SwMath.Sub(pos, _parmArr[0].Depth); // 최종 위치에서 에어컷 두께만큼 뺌
                        pos = SwMath.Add(pos, Data.Table[_number].Offset);

                        _Log($"Air cut depth:{ _parmArr[0].Depth}mm");
                        _Log($"Pad contact tool setter position:{contact}mm");
                        _Log($"Start position:{pos}mm");

                        _MoveF(_axSpl, pos);
                        _step++;
                        break;
                    }

                case STEP_READY + 6:    // [준비] Z축 시작위치 이동 확인
                    {
                        if (_IsReach(_axSpl))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 7:    // [준비] 워터 온
                    {
                        if (_Func_SplWaterOn(true) &&
                            _Func_GrdWaterOn(true) &&
                            _Func_WCleanerOn(true) &&
                            _Func_TableWaterOn(true))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 8:    // [준비] 스탭 반복 준비
                    {
                        _data.CurrentStep = 0;
                        _data.SplCurrPeak = 0;
                        _data.SplLoadPeak = 0;
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_LOOP:    // [동작] 카운트 계산
                    {
                        if (_data.CurrentStep >= Globals.TGRINDING_PARA_COUNT)
                        {
                            _Log("Table grinding all steps have been completed.");
                            _step = STEP_FINAL;
                        }
                        else
                        {
                            _parm = _parmArr[_data.CurrentStep];
                            _parm.Index = 0;

                            if (!_parm.Use)
                            {
                                _parm.Count = 0;
                                // 사용안하는 스탭일때는 스킵
                                _Log($"{_data.CurrentStep} Step not used.");
                                _data.CurrentStep++;
                            }
                            else
                            {
                                _parm.StartPos = PosBase.Grinds[_number].Tbl_TblGrdStart;  // 테이블 시작 위치 등록
                                _parm.EndPos = PosBase.Grinds[_number].Tbl_TblGrdEnd;    // 테이블 종료 위치 등록
                                _parm.Count = (int)SwMath.Div(_parm.Depth, _parm.Cycle);// 테이블 카운트 등록

                                _Log($"{_data.CurrentStep} Step start.");
                                _Log($">> Depth:{_parm.Depth}mm");
                                _Log($">> Cycle:{_parm.Cycle}mm");
                                _Log($">> Table:{_parm.Table}mm/s");
                                _Log($">> Spindle:{_parm.Spindle}rpm");
                                _Log($">> Table Start:{_parm.StartPos}mm");
                                _Log($">> Table End:{_parm.EndPos}mm");
                                _Log($">> Count:{_parm.Count}");
                                _stepSub = STEP_START;
                                _step++;
                            }
                        }
                        break;
                    }

                case STEP_LOOP + 1:    // [동작] 테이블 그라인딩
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Grind(out _err, _parm);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            // 에러 발생시 종료 루틴으로
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_LOOP + 2:    // [동작] 테이블 그라인딩 스탭 완료
                    {
                        _data.CurrentStep++;
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
                    {
                        if (_err != EErr.NONE)
                        {
                            _Error(_err, _errTxt);
                            break;
                        }
                        else
                        { _step = STEP_FINISH; }
                        break;
                    }

                case STEP_FINISH:   // [공통] 마무리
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

        public void Cycle_MeasureProbe(string key)
        {
            // 동작중 실시간 체크
            if (!IoUnitManager.Get(_TABLE_VACCUM).Check(true))
            {
                _Log($"Vacuum 1 : {Io.GetAnalog(EIo.AI_TABLE_VACUUM1)} MPa  Vacuum 2 : {Io.GetAnalog(EIo.AI_TABLE_VACUUM2)} MPa");
                _Error(EErr.STAGE1_TABLE_VACUUM_ERROR, "A problem has occurred with the table vacuum during grinding.");
            }

            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log($"===== {key} MEASURE STRIP START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _data.PrbTactTime = "-";
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 장치 점검
                    {
                        if (!_prb.IsOpen)
                        {
                            _Error(EErr.STAGE1_PROBE_ERROR, "The probe device is not ready.");
                        }
                        else
                        {
                            _Log("The probe device is ready.");
                            _step++;
                        }
                        break;
                    }

                case STEP_START + 3:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 측정 포인트 복사
                    {
                        // Before 측정시 최초이므로 기존 나머지 데이터 모두 삭제
                        if (key == BEFORE)
                        {
                            _data.InitPrbData();
                        }

                        // 측정 포인트 복사
                        _tempPoints = new SortedDictionary<double, List<SwComponent.MeaPoint>>();
                        if (key == AFTER)
                        {
                            _tempPoints = _data.Recipe.AfPoints;
                        }
                        else if (key == BEFORE)
                        {
                            _tempPoints = _data.Recipe.BfPoints;
                        }
                        else
                        {
                            _tempPoints = _data.Recipe.StepPoints;
                            // 만약 스탭 포인트가 없다면 Before 포인트로 대체
                            if (_tempPoints == null || _tempPoints.Count == 0)
                            { _tempPoints = _data.Recipe.BfPoints; }
                        }

                        _data.InitPrbData(key);
                        _meaColIndex = 0;
                        _meaRowIndex = 0;

                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_LOOP:    // [측정] 측정 포인트 존재 유무 판단
                    {
                        if (_meaColIndex >= _tempPoints.Keys.Count)
                        {
                            // 측정 종료
                            _Log("Measure result");
                            _Log($">> Min:{_data.PrbResult[key].Min}mm");
                            _Log($">> Max:{_data.PrbResult[key].Max}mm");
                            _Log($">> Avg:{_data.PrbResult[key].Avg}mm");

                            if (key == BEFORE)
                            {
                                _data.Recipe.CalcStepPoints();
                                _Log(">> Calculate step points.");
                            }

                            // 파일저장
                            string id = key == MENUAL ? $"manual{DateTime.Now:HHmmss}" : _data.StripID;
                            _data.SaveProbeCSV(id, _meaKey, _tempPoints);

                            _step = STEP_FINAL;
                        }
                        else
                        {
                            var temp = _tempPoints.ElementAt(_meaColIndex);
                            int count = temp.Value.Count;
                            if (count <= 0)
                            {
                                _meaColIndex++;
                            }
                            else
                            {
                                _meaTblRefPos = SwMath.Add(PosBase.Grinds[0].Prb_Ts2Prb, temp.Key);
                                _meaList = temp.Value;
                                _meaRowIndex = 0;

                                _Log($"Index {_meaColIndex}/{_tempPoints.Keys.Count} measure start.");
                                _Log($"Point Count:{_meaList.Count}");
                                _Log($"Reference probe position:{_meaTblRefPos}mm");
                                _step = STEP_ACTION1;
                            }
                        }
                        break;
                    }

                case STEP_ACTION1:    // [측정 - 테이블] 테이블 레퍼런스 이동
                    {
                        double pos = PosSystem.GetTblPos_TblInsp(_number);
                        _MoveF(_axPrb, _meaTblRefPos);
                        _MoveF(_axTbl, pos);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:    // [측정 - 테이블] 테이블, 프로브축 이동 확인
                    {
                        if (_IsReach(_axPrb) &&
                            _IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [측정 - 테이블] 프로브 측정 시퀀스 수행 (테이블 레퍼런스)
                    {
                        EErr err = EErr.NONE;
                        EDone done = Sub_Probe(out err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _Error(err, "Probe read timeout.");
                            break;
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:    // [측정 - 테이블] 테이블 레퍼런스 저장
                    {
                        _data.SetPrbRef(key, _meaTblRefPos, _prbValue);
                        _Log($"{_meaColIndex} Column table reference:{_prbValue}mm");
                        _step = STEP_ACTION2;
                        break;
                    }

                case STEP_ACTION2:    // [측정 - 자재] 테이블 이동
                    {
                        double pos = SwMath.Add(PosBase.GetPos_Tbl2Prb(_number), _tempPoints.ElementAt(_meaColIndex).Value[_meaRowIndex].Offset.X);
                        _MoveF(_axTbl, pos);
                        _step++;
                        break;
                    }

                case STEP_ACTION2 + 1:    // [측정 - 자재] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION2 + 2:    // [측정 - 자재] 프로브 측정 시퀀스 수행 (자재)
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_ACTION2 + 3:    // [측정 - 자재] 자재 측정 저장
                    {
                        string id = _tempPoints.ElementAt(_meaColIndex).Value[_meaRowIndex].ID;
                        _data.SetPrbVal(key, _meaTblRefPos, _pos[_axTbl], id, _prbValue);
                        _Log($"{_meaRowIndex} Row probe value:{_prbValue}mm");
                        _Log($"{_meaRowIndex} Row thickness:{_data.GetPrbThickness(key, id)}mm");

                        _meaRowIndex++;
                        if (_meaRowIndex >= _tempPoints.ElementAt(_meaColIndex).Value.Count)
                        {
                            _meaColIndex++;
                            _step = STEP_LOOP;
                        }
                        else
                        {
                            _step = STEP_ACTION2;
                        }
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

                case STEP_FINISH:   // [공통] 마무리
                    {
                        _timer.Stop();
                        _done = EDone.Finish;
                        _data.PrbTactTime = _Get_TactTime();
                        _Log($"Tact time : {_data.PrbTactTime}");
                        _Log("===== FINISH =====");
                        _step = 0;
                        break;
                    }
            }
        }

        public void Cycle_MeasureProbeRepeat()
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
                        _Log($"===== MEASURE PROBE REPEAT START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 장치 점검
                    {
                        if (!_prb.IsOpen)
                        {
                            _Error(EErr.STAGE1_PROBE_ERROR, "The probe device is not ready.");
                        }
                        else
                        {
                            _Log("The probe device is ready.");
                            _step++;
                        }
                        break;
                    }

                case STEP_START + 3:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 프로브축 센터, 테이블축 레퍼런스 이동
                    {
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Ts2Prb);
                        _MoveF(_axTbl, PosSystem.GetTblPos_TblInsp(_number, EMeasureTbl.CENTER_TOP));
                        _step++;
                        break;
                    }

                case STEP_READY + 3:    // [준비] 프로브축 센터, 테이블축 레퍼런스 이동 확인
                    {
                        if (_IsReach(_axPrb) &&
                            _IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:    // [준비] 데이터 초기화
                    {
                        _index = 0;
                        _count = 10;
                        Probe.Repeats[_number].Ref = new double[_count];
                        Probe.Repeats[_number].Center = new double[_count];
                        Probe.Repeats[_number].Thickness = new double[_count];

                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_LOOP:    // [측정] 측정 포인트 존재 유무 판단
                    {
                        if (_index >= _count)
                        {
                            // 측정 종료
                            _Log("Loop finish.");
                            Probe.Repeats[_number].Time = DateTime.Now;
                            Probe.Save_Repeat();
                            _step = STEP_FINAL;
                        }
                        else
                        {
                            _Log($"Index {_index:D2}/{_count:D2} measure start.");
                            _step = STEP_ACTION1;
                        }
                        break;
                    }

                case STEP_ACTION1:    // [측정 - 테이블] 테이블 레퍼런스 이동
                    {
                        double vel = Option.Measures[0].PrbRepeatSpeed;
                        double pos = PosSystem.GetTblPos_TblInsp(_number);
                        _MoveV(_axTbl, pos, vel);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:    // [측정 - 테이블] 테이블, 프로브축 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [측정 - 테이블] 프로브 측정 시퀀스 수행 (테이블 레퍼런스)
                    {
                        EErr err = EErr.NONE;
                        EDone done = Sub_Probe(out err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _Error(err, "Probe read timeout.");
                            break;
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:    // [측정 - 테이블] 테이블 레퍼런스 저장
                    {
                        Probe.Repeats[_number].Ref[_index] = _prbValue;
                        _Log($"{_index:D2} Table reference:{_prbValue}mm");
                        _step = STEP_ACTION2;
                        break;
                    }

                case STEP_ACTION2:    // [측정 - 블럭] 테이블 이동
                    {
                        double vel = Option.Measures[0].PrbRepeatSpeed;
                        double pos = PosBase.GetPos_Tbl2Prb(_number);
                        _MoveV(_axTbl, pos, vel);
                        _step++;
                        break;
                    }

                case STEP_ACTION2 + 1:    // [측정 - 블럭] 테이블 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION2 + 2:    // [측정 - 블럭] 프로브 측정 시퀀스 수행 (자재)
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_ACTION2 + 3:    // [측정 - 블럭] 블럭 측정 저장
                    {
                        Probe.Repeats[_number].Center[_index] = _prbValue;
                        Probe.Repeats[_number].Thickness[_index] = SwMath.Sub(_prbValue, Probe.Repeats[_number].Ref[_index]);
                        _Log($"{_index:D2} Center:{_prbValue}mm");
                        _Log($"{_index:D2} Thickness:{Probe.Repeats[_number].Thickness[_index]}mm");

                        _index++;
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

                case STEP_FINISH:   // [공통] 마무리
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

        public void Cycle_MeasureWheel(bool isTable)
        {
            // 상시체크
            if (Check_TSetterOverloadDetect())
            {
                _Error(EErr.STAGE1_TOOLSETTER_OVERLOAD);
                return;
            }

            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log($"===== {(isTable ? "TABLE WHEEL" : "WHEEL")} MEASURE START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 테이블축 측정위치로 이동
                    {
                        _MoveF(_axTbl, PosSystem.GetTblPos_WhlInsp(_number));
                        _step++;
                        break;
                    }

                case STEP_READY + 3:    // [준비] 테이블축 대기위치 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:    // [측정 준비] 데이터 초기화
                    {
                        _whlCount = 0;
                        if (isTable)
                        { Data.Table[_number].Wheel.Initial(); }
                        else
                        { _data.Wheel.Initial(); }

                        _step = STEP_ACTION1;
                        break;
                    }

                case STEP_ACTION1:    // [측정] 카운트 체크
                    {
                        int count = Option.Measures[_number].WheelMeasureCount;
                        _whlIndex = 0;
                        if (_whlCount >= count)
                        {
                            if (isTable)
                            {
                                Data.Table[_number].Save();
                                _Log($"Table wheel thickness:{Data.Table[_number].Wheel.TipThk}mm");
                            }
                            else
                            {
                                _data.Wheel.Save();
                                _Log($"Wheel thickness:{_data.Wheel.TipThk}mm");
                            }
                            _Log($"Wheel measure count full.  Count:{count}");
                            _step = STEP_FINAL;
                        }
                        else
                        {
                            _Log($"Wheel measrue start.  Count:{_whlCount}/{count}");
                            _step = (_whlCount == 0) ? STEP_LOOP : _step + 1;
                        }
                        break;
                    }

                case STEP_ACTION1 + 1:    // [측정] 스핀들축 상승 10mm
                    {
                        _MoveFI(_axSpl, -10);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 2:    // [측정] 스핀들축 상승 10mm 확인
                    {
                        if (_IsReach(_axSpl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 3:    // [측정] 휠 턴
                    {
                        _SplRun(Option.Measures[_number].WheelMeasureRPM);
                        _tmrStepDelay.Start(Option.Measures[_number].WheelMeasureDelay);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 4:    // [측정] 휠 대기시간 감지
                    {
                        if (_tmrStepDelay.Check())
                        {
                            _SplStop();
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 5:    // [측정] 휠 정지 확인
                    {
                        if (_IsSplReach())
                        { _step = STEP_LOOP; }
                        break;
                    }

                case STEP_LOOP:    // [측정 루프] 하강
                    {
                        _MoveSI(_axSpl, _whlDown[_whlIndex]);
                        _step++;
                        break;
                    }

                case STEP_LOOP + 1:    // [측정 루프] 하강 확인
                    {
                        if (_IsReach(_axSpl))
                        {
                            if (Check_TSetterDetect())
                            {
                                _Log($"[{_whlDown[_whlIndex]}mm down] Tool setter detected.");
                                // 측정이 완료여부 확인
                                if (_whlIndex >= 2)
                                {
                                    // 포지션과 두께 등록
                                    double pos = _axes[_axSpl].GetEnc();
                                    double thickness = 0;
                                    if (isTable)
                                    {
                                        Data.Table[_number].Wheel.AddWhl(pos, PosBase.Grinds[_number].Spl_WhlBaseValue);
                                        thickness = Data.Table[_number].Wheel.TipThk;
                                    }
                                    else
                                    {
                                        _data.Wheel.AddWhl(pos, PosBase.Grinds[_number].Spl_WhlBaseValue);
                                        thickness = _data.Wheel.TipThk;
                                    }
                                    _Log($"Index:{_whlCount}  Position:{pos}mm  Thickness:{thickness}mm");
                                    _whlCount++;
                                    _step = STEP_ACTION1;
                                }
                                else
                                { _step++; }
                            }
                            else
                            { _step--; }
                        }
                        break;
                    }

                case STEP_LOOP + 2:    // [측정 루프] 상승
                    {
                        _MoveSI(_axSpl, -_whlUp[_whlIndex]);
                        _step++;
                        break;
                    }

                case STEP_LOOP + 3:    // [측정 루프] 상승 확인
                    {
                        if (_IsReach(_axSpl))
                        {
                            if (!Check_TSetterDetect())
                            {
                                _Log($"[{_whlUp[_whlIndex]}mm up] Tool setter not detected.");
                                // 카운트 증가
                                _whlIndex++;
                                _step = STEP_LOOP;
                            }
                            else
                            { _step--; }
                        }
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

        public void Cycle_MeasurePad()
        {
            // 상시체크
            if (Check_TSetterOverloadDetect())
            {
                _Error(EErr.STAGE1_TOOLSETTER_OVERLOAD);
                return;
            }

            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log($"===== PAD MEASURE START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [준비] 테이블축 측정위치로 이동
                    {
                        _MoveF(_axTbl, PosSystem.GetTblPos_WhlInsp(_number, true));
                        _step++;
                        break;
                    }

                case STEP_READY + 3:    // [준비] 테이블축 대기위치 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:    // [측정 준비] 데이터 초기화
                    {
                        _whlCount = 0;
                        if (_isPadRef)
                        { Data.TempPad[_number].Initial(); }
                        else
                        { _data.Pad.Initial(); }
                        _step = STEP_ACTION1;
                        break;
                    }

                case STEP_ACTION1:    // [측정] 카운트 체크
                    {
                        int count = Option.Measures[_number].WheelMeasureCount;
                        _whlIndex = 0;
                        if (_whlCount >= count)
                        {
                            if (_isPadRef)
                            {
                                Data.TempPad[_number].RefPosition = Data.TempPad[_number].TipPosList.Min();
                                _Log($"Pad reference position:{Data.TempPad[_number].RefPosition}mm");
                                Data.TempPad[_number].Save();
                            }
                            else
                            {
                                _data.Pad.Save();
                                _Log($"Pad thickness:{_data.Pad.TipThk}mm");
                            }
                            
                            _Log($"Pad measure count full.  Count:{count}");
                            _step = STEP_FINAL;
                        }
                        else
                        {
                            _Log($"Pad measrue start.  Count:{_whlCount}/{count}");
                            _step = (_whlCount == 0) ? STEP_LOOP : _step + 1;
                        }
                        break;
                    }

                case STEP_ACTION1 + 1:    // [측정] 스핀들축 상승 10mm
                    {
                        _MoveFI(_axSpl, -10);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 2:    // [측정] 스핀들축 상승 10mm 확인
                    {
                        if (_IsReach(_axSpl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 3:    // [측정] 휠 턴
                    {
                        _SplRun(Option.Measures[_number].WheelMeasureRPM);
                        _tmrStepDelay.Start(Option.Measures[_number].WheelMeasureDelay);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 4:    // [측정] 휠 대기시간 감지
                    {
                        if (_tmrStepDelay.Check())
                        {
                            _SplStop();
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 5:    // [측정] 휠 정지 확인
                    {
                        if (_IsSplReach())
                        { _step = STEP_LOOP; }
                        break;
                    }

                case STEP_LOOP:    // [측정 루프] 하강
                    {
                        _MoveSI(_axSpl, _whlDown[_whlIndex]);
                        _step++;
                        break;
                    }

                case STEP_LOOP + 1:    // [측정 루프] 하강 확인
                    {
                        if (_IsReach(_axSpl))
                        {
                            if (Check_TSetterDetect())
                            {
                                _Log($"[{_whlDown[_whlIndex]}mm down] Tool setter detected.");
                                // 측정이 완료여부 확인
                                if (_whlIndex >= 2)
                                {
                                    // 포지션과 두께 등록
                                    double pos = _axes[_axSpl].GetEnc();
                                    if (_isPadRef)
                                    {
                                        Data.TempPad[_number].TipPosList.Add(pos);
                                        _Log($"Index:{_whlCount}  Position:{pos}mm");
                                    }
                                    else
                                    {
                                        _data.Pad.AddPad(pos);
                                        _Log($"Index:{_whlCount}  Position:{pos}mm  Thickness:{_data.Pad.TipThk}mm");
                                    }
                                    _whlCount++;
                                    _step = STEP_ACTION1;
                                }
                                else
                                { _step++; }
                            }
                            else
                            { _step--; }
                        }
                        break;
                    }

                case STEP_LOOP + 2:    // [측정 루프] 상승
                    {
                        _MoveSI(_axSpl, -_whlUp[_whlIndex]);
                        _step++;
                        break;
                    }

                case STEP_LOOP + 3:    // [측정 루프] 상승 확인
                    {
                        if (_IsReach(_axSpl))
                        {
                            if (!Check_TSetterDetect())
                            {
                                _Log($"[{_whlUp[_whlIndex]}mm up] Tool setter not detected.");
                                // 카운트 증가
                                _whlIndex++;
                                _step = STEP_LOOP;
                            }
                            else
                            { _step--; }
                        }
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

        public void Cycle_MeasureDress(bool isTable)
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
                        _Log($"===== {(isTable ? "TABLE DRESSER" : "PAD DRESSER")} MEASURE START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 장치 점검
                    {
                        if (!_prb.IsOpen)
                        {
                            _Error(EErr.STAGE1_PROBE_ERROR, "The probe device is not ready.");
                        }
                        else
                        {
                            _Log("The probe device is ready.");
                            _step++;
                        }
                        break;
                    }

                case STEP_START + 3:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step = STEP_ACTION1; }
                        break;
                    }

                case STEP_ACTION1:    // [측정] 프로브축 센터 이동, 테이블축 측정위치 이동
                    {
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Ts2Prb);
                        _MoveF(_axTbl, PosSystem.GetTblPos_DrsInsp(_number));
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:    // [측정] 축 이동확인
                    {
                        if (_IsReach(_axPZ) &&
                            _IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [측정] 프로브 측정 시퀀스 수행
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:    // [측정] 측정값 반영
                    {
                        // 드레셔 프로브 측정 값
                        _Log($"Dresser contact value:{_prbValue}mm");

                        if (isTable)
                        {
                            Data.Table[_number].Wheel.AddWhlDrs(_prbValue, PosBase.Grinds[_number].Val_DrsBase2Prb, PosBase.Grinds[_number].Dim_DrsCover);
                            Data.Table[_number].Save();
                            _Log($"Thickness:{Data.Table[_number].Wheel.DrsThk}mm");
                            _Log($"Loss:{Data.Table[_number].Wheel.DrsThkLoss}mm");
                        }
                        else
                        {
                            _data.Pad.AddPadDrs(_prbValue);
                        }

                        // 드레셔와 툴세터의 높이 차이값
                        _data.GapTs2Drs = SwMath.Sub(_prbValue, PosBase.Grinds[_number].Val_Pin2Prb);
                        _Log($"Height difference between toolsetter and dresser:{_data.GapTs2Drs}mm");

                        _step = STEP_FINAL;
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

                case STEP_FINISH:   // [공통] 마무리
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

        public void Cycle_MeasureTable()
        {
            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START: // [공통] 타이머 시작
                    {
                        _Log("===== TABLE MEASURE START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 장치 점검
                    {
                        if (!_prb.IsOpen)
                        {
                            _Error(EErr.STAGE1_PROBE_ERROR, "The probe device is not ready.");
                        }
                        else
                        {
                            _Log("The probe device is ready.");
                            _step++;
                        }
                        break;
                    }

                case STEP_START + 3:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [측정 준비] 데이터 초기화
                    {
                        _meaTblIndex = EMeasureTbl.LEFT1_TOP;
                        _data.InitTblData();
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_LOOP:    // [반복] 완료 판단
                    {
                        if (_meaTblIndex == EMeasureTbl.END)
                        {
                            _Log($"Table measure TTV:{_data.GetTblTTV()}mm");
                            _step = STEP_FINAL;
                        }
                        else
                        { _step++; }
                        break;
                    }

                case STEP_LOOP + 1:    // [반복] 프로브축 센터 이동, 테이블축 측정위치 이동
                    {
                        double posPrb = PosSystem.GetPrbPos_TblInsp(_number, _meaTblIndex);
                        double posTbl = PosSystem.GetTblPos_TblInsp(_number, _meaTblIndex);
                        _MoveF(_axPrb, posPrb);
                        _MoveF(_axTbl, posTbl);
                        _step++;
                        break;
                    }

                case STEP_LOOP + 2:    // [반복] 축 이동확인
                    {
                        if (_IsReach(_axPrb) &&
                            _IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_LOOP + 3:    // [반복] 프로브 측정 시퀀스 수행
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_LOOP + 4:    // [반복] 측정값 반영
                    {
                        _data.SetTblData(_meaTblIndex, _prbValue);
                        _Log($"Probe measure table complete. Index:{_meaTblIndex} Value:{_prbValue}mm");
                        _meaTblIndex++;

                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

                case STEP_FINISH:   // [공통] 마무리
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

        public void Cycle_MeasureLaser(string key)
        {
            // 동작중 실시간 체크
            if ( !IoUnitManager.Get(_TABLE_VACCUM).Check(true) )
            {
                _err = EErr.STAGE1_TABLE_VACUUM_ERROR;
                _errTxt = "A problem has occurred with the table vacuum during grinding.";
                _Log($"Vacuum 1 : {Io.GetAnalog(EIo.AI_TABLE_VACUUM1)} MPa  Vacuum 2 : {Io.GetAnalog(EIo.AI_TABLE_VACUUM2)} MPa");
                _Error(EErr.STAGE1_TABLE_VACUUM_ERROR, "A problem has occurred with the table vacuum during grinding.");
            }

            if (_err != EErr.NONE)
            {
                _step = STEP_FINAL;
            }

            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START: // [공통] 타이머 시작
                    {
                        _Log($"===== LASER MEASURE ({key}) START =====");
                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(true);
                        result &= _Func_LaserPurgeAllOn(true);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step++;
                        break;
                    }

                case STEP_START + 3:    // [공통] 레이저 연결상태 확인
                    {
                        if (!_lsr.IsOpen)
                        {
                            _Error(EErr.STAGE1_LASER_ERROR, "Laser not open.");
                        }
                        else
                        { _step++; }
                        break;
                    }

                case STEP_START + 4:    // [공통] 레이저 스토리지 스탑
                    {
                        // 스토리지 스탑
                        Io.Set(_ioY_LaserStorage, false);
                        _step++;
                        break;
                    }

                case STEP_START + 5:    // [공통] 레이저 스토리지 클리어
                    {
                        // 스토리지 클리어
                        string ret = _lsr.Clear();
                        if (ret != SwTools.Define.SUCCESS)
                        {
                            _Error(EErr.STAGE1_LASER_ERROR, ret);
                        }
                        else
                        {
                            _step = STEP_READY;
                        }
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:    // [측정 준비] 데이터 초기화
                    {
                        // Before 측정시 최초이므로 기존 나머지 데이터 모두 삭제
                        if (key == BEFORE)
                        {
                            _data.InitLsrData();
                        }

                        _lsrStartPosition = PosSystem.GetTblPos_LsrStart(_number);
                        _lsrEndPosition = PosSystem.GetTblPos_LsrEnd(_number);
                        _lsrHeadIndex = 0;
                        _step++;
                        break;
                    }

                case STEP_READY + 3:    // [측정 준비] 에어 블로우 온
                    {
                        if (_Func_LaserAirAllOn(true))
                        { _step = STEP_ACTION1; }
                        break;
                    }

                case STEP_ACTION1:    // [측정] 테이블 측정시작 위치 이동
                    {
                        // 측정 시작 위치에서 옵셋 위치 만큼 이동후 시작, 측정시 등속구간으로 진행이 목적
                        double pos = SwMath.Sub(_lsrStartPosition, LASER_OFFSET);
                        _MoveF(_axTbl, pos);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:    // [측정] 축 이동확인
                    {
                        if (_IsReach(_axTbl))
                        { _step++; }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [측정] 레이저 이벤트 설정
                    {
                        Motion.Manager.NCG_Start(_number,
                                                 (int)_axTbl,
                                                 _lsrStartPosition,
                                                 _lsrEndPosition,
                                                 _io.IoMap[(int)_ioY_LaserStorage].Addr,
                                                 _io.IoMap[(int)_ioY_LaserStorage].Bit,
                                                 true);
                        _Log($"Event on.");
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 3:    // [측정] 테이블 측정종료 위치 이동
                    {
                        // 측정 종료 위치에서 옵셋 위치 만큼 이동후 종료, 측정시 등속구간으로 진행이 목적
                        double pos = SwMath.Add(_lsrEndPosition, LASER_OFFSET);
                        _MoveV(_axTbl, pos, Option.Measures[_number].TblSpeed);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 4:    // [측정] 축 이동확인
                    {
                        if (_IsReach(_axTbl))
                        {
                            Motion.Manager.NCG_End(_number);
                            _Log($"Event off.");
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 5:    // [측정] 스토리지 데이터 획득 시작
                    {
                        _lsr.GetStorageData();
                        _Log($"Storage start.");
                        _tmrStepDelay.Restart(TIMEOUT);
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 6:    // [측정] 스토리지 데이터 획득 완료 체크
                    {
                        if (!_lsr.IsStoraging)
                        {
                            _Log($"Storage finish.");
                            _step++;
                        }
                        else if (_tmrStepDelay.Check())
                        {
                            _Error(EErr.STAGE1_LASER_ERROR, "Get storage timeout.");
                        }
                        break;
                    }

                case STEP_ACTION1 + 7:    // [측정] 스토리지 데이터 획득
                    {
                        int cnt = _lsr.AsyncData.GetLength(1);
                        _data.InitLsrData(key, cnt);
                        for (int i = 0; i < cnt; i++)
                        {
                            for (int j = 0; j < Globals.LASER_HEAD_COUNT; j++)
                            {
                                bool isUse = _data.LsrRaw[key][j].IsUse;
                                // 사용하는 헤더의 값만 획득
                                _data.LsrRaw[key][j].Datas[i] = new TLaserPoint
                                {
                                    Index = i,
                                    Value = isUse ? _lsr.AsyncData[j, i].Value : 0,
                                    IsValid = isUse ? _lsr.AsyncData[j, i].IsValid : false,
                                };
                            }
                        }
                        _Log($"Get storage data complete.  Count:{cnt}");
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 8:    // [측정] 세그먼트 추출
                    {
                        _Calc_Segment(out _segment, _lsr.AsyncData.GetLength(1));
                        _Log($"Calculate segment position.");
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 9:    // [측정] 필터링
                    {
                        for (int i = 0; i < Globals.LASER_HEAD_COUNT; i++)
                        {
                            if (!_data.LsrRaw[key][i].IsUse) continue;

                            TLaserPoint[] temp = _data.LsrRaw[key][i].Datas;
                            TCalcResult[] result = _data.LsrRaw[key][i].Results;
                            _data.LsrFilter.Process(ref temp, ref result,
                                                     _segment, Option.Measures[_number].Laser);

                            _data.LsrRaw[key][i].CopyDatas(temp);
                            _data.LsrRaw[key][i].CopyResult(result);
                            _Log($"Out{i} result");
                            _Log($">> Ref. Min:{_data.LsrRaw[key][i].Results[0].Min}");
                            _Log($">> Ref. Max:{_data.LsrRaw[key][i].Results[0].Max}");
                            _Log($">> Ref. Avg:{_data.LsrRaw[key][i].Results[0].Avg}");
                            _Log($">> Ref. Count:{_data.LsrRaw[key][i].Results[0].Count}");
                            _Log($">> Ref. Result:{_data.LsrRaw[key][i].Results[0].Result}");
                            _Log($">> Str. Min:{_data.LsrRaw[key][i].Results[1].Min}");
                            _Log($">> Str. Max:{_data.LsrRaw[key][i].Results[1].Max}");
                            _Log($">> Str. Avg:{_data.LsrRaw[key][i].Results[1].Avg}");
                            _Log($">> Str. Count:{_data.LsrRaw[key][i].Results[1].Count}");
                            _Log($">> Str. Result:{_data.LsrRaw[key][i].Results[1].Result}");
                        }
                        _Log($"Data filtering complete.");
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 10:    // [측정] UI데이터 산출
                    {
                        for (int i = 0; i < Globals.LASER_HEAD_COUNT; i++)
                        {
                            if (!_data.LsrRaw[key][i].IsUse) continue;

                            int cnt = _data.LsrRaw[key][i].Datas.Length;
                            double tbl = _data.LsrRaw[key][i].Results[0].Max;
                            double max = 0;
                            double min = 999;
                            for (int j = 0; j < cnt; j++)
                            {
                                TLaserPoint lsr = _data.LsrRaw[key][i].Datas[j];
                                if (lsr.Area == 1)
                                {
                                    double thickness = SwMath.Sub(lsr.Value, tbl);
                                    _data.LsrRaw[key][i].UiStrip.Add(lsr.IsValid ? thickness : double.NaN);
                                    _data.LsrRaw[key][i].UiFiltered.Add(lsr.IsFilter ? SwMath.Sub(lsr.Value, tbl) : double.NaN);

                                    if (lsr.IsValid)
                                    {
                                            if (max < thickness)
                                        {
                                            max = thickness;
                                            _data.LsrRaw[key][i].Results[1].MaxIndex = lsr.Index;
                                        }
                                            if (min > thickness)
                                        {
                                            min = thickness;
                                            _data.LsrRaw[key][i].Results[1].MinIndex = lsr.Index;
                                        }
                                    }
                                }
                            }

                            if (!_data.LsrResultArray.ContainsKey(key))
                            {
                                _data.LsrResultArray.Add(key, new TMesureResult[Globals.LASER_HEAD_COUNT]);
                            }
                            double avg = Math.Round(_data.LsrRaw[key][i].UiStrip.Average(), 4);
                            _data.LsrResultArray[key][i].Max = max;
                            _data.LsrResultArray[key][i].Min = min;
                            _data.LsrResultArray[key][i].Avg = avg;
                            _data.LsrRaw[key][i].Results[1].Max = max;
                            _data.LsrRaw[key][i].Results[1].Min = min;
                            _data.LsrRaw[key][i].Results[1].Avg = avg;
                        }
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_LOOP:    // [측정-프로브] 반복 체크
                    {
                        if (_lsrHeadIndex >= Globals.LASER_HEAD_COUNT)
                        { _step = STEP_SAVE; }
                        else
                        {
                            if (_data.LsrRaw[key][_lsrHeadIndex].IsUse)
                            { _step++; }
                            else
                            { _lsrHeadIndex++; }
                        }
                        break;
                    }

                case STEP_LOOP + 1:    // [측정-프로브] Ref 위치로 이동
                    {
                        int index = _data.LsrRaw[key][_lsrHeadIndex].Results[0].MaxIndex;
                        double pos = SwMath.Add(PosSystem.GetTblPos_LsrStart(_number), PosBase.GetVal_Prb2Lsr(_number));// _Calc_LsrTablePos(_lsr.AsyncData.GetLength(1), index);

                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Head[_lsrHeadIndex]);
                        _MoveF(_axTbl, pos);
                        _Log($"Reference position move.  Head:{_lsrHeadIndex} Index:{index}");
                        _step++;
                        break;
                    }

                case STEP_LOOP + 2:    // [측정-프로브] Ref 위치로 이동확인
                    {
                        if (_IsReach(_axPZ) &&
                            _IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_LOOP + 3:    // [측정-프로브] 프로브 측정 시퀀스 수행
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_LOOP + 4:    // [측정-프로브] Ref 측정값 반영
                    {
                        // 프로브 값이 999인경우 제대로 획득 안됨
                        if (_prbValue == 999)
                        {
                            _err = EErr.STAGE1_PROBE_ERROR;
                            _errTxt = "Probe read value fail.";
                            _step = STEP_FINAL;
                            break;
                        }

                        _data.LsrRaw[key][_lsrHeadIndex].Results[0].MinPrb = _prbValue;
                        _Log($"Reference measure value:{_prbValue}mm");
                        _step++;
                        break;
                    }

                case STEP_LOOP + 5:    // [측정-프로브] Min 위치로 이동
                    {
                        int index = _data.LsrRaw[key][_lsrHeadIndex].Results[1].MinIndex;
                        double pos = _Calc_LsrTablePos(_lsr.AsyncData.GetLength(1), index);

                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Head[_lsrHeadIndex]);
                        _MoveF(_axTbl, pos);
                        _Log($"Minimum position move.  Head:{_lsrHeadIndex} Index:{index}");
                        _step++;
                        break;
                    }

                case STEP_LOOP + 6:    // [측정-프로브] Min 위치로 이동확인
                    {
                        if (_IsReach(_axPZ) &&
                            _IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_LOOP + 7:    // [측정-프로브] 프로브 측정 시퀀스 수행
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_LOOP + 8:    // [측정-프로브] Min 측정값 반영
                    {
                        // 프로브 값이 999인경우 제대로 획득 안됨
                        if (_prbValue == 999)
                        {
                            _err = EErr.STAGE1_PROBE_ERROR;
                            _errTxt = "Probe read value fail.";
                            _step = STEP_FINAL;
                            break;
                        }

                        _data.LsrRaw[key][_lsrHeadIndex].Results[1].MinPrb = SwMath.Sub(
                                                             _prbValue, _data.LsrRaw[key][_lsrHeadIndex].Results[0].MinPrb);
                        _Log($"Min measure value:{_prbValue}mm");
                        _step++;
                        break;
                    }

                case STEP_LOOP + 9:    // [측정-프로브] Max 위치로 이동
                    {
                        int index = _data.LsrRaw[key][_lsrHeadIndex].Results[1].MaxIndex;
                        double pos = _Calc_LsrTablePos(_lsr.AsyncData.GetLength(1), index);

                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Head[_lsrHeadIndex]);
                        _MoveF(_axTbl, pos);
                        _Log($"Maximum position move.  Head:{_lsrHeadIndex} Index:{index}");
                        _step++;
                        break;
                    }

                case STEP_LOOP + 10:    // [측정-프로브] Max 위치로 이동확인
                    {
                        if (_IsReach(_axPZ) &&
                            _IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_LOOP + 11:    // [측정-프로브] 프로브 측정 시퀀스 수행
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_LOOP + 12:    // [측정-프로브] Max 측정값 반영
                    {
                        // 프로브 값이 999인경우 제대로 획득 안됨
                        if (_prbValue == 999)
                        {
                            _err = EErr.STAGE1_PROBE_ERROR;
                            _errTxt = "Probe read value fail.";
                            _step = STEP_FINAL;
                            break;
                        }

                        _data.LsrRaw[key][_lsrHeadIndex].Results[1].MaxPrb = SwMath.Sub(
                                                        _prbValue, _data.LsrRaw[key][_lsrHeadIndex].Results[0].MinPrb);
                        _Log($"Max measure value:{_prbValue}mm");
                        _step++;
                        break;
                    }

                case STEP_LOOP + 13:    // [측정-프로브] 마무리
                    {
                        _Log($"Head {_lsrHeadIndex} finish.");
                        _lsrHeadIndex++;
                        _step = STEP_LOOP;
                        break;
                    }

                case STEP_SAVE:    // [측정] 데이터 저장
                    {
                        string id = key == MENUAL ? $"manual{DateTime.Now:HHmmss}" : _data.StripID;

                        _data.SaveLaserRaw(id, _meaKey);
                        // 필터 완료후 결과 데이터 저장
                        _data.SaveLaserResult(id, _meaKey);
                        _Log($"Data save complete.");
                        _step++;
                        break;
                    }

                case STEP_SAVE + 1:    // [측정] 데이터 대표값 산출
                    {
                        _data.SetLaserThickness(key);

                        _Log($"Final thickness");
                        _Log($">> Min:{_data.LsrResult[key].Min}mm");
                        _Log($">> Max:{_data.LsrResult[key].Max}mm");
                        _Log($">> Avg:{_data.LsrResult[key].Avg}mm");
                        _step = STEP_FINAL;
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
                    {
                        if (_err != EErr.NONE)
                        {
                            _Error(_err, _errTxt);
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

        public void Cycle_MeasureIPG()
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

                        _Log("Move wait position start.");
                        _step++;

                        break;
                    }

                case STEP_START + 1:  // 축 점검
                    {
                        if (_Check_ReadyAxes())
                        {
                            _Log("All axes state ready.");
                            _step++;
                        }

                        break;
                    }

                case STEP_START + 2:  // 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;

                        break;
                    }

                case STEP_READY:  // Z, PZ, DZ 축 홈
                    {


                        //delays[0].Restart(TIMEOUT_HOME);
                        _step++;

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

        public void Cycle_MeasureOrigin()
        {
            if (Check_TSetterOverloadDetect())
            {
                _Error(EErr.STAGE1_TOOLSETTER_OVERLOAD);
                return;
            }

            switch (_step)
            {
                default:
                    {
                        _Error(EErr.STAGE1_INVALID_SEQUENCE_NUMBER);
                        break;
                    }

                case STEP_START:    // [공통] 시작
                    {
                        _Log("===== ORIGIN MEASURE START =====");

                        _data.IsMeca = false;

                        // 타이머 시작
                        _timer.Restart();
                        _err = EErr.NONE;
                        _done = EDone.Run;
                        _step++;
                        break;
                    }

                case STEP_START + 1:    // [공통] 축 점검
                    {
                        if (_Check_ReadyAxes())
                        { _step++; }
                        break;
                    }

                case STEP_START + 2:    // [공통] 장치 점검
                    {
                        if (!_prb.IsOpen)
                        {
                            _Error(EErr.STAGE1_PROBE_ERROR, "The probe device is not ready.");
                        }
                        else
                        {
                            _Log("The probe device is ready.");
                            _step++;
                        }
                        break;
                    }

                case STEP_START + 3:    // [공통] 실린더 및 유틸리티 초기화
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result) _step = STEP_READY;
                        break;
                    }

                case STEP_READY:    // [준비] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:    // [준비] Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step = STEP_ACTION1; }
                        break;
                    }

                case STEP_ACTION1:    // [툴세터측정] 프로브축 센터 이동, 테이블축 측정위치 이동
                    {
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Ts2Prb);
                        _MoveF(_axTbl, PosBase.GetPos_Pin2Prb(_number));
                        _step++;
                        break;
                    }

                case STEP_ACTION1 + 1:    // [툴세터측정] 축 이동확인
                    {
                        if (_IsReach(_axPrb) &&
                            _IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION1 + 2:    // [툴세터측정] 프로브 측정 시퀀스 수행
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_ACTION1 + 3:    // [툴세터측정] 측정값 반영
                    {
                        // 프로브 값이 999인경우 제대로 획득 안됨
                        if (_prbValue == 999)
                        {
                            _err = EErr.STAGE1_PROBE_ERROR;
                            _errTxt = "Probe read value fail.";
                            _step = STEP_FINAL;
                            break;
                        }

                        PosBase.Grinds[_number].Val_Pin2Prb = _prbValue;
                        _Log($"Pin measure value:{PosBase.Grinds[_number].Val_Pin2Prb}mm");
                        PosBase.Save();
                        _step = STEP_ACTION2;
                        break;
                    }

                case STEP_ACTION2:    // [테이블측정] 프로브축 센터 이동, 테이블축 측정위치 이동
                    {
                        double pos = PosSystem.GetTblPos_TblInsp(_number);
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Ts2Prb);
                        _MoveF(_axTbl, pos);
                        _step++;
                        break;
                    }

                case STEP_ACTION2 + 1:    // [테이블측정] 축 이동확인
                    {
                        if (_IsReach(_axPZ) &&
                            _IsReach(_axTbl))
                        {
                            _stepSub = STEP_START;
                            _step++;
                        }
                        break;
                    }

                case STEP_ACTION2 + 2:    // [테이블측정] 프로브 측정 시퀀스 수행
                    {
                        _err = EErr.NONE;
                        EDone done = Sub_Probe(out _err, ref _prbValue);
                        if (done == EDone.Finish)
                        {
                            _step++;
                        }
                        else if (done == EDone.Error)
                        {
                            _errTxt = "Probe read timeout.";
                            _step = STEP_FINAL;
                        }
                        break;
                    }

                case STEP_ACTION2 + 3:    // [테이블측정] 측정값 반영
                    {
                        _data.IsMeca = true;
                        PosBase.Grinds[_number].Val_Tbl2Prb = _prbValue;
                        PosBase.Save();
                        // 테이블과 핀의 높이차
                        _data.GapTs2Tbl = SwMath.Sub(_prbValue, PosBase.Grinds[_number].Val_Pin2Prb);
                        _Log($"Height difference between toolsetter and table:{_data.GapTs2Tbl}mm");

                        if (Data.Mst.TsTblGap >= _data.GapTs2Tbl)
                        {
                            _err = EErr.STAGE1_TS_TABLE_GAP_LIMIT_OVER;
                            _errTxt = "The height difference between the tool setter and the table is below the limit.";
                        }

                        _step = STEP_FINAL;
                        break;
                    }

                case STEP_FINAL:   // [정리] 시작
                    {
                        _stepSub = STEP_START;
                        _step++;
                        break;
                    }

                case STEP_FINAL + 1:   // [정리] 서브시퀀스 런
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

                case STEP_FINAL + 2:   // [정리] 에러 확인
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

                case STEP_FINISH:   // [공통] 마무리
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

        public void Cycle_Replace(EReplaceType type)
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
                        _Log($"===== {(type == EReplaceType.WHEEL ? "WHEEL" : "DRESSER")} REPLACE START =====");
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
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        result &= _Func_AllWater(false);
                        if (result)
                            _step = STEP_READY;
                        break;
                    }

                case STEP_READY:  // Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        double pos = type == EReplaceType.WHEEL ? PosBase.Grinds[_number].SplZ_WhlChange 
                                                                : PosBase.Grinds[_number].SplZ_Wait;
                        _MoveF(_axSpl, pos);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _step++;
                        break;
                    }

                case STEP_READY + 1:
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _step++; }
                        break;
                    }

                case STEP_READY + 2:
                    {
                        double pos = type == EReplaceType.WHEEL ? PosBase.Grinds[_number].Tbl_Wait
                                                                : PosBase.Grinds[_number].Tbl_DrsChange;
                        _MoveF(_axTbl, pos);
                        _MoveF(_axPrb, PosBase.Grinds[_number].Prb_Wait);
                        _step++;
                        break;
                    }

                case STEP_READY + 3:
                    {
                        if (_IsReach(_axTbl) &&
                            _IsReach(_axPrb))
                        { _step++; }
                        break;
                    }

                case STEP_READY + 4:
                    {
                        if (type == EReplaceType.WHEEL)
                        { _spl.SetServo(false); }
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

        /// <summary>
        /// 사이클 함수내에서 프로브 다운해서 값을 취득
        /// </summary>
        /// <param name="err"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public EDone Sub_Probe(out EErr err, ref double value)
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
                        _Log("===== PROBE DOWN START =====");
                        value = 999;
                        // 타이머 시작
                        _timerSub.Restart();
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 1:    // [동작] 프로브 셔터 오픈, 블로우 온
                    {
                        bool result = _Func_PrbShutterOpen(true);
                        result &= _Func_PrbBlowerOn(true);
                        if (result) _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 2:    // [동작] 프로브축 다운
                    {
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Down);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 3:    // [동작] 다운 확인
                    {
                        if (_IsReach(_axPZ))
                        { _stepSub++; }
                        return EDone.Run;
                    }

                case STEP_START + 4:    // [동작] 프로브 값 읽기 요청
                    {
                        _PrbMeasure();
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 5:    // [동작] 프로브 값 획득 대기
                    {
                        double val = 0;
                        bool ret = _IsPrbRecv(ref val, ref err);
                        if (ret)
                        {
                            value = val;
                            _stepSub = STEP_FINAL;
                        }
                        else if (err != EErr.NONE)
                        {
                            return EDone.Error;
                        }
                        return EDone.Run;
                    }

                case STEP_FINAL:    // [종료] 프로브축 업
                    {
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_FINAL + 1:    // [종료] 프로브축 업 확인
                    {
                        if (_IsReach(_axPZ))
                        { _stepSub++; }
                        return EDone.Run;
                    }

                case STEP_FINAL + 2:    // [종료] 프로브 셔터 클로즈, 블로우 오프
                    {
                        bool result = _Func_PrbShutterOpen(false);
                        result &= _Func_PrbBlowerOn(false);
                        if (result) _stepSub = STEP_FINISH;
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

        /// <summary>
        /// 그라인딩 반복동작 서브함수
        /// 드레싱/테이블그라인딩 시 사용
        /// 정해진 횟수를 진행
        /// </summary>
        /// <param name="err"></param>
        /// <param name="parm"></param>
        /// <returns></returns>
        public EDone Sub_Grind(out EErr err, GrindParm parm)
        {
                _data.IsSplLog = STEP_LOOP <= _stepSub && _stepSub < STEP_FINAL;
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
                        _Log("===== GRIND LOOP START =====");
                        _Log($"Z axis start position:{_axes[_axSpl].GetEnc()}mm");
                        parm.Index = 0;
                        _isForward = true;
                        // 타이머 시작
                        _timerSub.Restart();
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 1:    // [공통] 스핀들 런
                    {
                        _SplRun(parm.Spindle);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 2:    // [공통] 스핀들 런 확인
                    {
                        if (_IsSplReach(parm.Spindle))
                        {
                            _Log($"Spindle stabilization time:{SPL_DELAY}ms");
                            _timerSpl.Restart(SPL_DELAY);
                            _stepSub++;
                        }
                        return EDone.Run;
                    }

                case STEP_START + 3:    // [공통] 스핀들 안정화
                    {
                        if (_timerSpl.Check())
                        {
                            _Log("Spindle stabilization complete.");
                            _stepSub = STEP_LOOP;
                        }
                        return EDone.Run;
                    }

                case STEP_LOOP:    // [동작] 테이블 이동
                    {
                        double pos = _isForward ? parm.EndPos : parm.StartPos;
                        _MoveV(_axTbl, pos, parm.Table);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_LOOP + 1:    // [동작] 테이블 이동 확인
                    {
                        if (_spl.GetCurrent() > _data.SplCurrPeak) _data.SplCurrPeak = _spl.GetCurrent();
                        if (_spl.GetLoad() > _data.SplLoadPeak) _data.SplLoadPeak = _spl.GetLoad();

                        if (_IsReach(_axTbl))
                        { _stepSub++; }
                        return EDone.Run;
                    }

                case STEP_LOOP + 2:    // [동작] 카운트 체크
                    {
                        if (parm.Index >= parm.Count)
                        {
                            _Log("Grinding count finish.");
                            _stepSub = STEP_FINAL;
                        }
                        else
                        {
                            _Log($"Grinding.  Count:{parm.Index}/{parm.Count}");
                            _stepSub++;
                        }
                        return EDone.Run;
                    }

                case STEP_LOOP + 3:    // [동작] Z축 하강
                    {
                        _MoveFI(_axSpl, parm.Cycle);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_LOOP + 4:    // [동작] Z축 이동 확인
                    {
                        if (_IsReach(_axSpl))
                        {
                            parm.Index++;
                            _isForward = !_isForward;
                            _stepSub = STEP_LOOP;
                        }
                        return EDone.Run;
                    }

                case STEP_FINAL:    // [종료] 테이블 시작위치로 이동
                    {
                        _MoveF(_axTbl, parm.StartPos);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_FINAL + 1:    // [종료] 테이블 시작위치로 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _stepSub = STEP_FINISH; }
                        return EDone.Run;
                    }

                case STEP_FINISH:   // [공통] 마무리
                    {
                        _timerSub.Stop();
                        _Log($"Z axis end position:{_axes[_axSpl].GetEnc()}mm");
                        _Log($"Tact time : {_Get_TactTime(true)}");
                        _Log("===== FINISH =====");
                        _stepSub = 0;
                        return (err == EErr.NONE) ? EDone.Finish : EDone.Error;
                    }
            }
        }

        /// <summary>
        /// 패드 사용시 패드가 닿는 시점을 전류값으로 확인
        /// </summary>
        /// <param name="err"></param>
        /// <param name="parm"></param> 
        /// <returns></returns>
        public EDone Sub_Contact(out EErr err, GrindParm parm, ref double contactPos)
        {
            _data.IsSplLog = STEP_LOOP <= _stepSub && _stepSub < STEP_FINAL;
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
                        _Log("===== PAD CONTACT SEARCH START =====");
                        _isForward = true;
                        _currentMax = 0;
                        // 타이머 시작
                        _timerSub.Restart();
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 1:    // [공통] 스핀들 런
                    {
                        _SplRun(parm.Spindle);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 2:    // [공통] 스핀들 런 확인
                    {
                        if (_IsSplReach(parm.Spindle))
                        {
                            _Log($"Spindle stabilization time:{SPL_DELAY}ms");
                            _tmrStepDelay.Restart(SPL_DELAY);
                            _stepSub++;
                        }
                        return EDone.Run;
                    }

                case STEP_START + 3:    // [공통] 딜레이 확인
                    {
                        if (_tmrStepDelay.Check())
                        {
                            _Log("Spindle stabilization complete.");
                            _stepSub = STEP_LOOP;
                        }
                        return EDone.Run;
                    }

                case STEP_LOOP:    // [동작] 테이블 이동
                    {
                        double pos = _isForward ? parm.EndPos : parm.StartPos;
                        _MoveV(_axTbl, pos, parm.Table);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_LOOP + 1:    // [동작] 테이블 이동 확인
                    {
                        // 스핀들 전류값 취득하여 최대값 갱신
                        double curr = _spl.GetCurrent();
                        if (curr > _currentMax)
                        { _currentMax = curr; }

                        if (_IsReach(_axTbl))
                        { _stepSub++; }
                        return EDone.Run;
                    }

                case STEP_LOOP + 2:    // [동작] 카운트 체크
                    {
                        if (_currentMax >= parm.AirSplLoad)
                        {
                            _Log($"The current value has reached the reference value.  {_currentMax}/{parm.AirSplLoad}");
                            contactPos = _axes[_axSpl].GetEnc();
                            _stepSub = STEP_FINAL;
                        }
                        else
                        {
                            _Log($"Looking up where to reach.  Current:{_currentMax}/{parm.AirSplLoad}");
                            _stepSub++;
                        }
                        return EDone.Run;
                    }

                case STEP_LOOP + 3:    // [동작] Z축 하강
                    {
                        _MoveFI(_axSpl, parm.Cycle);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_LOOP + 4:    // [동작] Z축 이동 확인
                    {
                        if (_IsReach(_axSpl))
                        {
                            _data.CycleCount++;
                            _isForward = !_isForward;
                            _stepSub = STEP_LOOP;
                        }
                        return EDone.Run;
                    }

                case STEP_FINAL:    // [종료] 테이블 시작위치로 이동
                    {
                        _MoveF(_axTbl, parm.StartPos);
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_FINAL + 1:    // [종료] 테이블 시작위치로 이동 확인
                    {
                        if (_IsReach(_axTbl))
                        { _stepSub = STEP_FINISH; }
                        return EDone.Run;
                    }

                case STEP_FINISH:   // [공통] 마무리
                    {
                        _timerSub.Stop();
                        _Log($"Tact time : {_Get_TactTime(true)}");
                        _Log("===== FINISH =====");
                        _stepSub = 0;
                        return (err == EErr.NONE) ? EDone.Finish : EDone.Error;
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

                case STEP_START + 3:    // [동작] 워터 오프
                    {
                        if (_Func_AllWater(false))
                        { _stepSub++; }
                        return EDone.Run;
                    }

                case STEP_START + 4:    // [동작] Z, PZ, DZ 축 대기위치 이동 및 스핀들 정지
                    {
                        _MoveF(_axSpl, PosSystem.Grinds[_number].SplZ_Able);
                        _MoveF(_axPZ, PosBase.Grinds[_number].PrbZ_Wait);
                        _MoveF(_axDZ, PosBase.Grinds[_number].DrsZ_Wait);
                        _SplStop();
                        _stepSub++;
                        return EDone.Run;
                    }

                case STEP_START + 5:    // [동작 Z, PZ, DZ 대기위치 이동 확인
                    {
                        if (_IsReach(_axSpl) &&
                            _IsReach(_axPZ) &&
                            _IsReach(_axDZ) &&
                            _IsSplReach())
                        { _stepSub++; }
                        return EDone.Run;
                    }

                case STEP_START + 6:    // [동작] 탑크리너 업
                    {
                        bool result = _Func_TCleanDown(false);
                        result &= _Func_LaserAirAllOn(false);
                        result &= _Func_LaserPurgeAllOn(false);
                        if (result) _stepSub = STEP_FINISH;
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

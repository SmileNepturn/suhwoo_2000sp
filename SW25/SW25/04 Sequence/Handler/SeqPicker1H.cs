using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;
using SwTools.Motion;

// Picker 1 : Load Pick and Place

namespace SW25.Sequence
{
    public partial class SeqPicker1 : SeqBase, ISequence
    {
        // Module내 사용하는 축 정의
        private EAx _axX = EAx.PICKER1_X;           // Picker 1 X축
        private EAx _axZ = EAx.PICKER1_Z;           // Picker 1 Z축
        private EAx _axR = EAx.PICKER1_R;           // Picker 1 R축
        private EAx _axRailZ = EAx.IN_RAIL_Z;       // In-Rail Z축

        private IAxis _axisRailZ;                   // In-Rail Z축


        // IO Unit 
        private IoUnit _ioPickerVacuum;             // Pickker 1 진공 흡착
        private IoUnit _ioPickerEject ;             // Pickker 1 진공 파기
        private IoUnit _ioLifterVacuum;             // Lifter plate vacuum 흡착
        private IoUnit _ioLifterEject;              // Lifter plate vacuum 파기

        private IoUnit _ioStage1Vacuum;             // Stage1 Table vacuum 흡착
        private IoUnit _ioStage1Eject;              // Stage1 Table vacuum 파기
        private IoUnit _ioStage1Water;              // Stage1 Table Water 배출
        private IoUnit _ioStage2Vacuum;             // Stage2 Table vacuum 흡착
        private IoUnit _ioStage2Eject;              // Stage2 Table vacuum 파기
        private IoUnit _ioStage2Water;              // Stage2 Table Water 배출


        private int _nPickupStage = 0;              // Pickup 작업을 진행중인 대상 Stage
        private int _nPlaceStage = 0;               // Place 작업을 진행중인 대상 Stage

        private double _dbPosX = 0;                 // X축 목표 위치
        private double _dbPosZ = 0;                 // Z축 목표 위치
        private double _dbPosR = 0;                 // R축 목표 위치


        private Stopwatch _tmrVacuum = new Stopwatch();     // 자재 진공 흡착과 파기 제한 시간
        private Stopwatch _tmrMove = new Stopwatch();       // Move 제한 시간

        // 연계된  module 참조용
        private SeqInRail _pSeqInRail;              // InRail 참조용
        private SeqStage _pSeqStage1;               // Stage 1
        private SeqStage _pSeqStage2;               // Stage 2
        private SeqPicker2 _pSeqPicker2;            // Picker2
        private SeqStage _pTargetStage;             // Pickup / Place의 대상이되는 Stage       


        private EErr _LastError = EErr.NONE;        // 마지막으로 발생된 오류
        private string _LastErrorMsg = "";          // 마지막으로 발생된 오류의 상세 내용


        public SeqPicker1(ESequence seq)
        {
            _seq = seq;
            _part = "Picker1";

            _io = Io.Manager;
            _axes = new Dictionary<EAx, SwTools.Motion.IAxis>();
            _timerAxes = new Dictionary<EAx, SwTimer>();
            _pos = new Dictionary<EAx, double>();

            // 정의된 축을 불러와 초기화를 수행한다.
            foreach (EAx axis in SeqManager.Axes[_seq])
            {
                if (axis == EAx.NONE) continue;

                _axes.Add(axis, Motion.GetAxis(axis));
                _timerAxes.Add(axis, new SwTimer());
                _pos.Add(axis, 0);
                _axisReached.Add(axis, false);
            }

            // InRail Lifter 관련 추가
            _timerAxes.Add(_axRailZ, new SwTimer());
            _pos.Add(_axRailZ, 0);
            _axisReached.Add(_axRailZ, false);

            // 외부에 선언된 축
            _axisRailZ = Motion.GetAxis(_axRailZ);                   // In-Rail Z축 객체를 가져온다.

            // 시퀀스 관련 초기화
            _Null();

        }

        // 각종 변수 초기화
        public void Initialize()
        {

            _ioPickerVacuum = IoUnitManager.Get(EIoUnitID.PICKER1_VACUUM);      // Pickker 1 진공 흡착
            _ioPickerEject = IoUnitManager.Get(EIoUnitID.PICKER1_EJECT);        // Pickker 1 진공 파기
            _ioLifterVacuum = IoUnitManager.Get(EIoUnitID.INRAIL_VACUUM);       // Lifter plate vacuum 흡착
            _ioLifterEject = IoUnitManager.Get(EIoUnitID.INRAIL_EJECT);         // Lifter plate vacuum 파기

            _ioStage1Water = IoUnitManager.Get(EIoUnitID.TABLE1_WATER);         // Stage1 Table Water 배출
            _ioStage1Vacuum = IoUnitManager.Get(EIoUnitID.TABLE1_VACCUM);       // Stage1 Table vacuum 흡착
            _ioStage1Eject = IoUnitManager.Get(EIoUnitID.TABLE1_EJECT);         // Stage1 Table vacuum 파기
            _ioStage2Water = IoUnitManager.Get(EIoUnitID.TABLE2_WATER);         // Stage1 Table Water 배출
            _ioStage2Vacuum = IoUnitManager.Get(EIoUnitID.TABLE2_VACCUM);       // Stage2 Table vacuum 흡착
            _ioStage2Eject = IoUnitManager.Get(EIoUnitID.TABLE2_EJECT);             // Stage2 Table vacuum 파기


            // 연계된 Sequence module과의 작업을 위해 참조 포인터 초기화
            _pSeqInRail     = (SeqInRail)SeqManager.GetSeq(ESequence.INRAIL);              // InRail 참조용
            _pSeqStage1    = (SeqStage)SeqManager.GetSeq(ESequence.STAGE1);               // Stage 1
            _pSeqStage2    = (SeqStage)SeqManager.GetSeq(ESequence.STAGE2);               // Stage 2
            _pSeqPicker2   = (SeqPicker2)SeqManager.GetSeq(ESequence.PICKER2);            // Picker2

            _pTargetStage   = _pSeqStage1;             // Pickup / Place의 대상이되는 Stage, 기본값으로 Stage 1 지정

        }


        public EErr PreCheck(EManual manual)
        {
            return EErr.NONE;
        }

        protected override void _Log(string msg, ELogLevel level = ELogLevel.INFO)
        {
            string text = $"{State}\t{Data.CurSequence[_seq]}\tStep:{_step:D3}\tSubStep:{_stepSub:D3}\t{msg}";
            LogManager.Instance.Log(ELogType.SEQUENCE, level, text);
        }
        protected override void _Log(string msg, double pos)
        {
            string text = $"{State}\t{Data.CurSequence[_seq]}\tStep:{_step:D3}\tSubStep:{_stepSub:D3}\t{msg} Pos:{pos}mm";
            LogManager.Instance.Log(ELogType.SEQUENCE, ELogLevel.INFO, text);
        }


        public bool Check_StripExist(bool bWithVac=false)
        {
            // if ( Data가 존재하는가 ? )
            bool bData = true;

            if ( bWithVac )
            {
                if (Data.IsDryRun)          // DryRun mode인경우 처리
                {
                    return bData == _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면
                }

                return bData == _io.Get((int)EIo.X_PICKER1_VACUUM);
            }

            return bData;
        }


        /// <summary>
        /// 진공 흡착중인지 조회
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_Vacuum()
        {
            if (Data.IsDryRun)          // DryRun mode인경우 처리
            {
                return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 
            }


            return _io.Get((int)EIo.X_PICKER1_VACUUM);
        }


        /// <summary>
        /// Table에 진공이 형성되었는지 조회
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_StageVacuum(int nStage)
        {
            if (Data.IsDryRun)          // DryRun mode인경우 처리
            {
                return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 
            }

            if (nStage == Globals.STAGE_1)
            {
                return _io.Get((int)EIo.X_STAGE1_TABLE_VACUUM);
            }

            return _io.Get((int)EIo.X_STAGE2_TABLE_VACUUM);
        }


        /// <summary>
        /// Load cell Normal 감지를 체크한다.
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_LoadCellNormal()
        {
            return _io.Get((int)EIo.X_PICKER1_LOADCELL_NORMAL);     //  = 1129,     // [A] Picker-L Loadcell Normal Check
        }

        /// <summary>
        /// Load cell High 과압 감지를 체크한다.
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_LoadCellHigh()
        {
            return _io.Get((int)EIo.X_PICKER1_LOADCELL_HIGH);       // = 1130,     // [A] Picker-L Loadcell High Check
        }


        /// <summary>
        /// Picker 대기 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_WaitPosition()
        {
            // Picker X축과 Z, R축의 위치가 대기 위치인가 ?
            return _IsStop(_axX, PosSystem.Handler.Picker1_Wait_X) && _IsStop(_axZ, PosSystem.Handler.Picker1_Wait_Z) && _IsStop(_axR, PosSystem.Handler.Picker1_Wait_R);
        }


        // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -


        // IO Unit 동작 지령 및 조회 (공통)
        private bool _ExecIoUnit(EIoUnitID id, bool act, bool bIsAlarm, EErr timeoutErr, string label)
        {
            // 동작 지시 + 상태 읽기
            EIoUnitStatus stat = IoUnitManager.Get(id).Set(act);

            // 상태가 바뀔 때만 로그/에러 남김
            EIoUnitStatus prev;
            if (!_ioLast.TryGetValue(id, out prev) || prev != stat)
            {
                switch (stat)
                {
                    case EIoUnitStatus.RUN:
                        _Log($"{label} running...");
                        break;

                    case EIoUnitStatus.DONE:
                        _Log($"{label} complete.");
                        break;

                    case EIoUnitStatus.ERROR:
                        if (bIsAlarm)           // Alarm을 발생시킬것인가 ?
                        {
                            _Error(timeoutErr, $"{label} timeout.");
                        }
                        break;
                }
                _ioLast[id] = stat;
            }

            // 완료일 때만 true, 그 외(false)면 계속 호출하여 진행/감시
            return stat == EIoUnitStatus.DONE;
        }


        /// <summary>
        /// Picker 진공 흡착/파기 동작
        /// </summary>
        /// <param name="act">true:진공흡착,  false:진공파기</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_PickerVacuum(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.PICKER1_VACUUM, act, bCheckAlarm, act ? EErr.PICKER1_VACUUM_ON_ERROR : EErr.PICKER1_VACUUM_OFF_ERROR, $"Picker1 Vacuum({act})");
        }


        /// <summary>
        /// Picker Eject 동작 (빠른 진공 파기용)
        /// </summary>
        /// <param name="act">true:Eject배출,  false:Eject 중지</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_PickerEject(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.PICKER1_EJECT, act, bCheckAlarm, act ? EErr.PICKER1_VACUUM_OFF_ERROR : EErr.PICKER1_VACUUM_OFF_ERROR, $"Picker1 Eject({act})");
        }


        /// <summary>
        /// Lifter Plate 진공 흡착/파기 동작
        /// </summary>
        /// <param name="act">true:진공흡착,  false:진공파기</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_LifterVacuum(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.INRAIL_VACUUM, act, bCheckAlarm, act ? EErr.IN_RAIL_LIFTER_VACUUM_ON_ERROR : EErr.IN_RAIL_LIFTER_VACUUM_OFF_ERROR, $"Lifter Vacuum({act})");
        }


        /// <summary>
        /// Lifter Plate 진공 파기 동작
        /// </summary>
        /// <param name="act">true:진공파기,  false:중지</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_LifterEject(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.INRAIL_EJECT, act, bCheckAlarm, act ? EErr.IN_RAIL_LIFTER_VACUUM_OFF_ERROR : EErr.IN_RAIL_LIFTER_VACUUM_OFF_ERROR, $"Lifter Eject({act})");
        }


        /// <summary>
        /// 지정 Stage의 Talble Vacuum 흡착/파기 동작
        /// </summary>
        /// <param name="act">true:진공흡착,  false:진공파기</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_StageVacuum(int nStage, bool act, bool bCheckAlarm)
        {
            if (nStage == Globals.STAGE_1)
            {
                return _ExecIoUnit(EIoUnitID.TABLE1_VACCUM, act, bCheckAlarm, act ? EErr.STAGE1_TABLE_VACUUM_ERROR : EErr.STAGE1_TABLE_EJECT_TIMEOUT, $"Stage1 Talbe Vacuum({act})");

            }

            return _ExecIoUnit(EIoUnitID.TABLE2_VACCUM, act, bCheckAlarm, act ? EErr.STAGE2_TABLE_VACUUM_ERROR : EErr.STAGE2_TABLE_EJECT_TIMEOUT, $"Stage2 Table Vacuum({act})");
        }

        /// <summary>
        /// 지정 Stage의 Talble Vacuum 파기 동작
        /// </summary>
        /// <param name="act">true:진공흡착,  false:진공파기</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_StageEject(int nStage, bool act, bool bCheckAlarm)
        {
            if (nStage == Globals.STAGE_1)
            {
                return _ExecIoUnit(EIoUnitID.TABLE1_EJECT, act, bCheckAlarm, act ? EErr.STAGE1_TABLE_EJECT_TIMEOUT : EErr.STAGE1_TABLE_EJECT_TIMEOUT, $"Stage1 Talbe Vacuum Break({act})");

            }

            return _ExecIoUnit(EIoUnitID.TABLE2_EJECT, act, bCheckAlarm, act ? EErr.STAGE2_TABLE_EJECT_TIMEOUT : EErr.STAGE2_TABLE_EJECT_TIMEOUT, $"Stage2 Table Vacuum Break ({act})");
        }


    }
}

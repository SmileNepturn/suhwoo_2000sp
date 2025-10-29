using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;


// Picker 2 : Unload Pick and Place

namespace SW25.Sequence
{
    public partial class SeqPicker2 : SeqBase, ISequence
    {
        // Module내 사용하는 축 정의
        private EAx _axX = EAx.PICKER2_X;          // Picker 2 X축
        private EAx _axZ = EAx.PICKER2_Z;          // Picker 2 Z축
        private EAx _axR = EAx.PICKER2_R;          // Picker 2 R축
        private EAx _axDryZ = EAx.DRYER_Z;         // Dryer Z축

        // IO Unit 
        private IoUnit _ioPickerVacuum;             // Pickker 1 진공 흡착
        private IoUnit _ioPickerEject;              // Pickker 1 진공 파기

        private IoUnit _ioStage1Vacuum;             // Stage1 Table vacuum 흡착
        private IoUnit _ioStage1Eject;              // Stage1 Table vacuum 파기
        private IoUnit _ioStage1Water;              // Stage1 Table Water 배출
        private IoUnit _ioStage2Vacuum;             // Stage2 Table vacuum 흡착
        private IoUnit _ioStage2Eject;              // Stage2 Table vacuum 파기
        private IoUnit _ioStage2Water;              // Stage2 Table Water 배출

        private IoUnit _ioBTCleanSwing;             // Bottom Cleaner Swing
        private IoUnit _ioBTCleanAir;               // Picker 2 Bottom Cleaning Air
        private IoUnit _ioBTCleanWater;             // Picker 2 Bottom Cleaning Swing Water
        private IoUnit _ioSponge;                   // Picker 2 Bottom Clean Sponge Water

        // Dryer 부분
        private IoUnit _ioDryShutter;               // Dryer Shutter L/R
        private IoUnit _ioDryGuide;                 // Dryer Guide L/R



        private double _dbPosX = 0;                 // X축 목표 위치
        private double _dbPosZ = 0;                 // Z축 목표 위치
        private double _dbPosR = 0;                 // R축 목표 위치
        private double _dbPosEndX = 0;              // X축 기능 종료 위치 - Sponge Clean

        private Stopwatch _tmrVacuum = new Stopwatch();     // 자재 진공 흡착과 파기 제한 시간
        private Stopwatch _tmrMove = new Stopwatch();       // Move 제한 시간

        private int _nPickupStage = 0;              // Pickup 작업을 진행중인 대상 Stage
        private int _nPlaceStage = 0;               // Place 작업을 진행중인 대상 Stage
        private ESpongeType _nSpongeType = 0;               // Sponge를 통한 clean 작업의 종류
        private int _nCheckType = 0;                // IV를 통한 Vision check 종류
        private int _nCleanCount = 0;               // Sponge Clean Count
        private bool _bDirFlag = false;             // Clean 왕복 운동시 현재 진행중인 방향, false:초기위치, true:1회 수행후 완료 위치


        // 연계된  module 참조용
        private SeqDryer _pSeqDryer;              // Dryer 참조용
        private SeqStage _pSeqStage1;               // Stage 1
        private SeqStage _pSeqStage2;               // Stage 2
        private SeqPicker1 _pSeqPicker1;            // Picker1
        private SeqStage _pTargetStage;             // Pickup / Place의 대상이되는 Stage       

        private EErr _LastError = EErr.NONE;        // 마지막으로 발생된 오류
        private string _LastErrorMsg = "";          // 마지막으로 발생된 오류의 상세 내용


        public SeqPicker2(ESequence seq)
        {
            _seq = seq;
            _part = "Picker2";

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

            // 시퀀스 관련 초기화
            _Null();
        }


        // 각종 변수 초기화
        public void Initialize()
        {
            _ioPickerVacuum = IoUnitManager.Get(EIoUnitID.PICKER2_VACUUM);      // Pickker 2 진공 흡착
            _ioPickerEject = IoUnitManager.Get(EIoUnitID.PICKER2_EJECT);        // Pickker 2 진공 파기
            _ioBTCleanSwing = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_SWING);   // Picker 2 Bottom Cleaner Swing Cylinder
            _ioBTCleanAir = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_AIR);       // Picker 2 Bottom Cleaning Air
            _ioBTCleanWater = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_WATER);   // Picker 2 Bottom Cleaning Swing Water
            _ioSponge = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_SPONGE);        // Picker 2 Bottom Clean Sponge Water


            // Dryer 부분
            _ioDryShutter = IoUnitManager.Get(EIoUnitID.DRYER_SHUTTER);          // Dryer Shutter L/R
            _ioDryGuide = IoUnitManager.Get(EIoUnitID.DRYER_GUIDE);              // Dryer Guide L/R



            _ioStage1Water = IoUnitManager.Get(EIoUnitID.TABLE1_WATER);         // Stage1 Table Water 배출
            _ioStage1Vacuum = IoUnitManager.Get(EIoUnitID.TABLE1_VACCUM);       // Stage1 Table vacuum 흡착
            _ioStage1Eject = IoUnitManager.Get(EIoUnitID.TABLE1_EJECT);         // Stage1 Table vacuum 파기
            _ioStage2Water = IoUnitManager.Get(EIoUnitID.TABLE2_WATER);         // Stage1 Table Water 배출
            _ioStage2Vacuum = IoUnitManager.Get(EIoUnitID.TABLE2_VACCUM);       // Stage2 Table vacuum 흡착
            _ioStage2Eject = IoUnitManager.Get(EIoUnitID.TABLE2_EJECT);         // Stage2 Table vacuum 파기

            // 연계된 Sequence module과의 작업을 위해 참조 포인터 초기화
            _pSeqDryer = (SeqDryer)SeqManager.GetSeq(ESequence.DRYER);          // Dryer 참조용
            _pSeqStage1 = (SeqStage)SeqManager.GetSeq(ESequence.STAGE1);        // Stage 1
            _pSeqStage2 = (SeqStage)SeqManager.GetSeq(ESequence.STAGE2);        // Stage 2
            _pSeqPicker1 = (SeqPicker1)SeqManager.GetSeq(ESequence.PICKER1);    // Picker1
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


        public bool Check_StripExist(bool bWithVac = false)
        {
            // if ( Data가 존재하는가 ? )
            bool bData = true;

            if (bWithVac)
            {
                if (Data.IsDryRun)          // DryRun mode인경우 처리
                {
                    return bData == _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면
                }

                return bData == _io.Get((int)EIo.X_PICKER2_VACUUM);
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


            return _io.Get((int)EIo.X_PICKER2_VACUUM);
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
            return _io.Get((int)EIo.X_PICKER2_LOADCELL_NORMAL);     //  = 1129,     // [A] Picker-L Loadcell Normal Check
        }

        /// <summary>
        /// Load cell High 과압 감지를 체크한다.
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_LoadCellHigh()
        {
            return _io.Get((int)EIo.X_PICKER2_LOADCELL_HIGH);       // = 1130,     // [A] Picker-L Loadcell High Check
        }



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

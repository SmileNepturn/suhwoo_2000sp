using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


// Picker 2 : Unload Pick and Place

namespace SW25.Sequence
{
    public partial class SeqPicker2 : SeqBase, ISequence
    {
        // Module내 사용하는 축 정의
        private EAx _axY = EAx.PICKER2_X;          // Picker 2 X축
        private EAx _axZ = EAx.PICKER2_Z;          // Picker 2 Z축
        private EAx _axR = EAx.PICKER2_R;          // Picker 2 R축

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


        private int _nPickupStage = 0;              // Pickup 작업을 진행중인 대상 Stage
        private int _nPlaceStage = 0;               // Place 작업을 진행중인 대상 Stage
        private int _nSpongeType = 0;               // Sponge를 통한 clean 작업의 종류
        private int _nCheckType = 0;                // IV를 통한 Vision check 종류


        // 연계된  module 참조용
        private SeqDryer _pSeqDryer;              // Dryer 참조용
        private SeqStage _pSeqStage1;               // Stage 1
        private SeqStage _pSeqStage2;               // Stage 2
        private SeqPicker1 _pSeqPicker1;            // Picker1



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
            _ioPickerVacuum = IoUnitManager.Get(EIoUnitID.PICKER1_VACUUM);      // Pickker 1 진공 흡착
            _ioPickerEject = IoUnitManager.Get(EIoUnitID.PICKER1_EJECT);        // Pickker 1 진공 파기
            _ioBTCleanSwing = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_SWING);   // Lifter plate vacuum 흡착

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


        // IO Unit 동작 지령 및 조회 (공통)
        private bool _ExecIoUnit(EIoUnitID id, bool act, EErr timeoutErr, string label)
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
                        _Error(timeoutErr, $"{label} timeout.");
                        break;
                }
                _ioLast[id] = stat;
            }

            // 완료일 때만 true, 그 외(false)면 계속 호출하여 진행/감시
            return stat == EIoUnitStatus.DONE;
        }


    }
}

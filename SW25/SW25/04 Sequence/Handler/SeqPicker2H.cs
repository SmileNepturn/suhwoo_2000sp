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


        private int _nPickupStage = 0;              // Pickup 작업을 진행중인 대상 Stage
        private int _nPlaceStage = 0;               // Place 작업을 진행중인 대상 Stage
        private int _nSpongeType = 0;               // Sponge를 통한 clean 작업의 종류
        private int _nCheckType = 0;                // IV를 통한 Vision check 종류



        public SeqPicker2(ESequence seq)
        {
            _seq = seq;
        }

        // 각종 변수 초기화
        public void Initialize()
        {
            // 연계된 Sequence module과의 작업을 위해 참조 포인터 초기화

            // _pSeqInRail = (SeqInRail)SeqManager.GetSeq(ESequence.INRAIL);              // InRail 참조용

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
    }
}

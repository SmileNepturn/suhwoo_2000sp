using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Diagnostics;

// Picker 1 : Load Pick and Place

namespace SW25.Sequence
{
    public partial class SeqPicker1 : SeqBase, ISequence
    {
        // Module내 사용하는 축 정의
        private EAx _axX = EAx.PICKER1_X;          // Picker 1 X축
        private EAx _axZ = EAx.PICKER1_Z;          // Picker 1 Z축
        private EAx _axR = EAx.PICKER1_R;          // Picker 1 R축
        private EAx _axRailZ = EAx.IN_RAIL_Z;       // In-Rail Z축


        private int _nPickupStage = 0;              // Pickup 작업을 진행중인 대상 Stage
        private int _nPlaceStage = 0;               // Place 작업을 진행중인 대상 Stage

        private Stopwatch _tmrLoading = new Stopwatch();        // 자재 받을때 Arrive 센서가 감지될때가지 Conveyor가동 제한 시간

        // 연계된  module 참조용
        private SeqInRail _pSeqInRail;              // InRail 참조용
        private SeqStage _pSeqStage1;               // Stage 1
        private SeqStage _pSeqStage2;               // Stage 2
        private SeqPicker2 _pSeqPicker2;            // Picker2
        

        public SeqPicker1(ESequence seq)
        {
            _seq = seq;
        }

        // 각종 변수 초기화
        public void Initialize()
        {
            // 연계된 Sequence module과의 작업을 위해 참조 포인터 초기화
            _pSeqInRail    = (SeqInRail)SeqManager.GetSeq(ESequence.INRAIL);              // InRail 참조용
            _pSeqStage1    = (SeqStage)SeqManager.GetSeq(ESequence.STAGE1);               // Stage 1
            _pSeqStage2    = (SeqStage)SeqManager.GetSeq(ESequence.STAGE2);               // Stage 2
            _pSeqPicker2   = (SeqPicker2)SeqManager.GetSeq(ESequence.PICKER2);            // Picker2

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
            return _io.Get((int)EIo.X_PICKER1_VACUUM);
        }


    }
}

using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

// Out Conveyor handler class

namespace SW25.Sequence
{
    public partial class SeqOutConv : SeqBase, ISequence
    {
        public SeqOutConv(ESequence seq)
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

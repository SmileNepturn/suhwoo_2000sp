using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


// In Rail Handler class

namespace SW25.Sequence
{
    public partial class SeqInRail : SeqBase, ISequence
    {

        // Module내 사용하는 축 정의
        private EAx _axY = EAx.IN_RAIL_Y;          // In rail 자재 폭 조절 Y축
        private EAx _axX = EAx.IN_RAIL_X;          // In Rail Feeder X축
        private EAx _axZ = EAx.IN_RAIL_Z;          // In Rail Lifter Z축

     

        public SeqInRail(ESequence seq)
        {
            _seq = seq;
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

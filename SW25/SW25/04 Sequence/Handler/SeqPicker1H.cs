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
        private EAx _axY = EAx.PICKER1_X;          // Picker 1 X축
        private EAx _axZ = EAx.PICKER1_Z;          // Picker 1 Z축
        private EAx _axR = EAx.PICKER1_R;          // Picker 1 R축


        private int _nPickupStage = 0;              // Pickup 작업을 진행중인 대상 Stage
        private int _nPlaceStage = 0;               // Place 작업을 진행중인 대상 Stage

        private Stopwatch _tmrLoading = new Stopwatch();        // 자재 받을때 Arrive 센서가 감지될때가지 Conveyor가동 제한 시간



        public SeqPicker1(ESequence seq)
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

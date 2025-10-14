using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace SW25.Sequence
{
    public partial class SeqLElevator : SeqBase, ISequence
    {
        private EAx _axY;
        private EAx _axZ;

        public SeqLElevator(ESequence seq)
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

        private bool _Func_PusherForward(bool act)
        {
            string text = $"Pusher {(act ? "forward" : "backward")} ";
            //EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.PROBE_BLOWER).Set(act);
            //if (stat == EIoUnitStatus.ERROR)
            //{
            //    // 에러발생
            //    //_Error(EErr.STAGE1_PROBE_BLOWER_TIMEOUT, text + "timeout");
            //    return false;
            //}
            //else if (stat == EIoUnitStatus.DONE)
            //{
            //    _Log(text + "complete.");
            //    return true;
            //}

            return false;
        }

        private bool _Func_MgzClamp(bool act)
        {
            string text = $"Magazine {(act ? "clamp" : "unclamp")} ";
            //EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.PROBE_BLOWER).Set(act);
            //if (stat == EIoUnitStatus.ERROR)
            //{
            //    // 에러발생
            //    //_Error(EErr.STAGE1_PROBE_BLOWER_TIMEOUT, text + "timeout");
            //    return false;
            //}
            //else if (stat == EIoUnitStatus.DONE)
            //{
            //    _Log(text + "complete.");
            //    return true;
            //}

            return false;
        }

        private bool _Func_TopBeltRun(bool act)
        {
            string text = $"Magazine {(act ? "clamp" : "unclamp")} ";
            //EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.PROBE_BLOWER).Set(act);
            //if (stat == EIoUnitStatus.ERROR)
            //{
            //    // 에러발생
            //    //_Error(EErr.STAGE1_PROBE_BLOWER_TIMEOUT, text + "timeout");
            //    return false;
            //}
            //else if (stat == EIoUnitStatus.DONE)
            //{
            //    _Log(text + "complete.");
            //    return true;
            //}

            return false;
        }

        private bool _Func_BtmBeltRun(bool act, bool isFwd = true)
        {
            string text = $"Magazine {(act ? "clamp" : "unclamp")} ";
            //EIoUnitStatus stat = IoUnitManager.Get(EIoUnitID.PROBE_BLOWER).Set(act);
            //if (stat == EIoUnitStatus.ERROR)
            //{
            //    // 에러발생
            //    //_Error(EErr.STAGE1_PROBE_BLOWER_TIMEOUT, text + "timeout");
            //    return false;
            //}
            //else if (stat == EIoUnitStatus.DONE)
            //{
            //    _Log(text + "complete.");
            //    return true;
            //}

            return false;
        }

        private bool _Check_MgzDetect1(bool act = true)
        {
            if (Data.IsVirtual) { return act; }
            return false;
        }

        private bool _Check_MgzDetect2(bool act = true)
        {
            if (Data.IsVirtual) { return act; }
            return false;
        }

        private bool _Check_TopBeltDetect(bool act = true)
        {
            if (Data.IsVirtual) { return act; }
            return false;
        }

        private bool _Check_TopBeltFull(bool act = true)
        {
            if (Data.IsVirtual) { return act; }
            return false;
        }
    }
}

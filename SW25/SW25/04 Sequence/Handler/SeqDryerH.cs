using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;


// Dryer handler class

namespace SW25.Sequence
{
    public partial class SeqDryer : SeqBase, ISequence
    {

        // Module내 사용하는 축 정의
        private EAx _axX = EAx.DRYER_X;           // Dryer Pusher X축
        private EAx _axZ = EAx.DRYER_Z;            // Dryer Z축
        private EAx _axR = EAx.DRYER_R;            // Dryer Rotate R축
        private EAx _axSR = EAx.DRYER_SR;           // Dryer Swing R축

        private IoUnit _ioDryShutter;               // Dryer Shutter L/R
        private IoUnit _ioDryGuide;                 // Dryer Guide L/R



        public SeqDryer(ESequence seq)
        {
            _seq = seq;
            _part = "Dryer";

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
            // 연계된 Sequence module과의 작업을 위해 참조 포인터 초기화

            // Dryer 부분
            _ioDryShutter = IoUnitManager.Get(EIoUnitID.DRYER_SHUTTER);          // Dryer Shutter L/R
            _ioDryGuide = IoUnitManager.Get(EIoUnitID.DRYER_GUIDE);              // Dryer Guide L/R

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

        // == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == ==



        // 현재 Module에 제품 데이터가 존재하는가 ?
        public bool Check_StripExist()
        {
            // if ( Data가 존재하는가 ? )
            bool bData = true;

            return bData;
        }


        /// <summary>
        /// Swing 축이 안전한 대기 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_SwingWaitPos()
        {
            return _IsStop(_axSR, PosSystem.Handler.Dry_Wait_SR);
        }


        /// <summary>
        /// Z 축이 안전한 대기 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_ZWaitPos()
        {
            return _IsStop(_axZ, PosSystem.Handler.Dry_Wait_Z);
        }


        /// <summary>
        /// Pusher X 축이 안전한 대기 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_PusherWaitPos()
        {
            return _IsStop(_axX, PosSystem.Handler.Dry_Wait_X);
        }


        /// <summary>
        /// Dryer Rail Out 센서 감지가 되고 있는가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_OutDetect()
        {

            // X_DRY_PUSHER_OVERLOAD = 1104,     // [A] Dry Overload Check
            return _io.Get((int)EIo.X_DRY_OUT_CHECK);   // = 1105,     // [A] Dry Out Check);
        }


        /// <summary>
        /// Dryer Pusher의 Overload 센서가 감지가 되고 있는가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_PusherOverload()
        {
            return _io.Get((int)EIo.X_DRY_PUSHER_OVERLOAD); // = 1104,     // [A] Dry Overload Check
        }


        // Pickup Guide가 Open 상태인지 Close상태인지 조사한다.
        public bool Check_GuideOpen(bool bOpen)
        {
            // 현재 Open 상태인지 여부
            return _ioDryGuide.Get(bOpen); 
        }


        // Dryer Shutter가 Open 상태인지 Close상태인지 조사한다.
        public bool Check_ShutterOpen(bool bOpen)
        {
            // 현재 Open 상태인지 여부
            return _ioDryShutter.Get(bOpen);
        }

    }
}

using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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
        private EAx _axConvR = EAx.OUT_CONV_R1;     // Out Conveyor R 축

        private IoUnit _ioDryShutter;               // Dryer Shutter L/R
        private IoUnit _ioDryGuide;                 // Dryer Guide L/R

        // 연계된  module 참조용
        private SeqOutConv _pSeqOutConv;             // Out-Conveyor 참조용


        private bool _bDirFlag = false;             // Swing 왕복 운동시 현재 진행중인 방향, false:초기위치, true:1회 수행후 완료 위치
        private Stopwatch _tmrMove = new Stopwatch();       // Move 제한 시간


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

            // Conveyor 관련 추가
            _timerAxes.Add(_axConvR, new SwTimer());
            _pos.Add(_axConvR, 0);
            _axisReached.Add(_axConvR, false);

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

            _pSeqOutConv = (SeqOutConv)SeqManager.GetSeq(ESequence.OUTCONV);             // Out-Conveyor 참조용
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


        /// <summary>
        /// Out Conveyor 진입 감지 센서 감지 조회
        /// </summary>
        /// <returns>true : 감지됨,  false:미감지</returns>
        public bool Check_ConveyorInDetect()
        {
            //if (Data.IsDryRun)          // DryRun mode인경우 처리
            //{
            //    return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 그 존재 여부를 Gripper 자재 감지센서로 사용한다.
            //}

            // In sensor
            return _io.Get((int)EIo.X_OUTCONV_IN);      // = 1112,     // [A] Out Buffer Conveyer In Check
        }


        /// <summary>
        /// Out Conveyor 진입 완료 감지 센서 감지 조회
        /// </summary>
        /// <returns>true : 감지됨,  false:미감지</returns>
        public bool Check_ConveyorOutDetect()
        {
            //if (Data.IsDryRun)          // DryRun mode인경우 처리
            //{
            //    return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 그 존재 여부를 Gripper 자재 감지센서로 사용한다.
            //}

            // In sensor
            return _io.Get((int)EIo.X_OUTCONV_ARRIVE);      // = 1113,     // [A] Out Buffer Conveyer ARRIVE Check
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


        /// <summary>
        /// Picker 대기 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_WaitPosition()
        {
            // Dryer의 모든 축이 대기 위치인가 ?
            return _IsStop(_axX, PosSystem.Handler.Dry_Wait_X) && _IsStop(_axZ, PosSystem.Handler.Dry_Wait_Z)
                && _IsStop(_axR, PosSystem.Handler.Dry_Wait_R) && _IsStop(_axSR, PosSystem.Handler.Dry_Wait_SR);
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
        /// Dryer Shutter ON/OFF 동작 
        /// </summary>
        /// <param name="act">true:Open,  false:Close</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_Shutter(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.DRYER_SHUTTER, act, bCheckAlarm, act ? EErr.DRYER_SHUTTER_OPEN_ERROR : EErr.DRYER_SHUTTER_CLOSE_ERROR, $"Dryer Shutter ({act})");
        }


        /// <summary>
        /// Dryer Guider ON/OFF 동작 
        /// </summary>
        /// <param name="act">true:Open,  false:Close</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_Guide(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.DRYER_GUIDE, act, bCheckAlarm, act ? EErr.DRYER_GUIDE_OPEN_ERROR : EErr.DRYER_GUIDE_CLOSE_ERROR, $"Dryer Guide ({act})");
        }

    }
}

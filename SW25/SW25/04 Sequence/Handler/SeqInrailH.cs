using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;


// In Rail Handler class

namespace SW25.Sequence
{
    public partial class SeqInRail : SeqBase, ISequence
    {

        // Module내 사용하는 축 정의
        private EAx _axY        = EAx.IN_RAIL_Y;        // In rail 자재 폭 조절 Y축
        private EAx _axX        = EAx.IN_RAIL_X;        // In Rail Feeder X축
        private EAx _axZ        = EAx.IN_RAIL_Z;        // In Rail Lifter Z축
        private EAx _axConvR    = EAx.IN_CONV_R1;       // In Conveyor R축 축
        private EAx _axConvBY   = EAx.IN_CONV_BY;       // In Conveyor Barcode Y축

        private IoUnit _ioGripper;                  // Gripper Clamp IO Unit
        private IoUnit _ioCleaner;                  // Gripper에 장착된 진공 Cleaner IO Unit
        private IoUnit _ioLifterVacuum;   // Lifter plate vacuum 흡착
        private IoUnit _ioLifterEject;     // Lifter plate vacuum 파기

        private Stopwatch _tmrIOAct = new Stopwatch();        // IO Unit들의 동작 timeout 측정용

        // 전/후 Sequence Module pointer
        private SeqInConv _pSeqInConv;
        private SeqPicker1 _pSeqPicker1;


        ///// <summary>
        /////  IO 유닛 상태 변화 추적용
        ///// </summary>
        //private readonly Dictionary<EIoUnitID, EIoUnitStatus> _ioLast = new Dictionary<EIoUnitID, EIoUnitStatus>();


        public SeqInRail(ESequence seq)
        {
            _seq = seq;
            _part = "InRail";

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

            // BCR 관련 축 추가
            _timerAxes.Add(_axConvBY, new SwTimer());
            _pos.Add(_axConvBY, 0);
            _axisReached.Add(_axConvBY, false);

            // 시퀀스 관련 초기화
            _Null();
        }


        // 각종 변수 초기화
        public void Initialize()
        {
            // 사용중인 IO Unit 지정
            _ioGripper = IoUnitManager.Get(EIoUnitID.INRAIL_GRIPPER);       // Gripper Clamp IO Unit
            _ioLifterVacuum = IoUnitManager.Get(EIoUnitID.INRAIL_VACUUM);   // Lifter plate vacuum 흡착
            _ioLifterEject = IoUnitManager.Get(EIoUnitID.INRAIL_EJECT);     // Lifter plate vacuum 파기
            _ioCleaner = IoUnitManager.Get(EIoUnitID.INRAIL_CLEAN);         // Gripper Cleaner IO Unit

            // 연계된 Sequence module과의 작업을 위해 참조 포인터 초기화
            _pSeqInConv = (SeqInConv)SeqManager.GetSeq(ESequence.INCONV);       // In-Conveyor 참조용
            _pSeqPicker1 = (SeqPicker1)SeqManager.GetSeq(ESequence.PICKER1);    // Picker1 참조용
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



        // IO관련 함수


        /// <summary>
        /// 진입 감지 센서 감지 조회
        /// </summary>
        /// <returns>true : 감지됨,  false:미감지</returns>
        public bool Check_InDetect()
        {
            if (Data.IsDryRun)          // DryRun mode인경우 처리
            {
                return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 그 존재 여부를 Gripper 자재 감지센서로 사용한다.
            }

            // In sensor
            return _io.Get((int)EIo.X_INRAIL_IN_CHECK);
        }


        /// <summary>
        /// 자재가 Rail 안쪽에 위치하는지 감지 센서 조회
        /// </summary>
        /// <returns>true : 감지됨,  false:미감지</returns>
        public bool Check_OnRailDetect()
        {
            if (Data.IsDryRun)          // DryRun mode인경우 처리
            {
                return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 그 존재 여부를 Gripper 자재 감지센서로 사용한다.
            }

            return _io.Get((int)EIo.X_INRAIL_ON_CHECK);
        }


        /// <summary>
        /// Gripper 자재 감지 센서 감지 조회
        /// </summary>
        /// <returns>true : 감지됨,  false:미감지</returns>
        public bool Check_GripperDetect()
        {
            if (Data.IsDryRun)          // DryRun mode인경우 처리
            {
                return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 그 존재 여부를 Gripper 자재 감지센서로 사용한다.
            }

            // In sensor
            return _io.Get((int)EIo.X_INRAIL_GRIP_IN);
        }


        /// <summary>
        /// 진공 흡착중인지 조회
        /// </summary>
        /// <returns>true : 감지됨,  false:미감지</returns>
        public bool Check_Vacuum()
        {

            return _io.Get((int)EIo.X_INRAIL_VACUUM);
        }


        /// <summary>
        /// Gripper의 Clamp 혹은 Unclamp 동작 완료 여부 확인
        /// </summary>
        /// <param name="bClamp">true:Clamp, false:Unclamp </param>
        /// <returns>true:정상 종료, false:아직 완료되지 않음</returns>                
        public bool Check_GripperClamp(bool bClamp)
        {
            // if (Data.IsVirtual) { return false; }

            return _ioGripper.Get(bClamp);                 // Clamp/Unclamp 완료 여부 회신
        }


        /// <summary>
        /// Gripper의 위치가 Loading을 대기하는 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_WaitPosition()
        {
            // Gripper X축과 Lifter Z축의 위치가 대기 위치인가 ?
            return _IsStop(_axX, PosSystem.Handler.InRail_Wait_X) && _IsStop(_axX, PosSystem.Handler.InRail_Wait_Z);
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
        /// Gripper Clamp 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_GripperClamp(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.INRAIL_GRIPPER, act, bCheckAlarm, act ? EErr.IN_RAIL_GRIPPER_CLAMP_ERROR : EErr.IN_RAIL_GRIPPER_UNCLAMP_ERROR, $"Gripper Clamp({act})");

            //EIoUnitStatus nState = _ioGripper.Set(act);         // IO Unit 수행 지령 및 완료 조회
            //if (nState == EIoUnitStatus.DONE)                 // 동작이 완료 되었다면 true
            //{
            //    return true;
            //}
            //if (nState == EIoUnitStatus.ERROR)                  // Timeout이 발생하였다면 
            //{
            //    // Alarm을 발생시키라고 지정되었다면,
            //    if (bCheckAlarm)
            //    {
            //        _Error(act ? EErr.IN_RAIL_GRIPPER_CLAMP_ERROR : EErr.IN_RAIL_GRIPPER_UNCLAMP_ERROR);    // In Rail의 Gripper Clamp/UnClamp 동작 실패
            //    }
            //}
            //return false;
        }

         
        /// <summary>
        /// Lifter Plate 진공 흡착/파기 동작
        /// </summary>
        /// <param name="act">ON/OFF</param>
        /// <returns></returns>
        private bool _Func_LifterVacuum(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.INRAIL_VACUUM, act, bCheckAlarm, act ? EErr.IN_RAIL_LIFTER_VACUUM_ON_ERROR : EErr.IN_RAIL_LIFTER_VACUUM_OFF_ERROR, $"Lifter Vacuum({act})");

            //EIoUnitStatus nState = _ioLifterVacuum.Set(act);         // IO Unit 수행 지령 및 완료 조회
            //if (nState == EIoUnitStatus.DONE)                 // 동작이 완료 되었다면 true
            //{
            //    return true;
            //}
            //if (nState == EIoUnitStatus.ERROR)                  // Timeout이 발생하였다면 
            //{
            //    // Alarm을 발생시키라고 지정되었다면,
            //    if (bCheckAlarm)
            //    {
            //        _Error(act ? EErr.IN_RAIL_GRIPPER_CLAMP_ERROR : EErr.IN_RAIL_GRIPPER_UNCLAMP_ERROR);    // In Rail의 Gripper Clamp/UnClamp 동작 실패
            //    }
            //}
            //return false;
        }



        // Cleaner 동작을 지령한다.
        private void _Func_CleanerOn(bool act)
        {
            _ioCleaner.Set(act);         // IO Unit 수행 지령 
        }
    }
}

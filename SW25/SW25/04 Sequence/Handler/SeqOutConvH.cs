using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

// Out Conveyor handler class

namespace SW25.Sequence
{
    public partial class SeqOutConv : SeqBase, ISequence
    {
        // Module내 사용하는 축 정의
        private EAx _axY1 = EAx.OUT_CONV_Y1;          // Y1 : Conveyor 폭 조절 출
        private EAx _axY2 = EAx.OUT_CONV_Y2;          // Y2 : Conveyor 위치 Shift 이동 축
        private EAx _axR1 = EAx.OUT_CONV_R1;          // R1 : Conveyor 회전 Master 축

        private Stopwatch _tmrLoading = new Stopwatch();        // 자재 받을때 Arrive 센서가 감지될때가지 Conveyor가동 제한 시간


        public SeqOutConv(ESequence seq)
        {
            _seq = seq;
            _part = "OutConveyor";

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



        // IO 동작/체크 함수

        /// <summary>
        /// Conveyor 진입 감지 센서 감지 조회
        /// </summary>
        /// <returns>true : 감지됨,  false: 미감지</returns>
        public bool Check_InDetect()
        {
            // if (Data.IsVirtual) { return false; }

            // In sensor
            return _io.Get((int)EIo.X_OUTCONV_IN);
        }


        /// <summary>
        /// Conveyor의 Arrive 센서가 감지되는지 조회한다. 진입 완료
        /// </summary>
        /// <returns>true : 감지됨,  false: 미감지</returns>
        public bool Check_ArriveDetect()
        {
            // if (Data.IsVirtual) { return false; }

            // Arrive sensor
            return _io.Get((int)EIo.X_OUTCONV_ARRIVE);
        }


        /// <summary>
        /// Rail의 위치가 Loading을 대기하는 Dryer 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_WaitPosition()
        {
            return _IsStop(_axY2, PosSystem.Handler.OutConv_Wait_Y2);        // Rail의 위치 체크
        }

        /// <summary>
        /// Rail의 위치가 당음 설비로 Unloading하는 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_UnloadPosition()
        {
            return _IsStop(_axY2, PosSystem.Handler.OutConv_OutPass_Y2);        // Rail의 위치 체크
        }



    }
}

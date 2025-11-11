using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;


// In Conveyor handler class

namespace SW25.Sequence
{
	//// In Conveyor에서 Rail Y축이 이동하는 좌표
	//public enum EPosInConvRail
	//{
	//	Wait,				// 대기상태, 이전에 위치한 설비로부터 제품을 기다리는 상태
	//	ToInRail,			// 자재를 InRail로 투입하기 위한 위치
	//}

	//// 자재 투입 및 공급용 회전 R1, R2축의 이동 관련
	//public enum EPosInConvFeed
 //   {
	//	Loading,			// 이전 설비로부터 Conveyor를 통해 투입을 받는 동작, 투입 위치 센서가 감지될때까지 동작한다.
	//	Unloading,			// In-Rail로 제품을 넘겨주는 동작, In-Rail의 Gripper에 제품이 감지되면 정지한다.
	//	SendOut,			// In-Rail이 Gripper로 당겨가는 동안 동일 속도로 제품을 흘려보내준다.
 //   }

	//// Y축을 이용한 Barcode 읽기 동작
	//public enum EPosInConvBCR
 //   {
	//	Wait,				// 대기위치
	//	Read,				// 바코드 읽는 위치
 //   }





	public partial class SeqInConv : SeqBase, ISequence
    {
        // Module내 사용하는 축 정의
        private EAx _axY1 = EAx.IN_CONV_Y1;          // Y1 : Conveyor 폭 조절 출
        private EAx _axY2 = EAx.IN_CONV_Y2;          // Y2 : Conveyor 위치 Shift 이동 축
        private EAx _axR1 = EAx.IN_CONV_R1;          // R1 : Conveyor 회전 Master 축
        // private EAx _axR2 = EAx.IN_CONV_R2;       // R2 : Conveyor 회전 Slave 축
        private EAx _axBY = EAx.IN_CONV_BY;          // BY : BCR 이동 Y축

        private Stopwatch _tmrLoading = new Stopwatch();        // 자재 받을때 Arrive 센서가 감지될때가지 Conveyor가동 제한 시간
        // private Stopwatch _tmrUnloading = new Stopwatch();      // 자재를 전달할 때, InRail Gripper 자재감지 센서가 감지될때가지 Conveyor가동 제한 시간

        private EVisionResult _BCRReasult = EVisionResult.NONE;     // Barcode Reading 결과

        // 연계된  module 참조용
        private SeqInRail _pSeqInRail;              // InRail 참조용


        //// Loading 관련
        //private bool _EnableLoadingFlag = false;        // Upper 물류가 loading 가능하다는 Signal 
        //public void SetEnablLoading(bool bFlag) => _EnableLoadingFlag = bFlag;      // Flag 지정


        //// UnLoading 관련
        //private bool _EnableUnLoadingFlag = false;        // InRail에서 Unloading 가능하다는 Signal 
        //public void SetEnablUnLoading(bool bFlag) => _EnableUnLoadingFlag = bFlag;      // Flag 지정



        public SeqInConv(ESequence seq)
        {
            _seq = seq;
            _part = "InConveyor";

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

            _pSeqInRail = (SeqInRail)SeqManager.GetSeq(ESequence.INRAIL);              // InRail 참조용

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
            return _io.Get((int)EIo.X_INCONV_IN);
        }


        /// <summary>
        /// Conveyor의 Arrive 센서가 감지되는지 조회한다.
        /// </summary>
        /// <returns>true : 감지됨,  false: 미감지</returns>
        public bool Check_ArriveDetect()
        {
            // if (Data.IsVirtual) { return false; }

            // Arrive sensor
            return _io.Get((int)EIo.X_INCONV_ARRIVE);
        }




        /// <summary>
        /// InRail Gripper 자재 감지 센서 감지 조회
        /// </summary>
        /// <returns>true : 감지됨,  false: 미감지</returns>
        public bool Check_GripperDetect()
        {
            // if (Data.IsVirtual) { return false; }

            // Gripper In sensor
            return _io.Get((int)EIo.X_INRAIL_GRIP_IN);  // = 1065,     // [A] Inrail Gripper In Check
        }



        // 기타 함수


        /// <summary>
        /// Barcode를 읽도록 지령한다. 
        /// </summary>
        /// <returns></returns>
        public bool Send_BarcodeRead()
        {
            _BCRReasult = EVisionResult.Run;     // Barcode Reading 결과
            return true;
        }

        /// <summary>
        /// barcode 읽기 데이터가 수신되었는가 ?
        /// </summary>
        /// <returns>0:동작전, 1:응답 미수신, 2:Read OK, 3:Read NG</returns>
        public EVisionResult Check_BarcodeRead()
        {
            if (Data.IsVirtual)
            {
                _BCRReasult = EVisionResult.OK;     // Barcode Reading 결과를 OK로 지정한다.
            }

            return _BCRReasult;           // 정상적으로 바코드를 읽었는가 ?
        }



        /// <summary>
        /// Rail의 위치가 Loading을 대기하는 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_WaitPosition()
        {
            return _IsStop(_axY2, PosSystem.Handler.InConv_Wait_Y2);        // Rail의 위치 체크
        }

        /// <summary>
        /// Rail의 위치가 InRail로 Unloading하는 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_InRailPosition()
        {
            return _IsStop(_axY2, PosSystem.Handler.InConv_InRail_Y2);        // Rail의 위치 체크
        }


        /// <summary>
        /// SMEMA를 통하여 Upper 에서 제품을 Loading할 수 있는지 여부 check
        /// </summary>
        /// <returns></returns>
        public bool Check_EnableLoading()
        {
            return _LoadingFlag;
        }

        /// <summary>
        /// SMEMA를 통하여 Upper 에서 제품을 Loading할 수 있는지 여부 check
        /// </summary>
        /// <returns></returns>
        public bool Check_EnableUnloading()
        {
            return _UnloadingFlag;
        }

    }
}

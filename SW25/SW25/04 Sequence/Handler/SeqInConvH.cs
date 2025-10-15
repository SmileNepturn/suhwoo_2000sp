using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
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
        public SeqInConv(ESequence seq)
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



		// IO 동작 함수

        // 기타 함수
        

	}
}

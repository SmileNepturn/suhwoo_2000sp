using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;


// Picker 2 : Unload Pick and Place

namespace SW25.Sequence
{
    public partial class SeqPicker2 : SeqBase, ISequence
    {
        // Module내 사용하는 축 정의
        private EAx _axX = EAx.PICKER2_X;          // Picker 2 X축
        private EAx _axZ = EAx.PICKER2_Z;          // Picker 2 Z축
        private EAx _axR = EAx.PICKER2_R;          // Picker 2 R축
        private EAx _axDryZ = EAx.DRYER_Z;         // Dryer Z축

        // IO Unit 
        private IoUnit _ioPickerVacuum;             // Pickker 1 진공 흡착
        private IoUnit _ioPickerEject;              // Pickker 1 진공 파기

        private IoUnit _ioStage1Vacuum;             // Stage1 Table vacuum 흡착
        private IoUnit _ioStage1Eject;              // Stage1 Table vacuum 파기
        private IoUnit _ioStage1Water;              // Stage1 Table Water 배출
        private IoUnit _ioStage2Vacuum;             // Stage2 Table vacuum 흡착
        private IoUnit _ioStage2Eject;              // Stage2 Table vacuum 파기
        private IoUnit _ioStage2Water;              // Stage2 Table Water 배출

        private IoUnit _ioBTCleanSwing;             // Bottom Cleaner Swing
        private IoUnit _ioBTCleanAir;               // Picker 2 Bottom Cleaning Air
        private IoUnit _ioBTCleanWater;             // Picker 2 Bottom Cleaning Swing Water
        private IoUnit _ioSponge;                   // Picker 2 Bottom Clean Sponge Water

        // Dryer 부분
        private IoUnit _ioDryShutter;               // Dryer Shutter L/R
        private IoUnit _ioDryGuide;                 // Dryer Guide L/R



        private double _dbPosX = 0;                 // X축 목표 위치
        private double _dbPosZ = 0;                 // Z축 목표 위치
        private double _dbPosR = 0;                 // R축 목표 위치
        private double _dbPosEndX = 0;              // X축 기능 종료 위치 - Sponge Clean

        private Stopwatch _tmrVacuum = new Stopwatch();     // 자재 진공 흡착과 파기 제한 시간
        private Stopwatch _tmrAction = new Stopwatch();     // 동작완료 제한 시간

        private int _nPickupStage = 0;              // Pickup 작업을 진행중인 대상 Stage
        private int _nPlaceStage = 0;               // Place 작업을 진행중인 대상 Stage
        private ESpongeType _nSpongeType = 0;       // Sponge를 통한 clean 작업의 종류
        private EDryerCheckType _nCheckType = 0;    // IV를 통한 Vision check 종류
        private int _nCleanCount = 0;               // Sponge Clean Count
        private bool _bDirFlag = false;             // Clean 왕복 운동시 현재 진행중인 방향, false:초기위치, true:1회 수행후 완료 위치

        private bool _NeedAfterCheck = false;       // Dryer에 제품을 내려놓은 뒤 Vision check가 필요한 상황인가 ?
        private bool _NeedPickerClean = false;      // Dryer에 제품을 내려놓은 뒤 Picker Clean이 필요한 상태인가 ?, Empty 상태일때 수행 CHeck



        // 연계된  module 참조용
        private SeqDryer _pSeqDryer;              // Dryer 참조용
        private SeqStage _pSeqStage1;               // Stage 1
        private SeqStage _pSeqStage2;               // Stage 2
        private SeqPicker1 _pSeqPicker1;            // Picker1
        private SeqStage _pTargetStage;             // Pickup / Place의 대상이되는 Stage       

        private EErr _LastError = EErr.NONE;        // 마지막으로 발생된 오류
        private string _LastErrorMsg = "";          // 마지막으로 발생된 오류의 상세 내용


        public SeqPicker2(ESequence seq)
        {
            _seq = seq;
            _part = "Picker2";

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
            _myStripData = StripMgr.GetStripData((int)_seq);

            _ioPickerVacuum = IoUnitManager.Get(EIoUnitID.PICKER2_VACUUM);      // Pickker 2 진공 흡착
            _ioPickerEject = IoUnitManager.Get(EIoUnitID.PICKER2_EJECT);        // Pickker 2 진공 파기
            _ioBTCleanSwing = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_SWING);   // Picker 2 Bottom Cleaner Swing Cylinder
            _ioBTCleanAir = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_AIR);       // Picker 2 Bottom Cleaning Air
            _ioBTCleanWater = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_WATER);   // Picker 2 Bottom Cleaning Swing Water
            _ioSponge = IoUnitManager.Get(EIoUnitID.PICKER2_BTM_SPONGE);        // Picker 2 Bottom Clean Sponge Water


            // Dryer 부분
            _ioDryShutter = IoUnitManager.Get(EIoUnitID.DRYER_SHUTTER);          // Dryer Shutter L/R
            _ioDryGuide = IoUnitManager.Get(EIoUnitID.DRYER_GUIDE);              // Dryer Guide L/R



            _ioStage1Water = IoUnitManager.Get(EIoUnitID.TABLE1_WATER);         // Stage1 Table Water 배출
            _ioStage1Vacuum = IoUnitManager.Get(EIoUnitID.TABLE1_VACCUM);       // Stage1 Table vacuum 흡착
            _ioStage1Eject = IoUnitManager.Get(EIoUnitID.TABLE1_EJECT);         // Stage1 Table vacuum 파기
            _ioStage2Water = IoUnitManager.Get(EIoUnitID.TABLE2_WATER);         // Stage1 Table Water 배출
            _ioStage2Vacuum = IoUnitManager.Get(EIoUnitID.TABLE2_VACCUM);       // Stage2 Table vacuum 흡착
            _ioStage2Eject = IoUnitManager.Get(EIoUnitID.TABLE2_EJECT);         // Stage2 Table vacuum 파기

            // 연계된 Sequence module과의 작업을 위해 참조 포인터 초기화
            _pSeqDryer = (SeqDryer)SeqManager.GetSeq(ESequence.DRYER);          // Dryer 참조용
            _pSeqStage1 = (SeqStage)SeqManager.GetSeq(ESequence.STAGE1);        // Stage 1
            _pSeqStage2 = (SeqStage)SeqManager.GetSeq(ESequence.STAGE2);        // Stage 2
            _pSeqPicker1 = (SeqPicker1)SeqManager.GetSeq(ESequence.PICKER1);    // Picker1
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

        // 현재 Module에 제품 데이터가 존재하는가 ?
        public bool Check_StripExist(bool bWithVac = false)
        {
            // if ( Data가 존재하는가 ? )
            bool bData = true;

            if (bWithVac)
            {
                if (Data.IsDryRun)          // DryRun mode인경우 처리
                {
                    return bData == _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면
                }

                return bData == _io.Get((int)EIo.X_PICKER2_VACUUM);
            }

            return bData;
        }


        /// <summary>
        /// 진공 흡착중인지 조회
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_Vacuum()
        {
            if (Data.IsDryRun)          // DryRun mode인경우 처리
            {
                return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 
            }


            return _io.Get((int)EIo.X_PICKER2_VACUUM);
        }


        /// <summary>
        /// Table에 진공이 형성되었는지 조회
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_StageVacuum(int nStage)
        {
            if (Data.IsDryRun)          // DryRun mode인경우 처리
            {
                return _DryRunStrip;    // DryRun mode에서 Strip이 존재한다면 
            }

            if (nStage == Globals.STAGE_1)
            {
                return _io.Get((int)EIo.X_STAGE1_TABLE_VACUUM);
            }

            return _io.Get((int)EIo.X_STAGE2_TABLE_VACUUM);
        }


        /// <summary>
        /// Load cell Normal 감지를 체크한다.
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_LoadCellNormal()
        {
            return _io.Get((int)EIo.X_PICKER2_LOADCELL_NORMAL);     //  = 1129,     // [A] Picker-L Loadcell Normal Check
        }

        /// <summary>
        /// Load cell High 과압 감지를 체크한다.
        /// </summary>
        /// <returns>true:감지됨,  false:미감지</returns>
        public bool Check_LoadCellHigh()
        {
            return _io.Get((int)EIo.X_PICKER2_LOADCELL_HIGH);       // = 1130,     // [A] Picker-L Loadcell High Check
        }


        /// <summary>
        /// IV로 부터 응답이 수신되었는가 ?
        /// </summary>
        /// <param name="nIdx">IV Camera Index, 0 or 1</param>
        /// <returns>true:실행 응답이 수신되었음,     false:아직 응답이 수신되지 않음</returns>
        public bool Check_IV_Response(int nIdx)
        {
            if (nIdx == 0)
            {
                return !_io.Get((int)EIo.X_PICKER2_IV_1_BUY) && (_io.Get((int)EIo.X_PICKER2_IV_1_OK) || _io.Get((int)EIo.X_PICKER2_IV_1_ERROR));
            }

            return !_io.Get((int)EIo.X_PICKER2_IV_2_BUY) && (_io.Get((int)EIo.X_PICKER2_IV_2_OK) || _io.Get((int)EIo.X_PICKER2_IV_2_ERROR));
        }

        /// <summary>
        /// IV Camera가 검사 처리중인가 ?
        /// </summary>
        /// <param name="nIdx">IV Camera Index, 0 or 1, -1:둘 중 하나라도 Busy 상태인가?</param>
        /// <returns>true:검사 처리중 ,     false:처리 종료</returns>
        public bool Check_IV_Busy(int nIdx=-1)
        {
            if (nIdx < 0 )
            {
                return _io.Get((int)EIo.X_PICKER2_IV_1_BUY) || _io.Get((int)EIo.X_PICKER2_IV_2_BUY);
            }
            else if (nIdx == 0)
            {
                return _io.Get((int)EIo.X_PICKER2_IV_1_BUY);
            }

            return _io.Get((int)EIo.X_PICKER2_IV_2_BUY);
        }


        /// <summary>
        /// IV Camera가 검사 결과가 OK 인가 ?
        /// </summary>
        /// <param name="nIdx">IV Camera Index, 0 or 1, -1:둘 중 모두 OK 상태인가?</param>
        /// <returns>true:2개 모두 OK ,     false:1개 모두 OK가 아니다</returns>
        public bool Check_IV_OK(int nIdx = -1)
        {
            if (nIdx < 0)
            {
                // 2개 모두 OK인가 ?
                return _io.Get((int)EIo.X_PICKER2_IV_1_OK) && _io.Get((int)EIo.X_PICKER2_IV_2_OK);
            }
            else if (nIdx == 0)
            {
                return _io.Get((int)EIo.X_PICKER2_IV_1_OK);
            }

            return _io.Get((int)EIo.X_PICKER2_IV_2_OK);
        }



        /// <summary>
        /// IV Camera가 검사 결과가 Error 인가 ?
        /// </summary>
        /// <param name="nIdx">IV Camera Index, 0 or 1, -1:둘 중 하나라도 Error 상태인가?</param>
        /// <returns>true:2개중 한개라도 Error ,     false:1개 모두 Error가 아니다</returns>
        public bool Check_IV_Error(int nIdx = -1)
        {
            if (nIdx < 0)
            {
                // 2개 모두 OK인가 ?
                return _io.Get((int)EIo.X_PICKER2_IV_1_ERROR) || _io.Get((int)EIo.X_PICKER2_IV_2_ERROR);
            }
            else if (nIdx == 0)
            {
                return _io.Get((int)EIo.X_PICKER2_IV_1_ERROR);
            }

            return _io.Get((int)EIo.X_PICKER2_IV_2_ERROR);
        }


        /// <summary>
        /// IV Camera의 기능을 설정한다.
        /// </summary>
        /// <param name="nType">Exist:제품 존재여부, Front:앞쪽 Place 확인, Rear:뒷쪽 Place 확인</param>
        public void Set_IV_Program(EIVProgramType nType)
        {
            if (nType == EIVProgramType.Exist)         // 제품 존재여부
            {
                _io.Set((int)EIo.Y_PICKER2_IV1_PG0_EXIST, true);    // = 10123,        //Y17B    [A] Picker 2 IV-1 VISION PROG0 EXIST CHK
                _io.Set((int)EIo.Y_PICKER2_IV1_PG1_PLACE, false);   // = 10121,        //Y179    [A] Picker 2 IV-1 VISION PROG1 PLACE CHK#1
                _io.Set((int)EIo.Y_PICKER2_IV1_PG2_PLACE, false);   // = 10122,        //Y17A    [A] Picker 2 IV-1 VISION PROG2 PLACE CHK#2
            }
            else if (nType == EIVProgramType.Rear)     // 자재를 Dryer에 내려놓은 후 자재 뒤쪽 체크를 위한 검사 프로그램
            {
                _io.Set((int)EIo.Y_PICKER2_IV1_PG0_EXIST, false);   // = 10123,        //Y17B    [A] Picker 2 IV-1 VISION PROG0 EXIST CHK
                _io.Set((int)EIo.Y_PICKER2_IV1_PG1_PLACE, false);    // = 10121,        //Y179    [A] Picker 2 IV-1 VISION PROG1 PLACE CHK#1
                _io.Set((int)EIo.Y_PICKER2_IV1_PG2_PLACE, true);   // = 10122,        //Y17A    [A] Picker 2 IV-1 VISION PROG2 PLACE CHK#2
            }
            else // if (nType == EDryerCheckType.Front)     // 자재를 Dryer에 내려놓은 후 자재 앞쪽 체크를 위한 검사 프로그램
            {
                _io.Set((int)EIo.Y_PICKER2_IV1_PG0_EXIST, false);   // = 10123,        //Y17B    [A] Picker 2 IV-1 VISION PROG0 EXIST CHK
                _io.Set((int)EIo.Y_PICKER2_IV1_PG1_PLACE, true);    // = 10121,        //Y179    [A] Picker 2 IV-1 VISION PROG1 PLACE CHK#1
                _io.Set((int)EIo.Y_PICKER2_IV1_PG2_PLACE, false);   // = 10122,        //Y17A    [A] Picker 2 IV-1 VISION PROG2 PLACE CHK#2
            }
        }


        /// <summary>
        /// 지정된 IV Camera의 프로그램 번호를 조회한다.
        /// </summary>
        /// <param name="nType">Exist:제품 존재여부, Front:앞쪽 Place 확인, Rear:뒷쪽 Place 확인</param>
        /// 
        public int Get_IV_Program()
        {
            // EIo.Y_PICKER2_IV1_PG0_EXIST = 10123,        //Y17B    [A] Picker 2 IV-1 VISION PROG0 EXIST CHK
            // EIo.Y_PICKER2_IV1_PG1_PLACE = 10121,        //Y179    [A] Picker 2 IV-1 VISION PROG1 PLACE CHK#1
            // EIo.Y_PICKER2_IV1_PG2_PLACE = 10122,        //Y17A    [A] Picker 2 IV-1 VISION PROG2 PLACE CHK#2

            if ( _io.Get((int)EIo.Y_PICKER2_IV1_PG0_EXIST) && !_io.Get((int)EIo.Y_PICKER2_IV1_PG1_PLACE) && !_io.Get((int)EIo.Y_PICKER2_IV1_PG2_PLACE) )
            {
                return (int)EIVProgramType.Exist;
            }

            if (!_io.Get((int)EIo.Y_PICKER2_IV1_PG0_EXIST) && _io.Get((int)EIo.Y_PICKER2_IV1_PG1_PLACE) && !_io.Get((int)EIo.Y_PICKER2_IV1_PG2_PLACE))
            {
                return (int)EIVProgramType.Front;
            }

            if (!_io.Get((int)EIo.Y_PICKER2_IV1_PG0_EXIST) && !_io.Get((int)EIo.Y_PICKER2_IV1_PG1_PLACE) && _io.Get((int)EIo.Y_PICKER2_IV1_PG2_PLACE))
            {
                return (int)EIVProgramType.Rear;
            }

            return -1;          // 지정 오류
        }


        /// <summary>
        /// IV Camera 동작 지령
        /// </summary>
        /// <param name="bFlag">true:동작 지령, false:초기화</param>
        /// <param name="nIdx">-1:두개 모두 지령, 0:IV_1만 지령, 1:IV_2만 지령</param>
        public void Set_IV_Trigger(bool bFlag, int nIdx = -1)
        {
            if (nIdx < 0 || (nIdx == 0))
                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                   {
                _io.Set((int)EIo.Y_PICKER2_IV1_TRIGGER, bFlag);     // = 10120,        //Y178    [A] Picker 2 IV-1 VISION TRIGGER
            }

            if (nIdx < 0 || (nIdx >= 1))
            {
                _io.Set((int)EIo.Y_PICKER2_IV2_TRIGGER, bFlag);     // = 10124,        //Y17C    [A] Picker 2 IV-2 VISION TRIGGER
            }
        }


        /// <summary>
        /// Picker 대기 위치인가 ?
        /// </summary>
        /// <returns></returns>
        public bool Check_WaitPosition()
        {
            // Picker X축과 Z, R축의 위치가 대기 위치인가 ?
            return _IsStop(_axX, PosSystem.Handler.Picker2_Wait_X) && _IsStop(_axZ, PosSystem.Handler.Picker2_Wait_Z) && _IsStop(_axR, PosSystem.Handler.Picker2_Wait_R);
        }



        // == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == == ==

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
        /// Picker 진공 흡착/파기 동작
        /// </summary>
        /// <param name="act">true:진공흡착,  false:진공파기</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_PickerVacuum(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.PICKER1_VACUUM, act, bCheckAlarm, act ? EErr.PICKER1_VACUUM_ON_ERROR : EErr.PICKER1_VACUUM_OFF_ERROR, $"Picker1 Vacuum({act})");
        }


        /// <summary>
        /// Picker Eject 동작 (빠른 진공 파기용)
        /// </summary>
        /// <param name="act">true:Eject배출,  false:Eject 중지</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_PickerEject(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.PICKER1_EJECT, act, bCheckAlarm, act ? EErr.PICKER1_VACUUM_OFF_ERROR : EErr.PICKER1_VACUUM_OFF_ERROR, $"Picker1 Eject({act})");
        }


        /// <summary>
        /// 지정 Stage의 Talble Vacuum 흡착/파기 동작
        /// </summary>
        /// <param name="act">true:진공흡착,  false:진공파기</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_StageVacuum(int nStage, bool act, bool bCheckAlarm)
        {
            if (nStage == Globals.STAGE_1)
            {
                return _ExecIoUnit(EIoUnitID.TABLE1_VACCUM, act, bCheckAlarm, act ? EErr.STAGE1_TABLE_VACUUM_ERROR : EErr.STAGE1_TABLE_EJECT_TIMEOUT, $"Stage1 Talbe Vacuum({act})");

            }

            return _ExecIoUnit(EIoUnitID.TABLE2_VACCUM, act, bCheckAlarm, act ? EErr.STAGE2_TABLE_VACUUM_ERROR : EErr.STAGE2_TABLE_EJECT_TIMEOUT, $"Stage2 Table Vacuum({act})");
        }

        /// <summary>
        /// 지정 Stage의 Talble Vacuum 파기 동작
        /// </summary>
        /// <param name="act">true:진공흡착,  false:진공파기</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_StageEject(int nStage, bool act, bool bCheckAlarm)
        {
            if (nStage == Globals.STAGE_1)
            {
                return _ExecIoUnit(EIoUnitID.TABLE1_EJECT, act, bCheckAlarm, act ? EErr.STAGE1_TABLE_EJECT_TIMEOUT : EErr.STAGE1_TABLE_EJECT_TIMEOUT, $"Stage1 Talbe Vacuum Break({act})");

            }

            return _ExecIoUnit(EIoUnitID.TABLE2_EJECT, act, bCheckAlarm, act ? EErr.STAGE2_TABLE_EJECT_TIMEOUT : EErr.STAGE2_TABLE_EJECT_TIMEOUT, $"Stage2 Table Vacuum Break ({act})");
        }


        /// <summary>
        /// Dryer Pickup Guide의 Open/Close 제어
        /// </summary>
        /// <param name="act">true:Guide Open,  false:Guide Close</param>
        /// <returns>true:지정한 동작 성공완료,  false:지정한 동작 미완료</returns>
        private bool _Func_DryerGuide(bool act, bool bCheckAlarm)
        {
            return _ExecIoUnit(EIoUnitID.DRYER_GUIDE, act, bCheckAlarm, act ? EErr.DRYER_GUIDE_OPEN_ERROR : EErr.DRYER_GUIDE_CLOSE_ERROR, $"Dryer Pickup Guide ({act})");
        }


    }
}

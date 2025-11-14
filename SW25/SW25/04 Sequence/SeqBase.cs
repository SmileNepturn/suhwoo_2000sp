using SwTools;
using SwTools.IO;
using SwTools.Motion;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;

namespace SW25.Sequence
{
    public enum EDone
    {
        Error = -2,
        Finish = -1,
        Empty = 0,
        Run = 1
    }


    public abstract class SeqBase
    {
        protected const int STEP_START = 10;
        protected const int STEP_READY = 30;
        protected const int STEP_ACTION1 = 100;
        protected const int STEP_ACTION2 = 200;
        protected const int STEP_ACTION3 = 300;
        protected const int STEP_ACTION4 = 400;
        protected const int STEP_LOOP = 600;
        protected const int STEP_SAVE = 800;
        protected const int STEP_EXCEPTION1 = 850;      // 예외처리 동작
        protected const int STEP_EXCEPTION2 = 900;
        protected const int STEP_FINAL = 950;
        protected const int STEP_FINISH = 999;

        protected const int TIMEOUT = 10000;
        protected const int TIMEOUT_HOME = 60000;
        protected const int TIMEOUT_MOVE = 30000;
        protected const int TIMEOUT_SPL = 30000;

        protected delegate void FuncPointer();
        /// <summary>
        /// 다음 워크 함수를 담아두는 함수 포인터
        /// </summary>
        protected FuncPointer _work = null;

        protected FuncPointer _workPre = null;
        /// <summary>
        /// 그라인딩/드레싱/테이블그라인딩 등 복합 동작인경우 동작 끝내고 다시 되돌아 갈곳을 저장하는 변수
        /// </summary>
        protected FuncPointer _workReturn = null;

        protected ESequence _seq;

        public EState State { get; protected set; }

        /// <summary>
        /// 메뉴얼 동작시 수행해야하는 설정된 시퀀스 
        /// NONE로 시작시 오토런
        /// </summary>
        protected EManual _seqSet = EManual.NONE;

        /// <summary>
        /// 사이클 스탭의 번호
        /// </summary>
        protected int _step = 0;
        /// <summary>
        /// 서브 사이클 스탭의 번호
        /// </summary>
        protected int _stepSub = 0;
        /// <summary>
        /// 스탭 도중에 에러 발생시 저장후 정리 시퀀스에서 에러 처리필요
        /// </summary>
        protected EErr _err = EErr.NONE;

        protected string _errTxt = "";

        /// <summary>
        /// 스탭간 타임아웃 체크용
        /// </summary>
        protected SwTimer _tmrStepTimeout = new SwTimer();
        /// <summary>
        /// 스탭간 안정화 용
        /// </summary>
        protected SwTimer _tmrStepDelay = new SwTimer();

        /// <summary>
        /// 축별로 타임아웃 체크를 위한 타이머 맵
        /// </summary>
        protected Dictionary<EAx, SwTimer> _timerAxes;
        /// <summary>
        /// 축별로 이동 포지션 맵
        /// </summary>
        protected Dictionary<EAx, double> _pos;
        /// <summary>
        /// 해당 시퀀스에서 사용하는 축
        /// </summary>
        protected Dictionary<EAx, IAxis> _axes;
        /// <summary>
        /// 축 도달 판단시 로그 1회만 남기기 위한 플레그
        /// </summary>
        protected Dictionary<EAx, bool> _axisReached = new Dictionary<EAx, bool>();

        protected IIoManager _io;

        /// <summary>
        ///  IO 유닛 상태 변화 추적용
        /// </summary>
        protected Dictionary<EIoUnitID, EIoUnitStatus> _ioLast = new Dictionary<EIoUnitID, EIoUnitStatus>();


        // 시퀀스에서 사용하는 Strip Data
        protected CStripData _myStripData;            // 현재 Module에서 가지고 있는 Strip 정보
        protected CStripItem _myStripItem;            // 현재 modul에서 처리중인 Strip 데이터


        /// <summary>
        /// 유닛 함수의 완료 상태
        /// </summary>
        protected EDone _done;

        protected string _part;

        /// <summary>
        /// 텍타임 계산용 스톱워치
        /// </summary>
        protected Stopwatch _timer = new Stopwatch();
        protected Stopwatch _timerSub = new Stopwatch();

        /// <summary>
        /// 서보 진행시 ON/OFF 설정.  true:ON  false:OFF
        /// </summary>
        protected bool _isServo = false;

        /// <summary>
        /// 홈 동작시 무조건 홈을 잡아야하는지 판단.  true:무조건 홈  false:홈이 잡혀있으면 안잡음
        /// </summary>
        protected bool _isReHome = false;

        /// <summary>
        /// Work 내부에서 사용하는 스탭 번호
        /// Work 내부에서 여러 Work를 순차적으로 적용시 필요
        /// </summary>
        protected int _workStep = 0;
        /// <summary>
        /// 반복 동작시 현재 진행 횟수
        /// </summary>
        protected int _index = 0;
        /// <summary>
        /// 반복 동작시 총 진행 횟수
        /// </summary>
        protected int _count = 0;

        /// <summary>
        /// DryRun 진행시 Strip이 있는지 여부 표시
        /// </summary>
        protected bool _DryRunStrip = false;


        // Loading 관련
        protected bool _LoadRequest = false;        // loading 요청 신호
        protected bool _LoadComplete = false;       // loading 완료 신호

        protected bool _UnloadRequest = false;        // Unloading 요청 신호
        protected bool _UnloadComplete = false;       // Unloading 완료 신호

        public void SetLoadRequest(bool bFlag) => _LoadRequest = bFlag;     // Load 요청 지정
        public void SetLoadComplete(bool bFlag) => _LoadComplete = bFlag;   // Load 완료 지정

        public void SetUnloadRequest(bool bFlag) => _UnloadRequest = bFlag;     // Unload 요청 지정
        public void SetUnloadComplete(bool bFlag) => _UnloadComplete = bFlag;   // Unload 완료 지정

        public bool GetLoadRequest() => _LoadRequest;      //  loading 요청 신호 조회
        public bool GetLoadComplete() => _LoadComplete;    //  loading 완료 신호 조회
        public bool GetUnloadRequest() => _UnloadRequest;      //  Unloading 요청 신호 조회
        public bool GetUnloadComplete() => _UnloadComplete;    //  Unloading 완료 신호 조회



        /// <summary>
        /// 동작을 시작하는 함수
        /// 파라메터를 NONE으로 시작하면 오토런
        /// 파라메터를 지정하고 시작하면 메뉴얼런
        /// </summary>
        /// <param name="seq"></param>
        public void Start(EManual seq = EManual.NONE)
        {
            if (State == EState.IDLE)
            {
                if (seq == EManual.NONE)
                {
                    State = EState.AUTO;
                }
                else
                {
                    _seqSet = seq;
                    State = EState.MANUAL;
                }
            }
        }

        public void Stop()
        {
            if (State == EState.AUTO)
            {
                State = EState.ToSTOP;
            }
            else if (State == EState.MANUAL)
            {
                if (_seqSet != EManual.GRD_GRINDING)
                {
                    _step = STEP_FINAL;
                }

                State = EState.ToSTOP;
            }
        }

        public void Reset()
        {
            if (State == EState.ERROR)
            {
                State = EState.IDLE;
            }

            foreach (var axis in _axes.Values)
            {
                axis.SetClear();
            }
        }

        public void Run()
        {
            _Set_InitCycle();

            _ContinuousCheck();

            switch (State)
            {
                default:
                    {
                        _Null();
                        break;
                    }

                case EState.AUTO:
                case EState.MANUAL:
                case EState.INITIAL:
                    {
                        if (_work == null)
                        { _work = _Init_First; }
                        else
                        { _work(); }
                        break;
                    }

                case EState.ERROR:
                    {
                        break;
                    }

                case EState.ToSTOP:
                    {
                        if (_work == null || _done == EDone.Finish)
                        {   // 수행중인 동작이 없거나, 동작이 완료되면 정지
                            _Null();
                        }
                        else if (_seqSet != EManual.NONE)
                        {   // 수행중인 동작이 있으면 마저 수행
                            _work();
                        }
                        else
                        {   // 그외에는 정지
                            _Null();
                        }
                        break;
                    }
            }
        }

        /// <summary>
        /// 상시 체크. 시퀀스에서 계속 체크하며 해당 파트의 특정에러를 감지함
        /// </summary>
        protected abstract void _ContinuousCheck();

        protected abstract void _Error(EAx axis, string txt);

        protected abstract void _Error(EErr err, string txt);

        protected abstract void _Null();

        protected abstract void _EStop();

        protected abstract void _Init_First();

        protected abstract void _Init_Servo();

        protected abstract void _Init_Initial();

        protected abstract void _Init_End();


 
        /// <summary>
        /// 시퀀스 내에서 일반적으로 사용되는 로그
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="level"></param>
        protected abstract void _Log(string msg, ELogLevel level = ELogLevel.INFO);
        /// <summary>
        /// 모션 이동시 저장되는 로그
        /// </summary>
        /// <param name="msg"></param>
        /// <param name="pos"></param>
        protected abstract void _Log(string msg, double pos);

        /// <summary>
        /// Cycle 함수 호출하기 위해 초기화 하는 부분
        /// </summary>
        protected void _Set_InitCycle()
        {
            if (_work == null)
            {
                _workPre = null;
            }
            else if (_work != _workPre)
            {
                _workPre = _work;
                _step = STEP_START;
                _done = EDone.Empty;
            }
        }

        /// <summary>
        /// 타이머의 현재 간격 시간을 스트링으로 반환
        /// </summary>
        /// <param name="isSub">서브 타이머 사용유무</param>
        /// <returns></returns>
        protected string _Get_TactTime(bool isSub = false)
        {
            if (isSub)
            { return $"{_timerSub.Elapsed:hh\\:mm\\:ss\\.ff}"; }
            else
            { return $"{_timer.Elapsed:hh\\:mm\\:ss\\.ff}"; }
        }

        #region Motion

        /// <summary>
        /// 해당 축 타이머 초기화
        /// </summary>
        /// <param name="axis"></param>
        protected void _Init_AxesTimer(EAx axis)
        {
            _timerAxes[axis].Stop();
        }

        /// <summary>
        /// 모션 동작전 타이머 조기화
        /// </summary>
        protected void _Init_AxesTimer()
        {
            foreach (var axis in _axes)
            {
                _Init_AxesTimer(axis.Key);
            }
        }

        /// <summary>
        /// 스테이지 모든 축의 서보상태 설정
        /// </summary>
        /// <param name="val"></param>
        /// <returns>true:설정성공  false:설정실패</returns>
        protected bool _Servo(bool val = true)
        {
            foreach (var axis in _axes)
            {
                _timerAxes[axis.Key].Start(TIMEOUT);
                axis.Value.SetServo(val);

                if (axis.Value.GetServo() != val)
                {
                    if (_timerAxes[axis.Key].Check())
                    {
                        _Error(axis.Key, "ERROR : Servo on/off timeout.");
                    }

                    return false;
                }
            }

            return true;
        }

        /// <summary>
        /// 스테이지 모든 축의 서보상태 점검
        /// </summary>
        /// <param name="val"></param>
        /// <returns>true:확인완료  false:확인실패</returns>
        protected bool _Check_Servo(bool val = true)
        {
            foreach (var axis in _axes)
            {
                if (axis.Value.GetServo() != val)
                { return false; }
            }

            return true;
        }

        /// <summary>
        ///  모든 축의 준비상태 점검
        /// </summary>
        /// <returns>true:확인완료  false:확인실패</returns>
        protected bool _Check_ReadyAxes(bool isHD = true)
        {
            foreach (var axis in _axes)
            {
                string txt = axis.Value.IsReady(isHD, false, false);
                if (txt != Define.SUCCESS)
                {
                    _Error(axis.Key, txt);
                    return false;
                }
            }

            _Log("All axes state ready.");

            return true;
        }


        /// <summary>
        ///  지정 축의 준비상태 점검
        /// </summary>
        /// <returns>true:확인완료  false:확인실패</returns>
        protected bool _Check_ReadyAxis(EAx axis, bool isHD = true)
        {
            // 지정 축이 올바른지 Check
            if (!_axes.ContainsKey(axis))
            {
                _Error(axis, $"ERROR: Do not exist axis {axis}");       // 지정 축이 존재하지 않는다.
                return false;
            }

            // 이동이 가능한 상태인지 체크한다.
            _axes[axis].LastError = _axes[axis].IsReady(isHD, false, false);
            if (_axes[axis].LastError != Define.SUCCESS)
            {
                _Error(axis, _axes[axis].LastError);
                return false;
            }

            return true;
        }

        /// <summary>
        /// 스테이지 모든 축의 홈상태 점검
        /// </summary>
        /// <param name="axis"></param>
        /// <returns>true:확인완료  false:확인실패</returns>
        protected bool _Check_HomeFlag()
        {
            foreach (var axis in _axes)
            {
                if (!axis.Value.GetUse())
                { continue; }

                if (!axis.Value.GetHomeDone())
                { return false; }
            }

            return true;
        }

        protected void _MoveF(EAx axis, double pos)
        {
            _pos[axis] = pos;

            // 지정 위치로 이동 지령
            _axes[axis].LastError = _axes[axis].MoveAbsF(pos);
            if (_axes[axis].LastError != Define.SUCCESS)
            {
                _Error(axis, _axes[axis].LastError);
            }
            else
            {
                _timerAxes[axis].Restart(TIMEOUT_MOVE);
                _Log($"{axis} axis move position.  Position:{pos}mm  Fast");
            }
        }

        protected void _MoveS(EAx axis, double pos)
        {
            _pos[axis] = pos;

            _axes[axis].LastError = _axes[axis].MoveAbsS(pos);
            if (_axes[axis].LastError != Define.SUCCESS)
            {
                _Error(axis, _axes[axis].LastError);
            }
            else
            {
                _timerAxes[axis].Restart(TIMEOUT_MOVE);
                _Log($"{axis} axis move position.  Position:{pos}mm  Slow");
            }
        }


        // 지정 한 축(Sequence내 사용축으로 정의되지 않은)을 직접 이동 지령 시킨다. (고속)
        protected bool _MoveSingleF(IAxis axis, double pos)
        {
            _pos[(EAx)axis.AxisID] = pos;

            // 지정 위치로 이동 지령
            axis.LastError = axis.MoveAbsF(pos);
            if (axis.LastError != Define.SUCCESS)
            {
                _Error((EAx)axis.AxisID, axis.LastError);
                return false;       // 이동 지령 실패
            }
            else
            {
                _timerAxes[(EAx)axis.AxisID].Restart(TIMEOUT_MOVE);
                _Log($"{(EAx)axis.AxisID} axis move position.  Position:{pos}mm  Fast");
            }

            return true;            // 지령 성공
        }

        // 지정 한 축(Sequence내 사용축으로 정의되지 않은)을 직접 이동 지령 시킨다. (저속)
        protected bool _MoveSingleS(IAxis axis, double pos)
        {
            _pos[(EAx)axis.AxisID] = pos;

            // 지정 위치로 이동 지령
            axis.LastError = axis.MoveAbsS(pos);
            if (axis.LastError != Define.SUCCESS)
            {
                _Error((EAx)axis.AxisID, axis.LastError);
                return false;       // 이동 지령 실패
            }
            else
            {
                _timerAxes[(EAx)axis.AxisID].Restart(TIMEOUT_MOVE);
                _Log($"{(EAx)axis.AxisID} axis move position.  Position:{pos}mm  Slow");
            }

            return true;            // 지령 성공
        }



        protected void _MoveV(EAx axis, double pos, double vel)
        {
            _pos[axis] = pos;
            _axes[axis].LastError = _axes[axis].MoveAbs(pos, vel, 100, 100);
            if (_axes[axis].LastError != Define.SUCCESS)
            {
                _Error(axis, _axes[axis].LastError);
            }
            else
            {
                _timerAxes[axis].Restart(TIMEOUT_MOVE * 10);
                _Log($"{axis} axis move position.  Position:{pos}mm  Velocity:{vel}mm/s");
            }
        }

        protected void _MoveFI(EAx axis, double step)
        {
            _pos[axis] = SwMath.Add(_axes[axis].GetCmd(), step, 6);

            _axes[axis].LastError = _axes[axis].MoveRelF(step);
            if (_axes[axis].LastError != Define.SUCCESS)
            {
                _Error(axis, _axes[axis].LastError);
            }
            else
            {
                _timerAxes[axis].Restart(TIMEOUT_MOVE);
                _Log($"{axis} axis move step position.  Step:{step}mm  Fast");
            }
        }

        protected void _MoveSI(EAx axis, double step)
        {
            _pos[axis] = SwMath.Add(_axes[axis].GetCmd(), step, 6);

            _axes[axis].LastError = _axes[axis].MoveRelS(step);
            if (_axes[axis].LastError != Define.SUCCESS)
            {
                _Error(axis, _axes[axis].LastError);
            }
            else
            {
                _timerAxes[axis].Restart(TIMEOUT_MOVE);
                _Log($"{axis} axis move step position.  Step:{step}mm  Slow");
            }
        }


        // 지정 속도로 JOG 이동을 지령한다.
        protected void _MoveJog(EAx axis, bool bReverse = false)
        {
            // 지정 속도로 Jog 이동 지령
            _axes[axis].LastError = _axes[axis].JogF(bReverse);
            if (_axes[axis].LastError != Define.SUCCESS)
            {
                _Error(axis, _axes[axis].LastError);
            }
            else
            {
                _timerAxes[axis].Restart(TIMEOUT_MOVE);
                _Log($"{axis} axis move jog.  Reverse:{bReverse}");
            }
        }

        // 지정 축을 정지 시킨다.
        // IsEMG : 비상정지 여부
        protected void _MoveStop(EAx axis, bool IsEMG=false)
        {
            if (IsEMG)
            {
                _axes[axis].EStop();            // 비상 정지
            }
            else
            {
                _axes[axis].Stop();             // 일반적인 감속정지
            }
        }


        // 등록된 모든 축을 정지 시킨다.
        protected void _MoveStop(bool IsEMG = false)
        {
            foreach (var axis in _axes.Values)
            {
                if (IsEMG)
                {
                    axis.EStop();            // 비상 정지
                }
                else
                {
                    axis.Stop();             // 일반적인 감속정지

                }
            }
        }

        // 축이 정지하였는가 ?
        protected bool _IsStop(EAx axis)
        {
            return _axes[axis].IsStop();
        }

        /// <summary>
        /// 지정 축이 지정 위치에 정지해 있는지 확인한다.
        /// </summary>
        /// <param name="axis">축 지정</param>
        /// <param name="pos">정지 위치</param>
        /// <returns>true:지정 위치에 있음, false:지정 위치에 있지않음</returns>
        protected bool _IsStop(EAx axis, double pos)
        {
            return _axes[axis].IsStop(pos);
        }


        protected bool _IsStop()
        {
            foreach (var axis in _axes.Values)
            {
                if (!axis.IsStop())
                    return false;
            }
            return true;
        }

        protected bool _IsReach(EAx axis)
        {
            return _IsReach(axis, _pos[axis]);
        }

        protected bool _IsReach(EAx axis, double pos)
        {
            if (_timerAxes[axis].Check())
            {
                _Error(axis, "ERROR : Move timeout.");
                _axisReached[axis] = false; // 실패 시 초기화
                return false;
            }

            if (_axes[axis].IsStop(pos))
            {
                if (!_axisReached.ContainsKey(axis) || !_axisReached[axis])
                {
                    _Log($"{axis} axis move complete.  Encoder:{_axes[axis].GetEnc()}mm");
                    _axisReached[axis] = true;
                }
                return true;
            }

            // 비정상적인 정지인가 ?
            if (_axes[axis].IsAbnormalStop(pos))
            {
                _Error(axis, "ERROR : Abnormal Move Stop");
                _axisReached[axis] = false; // 실패 시 초기화
                return false;
            }

            // 아직 도달 전이면 false
            _axisReached[axis] = false;
            return false;
        }


        // 지정 축 (Sequence내 사용축으로 정의되지 않은)의 완료 여부를 조회한다.
        protected bool _IsReachSingle(IAxis axis, double pos)
        {
            // Timeout check
            if (_timerAxes[(EAx)axis.AxisID].Check())
            {
                axis.Stop();                        // 해당 축의 이동을 정지 시킨다.

                _Error((EAx)axis.AxisID, "ERROR : Move timeout.");
                _axisReached[(EAx)axis.AxisID] = false; // 실패 시 초기화
                return false;
            }

            // 지정한 위치에 이동을 마쳤다.
            if ( axis.IsStop(pos) )
            {
                if (!_axisReached.ContainsKey((EAx)axis.AxisID) || !_axisReached[(EAx)axis.AxisID])
                {
                    _Log($"{(EAx)axis.AxisID} axis move complete.  Encoder:{axis.GetEnc()}mm");
                    _axisReached[(EAx)axis.AxisID] = true;
                }
                return true;
            }

            // 비정상적인 정지인가 ?
            if (axis.IsAbnormalStop(pos))
            {
                _Error((EAx)axis.AxisID, "ERROR : Abnormal Move Stop");
                _axisReached[(EAx)axis.AxisID] = false;                 // 실패 시 초기화
                return false;
            }

            // 아직 도달 전이면 false
            _axisReached[(EAx)axis.AxisID] = false;

            return false;
        }

        #endregion
    }
}

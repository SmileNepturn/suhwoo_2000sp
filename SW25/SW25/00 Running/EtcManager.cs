using SwUtil;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SW25
{
    public static class EtcManager
    {
        private static Thread _thread;
        private static bool _isExit = false;


        // 안전관련 모니터링 임시 변수
        private static bool _bDoorLock = false;        // Door가 모두 잠김 상태여부
        private static bool _bDoorOpen = false;        // Door가 열려있는가 ?
        private static bool _bCoverOpen = false;       // Cover가 열려있는가 ?
        private static bool _bWheelJig = false;             // Wheel Jig가 존재하는가 ?
        private static bool _bSafety = false;           // 안전한 상태인가 ?

        private static SwTimer _splTimer = new SwTimer();
        private static bool _isSplLogPre = false;
        private static SwTools.Spindle.ISpl _spl;


        public static void Initialize()
        {
            _spl = Spindle.Manager.GetSpl(0);
            _splTimer.Start(100);
            _thread = new Thread(new ThreadStart(_Loop));
            _thread.IsBackground = true;
            _thread.Priority = ThreadPriority.Normal;
            _thread.Start();
        }

        public static void Dispose()
        {
            _isExit = true;

            if (_thread != null && _thread.IsAlive)
            {
                _thread.Join(1000); // 최대 1초 기다림
            }

            _thread = null;
        }

        private static void _Loop()
        {
            while (!_isExit)
            {
                _GetSafty();
                _RoomLamp();
                _SplLog();

                Thread.Sleep(1);
            }
        }

        private static void _GetSafty()
        {
            // 모든 Door의 Lock이 잠김 상태인가 ?
            _bDoorLock = Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT1)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT2)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT3)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT4)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT5)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT6)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_LD_FRONT7)

                        && Io.Get(EIo.Y_MAIN_DOORLOCK_STAGE1_FRONT1)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_STAGE1_FRONT2)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_STAGE1_SIDE)

                        && Io.Get(EIo.Y_MAIN_DOORLOCK_STAGE2_FRONT1)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_STAGE2_FRONT2)
                        && Io.Get(EIo.Y_MAIN_DOORLOCK_STAGE2_SIDE);


            // 문이 열린 상태인가 ?
            _bDoorLock = Io.Get(EIo.X_MAIN_DOOR_LD_FRONT1)
                        || Io.Get(EIo.X_MAIN_DOOR_LD_FRONT2)
                        || Io.Get(EIo.X_MAIN_DOOR_LD_FRONT3)
                        || Io.Get(EIo.X_MAIN_DOOR_LD_FRONT4)
                        || Io.Get(EIo.X_MAIN_DOOR_LD_FRONT5)
                        || Io.Get(EIo.X_MAIN_DOOR_LD_FRONT6)
                        || Io.Get(EIo.X_MAIN_DOOR_LD_FRONT7)
                        
                        || Io.Get(EIo.X_MAIN_DOOR_STAGE1_FRONT1)
                        || Io.Get(EIo.X_MAIN_DOOR_STAGE1_FRONT1)
                        || Io.Get(EIo.X_MAIN_DOOR_STAGE1_SIDE)
                      
                        || Io.Get(EIo.X_MAIN_DOOR_STAGE2_FRONT1)
                        || Io.Get(EIo.X_MAIN_DOOR_STAGE2_FRONT1)
                        || Io.Get(EIo.X_MAIN_DOOR_STAGE2_SIDE);

            // Cover가 열린 상태인가 ?
            _bCoverOpen = Io.Get(EIo.X_STAGE1_WATER_COVER_OPEN)
                        || Io.Get(EIo.X_STAGE2_WATER_COVER_OPEN);


            _bWheelJig = false;             // Wheel Jig가 존재하는가 ?

            // 모든 문이 잠겨있고, 열린 문이 없으며, Cover가 열리지 않고, Jig 가 존재하지 않아야 안전한 상태이다.
            _bSafety = _bDoorLock && !_bDoorLock && !_bCoverOpen && !_bWheelJig;


            Io.Set(EIo.Y_MAIN_AUTO_TEACH_KEY_LOCK, _bSafety);       // Auto Teach Key Lock 지정

            Data.IsRunAllow = Io.Get(EIo.X_MAIN_AUTO_TEACH_KEY);    // Auto-Run이 가능한 상태인가 ?

            // Master인경우 무조건 AutoRun 가능 ???
            if (Data.Level == ELevel.MASTER)
            { 
                Data.IsRunAllow = true; 
            }
        }
		

        private static void _RoomLamp()
        {

           //  bool input = Io.Get(EIo.X_MAIN_SAFTY_GRINDER_DOOR);
           // if (input != _isDoor)
           // {
           //     _isDoor = input;
           //     Io.Set(EIo.Y_MAIN_ROOM_LAMP_ON, !_isDoor);
           //}
        }

        private static void _SplLog()
        {
            if (_splTimer.Check())
            {
                if (Data.Grind[0].IsSplLog)
                {
                    if (!_isSplLogPre) LogManager.Instance.Log(ELogType.SPINDLE, ELogLevel.INFO, ">>>>> START");
                    _isSplLogPre = true;
                    string msg = $"Tbl Pos:{Motion.GetAxis(EAx.STAGE1_Y).GetEnc()}mm  Velocity:{_spl.GetVel()}rpm  Current:{_spl.GetCurrent()}A  Load:{_spl.GetLoad()}%";
                    LogManager.Instance.Log(ELogType.SPINDLE, ELogLevel.INFO, msg);
                }
                else
                {
                    if (_isSplLogPre)
                    {
                        LogManager.Instance.Log(ELogType.SPINDLE, ELogLevel.INFO, "<<<<< FINISH");
                        _isSplLogPre = false;
                    }
                }

                _splTimer.Restart(100);
            }
        }
    }
}
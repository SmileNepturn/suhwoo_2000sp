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

        public static void Initialize()
        {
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

                Thread.Sleep(1);
            }
        }

        private static void _GetSafty()
        {
            bool isDoor = true;
            if (Io.Get(EIo.X_MAIN_DOOR1_UNLOCK) || !Io.Get(EIo.Y_MAIN_DOOR1_LOCK))
            { isDoor = false; }
            if (Io.Get(EIo.X_MAIN_DOOR2_UNLOCK) || !Io.Get(EIo.Y_MAIN_DOOR2_LOCK))
            { isDoor = false; }
            if (Io.Get(EIo.X_MAIN_DOOR3_UNLOCK) || !Io.Get(EIo.Y_MAIN_DOOR3_LOCK))
            { isDoor = false; }
            if (Io.Get(EIo.X_MAIN_DOOR4_UNLOCK) || !Io.Get(EIo.Y_MAIN_DOOR4_LOCK))
            { isDoor = false; }
            if (Io.Get(EIo.X_MAIN_DOOR5_UNLOCK) || !Io.Get(EIo.Y_MAIN_DOOR5_LOCK))
            { isDoor = false; }

            bool isCover = true;
            if (Io.Get(EIo.X_GRIND_COVER_LEFT_CLOSE) || Io.Get(EIo.X_GRIND_COVER_RIGHT_CLOSE))
            { isCover = false; }

            bool isJig = true;
            //if (Io.Get(EIo.X_MAIN_MANUAL_JIG_DETECT1) || Io.Get(EIo.X_MAIN_MANUAL_JIG_DETECT2))
            //{ isJig = false; }

            bool isSafe = isDoor && isCover && isJig;

            Io.Set(EIo.Y_MAIN_SAFTY_KEY_LOCK, isSafe);
            Data.IsRunAllow = Io.Get(EIo.X_MAIN_SAFTY_MODE_KEY);

            if (Data.Level == ELevel.MASTER)
            { Data.IsRunAllow = true; }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25
{
    public static class SwitchManager
    {
        private static int BLINK_DELAY = 500;   // ms
        private static Thread _thread;
        private static bool _isExit = false;

        private static bool _blinkState;
        private static DateTime _blinkTime;

        private static bool[] _prevButton = new bool[3];
        private static EIo[] _buttonInput = new EIo[3] { EIo.X_MAIN_START_BUTTON, EIo.X_MAIN_STOP_BUTTON, EIo.X_MAIN_RESET_BUTTON };

        public static void Initialize()
        {
            _blinkTime = DateTime.Now;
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
                DateTime time = DateTime.Now;
                if (time >= _blinkTime.AddMilliseconds(BLINK_DELAY))
                                {
                    _blinkState = !_blinkState;
                    _blinkTime = time;
                }
                
                _GetSwitch();
                _SetSwitch();
                
                Thread.Sleep(1);
            }
        }

        private static void _GetSwitch()
        {
            for (int i = 0; i< 3; i++)
            {
                bool current = Io.Get(_buttonInput[i]);
                if (current && !_prevButton[i])
                {
                    Data.IsButton[i] = true;
                }
                _prevButton[i] = current;
            }
        }

        private static void _SetSwitch()
        {
            switch (Data.State)
            {
                case EState.IDLE:
                    Io.Set(EIo.Y_MAIN_START_BUTTON_LAMP_ON,
                            Io.Get(EIo.X_MAIN_START_BUTTON));
                    Io.Set(EIo.Y_MAIN_STOP_BUTTON_LAMP_ON,
                            Io.Get(EIo.X_MAIN_STOP_BUTTON));
                    Io.Set(EIo.Y_MAIN_RESET_BUTTON_LAMP_ON,
                            Io.Get(EIo.X_MAIN_RESET_BUTTON));
                    break;
                case EState.AUTO:
                case EState.MANUAL:
                    Io.Set(EIo.Y_MAIN_START_BUTTON_LAMP_ON, true);
                    Io.Set(EIo.Y_MAIN_STOP_BUTTON_LAMP_ON, false);
                    Io.Set(EIo.Y_MAIN_RESET_BUTTON_LAMP_ON, false);
                    break;
                case EState.INITIAL:
                    Io.Set(EIo.Y_MAIN_START_BUTTON_LAMP_ON, _blinkState);
                    Io.Set(EIo.Y_MAIN_STOP_BUTTON_LAMP_ON, false);
                    Io.Set(EIo.Y_MAIN_RESET_BUTTON_LAMP_ON, false);
                    break;
                case EState.ERROR:
                    Io.Set(EIo.Y_MAIN_START_BUTTON_LAMP_ON, false);
                    Io.Set(EIo.Y_MAIN_STOP_BUTTON_LAMP_ON, false);
                    Io.Set(EIo.Y_MAIN_RESET_BUTTON_LAMP_ON, true);
                    break;
                case EState.ToSTOP:
                    Io.Set(EIo.Y_MAIN_START_BUTTON_LAMP_ON, true);
                    Io.Set(EIo.Y_MAIN_STOP_BUTTON_LAMP_ON, _blinkState);
                    Io.Set(EIo.Y_MAIN_RESET_BUTTON_LAMP_ON, false);
                    break;
            }

        }
    }
}

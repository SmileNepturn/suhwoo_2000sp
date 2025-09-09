using SW25.Files;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25
{
    public enum EBuzz
    {
        OFF = 0,
        BUZZ1,
        BUZZ2,
        BUZZ3
    }

    public enum ELamp
    {
        OFF = 0,
        ON,
        BLINK,
    }

    public class TLamp
    {
        public ELamp Red;
        public ELamp Yellow;
        public ELamp Green;
        public EBuzz Buzz;
    }

    public static class LampManager
    {
        private static int BLINK_DELAY = 500;   // ms
        private static Thread _thread;
        private static bool _isExit = false;

        private static bool _blinkState;
        private static DateTime _blinkTime;

        /// <summary>
        /// 램프 테스트시 사용하는 플래그
        /// 해당 플래그가 활성화 되어있으면, 정해진 루프대신 테스트 하는 시그널 사용
        /// </summary>
        private static bool _isTest;
        private static EState _testStat = EState.IDLE;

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

        public static void TestStart(EState stat)
        {
            _testStat = stat;
            _isTest = true;
        }

        public static void TestStop()
        {
            _isTest = false;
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

                // 장비상태가 대기상태가 아니면 테스트 조건 발동 못함
                if (Data.State != EState.IDLE)
                { _isTest = false; }

                TLamp lamp = TowerLamp.Lamps[_isTest ? (int)_testStat : (int)Data.State];
                _SetLamp(lamp);
                _SetBuzzer(lamp.Buzz);

                Thread.Sleep(1);
            }
        }

        private static void _SetLamp(TLamp lamp)
        {
            bool val = lamp.Red == ELamp.BLINK ? _blinkState : lamp.Red == ELamp.ON;
            Io.Set(EIo.Y_MAIN_TLAMP_RED_ON, val);
            val = lamp.Yellow == ELamp.BLINK ? _blinkState : lamp.Yellow == ELamp.ON;
            Io.Set(EIo.Y_MAIN_TLAMP_YELLOW_ON, val);
            val = lamp.Green == ELamp.BLINK ? _blinkState : lamp.Green == ELamp.ON;
            Io.Set(EIo.Y_MAIN_TLAMP_GREEN_ON, val);
        }

        private static void _SetBuzzer(EBuzz buzzer)
        {
            switch (buzzer)
            {
                case EBuzz.BUZZ1:
                    Io.Set(EIo.Y_MAIN_BUZZER_K1_ON, true);
                    Io.Set(EIo.Y_MAIN_BUZZER_K2_ON, false);
                    Io.Set(EIo.Y_MAIN_BUZZER_K3_ON, false);
                    break;
                case EBuzz.BUZZ2:
                    Io.Set(EIo.Y_MAIN_BUZZER_K1_ON, false);
                    Io.Set(EIo.Y_MAIN_BUZZER_K2_ON, true);
                    Io.Set(EIo.Y_MAIN_BUZZER_K3_ON, false);
                    break;
                case EBuzz.BUZZ3:
                    Io.Set(EIo.Y_MAIN_BUZZER_K1_ON, false);
                    Io.Set(EIo.Y_MAIN_BUZZER_K2_ON, false);
                    Io.Set(EIo.Y_MAIN_BUZZER_K3_ON, true);
                    break;
                case EBuzz.OFF:
                    Io.Set(EIo.Y_MAIN_BUZZER_K1_ON, false);
                    Io.Set(EIo.Y_MAIN_BUZZER_K2_ON, false);
                    Io.Set(EIo.Y_MAIN_BUZZER_K3_ON, false);
                    break;
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Spindle
{
    public class VrSpl : ISpl
    {
        private readonly int _number;
        public int Number => _number;

        /// <summary>
        /// 물리적인 연결 순서
        /// </summary>
        public int SlaveID;
        /// <summary>
        /// 설정된 ID
        /// </summary>
        public int AliasID;

        private SplSetting _setting;

        private bool _servo;
        private bool _alarm;
        private bool _busy;
        private int _vel;
        private double _cur;
        private double _load;

        public VrSpl(int swID, SplSetting setting)
        {
            _number = swID;
            AliasID = setting.Init.HwID;
            _setting = setting;
        }

        public void Stop()
        {
            _busy = false;
            _vel = 0;
        }

        public void EStop()
        {
            _busy = false;
            _vel = 0;
        }

        public string GetName()
        {
           return _setting.Init.Name;
        }

        public bool GetUse()
        {
            return _setting.Init.Use;
        }

        public bool GetServo()
        {
            return _servo;
        }

        public bool GetAlarm()
        {
            return _alarm;
        }

        public bool GetBusy()
        {
            return _busy;
        }

        public int GetVel()
        {
            return _vel;
        }

        public double GetCurrent()
        {
            return _cur;
        }

        public double GetLoad()
        {
            return _load;
        }

        public bool SetServo(bool val)
        {
            _servo = val;
            return true;
        }

        public bool SetClear()
        {
            _alarm = false;
            return true;
        }

        public async Task<string> RunSync(int rpm)
        {
            _vel = rpm;
            _busy = true;
           return Define.SUCCESS;
        }

        public string Run(int rpm)
        {
            _vel = rpm;
            _busy = true;
            return Define.SUCCESS;
        }

        public string IsReady()
        {
            if (!_setting.Init.Use)
            { return $"ERROR : Do not use axis."; }
            if (GetAlarm())
            { return $"ERROR : Alarm occurred."; }
            if (!GetServo())
            { return $"ERROR : The servo is off."; }
            if (GetBusy())
            { return $"ERROR : The axis is running."; }

            return Define.SUCCESS;
        }

        public bool IsReach(int rpm)
        {
            double vel = GetVel();
            double min = rpm - 10;
            double max = rpm + 10;

            return (min <= vel) && (vel <= max);
        }

        /// <summary>
        /// 소수점 제거 함수
        /// </summary>
        /// <param name="src"></param>
        /// <param name="index"></param>
        /// <returns></returns>
        private double _Truncate(double src, int index)
        {
            double ret = Math.Round(src, index + 1);
            ret *= Math.Pow(10.0, index);
            ret = Math.Truncate(ret);
            ret /= Math.Pow(10.0, index);
            return ret;
        }

        public double GetError()  // spindle에 관한 return 값 추가 필요
        {
            return 0;
        }
    }
}

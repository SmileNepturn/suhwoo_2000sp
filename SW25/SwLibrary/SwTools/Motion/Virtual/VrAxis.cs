using System;
using System.Threading;
using System.Threading.Tasks;

namespace SwTools.Motion
{
    public class VrAxis : IAxis
    {
        private readonly int _swID;
        public int AxisNo => _swID;


        /// <summary>
        /// Program 내부에서 정의하여 사용되는 EAx 값
        /// </summary>
        public int AxisID { set; get; }

        /// <summary>
        /// 축의 물리적인 연결 순서
        /// </summary>
        public int SlaveID;
        /// <summary>
        /// 축의 설정된 ID
        /// </summary>
        public int AliasID;

        private AxisSetting _setting;

        /// <summary>
        /// 축에서 최종적으로 발생한 오류 내용
        /// </summary>
        public string LastError { set; get; }

        // 사용여부 ?
        public double TargetPos { set; get; }          // 이동하고자 하는 Target 위치



        private bool _servo;
        private bool _alarm;
        private bool _inPos;
        private bool _busy;
        private bool _hSensor;
        private bool _nSensor;
        private bool _pSensor;
        private bool _hDone = true;
        private double _cmd;
        private double _enc;
        private double _vel;
        private double _load;
        private double _err;

        private DateTime _startTime;
        private double _travelTime;
        private double _startPos;
        private double _targetPos;
        private bool _isJog;
        private bool _isRev;

        public VrAxis(int swID, AxisSetting setting)
        {
            _swID = swID;
            AliasID = setting.Init.HwID;
            _setting = setting;
        }

        public void Update()
        {
            if (!_busy) { return; }

            if (_isJog)
            {
                var elapsed = (DateTime.Now - _startTime).TotalSeconds;
                _cmd = _startPos + elapsed * _vel;
                _enc = _cmd;
            }
            else
            {
                var elapsed = (DateTime.Now - _startTime).TotalSeconds;
                if (elapsed >= _travelTime)
                {
                    _cmd = _targetPos;
                    _enc = _targetPos;
                    _vel = 0;
                    _inPos = true;
                    _busy = false;
                }
                else
                {
                    double distance = elapsed * _vel;
                    if (_isRev) { distance *= -1; }
                    _cmd = _startPos + distance;
                    _enc = _cmd;
                }
            }
        }

        public void Stop()
        {
            _isJog = false;
            _busy = false;
            _inPos = true;
            _vel = 0;
        }

        public void EStop()
        {
            _isJog = false;
            _busy = false;
            _inPos = true;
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

        public bool GetInPos()
        {
            return _inPos;
        }

        public bool GetBusy()
        {
            return _busy;
        }

        public bool GetHomeSensor()
        {
            return _hSensor;
        }

        public bool GetHomeDone()
        {
            return _hDone;
        }

        public bool GetNOT()
        {
            if (!_setting.Init.IsNOT) return false;
            return _nSensor;
        }

        public bool GetPOT()
        {
            if (!_setting.Init.IsPOT) return false;
            return _pSensor;
        }

        public double GetCmd()
        {
            return _Truncate(_cmd, 4);
        }

        public double GetEnc()
        {
            return _Truncate(_enc, 4);
        }

        public bool GetEncRange(double value, double range)
        {
            double enc = GetEnc();
            return enc >= (value - range) && enc <= (value + range);
        }

        public double GetVel()
        {
            return _Truncate(_vel, 4);
        }

        public double GetLoad()
        {
            return _Truncate(_load, 2);
        }

        public double GetError()
        {
            return _err;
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

        public bool SetHomeDone(bool val)
        {
            _hDone = val;
            return true;
        }

        public async Task<bool> SetHome(CancellationToken ct)
        {
            if (_busy) { return false; }
            _hDone = true;
            _cmd = 0;
            _enc = 0;
            return true;
        }

        public string MoveAbs(double pos, double vel, double acc, double dec)
        {
            if (_busy) { return "Busy"; }

            _startPos = _cmd;
            _targetPos = pos;
            _vel = vel;
            _isRev = _targetPos < _startPos;

            double distance = Math.Abs(_targetPos - _enc);
            _travelTime = distance / vel;
            _startTime = DateTime.Now;
            _inPos = false;
            _busy = true;

            return Define.SUCCESS;
        }

        public string MoveAbsF(double pos)
        {
            double vel = _setting.Runtime.FastVel;
            double acc = _setting.Runtime.FastVel;
            double dec = _setting.Runtime.FastVel;

            return MoveAbs(pos, vel, acc, dec);
        }

        public string MoveAbsS(double pos)
        {
            double vel = _setting.Runtime.SlowVel;
            double acc = _setting.Runtime.SlowVel;
            double dec = _setting.Runtime.SlowVel;

            return MoveAbs(pos, vel, acc, dec);
        }

        public string MoveRel(double step, double vel, double acc, double dec)
        {
            if (_busy) { return "Busy"; }

            _startPos = _cmd;
            _targetPos = _cmd + step;
            _vel = vel;
            _isRev = _targetPos < _startPos;

            double distance = Math.Abs(_targetPos - _enc);
            _travelTime = distance / vel;
            _startTime = DateTime.Now;
            _inPos = false;
            _busy = true;

            return Define.SUCCESS;
        }

        public string MoveRelF(double step)
        {
            double vel = _setting.Runtime.FastVel;
            double acc = _setting.Runtime.FastVel;
            double dec = _setting.Runtime.FastVel;

            return MoveRel(step, vel, acc, dec);
        }

        public string MoveRelS(double step)
        {
            double vel = _setting.Runtime.SlowVel;
            double acc = _setting.Runtime.SlowVel;
            double dec = _setting.Runtime.SlowVel;

            return MoveRel(step, vel, acc, dec);
        }

        public string Jog(double vel, double acc)
        {
            if (!_isJog)
            {
                _startPos = _cmd;
                _vel = vel;

                _startTime = DateTime.Now;
                _inPos = false;
                _busy = true;
                _isJog = true;
            }

            return Define.SUCCESS;
        }

        public string JogF(bool isReverse = false)
        {
            double vel = _setting.Runtime.FastVel;
            double acc = _setting.Runtime.FastVel;
            if (isReverse)
            { vel *= -1.0; }

            return Jog(vel, acc);
        }

        public string JogS(bool isReverse = false)
        {
            double vel = _setting.Runtime.SlowVel;
            double acc = _setting.Runtime.SlowVel;
            if (isReverse)
            { vel *= -1.0; }

            return Jog(vel, acc);
        }

        public string OverVelocity(double vel)
        {
            return Define.SUCCESS;
        }

        public string OverPosition(double pos)
        {
            return Define.SUCCESS;
        }

        public string Home()
        {
            return Define.SUCCESS;
        }

        public string HomeCancel()
        {
            return Define.SUCCESS;
        }

        public string Pause()
        {
            return Define.SUCCESS;
        }

        public string Resume()
        {
            return Define.SUCCESS;
        }

        public string IsReady(bool isHome, bool isLimit, bool isFwd)
        {
            if (!_setting.Init.Use)
            { return $"ERROR : Do not use axis."; }
            if (GetAlarm())
            { return $"ERROR : Alarm occurred."; }
            if (!GetServo())
            { return $"ERROR : The servo is off."; }
            if (GetBusy())
            { return $"ERROR : The axis is running."; }
            if (isHome && !GetHomeDone())
            { return $"ERROR : Home done is not performed."; }
            if (isLimit && !isFwd && GetNOT())
            { return $"ERROR : NOT detected."; }
            if (isLimit && isFwd && GetPOT())
            { return $"ERROR : POT detected."; }

            return Define.SUCCESS;
        }

        public bool IsStop()
        {
            return GetInPos() && !GetBusy();
        }

        public bool IsStop(double pos)
        {
            double enc = GetEnc();
            double min = pos - _setting.Init.InPosWidth;
            double max = pos + _setting.Init.InPosWidth;

            return ((min <= enc) && (enc <= max)) && IsStop();
        }


        // 지정한 위치에 있는가 ?
        public bool IsInpos(double pos)
        {
            double enc = GetEnc();
            double min = pos - _setting.Init.InPosWidth;
            double max = pos + _setting.Init.InPosWidth;

            // InPosition 신호가 들어와있고 지정한 위치에 있다면 true
            return GetInPos() && ((min <= enc) && (enc <= max));
        }


        // 지정한 위치로 이동 지령 후 정상적으로 정지 상태인지 조회한다.
        // 만약 비정상적으로 정지 하였다면 회신
        public bool IsAbnormalStop(double pos)
        {
            // 축이 정지 상태인데, 비정상적인 정지인지 여부
            if (GetAlarm()) return true;           // Alarm 상황이면 비정상적인 정지 상태이다.

            return IsStop() && !IsInpos(pos);       // 축 이동은 정지 상태일때 지정 위치가 아니라면 비정상적인 정지 상태이다.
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
    }
}

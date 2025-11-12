using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SwTools.Motion.WMX3
{
    public class Wmx3Axis : IAxis
    {
        private readonly int _swID;
        public int AxisNo => _swID;
        
        public int AxisID { set; get; }


        /// <summary>
        /// 축의 물리적인 연결 순서
        /// </summary>
        public int SlaveID;
        /// <summary>
        /// 축의 설정된 ID
        /// </summary>
        public int AliasID;

        private Wmx3Factory _factory;
        private AxisSetting _setting;


        /// <summary>
        /// 축에서 최종적으로 발생한 오류 내용
        /// </summary>
        public string LastError { set; get; }

        // 사용여부 ?
        public double TargetPos { set; get; }          // 이동하고자 하는 Target 위치


        public AxisSetting GetSetData() => _setting;            // 설정값을 조회한다.

        public Wmx3Axis(int swID, Wmx3Factory mot, AxisSetting setting)
        {
            _swID = swID;
            AliasID = setting.Init.HwID;
            _factory = mot;
            _setting = setting;
        }



        public void Stop()
        {
            _factory.Core.Motion.Stop(AliasID);
        }

        public void EStop()
        {
            _factory.Core.Motion.ExecQuickStop(AliasID);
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
            return _factory.Status.AxesStatus[AliasID].ServoOn;
        }

        public bool GetAlarm()
        {
            return _factory.Status.AxesStatus[AliasID].AmpAlarm;
        }

        public bool GetInPos()
        {
            return _factory.Status.AxesStatus[AliasID].InPos;
        }

        public bool GetBusy()
        {
            return _factory.Status.AxesStatus[AliasID].OpState != WMX3ApiCLR.OperationState.Idle;
        }

        public bool GetHomeSensor()
        {
            return _factory.Status.AxesStatus[AliasID].HomeSwitch;
        }

        public bool GetHomeDone()
        {
            return _factory.Status.AxesStatus[AliasID].HomeDone;
        }

        public bool GetNOT()
        {
            if (!_setting.Init.IsNOT) return false;
            return _factory.Status.AxesStatus[AliasID].NegativeLS;
        }

        public bool GetPOT()
        {
            if (!_setting.Init.IsPOT) return false;
            return _factory.Status.AxesStatus[AliasID].PositiveLS;
        }

        public double GetCmd()
        {
            double pos = _factory.Status.AxesStatus[AliasID].PosCmd / _setting.Init.PP1;
            return _Truncate(pos, 4);
        }

        public double GetEnc()
        {
            double pos = _factory.Status.AxesStatus[AliasID].ActualPos / _setting.Init.PP1;
            return _Truncate(pos, 4);
        }

        public bool GetEncRange(double value, double range)
        {
            double enc = GetEnc();
            return enc >= (value - range) && enc <= (value + range);
        }

        public double GetVel()
        {
            double pos = _factory.Status.AxesStatus[AliasID].ActualVelocity / _setting.Init.PP1;
            return _Truncate(pos, 1);
        }

        public double GetLoad()
        {
            double pos = _factory.Status.AxesStatus[AliasID].ActualTorque / 10.0;
            return _Truncate(pos, 2);
        }

        public double GetError()
        {
            return _factory.Status.AxesStatus[AliasID].AmpAlarmCode;
        }

        public bool SetServo(bool val)
        {
            int ret = _factory.Core.AxisControl.SetServoOn(AliasID, Convert.ToInt32(val));
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return false;
            }
            return true;
        }

        public bool SetClear()
        {
            int ret = _factory.Core.AxisControl.ClearAmpAlarm(AliasID);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return false;
            }
            return true;
        }

        public bool SetHomeDone(bool val)
        {
            int ret = _factory.Core.Home.SetHomeDone(AliasID, Convert.ToByte(val));
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return false;
            }
            return true;
        }

        public async Task<bool> SetHome(CancellationToken ct)
        {
            int ret = 0;
            int slave = _setting.Init.SlaveID;
            int subIndex = _setting.Init.SubIndex;

            //SetHomeDone(false);
            // 1. HM 모드로 전환
            ret = _factory.EcLib.SetAxisMode(slave, subIndex, WMX3ApiCLR.EcApiCLR.EcOperationMode.HM);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return false;
            }
            await Task.Delay(1000, ct);
            // 2. Homing Method 실행 (제로셋)
            ret = _factory.EcLib.StartAxisHM(slave, subIndex, 35, 1, 1, 1);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return false;
            }
            await Task.Delay(1000, ct);
            // 3. 서보 OFF
            SetServo(false);
            await Task.Delay(1000, ct);
            // 4. 서보 ON
            SetServo(true);
            await Task.Delay(1000, ct);
            // 5. CSP 모드로 복귀
            ret = _factory.EcLib.SetAxisMode(slave, subIndex, WMX3ApiCLR.EcApiCLR.EcOperationMode.CSP);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return false;
            }
            await Task.Delay(1000, ct);
            // 6. StartHome
            //ret = _factory.Core.Home.StartHome(AliasID);
            //if (ret != WMX3ApiCLR.ErrorCode.None)
            //{
            //    return false;
            //}
            //await Task.Delay(1000, ct);
            return true;
        }

        public string MoveAbs(double pos, double vel, double acc, double dec)
        {
            string result = IsReady(true, true, pos >= GetEnc());
            if (result != Define.SUCCESS)
            { return result; }

            WMX3ApiCLR.Motion.PosCommand block = new WMX3ApiCLR.Motion.PosCommand();
            block.Axis = AliasID;
            block.Target = pos * _setting.Init.PP1;
            block.Profile.Velocity = vel * _setting.Init.PP1;
            block.Profile.Type = WMX3ApiCLR.ProfileType.TimeAccTrapezoidal;
            //block.Profile.Acc = acc;
            block.Profile.AccTimeMilliseconds = acc;
            //block.Profile.Dec = dec;
            block.Profile.DecTimeMilliseconds = dec;
            TargetPos = pos;                                // 이동 목표 위치 저장

            int ret = _factory.Core.Motion.StartPos(block);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Move absolute position fail. {_factory.GetError(ret)}";
            }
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
            string result = IsReady(true, true, step > 0);
            if (result != Define.SUCCESS)
            { return result; }

            WMX3ApiCLR.Motion.PosCommand block = new WMX3ApiCLR.Motion.PosCommand();
            block.Axis = AliasID;
            block.Target = step * _setting.Init.PP1;
            block.Profile.Velocity = vel * _setting.Init.PP1;
            block.Profile.Type = WMX3ApiCLR.ProfileType.TimeAccTrapezoidal;
            //block.Profile.Acc = acc;
            block.Profile.AccTimeMilliseconds = acc;
            //block.Profile.Dec = dec;
            block.Profile.DecTimeMilliseconds = dec;

            int ret = _factory.Core.Motion.StartMov(block);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Move relative position fail. {_factory.GetError(ret)}";
            }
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
            if (!_setting.Init.Use)
            { return $"ERROR : Do not use axis."; }
            if (GetAlarm())
            { return $"ERROR : Alarm occurred."; }
            if (!GetServo())
            { return $"ERROR : The servo is off."; }
            if (GetNOT() && vel < 0)
            { return $"ERROR : NOT detected."; }
            if (GetPOT() && vel > 0)
            { return $"ERROR : POT detected."; }

            WMX3ApiCLR.Motion.JogCommand block = new WMX3ApiCLR.Motion.JogCommand();
            block.Axis = AliasID;
            block.Profile.Velocity = vel * _setting.Init.PP1;
            block.Profile.Type = WMX3ApiCLR.ProfileType.TimeAccTrapezoidal;
            //block.Profile.Acc = acc;
            block.Profile.AccTimeMilliseconds = acc;
            //block.Profile.Dec = acc;
            block.Profile.DecTimeMilliseconds = acc;

            int ret = _factory.Core.Motion.StartJog(block);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Move jog fail. {_factory.GetError(ret)}";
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
            WMX3ApiCLR.Motion.PosCommand block = new WMX3ApiCLR.Motion.PosCommand();
            block.Axis = AliasID;
            block.Profile.Velocity = vel * _setting.Init.PP1;

            int ret = _factory.Core.Motion.OverrideVel(block);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Override velocity fail. {_factory.GetError(ret)}";
            }
            return Define.SUCCESS;
        }

        public string OverPosition(double pos)
        {
            WMX3ApiCLR.Motion.PosCommand block = new WMX3ApiCLR.Motion.PosCommand();
            block.Axis = AliasID;
            block.Target = pos * _setting.Init.PP1;

            int ret = _factory.Core.Motion.OverridePos(block);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Override position fail. {_factory.GetError(ret)}";
            }
            return Define.SUCCESS;
        }

        public string Home()
        {
            string result = IsReady(false, false, true);
            if (result != Define.SUCCESS)
            { return result; }

            _factory.Core.Home.SetHomeDone(AliasID, 0);

            int ret = _factory.Core.Home.StartHome(AliasID);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Start home fail. {_factory.GetError(ret)}";
            }
            return Define.SUCCESS;
        }

        public string HomeCancel()
        {
            _factory.Core.Home.SetHomeDone(AliasID, 0);

            int ret = _factory.Core.Home.Cancel(AliasID);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Cancel home fail. {_factory.GetError(ret)}";
            }
            return Define.SUCCESS;
        }

        public string Pause()
        {
            int ret = _factory.Core.Motion.Pause(AliasID);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Axis pause fail. {_factory.GetError(ret)}";
            }
            return Define.SUCCESS;
        }

        public string Resume()
        {
            int ret = _factory.Core.Motion.Resume(AliasID);
            if (ret != WMX3ApiCLR.ErrorCode.None)
            {
                return $"ERROR : Axis resume fail. {_factory.GetError(ret)}";
            }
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

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using WMX3ApiCLR;
using WMX3ApiCLR.EcApiCLR;

namespace SwTools.Spindle.Wmx3
{
    public class Wmx3Spl : ISpl
    {
        private readonly int _number;
        public int Number => _number;

        /// <summary>
        /// 설정된 ID
        /// </summary>
        public int AliasID;

        private Wmx3Factory _factory;
        private SplSetting _setting;

        public Wmx3Spl(int swID, Wmx3Factory factory, SplSetting setting)
        {
            _number = swID;
            AliasID = setting.Init.HwID;
            _factory = factory;
            _setting = setting;
        }

        private async Task<bool> _SetMode(AxisCommandMode mode, CancellationToken ct)
        {
            int ret = 0;
            int slave = _setting.Init.SlaveID;
            EcOperationMode opMode = mode == AxisCommandMode.Position ?
                                                    EcOperationMode.CSP : EcOperationMode.CSV;

            ret = _factory.Core.AxisControl.SetAxisCommandMode(AliasID, mode);
            if (ret != ErrorCode.None)
            {
                return false;
            }
            await Task.Delay(1000, ct);
            ret = _factory.EcLib.SetAxisMode(slave, 0, WMX3ApiCLR.EcApiCLR.EcOperationMode.CSV);
            if (ret != ErrorCode.None)
            {
                return false;
            }
            await Task.Delay(1000, ct);

            return true;
        }

        private AxisCommandMode _GetMode()
        {
            return _factory.Status.AxesStatus[AliasID].AxisCommandMode;
        }


        public void Stop()
        {
            AxisCommandMode mode = _GetMode();
            if (mode == AxisCommandMode.Velocity)
            { _factory.Core.Velocity.Stop(AliasID); }
            else
            { _factory.Core.Motion.Stop(AliasID); }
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

        public bool GetBusy()
        {
            bool isIdle = _factory.Status.AxesStatus[AliasID].OpState == OperationState.Idle;
            int vel = GetVel();

            return vel > 2 && !isIdle;
        }

        public int GetVel()
        {
            double vel = _factory.Status.AxesStatus[AliasID].ActualVelocity;
            return (int)(vel / 1000);
        }

        public double GetCurrent()
        {
            double val = _factory.Load[_number];
            if (val >= ushort.MaxValue - 5)
                val = 0;
            double ret = Math.Round((val / 1000) * _setting.Init.MaxCurrent, 3);
            return ret > 4000 ? 0 : ret;
        }

        public double GetLoad()
        {
            double val = _factory.Load[_number];
            if (val >= 60000)
                val = 0;
            return Math.Round(val / 10, 1);
            //return _factory.Status.AxesStatus[AliasID].ActualTorque;
        }

        public double GetTemp()
        {
            return _factory.Temp[_number];
        }

        public bool SetServo(bool val)
        {
            int ret = _factory.Core.AxisControl.SetServoOn(AliasID, Convert.ToInt32(val));
            if (ret != ErrorCode.None)
            {
                return false;
            }
            return true;
        }

        public bool SetClear()
        {
            int ret = _factory.Core.AxisControl.ClearAmpAlarm(AliasID);
            if (ret != ErrorCode.None)
            {
                return false;
            }
            return true;
        }

        public async Task<string> RunSync(int rpm)
        {
            int ret;
            CancellationToken ct = new CancellationToken();

            if (!GetServo())
            {
                SetServo(true);
                await Task.Delay(1000, ct);
            }

            Velocity.VelCommand velCommand = new Velocity.VelCommand();
            velCommand.Axis = AliasID;
            velCommand.Profile.Type = ProfileType.TimeAccTrapezoidal;      // 시간에 의한 가감속 지정
            velCommand.Profile.Velocity = rpm * 1000;
            velCommand.Profile.Acc = 1000000;         // 1초 가감속 시간 ?
            velCommand.Profile.Dec = 1000000;         // 1초 가감속 시간 ?

            if (GetBusy())
            {
                ret = _factory.Core.Velocity.OverrideVel(velCommand);
                if (ret != ErrorCode.None)
                { return $"ERROR:Override velocity error.  Code:{ret}"; }
            }
            else
            {
                ret = _factory.Core.Velocity.StartVel(velCommand);
                if (ret != ErrorCode.None)
                { return $"ERROR:Start velocity error.  Code:{ret}"; }
            }

            return Define.SUCCESS;
        }

        public string Run(int rpm)
        {
            int ret;

            Velocity.VelCommand velCommand = new Velocity.VelCommand();
            velCommand.Axis = AliasID;
            velCommand.Profile.Type = ProfileType.TimeAccTrapezoidal;      // 시간에 의한 가감속 지정
            velCommand.Profile.Velocity = rpm * 1000;
            velCommand.Profile.Acc = 1000000;         // 1초 가감속 시간 ?
            velCommand.Profile.Dec = 1000000;         // 1초 가감속 시간 ?

            if (GetBusy())
            {
                ret = _factory.Core.Velocity.OverrideVel(velCommand);
                if (ret != ErrorCode.None)
                { return $"ERROR:Override velocity error.  Code:{ret}"; }
            }
            else
            {
                ret = _factory.Core.Velocity.StartVel(velCommand);
                if (ret != ErrorCode.None)
                { return $"ERROR:Start velocity error.  Code:{ret}"; }
            }

            return Define.SUCCESS;
        }

        public string IsReady()
        {
            if (!_setting.Init.Use)
            { return $"ERROR:Do not use axis."; }
            if (GetAlarm())
            { return $"ERROR:Alarm occurred."; }
            if (!GetServo())
            { return $"ERROR:The servo is off."; }
            if (GetBusy())
            { return $"ERROR:The axis is running."; }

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
            return _factory.Status.AxesStatus[AliasID].AmpAlarmCode;
        }
    }
}

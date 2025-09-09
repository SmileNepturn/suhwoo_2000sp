using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WMX3ApiCLR;
using WMX3ApiCLR.EcApiCLR;

namespace SwTools
{
    public class Wmx3Controller
    {
        private readonly string PATH = "C:\\Program Files\\SoftServo\\WMX3\\";
        protected WMX3Api _wmx3Lib = new WMX3Api();                // WMX3 라이브러리
        protected EngineStatus _engStatus = new EngineStatus();
        protected Ecat _ecLib;
        protected EcMasterInfo _ecInfo = new EcMasterInfo();

        protected CoreMotion _coreMotion;
        protected Io _io;

        public Config.AxisParam AxisParm = new Config.AxisParam();
        public Config.SystemParam SysParm = new Config.SystemParam();

        public bool IsOpen { get; protected set; }

        public string Open(string name)
        {
            IsOpen = false;

            _coreMotion = new CoreMotion(_wmx3Lib);
            _io = new Io(_wmx3Lib);

            int ret = _wmx3Lib.CreateDevice(PATH, DeviceType.DeviceTypeNormal, 5000);
            if (ret == ErrorCode.None)
            {
                ret = _wmx3Lib.SetDeviceName(name);
                _ecLib = new Ecat(_wmx3Lib);

                // Strat Communication
                for (uint i = 0; i < 100; i++)
                {
                    _wmx3Lib.StartCommunication(5000);
                    _wmx3Lib.GetEngineStatus(ref _engStatus);
                    if (_engStatus.State == EngineState.Communicating)
                    {
                        IsOpen = true;

                        break;
                    }
                }

                if (!IsOpen)
                { return "ERROR : Communication fail."; }
            }
            else
            { return $"ERROR : Device create fail."; }

            _coreMotion.Config.GetAxisParam(ref AxisParm);
            _coreMotion.Config.GetParam(ref SysParm);

            return Define.SUCCESS;
        }

        public string Close()
        {
            if (IsOpen)
            {
                _wmx3Lib.StopCommunication();
            }
            _wmx3Lib.CloseDevice();
            _wmx3Lib.Dispose();

            return Define.SUCCESS;
        }

        public string GetError(int code)
        {
            return WMX3Api.ErrorToString(code);
        }

        /// <summary>
        /// 제어기 내의 모터의 연결된 순서를 반환
        /// </summary>
        /// <param name="alias"></param>
        /// <returns></returns>
        public int GetSlaveID(int alias)
        {
            _ecLib.GetMasterInfo(_ecInfo);

            if ((_ecInfo.State & EcStateMachine.Op) == 0 || _ecInfo.NumOfSlaves <= 0)
                return -1;

            for (int i = 0; i < _ecInfo.NumOfSlaves; i++)
            {
                var slave = _ecInfo.Slaves[i];
                if (slave.NumOfAxes > 0 && slave.Alias == alias)
                    return slave.Id;
            }

            return -1;
        }

        public int ReadSDO(int slave, int index, int sub, uint size)
        {
            byte[] buff = new byte[4];
            uint err = 0;

            int ret = _ecLib.SdoUpload(slave, index, sub, buff, ref size, ref err);
            if (ret != ErrorCode.None)
            {
                return 0;
            }

            return BitConverter.ToInt32(buff, 0);
        }

        public int WriteSDO(int slave, int index, int sub, int val)
        {
            byte[] buff = BitConverter.GetBytes(val);
            uint err = 0;

            int ret = _ecLib.SdoDownload(slave, index, sub, buff, ref err);
            if (ret != ErrorCode.None)
            {
                return ret;
            }

            return 0;
        }

        public int ReadPDO(int slave, int index, int sub, uint size)
        {
            byte[] buff = new byte[4];

            int ret = _ecLib.PdoRead(slave, index, sub, buff, ref size);
            if (ret != ErrorCode.None)
            {
                return 0;
            }

            return BitConverter.ToInt32(buff, 0);
        }

        public int WritePDO(int slave, int index, int sub, int val)
        {
            byte[] buff = BitConverter.GetBytes(val);
            int ret = _ecLib.TxPdoWrite(slave, index, sub, buff);
            if (ret != ErrorCode.None)
            {
                return ret;
            }

            return 0;
        }
    }
}

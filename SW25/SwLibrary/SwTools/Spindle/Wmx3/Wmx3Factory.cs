using System;
using System.Collections.Generic;
using System.Threading;
using WMX3ApiCLR;
using WMX3ApiCLR.EcApiCLR;

namespace SwTools.Spindle.Wmx3
{
    public class Wmx3Factory : Wmx3Controller, IDisposable
    {
        private Thread _thread;
        private bool _isLoop = true;

        private CoreMotionStatus _status = new CoreMotionStatus();
        public CoreMotionStatus Status => _status;
        public CoreMotion Core => _coreMotion;
        public Ecat EcLib => _ecLib;

        private Dictionary<int, SplSetting> _map;

        public Dictionary<int, double> Current { get; private set; } = new Dictionary<int, double>();
        public Dictionary<int, double> Load { get; private set; } = new Dictionary<int, double>();
        public Dictionary<int, double> Temp { get; private set; } = new Dictionary<int, double>();
        public Dictionary<int, double> Error { get; private set; } = new Dictionary<int, double>();

        public Wmx3Factory(Dictionary<int, SplSetting> map)
        {
            _map = map;
            foreach (var setting in _map)
            {
                Current[setting.Key] = 0;
                Load[setting.Key] = 0;
                Temp[setting.Key] = 0;
            }

            _thread = new Thread(new ThreadStart(_Loop));
            _thread.Start();
        }

        private void _Loop()
        {
            while (_isLoop)
            {
                if (!IsOpen) { continue; }

                _coreMotion.GetStatus(ref _status);
                foreach (var setting in _map)
                {
                    //Current[setting.Key] = ReadPDO(setting.Value.Init.SlaveID, 0x6075, 0, 2);
                    //Load[setting.Key] = ReadSDO(setting.Value.Init.SlaveID, 0x2041, 0, 4);
                    Load[setting.Key] = ReadPDO(setting.Value.Init.SlaveID, 0x6078, 0, 2);
                    Temp[setting.Key] = ReadSDO(setting.Value.Init.SlaveID, 0x203F, 0, 4);
                    Error[setting.Key] = ReadPDO(setting.Value.Init.SlaveID, 0x2046, 0, 2);
                }
                Thread.Sleep(1);
            }
        }

        public void Dispose()
        {
            _isLoop = false;
            if (_thread != null && _thread.IsAlive)
            {
                _thread.Abort(); // 또는 플래그 사용해 루프 종료 유도
            }
            _thread = null;
        }
    }
}

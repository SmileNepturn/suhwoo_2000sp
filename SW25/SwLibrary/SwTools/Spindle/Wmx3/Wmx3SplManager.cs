using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Spindle.Wmx3
{
    public class Wmx3SplManager : SplBase, ISplManager
    {
        
        private readonly Wmx3Factory _factory;

        public Wmx3SplManager(int[] spls, string path)
        {
            PATH = path;            

            foreach (var pair in spls)
            {
                _settingMap[pair] = new SplSetting();
                _settingMap[pair].Init.SwID = pair;
                _settingMap[pair].Init.HwID = pair;
            }

            Load();

            _factory = new Wmx3Factory(_settingMap);

            foreach (var pair in spls)
            {
                _axisMap[pair] = new Wmx3Spl(pair, _factory, _settingMap[pair]);
            }
        }

        public string Open()
        {
            string ret = _factory.Open("Spindle");
            if (ret == Define.SUCCESS)
            {
                foreach (var axis in _axisMap.Keys)
                {
                    _settingMap[axis].Init.SlaveID = _factory.GetSlaveID(_settingMap[axis].Init.HwID);
                    // 속도모드로 변경
                    _factory.Core.AxisControl.SetAxisCommandMode(axis, WMX3ApiCLR.AxisCommandMode.Velocity);
                }
            }

            return ret;
        }

        public string Close()
        {
            _factory.Dispose();
            return _factory.Close();
        }
    }
}

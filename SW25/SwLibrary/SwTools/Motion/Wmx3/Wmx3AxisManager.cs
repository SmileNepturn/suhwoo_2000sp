using System.Collections.Generic;
using System.Linq;

namespace SwTools.Motion.WMX3
{
    public class Wmx3AxisManager: AxisBase, IAxisManager
    {        
        private readonly Wmx3Factory _factory;
        
        public Wmx3AxisManager(List<int> enumToAxisMap, string path)
        {
            _path = path;
            _factory = new Wmx3Factory();

            foreach (var pair in enumToAxisMap)
            {
                _settingMap[pair] = new AxisSetting();
                _settingMap[pair].Init.SwID = pair;
                _settingMap[pair].Init.HwID = pair;
            }

            Load();

            foreach (var pair in enumToAxisMap)
            {
                _axisMap[pair] = new Wmx3Axis(pair, _factory, _settingMap[pair]);
            }
        }

        public string Open()
        {
            string ret = _factory.Open("Motion");
            if (ret == Define.SUCCESS)
            {
                int cnt = _axisMap.Keys.Count;
                for (int i = 0; i < cnt; i++)
                {
                    int axis = _axisMap.Keys.ElementAt(i);
                    int hwId = _settingMap[axis].Init.HwID;
                    
                    _settingMap[axis].Init.SlaveID = _factory.GetSlaveID(hwId - _settingMap[axis].Init.SubIndex); 
                    _factory.AxisParm.AxisCommandMode[hwId] = WMX3ApiCLR.AxisCommandMode.Position;
                    _factory.AxisParm.AbsoluteEncoderMode[hwId] = true;
                    _factory.AxisParm.AbsoluteEncoderHomeOffset[hwId] = 0;
                    // _factory.SysParm.FeedbackParam[hwId].InPosWidth = 10;
                }

                _factory.SetPara();
            }

            Save();

            return ret;
        }
        
        public string Close()
        {
            _factory.Dispose();
            return  _factory.Close();            
        }

        public void NCG_Start(int index, int axis, double startPos, double endPos, int byteAddr, int bitAddr, bool isForward)
        {
            _factory.NCG_EventSet(index,
                                  _settingMap[axis].Init.HwID,
                                  startPos * _settingMap[axis].Init.PP1, 
                                  endPos * _settingMap[axis].Init.PP1, 
                                  byteAddr, 
                                  bitAddr, 
                                  isForward);
        }

        public void NCG_End(int index)
        {
            _factory.NCG_EvnetEnd(index);
        }
    }
}

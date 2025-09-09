using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SwUtil.Files;

namespace SwTools.Motion
{
    public class VrAxisManager: AxisBase, IAxisManager
    {
        private Thread _thread;
        private bool _isLoop = true;

        public VrAxisManager(List<int> enumToAxisMap, string path)
        {
            _path = path;

            foreach (var pair in enumToAxisMap)
            {
                _settingMap[pair] = new AxisSetting();
                _settingMap[pair].Init.SwID = pair;
                _settingMap[pair].Init.HwID = pair;
            }

            Load();

            foreach (var pair in enumToAxisMap)
            {
                _axisMap[pair] = new VrAxis(pair, _settingMap[pair]);
            }

            _thread = new Thread(new ThreadStart(_Loop));
            _thread.IsBackground = true;
            _thread.Start();
        }

        private void _Loop()
        {
            while (_isLoop)
            {
                foreach(IAxis axis in  _axisMap.Values)
                {
                    ((VrAxis)axis).Update();
                }
                Thread.Sleep(1);
            }
        }
                
        public string Open() 
        {
            Save();
            return Define.SUCCESS;
        }
                
        public string Close()
        {
            _isLoop = false;
            if (_thread != null && _thread.IsAlive)
            {
                _thread.Join(1000); // 또는 플래그 사용해 루프 종료 유도
            }

            _thread = null;

            return Define.SUCCESS;
        }

        public void NCG_Start(int index, int axis, double startPos, double endPos, int byteAddr, int bitAddr, bool isForward)
        {
            
        }

        public void NCG_End(int index)
        {
            
        }
    }
}

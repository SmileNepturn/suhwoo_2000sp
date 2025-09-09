using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Spindle
{
    public class VrSplManager : SplBase, ISplManager
    {
        public VrSplManager(int[] spls, string path)
        {
            PATH = path;

            foreach (var pair in spls)
            {
                _settingMap[pair] = new SplSetting();
                _settingMap[pair].Init.SwID = pair;
                _settingMap[pair].Init.HwID = pair;
            }

            Load();

            foreach (var pair in spls)
            {
                _axisMap[pair] = new VrSpl(pair, _settingMap[pair]);
            }
        }

        public string Open()
        {
            return Define.SUCCESS;
        }

        public string Close()
        {
            return Define.SUCCESS;
        }
    }
}

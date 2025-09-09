using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Probe.Keyence
{
    public class KeyencePrbManager : ProbeBase, IPrbManager
    {
        public KeyencePrbManager(int count, string path)
        {
            PATH = path;
            for (int i = 0; i < count; i++)
            {
                _settingMap[i] = new ProbeSetting();
            }

            Load();

            for (int i = 0; i < count; i++)
            {
                _probeMap[i] = new KeyenceProbe(_settingMap[i]);
            }
        }
    }
}

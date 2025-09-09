using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Probe
{
    public class VrPrbManager : ProbeBase, IPrbManager
    {
        public VrPrbManager(int count, string path)
        {
            PATH = path;
            for (int i = 0; i < count; i++)
            {
                _probeMap[i] = new VrProbe();
                _settingMap[i] = new ProbeSetting();
            }

            Load();
        }

        
    }
}

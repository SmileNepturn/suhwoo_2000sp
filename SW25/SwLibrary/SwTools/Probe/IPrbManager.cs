using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Probe
{
    public interface IPrbManager
    {
        ProbeSetting GetSetting(int num);
        IProbe GetProbe(int num);
        void Save();
        void Load();
    }
}

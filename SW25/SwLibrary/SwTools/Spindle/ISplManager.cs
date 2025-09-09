using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Spindle
{
    public interface ISplManager
    {
        ISpl GetSpl(int num);

        SplRuntimeSetting GetRunSetting(int num);

        SplInitSetting GetInitSetting(int num);

        void Save();

        void Load();

        string Open();
        string Close();
    }
}

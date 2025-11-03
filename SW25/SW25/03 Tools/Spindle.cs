using SwTools.Spindle;
using SwTools.Spindle.Wmx3;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public enum ESpl
    {
        STAGE1 = 0,
        STAGE2 = 1,
    }

    public static class Spindle
    {
        private static ISplManager _manager;
        public static ISplManager Manager => _manager;

        private static List<int> _map = new List<int>();
        public static List<int> Map => _map;

        public static void Initialize()
        {

            _map.Add((int)ESpl.STAGE1);
            _map.Add((int)ESpl.STAGE2);

            //List<int> _map = new List<int>
            //{
            //    ,
            //    (int)ESpl.STAGE2,
            //};

            if (Data.IsVirtual)
            { _manager = new VrSplManager(_map.ToArray(), Paths.TOOLS_SPINDLE); }
            else
            { _manager = new Wmx3SplManager(_map.ToArray(), Paths.TOOLS_SPINDLE); }
        }
    }
}

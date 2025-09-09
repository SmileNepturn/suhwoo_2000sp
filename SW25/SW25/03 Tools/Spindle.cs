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
        GRIND1 = 0,
    }

    public static class Spindle
    {
        private static ISplManager _manager;
        public static ISplManager Manager => _manager;

        private static List<int> _map = new List<int>();
        public static List<int> Map => _map;

        public static void Initialize()
        {
            List<int> _map = new List<int>
            {
                (int)ESpl.GRIND1
            };

            if (Data.IsVirtual)
            { _manager = new VrSplManager(_map.ToArray(), Paths.TOOLS_SPINDLE); }
            else
            { _manager = new Wmx3SplManager(_map.ToArray(), Paths.TOOLS_SPINDLE); }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwTools.Motion;
using SwTools.Motion.WMX3;

namespace SW25
{
    /// <summary>
    /// Axis Index
    /// 축 인덱스
    /// </summary>
    public enum EAx
    {
        NONE = -1,
        GRIND_X = 0,//1,
        GRIND_Y = 1,//3,
        GRIND_Z = 2,//5,
        GRIND_PZ = 3,//4,
        GRIND_DZ = 4,//2,
    }

    public static class Motion
    {
        private static IAxisManager _manager;
        public static IAxisManager Manager => _manager;

        private static List<int> _map = new List<int>();
        public static List<int> Map => _map;

        public static void Initiailize()
        {
            _map = new List<int>
            {
                (int)EAx.GRIND_X,
                (int)EAx.GRIND_Y,
                (int)EAx.GRIND_Z,
                (int)EAx.GRIND_PZ,
                (int)EAx.GRIND_DZ
            };
            if (Data.IsVirtual)
            { _manager = new VrAxisManager(_map, Paths.TOOLS_MOTION); }
            else
            { _manager = new Wmx3AxisManager(_map, Paths.TOOLS_MOTION); }
        }

        public static IAxis GetAxis(EAx axis)
        {
            return _manager.GetAxis((int)axis);
        }

        public static string Safty(EAx axis, double pos)
        {
            string ret = GetAxis(axis).IsReady(true);
            if (ret != SwTools.Define.SUCCESS)
            {
                return ret;
            }

            if (pos > Manager.GetRunSetting((int)axis).PotLimitPos)
            {
                return "ERROR:The set position has exceeded the maximum limit.";
            }

            if (pos < Manager.GetRunSetting((int)axis).NotLimitPos)
            {
                return "ERROR:The set position is less than the minimum limit.";
            }

            switch (axis)
            {
                case EAx.GRIND_X:
                    {
                        if (!GetAxis(EAx.GRIND_PZ).IsStop(PosSystem.Grinds[0].PrbZ_Wait))
                            return "ERROR:The probe Z-axis is not in the wait position.";
                        break;
                    }
                case EAx.GRIND_Y:
                    {
                        if (!GetAxis(EAx.GRIND_PZ).IsStop(PosSystem.Grinds[0].PrbZ_Wait))
                            return "ERROR:The probe Z-axis is not in the wait position.";
                        break;
                    }
                case EAx.GRIND_Z:
                    {
                        break;
                    }
                case EAx.GRIND_PZ:
                    {
                        break;
                    }
                case EAx.GRIND_DZ:
                    {
                        break;
                    }
            }

            return Globals.NONE;
        }
    }
}

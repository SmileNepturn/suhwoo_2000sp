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

        //GRIND_X = 0,//1,
        //GRIND_Y = 1,//3,
        //GRIND_Z = 2,//5,
        //GRIND_PZ = 3,//4,
        //GRIND_DZ = 4,//2,


        IN_CONV_R1,         // In Conveyor 회전 R축 Master
        IN_CONV_R2,         // In Conveyor 회전 R축 Slave
        IN_CONV_Y1,         // In Conveyor 폭 조정 Y축
        IN_CONV_Y2,         // In Conveyor 위치 이동 Y축
        IN_CONV_BY,         // In Conveyor BCR Y축

        IN_RAIL_Y,          // In rail 자재 폭 조절 Y축
        IN_RAIL_X,          // In Rail Feeder X축
        IN_RAIL_Z,          // In Rail Lifter Z축

        DRYER_X,            // Dryer Pusher X축
        DRYER_Z,            // Dryer Z축
        DRYER_R,            // Dryer Rotate R축
        DRYER_SR,           // Dryer Swing R축

        OUT_CONV_R1,          // Out Conveyor 회전 R축 Master
        OUT_CONV_R2,          // Out Conveyor 회전 R축 Slave
        OUT_CONV_Y1,          // Out Conveyor 폭 조정 Y축
        OUT_CONV_Y2,          // Out Conveyor 위치 이동 Y축

        PICKER1_X,          // Picker 1 X축
        PICKER1_Z,          // Picker 1 Z축
        PICKER1_R,          // Picker 1 R축

        PICKER2_X,          // Picker 2 X축
        PICKER2_Z,          // Picker 2 Z축
        PICKER2_R,          // Picker 2 R축


        STAGE1_Y,           // Stage 1 Y축 (Table) 
        STAGE1_Z,           // Stage 1 Z축 (Spindle)
        STAGE1_PX,          // Stage 1 Probe X축
        STAGE1_PZ,          // Stage 1 Probe Z축
        STAGE1_DZ,          // Stage 1 Dresser Z축
        STAGE1_R,           // Stage 1 Spindle R축
        STAGE1_VX,          // Stage 1 Vision X축

        STAGE2_Y,           // Stage 2 Y축 (Table) 
        STAGE2_Z,           // Stage 2 Z축 (Spindle)
        STAGE2_PX,          // Stage 2 Probe X축
        STAGE2_PZ,          // Stage 2 Probe Z축
        STAGE2_DZ,          // Stage 2 Dresser Z축
        STAGE2_R,           // Stage 2 Spindle R축

       // MAX_AxisCount,      // 최대 축

    }

    // Motion 동작을 지령하는 함수에서의 동작 구분
    public enum EMotCmd
    {
        Check = 0,              // 완료 여부 조사
        Move = 1,               // 이동 지령
        Cancel = 2,             // 이동을 정지 시킨다.
    }

    public static class Motion
    {
        private static IAxisManager _manager;
        public static IAxisManager Manager => _manager;

        private static List<int> _map = new List<int>();
        public static List<int> Map => _map;

        public static void Initiailize()
        {
            _map = new List<int>();

            // List에 각 축의 번호를 추가한다.
            foreach (EAx axis in Enum.GetValues(typeof(EAx)))
            {
                //if ((int)axis >= 0)
                {
                    _map.Add((int)axis);

                }
            }


            if (Data.IsVirtual)
            { 
                _manager = new VrAxisManager(_map, Paths.TOOLS_MOTION); 
            }
            else
            {   _manager = new Wmx3AxisManager(_map, Paths.TOOLS_MOTION); 
            }
        }

        // Axis의 정보에 EAx 값을 AxisID로 지정한다.
        public static void InitAxisID()
        {
            IAxis pAxis;

            for (int i = 0; i < _map.Count; i++)
            {
                // 축 정보를 가져와서 EAx 값을 대입
                pAxis = GetAxis((EAx)_map[i]);
                pAxis.AxisID = _map[i];                   // Axis ID를 대입시켜준다.
            }
        }


        public static IAxis GetAxis(EAx axis)
        {
            return _manager.GetAxis((int)axis);
        }

        public static string Safty(EAx axis, double pos = 9999)
        {
            if (Data.Level == ELevel.MASTER)            // Master인 경우 Skip
            { return SwTools.Define.SUCCESS; }

            bool isLimit = false;
            bool isFwd = false;
            if (pos != 9999)
            {
                if (pos > Manager.GetRunSetting((int)axis).PotLimitPos)
                {
                    return "ERROR:The set position has exceeded the maximum limit.";
                }

                if (pos < Manager.GetRunSetting((int)axis).NotLimitPos)
                {
                    return "ERROR:The set position is less than the minimum limit.";
                }

                isLimit = true;
                isFwd = pos >= GetAxis(axis).GetEnc();
            }

            string ret = GetAxis(axis).IsReady(true, isLimit, isFwd);
            if (ret != SwTools.Define.SUCCESS)
            {
                return ret;
            }


            switch (axis)
            {
                //case EAx.STAGE1_Y:
                //    {
                //        if (!GetAxis(EAx.STAGE1_PZ).IsStop(PosSystem.Grinds[0].PrbZ_Wait))
                //            return "ERROR:The probe Z-axis is not in the wait position.";
                //        break;
                //    }
                //case EAx.GRIND_Y:
                //    {
                //        if (!GetAxis(EAx.STAGE1_PZ).IsStop(PosSystem.Grinds[0].PrbZ_Wait))
                //            return "ERROR:The probe Z-axis is not in the wait position.";
                //        break;
                //    }


                case EAx.IN_CONV_R1:         // In Conveyor 회전 R축 Master
                case EAx.IN_CONV_R2:         // In Conveyor 회전 R축 Slave
                case EAx.IN_CONV_Y1:         // In Conveyor 폭 조정 Y축
                case EAx.IN_CONV_Y2:         // In Conveyor 위치 이동 Y축
                case EAx.IN_CONV_BY:         // In Conveyor BCR Y축

                case EAx.IN_RAIL_Y:          // In rail 자재 폭 조절 Y축
                case EAx.IN_RAIL_X:          // In Rail Feeder X축
                case EAx.IN_RAIL_Z:          // In Rail Lifter Z축

                case EAx.PICKER1_X:          // Picker 1 X축
                case EAx.PICKER1_Z:          // Picker 1 Z축
                case EAx.PICKER1_R:          // Picker 1 R축

                case EAx.PICKER2_X:          // Picker 2 X축
                case EAx.PICKER2_Z:          // Picker 2 Z축
                case EAx.PICKER2_R:          // Picker 2 R축

                case EAx.DRYER_X:            // Dryer Pusher X축
                case EAx.DRYER_Z:            // Dryer Z축
                case EAx.DRYER_R:            // Dryer Rotate R축
                case EAx.DRYER_SR:           // Dryer Swing R축

                case EAx.OUT_CONV_R1:          // Out Conveyor 회전 R축 Master
                case EAx.OUT_CONV_R2:          // Out Conveyor 회전 R축 Slave
                case EAx.OUT_CONV_Y1:          // Out Conveyor 폭 조정 Y축
                case EAx.OUT_CONV_Y2:          // Out Conveyor 위치 이동 Y축
                    break;

                case EAx.STAGE1_Y:           // Stage 1 Y축 (Table) 
                    if (!GetAxis(EAx.STAGE1_PZ).IsStop(PosBase.Grinds[0].PrbZ_Wait))
                    {
                        return "ERROR:The probe Z-axis is not in the wait position.";
                    }
                    break;

                case EAx.STAGE1_Z:           // Stage 1 Z축 (Spindle)
                    break;

                case EAx.STAGE1_PX:          // Stage 1 Probe X축
                    if (!GetAxis(EAx.STAGE1_PZ).IsStop(PosBase.Grinds[0].PrbZ_Wait))
                    {
                        return "ERROR:The probe Z-axis is not in the wait position.";
                    }
                    break;

                case EAx.STAGE1_PZ:          // Stage 1 Probe Z축
                case EAx.STAGE1_DZ:          // Stage 1 Dresser Z축
                case EAx.STAGE1_R:           // Stage 1 Spindle R축
                case EAx.STAGE1_VX:          // Stage 1 Vision X축

                case EAx.STAGE2_Y:           // Stage 2 Y축 (Table) 
                case EAx.STAGE2_Z:           // Stage 2 Z축 (Spindle)
                case EAx.STAGE2_PX:          // Stage 2 Probe X축
                case EAx.STAGE2_PZ:          // Stage 2 Probe Z축
                case EAx.STAGE2_DZ:          // Stage 2 Dresser Z축
                case EAx.STAGE2_R:           // Stage 2 Spindle R축
                    break;


            }

            return Globals.NONE;
        }
    }
}

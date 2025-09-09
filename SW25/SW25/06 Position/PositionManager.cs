using SW25.PosUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public static class PositionManager
    {
        public static Dictionary<ESequence, List<VwPosItem>> List { get; private set; }
        public static void Initialize()
        {
            List = new Dictionary<ESequence, List<VwPosItem>>();
            _InitGrind(ESequence.GRIND1);
        }

        private static void _InitGrind(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();
            int num = seq == ESequence.GRIND1 ? 0 : 1;
            // Table Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                EAx.GRIND_X,
                () => PosSystem.Grinds[num].Tbl_Wait,
                (val) => PosSystem.Grinds[num].Tbl_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Table Clean Start",
                EAx.GRIND_X,
                () => PosSystem.Grinds[num].Tbl_CleanS,
                (val) => PosSystem.Grinds[num].Tbl_CleanS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Table Clean End",
                EAx.GRIND_X,
                () => PosSystem.Grinds[num].Tbl_CleanE,
                (val) => PosSystem.Grinds[num].Tbl_CleanE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Grinding Start",
                EAx.GRIND_X,
                () => PosSystem.Grinds[num].Tbl_GrdS,
                (val) => PosSystem.Grinds[num].Tbl_GrdS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Grinding End",
                EAx.GRIND_X,
                () => PosSystem.Grinds[num].Tbl_GrdE,
                (val) => PosSystem.Grinds[num].Tbl_GrdE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Dressing Start",
                EAx.GRIND_X,
                () => PosSystem.Grinds[num].Tbl_DrsS,
                (val) => PosSystem.Grinds[num].Tbl_DrsS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Dressing End",
                EAx.GRIND_X,
                () => PosSystem.Grinds[num].Tbl_DrsE,
                (val) => PosSystem.Grinds[num].Tbl_DrsE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Probe Meets Tool Setter",
                EAx.GRIND_X,
                () => PosBase.Grinds[num].Tbl_Ts2Prb,
                (val) => PosBase.Grinds[num].Tbl_Ts2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Spindle Meets Tool Setter",
                EAx.GRIND_X,
                () => PosBase.Grinds[num].Tbl_Ts2Spl,
                (val) => PosBase.Grinds[num].Tbl_Ts2Spl = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Meets Tool Setter",
                EAx.GRIND_X,
                () => PosBase.Grinds[num].Tbl_Ts2Lsr,
                (val) => PosBase.Grinds[num].Tbl_Ts2Lsr = val
            ));
            // Probe Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                EAx.GRIND_Y,
                () => PosSystem.Grinds[num].Prb_Wait,
                (val) => PosSystem.Grinds[num].Prb_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Porbe Meets Tool Setter",
                EAx.GRIND_Y,
                () => PosBase.Grinds[num].Prb_Ts2Prb,
                (val) => PosBase.Grinds[num].Prb_Ts2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 1 Meets Probe",
                EAx.GRIND_Y,
                () => PosBase.Grinds[num].Prb_Head[0],
                (val) => PosBase.Grinds[num].Prb_Head[0] = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 2 Meets Probe",
                EAx.GRIND_Y,
                () => PosBase.Grinds[num].Prb_Head[1],
                (val) => PosBase.Grinds[num].Prb_Head[1] = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 3 Meets Probe",
                EAx.GRIND_Y,
                () => PosBase.Grinds[num].Prb_Head[2],
                (val) => PosBase.Grinds[num].Prb_Head[2] = val
            ));
            // Spindle Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                EAx.GRIND_Z,
                () => PosSystem.Grinds[num].SplZ_Wait,
                (val) => PosSystem.Grinds[num].SplZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Able",
                EAx.GRIND_Z,
                () => PosSystem.Grinds[num].SplZ_Able,
                (val) => PosSystem.Grinds[num].SplZ_Able = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Wheel Base Contact Tool Setter",
                EAx.GRIND_Z,
                () => PosBase.Grinds[num].Spl_WhlBaseValue,
                (val) => PosBase.Grinds[num].Spl_WhlBaseValue = val
            ));
            // Probe-Z Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                EAx.GRIND_PZ,
                () => PosSystem.Grinds[num].PrbZ_Wait,
                (val) => PosSystem.Grinds[num].PrbZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Down",
                EAx.GRIND_PZ,
                () => PosSystem.Grinds[num].PrbZ_Down,
                (val) => PosSystem.Grinds[num].PrbZ_Down = val
            ));
            // Dresser-Z Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                EAx.GRIND_DZ,
                () => PosSystem.Grinds[num].DrsZ_Wait,
                (val) => PosSystem.Grinds[num].DrsZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Up",
                EAx.GRIND_DZ,
                () => PosSystem.Grinds[num].DrsZ_Up,
                (val) => PosSystem.Grinds[num].DrsZ_Up = val
            ));
            // Value ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.VALUE,
                "Pin Measure Probe Value",
                EAx.NONE,
                () => PosBase.Grinds[num].Val_Pin2Prb,
                (val) => PosBase.Grinds[num].Val_Pin2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.VALUE,
                "Table Measure Probe Value",
                EAx.NONE,
                () => PosBase.Grinds[num].Val_Tbl2Prb,
                (val) => PosBase.Grinds[num].Val_Tbl2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.VALUE,
                "Dresser Base Measure Probe Value",
                EAx.NONE,
                () => PosBase.Grinds[num].Val_DrsBase2Prb,
                (val) => PosBase.Grinds[num].Val_DrsBase2Prb = val
            ));
        }
    }
}

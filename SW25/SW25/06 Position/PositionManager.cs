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
            _InitGrind(ESequence.STAGE1);
        }

        private static void _InitGrind(ESequence seq)
        {
            List[seq] = new List<VwPosItem>();
            int num = seq == ESequence.STAGE1 ? 0 : 1;
            // Table Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                EAx.STAGE1_Y,
                () => PosBase.Grinds[num].Tbl_Wait,
                (val) => PosBase.Grinds[num].Tbl_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Table Clean Start",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_CleanS,
                (val) => PosSystem.Grinds[num].Tbl_CleanS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Table Clean End",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_CleanE,
                (val) => PosSystem.Grinds[num].Tbl_CleanE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Grinding Start",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_GrdS,
                (val) => PosSystem.Grinds[num].Tbl_GrdS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Grinding End",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_GrdE,
                (val) => PosSystem.Grinds[num].Tbl_GrdE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wheel Dressing Start",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_DrsWhlS,
                (val) => PosSystem.Grinds[num].Tbl_DrsWhlS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wheel Dressing End",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_DrsWhlE,
                (val) => PosSystem.Grinds[num].Tbl_DrsWhlE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pad Dressing Start",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_DrsPadS,
                (val) => PosSystem.Grinds[num].Tbl_DrsPadS = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Pad Dressing End",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_DrsPadE,
                (val) => PosSystem.Grinds[num].Tbl_DrsPadE = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Dresser Change",
                EAx.STAGE1_Y,
                () => PosSystem.Grinds[num].Tbl_DrsChange,
                (val) => PosSystem.Grinds[num].Tbl_DrsChange = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Probe Meets Tool Setter",
                EAx.STAGE1_Y,
                () => PosBase.Grinds[num].Tbl_Ts2Prb,
                (val) => PosBase.Grinds[num].Tbl_Ts2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Spindle Meets Tool Setter",
                EAx.STAGE1_Y,
                () => PosBase.Grinds[num].Tbl_Ts2Spl,
                (val) => PosBase.Grinds[num].Tbl_Ts2Spl = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Meets Tool Setter",
                EAx.STAGE1_Y,
                () => PosBase.Grinds[num].Tbl_Ts2Lsr,
                (val) => PosBase.Grinds[num].Tbl_Ts2Lsr = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Table Grinding Start Position",
                EAx.STAGE1_Y,
                () => PosBase.Grinds[num].Tbl_TblGrdStart,
                (val) => PosBase.Grinds[num].Tbl_TblGrdStart = val
            ));
            List[seq].Add(new VwPosItem(
               EPosType.BASE,
               "Table Grinding End Position",
               EAx.STAGE1_Y,
               () => PosBase.Grinds[num].Tbl_TblGrdEnd,
               (val) => PosBase.Grinds[num].Tbl_TblGrdEnd = val
           ));
            // Probe Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                EAx.STAGE1_PX,
                () => PosBase.Grinds[num].Prb_Wait,
                (val) => PosBase.Grinds[num].Prb_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Porbe Meets Tool Setter",
                EAx.STAGE1_PX,
                () => PosBase.Grinds[num].Prb_Ts2Prb,
                (val) => PosBase.Grinds[num].Prb_Ts2Prb = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 1 Meets Probe",
                EAx.STAGE1_PX,
                () => PosBase.Grinds[num].Prb_Head[0],
                (val) => PosBase.Grinds[num].Prb_Head[0] = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 2 Meets Probe",
                EAx.STAGE1_PX,
                () => PosBase.Grinds[num].Prb_Head[1],
                (val) => PosBase.Grinds[num].Prb_Head[1] = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Laser Head 3 Meets Probe",
                EAx.STAGE1_PX,
                () => PosBase.Grinds[num].Prb_Head[2],
                (val) => PosBase.Grinds[num].Prb_Head[2] = val
            ));
            // Spindle Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wait",
                EAx.STAGE1_Z,
                () => PosBase.Grinds[num].SplZ_Wait,
                (val) => PosBase.Grinds[num].SplZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Able",
                EAx.STAGE1_Z,
                () => PosSystem.Grinds[num].SplZ_Able,
                (val) => PosSystem.Grinds[num].SplZ_Able = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.SYSTEM,
                "Wheel Change",
                EAx.STAGE1_Z,
                () => PosSystem.Grinds[num].SplZ_WhlChange,
                (val) => PosSystem.Grinds[num].SplZ_WhlChange = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Wheel Base Contact Tool Setter",
                EAx.STAGE1_Z,
                () => PosBase.Grinds[num].Spl_WhlBaseValue,
                (val) => PosBase.Grinds[num].Spl_WhlBaseValue = val
            ));
            // Probe-Z Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Wait (Up)",
                EAx.STAGE1_PZ,
                () => PosBase.Grinds[num].PrbZ_Wait,
                (val) => PosBase.Grinds[num].PrbZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Down (Measure)",
                EAx.STAGE1_PZ,
                () => PosBase.Grinds[num].PrbZ_Down,
                (val) => PosBase.Grinds[num].PrbZ_Down = val
            ));
            // Dresser-Z Axis ////////////////////////////////////////////////////////////
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Wait (Down/Measure)",
                EAx.STAGE1_DZ,
                () => PosBase.Grinds[num].DrsZ_Wait,
                (val) => PosBase.Grinds[num].DrsZ_Wait = val
            ));
            List[seq].Add(new VwPosItem(
                EPosType.BASE,
                "Up (Dressing)",
                EAx.STAGE1_DZ,
                () => PosBase.Grinds[num].DrsZ_Up,
                (val) => PosBase.Grinds[num].DrsZ_Up = val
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

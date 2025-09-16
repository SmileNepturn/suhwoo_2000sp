using SwComponent;
using SwUtil.File;
using System;
using System.IO;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwSett_RcpLst_Sum : UserControl
    {
        public VwSett_RcpLst_Sum() 
        {
            InitializeComponent();
        }

        public void Set(string group, string recipe)
        {
            Files.Recipe rcp = new Files.Recipe(group, recipe);
            rcp.Load(group, recipe);

            lbl_Width.Text = rcp.Width.ToString();
            lbl_Height.Text = rcp.Height.ToString();

            lbl_PmAirCycle.Text = rcp.Parm[0].Cycle.ToString();
            lbl_PmAirDepth.Text = rcp.Parm[0].Depth.ToString();
            lbl_PmTar.Text = rcp.Parm[1].TargetType.ToString();
            lbl_PmDir.Text = rcp.Parm[1].Direction.ToString();
            lbl_PmSpl.Text = rcp.Parm[1].Spindle.ToString();
            lbl_PmTbl.Text = rcp.Parm[1].Table.ToString();
            lbl_PmSpark.Text = rcp.Parm[1].Spark.ToString();

            lbl_LsrCnt.Text = rcp.Segment.Count.ToString();
            lbl_LsrHeight.Text = rcp.Segment.Height.ToString();
            lbl_LsrGapHeight.Text = rcp.Segment.GapHeight.ToString();
            lbl_LsrMeaGap.Text = rcp.Segment.MeasureGap.ToString();
            lbl_LsrMeaRange.Text = rcp.Segment.MeasureRange.ToString();
            lbl_LsrTblPos.Text = rcp.Segment.StartOffset.ToString();
        }
    }
}

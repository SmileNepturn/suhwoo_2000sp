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

            lbl_PmAirCycle.Text = rcp.PadPara.AirCycle.ToString();
            lbl_PmAirDepth.Text = rcp.PadPara.AirDepth.ToString();
            lbl_PmTar.Text = rcp.PadPara.TargetType.ToString();
            lbl_PmDir.Text = rcp.PadPara.Direction.ToString();
            lbl_PmSpl.Text = rcp.PadPara.Spindle.ToString();
            lbl_PmTbl.Text = rcp.PadPara.Table.ToString();
            lbl_PmSpark.Text = rcp.PadPara.Spark.ToString();

            lbl_LsrCnt.Text = rcp.Segment.Count.ToString();
            lbl_LsrHeight.Text = rcp.Segment.Height.ToString();
            lbl_LsrGapHeight.Text = rcp.Segment.GapHeight.ToString();
            lbl_LsrMeaGap.Text = rcp.Segment.MeasureGap.ToString();
            lbl_LsrMeaRange.Text = rcp.Segment.MeasureRange.ToString();
            lbl_LsrTblPos.Text = rcp.Segment.StartPos.ToString();
        }
    }
}

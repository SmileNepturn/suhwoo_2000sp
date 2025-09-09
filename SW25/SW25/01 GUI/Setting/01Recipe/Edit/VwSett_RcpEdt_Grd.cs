using SW25.Files;
using SwComponent;
using SwUtil;
using System;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwSett_RcpEdt_Grd : UserControl, IViewControl
    {
        public VwSett_RcpEdt_Grd() 
        {
            InitializeComponent();

            cmb_Target.Items.Clear();
            foreach (var item in Enum.GetValues(typeof(EPadTarget)))
            {
                cmb_Target.Items.Add(item.ToString());
            }

            cmb_Dir.Items.Clear();
            foreach (var item in Enum.GetValues(typeof(EDirection)))
            {
                cmb_Dir.Items.Add(item.ToString());
            }
        }

        public void Open()
        {
            Set();
        }

        public void Close()
        {

        }

        public void Release()
        {

        }

        public void OnTick()
        {

        }

        public void Get()
        {
            Data.TempRecipe.PadPara = new TPadGrdParameter
            {
                AirCycle = SwMath.ToDouble(txt_AirCycle.Text),
                AirDepth = SwMath.ToDouble(txt_AirDepth.Text),
                SplLoad = SwMath.ToDouble(txt_AirCurr.Text),
                TargetType = (EPadTarget)cmb_Target.SelectedIndex,
                Direction = (EDirection)cmb_Dir.SelectedIndex,
                Spindle = SwMath.ToInt(txt_Spl.Text),
                Table = SwMath.ToDouble(txt_Tbl.Text),
                Depth = SwMath.ToDouble(txt_Depth.Text),
                Spark = SwMath.ToInt(txt_Spark.Text),
                LoopCnt = SwMath.ToInt(txt_Loop.Text),
            };
        }

        public void Set()
        {
            txt_AirCycle.Text = Data.TempRecipe.PadPara.AirCycle.ToString();
            txt_AirDepth.Text = Data.TempRecipe.PadPara.AirDepth.ToString();
            txt_AirCurr.Text = Data.TempRecipe.PadPara.SplLoad.ToString();

            cmb_Target.SelectedIndex = (int)Data.TempRecipe.PadPara.TargetType;
            cmb_Dir.SelectedIndex = (int)Data.TempRecipe.PadPara.Direction;
            txt_Spl.Text = Data.TempRecipe.PadPara.Spindle.ToString();
            txt_Tbl.Text = Data.TempRecipe.PadPara.Table.ToString();
            txt_Depth.Text = Data.TempRecipe.PadPara.Depth.ToString();
            txt_Spark.Text = Data.TempRecipe.PadPara.Spark.ToString();
            txt_Loop.Text = Data.TempRecipe.PadPara.LoopCnt.ToString();
        }
    }
}

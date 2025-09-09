using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SW25.Files;
using SwComponent;
using SwUtil;

namespace SW25.MessageUI.Wait
{
    public partial class VwMsgWait_Main : UserControl, ICloseRequestable, IViewControl
    {
        public event EventHandler CloseRequested;

        public VwMsgWait_Main() : base()
        {
            InitializeComponent();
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
            bool isTeach = !Io.Get(EIo.X_MAIN_SAFTY_MODE_KEY);
            lbl_Key.Text = isTeach ? "TEACH" : "AUTO";
            lbl_Key.BackColor = Globals.COLOR_GL[!isTeach];
            ckb_Lock1.Checked = Io.Get(EIo.Y_MAIN_DOOR1_LOCK);
            ckb_Lock1.Text = ckb_Lock1.Checked ? "DOOR #1\nLOCK" : "DOOR #1\nUNLOCK";
            lbl_Lock1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_DOOR1_UNLOCK)];
            lbl_Lock1.Text = Io.Get(EIo.X_MAIN_DOOR1_UNLOCK) ? "DOOR #1\nUNLOCK" : "DOOR #1\nLOCK";
            lbl_Auto.Text = Io.Get(EIo.Y_MAIN_SAFTY_KEY_LOCK) ? "AUTO MODE\nALLOWED" : "AUTO MODE\nNOT ALLOWED";
            lbl_Auto.BackColor = Globals.COLOR_GR[Io.Get(EIo.Y_MAIN_SAFTY_KEY_LOCK)];

            if (pnl_Safty.Enabled != isTeach) pnl_Safty.Enabled = isTeach;

            if (btn_Finish.Enabled != !isTeach) btn_Finish.Enabled = !isTeach;
            if (btn_Continue.Enabled != !isTeach) btn_Continue.Enabled = !isTeach;
        }

        public void Get()
        {
            Data.Grind[0].Recipe.PadPara = new TPadGrdParameter
            {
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
            lbl_Id.Text = Data.Grind[0].StripID;
            lbl_Recipe.Text = Data.Grind[0].Recipe.Name;
            lbl_Pad.Text = Data.Grind[0].Pad.Name;

            cmb_Target.SelectedIndex = (int)Data.Grind[0].Recipe.PadPara.TargetType;
            cmb_Dir.SelectedIndex = (int)Data.Grind[0].Recipe.PadPara.Direction;
            txt_Spl.Text = Data.Grind[0].Recipe.PadPara.Spindle.ToString();
            txt_Tbl.Text = Data.Grind[0].Recipe.PadPara.Table.ToString();
            txt_Depth.Text = Data.Grind[0].Recipe.PadPara.Depth.ToString();
            txt_Spark.Text = Data.Grind[0].Recipe.PadPara.Spark.ToString();
            txt_Loop.Text = Data.Grind[0].Recipe.PadPara.LoopCnt.ToString();
        }

        private void btn_Continue_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void btn_Finish_Click(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        private void ckb_Lock_Click(object sender, EventArgs e)
        {
            if (Io.Get(EIo.X_MAIN_SAFTY_MODE_KEY)) { return; }

            Io.Set(EIo.Y_MAIN_DOOR1_LOCK);
        }
    }
}

using SW25.GUI.IoUI;
using SwComponent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25.GUI
{
    
    public partial class VwManual_Picker : UserControl, IViewControl
    {
        public VwManual_Picker() : base()
        {
            InitializeComponent();

        }

        public void Open()
        {

        }

        public void Close()
        {
           
        }

        public void Release()
        {
            
        }

        public void OnTick()
        {
            bool isEnable = Data.IsRunAllow && Data.IsEnable;
            //btn_WhlReplace.Enabled = isEnable;
            //btn_DrsReplace.Enabled = isEnable;

            //ckb_AllWater.Enabled = Data.IsEnable;
            //ckb_AirPurge.Enabled = Data.IsEnable;

            var axes = SeqManager.GetAxesList(ESequence.PICKER1);
            lbl_AixsX.Text = Motion.GetAxis(axes[0])?.GetEnc().ToString("F4") ?? "N/A";
            lbl_AixsZ.Text = Motion.GetAxis(axes[1])?.GetEnc().ToString("F4") ?? "N/A";
            lbl_AixsR.Text = Motion.GetAxis(axes[2])?.GetEnc().ToString("F4") ?? "N/A";

            var axes2 = SeqManager.GetAxesList(ESequence.PICKER2);
            lbl_AixsX_2.Text = Motion.GetAxis(axes2[0])?.GetEnc().ToString("F4") ?? "N/A";
            lbl_AixsZ_2.Text = Motion.GetAxis(axes2[1])?.GetEnc().ToString("F4") ?? "N/A";
            lbl_AixsR_2.Text = Motion.GetAxis(axes2[2])?.GetEnc().ToString("F4") ?? "N/A";

        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void btn_stop_Click(object sender, EventArgs e)
        {

        }

        private void btn_TClean_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }

        private void btn_Wait_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {

        }
    }
}

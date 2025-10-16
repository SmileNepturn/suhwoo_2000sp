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
using SwTools.Motion;
using SwUtil;

namespace SW25.GUI
{
    
    public partial class VwManual_Dryer : UserControl, IViewControl
    {
        public VwManual_Dryer() : base()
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
            var axes = SeqManager.GetAxesList(ESequence.DRYER);
            if (axes.Count >= 4)
            {
                // enum → IAxis
                var axisX = Motion.GetAxis(axes[0]);
                var axisZ = Motion.GetAxis(axes[1]);
                var axisR = Motion.GetAxis(axes[2]);
                var axisSR = Motion.GetAxis(axes[3]);

                //GetEnc() 값 읽기
                lbl_DryX.Text = axisX?.GetEnc().ToString("F4") ?? "N/A";
                lbl_DryZ.Text = axisZ?.GetEnc().ToString("F4") ?? "N/A";
                lbl_DryR.Text = axisR?.GetEnc().ToString("F4") ?? "N/A";
                lbl_DrySR.Text = axisSR?.GetEnc().ToString("F4") ?? "N/A";
            }


            var axes2 = SeqManager.GetAxesList(ESequence.DRYER);
            if (axes2.Count >= 4)
            {
                var aR1 = Motion.GetAxis(axes2[0]);
                var aR2 = Motion.GetAxis(axes2[1]);
                var aY1 = Motion.GetAxis(axes2[2]);
                var aY2 = Motion.GetAxis(axes2[3]);

                lbl_OutConvR1.Text = aR1?.GetEnc().ToString("F4") ?? "N/A";
                lbl_OutConvR2.Text = aR2?.GetEnc().ToString("F4") ?? "N/A";
                lbl_OutConvY1.Text = aY1?.GetEnc().ToString("F4") ?? "N/A";
                lbl_OutConvY2.Text = aY2?.GetEnc().ToString("F4") ?? "N/A";
            }
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

    }
}

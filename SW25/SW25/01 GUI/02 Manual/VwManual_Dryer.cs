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
        private ESequence _seg;
        public VwManual_Dryer() : base()
        {
            InitializeComponent();

            btn_Wait_Dry.Tag = EManual.DRYER_WAIT;
            btn_RunDry_Dry.Tag = EManual.DRYER_DRY;
            btn_SendOut_Dry.Tag = EManual.DRYER_SENDOUT;

            btn_Wait_OutConveyor.Tag = EManual.OUTCONV_WAIT;
            btn_SendOut_OutConveyor.Tag = EManual.OUTCONV_UNLOADING;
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

            //Dryer I/o
            lbl_DryOut.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_OUT_CHECK)];
            lbl_GuideL_Close.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_GUIDE_L_CLOSE)];
            lbl_GuideL_Open.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_GUIDE_L_OPEN)];
            lbl_GuideR_Close.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_GUIDE_R_CLOSE)];
            lbl_GuideR_Open.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_GUIDE_R_OPEN)];
            lbl_ShutterL_Close.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_SHUTTER_L_CLOSE)];
            lbl_ShutterL_Open.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_SHUTTER_L_OPEN)];
            lbl_ShutterR_Close.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_SHUTTER_R_CLOSE)];
            lbl_ShutterR_Open.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_SHUTTER_R_OPEN)];
            lbl_Overload.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_DRY_PUSHER_OVERLOAD)];

            //Out Conv I/o
            lbl_Conv_In.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_OUTCONV_ARRIVE)];
            lbl_Conv_Out.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_OUTCONV_IN)];
            lbl_Ionizer_On.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_OUTCONV_IONIZER_ON)];
            lbl_Ionizer_Alarm.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_OUTCONV_IONIZER_ALARM)];
            lbl_Ionizer_Error.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_OUTCONV_IONIZER_LEVEL)];
        }

        public void Get()
        {

        }

        public void Set()
        {

        }
        private void btn_Click(object sender, EventArgs e) 
        {
            Button btn = sender as Button;
            EManual manual = (EManual)btn.Tag;
            if (btn != null && btn.Name.ToLower().Contains("dry")) 
            { _seg = ESequence.DRYER; } 
            else if (btn != null && btn.Name.ToLower().Contains("outconveyor")) 
            { _seg = ESequence.OUTCONV; }
            else
            { MessageBox.Show("Button connection failed."); }
            // Manual 동작 지정
            SeqManager.Manual(_seg, manual);
        }
    }
}

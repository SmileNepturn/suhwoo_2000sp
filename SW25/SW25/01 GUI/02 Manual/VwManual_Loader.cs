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
    
    public partial class VwManual_Loader : UserControl, IViewControl
    {
        private ESequence _seg;
        public VwManual_Loader() : base()
        {
            InitializeComponent();

            btn_Align_InRail.Tag = EManual.INRAIL_ALIGN;
            btn_Loading_InRail.Tag = EManual.INRAIL_LOADING;
            btn_Wait_InRail.Tag = EManual.INRAIL_WAIT;
            //btn_unLoading_InRail.Tag = EManual.INRAIL_UNLOADING

            btn_Wait_InConv.Tag = EManual.INCONV_WAIT;
            btn_Send_InConv.Tag = EManual.INCONV_UNLOADING;
            btn_BarcodeRead_InConv.Tag = EManual.INCONV_BARCODE;
            btn_Loading_InConv.Tag = EManual.INCONV_LOADING;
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

            // INCONV 시퀀스에 속한 축 리스트(EAx 열거형들)를 가져옴
            var axes = SeqManager.GetAxesList(ESequence.INCONV);

            // 축 리스트가 5개 이상이면 (R1, R2, Y1, Y2, BY 모두 포함될 때만)
            if (axes.Count >= 5)
            {
                // 0번째 축(EAx.IN_CONV_R1)에 해당하는 실제 축 객체(IAxis)를 얻음
                var axR1 = Motion.GetAxis(axes[0]);   // IN_CONV_R1
                var axR2 = Motion.GetAxis(axes[1]);   // IN_CONV_R2
                var axY1 = Motion.GetAxis(axes[2]);   // IN_CONV_Y1
                var axY2 = Motion.GetAxis(axes[3]);   // IN_CONV_Y2
                var axBY = Motion.GetAxis(axes[4]);   // IN_CONV_BY (BCR Y축)

                lbl_InConR1.Text = axR1?.GetEnc().ToString("F4") ?? "N/A";
                lbl_InConR2.Text = axR2?.GetEnc().ToString("F4") ?? "N/A";
                lbl_InConY1.Text = axY1?.GetEnc().ToString("F4") ?? "N/A";
                lbl_InConY2.Text = axY2?.GetEnc().ToString("F4") ?? "N/A";
                lbl_InConBY.Text = axBY?.GetEnc().ToString("F4") ?? "N/A";
            }



            var axes2 = SeqManager.GetAxesList(ESequence.INRAIL);
            if (axes2.Count >= 3)
            {
                var axY = Motion.GetAxis(axes2[0]);
                var axX = Motion.GetAxis(axes2[1]);
                var axZ = Motion.GetAxis(axes2[2]);

                lbl_RailY.Text = axY?.GetEnc().ToString("F4") ?? "N/A";
                lbl_RailX.Text = axX?.GetEnc().ToString("F4") ?? "N/A";
                lbl_RailZ.Text = axZ?.GetEnc().ToString("F4") ?? "N/A";
            }

            //In-Rail I/O
            lbl_ClampL_Open.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_GRIP_LCLAMP_ON)];
            lbl_ClampL_Close.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_GRIP_LCLAMP_OFF)];
            lbl_ClampR_Open.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_GRIP_RCLAMP_ON)];
            lbl_ClampR_Close.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_GRIP_RCLAMP_OFF)];
            lbl_InRail_Air.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_AIR)];
            lbl_InRail_Vacuum.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_VACUUM)];
            lbl_InRail_VacuumBreak.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_VACBREAK)];
            lbl_InRail_Gripper_In.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_GRIP_IN)];
            lbl_InRail_In.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_IN_CHECK)];
            lbl_InRail_On.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INRAIL_ON_CHECK)];

            //InConv I/O
            lbl_InConv_In.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INCONV_IN)];
            lbl_InConv_Arrive.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INCONV_ARRIVE)];
            lbl_INConv_Ionizer_Alarm.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INCONV_IONIZER_ALARM)];
            lbl_INConv_Ionizer_Level.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INCONV_IONIZER_LEVEL)];
            lbl_INConv_Ionizer_On.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_INCONV_IONIZER_ON)];

        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void btn_Manual_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            EManual manual = (EManual)btn.Tag;

            if (btn != null && btn.Name.ToLower().Contains("inconv"))
            {
                _seg = ESequence.INCONV;
            }
            else if (btn != null && btn.Name.ToLower().Contains("inrail"))
            {
                _seg = ESequence.INRAIL;
            }
            else
            {
                MessageBox.Show("Button connection failed.");
            }

            // Manual 동작 지정
            SeqManager.Manual(_seg, manual);
        }
    }
}

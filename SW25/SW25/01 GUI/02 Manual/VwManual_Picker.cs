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
        private static HashSet<EIoUnitID> _runningUnits = new HashSet<EIoUnitID>();
        private ESequence _seg;
        public VwManual_Picker() : base()
        {
            InitializeComponent();

            btn_PickUpRail_Picker1.Tag = EManual.PICKER1_PICK_RAIL;
            btn_PlaceStage1_Picker1.Tag = EManual.PICKER1_PLACE_STAGE1;
            btn_Wait_Picker1.Tag = EManual.PICKER1_WAIT;

            btn_Wait_Picker2.Tag = EManual.PICKER2_WAIT;
            btn_PickUpStage1_Picker2.Tag = EManual.PICKER2_PICK_STAGE1;
            btn_PlaceStage2_Picker2.Tag = EManual.PICKER2_PLACE_STAGE2;
            btn_PickUpStage2_Picker2.Tag = EManual.PICKER2_PICK_STAGE2;
            btn_DryCheck_Picker2.Tag = EManual.PICKER2_BEFORE_CHECK;
            btn_PlaceDry_Picker2.Tag = EManual.PICKER2_PLACE_DRYER;
            btn_SpongeCleaning_Picker2.Tag = EManual.PICKER2_SPONGE_PICKER;
            btn_Strip_Sponge_Picker2.Tag = EManual.PICKER2_SPONGE_STRIP;

            ckb_Vac1.Tag = EIoUnitID.PICKER1_VACUUM;
            ckb_Vac2.Tag = EIoUnitID.PICKER2_VACUUM;
            ckb_Ejt1.Tag = EIoUnitID.PICKER1_EJECT;
            ckb_Ejt2.Tag = EIoUnitID.PICKER2_EJECT;
            //ckb_0R1.Tag = EIoUnitID.PICKER1_0_ROTATION;
            //ckb_0R2.Tag = EIoUnitID.PICKER2_0_ROTATION;
            //ckb_90R1.Tag = EIoUnitID.PICKER1_90_ROTATION;
            //ckb_90R2.Tag = EIoUnitID.PICKER2_90_ROTATION;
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

            //Picker#1 I/O
            lbl_Air1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER1_AIR)];
            lbl_Vacuum1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER1_VACUUM)];
            lbl_Loadcell_High.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER1_LOADCELL_HIGH)];
            lbl_Loadcell_Normal.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER1_LOADCELL_NORMAL)];
            lbl_Loadcell_Low.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER1_LOADCELL_LOW)];

            //Picker#2 I/O
            lbl_Air2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_AIR)];
            lbl_Vacuum2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_VACUUM)];
            lbl_Loadcell_High2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_LOADCELL_HIGH)];
            lbl_Loadcell_Normal2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_LOADCELL_NORMAL)];
            lbl_Loadcell_Low2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_LOADCELL_LOW)];
            lbl_IV1_All.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_IV_1_OK)];
            lbl_IV1_Busy.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_IV_1_BUY)];
            lbl_IV1_Error.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_IV_1_ERROR)];
            lbl_IV2_All.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_IV_2_OK)];
            lbl_IV2_Busy.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_IV_2_BUY)];
            lbl_IV2_Error.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_PICKER2_IV_2_ERROR)];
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
            if (btn != null && btn.Name.ToLower().Contains("picker1"))
            { _seg = ESequence.PICKER1; }
            else if (btn != null && btn.Name.ToLower().Contains("picker2"))
            { _seg = ESequence.PICKER2; }
            else
            { MessageBox.Show("Button connection failed."); }
            // Manual 동작 지정
            SeqManager.Manual(_seg, manual);
        }

        private async void ckb_Click(object sender, EventArgs e)
        {
            if (Data.State != EState.IDLE) { return; }

            if (sender is CheckBox ckb && ckb.Tag is EIoUnitID id)
            {
                if (_runningUnits.Contains(id)) return;

                _runningUnits.Add(id);
                ckb.Enabled = false;

                try
                {
                    bool isAct = !IoUnitManager.Get(id).Signal;

                    // Eject 또는 Water 키는 동작시 베큠 꺼줌
                    if (isAct && (id == EIoUnitID.TABLE1_EJECT || id == EIoUnitID.TABLE1_WATER))
                    {
                        IoUnitManager.Get(EIoUnitID.TABLE1_VACCUM).Set(false);
                        // IoUnitManager.Get(EIoUnitID.TABLE_VACCUM2).Set(false);
                    }
                    else if (isAct && id == EIoUnitID.TABLE1_VACCUM) // &&IoUnitManager.PumpState(0) != EPump.RUN)
                    {
                        // old 
                        //Error.Set(EErr.STAGE1_PUMP_ERROR, "Pump 1 error.");
                        //return;

                        var ret = await IoUnitManager.Get(EIoUnitID.PUMP1_RUN).SetAsync(true);
                        if (ret == EIoUnitStatus.ERROR)
                        {
                            MessageManager.ShowNotice(EMessageType.ERROR, $"Pump #1 Error.  ERR:{IoUnitManager.PumpState(0)}");
                            return;
                        }
                    }
                    else if (isAct && id == EIoUnitID.TABLE2_VACCUM) // && IoUnitManager.PumpState(1) != EPump.RUN)
                    {
                        // Error.Set(EErr.STAGE1_PUMP_ERROR, "Pump 2 error.");
                        // return;

                        var ret = await IoUnitManager.Get(EIoUnitID.PUMP2_RUN).SetAsync(true);
                        if (ret == EIoUnitStatus.ERROR)
                        {
                            MessageManager.ShowNotice(EMessageType.ERROR, $"Pump #2 Error.  ERR:{IoUnitManager.PumpState(1)}");
                            return;
                        }
                    }

                    EIoUnitStatus stat = await IoUnitManager.Get(id).SetAsync(isAct);
                    if (stat == EIoUnitStatus.ERROR)
                    {
                        ckb.Checked = !isAct;
                        MessageManager.ShowNotice(EMessageType.ERROR, $"{id} Fail.");
                    }
                }
                finally
                {
                    _runningUnits.Remove(id);
                    ckb.Enabled = true;
                }
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwMain_GrdMain : UserControl, IViewControl
    {
        private Color[] _pumpColor = new Color[3] { Color.LightGray, Color.LightGreen, Color.LightCoral };
        private static HashSet<EIoUnitID> _runningUnits = new HashSet<EIoUnitID>();

        public VwMain_GrdMain()
        {
            InitializeComponent();

            ckb_Vac1.Tag = EIoUnitID.TABLE1_VACCUM;
            ckb_Vac2.Tag = EIoUnitID.TABLE1_VACCUM;  // ?? EIoUnitID.TABLE_VACCUM2;
            ckb_Ejt.Tag = EIoUnitID.TABLE1_EJECT;
            ckb_Wtr.Tag = EIoUnitID.TABLE1_WATER;
        }

        public void Open()
        {
            OnTick();
        }

        public void Close()
        {
            
        }

        public void Release()
        {

        }

        public void OnTick()
        {
            lbl_Seq.Text = Data.CurSequence[ESequence.STAGE1].ToString();
            lbl_Strip.Text = "-";
            lbl_Pad.Text = Data.Grind[0].Pad.Name;
            lbl_Recipe.Text = Data.Grind[0].Recipe.Name;
            lbl_AirDep.Text = Data.Grind[0].Recipe.Parm[0].Depth.ToString();
            lbl_AirCyl.Text = Data.Grind[0].Recipe.Parm[0].Cycle.ToString();
            lbl_AirSpl.Text = Data.Grind[0].Recipe.Parm[0].Spindle.ToString();
            lbl_AirTbl.Text = Data.Grind[0].Recipe.Parm[0].Table.ToString();
            lbl_AirCurr.Text = Data.Grind[0].Recipe.Parm[0].AirSplLoad.ToString();
            lbl_GrdTar.Text = Data.Grind[0].Para.TargetType.ToString();
            lbl_GrdDir.Text = Data.Grind[0].Para.Direction.ToString();
            lbl_GrdSpl.Text = Data.Grind[0].Para.Spindle.ToString();
            lbl_GrdTbl.Text = Data.Grind[0].Para.Table.ToString();
            lbl_GrdDep.Text = Data.Grind[0].Para.Depth.ToString();
            lbl_GrdSpk.Text = Data.Grind[0].Para.Spark.ToString();

            _UpdateIoCheckBox(ckb_Vac1, EIoUnitID.TABLE1_VACCUM);
            _UpdateIoCheckBox(ckb_Vac2, EIoUnitID.TABLE1_VACCUM);  // ?? EIoUnitID.TABLE_VACCUM2);
            _UpdateIoCheckBox(ckb_Ejt, EIoUnitID.TABLE1_EJECT);
            _UpdateIoCheckBox(ckb_Wtr, EIoUnitID.TABLE1_WATER);
            ckb_Lamp.Checked = Io.Get(EIo.Y_MAIN_ROOM_LAMP);

            lbl_YPos.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_Y).GetEnc().ToString();
            lbl_YVel.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_Y).GetVel().ToString();
            lbl_PXPos.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_PX).GetEnc().ToString();
            lbl_PXVel.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_PX).GetVel().ToString();
            lbl_ZPos.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_Z).GetEnc().ToString();
            lbl_ZVel.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_Z).GetVel().ToString();
            lbl_PzPos.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_PZ).GetEnc().ToString();
            lbl_PzVel.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_PZ).GetVel().ToString();
            lbl_DzPos.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_DZ).GetEnc().ToString();
            lbl_DzVel.Text = Motion.Manager.GetAxis((int)EAx.STAGE1_DZ).GetVel().ToString();

            lbl_Air1.Text = Io.Manager.GetAnalog((int)EIo.AI_AIR1, 3).ToString();
            pnl_Air1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_MAIN_AIR1)];
            lbl_Air2.Text = Io.Manager.GetAnalog((int)EIo.AI_AIR2, 3).ToString();
            pnl_Air2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_MAIN_AIR2)];

            int color = 0;
            lbl_Pump1.Text = IoUnitManager.PumpState(0, ref color);
            pnl_Pump1.BackColor = _pumpColor[color];
            color = 0;
            lbl_Pump2.Text = IoUnitManager.PumpState(1, ref color);
            pnl_Pump2.BackColor = _pumpColor[color];

            lbl_Cool.Text = Io.Manager.GetAnalog((int)EIo.AI_SPINDLE_COOLANT_OUT_FLOW).ToString();
            pnl_Cool.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_PCW_FLOW)];

            lbl_SplWater.Text = Io.Manager.GetAnalog((int)EIo.AI_SPINDLE_FLOW).ToString();
            pnl_SplWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_WATER_FLOW)];

            lbl_WhlClean.Text = Io.Manager.GetAnalog((int)EIo.AI_WHEEL_CLEANER_FLOW).ToString();
            pnl_WhlClean.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_STAGE1_WHEEL_CLEAN_WATER)];

            lbl_GrdWater.Text = Io.Manager.GetAnalog((int)EIo.AI_GRINDING_FLOW).ToString();
            pnl_GrdWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_GRINDING_WATER_FLOW)];

            lbl_TCleanUp.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_UP)];
            lbl_TCleanDown.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_DOWN)];
            lbl_TCleanFlow.Text = Io.Manager.GetAnalog((int)EIo.AI_TCLEANER_FLOW).ToString();
            pnl_TCleanFlow.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_FLOW)];

            lbl_Vac1.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM1, 1).ToString();
            pnl_Vac1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_VAC_VALVE_ON)];
            lbl_Vac2.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM2, 1).ToString();
            pnl_Vac2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_VACUUM)];
            lbl_TblWater.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_FLOW).ToString();
            pnl_TblWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_CLEAN_FLOW)];

            _Safty();
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void _Safty()
        {
            btn_Grd.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            btn_Init.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            ckb_Vac1.Enabled = Data.IsEnable;
            ckb_Vac2.Enabled = Data.IsEnable;
            ckb_Ejt.Enabled = Data.IsEnable;
            ckb_Wtr.Enabled = Data.IsEnable;
        }

        private void _UpdateIoCheckBox(CheckBox ckb, EIoUnitID id)
        {
            bool newState = IoUnitManager.Get(id).Signal;
            if (ckb.Checked != newState)
                ckb.Checked = newState;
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
                    EIoUnitStatus stat = await IoUnitManager.Get(id).SetAsync(isAct);
                    if (stat == EIoUnitStatus.ERROR)
                    {
                        ckb.Checked = !isAct;
                    }
                }
                finally
                {
                    _runningUnits.Remove(id);
                    ckb.Enabled = true;
                }
            }
        }

        private void btn_Init_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_INITIAL);
        }

        private async void btn_Grd_Click(object sender, EventArgs e)
        {
            TInputMessage parm = new TInputMessage
            {
                IsVisible2 = false,
                Title1 = "Strip ID"
            };
            var (isOk, value1, value2) = await MessageManager.ShowInputAsync(parm);
            if (isOk)
            {
                Data.Grind[0].StripID = value1;
                Data.IsButton[0] = true;
            }            
        }

        private void ckb_Lamp_Click(object sender, EventArgs e)
        {
            Io.Set(EIo.Y_MAIN_ROOM_LAMP, ckb_Lamp.Checked);
        }
    }
}

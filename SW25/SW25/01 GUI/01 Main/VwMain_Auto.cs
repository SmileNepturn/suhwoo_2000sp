using SwComponent;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwMain_Auto : UserControl, IViewControl
    {

        private Dictionary<EPump, Color> _pumpColor = new Dictionary<EPump, Color>
        {
            { EPump.IDLE, Color.LightGray},
            { EPump.RUN, Color.LightGreen},
            { EPump.FLOW_LOW, Color.LightCoral},
            { EPump.TEMP_HIGH, Color.LightCoral},
            { EPump.OVERLOAD, Color.LightCoral},
        };

        // private Color[] _pumpColor = new Color[3] { Color.LightGray, Color.LightGreen, Color.LightCoral };
        private static HashSet<EIoUnitID> _runningUnits = new HashSet<EIoUnitID>();
        private DataGrind[] _data = new DataGrind[2];
        public Dictionary<bool, Color> COLOR_GL = new Dictionary<bool, Color>
        {
            { false, Color.DarkGray },
            { true, Color.LightGreen },
        };

        public VwMain_Auto()
        {
            InitializeComponent();

            // Grinding Data
            _data[0] = Data.Grind[0];
            _data[1] = Data.Grind[1];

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
            //lbl_Seq.Text = Data.CurSequence[ESequence.STAGE1].ToString();
            //lbl_Strip.Text = _data.StripID;
            //lbl_Pad.Text = _data.Pad.Name;
            //lbl_Recipe.Text = _data.Recipe.Name;
            //lbl_AirDep.Text = _data.Recipe.Parm[0].Depth.ToString();
            //lbl_AirCyl.Text = _data.Recipe.Parm[0].Cycle.ToString();
            //lbl_AirSpl.Text = _data.Recipe.Parm[0].Spindle.ToString();
            //lbl_AirTbl.Text = _data.Recipe.Parm[0].Table.ToString();
            //lbl_AirCurr.Text = _data.Recipe.Parm[0].AirSplLoad.ToString();
            //lbl_GrdTar.Text = _data.Para.TargetType.ToString();
            //lbl_GrdDir.Text = _data.Para.Direction.ToString();
            //lbl_GrdSpl.Text = _data.Para.Spindle.ToString();
            //lbl_GrdTbl.Text = _data.Para.Table.ToString();
            //lbl_GrdDep.Text = _data.Para.Depth.ToString();
            //lbl_GrdSpk.Text = _data.Para.Spark.ToString();

            //_UpdateIoCheckBox(ckb_Vac1, EIoUnitID.TABLE1_VACCUM);
            //_UpdateIoCheckBox(ckb_Vac2, EIoUnitID.TABLE1_VACCUM);  // ?? EIoUnitID.TABLE_VACCUM2);
            //_UpdateIoCheckBox(ckb_Ejt, EIoUnitID.TABLE1_EJECT);
            //_UpdateIoCheckBox(ckb_Wtr, EIoUnitID.TABLE1_WATER);

            //lbl_YStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_Y).GetBusy()];
            lbl_YPos.Text = Motion.GetAxis(EAx.STAGE1_Y).GetEnc().ToString();
            lbl_YVel.Text = Motion.GetAxis(EAx.STAGE1_Y).GetVel().ToString();
            lbl_YPos_2.Text = Motion.GetAxis(EAx.STAGE2_Y).GetEnc().ToString();
            lbl_YVel_2.Text = Motion.GetAxis(EAx.STAGE2_Y).GetVel().ToString();
            //lbl_XStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_PX).GetBusy()];
            //lbl_XStat_2.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE2_PX).GetBusy()];
            //lbl_PXPos.Text = Motion.GetAxis(EAx.STAGE1_PX).GetEnc().ToString();
            //lbl_PXVel.Text = Motion.GetAxis(EAx.STAGE1_PX).GetVel().ToString();
            //lbl_ZStat_2.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE2_Z).GetBusy()];
            //lbl_ZStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_Z).GetBusy()];
            lbl_ZPos.Text = Motion.GetAxis(EAx.STAGE1_Z).GetEnc().ToString();
            lbl_ZVel.Text = Motion.GetAxis(EAx.STAGE1_Z).GetVel().ToString();
            lbl_ZPos_2.Text = Motion.GetAxis(EAx.STAGE2_Z).GetEnc().ToString();
            lbl_ZVel_2.Text = Motion.GetAxis(EAx.STAGE2_Z).GetVel().ToString();
            //lbl_PzStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_PZ).GetBusy()];
            //lbl_PzPos.Text = Motion.GetAxis(EAx.STAGE1_PZ).GetEnc().ToString();
            //lbl_PzVel.Text = Motion.GetAxis(EAx.STAGE1_PZ).GetVel().ToString();
            //lbl_DzStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_DZ).GetBusy()];
            //lbl_DzPos.Text = Motion.GetAxis(EAx.STAGE1_DZ).GetEnc().ToString();
            //lbl_DzVel.Text = Motion.GetAxis(EAx.STAGE1_DZ).GetVel().ToString();

            lbl_SplVel.Text = Spindle.Manager.GetSpl(0).GetVel().ToString();
            lbl_SplLoad.Text = Spindle.Manager.GetSpl(0).GetLoad().ToString();
            lbl_SplVel_2.Text = Spindle.Manager.GetSpl(1).GetVel().ToString();
            lbl_SplLoad_2.Text = Spindle.Manager.GetSpl(1).GetLoad().ToString();

            lbl_Air1.Text = Io.Manager.GetAnalog((int)EIo.AI_Table_Vacuum, 3).ToString();
            pnl_Air1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_MAIN_AIR1)];
            lbl_Air2.Text = Io.Manager.GetAnalog((int)EIo.AI_Table_Vacuum, 3).ToString();
            pnl_Air2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_MAIN_AIR2)];


            EPump pump = IoUnitManager.PumpState(0);
            lbl_Pump1.Text = pump.ToString();
            pnl_Pump1.BackColor = _pumpColor[pump];
            pump = IoUnitManager.PumpState(1);
            lbl_Pump2.Text = pump.ToString();
            pnl_Pump2.BackColor = _pumpColor[pump];

            //lbl_Cool.Text = Io.Manager.GetAnalog((int)EIo.AI_SPINDLE_COOLANT_OUT_FLOW).ToString();
            //pnl_Cool.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_PCW_FLOW)];

            //lbl_SplWater.Text = Io.Manager.GetAnalog((int)EIo.AI_SPINDLE_FLOW).ToString();
            //pnl_SplWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_WATER_FLOW)];

            //lbl_WhlClean.Text = Io.Manager.GetAnalog((int)EIo.AI_WHEEL_CLEANER_FLOW).ToString();
            //pnl_WhlClean.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_STAGE1_WHEEL_CLEAN_WATER)];

            //lbl_GrdWater.Text = Io.Manager.GetAnalog((int)EIo.AI_GRINDING_FLOW).ToString();
            //pnl_GrdWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_GRINDING_WATER_FLOW)];

            //lbl_TCleanUp.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_UP)];
            //lbl_TCleanDown.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_DOWN)];
            //lbl_TCleanFlow.Text = Io.Manager.GetAnalog((int)EIo.AI_TCLEANER_FLOW).ToString();
            //pnl_TCleanFlow.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_FLOW)];

            lbl_Vac1.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM1, 1).ToString();
            pnl_Vac1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_VAC_VALVE_ON)];
            lbl_Vac2.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM2, 1).ToString();
            pnl_Vac2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_VACUUM)];

            lbl_Vac1_2.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM1, 1).ToString();
            pnl_Vac1_2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_VAC_VALVE_ON)];
            lbl_Vac2_2.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM2, 1).ToString();
            pnl_Vac2_2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_VACUUM)];
            //lbl_TblWater.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_FLOW).ToString();
            //pnl_TblWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_CLEAN_FLOW)];


            _PnlVisible();

            _Safty();
        }

        public void Get()
        {

        }

        public void Set()
        {

        }
        private void _PnlVisible()
        {
            if (Io.Get(EIo.X_INCONV_IN))
            {
                pnl_InConv.Visible = true;
            }
            if (Io.Get(EIo.X_INRAIL_IN_CHECK))
            {
                pnl_InConv.Visible = false;
                pnl_InRail.Visible = true;
            }
            if (Io.Get(EIo.X_INRAIL_VACBREAK) && Io.Get(EIo.X_PICKER1_VACUUM))
            {
                pnl_InRail.Visible = false;
                pnl_Picker1.Visible = true;
            }
            if (Io.Get(EIo.X_STAGE1_TABLE_VACUUM)) //적용 안됨.
            {
                pnl_Picker1.Visible = false;
                pnl_Stage1.Visible = true;
            }
            if (Io.Get(EIo.X_STAGE1_TABLE_VAC_VALVE_OFF)) 
            {
                pnl_Stage1.Visible = false;
            }
            if (Io.Get(EIo.X_PICKER2_VACUUM))
            {
                pnl_Picker2.Visible = true;
            }
            if (Io.Get(EIo.X_STAGE2_TABLE_VACUUM))
            {
                pnl_Picker2.Visible = false;
                pnl_Stage2.Visible = true;
            }
            if (Io.Get(EIo.X_DRY_GUIDE_R_OPEN))
            {
                pnl_Picker2.Visible = false;
                pnl_Dryer.Visible = true;
            }
            if (Io.Get(EIo.X_STAGE2_TABLE_VAC_VALVE_OFF))
            {
                pnl_Stage2.Visible = false;
            }
            if (Io.Get(EIo.X_DRY_OUT_CHECK))
            {
                pnl_Dryer.Visible = false;
                pnl_OutConv.Visible = true;
            }
            if (Io.Get(EIo.X_OUTCONV_IN))
            {
                pnl_OutConv.Visible = false;
            }
        }
        private void _Safty()
        {
            //btn_Grd.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            //btn_Init.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            //ckb_Vac1.Enabled = Data.IsEnable;
            //ckb_Vac2.Enabled = Data.IsEnable;
            //ckb_Ejt.Enabled = Data.IsEnable;
            //ckb_Wtr.Enabled = Data.IsEnable;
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

                    // Eject 또는 Water 키는 동작시 베큠 꺼줌
                    if (isAct && (id == EIoUnitID.TABLE1_EJECT || id == EIoUnitID.TABLE1_WATER))
                    {
                        IoUnitManager.Get(EIoUnitID.TABLE1_VACCUM).Set(false);
                        // IoUnitManager.Get(EIoUnitID.TABLE_VACCUM2).Set(false);
                    }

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
    }
}

using SwComponent;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwMain_GrdMain : UserControl, IViewControl
    {
        private int _nStage = 0;
        private Dictionary<EPump, Color> _pumpColor = new Dictionary<EPump, Color>
        {
            { EPump.IDLE, Color.LightGray},
            { EPump.RUN, Color.LightGreen},
            { EPump.FLOW_LOW, Color.LightCoral},
            { EPump.TEMP_HIGH, Color.LightCoral},
            { EPump.OVERLOAD, Color.LightCoral},
        };
        private static HashSet<EIoUnitID> _runningUnits = new HashSet<EIoUnitID>();
        private DataGrind _data;
        public Dictionary<bool, Color> COLOR_GL = new Dictionary<bool, Color>
        {
            { false, Color.DarkGray },
            { true, Color.LightGreen },
        };
        public VwMain_GrdMain(int nIdx)
        {
            InitializeComponent();
            _nStage = nIdx;                     // 표시하는 Stage 번호
            _data = Data.Grind[nIdx];

            if (_nStage == Globals.STAGE_1)
            {
                ckb_Vac1.Tag = EIoUnitID.TABLE1_VACCUM;
                //ckb_Vac2.Tag = EIoUnitID.TABLE1_VACCUM;  // ?? EIoUnitID.TABLE_VACCUM2;
                ckb_Ejt.Tag = EIoUnitID.TABLE1_EJECT;
                ckb_Wtr.Tag = EIoUnitID.TABLE1_WATER;
            }
            else
            {
                ckb_Vac1.Tag = EIoUnitID.TABLE2_VACCUM;
                //ckb_Vac2.Tag = EIoUnitID.TABLE1_VACCUM;  // ?? EIoUnitID.TABLE_VACCUM2;
                ckb_Ejt.Tag = EIoUnitID.TABLE2_EJECT;
                ckb_Wtr.Tag = EIoUnitID.TABLE2_WATER;
            }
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
            lbl_Strip.Text = _data.StripID;
            lbl_Pad.Text = _data.Pad.Name;
            lbl_Recipe.Text = _data.Recipe.Name;
            lbl_AirDep.Text = _data.Recipe.Parm[0].Depth.ToString();
            lbl_AirCyl.Text = _data.Recipe.Parm[0].Cycle.ToString();
            lbl_AirSpl.Text = _data.Recipe.Parm[0].Spindle.ToString();
            lbl_AirTbl.Text = _data.Recipe.Parm[0].Table.ToString();
            lbl_AirCurr.Text = _data.Recipe.Parm[0].AirSplLoad.ToString();
            //          lbl_AirCnt.Text = $"{_data.CycleCount}/{_data.CycleTotalCount}";
            lbl_GrdTar.Text = _data.Para.TargetType.ToString();
            lbl_GrdDir.Text = _data.Para.Direction.ToString();
            lbl_GrdSpl.Text = _data.Para.Spindle.ToString();
            lbl_GrdTbl.Text = _data.Para.Table.ToString();
            lbl_GrdDep.Text = _data.Para.Depth.ToString();
            lbl_GrdSpk.Text = _data.Para.Spark.ToString();

            if (_nStage == 0)
            {
                _UpdateIoCheckBox(ckb_Vac1, EIoUnitID.TABLE1_VACCUM);
                //_UpdateIoCheckBox(ckb_Vac2, EIoUnitID.TABLE1_VACCUM);  // ?? EIoUnitID.TABLE_VACCUM2);
                _UpdateIoCheckBox(ckb_Ejt, EIoUnitID.TABLE1_EJECT);
                _UpdateIoCheckBox(ckb_Wtr, EIoUnitID.TABLE1_WATER);

                //lbl_YStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_Y).GetBusy()];
                lbl_YPos.Text = Motion.GetAxis(EAx.STAGE1_Y).GetEnc().ToString();
                lbl_YVel.Text = Motion.GetAxis(EAx.STAGE1_Y).GetVel().ToString();
                //lbl_XStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_PX).GetBusy()];
                lbl_PXPos.Text = Motion.GetAxis(EAx.STAGE1_PX).GetEnc().ToString();
                lbl_PXVel.Text = Motion.GetAxis(EAx.STAGE1_PX).GetVel().ToString();
                //lbl_ZStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_Z).GetBusy()];
                lbl_ZPos.Text = Motion.GetAxis(EAx.STAGE1_Z).GetEnc().ToString();
                lbl_ZVel.Text = Motion.GetAxis(EAx.STAGE1_Z).GetVel().ToString();
                //lbl_PzStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_PZ).GetBusy()];
                lbl_PzPos.Text = Motion.GetAxis(EAx.STAGE1_PZ).GetEnc().ToString();
                lbl_PzVel.Text = Motion.GetAxis(EAx.STAGE1_PZ).GetVel().ToString();
                //lbl_DzStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_DZ).GetBusy()];
                lbl_DzPos.Text = Motion.GetAxis(EAx.STAGE1_DZ).GetEnc().ToString();
                lbl_DzVel.Text = Motion.GetAxis(EAx.STAGE1_DZ).GetVel().ToString();

                lbl_SplVel.Text = Spindle.Manager.GetSpl(0).GetVel().ToString();
                lbl_SplLoad.Text = $"{Spindle.Manager.GetSpl(0).GetLoad()}/{_data.SplLoadPeak}";
                // lbl_SplCurr.Text = $"{Spindle.Manager.GetSpl(0).GetCurrent()}/{_data.SplCurrPeak}";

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
                // lbl_Vac2.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM2, 1).ToString();
                // pnl_Vac2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_VACUUM)];
                lbl_TblWater.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_FLOW).ToString();
                pnl_TblWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_CLEAN_FLOW)];
            }
            if (_nStage == 1)
            {
                _UpdateIoCheckBox(ckb_Vac1, EIoUnitID.TABLE2_VACCUM);
                //_UpdateIoCheckBox(ckb_Vac2, EIoUnitID.TABLE2_VACCUM);  // ?? EIoUnitID.TABLE_VACCUM2);
                _UpdateIoCheckBox(ckb_Ejt, EIoUnitID.TABLE2_EJECT);
                _UpdateIoCheckBox(ckb_Wtr, EIoUnitID.TABLE2_WATER);

                //lbl_YStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_Y).GetBusy()];
                lbl_YPos.Text = Motion.GetAxis(EAx.STAGE2_Y).GetEnc().ToString();
                lbl_YVel.Text = Motion.GetAxis(EAx.STAGE2_Y).GetVel().ToString();
                //lbl_XStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_PX).GetBusy()];
                lbl_PXPos.Text = Motion.GetAxis(EAx.STAGE2_PX).GetEnc().ToString();
                lbl_PXVel.Text = Motion.GetAxis(EAx.STAGE2_PX).GetVel().ToString();
                //lbl_ZStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_Z).GetBusy()];
                lbl_ZPos.Text = Motion.GetAxis(EAx.STAGE2_Z).GetEnc().ToString();
                lbl_ZVel.Text = Motion.GetAxis(EAx.STAGE2_Z).GetVel().ToString();
                //lbl_PzStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_PZ).GetBusy()];
                lbl_PzPos.Text = Motion.GetAxis(EAx.STAGE2_PZ).GetEnc().ToString();
                lbl_PzVel.Text = Motion.GetAxis(EAx.STAGE2_PZ).GetVel().ToString();
                //lbl_DzStat.BackColor = COLOR_GL[Motion.GetAxis(EAx.STAGE1_DZ).GetBusy()];
                lbl_DzPos.Text = Motion.GetAxis(EAx.STAGE2_DZ).GetEnc().ToString();
                lbl_DzVel.Text = Motion.GetAxis(EAx.STAGE2_DZ).GetVel().ToString();

                lbl_SplVel.Text = Spindle.Manager.GetSpl(1).GetVel().ToString();
                lbl_SplLoad.Text = $"{Spindle.Manager.GetSpl(1).GetLoad()}/{_data.SplLoadPeak}";
                // lbl_SplCurr.Text = $"{Spindle.Manager.GetSpl(0).GetCurrent()}/{_data.SplCurrPeak}";

                lbl_Air1.Text = Io.Manager.GetAnalog((int)EIo.AI_Table2_Vacuum, 3).ToString();
                pnl_Air1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_MAIN_AIR1)];
                lbl_Air2.Text = Io.Manager.GetAnalog((int)EIo.AI_Table2_Vacuum, 3).ToString();
                pnl_Air2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_MAIN_AIR2)];

                EPump pump = IoUnitManager.PumpState(1);  
                lbl_Pump1.Text = pump.ToString();
                pnl_Pump1.BackColor = _pumpColor[pump];
                pump = IoUnitManager.PumpState(1);
                lbl_Pump2.Text = pump.ToString();
                pnl_Pump2.BackColor = _pumpColor[pump];

                lbl_Cool.Text = Io.Manager.GetAnalog((int)EIo.AI_SPINDLE2_COOLANT_OUT_FLOW).ToString();
                pnl_Cool.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_SPINDLE_PCW_FLOW)];

                lbl_SplWater.Text = Io.Manager.GetAnalog((int)EIo.AI_SPINDLE2_FLOW).ToString();
                pnl_SplWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_SPINDLE_WATER_FLOW)];

                lbl_WhlClean.Text = Io.Manager.GetAnalog((int)EIo.AI_Direct_Spray).ToString();
                pnl_WhlClean.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_STAGE2_WHEEL_CLEAN_WATER)];

                lbl_GrdWater.Text = Io.Manager.GetAnalog((int)EIo.AI_GRINDING2_FLOW).ToString();
                pnl_GrdWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_GRINDING_WATER_FLOW)];

                lbl_TCleanUp.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_TOP_CLEANER_UP)];
                lbl_TCleanDown.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_TOP_CLEANER_DOWN)];
                lbl_TCleanFlow.Text = Io.Manager.GetAnalog((int)EIo.AI_TCLEANER2_FLOW).ToString();
                pnl_TCleanFlow.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_TOP_CLEANER_FLOW)];

                lbl_Vac1.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM2, 1).ToString();
                pnl_Vac1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_TABLE_VAC_VALVE_ON)];
                // lbl_Vac2.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE_VACUUM2, 1).ToString();
                // pnl_Vac2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TABLE_VACUUM)];
                lbl_TblWater.Text = Io.Manager.GetAnalog((int)EIo.AI_TABLE2_FLOW).ToString();
                pnl_TblWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_TABLE_CLEAN_FLOW)];

            }
            ckb_Lamp.Checked = Io.Get(EIo.Y_MAIN_ROOM_LAMP);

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
            //btn_Grd.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            //btn_Init.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            ckb_Vac1.Enabled = Data.IsEnable;
            // ckb_Vac2.Enabled = Data.IsEnable;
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
                    if (isAct && (id == EIoUnitID.TABLE2_EJECT || id == EIoUnitID.TABLE2_WATER))
                    {
                        IoUnitManager.Get(EIoUnitID.TABLE2_VACCUM).Set(false);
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

        private void btn_Init_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_INITIAL);
        }

        private void btn_Grd_Click(object sender, EventArgs e)
        {
            Data.IsButton[0] = true;
        }

        private void ckb_Lamp_Click(object sender, EventArgs e)
        {
            Io.Set(EIo.Y_MAIN_ROOM_LAMP, ckb_Lamp.Checked);
        }

    }
}

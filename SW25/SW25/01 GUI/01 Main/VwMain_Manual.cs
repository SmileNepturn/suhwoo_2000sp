using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwMain_Manual : UserControl, IViewControl
    {
        private static HashSet<EIoUnitID> _runningUnits = new HashSet<EIoUnitID>();

        private Label[] _lblMotStat = new Label[6];
        private Label[] _lblMotPos = new Label[6];
        private Label[] _lblMotVel = new Label[6];

        private Panel[] _pnlDrs = new Panel[Globals.DRESSING_PARA_COUNT];
        private Label[] _lblDrsUse = new Label[Globals.DRESSING_PARA_COUNT];
        private Label[] _lblDrsDep = new Label[Globals.DRESSING_PARA_COUNT];
        private Label[] _lblDrsCyl = new Label[Globals.DRESSING_PARA_COUNT];
        private Label[] _lblDrsTbl = new Label[Globals.DRESSING_PARA_COUNT];
        private Label[] _lblDrsSpl = new Label[Globals.DRESSING_PARA_COUNT];
        private Label[] _lblDrsCnt = new Label[Globals.DRESSING_PARA_COUNT];

        private DataGrind _data;

        private List<double> _whlListPre = new List<double>();
        private List<double> _whlList = new List<double>();

        public VwMain_Manual()
        {
            InitializeComponent();

            _data = Data.Grind[0];

            for (int i = 0; i < 6; i++)
            {
                _lblMotStat[i] = pnl_Motion.Controls[$"lbl_Status{i}"] as Label;
                _lblMotPos[i] = pnl_Motion.Controls[$"lbl_Pos{i}"] as Label;
                _lblMotVel[i] = pnl_Motion.Controls[$"lbl_Vel{i}"] as Label;
            }

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                _pnlDrs[i] = pnl_Para.Controls[$"pnl_{i}"] as Panel;
                _lblDrsUse[i] = _pnlDrs[i].Controls[$"lbl_Use{i}"] as Label;
                _lblDrsDep[i] = _pnlDrs[i].Controls[$"lbl_Dep{i}"] as Label;
                _lblDrsCyl[i] = _pnlDrs[i].Controls[$"lbl_Cyl{i}"] as Label;
                _lblDrsTbl[i] = _pnlDrs[i].Controls[$"lbl_Tbl{i}"] as Label;
                _lblDrsSpl[i] = _pnlDrs[i].Controls[$"lbl_Spl{i}"] as Label;
                _lblDrsCnt[i] = _pnlDrs[i].Controls[$"lbl_Cnt{i}"] as Label;
            }

            btn_Wait.Tag = EManual.GRD_WAIT;
            btn_TClean.Tag = EManual.GRD_CLEAN_TABLE;
            btn_SClean.Tag = EManual.GRD_CLEAN_STRIP;
            btn_MeaWhl.Tag = EManual.GRD_MEASURE_WHEEL;
            btn_MeaDrs.Tag = EManual.GRD_MEASURE_DRESSER;
            btn_Drs.Tag = EManual.GRD_DRESSING;

            ckb_TcDown.Tag = EIoUnitID.TCLEANER1_DOWN;
            ckb_TcAKnife.Tag = EIoUnitID.TCLEANER1_AKNIFE;
            ckb_TcWKnife.Tag = EIoUnitID.TCLEANER1_WKNIFE;
            ckb_TcSponge.Tag = EIoUnitID.TCLEANER1_SPONGE;
            ckb_PrbBlow.Tag = EIoUnitID.PROBE1_BLOWER;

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
            _TickSafty();
            _TickIo();
            _TickMotion();
            _TickDrs();
            _TickWhl();
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void _TickSafty()
        {
            btn_Wait.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            btn_TClean.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            btn_SClean.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            btn_MeaWhl.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            btn_MeaDrs.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            btn_Drs.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            ckb_TcDown.Enabled = Data.State == EState.IDLE;


            ckb_TcSponge.Enabled = Data.State == EState.IDLE;
            ckb_TcWKnife.Enabled = Data.State == EState.IDLE;
            ckb_TcAKnife.Enabled = Data.State == EState.IDLE;
            ckb_PrbBlow.Enabled = Data.State == EState.IDLE;
            // ckb_LsrAllBlow.Enabled = Data.State == EState.IDLE;
            // ckb_LsrAllPurge.Enabled = Data.State == EState.IDLE;
        }

        private void _TickIo()
        {
            lbl_Pump1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_PUMP1_RUN)];
            lbl_Pump2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_PUMP2_RUN)];
            lbl_WhlClean.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_STAGE1_WHEEL_CLEAN_WATER)];
            lbl_GrdWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_GRINDING_WATER_FLOW)];
            lbl_SplWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_WATER_FLOW)];
            lbl_SplCool.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_PCW_FLOW)];

            // lbl_PadDetect.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_GRIND_WHEEL_DETECT)];

            lbl_CoverL.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_WATER_COVER_OPEN)];

            // lbl_CoverR.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_GRIND_COVER_RIGHT_CLOSE)];

            lbl_TCleanerUp.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_UP)];
            lbl_TCleanerDown.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_DOWN)];
            lbl_TCleanerWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_FLOW)];

            _UpdateIoCheckBox(ckb_TcDown);
            _UpdateIoCheckBox(ckb_TcAKnife);
            _UpdateIoCheckBox(ckb_TcWKnife);
            _UpdateIoCheckBox(ckb_TcSponge);
            _UpdateIoCheckBox(ckb_PrbBlow);
        }

        private void _TickMotion()
        {
            int nIdx = 0;
            SwTools.Motion.IAxis pAxis;

            foreach (EAx axis in SeqManager.Axes[ESequence.STAGE1])
            {
                //int num = (int)axis;
                //_lblMotStat[num].Text = Motion.Manager.GetAxis(num).GetBusy() ? "Running" : "Idle";
                //_lblMotStat[num].BackColor = Globals.COLOR_GL[Motion.Manager.GetAxis(num).GetBusy()];
                //_lblMotPos[num].Text = Motion.Manager.GetAxis(num).GetEnc().ToString();
                //_lblMotVel[num].Text = Motion.Manager.GetAxis(num).GetVel().ToString();

                // int num = (int)axis;

                pAxis = Motion.Manager.GetAxis((int)axis);
                _lblMotStat[nIdx].Text = pAxis.GetBusy() ? "Running" : "Idle";
                _lblMotStat[nIdx].BackColor = Globals.COLOR_GL[pAxis.GetBusy()];
                _lblMotPos[nIdx].Text = pAxis.GetEnc().ToString();
                _lblMotVel[nIdx].Text = pAxis.GetVel().ToString();

                nIdx++;

            }

            lbl_SplVel.Text = Spindle.Manager.GetSpl(0).GetVel().ToString();
            lbl_SplCur.Text = Spindle.Manager.GetSpl(0).GetCurrent().ToString();
            lbl_SplLoad.Text = Spindle.Manager.GetSpl(0).GetLoad().ToString();
            lbl_SplCurPeak.Text = Data.Grind[0].SplCurrPeak.ToString();
            lbl_SplLoadPeak.Text = Data.Grind[0].SplLoadPeak.ToString();
        }

        private void _TickDrs()
        {
            lbl_DrsType.Text = _data.IsInitDrs ? "Initial Dressing" : "Periodic Dressing";

            GrindParm[] parms = _data.IsInitDrs ? _data.Pad.ParmInit : _data.Pad.ParmPrd;

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                _lblDrsUse[i].Text = parms[i].Use ? "O" : "X";
                _lblDrsDep[i].Text = parms[i].Depth.ToString();
                _lblDrsCyl[i].Text = parms[i].Cycle.ToString();
                _lblDrsTbl[i].Text = parms[i].Table.ToString();
                _lblDrsSpl[i].Text = parms[i].Spindle.ToString();
                _lblDrsCnt[i].Text = $"{parms[i].Index}//{ parms[i].Count}";
            }
        }

        private void _TickWhl()
        {
            if (_data.Pad == null || _data.Pad.Name == "") return;

            lbl_WhlBf.Text = _data.Pad.TipThkPre.ToString();
            lbl_WhlAf.Text = _data.Pad.TipThk.ToString();
            lbl_WhlLoss.Text = _data.Pad.TipThkLoss.ToString();

            _whlList = new List<double>(_data.Pad.TipThkList);

            if (_whlList.Count > 0 && !_whlList.SequenceEqual(_whlListPre)) // min, max, ttv 값 구하기
            {
                _whlListPre = new List<double>(_whlList);
                double max = _whlList[0];
                double min = _whlList[0];

                txt_WhlList.Clear();
                for (int i = 0; i < _whlList.Count; i++)
                {
                    txt_WhlList.AppendText($"Index:{i + 1}  Thickness:{_whlList[i]:F3}mm\r\n");
                    if (max < _whlList[i])
                        max = _whlList[i];
                    if (min > _whlList[i])
                        min = _whlList[i];
                }
                txt_WhlList.AppendText($"Max:{max:F3}mm  Min:{min:F3}mm  TTV:{(max - min):F3}mm\r\n");
            }
            else if (_whlList.Count == 0)
            { txt_WhlList.Clear(); }
        }

        private void _UpdateIoCheckBox(CheckBox ckb)
        {
            EIoUnitID id = (EIoUnitID)ckb.Tag;
            bool newState = IoUnitManager.Get(id).Signal;
            if (ckb.Checked != newState)
                ckb.Checked = newState;
        }

        private async void btn_Manual_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            EManual manual = (EManual)btn.Tag;

            if (manual == EManual.GRD_DRESSING)
            {
                int ret = await MessageManager.ShowDialogDrsAsync();
                if (ret == 0) { return; }
                else { Data.Grind[0].IsInitDrs = ret == 1; }
            }

            SeqManager.Manual(ESequence.STAGE1, manual);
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
    }
}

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
using SwTools.Motion;

namespace SW25.GUI
{
    public partial class VwManual_Stage : UserControl, IViewControl
    {
        private int _nStage = 0;
        private ESequence _nStageSeq;                // Seqence module

        private static HashSet<EIoUnitID> _runningUnits = new HashSet<EIoUnitID>();

        private Label[] _lblMotName = new Label[6];         // 축이름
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

        public VwManual_Stage(int nIdx)
        {
            InitializeComponent();

            _nStage = nIdx;
            _nStageSeq = (_nStage == Globals.STAGE_1) ? ESequence.STAGE1 : ESequence.STAGE2;

            _data = Data.Grind[_nStage];

            for (int i = 0; i < 6; i++)
            {
                _lblMotName[i] = pnl_Motion.Controls[$"lbl_AxisName{i}"] as Label;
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


            // Stage 별로 분류
            if (_nStage == Globals.STAGE_1)
            {
                ckb_TcDown.Tag = EIoUnitID.TCLEANER1_DOWN;
                ckb_TcAKnife.Tag = EIoUnitID.TCLEANER1_AKNIFE;
                ckb_TcWKnife.Tag = EIoUnitID.TCLEANER1_WKNIFE;
                ckb_TcSponge.Tag = EIoUnitID.TCLEANER1_SPONGE;
                ckb_PrbBlow.Tag = EIoUnitID.PROBE1_BLOWER;
            }
            else
            {
                ckb_TcDown.Tag = EIoUnitID.TCLEANER2_DOWN;
                ckb_TcAKnife.Tag = EIoUnitID.TCLEANER2_AKNIFE;
                ckb_TcWKnife.Tag = EIoUnitID.TCLEANER2_WKNIFE;
                ckb_TcSponge.Tag = EIoUnitID.TCLEANER2_SPONGE;
                ckb_PrbBlow.Tag = EIoUnitID.PROBE2_BLOWER;
            }
        }

        public void Open()
        {
            lbl_Name.Text = $"Stage {_nStage + 1}";
            lbl_Title.Text = $"Stage {_nStage + 1}";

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
            Set();
        }

        public void Get()
        {

        }

        public void Set()
        {
            int num = 0;
            IAxis pAxis;
            if (_nStage == Globals.STAGE_1)
            {
                foreach (EAx axis in SeqManager.Axes[ESequence.STAGE1])
                {
                    pAxis = Motion.Manager.GetAxis((int)axis);
                    _lblMotName[num].Text = pAxis.GetName();
                    num++;
                }
            }
            if (_nStage == Globals.STAGE_2)
            {
                foreach (EAx axis in SeqManager.Axes[ESequence.STAGE2])
                {
                    pAxis = Motion.Manager.GetAxis((int)axis);
                    _lblMotName[num].Text = pAxis.GetName();
                    num++;
                }
                if (num == 5) 
                {
                    _lblMotName[5].Visible = false;
                    _lblMotPos[5].Visible = false;
                    _lblMotStat[5].Visible = false;
                    _lblMotVel[5].Visible = false;
                }
            }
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
        }

        private void _TickIo()
        {
            // Stage 별로 표시해주는 내용을 달리한다.
            if (_nStage == Globals.STAGE_1)
            {
                lbl_Pump1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_PUMP1_RUN)];
                lbl_Pump2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_PUMP2_RUN)];
                lbl_WhlClean.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_STAGE1_WHEEL_CLEAN_WATER)];
                lbl_GrdWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_GRINDING_WATER_FLOW)];
                lbl_SplWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_WATER_FLOW)];
                lbl_SplCool.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_SPINDLE_PCW_FLOW)];
                lbl_PadDetect.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_WHEEL_DETECT)];

                lbl_CoverL.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_WATER_COVER_OPEN)];

                lbl_TCleanerUp.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_UP)];
                lbl_TCleanerDown.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_DOWN)];
                lbl_TCleanerWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE1_TOP_CLEANER_FLOW)];
            }
            else
            {
                // Stage 2
                lbl_Pump1.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_PUMP1_RUN)];
                lbl_Pump2.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_MAIN_PUMP2_RUN)];
                lbl_WhlClean.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_STAGE2_WHEEL_CLEAN_WATER)];
                lbl_GrdWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_GRINDING_WATER_FLOW)];
                lbl_SplWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_SPINDLE_WATER_FLOW)];
                lbl_SplCool.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_SPINDLE_PCW_FLOW)];
                lbl_PadDetect.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_WHEEL_DETECT)];

                lbl_CoverL.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_WATER_COVER_OPEN)];

                lbl_TCleanerUp.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_TOP_CLEANER_UP)];
                lbl_TCleanerDown.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_TOP_CLEANER_DOWN)];
                lbl_TCleanerWater.BackColor = Globals.COLOR_GL[Io.Get(EIo.X_STAGE2_TOP_CLEANER_FLOW)];
            }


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

            // 각 축의 정보를 표시한다.
            foreach (EAx axis in SeqManager.Axes[_nStageSeq])
            {
                pAxis = Motion.Manager.GetAxis((int)axis);

                _lblMotStat[nIdx].Text = pAxis.GetBusy() ? "Running" : "Idle";
                _lblMotStat[nIdx].BackColor = Globals.COLOR_GL[pAxis.GetBusy()];
                _lblMotPos[nIdx].Text = pAxis.GetEnc().ToString();
                _lblMotVel[nIdx].Text = pAxis.GetVel().ToString();

                nIdx++;
            }

            // Spindle 정보
            lbl_SplVel.Text = Spindle.Manager.GetSpl(_nStage).GetVel().ToString();
            lbl_SplCur.Text = Spindle.Manager.GetSpl(_nStage).GetCurrent().ToString();
            lbl_SplLoad.Text = Spindle.Manager.GetSpl(_nStage).GetLoad().ToString();
            lbl_SplCurPeak.Text = _data.SplCurrPeak.ToString();
            lbl_SplLoadPeak.Text = _data.SplLoadPeak.ToString();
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

        // Wheel 정보 갱신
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
            { 
                txt_WhlList.Clear(); 
            }
        }

        // IO Unit의 상태를 갱신한다.
        private void _UpdateIoCheckBox(CheckBox ckb)
        {
            EIoUnitID id = (EIoUnitID)ckb.Tag;

            bool newState = IoUnitManager.Get(id).Signal;
            if (ckb.Checked != newState)
            {
                ckb.Checked = newState;
            }
        }

        private async void btn_Manual_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            EManual manual = (EManual)btn.Tag;

            if (manual == EManual.GRD_DRESSING)
            {
                int ret = await MessageManager.ShowDialogDrsAsync();
                if (ret == 0) 
                { 
                    return; 
                }
                else 
                { 
                    _data.IsInitDrs = ret == 1; 
                }
            }

            // Manual 동작 지정
            SeqManager.Manual(_nStageSeq, manual);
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

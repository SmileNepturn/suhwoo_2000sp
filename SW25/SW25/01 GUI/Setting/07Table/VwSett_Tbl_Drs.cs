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
using SwComponent.PAD;
using SwUtil;

namespace SW25.GUI.TABLE
{
    public partial class VwSett_Tbl_Drs : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;

        private Label[] _lblMotName = new Label[6];
        private Label[] _lblMotStat = new Label[6];
        private Label[] _lblMotPos = new Label[6];
        private Label[] _lblMotVel = new Label[6];

        private Panel[] _pnlDrs = new Panel[Globals.DRESSING_PARA_COUNT];
        private ExTextBox[] _txtDep = new ExTextBox[Globals.DRESSING_PARA_COUNT];
        private ExTextBox[] _txtCyl = new ExTextBox[Globals.DRESSING_PARA_COUNT];
        private ExTextBox[] _txtTbl = new ExTextBox[Globals.DRESSING_PARA_COUNT];
        private ExTextBox[] _txtSpl = new ExTextBox[Globals.DRESSING_PARA_COUNT];
        private Label[] _lblCnt = new Label[Globals.DRESSING_PARA_COUNT];

        public VwSett_Tbl_Drs()
        {
            InitializeComponent();

            for (int i = 0; i < _lblMotStat.Length; i++)
            {
                _lblMotName[i] = pnl_Motion.Controls[$"lbl_AxisName{i}"] as Label;
                _lblMotStat[i] = pnl_Motion.Controls[$"lbl_Status{i}"] as Label;
                _lblMotPos[i] = pnl_Motion.Controls[$"lbl_Pos{i}"] as Label;
                _lblMotVel[i] = pnl_Motion.Controls[$"lbl_Vel{i}"] as Label;
            }

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                _pnlDrs[i] = pnl_Para.Controls[$"pnl_{i}"] as Panel;
                _txtDep[i] = _pnlDrs[i].Controls[$"txt_Dep{i}"] as ExTextBox;
                _txtCyl[i] = _pnlDrs[i].Controls[$"txt_Cyl{i}"] as ExTextBox;
                _txtTbl[i] = _pnlDrs[i].Controls[$"txt_Tbl{i}"] as ExTextBox;
                _txtSpl[i] = _pnlDrs[i].Controls[$"txt_Spl{i}"] as ExTextBox;
                _lblCnt[i] = pnl_Para.Controls[$"lbl_Cnt{i}"] as Label;
            }

            pbx_Step2.Tag = 2;
            pbx_Step3.Tag = 3;
            pbx_Step4.Tag = 4;


            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        public void Open()
        {
            Set();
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
            btn_Drs.Enabled = Data.IsEnable;
            btn_MeaDrs.Enabled = Data.IsEnable;
            btn_MeaWhl.Enabled = Data.IsEnable;

            int nIdx = 0;
            SwTools.Motion.IAxis pAxis;
            foreach (EAx axis in SeqManager.Axes[ESequence.STAGE1])
            {
                pAxis = Motion.Manager.GetAxis((int)axis);

                if (pAxis != null)
                {
                    _lblMotStat[nIdx].Text = pAxis.GetBusy() ? "Running" : "Idle";
                    _lblMotStat[nIdx].BackColor = Globals.COLOR_GL[pAxis.GetBusy()];
                    _lblMotPos[nIdx].Text = pAxis.GetEnc().ToString();
                    _lblMotVel[nIdx].Text = pAxis.GetVel().ToString();
                }

                nIdx++;
            }


            lbl_SplVel.Text = Spindle.Manager.GetSpl(0).GetVel().ToString();
            lbl_SplCur.Text = Spindle.Manager.GetSpl(0).GetCurrent().ToString();
            lbl_SplLoad.Text = Spindle.Manager.GetSpl(0).GetLoad().ToString();

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                _lblCnt[i].Text = $"{Data.Table[0].Wheel.ParmInit[i].Index}/{Data.Table[0].Wheel.ParmInit[i].Count}";
            }
        }

        public void Get()
        {
            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                if (i == 0 || i == 1)
                {
                    Data.Table[0].Wheel.ParmInit[i].Use = true;
                }
                else
                {
                    Data.Table[0].Wheel.ParmInit[i].Use = pnl_Para.Controls[$"pbx_Step{i}"].BackColor == Color.Lime;
                }

                double.TryParse(_txtDep[i].Text, out Data.Table[0].Wheel.ParmInit[i].Depth);
                double.TryParse(_txtCyl[i].Text, out Data.Table[0].Wheel.ParmInit[i].Cycle);
                double.TryParse(_txtTbl[i].Text, out Data.Table[0].Wheel.ParmInit[i].Table);
                int.TryParse(_txtSpl[i].Text, out Data.Table[0].Wheel.ParmInit[i].Spindle);
            }
            Data.Table[0].Wheel.Serial = txt_Serial.Text;
            Data.Table[0].Wheel.Outer = SwMath.ToDouble(txt_Width.Text);
            Data.Table[0].Wheel.TipWidth = SwMath.ToDouble(txt_TipWidth.Text);
            Data.Table[0].DrsWidth = SwMath.ToDouble(txt_DrsWidth.Text);
        }

        public void Set()
        {
            lbl_lmtime.Text = Data.Table[0].DateLastDrs.ToString("yyyy-MM-dd HH:mm:ss");

            int nIdx = 0;
            SwTools.Motion.IAxis pAxis;
            foreach (EAx axis in SeqManager.Axes[ESequence.STAGE1])
            {
                pAxis = Motion.Manager.GetAxis((int)axis);

                if (pAxis != null)
                {
                    _lblMotName[nIdx].Text = pAxis.GetName();
                }

                nIdx++;
            }


            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                if (i > 1)
                {
                    pnl_Para.Controls[$"pbx_Step{i}"].BackColor = Data.Table[0].Wheel.ParmInit[i].Use ? Color.Lime : Color.WhiteSmoke;
                    _pnlDrs[i].Enabled = Data.Table[0].Wheel.ParmInit[i].Use;
                }

                _txtDep[i].Text = Data.Table[0].Wheel.ParmInit[i].Depth.ToString();
                _txtCyl[i].Text = Data.Table[0].Wheel.ParmInit[i].Cycle.ToString();
                _txtTbl[i].Text = Data.Table[0].Wheel.ParmInit[i].Table.ToString();
                _txtSpl[i].Text = Data.Table[0].Wheel.ParmInit[i].Spindle.ToString();
            }
            txt_Serial.Text = Data.Table[0].Wheel.Serial;
            txt_Width.Text = Data.Table[0].Wheel.Outer.ToString();
            txt_TipWidth.Text = Data.Table[0].Wheel.TipWidth.ToString();
            txt_DrsWidth.Text = Data.Table[0].DrsWidth.ToString();
        }


        private void pbx_Step_Click(object sender, EventArgs e)
        {
            PictureBox pbx = sender as PictureBox;
            bool isUse = pbx.BackColor == Color.Lime;
            int index = int.Parse(pbx.Tag.ToString());

            pbx.BackColor = isUse ? Color.WhiteSmoke : Color.Lime;
            _pnlDrs[index].Enabled = !isUse;
        }

        private void btn_Drs_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_DRESSING_TBL);
        }

        private void btn_MeaWhl_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_MEASURE_WHEEL_TBL);
        }

        private void btn_MeaDrs_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_MEASURE_DRESSER_TBL);
        }

        private void btn_Stop_Click(object sender, EventArgs e)
        {
            
        }
    }
}

using SW25.Files;
using SwComponent;
using SwComponent.PAD;
using SwTools.Motion;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwManual_Dressing : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper; // pad 가져오기 위해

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
        private PictureBox[] _pbx = new PictureBox[3];

        private List<double> _whlListPre = new List<double>();
        private List<double> _whlList = new List<double>();

        private ESequence _seg;
        private List<Label> _inLbl = new List<Label>();

        private DataGrind _data;
        private Table _table;

        private int _nStage = Globals.STAGE_1;          // 기본 Stage index

        public VwManual_Dressing()
        {
            InitializeComponent();
            _seg = ESequence.STAGE1;

            _nStage = (_seg == ESequence.STAGE1) ? Globals.STAGE_1 : Globals.STAGE_2;

            _data = Data.Grind[_nStage];
            _table = Data.Table[_nStage];
            _data.CurrentStep = -1; // 프로그램 시작시 0번째 lbl의 색이 lime으로 설정되는 것을 방지

            for (int i = 0; i < _lblMotName.Length; i++)
            {
                _lblMotName[i] = pnl_Motion.Controls[$"lbl_AxisName{i}"] as Label;
                _lblMotStat[i] = pnl_Motion.Controls[$"lbl_Status{i}"] as Label;
                _lblMotPos[i] = pnl_Motion.Controls[$"lbl_Pos{i}"] as Label;
                _lblMotVel[i] = pnl_Motion.Controls[$"lbl_Vel{i}"] as Label;
            }

            for (int i = 0; i < 3; i++) 
            {
                _pbx[i] = pnl_Para.Controls[$"pbx_Step{i + 2}"] as PictureBox;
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

            _DrawIO();
            _DrawIO_ToolSetter();
            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        public void Open()
        {
            _whlList = new List<double>();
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

            int num = 0;
            IAxis pAxis;

            foreach (EAx axis in SeqManager.Axes[ESequence.STAGE1])
            {
                pAxis = Motion.Manager.GetAxis((int)axis);
               
                _lblMotStat[num].Text = pAxis.GetBusy() ? "Running" : "Idle";
                _lblMotStat[num].BackColor = Globals.COLOR_GL[pAxis.GetBusy()];
                _lblMotPos[num].Text = pAxis.GetEnc().ToString();
                _lblMotVel[num].Text = pAxis.GetVel().ToString();

                num++;
            }

            lbl_SplVel.Text = Spindle.Manager.GetSpl(0).GetVel().ToString();
            lbl_SplCur.Text = Spindle.Manager.GetSpl(0).GetCurrent().ToString();
            lbl_SplLoad.Text = Spindle.Manager.GetSpl(0).GetLoad().ToString();
            lbl_SplCurMax.Text = _data.SplCurrPeak.ToString();
            lbl_SplLoadMax.Text = _data.SplLoadPeak.ToString();

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                _lblCnt[i].Text = $"{_table.Wheel.ParmInit[i].Index}/{_table.Wheel.ParmInit[i].Count}";
            }

            lbl_WhlBf.Text = _table.Wheel.TipThkPre.ToString();
            lbl_WhlAf.Text = _table.Wheel.TipThk.ToString();
            lbl_WhlLoss.Text = _table.Wheel.TipThkLoss.ToString();

            _whlList = new List<double>(_table.Wheel.TipThkList);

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

            lbl_DrsBf.Text = _table.Wheel.DrsThkPre.ToString();
            lbl_DrsAf.Text = _table.Wheel.DrsThk.ToString();
            lbl_DrsLoss.Text = _table.Wheel.DrsThkLoss.ToString();

            foreach (Label lbl in _inLbl)
            {
                lbl.BackColor = Globals.COLOR_GL[Io.Get((EIo)lbl.Tag)];
            }

            if (_data.CurrentStep > -1) // 진행중인 스텝 색 변경
            {
                for (int i = 0; i < _lblCnt.Length; i++)
                {
                    if (i == _data.CurrentStep)   // 현재 스텝만 Lime
                        _lblCnt[i].BackColor = Color.Lime;
                    else
                        _lblCnt[i].BackColor = Color.Gainsboro; // 나머지는 전부 Gainsboro
                }
            }
        }

        public void Get()
        {
            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                if (i == 0 || i == 1)
                {
                    _table.Wheel.ParmInit[i].Use = true;
                }
                else
                {
                    _table.Wheel.ParmInit[i].Use = pnl_Para.Controls[$"pbx_Step{i}"].BackColor == Color.Lime;
                }

                double.TryParse(_txtDep[i].Text, out _table.Wheel.ParmInit[i].Depth);
                double.TryParse(_txtCyl[i].Text, out _table.Wheel.ParmInit[i].Cycle);
                double.TryParse(_txtTbl[i].Text, out _table.Wheel.ParmInit[i].Table);
                int.TryParse(_txtSpl[i].Text, out _table.Wheel.ParmInit[i].Spindle);

                _table.Wheel.ParmInit[i].Index = 0;
                _table.Wheel.ParmInit[i].Count = (int)SwMath.Div(_table.Wheel.ParmInit[i].Depth, _table.Wheel.ParmInit[i].Cycle);
            }
            _table.Wheel.Serial = txt_Serial.Text;
            _table.Wheel.Outer = SwMath.ToDouble(txt_Width.Text);
            _table.Wheel.TipWidth = SwMath.ToDouble(txt_TipWidth.Text);
            _table.Wheel.DrsOuter = SwMath.ToDouble(txt_DrsWidth.Text);
        }

        public void Set()
        {
            int num = 0;
            IAxis pAxis;

            foreach (EAx axis in SeqManager.Axes[ESequence.STAGE1])
            {
                pAxis = Motion.Manager.GetAxis((int)axis);
                _lblMotName[num].Text = pAxis.GetName();
                num++;
            }

            lbl_lmtime.Text = _table.DateLastDrs.ToString("yyyy-MM-dd HH:mm:ss");

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                if (i > 1)
                {
                    pnl_Para.Controls[$"pbx_Step{i}"].BackColor = _table.Wheel.ParmInit[i].Use ? Color.Lime : Color.WhiteSmoke;
                    _pnlDrs[i].Enabled = _table.Wheel.ParmInit[i].Use;
                }

                _txtDep[i].Text = _table.Wheel.ParmInit[i].Depth.ToString();
                _txtCyl[i].Text = _table.Wheel.ParmInit[i].Cycle.ToString();
                _txtTbl[i].Text = _table.Wheel.ParmInit[i].Table.ToString();
                _txtSpl[i].Text = _table.Wheel.ParmInit[i].Spindle.ToString();
            }
            txt_Serial.Text = _table.Wheel.Serial;
            txt_Width.Text = _table.Wheel.Outer.ToString();
            txt_TipWidth.Text = _table.Wheel.TipWidth.ToString();
            txt_DrsWidth.Text = _table.Wheel.DrsOuter.ToString();
        }

        private void _DrawIO()
        {
            var inList = Io.Manager.InList.Where(x => x.Group == _seg.ToString());
            foreach (var input in inList)
            {
                Label lbl = new Label
                {
                    Name = $"lbl_In{input.SwID}",
                    Tag = (EIo)input.SwID,
                    Width = pnl_In.Width - 10,
                    Height = 50,
                    Margin = new Padding(5, 5, 0, 0),
                    BackColor = Color.LightGray,
                    Text = input.UiName,
                };
                _inLbl.Add(lbl);
                pnl_In.Controls.Add(lbl);
            }
        }
        private void _DrawIO_ToolSetter() // 툴세터 감지 io만 출력
        {
            var input = Io.Manager.InList
                .FirstOrDefault(x =>
                    x.Group == _seg.ToString() &&
                    x.Label != null &&
                    x.Label.Equals("X198", StringComparison.OrdinalIgnoreCase));

            if (input != null)
            {
                Label lbl = new Label
                {
                    Name = $"lbl_In{input.SwID}",
                    Tag = (EIo)input.SwID,
                    Width = pnl_ToolSetter.Width - 10,
                    Height = 50,
                    Margin = new Padding(5, 5, 0, 0),
                    BackColor = Color.LightGray,
                    Text = input.UiName,
                };
                _inLbl.Add(lbl);
                pnl_ToolSetter.Controls.Add(lbl);
            }
        }

        private void _pbx_Step_Off(string tag)
        {
            if (!int.TryParse(tag, out int idx)) return; //예외 처리

            if (idx < 4)
            {
                for (int i = idx; i < 5; i++)
                {
                    var pbx = pnl_Para.Controls[$"pbx_Step{i}"] as PictureBox;

                    if (pbx != null)
                        pbx.BackColor = Color.WhiteSmoke;

                    _pnlDrs[i].Enabled = false;
                }
            }
        }
        private void _pbx_Step_On(string tag)
        {
            if (!int.TryParse(tag, out int idx)) return; //예외 처리
            var pbx = pnl_Para.Controls[$"pbx_Step{idx}"] as PictureBox;
            pbx.BackColor = Color.Lime;
            _pnlDrs[idx].Enabled = true;
        }

        private void pbx_Step_Click(object sender, EventArgs e)
        {
            var pbx = sender as PictureBox;
            if (pbx == null) return;

            bool isUse = pbx.BackColor == Color.Lime;
            string tag = pbx.Tag?.ToString();

            if (tag == "2")
            {
                if (isUse) _pbx_Step_Off(tag);
                else _pbx_Step_On(tag);
            }
            else if (tag == "3")
            {
                if (pbx_Step2.BackColor == Color.Lime)
                {
                    if (isUse) _pbx_Step_Off(tag);
                    else _pbx_Step_On(tag);
                }
                else
                    return;
            }
            else if (tag == "4")
            {
                if (pbx_Step2.BackColor == Color.Lime && pbx_Step3.BackColor == Color.Lime)
                {
                    pbx.BackColor = isUse ? Color.WhiteSmoke : Color.Lime;
                    _pnlDrs[4].Enabled = !isUse ? true : false;
                }
                else
                    return;
            }
        }
        private async void btn_Drs_Click(object sender, EventArgs e)
        {
            int ret = await MessageManager.ShowDialogDrsAsync();
            if (ret == 0) { return; }
            else { _data.IsInitDrs = ret == 1; }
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
            Data.IsButton[1] = true;
        }
    }
}

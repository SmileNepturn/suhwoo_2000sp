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
    public partial class VwManual_Table : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
        private int _nStage = 0;
        private ESequence _nStageSeq;                // Seqence module

        private Label[] _lblMotName = new Label[6];
        private Label[] _lblMotStat = new Label[6];
        private Label[] _lblMotPos = new Label[6];
        private Label[] _lblMotVel = new Label[6];

        private Panel[] _pnlGrd = new Panel[Globals.DRESSING_PARA_COUNT];
        private ExTextBox[] _txtDep = new ExTextBox[Globals.DRESSING_PARA_COUNT];
        private ExTextBox[] _txtCyl = new ExTextBox[Globals.DRESSING_PARA_COUNT];
        private ExTextBox[] _txtTbl = new ExTextBox[Globals.DRESSING_PARA_COUNT];
        private ExTextBox[] _txtSpl = new ExTextBox[Globals.DRESSING_PARA_COUNT];
        private Label[] _lblCnt = new Label[Globals.DRESSING_PARA_COUNT];

        private ESequence _seg;
        private List<Label> _inLbl = new List<Label>();

        private double MaxC, MaxL = 0;

        public VwManual_Table(ESequence seg)
        {
            InitializeComponent();
            _seg = seg;
            _nStage = (_seg == ESequence.STAGE1) ? 1 : (_seg == ESequence.STAGE2) ? 2 : 0;
            _nStageSeq = (_nStage == Globals.STAGE_1) ? ESequence.STAGE1 : ESequence.STAGE2;
            for (int i = 0; i < _lblMotName.Length; i++)
            {
                _lblMotName[i] = pnl_Motion.Controls[$"lbl_AxisName{i}"] as Label;
                _lblMotStat[i] = pnl_Motion.Controls[$"lbl_Status{i}"] as Label;
                _lblMotPos[i] = pnl_Motion.Controls[$"lbl_Pos{i}"] as Label;
                _lblMotVel[i] = pnl_Motion.Controls[$"lbl_Vel{i}"] as Label;
            }

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                _pnlGrd[i] = pnl_Para.Controls[$"pnl_{i}"] as Panel;
                _txtDep[i] = _pnlGrd[i].Controls[$"txt_Dep{i}"] as ExTextBox;
                _txtCyl[i] = _pnlGrd[i].Controls[$"txt_Cyl{i}"] as ExTextBox;
                _txtTbl[i] = _pnlGrd[i].Controls[$"txt_Tbl{i}"] as ExTextBox;
                _txtSpl[i] = _pnlGrd[i].Controls[$"txt_Spl{i}"] as ExTextBox;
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
        private void BindPair(Dictionary<EMeasureTbl, double> src, EMeasureTbl topKey, EMeasureTbl bottomKey, Label lblTop, Label lblBottom, Label lblTtv)
        {
            double top = 0, bottom = 0;
            bool hasTop = src != null && src.TryGetValue(topKey, out top);
            bool hasBottom = src != null && src.TryGetValue(bottomKey, out bottom);

            lblTop.Text = hasTop ? top.ToString() : "0";
            lblBottom.Text = hasBottom ? bottom.ToString() : "0";
            lblTtv.Text = (hasTop && hasBottom) ? SwMath.Sub(top, bottom).ToString() : "0";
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
            _TickMotion();
            btn_Mea.Enabled = Data.State == EState.IDLE; // 동작이 시작되면 클릭 안되게 조정
            btn_Grd.Enabled = Data.IsEnable;


            int num = 0;
            IAxis pAxis;

            foreach (EAx axis in SeqManager.Axes[_seg])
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

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                _lblCnt[i].Text = $"{Data.Table[0].GrdParm[i].Index}/{Data.Table[0].GrdParm[i].Count}";
            }
            var bf = Data.Grind[0].TblValueBf;

            BindPair(bf, EMeasureTbl.LEFT1_TOP, EMeasureTbl.LEFT1_BTM, lbl_TopBf_P1, lbl_BottomBf_P1, lbl_TTVBf_P1);
            BindPair(bf, EMeasureTbl.LEFT2_TOP, EMeasureTbl.LEFT2_BTM, lbl_TopBf_P2, lbl_BottomBf_P2, lbl_TTVBf_P2);
            BindPair(bf, EMeasureTbl.CENTER_TOP, EMeasureTbl.CENTER_BTM, lbl_TopBf_P3, lbl_BottomBf_P3, lbl_TTVBf_P3);
            BindPair(bf, EMeasureTbl.RIGHT2_TOP, EMeasureTbl.RIGHT2_BTM, lbl_TopBf_P4, lbl_BottomBf_P4, lbl_TTVBf_P4);
            BindPair(bf, EMeasureTbl.RIGHT1_TOP, EMeasureTbl.RIGHT1_BTM, lbl_TopBf_P5, lbl_BottomBf_P5, lbl_TTVBf_P5);

            var af = Data.Grind[0].TblValueAf;

            BindPair(af, EMeasureTbl.LEFT1_TOP, EMeasureTbl.LEFT1_BTM, lbl_TopCur_P1, lbl_BottomCur_P1, lbl_TTVCur_P1);
            BindPair(af, EMeasureTbl.LEFT2_TOP, EMeasureTbl.LEFT2_BTM, lbl_TopCur_P2, lbl_BottomCur_P2, lbl_TTVCur_P2);
            BindPair(af, EMeasureTbl.CENTER_TOP, EMeasureTbl.CENTER_BTM, lbl_TopCur_P3, lbl_BottomCur_P3, lbl_TTVCur_P3);
            BindPair(af, EMeasureTbl.RIGHT2_TOP, EMeasureTbl.RIGHT2_BTM, lbl_TopCur_P4, lbl_BottomCur_P4, lbl_TTVCur_P4);
            BindPair(af, EMeasureTbl.RIGHT1_TOP, EMeasureTbl.RIGHT1_BTM, lbl_TopCur_P5, lbl_BottomCur_P5, lbl_TTVCur_P5);

            foreach (Label lbl in _inLbl)
            {
                lbl.BackColor = Globals.COLOR_GL[Io.Get((EIo)lbl.Tag)];
            }

            lbl_WhlBf.Text = Data.Table[0].Wheel.TipThkPre.ToString();
            lbl_WhlAf.Text = Data.Table[0].Wheel.TipThk.ToString();
            lbl_WhlLoss.Text = Data.Table[0].Wheel.TipThkLoss.ToString();
            lbl_DrsBf.Text = Data.Table[0].Wheel.DrsThkPre.ToString();
            lbl_DrsAf.Text = Data.Table[0].Wheel.DrsThk.ToString();
            lbl_DrsLoss.Text = Data.Table[0].Wheel.DrsThkLoss.ToString();

            if (MaxC < Spindle.Manager.GetSpl(0).GetCurrent()) // 최대 값 찾기 위해
            {
                MaxC = Spindle.Manager.GetSpl(0).GetCurrent();
            }
            lbl_CurMax.Text = MaxC.ToString();

            if (MaxL < Spindle.Manager.GetSpl(0).GetLoad())
            {
                MaxL = Spindle.Manager.GetSpl(0).GetLoad();
            }
            lbl_LoadMax.Text = MaxL.ToString();
        }

        public void Get()
        {
            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                if (i == 0 || i == 1)
                {
                    Data.Table[0].GrdParm[i].Use = true;
                }
                else
                {
                    Data.Table[0].GrdParm[i].Use = pnl_Para.Controls[$"pbx_Step{i}"].BackColor == Color.Lime;
                }

                double.TryParse(_txtDep[i].Text, out Data.Table[0].GrdParm[i].Depth);
                double.TryParse(_txtCyl[i].Text, out Data.Table[0].GrdParm[i].Cycle);
                double.TryParse(_txtTbl[i].Text, out Data.Table[0].GrdParm[i].Table);
                int.TryParse(_txtSpl[i].Text, out Data.Table[0].GrdParm[i].Spindle);
            }

            double.TryParse(txt_Offset.Text, out double offset);
            Data.Table[0].Offset = offset;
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
            }


            lbl_lmtime.Text = Data.Table[0].DateLastDrs.ToString("yyyy-MM-dd HH:mm:ss");

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                if (i > 1)
                {
                    pnl_Para.Controls[$"pbx_Step{i}"].BackColor = Data.Table[0].GrdParm[i].Use ? Color.Lime : Color.WhiteSmoke;
                    _pnlGrd[i].Enabled = Data.Table[0].GrdParm[i].Use;
                }

                _txtDep[i].Text = Data.Table[0].GrdParm[i].Depth.ToString();
                _txtCyl[i].Text = Data.Table[0].GrdParm[i].Cycle.ToString();
                _txtTbl[i].Text = Data.Table[0].GrdParm[i].Table.ToString();
                _txtSpl[i].Text = Data.Table[0].GrdParm[i].Spindle.ToString();
            }

            txt_Offset.Text = Data.Table[0].Offset.ToString();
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

                    _pnlGrd[i].Enabled = false;
                }
            }
        }
        private void _pbx_Step_On(string tag)
        {
            if (!int.TryParse(tag, out int idx)) return; //예외 처리
            var pbx = pnl_Para.Controls[$"pbx_Step{idx}"] as PictureBox;
            pbx.BackColor = Color.Lime;
            _pnlGrd[idx].Enabled = true;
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
                    _pnlGrd[4].Enabled = !isUse ? true : false;
                }
                else
                    return;
            }
        }


        private void btn_stop_Click(object sender, EventArgs e)
        {
            Data.IsButton[1] = true;
        }

        private void btn_Grd_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(_seg, EManual.GRD_TABLE_GRINDING);
        }

        private void btn_Mea_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(_seg, EManual.GRD_MEASURE_TABLE);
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

            // Spindle 정보 max 정보 추가 예정
            lbl_SplVel.Text = Spindle.Manager.GetSpl(_nStage).GetVel().ToString();
            lbl_SplCur.Text = Spindle.Manager.GetSpl(_nStage).GetCurrent().ToString();
            lbl_SplLoad.Text = Spindle.Manager.GetSpl(_nStage).GetLoad().ToString();
        }
    }
}

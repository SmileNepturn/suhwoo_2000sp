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
    public partial class VwSett_Tbl_TbGrd : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;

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

        public VwSett_Tbl_TbGrd()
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
            btn_Grd.Enabled = Data.IsEnable;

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
                _lblCnt[i].Text = $"{Data.Table[0].GrdParm[i].Index}/{Data.Table[0].GrdParm[i].Count}";
            }
            //BF 측정값
            if (Data.Grind[0].TblValueBf.Keys.Count >= 10)
            {
                lbl_TopBf_P1.Text = Data.Grind[0].TblValueBf[EMeasureTbl.LEFT1_TOP].ToString();
                lbl_TopBf_P2.Text = Data.Grind[0].TblValueBf[EMeasureTbl.LEFT2_TOP].ToString();
                lbl_TopBf_P3.Text = Data.Grind[0].TblValueBf[EMeasureTbl.CENTER_TOP].ToString();
                lbl_TopBf_P4.Text = Data.Grind[0].TblValueBf[EMeasureTbl.RIGHT2_TOP].ToString();
                lbl_TopBf_P5.Text = Data.Grind[0].TblValueBf[EMeasureTbl.RIGHT1_TOP].ToString();

                lbl_BottomBf_P1.Text = Data.Grind[0].TblValueBf[EMeasureTbl.RIGHT1_BTM].ToString();
                lbl_BottomBf_P2.Text = Data.Grind[0].TblValueBf[EMeasureTbl.RIGHT2_BTM].ToString();
                lbl_BottomBf_P3.Text = Data.Grind[0].TblValueBf[EMeasureTbl.CENTER_BTM].ToString();
                lbl_BottomBf_P4.Text = Data.Grind[0].TblValueBf[EMeasureTbl.LEFT2_BTM].ToString();
                lbl_BottomBf_P5.Text = Data.Grind[0].TblValueBf[EMeasureTbl.LEFT1_BTM].ToString();

                lbl_TTVBf_P1.Text = SwMath.Sub(double.Parse(lbl_TopBf_P1.Text), double.Parse(lbl_BottomBf_P1.Text)).ToString();
                lbl_TTVBf_P2.Text = SwMath.Sub(double.Parse(lbl_TopBf_P2.Text), double.Parse(lbl_BottomBf_P2.Text)).ToString();
                lbl_TTVBf_P3.Text = SwMath.Sub(double.Parse(lbl_TopBf_P3.Text), double.Parse(lbl_BottomBf_P3.Text)).ToString();
                lbl_TTVBf_P4.Text = SwMath.Sub(double.Parse(lbl_TopBf_P4.Text), double.Parse(lbl_BottomBf_P4.Text)).ToString();
                lbl_TTVBf_P5.Text = SwMath.Sub(double.Parse(lbl_TopBf_P5.Text), double.Parse(lbl_BottomBf_P5.Text)).ToString();
            }

            if (Data.Grind[0].TblValueAf.Keys.Count >= 10)
            {
                //AF 측정값
                lbl_TopCur_P1.Text = Data.Grind[0].TblValueAf[EMeasureTbl.LEFT1_TOP].ToString();
                lbl_TopCur_P2.Text = Data.Grind[0].TblValueAf[EMeasureTbl.LEFT2_TOP].ToString();
                lbl_TopCur_P3.Text = Data.Grind[0].TblValueAf[EMeasureTbl.CENTER_TOP].ToString();
                lbl_TopCur_P4.Text = Data.Grind[0].TblValueAf[EMeasureTbl.RIGHT2_TOP].ToString();
                lbl_TopCur_P5.Text = Data.Grind[0].TblValueAf[EMeasureTbl.RIGHT1_TOP].ToString();

                lbl_BottomCur_P1.Text = Data.Grind[0].TblValueAf[EMeasureTbl.RIGHT1_BTM].ToString();
                lbl_BottomCur_P2.Text = Data.Grind[0].TblValueAf[EMeasureTbl.RIGHT2_BTM].ToString();
                lbl_BottomCur_P3.Text = Data.Grind[0].TblValueAf[EMeasureTbl.CENTER_BTM].ToString();
                lbl_BottomCur_P4.Text = Data.Grind[0].TblValueAf[EMeasureTbl.LEFT2_BTM].ToString();
                lbl_BottomCur_P5.Text = Data.Grind[0].TblValueAf[EMeasureTbl.LEFT1_BTM].ToString();

                lbl_TTVCur_P1.Text = SwMath.Sub(double.Parse(lbl_TopCur_P1.Text), double.Parse(lbl_BottomCur_P1.Text)).ToString();
                lbl_TTVCur_P2.Text = SwMath.Sub(double.Parse(lbl_TopCur_P2.Text), double.Parse(lbl_BottomCur_P2.Text)).ToString();
                lbl_TTVCur_P3.Text = SwMath.Sub(double.Parse(lbl_TopCur_P3.Text), double.Parse(lbl_BottomCur_P3.Text)).ToString();
                lbl_TTVCur_P4.Text = SwMath.Sub(double.Parse(lbl_TopCur_P4.Text), double.Parse(lbl_BottomCur_P4.Text)).ToString();
                lbl_TTVCur_P5.Text = SwMath.Sub(double.Parse(lbl_TopCur_P5.Text), double.Parse(lbl_BottomCur_P5.Text)).ToString();
            }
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
        }


        public void Set()
        {
            lbl_lmtime.Text = Data.Table[0].DateLastDrs.ToString("yyyy-MM-dd HH:mm:ss");


            // 각 축의 이름을 표기한다.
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
                    pnl_Para.Controls[$"pbx_Step{i}"].BackColor = Data.Table[0].GrdParm[i].Use ? Color.Lime : Color.WhiteSmoke;
                    _pnlGrd[i].Enabled = Data.Table[0].GrdParm[i].Use;
                }

                _txtDep[i].Text = Data.Table[0].GrdParm[i].Depth.ToString();
                _txtCyl[i].Text = Data.Table[0].GrdParm[i].Cycle.ToString();
                _txtTbl[i].Text = Data.Table[0].GrdParm[i].Table.ToString();
                _txtSpl[i].Text = Data.Table[0].GrdParm[i].Spindle.ToString();
            }
        }
        private void pbx_Step_Click(object sender, EventArgs e)
        {
            PictureBox pbx = sender as PictureBox;
            bool isUse = pbx.BackColor == Color.Lime;
            int index = int.Parse(pbx.Tag.ToString());

            pbx.BackColor = isUse ? Color.WhiteSmoke : Color.Lime;
            pnl_Para.Controls[$"pnl_{index}"].Enabled = !isUse;
        }

        private void btn_stop_Click(object sender, EventArgs e)
        {

        }

        private void btn_Grd_Click(object sender, EventArgs e)
        {

        }

        private void btn_Mea_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_MEASURE_TABLE);
        }

    }
}

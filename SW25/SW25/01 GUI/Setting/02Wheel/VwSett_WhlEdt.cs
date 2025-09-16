using SwComponent;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SwComponent.PAD;
using System.Drawing;
using System.Linq;

namespace SW25.GUI.WheelUI
{
    public partial class VwSett_WhlEdt : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
        private Panel[] _pnl = new Panel[5];
        private Panel[] _Prdpnl = new Panel[5];

        private List<double> _whlListPre = new List<double>();
        private List<double> _whlList = new List<double>();

        public VwSett_WhlEdt() 
        {
            InitializeComponent();

            pbx_Step2.Tag = 2;
            pbx_Step3.Tag = 3;
            pbx_Step4.Tag = 4;
            pbx_PrdStep2.Tag = 2;
            pbx_PrdStep3.Tag = 3;
            pbx_PrdStep4.Tag = 4;

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
            for(int i = 0; i < 5; i++)
            {
                _pnl[i] = pnl_Para.Controls[$"pnl_{i}"] as Panel;
                _Prdpnl[i] = pnl_Para.Controls[$"pnl_Prd{i}"] as Panel;
            }
        }

        public void Open()
        {
            Set();
        }

        public void Close()
        {
        }

        public void Release()
        {
        }

        public void OnTick()
        {
            lbl_StatusX.Text = Motion.GetAxis(EAx.STAGE1_Y).GetBusy() ? "Running" : "Idle";
            lbl_StatusX.BackColor = Globals.COLOR_GL[Motion.GetAxis(EAx.STAGE1_Y).GetBusy()];
            lbl_PosX.Text = Motion.GetAxis(EAx.STAGE1_Y).GetEnc().ToString();
            lbl_StatusZ.Text = Motion.GetAxis(EAx.STAGE1_Z).GetBusy() ? "Running" : "Idle";
            lbl_StatusZ.BackColor = Globals.COLOR_GL[Motion.GetAxis(EAx.STAGE1_Z).GetBusy()];
            lbl_PosZ.Text = Motion.GetAxis(EAx.STAGE1_Z).GetEnc().ToString();

            lbl_SplVel.Text = Spindle.Manager.GetSpl(0).GetVel().ToString();

            txt_RefPos.Text = Data.TempPad.RefPosition.ToString();
            _whlList = new List<double>(Data.TempPad.TipPosList);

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

        public void Get()
        {
            Data.TempPad.Serial = txt_Serial.Text;
            Data.TempPad.Outer = SwMath.ToDouble(txt_Outer.Text);
            Data.TempPad.TipWidth = SwMath.ToDouble(txt_Width.Text);
            Data.TempPad.RefPosition = SwMath.ToDouble(txt_RefPos.Text);
            Data.TempPad.RefTip = SwMath.ToDouble(txt_RefTip.Text);

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                if (i == 0 || i == 1)
                {
                    Data.TempPad.ParmInit[i].Use = true;
                    Data.TempPad.ParmPrd[i].Use = true;
                }
                else
                {
                    Data.TempPad.ParmInit[i].Use = pnl_Para.Controls[$"pbx_Step{i}"].BackColor == Color.Lime;
                    Data.TempPad.ParmPrd[i].Use = pnl_Para.Controls[$"pbx_PrdStep{i}"].BackColor == Color.Lime;
                }
                Panel pnl = (Panel)pnl_Para.Controls[$"pnl_{i}"];
                if (pnl.Controls[$"txt_Dep{i}"] is TextBox txtDepth &&
                    pnl.Controls[$"txt_Cyl{i}"] is TextBox txtCycle &&
                    pnl.Controls[$"txt_Tbl{i}"] is TextBox txtTable &&
                    pnl.Controls[$"txt_Spl{i}"] is TextBox txtSpindle)
                {
                    double.TryParse(txtDepth.Text, out Data.TempPad.ParmInit[i].Depth);
                    double.TryParse(txtCycle.Text, out Data.TempPad.ParmInit[i].Cycle);
                    double.TryParse(txtTable.Text, out Data.TempPad.ParmInit[i].Table);
                    int.TryParse(txtSpindle.Text, out Data.TempPad.ParmInit[i].Spindle);
                }

                pnl = (Panel)pnl_Para.Controls[$"pnl_Prd{i}"];
                if (pnl.Controls[$"txt_PrdDep{i}"] is TextBox depth &&
                    pnl.Controls[$"txt_PrdCyl{i}"] is TextBox cycle &&
                    pnl.Controls[$"txt_PrdTbl{i}"] is TextBox table &&
                    pnl.Controls[$"txt_PrdSpl{i}"] is TextBox spindle)
                {
                    double.TryParse(depth.Text, out Data.TempPad.ParmPrd[i].Depth);
                    double.TryParse(cycle.Text, out Data.TempPad.ParmPrd[i].Cycle);
                    double.TryParse(table.Text, out Data.TempPad.ParmPrd[i].Table);
                    int.TryParse(spindle.Text, out Data.TempPad.ParmPrd[i].Spindle);
                }
            }
        }

        public void Set()
        {
            txt_Name.Text = Data.TempPad.Name;
            txt_Serial.Text = Data.TempPad.Serial;
            txt_Outer.Text = Data.TempPad.Outer.ToString();
            txt_Width.Text = Data.TempPad.TipWidth.ToString();
            txt_CurTip.Text = Data.TempPad.TipThk.ToString();
            txt_RefPos.Text = Data.TempPad.RefPosition.ToString();
            txt_RefTip.Text = Data.TempPad.RefTip.ToString();

            for (int i = 0; i < Globals.DRESSING_PARA_COUNT; i++)
            {
                Panel pnl = (Panel)pnl_Para.Controls[$"pnl_{i}"];
                Panel pnlPrd = (Panel)pnl_Para.Controls[$"pnl_Prd{i}"];
                if (i == 0 || i == 1)
                {

                }
                else
                {
                    pnl_Para.Controls[$"pbx_Step{i}"].BackColor = Data.TempPad.ParmInit[i].Use ? Color.Lime : Color.WhiteSmoke;
                    pnl.Enabled = Data.TempPad.ParmInit[i].Use;
                    pnl_Para.Controls[$"pbx_PrdStep{i}"].BackColor = Data.TempPad.ParmPrd[i].Use ? Color.Lime : Color.WhiteSmoke;
                    pnlPrd.Enabled = Data.TempPad.ParmPrd[i].Use;
                }

                pnl.Controls[$"txt_Dep{i}"].Text = Data.TempPad.ParmInit[i].Depth.ToString();
                pnl.Controls[$"txt_Cyl{i}"].Text = Data.TempPad.ParmInit[i].Cycle.ToString();
                pnl.Controls[$"txt_Tbl{i}"].Text = Data.TempPad.ParmInit[i].Table.ToString();
                pnl.Controls[$"txt_Spl{i}"].Text = Data.TempPad.ParmInit[i].Spindle.ToString();

                pnlPrd.Controls[$"txt_PrdDep{i}"].Text = Data.TempPad.ParmPrd[i].Depth.ToString();
                pnlPrd.Controls[$"txt_PrdCyl{i}"].Text = Data.TempPad.ParmPrd[i].Cycle.ToString();
                pnlPrd.Controls[$"txt_PrdTbl{i}"].Text = Data.TempPad.ParmPrd[i].Table.ToString();
                pnlPrd.Controls[$"txt_PrdSpl{i}"].Text = Data.TempPad.ParmPrd[i].Spindle.ToString();
            }
        }

        private void btn_Mea_Click(object sender, EventArgs e)
        {
            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_MEASURE_PAD_REF);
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

                    _pnl[i].Enabled = false;
                }
            }
        }
        private void _pbx_Step_On(string tag)
        {
            if (!int.TryParse(tag, out int idx)) return; //예외 처리
            var pbx = pnl_Para.Controls[$"pbx_Step{idx}"] as PictureBox;
            pbx.BackColor = Color.Lime;
            _pnl[idx].Enabled = true;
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
                    _pnl[4].Enabled = !isUse ? true : false;
                }
                else
                    return;
            }
        }
        private void _pbx_PrdStep_Off(string tag)
        {
            if (!int.TryParse(tag, out int idx)) return; //예외 처리

            if (idx < 4)
            {
                for (int i = idx; i < 5; i++)
                {
                    var pbx = pnl_Para.Controls[$"pbx_PrdStep{i}"] as PictureBox;

                    if (pbx != null)
                        pbx.BackColor = Color.WhiteSmoke;

                    _Prdpnl[i].Enabled = false;
                }
            }
        }
        private void _pbx_PrdStep_On(string tag)
        {
            if (!int.TryParse(tag, out int idx)) return; //예외 처리
            var pbx = pnl_Para.Controls[$"pbx_PrdStep{idx}"] as PictureBox;
            pbx.BackColor = Color.Lime;
            _Prdpnl[idx].Enabled = true;
        }

        private void pbx_PrdStep_Click(object sender, EventArgs e)
        {
            var pbx = sender as PictureBox;
            if (pbx == null) return;

            bool isUse = pbx.BackColor == Color.Lime;
            string tag = pbx.Tag?.ToString();

            if (tag == "2")
            {
                if (isUse) _pbx_PrdStep_Off(tag);
                else _pbx_PrdStep_On(tag);
            }
            else if (tag == "3")
            {
                if (pbx_PrdStep2.BackColor == Color.Lime)
                {
                    if (isUse) _pbx_PrdStep_Off(tag);
                    else _pbx_PrdStep_On(tag);
                }
                else
                    return;
            }
            else if (tag == "4")
            {
                if (pbx_PrdStep2.BackColor == Color.Lime && pbx_PrdStep3.BackColor == Color.Lime)
                {
                    pbx.BackColor = isUse ? Color.WhiteSmoke : Color.Lime;
                    _Prdpnl[4].Enabled = !isUse ? true : false;
                }
                else
                    return;
            }
        }
    }
}

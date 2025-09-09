using SwComponent;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Windows.Forms;
using SwComponent.PAD;
using System.Drawing;

namespace SW25.GUI.WheelUI
{
    public partial class VwSett_WhlEdt : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;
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
            
        }

        private void pbx_Step_Click(object sender, EventArgs e)
        {
            PictureBox pbx = sender as PictureBox;
            bool isUse = pbx.BackColor == Color.Lime;
            int index = int.Parse(pbx.Tag.ToString());

            pbx.BackColor = isUse ? Color.WhiteSmoke : Color.Lime;
            pnl_Para.Controls[$"pnl_{index}"].Enabled = !isUse;
        }

        private void pbx_PrdStep_Click(object sender, EventArgs e)
        {
            PictureBox pbx = sender as PictureBox;
            bool isUse = pbx.BackColor == Color.Lime;
            int index = int.Parse(pbx.Tag.ToString());

            pbx.BackColor = isUse ? Color.WhiteSmoke : Color.Lime;
            pnl_Para.Controls[$"pnl_Prd{index}"].Enabled = !isUse;
        }
    }
}

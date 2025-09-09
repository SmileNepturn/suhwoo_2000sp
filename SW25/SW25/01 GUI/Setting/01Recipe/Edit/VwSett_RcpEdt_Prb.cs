using SW25.Files;
using SwComponent;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwSett_RcpEdt_Prb : UserControl, IViewControl
    {
        private int _index = 0;
        private ExMeasurePanel[] _pnl = new ExMeasurePanel[2];

        public VwSett_RcpEdt_Prb() 
        {
            InitializeComponent();

            for (int i = 0; i < 2; i++)
            {
                _pnl[i] = new ExMeasurePanel
                {
                    Width = 800,
                    Height = 800,
                    Margin = new Padding(0),
                    Location = new Point(0, 0),
                    ExAntiAlias = true,
                    ExShowLabels = false
                };
            }
        }

        public void Open()
        {
            _pnl[_index].ClearPoints();
            Set();
            pnl_Base.Controls.Add(_pnl[_index]);
        }

        public void Close()
        {

        }

        public void Release()
        {
            for (int i = 0; i < 2; i++)
            {
                _pnl[i].Dispose();
            }
        }

        public void OnTick()
        {
            int cnt = _pnl[_index].SelectedPoints.Count;
            pnl_Align.Enabled = cnt > 1;
            pnl_1st.Enabled = cnt > 0;
            lbl_1stX.Text = cnt > 0 ? _pnl[_index].SelectedPoints[0].Pt.X.ToString() : "-";
            lbl_1stY.Text = cnt > 0 ? _pnl[_index].SelectedPoints[0].Pt.Y.ToString() : "-";
            lbl_1stXpos.Text = cnt > 0 ? _pnl[_index].SelectedPoints[0].Offset.X.ToString() : "-";
            lbl_1stYpos.Text = cnt > 0 ? _pnl[_index].SelectedPoints[0].Offset.Y.ToString() : "-";
            lbl_Count.Text = cnt.ToString();
        }

        public void Get()
        {
                _pnl[0].Get(Data.TempRecipe.BfPoints);
                _pnl[1].Get(Data.TempRecipe.AfPoints);
        }

        public void Set()
        {
                _pnl[0].Set(Data.TempRecipe.Width, Data.TempRecipe.Height, Data.TempRecipe.BfPoints);
                _pnl[1].Set(Data.TempRecipe.Width, Data.TempRecipe.Height, Data.TempRecipe.AfPoints);
        }                

        private void btn_AlignX_Click(object sender, EventArgs e)
        {
            if (_pnl[_index].SelectedPoints.Count < 2)
            {
                MessageBox.Show("두 개 이상의 포인트를 선택하세요.");
                return;
            }
            _pnl[_index].AlignX();
        }

        private void btn_AlignY_Click(object sender, EventArgs e)
        {
            if (_pnl[_index].SelectedPoints.Count < 2)
            {
                MessageBox.Show("두 개 이상의 포인트를 선택하세요.");
                return;
            }
            _pnl[_index].AlignY();
        }

        private void rdb_Type_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            _index = rdb_Bf.Checked ? 0 : 1;

            pnl_Base.Controls.Add(_pnl[_index]);
        }
    }
}

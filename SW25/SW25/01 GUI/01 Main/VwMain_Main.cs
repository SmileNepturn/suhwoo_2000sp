using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwMain_Main : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            MAIN,
            STAGE1,
            STAGE2,
            // PROBE,
            // LASER,
        }

        private readonly ViewManager<EView> _view;

        public VwMain_Main()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.MAIN, new VwMain_Auto());
            _view.Register(EView.STAGE1, new VwMain_GrdMain(Globals.STAGE_1));
            _view.Register(EView.STAGE2, new VwMain_GrdMain(Globals.STAGE_2));

            //_view.Register(EView.MAIN, new VwMain_GrdMain());
            //_view.Register(EView.PROBE, new VwMain_GrdPrb());
            //_view.Register(EView.LASER, new VwMain_GrdLsr());

            rdb_Main.Tag = EView.MAIN;
            rdb_Stage1.Tag = EView.STAGE1;
            rdb_Stage2.Tag = EView.STAGE2;
        }

        public void Open()
        {
            rdb_Main.Checked = true;
            _view.Show(EView.MAIN);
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

        }

        public void Set()
        {

        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rdb && rdb.Checked) { _view.Show((EView)rdb.Tag); }
        }


        private void btn_Stop_Click(object sender, EventArgs e)
        {
            Data.IsButton[1] = true;
        }

        private void btn_Reset_Click(object sender, EventArgs e)
        {
            Data.IsButton[2] = true;
        }

        private void btn_Safty_Click(object sender, EventArgs e)
        {
            MessageManager.ShowSafty();
        }

        private void btn_Warm_Click(object sender, EventArgs e)
        {
            MessageManager.ShowWarm();
        }

        private void btn_Grren_Click(object sender, EventArgs e)
        {
            MessageManager.ShowGreen();
        }

        private void btn_GEM_Click(object sender, EventArgs e)
        {
            if (CSecsGem.Instance.formGEM.Visible == true)
            {
                CSecsGem.Instance.formGEM.Display_Hide();
            }
            else
            {
                CSecsGem.Instance.formGEM.Display();
            }
        }

        private void btn_Start_Click(object sender, EventArgs e)
        {
            Data.IsButton[0] = true;
        }
    }
}

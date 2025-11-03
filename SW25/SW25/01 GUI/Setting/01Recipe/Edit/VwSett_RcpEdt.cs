using SwComponent;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwSett_RcpEdt : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            GENERAL,
            STAGE1,
            STAGE2,
            PROBE1,
            PROBE2,
            LASER1,
            LASER2,
            ETC,
        }

        private readonly ViewManager<EView> _view;

        public VwSett_RcpEdt() 
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.GENERAL, new VwSett_RcpEdt_Gen());
            _view.Register(EView.STAGE1, new VwSett_RcpEdt_Grd(Globals.STAGE_1));
            _view.Register(EView.STAGE2, new VwSett_RcpEdt_Grd(Globals.STAGE_2));
            _view.Register(EView.PROBE1, new VwSett_RcpEdt_Prb(Globals.STAGE_1));
            _view.Register(EView.PROBE2, new VwSett_RcpEdt_Prb(Globals.STAGE_2));
            _view.Register(EView.LASER1, new VwSett_RcpEdt_Lsr(Globals.STAGE_1));
            _view.Register(EView.LASER2, new VwSett_RcpEdt_Lsr(Globals.STAGE_2));
            _view.Register(EView.ETC, new VwSett_RcpEdt_Etc());

            rdb_Gen.Tag = EView.GENERAL;
            rdb_Grd.Tag = EView.STAGE1;
            rdb_Prb.Tag = EView.PROBE1;
            rdb_Lsr.Tag = EView.LASER1;
            rdb_Etc.Tag = EView.ETC;
        }

        public void Open()
        {
            _view.Show(EView.GENERAL);
            rdb_Gen.Checked = true;
            lbl_Group.Text = Data.EditRecipe[Globals.STAGE_1].Group;
            lbl_Recipe.Text = Data.EditRecipe[Globals.STAGE_1].Name;
        }

        public void Close()
        {
            _view.Stop();
        }

        public void Release()
        {
            _view.Dispose();
        }

        public void OnTick()
        {
            
        }

        public void Get()
        {
            _view.Get();
        }

        public void Set()
        {
            _view.Set();
        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rdb && rdb.Checked)
            {
                _view.Show((EView)rdb.Tag);
            }
        }
    }
}

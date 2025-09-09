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
            GRIND,
            PROBE,
            LASER,
            ETC,
        }

        private readonly ViewManager<EView> _view;

        public VwSett_RcpEdt() 
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.GENERAL, new VwSett_RcpEdt_Gen());
            _view.Register(EView.GRIND, new VwSett_RcpEdt_Grd());
            _view.Register(EView.PROBE, new VwSett_RcpEdt_Prb());
            _view.Register(EView.LASER, new VwSett_RcpEdt_Lsr());
            _view.Register(EView.ETC, new VwSett_RcpEdt_Etc());

            rdb_Gen.Tag = EView.GENERAL;
            rdb_Grd.Tag = EView.GRIND;
            rdb_Prb.Tag = EView.PROBE;
            rdb_Lsr.Tag = EView.LASER;
            rdb_Etc.Tag = EView.ETC;
        }

        public void Open()
        {
            _view.Show(EView.GENERAL);
            rdb_Gen.Checked = true;
            lbl_Group.Text = Data.TempRecipe.Group;
            lbl_Recipe.Text = Data.TempRecipe.Name;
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

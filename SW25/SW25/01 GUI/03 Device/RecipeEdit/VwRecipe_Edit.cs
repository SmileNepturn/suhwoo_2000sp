using SwComponent;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace SW25.GUI.RecipeUI
{
    public partial class VwRecipe_Edit : UserControl, IViewControl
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

        public VwRecipe_Edit() 
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.GENERAL, new VwRecipe_EditGeneral());
            _view.Register(EView.GRIND, new VwRecipe_EditGrind());
            _view.Register(EView.PROBE, new VwRecipe_EditProbe());
            _view.Register(EView.LASER, new VwRecipe_EditLaser());
            _view.Register(EView.ETC, new VwRecipe_EditEtc());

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
            lbl_Group.Text = Data.EditRecipe.Group;
            lbl_Recipe.Text = Data.EditRecipe.Name;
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

        private void VwRecipe_Edit_Load(object sender, EventArgs e)
        {

        }
    }
}

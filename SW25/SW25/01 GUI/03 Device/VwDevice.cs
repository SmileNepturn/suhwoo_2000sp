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
    public partial class VwDevice : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            RECIPE,
            PAD,
            SYSTEMPOS,
            BASEPOS,
        }

        private readonly ViewManager<EView> _view;

        public VwDevice()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.RECIPE, new VwManual_General());
            _view.Register(EView.PAD, new VwManual_General());
            _view.Register(EView.SYSTEMPOS, new VwManual_General());
            _view.Register(EView.BASEPOS, new VwManual_General());

            rdb_Recipe.Tag = EView.RECIPE;
            rdb_Pad.Tag = EView.PAD;
            rdb_SystemPos.Tag = EView.SYSTEMPOS;
            rdb_BasePos.Tag = EView.BASEPOS;
        }

        public void Open()
        {
            rdb_Recipe.Checked = true;
            _view.Show(EView.RECIPE);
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
            if (sender is RadioButton rdb && rdb.Checked)
            {
                _view.Show((EView)rdb.Tag);
            }
        }
    }
}

using SwComponent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25.GUI.OptionUI
{
    public partial class VwSett_OptMea : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            GENERAL,
            LASER,
        }

        private readonly ViewManager<EView> _view;

        public VwSett_OptMea() 
        {
            InitializeComponent();

            _view = new ViewManager<EView>(pnl_View);
            //_view.Register(EView.GENERAL, new VwSett_OptMea_Gen());
            //_view.Register(EView.LASER, new VwSett_OptMea_Lsr());

            //rdb_Gen.Tag = EView.GENERAL;
            //rdb_Lsr.Tag = EView.LASER;
        }

        public void Open()
        {
            //_view.Show(EView.GENERAL);
            //rdb_Gen.Checked = true;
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
            _view.Get(_view.Current);
        }

        public void Set()
        {
            _view.Set();
        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            //if (sender is RadioButton rdb && rdb.Checked)
            //{
            //    _view.Show((EView)rdb.Tag);
            //}
        }
    }
}

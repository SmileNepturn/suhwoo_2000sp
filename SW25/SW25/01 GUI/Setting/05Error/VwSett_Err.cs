using SW25.GUI.ErrUI;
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

namespace SW25.GUI
{
    public partial class VwSett_Err : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,

            LIST,
            HIST,
        }

        private readonly ViewManager<EView> _view;

        public VwSett_Err()
        {
            InitializeComponent();

            _view = new ViewManager<EView>(pnl_View);
            _view.Register(EView.LIST, new VwSett_ErrList());
            _view.Register(EView.HIST, new VwSett_ErrHist());

            rdb_List.Tag = EView.LIST;
            rdb_Hist.Tag = EView.HIST;
        }

        public void Open()
        {
            _view.Show(EView.LIST);
            rdb_List.Checked = true;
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

        }

        public void Set()
        {

        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            _view.Show((EView)rdb.Tag);
            //_Log($"[TOOLS->{rdb.Text}] button click.");
        }
    }
}

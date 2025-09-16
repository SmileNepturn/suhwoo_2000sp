using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SW25.MessageUI.Wait;
using SwComponent;

namespace SW25.MessageUI
{
    public partial class VwMsgWait : UserControl, ICloseRequestable, IViewControl
    {
        private enum EView
        {
            NONE,
            MAIN,
            PROBE,
            LASER,
        }
        public event EventHandler CloseRequested;
        private readonly ViewManager<EView> _view;
        private readonly VwMsgWait_Main _viewMain = new VwMsgWait_Main();

        public VwMsgWait() : base()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);
            _view.Register(EView.MAIN, _viewMain);
            _view.Register(EView.PROBE, new VwMsgWait_Probe());
            _view.Register(EView.LASER, new VwMsgWait_Laser());

            _viewMain.CloseRequested += _viewMain_CloseRequested;

            rdb_Main.Tag = EView.MAIN;
            rdb_Probe.Tag = EView.PROBE;
            rdb_Laser.Tag = EView.LASER;
        }

        private void _viewMain_CloseRequested(object sender, EventArgs e)
        {
            CloseRequested?.Invoke(this, EventArgs.Empty);
        }

        public void Open()
        {
            rdb_Main.Checked = true;
            rdb_Probe.Checked = false;
            rdb_Laser.Checked = false;
            _view.Show(EView.MAIN);
            Set();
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
            _view.Set();
        }

        private void rdb_Menu_Click(object sender, EventArgs e)
        {
            if (sender is RadioButton rdb && rdb.Checked)
            {
                _view.Show((EView)rdb.Tag);
            }
        }
    }
}

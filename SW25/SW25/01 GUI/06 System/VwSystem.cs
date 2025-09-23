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
    public partial class VwSystem : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            IO,
            MOTION,
            SPINDLE,
            PROBE,
            LASER,
            TOWER,
            MASTER,
        }

        private readonly ViewManager<EView> _view;

        public VwSystem()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.IO, new VwManual_General());
            _view.Register(EView.MOTION, new VwManual_General());
            _view.Register(EView.SPINDLE, new VwManual_General());
            _view.Register(EView.PROBE, new VwManual_General());
            _view.Register(EView.LASER, new VwManual_General());
            _view.Register(EView.TOWER, new VwManual_General());
            _view.Register(EView.MASTER, new VwManual_General());

            rdb_IO.Tag = EView.IO;
            rdb_Motion.Tag = EView.MOTION;
            rdb_Spindle.Tag = EView.SPINDLE;
            rdb_Probe.Tag = EView.PROBE;
            rdb_Laser.Tag = EView.LASER;
            rdb_Tower.Tag = EView.TOWER;
            rdb_Master.Tag = EView.MASTER;
        }

        public void Open()
        {
            rdb_IO.Checked = true;
            _view.Show(EView.IO);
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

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
    public partial class VwOption : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            GENERAL,
            GRIND,
            HANDLER,
            MEASURE,
            LASER,
            LEVEL,
        }

        private readonly ViewManager<EView> _view;

        public VwOption()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.GENERAL, new VwOption_General());
            _view.Register(EView.GRIND, new VwOption_Grind(0));
            _view.Register(EView.HANDLER, new VwOption_Handler());
            _view.Register(EView.MEASURE, new VwOption_Measure());
            _view.Register(EView.LASER, new VwOption_Laser());
            _view.Register(EView.LEVEL, new VwOption_Level());

            rdb_General.Tag = EView.GENERAL;
            rdb_Grind.Tag = EView.GRIND;
            rdb_Handler.Tag = EView.HANDLER;
            rdb_Measure.Tag = EView.MEASURE;
            rdb_Laser.Tag = EView.LASER;
            rdb_Level.Tag = EView.LEVEL;
        }

        public void Open()
        {
            rdb_General.Checked = true;
            _view.Show(EView.GENERAL);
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

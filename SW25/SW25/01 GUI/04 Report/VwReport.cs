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
    public partial class VwReport : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            ALARM,
            SPC,
        }

        private readonly ViewManager<EView> _view;

        public VwReport()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.ALARM, new VwManual_General());
            _view.Register(EView.SPC, new VwManual_General());

            rdb_Alarm.Tag = EView.ALARM;
            rdb_SPC.Tag = EView.SPC;
        }

        public void Open()
        {
            rdb_Alarm.Checked = true;
            _view.Show(EView.ALARM);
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

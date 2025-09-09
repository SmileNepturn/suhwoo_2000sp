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
using SwTools.Laser;

namespace SW25.GUI
{
    public partial class VwMain_GrdLsr : UserControl, IViewControl
    {
        private List<string> _keys = new List<string>();
        private List<string> _selectKey = new List<string>();

        private FormsPlot[] _plots;

        public VwMain_GrdLsr()
        {
            InitializeComponent();

            _plots = new FormsPlot[] { plot_1, plot_2, plot_3};
            foreach (var plot in _plots)
            {
                plot.Plot.Legend(location: Alignment.UpperRight);
                plot.Plot.XLabel("Count");
                plot.Plot.YLabel("Thickness (mm)");
            }
        }

        public void Open()
        {
            Set();
            OnTick();
        }

        public void Close()
        {
            
        }

        public void Release()
        {

        }

        public void OnTick()
        {
            btn_Lsr.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;
            label1.BackColor = Globals.COLOR_GL[Io.Get(EIo.Y_GRIND_LASER1_STORAGE)];
            if (!_keys.SequenceEqual(Data.Grind[0].MeaKey))
            {
                _ListUpdate();
            }
        }

        public void Get()
        {

        }

        public void Set()
        {
            
        }

        private void _ListUpdate()
        {
            pnl_Key.Controls.Clear();
            _keys.Clear();
            foreach(string key in Data.Grind[0].MeaKey)
            {
                _keys.Add(key);

                CheckBox ckb = new CheckBox();
                ckb.Name = "ckb_" + key;
                ckb.AutoSize = false;
                ckb.Appearance = Appearance.Button;
                ckb.Size = new Size(330, 50);
                ckb.Margin = new Padding(5, 5, 0, 5);
                ckb.FlatStyle = FlatStyle.Flat;
                ckb.BackColor = Color.LightGray;
                ckb.FlatAppearance.BorderColor = Color.Black;
                ckb.FlatAppearance.BorderSize = 1;
                ckb.FlatAppearance.CheckedBackColor = Color.Lime;
                ckb.Font = pnl_Key.Font;
                ckb.Text = key;
                ckb.Checked = false;
                ckb.CheckedChanged += Ckb_CheckedChanged;

                pnl_Key.Controls.Add(ckb);
            }
        }

        private void _DrawChart()
        {
            if (_selectKey.Count <= 0) { return; }

            foreach(var plot in _plots)
            {
                plot.Plot.Clear();
            }

            foreach (string key in _selectKey)
            {
                for (int j = 0; j < Globals.LASER_HEAD_COUNT; j++)
                {
                    THeadData data = Data.Grind[0].LsrData[key][j];
                    int dataCnt = data.UiStrip.Count;
                    _plots[j].Plot.AddSignal(data.UiStrip.ToArray(), label: key);
                }
            }

            plot_1.Refresh();
            plot_2.Refresh();
            plot_3.Refresh();
        }

        private void Ckb_CheckedChanged(object sender, EventArgs e)
        {
            CheckBox ckb = sender as CheckBox;
            string key = ckb.Text;
            if (!ckb.Checked) 
            {
                if (_selectKey.Contains(key))
                {
                    _selectKey.Remove(key);
                }
            }
            else
            {
                if (!_selectKey.Contains(key))
                {
                    _selectKey.Add(key);
                }
            }
            _DrawChart();
        }

        private void btn_Lsr_Click(object sender, EventArgs e)
        {
            if (Data.Grind[0].Recipe == null || Data.Grind[0].Recipe.Name == "")
            {
                MessageManager.ShowNotice(EMessageType.ERROR, "ERROR:No recipe is loaded.");
                return;
            }

            SeqManager.Manual(ESequence.GRIND1, EManual.GRD_MEASURE_LASER);
        }
    }
}

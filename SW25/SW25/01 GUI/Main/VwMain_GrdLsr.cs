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
using SwUtil;

namespace SW25.GUI
{
    public partial class VwMain_GrdLsr : UserControl, IViewControl
    {
        private List<string> _keys = new List<string>();
        private List<string> _selectKey = new List<string>();

        private FormsPlot[] _plots;

        private DataGrind _data;

        public VwMain_GrdLsr()
        {
            InitializeComponent();

            _data = Data.Grind[0];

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
            if (!_keys.SequenceEqual(_data.MeaKey))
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
                if (!_data.LsrRaw.ContainsKey(key)) continue;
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
                ckb.FlatAppearance.CheckedBackColor = Color.LightGreen;
                ckb.Font = pnl_Key.Font;
                ckb.Text = key;
                ckb.Checked = false;
                ckb.CheckedChanged += Ckb_CheckedChanged;

                pnl_Key.Controls.Add(ckb);
            }
        }

        private void _DrawChart()
        {
            foreach(var plot in _plots)
            {
                plot.Plot.Clear();
            }

            if (_selectKey.Count <= 0) 
            {
                plot_1.Refresh();
                plot_2.Refresh();
                plot_3.Refresh();
                return; 
            }

            for (int j = 0; j < Globals.LASER_HEAD_COUNT; j++)
            {
                if (!Data.Grind[0].Recipe.LaserHead[j])
                {
                    _plots[j].Enabled = false;
                    continue;
                }

                foreach (string key in _selectKey)
                {
                    THeadData data = _data.LsrRaw[key][j];
                    int dataCnt = data.UiStrip.Count;
                    double[] xs = Enumerable.Range(0, dataCnt).Select(i => (double)i).ToArray();

                    var sp = new ScottPlot.Plottable.ScatterPlot(xs, data.UiStrip.ToArray());
                    sp.OnNaN = ScottPlot.Plottable.ScatterPlot.NanBehavior.Gap;
                    sp.MarkerSize = 2;
                    sp.Label = key;

                    _plots[j].Plot.Add(sp);

                    if (_selectKey.Count == 1)
                    {
                        double val = data.UiStrip.Max();
                        var maxLine = _plots[j].Plot.AddHorizontalLine(val);
                        maxLine.LineWidth = 2;
                        maxLine.Color = Color.Blue;
                        maxLine.PositionLabel = true;
                        maxLine.PositionLabelBackground = maxLine.Color;

                        val = data.UiStrip.Min();
                        var minLine = _plots[j].Plot.AddHorizontalLine(val);
                        minLine.LineWidth = 2;
                        minLine.Color = Color.Red;
                        minLine.PositionLabel = true;
                        minLine.PositionLabelBackground = maxLine.Color;
                    }
                }

                _plots[j].Refresh();
            }
        }

        private void _SetResult()
        {
            if (_selectKey.Count <= 0) return;

            string key = _selectKey.Last();

            if (_data.LsrResultArray.ContainsKey(key))
            {
                for (int i = 0; i < 3; i++)
                {
                    var result = _data.LsrResultArray[key][i];
                    pnl_Result.Controls[$"lbl_H{i + 1}Min"].Text = result.Min.ToString();
                    pnl_Result.Controls[$"lbl_H{i + 1}Max"].Text = result.Max.ToString();
                    pnl_Result.Controls[$"lbl_H{i + 1}Avg"].Text = result.Avg.ToString();
                    double ttv = SwMath.Sub(result.Max, result.Min);
                    pnl_Result.Controls[$"lbl_H{i + 1}TTV"].Text = ttv.ToString();
                }
            }             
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
            _SetResult();
        }

        private void btn_Lsr_Click(object sender, EventArgs e)
        {
            if (_data.Recipe == null || _data.Recipe.Name == "")
            {
                MessageManager.ShowNotice(EMessageType.ERROR, "ERROR:No recipe is loaded.");
                return;
            }

            foreach (var ckb in pnl_Key.Controls)
            {
                (ckb as CheckBox).Checked = false;
            }

            SeqManager.Manual(ESequence.STAGE1, EManual.GRD_MEASURE_LASER);
        }
    }
}

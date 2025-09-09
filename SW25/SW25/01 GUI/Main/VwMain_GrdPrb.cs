using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot;
using SW25.Files;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwMain_GrdPrb : UserControl, IViewControl
    {
        private List<string> _keys = new List<string>();
        private string _selectKey;
        private SortedDictionary<double, List<MeaPoint>> _list = new SortedDictionary<double, List<MeaPoint>>();
        private Stopwatch _timer = new Stopwatch();
        private double _width;
        private double _height;

        public VwMain_GrdPrb()
        {
            InitializeComponent();
        }

        public void Open()
        {
            _width = Data.Grind[0].Recipe.Width;
            _height = Data.Grind[0].Recipe.Height;
            _timer.Restart();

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
            btn_Mea.Enabled = Data.IsRunAllow && Data.State == EState.IDLE;

            if (!_keys.SequenceEqual(Data.Grind[0].MeaKey))
            {
                _ListUpdate();
            }

            if (_timer.ElapsedMilliseconds > 2000)
            {
                foreach (var item in _list)
                {
                    foreach (var list in item.Value)
                    {
                        if (Data.Grind[0].PrbData[_selectKey].Thickness.ContainsKey(list.ID))
                            list.Value = Data.Grind[0].PrbData[_selectKey].Thickness[list.ID];
                    }
                }

                pnl_Point.Set(_width, _height, _list);
                _timer.Restart();
            }
        }

        public void Get()
        {

        }

        public void Set()
        {
            if (Data.Grind[0].Recipe == null || Data.Grind[0].Recipe.Name == "") return;            
        }

        private void _ListUpdate()
        {
            pnl_Key.Controls.Clear();
            _keys.Clear();
            foreach (string key in Data.Grind[0].MeaKey)
            {
                _keys.Add(key);

                if (!Data.Grind[0].PrbData.ContainsKey(key)) continue;

                RadioButton rdb = new RadioButton();
                rdb.Name = "rdb_" + key;
                rdb.AutoSize = false;
                rdb.Appearance = Appearance.Button;
                rdb.Size = new Size(pnl_Key.Width - 30, 50);
                rdb.Margin = new Padding(5, 5, 0, 5);
                rdb.FlatStyle = FlatStyle.Flat;
                rdb.BackColor = Color.LightGray;
                rdb.FlatAppearance.BorderColor = Color.Black;
                rdb.FlatAppearance.BorderSize = 1;
                rdb.FlatAppearance.CheckedBackColor = Color.Lime;
                rdb.Font = pnl_Key.Font;
                rdb.Text = key;
                rdb.Checked = false;
                rdb.Click += Rdb_Click; ;

                pnl_Key.Controls.Add(rdb);
            }
        }

        private void Rdb_Click(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;

            if (rdb.Checked)
            {
                _selectKey = rdb.Text;
                _list = new SortedDictionary<double, List<MeaPoint>>();
                if (_selectKey == "AFTER")
                {
                    foreach(var item in Data.Grind[0].Recipe.AfPoints)
                    {
                        _list.Add(item.Key, new List<MeaPoint>(item.Value));
                    }
                }
                else
                {
                    foreach (var item in Data.Grind[0].Recipe.BfPoints)
                    {
                        _list.Add(item.Key, new List<MeaPoint>(item.Value));
                    }
                }
                pnl_Point.Set(_width, _height, _list);
            }
        }

        private void btn_Mea_Click(object sender, EventArgs e)
        {
            if (Data.Grind[0].Recipe == null || Data.Grind[0].Recipe.Name == "")
            {
                MessageManager.ShowNotice(EMessageType.ERROR, "ERROR:No recipe is loaded.");
                return;
            }

            SeqManager.Manual(ESequence.GRIND1, EManual.GRD_MEASURE_PROBE);
        }
    }
}

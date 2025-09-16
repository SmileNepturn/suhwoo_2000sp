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
using SwComponent;
using SwUtil;

namespace SW25.MessageUI.Wait
{
    public partial class VwMsgWait_Probe : UserControl, ICloseRequestable, IViewControl
    {
        public event EventHandler CloseRequested;
        private List<string> _keys = new List<string>();
        private string _selectKey;
        private SortedDictionary<double, List<MeaPoint>> _list = new SortedDictionary<double, List<MeaPoint>>();
        private Stopwatch _timer = new Stopwatch();
        private double _width;
        private double _height;

        private DataGrind _data;

        public VwMsgWait_Probe() : base()
        {
            InitializeComponent();

            _data = Data.Grind[0];
        }

        public void Open()
        {
            _width = _data.Recipe.Width;
            _height = _data.Recipe.Height;
            _timer.Restart();

            Set();
            OnTick();
        }

        public void Close()
        {
            _timer.Stop();
        }

        public void Release()
        {
            pnl_Point.Dispose();
        }

        public void OnTick()
        {
            if (!_keys.SequenceEqual(_data.MeaKey))
            {
                _ListUpdate();
            }

            if (_timer.ElapsedMilliseconds > 2000)
            {
                if (_selectKey != null)
                {
                    foreach (var item in _list)
                    {
                        foreach (var list in item.Value)
                        {
                            if (_data.PrbRaw[_selectKey].Thickness.ContainsKey(list.ID))
                                list.Value = _data.PrbRaw[_selectKey].Thickness[list.ID];
                        }
                    }

                    pnl_Point.Set(_width, _height, _list);

                    if (_data.PrbRaw.ContainsKey(_selectKey))
                    {
                        lbl_Min.Text = _data.PrbResult[_selectKey].Min.ToString();
                        lbl_Max.Text = _data.PrbResult[_selectKey].Max.ToString();
                        lbl_Avg.Text = _data.PrbResult[_selectKey].Avg.ToString();
                        lbl_Ttv.Text = SwMath.Sub(_data.PrbResult[_selectKey].Max, _data.PrbResult[_selectKey].Min).ToString();
                    }
                }
                _timer.Restart();
            }
        }

        public void Get()
        {

        }

        public void Set()
        {
            if (_data.Recipe.ExistImage())
            {
                pnl_Point.SetBackgroundImageFromFile(_data.Recipe.GetImagePath());
            }
        }

        private void _ListUpdate()
        {
            pnl_Key.Controls.Clear();
            _keys.Clear();
            foreach (string key in _data.MeaKey)
            {
                _keys.Add(key);

                if (!_data.PrbRaw.ContainsKey(key)) continue;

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
                rdb.FlatAppearance.CheckedBackColor = Color.LightGreen;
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
                    foreach (var item in _data.Recipe.AfPoints)
                    {
                        _list.Add(item.Key, new List<MeaPoint>(item.Value));
                    }
                }
                else
                {
                    foreach (var item in _data.Recipe.BfPoints)
                    {
                        _list.Add(item.Key, new List<MeaPoint>(item.Value));
                    }
                }
                pnl_Point.Set(_width, _height, _list);
            }
        }
    }
}

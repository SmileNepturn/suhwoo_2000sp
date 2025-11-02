using ScottPlot;
using SwComponent;
using SwTools.Laser;
using SwUtil;
using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwMain_GrdLsr : UserControl, IViewControl
    {
        private List<string> _keys = new List<string>();
        private List<string> _selectKey = new List<string>();

        private FormsPlot[] _plots;
        private static readonly Color[] _colorPool = new Color[]
        {
            Color.RoyalBlue,
            Color.OrangeRed,
            Color.SeaGreen,
            Color.MediumVioletRed,
            Color.DarkTurquoise,
            Color.SaddleBrown,
            Color.MediumSlateBlue,
            Color.DarkOrange,
            Color.DeepPink,
            Color.OliveDrab,
        };
        private Color GetColorByIndex(int i) => _colorPool[i % _colorPool.Length];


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
            _selectKey = new List<string>() ;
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
            // 1) 초기화
            foreach (var plot in _plots)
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

            // 2) 헤드별 그리기
            for (int j = 0; j < Globals.LASER_HEAD_COUNT; j++)
            {
                var plot = _plots[j];

                // 사용 안 하는 헤드는 끄고 다음
                if (!Data.Grind[0].Recipe.LaserHead[j])
                {
                    plot.Enabled = false;
                    continue;
                }

                // 혹시 이전에 껐던 헤드면 다시 켜주기
                plot.Enabled = true;

                bool drewAny = false;
                int colorIdx = 0;

                foreach (string key in _selectKey)
                {
                    if (!_data.LsrRaw.ContainsKey(key))
                        continue;

                    THeadData data = _data.LsrRaw[key][j];
                    var uiDatas = data.UiStrip;
                    if (uiDatas == null)
                        continue;

                    int n = uiDatas.Count;
                    if (n == 0)
                        continue;

                    double[] ys = uiDatas.Select(v => v).ToArray(); // 원본 복사
                    double[] xs = Enumerable.Range(0, n).Select(i => (double)i).ToArray();

                    // ScottPlot 4.x는 AddScatter에서 NaN 검사를 먼저 해서 예외가 날 수 있음
                    // => ScatterPlot을 직접 만들고 OnNaN을 먼저 설정한 다음 Plot에 Add
                    var sp = new ScottPlot.Plottable.ScatterPlot(xs, ys)
                    {
                        OnNaN = ScottPlot.Plottable.ScatterPlot.NanBehavior.Gap, // NaN 구간은 끊김 처리
                        MarkerSize = 2,
                        Label = key,
                        Color = GetColorByIndex(colorIdx++)
                    };

                    plot.Plot.Add(sp);
                    drewAny = true;
                }

                // 3) 단일 Key 선택 시 Min/Max 라인 (NaN 제외해서 계산)
                if (drewAny && _selectKey.Count == 1)
                {
                    string key = _selectKey[0];
                    var data = _data.LsrRaw[key][j];
                    var uiDatas = data.UiStrip;
                    if (uiDatas != null)
                    {
                        var valid = uiDatas.Where(v => !double.IsNaN(v)).ToArray();

                        if (valid.Length > 0)
                        {
                            double maxVal = valid.Max();
                            var maxLine = plot.Plot.AddHorizontalLine(maxVal);
                            maxLine.LineWidth = 2;
                            maxLine.Color = Color.Blue;
                            maxLine.PositionLabel = true;
                            maxLine.PositionLabelBackground = maxLine.Color;

                            double minVal = valid.Min();
                            var minLine = plot.Plot.AddHorizontalLine(minVal);
                            minLine.LineWidth = 2;
                            minLine.Color = Color.Red;
                            minLine.PositionLabel = true;
                            // (버그 수정) min 라인 배경은 자신의 색으로
                            minLine.PositionLabelBackground = minLine.Color;
                        }
                    }
                }

                // 4) 축/범례 및 새로고침
                if (drewAny)
                {
                    // 데이터 양 많으면 마커를 줄이거나 라인만 표시하는게 성능에 유리
                    // plot.Plot.RenderLowQualityWhileDragging = true; // 필요 시

                    if (_selectKey.Count > 1)
                        plot.Plot.Legend(true);

                    plot.Plot.AxisAuto();
                }

                plot.Refresh();
            }
        }

        private void _SetResult()
        {
            if (_selectKey.Count <= 0) return;

            string key = _selectKey.Last();
            for (int i = 0; i < Globals.LASER_HEAD_COUNT; i++)
            {
                TCalcResult result = new TCalcResult();
                if (key != null && key != "" && Data.Grind[0].LsrRaw.ContainsKey(key))
                { result = Data.Grind[0].LsrRaw[key][i].Results[1]; }

                pnl_Result.Controls[$"lbl_H{i + 1}Min"].Text = result.Min.ToString();
                pnl_Result.Controls[$"lbl_H{i + 1}Max"].Text = result.Max.ToString();
                pnl_Result.Controls[$"lbl_H{i + 1}TTV"].Text = SwMath.Sub(result.Max, result.Min).ToString();
                pnl_Result.Controls[$"lbl_H{i + 1}PrbMin"].Text = result.MinPrb.ToString();
                pnl_Result.Controls[$"lbl_H{i + 1}PrbMax"].Text = result.MaxPrb.ToString();
                pnl_Result.Controls[$"lbl_H{i + 1}PrbTTV"].Text = SwMath.Sub(result.MaxPrb, result.MinPrb).ToString();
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

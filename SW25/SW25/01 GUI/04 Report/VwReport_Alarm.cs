using SwComponent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO.Ports;
using SwUtil;
using SwData;
using ScottPlot;

namespace SW25.GUI
{ 
    public partial class VwReport_Alarm : UserControl, IViewControl
    {
        public VwReport_Alarm()
        {
            InitializeComponent();

            // 오늘 날짜로 초기화
            dt_Start.Value = DateTime.Today;
            dt_End.Value = DateTime.Today;

            plt_Count.Configuration.RightClickDragZoom = false;
            plt_Count.Configuration.LeftClickDragPan = false;
            plt_Count.Configuration.MiddleClickAutoAxis = false;
            plt_Count.Configuration.ScrollWheelZoom = false;
            plt_Count.Configuration.EnablePlotObjectEditor = false;
            plt_Count.Configuration.LockHorizontalAxis = true;
            plt_Count.Configuration.LockVerticalAxis = true;
            plt_Count.ContextMenuStrip = null;
            plt_Count.Plot.Legend(location: Alignment.UpperRight);
            plt_Count.Plot.XLabel("Count");
            plt_Count.Plot.YLabel("Code");
            plt_Count.Plot.Title("Number of Errors Occurred");
            plt_Count.Refresh();
        }

        public void Open()
        {
            Set();
            dt_Start.MaxDate = DateTime.Today;
            dt_End.MaxDate = DateTime.Today;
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

        private void _DrawChart(Dictionary<string, int> list)
        {
            var values = list.Values.Select(v => (double)v).ToArray();
            var labels = list.Keys.ToArray();
            var positions = Enumerable.Range(0, values.Length).Select(i => (double)i).ToArray();

            plt_Count.Plot.Clear();

            // 수평 바차트 그리기
            var bar = plt_Count.Plot.AddBar(values, null); // X 값만 넣음
            bar.Orientation = ScottPlot.Orientation.Horizontal;
            bar.ShowValuesAboveBars = true;
            //bar.FillColor = System.Drawing.Color.SteelBlue;

            // Y축을 라벨로 설정
            plt_Count.Plot.SetAxisLimits(yMin: -1, yMax: values.Length);
            plt_Count.Plot.YTicks(positions, labels);

            plt_Count.Refresh();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            DataTable table = Error.ErrDB.GetTableDate(dt_Start.Value, dt_End.Value);

            dgv_View.DataSource = null;
            dgv_View.DataSource = table;

            dgv_View.Columns["Code"].HeaderText = "Code";
            dgv_View.Columns["Message"].HeaderText = "Message";
            dgv_View.Columns["Time"].HeaderText = "Time";
            dgv_View.Columns["Time"].AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            dgv_View.Columns["Message"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgv_View.ReadOnly = true;
            dgv_View.AllowUserToAddRows = false;
            dgv_View.AllowUserToDeleteRows = false;

            _DrawChart(Error.ErrDB.CalcCodeCountList(table));
        }
    }
}

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwVision_Result : UserControl, IViewControl
    {
        public enum TestResult
        {
            Unknown,
            Pass,
            Fail
        }

        private struct DieResult
        {
            public int Row;
            public int Col;
            public TestResult Result;
            public string ErrorMessage;
            public DateTime TestTime;

            public DieResult(int row, int col, TestResult result, string errorMessage = "")
            {
                Row = row;
                Col = col;
                Result = result;
                ErrorMessage = errorMessage;
                TestTime = DateTime.Now;
            }
        }

        private struct ResultSummary
        {
            public int TotalDies;
            public int PassCount;
            public int FailCount;
            public double YieldRate;

            public void CalculateYield()
            {
                if (TotalDies > 0)
                {
                    YieldRate = (double)PassCount / TotalDies * 100.0;
                }
                else
                {
                    YieldRate = 0.0;
                }
            }
        }

        private List<DieResult> _testResults;
        private ResultSummary _summary;
        private VwVision_DieMap _dieMapReference;

        public VwVision_Result()
        {
            InitializeComponent();
            InitializeResultSystem();
            InitializeEventHandlers();
        }

        private void InitializeResultSystem()
        {
            _testResults = new List<DieResult>();
            _summary = new ResultSummary();

            GenerateSampleResults();
            UpdateResultDisplay();
        }

        private void InitializeEventHandlers()
        {
            btn_LoadResult.Click += Btn_LoadResults_Click;
            btn_ClearResult.Click += Btn_ClearResults_Click;
            btn_ExportResult.Click += Btn_ExportResults_Click;
            btn_RefreshDisplay.Click += Btn_RefreshDisplay_Click;

            if (listView_Results != null)
            {
                listView_Results.SelectedIndexChanged += ListView_Results_SelectedIndexChanged;
            }
        }

        private void GenerateSampleResults()
        {
            _testResults.Clear();
            Random rand = new Random();

            for (int row = 0; row < 10; row++)
            {
                for (int col = 0; col < 15; col++)
                {
                    TestResult result = rand.Next(100) < 85 ? TestResult.Pass : TestResult.Fail;
                    string errorMsg = result == TestResult.Fail ? "Vision inspection failed" : "";

                    DieResult dieResult = new DieResult(row, col, result, errorMsg);
                    _testResults.Add(dieResult);
                }
            }

            CalculateSummary();
        }

        private void CalculateSummary()
        {
            _summary.TotalDies = _testResults.Count;
            _summary.PassCount = _testResults.Count(r => r.Result == TestResult.Pass);
            _summary.FailCount = _testResults.Count(r => r.Result == TestResult.Fail);
            _summary.CalculateYield();
        }

        private void UpdateResultDisplay()
        {
            txt_TotalCount.Text = _summary.TotalDies.ToString();
            txt_OKCount.Text = _summary.PassCount.ToString();
            txt_NGCount.Text = _summary.FailCount.ToString();
            txt_Yield.Text = _summary.YieldRate.ToString("F2") + "%";

            UpdateResultListView();
            UpdateDieMapColors();
        }

        private void UpdateResultListView()
        {
            if (listView_Results == null) return;

            listView_Results.Items.Clear();
            listView_Results.Columns.Clear();

            // Add columns
            listView_Results.Columns.Add("Position", 80);
            listView_Results.Columns.Add("Result", 60);
            listView_Results.Columns.Add("Error", 150);
            listView_Results.Columns.Add("Time", 120);

            foreach (var result in _testResults)
            {
                ListViewItem item = new ListViewItem();
                item.Text = $"[{result.Row},{result.Col}]";
                item.SubItems.Add(result.Result.ToString());
                item.SubItems.Add(result.ErrorMessage);
                item.SubItems.Add(result.TestTime.ToString("HH:mm:ss"));

                if (result.Result == TestResult.Pass)
                {
                    item.BackColor = Color.LightGreen;
                }
                else if (result.Result == TestResult.Fail)
                {
                    item.BackColor = Color.LightCoral;
                }

                listView_Results.Items.Add(item);
            }
        }

        private void UpdateDieMapColors()
        {
            if (_dieMapReference != null)
            {
                foreach (var result in _testResults)
                {
                    VwVision_DieMap.DieStatus status = VwVision_DieMap.DieStatus.Unknown;

                    switch (result.Result)
                    {
                        case TestResult.Pass:
                            status = VwVision_DieMap.DieStatus.Good;
                            break;
                        case TestResult.Fail:
                            status = VwVision_DieMap.DieStatus.Bad;
                            break;
                    }

                    _dieMapReference.SetDieStatus(result.Row, result.Col, status);
                }
            }
        }

        private void Btn_LoadResults_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Load Test Results";
            openFileDialog.Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    LoadResultsFromFile(openFileDialog.FileName);
                    MessageBox.Show("Test results loaded successfully!", "Load Complete",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error loading results: {ex.Message}", "Load Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Btn_ClearResults_Click(object sender, EventArgs e)
        {
            _testResults.Clear();
            _summary = new ResultSummary();
            UpdateResultDisplay();

            MessageBox.Show("All results cleared!", "Clear Complete",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void Btn_ExportResults_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Export Test Results";
            saveFileDialog.Filter = "CSV Files (*.csv)|*.csv|Text Files (*.txt)|*.txt";
            saveFileDialog.DefaultExt = "csv";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    ExportResultsToFile(saveFileDialog.FileName);
                    MessageBox.Show("Test results exported successfully!", "Export Complete",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error exporting results: {ex.Message}", "Export Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void Btn_RefreshDisplay_Click(object sender, EventArgs e)
        {
            CalculateSummary();
            UpdateResultDisplay();
        }

        private void ListView_Results_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listView_Results.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = listView_Results.SelectedItems[0];
                string position = selectedItem.Text;
                string result = selectedItem.SubItems[1].Text;

                txt_SelectedDiePos.Text = position;
                txt_SelectedDieResult.Text = result;

                if (result == "Pass")
                {
                    txt_SelectedDieResult.BackColor = Color.LightGreen;
                }
                else if (result == "Fail")
                {
                    txt_SelectedDieResult.BackColor = Color.LightCoral;
                }
                else
                {
                    txt_SelectedDieResult.BackColor = Color.LightGray;
                }
            }
        }

        private void UpdateSelectedDieInfo(int row, int col, TestResult result)
        {
            txt_SelectedDiePos.Text = $"[{row},{col}]";
            txt_SelectedDieResult.Text = result.ToString();

            if (result == TestResult.Pass)
            {
                txt_SelectedDieResult.BackColor = Color.LightGreen;
            }
            else if (result == TestResult.Fail)
            {
                txt_SelectedDieResult.BackColor = Color.LightCoral;
            }
            else
            {
                txt_SelectedDieResult.BackColor = Color.LightGray;
            }
        }

        private void LoadResultsFromFile(string fileName)
        {
            string[] lines = System.IO.File.ReadAllLines(fileName);
            _testResults.Clear();

            for (int i = 1; i < lines.Length; i++) // Skip header
            {
                string[] parts = lines[i].Split(',');
                if (parts.Length >= 4)
                {
                    int row = int.Parse(parts[0]);
                    int col = int.Parse(parts[1]);
                    TestResult result = (TestResult)Enum.Parse(typeof(TestResult), parts[2]);
                    string errorMsg = parts[3];

                    DieResult dieResult = new DieResult(row, col, result, errorMsg);
                    _testResults.Add(dieResult);
                }
            }

            CalculateSummary();
            UpdateResultDisplay();
        }

        private void ExportResultsToFile(string fileName)
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(fileName))
            {
                writer.WriteLine("Row,Col,Result,ErrorMessage,TestTime");

                foreach (var result in _testResults)
                {
                    writer.WriteLine($"{result.Row},{result.Col},{result.Result},{result.ErrorMessage},{result.TestTime:yyyy-MM-dd HH:mm:ss}");
                }
            }
        }

        public void SetDieMapReference(VwVision_DieMap dieMap)
        {
            _dieMapReference = dieMap;
        }

        public void AddTestResult(int row, int col, TestResult result, string errorMessage = "")
        {
            DieResult newResult = new DieResult(row, col, result, errorMessage);

            var existingResult = _testResults.FirstOrDefault(r => r.Row == row && r.Col == col);
            if (existingResult.Row == row && existingResult.Col == col)
            {
                _testResults.Remove(existingResult);
            }

            _testResults.Add(newResult);
            CalculateSummary();
            UpdateResultDisplay();
        }

        public TestResult GetDieResult(int row, int col)
        {
            var result = _testResults.FirstOrDefault(r => r.Row == row && r.Col == col);
            return result.Result;
        }

        public void Open()
        {
            UpdateResultDisplay();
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
    }
}
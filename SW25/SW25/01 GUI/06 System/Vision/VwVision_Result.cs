using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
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

        // ==================== Phase 1: 디바이스 및 Die Map 관리 ====================
        // Die Map 파일 기본 경로
        private const string DIE_MAP_BASE_PATH = @"D:\Suhwoo\SG2000SP\DieMap\333.dmr";

        // Die Map 파일 경로
        private string _dieMapPath = "";

        // Die Map 렌더러 (Phase 2에서 구현)
        private DieMapRenderer _dieMapRenderer;

        // Die별 측정 결과 (%) - 키: "ModelIndex_GroupIndex_DieIndex"
        private Dictionary<string, double> _dieResultPercent = new Dictionary<string, double>();

        // ==================== 기존 멤버 변수 ====================
        private List<DieResult> _testResults;
        private ResultSummary _summary;
        private VwVision_DieMap _dieMapReference;

        public VwVision_Result()
        {
            InitializeComponent();
            InitializeResultSystem();
        }

        private void InitializeResultSystem()
        {
            _testResults = new List<DieResult>();
            _summary = new ResultSummary();

            // Die Map 초기화 (333.dmr 파일 자동 로드)
            InitializeDieMap();

            GenerateSampleResults();
            UpdateResultDisplay();
        }

        // ==================== Phase 1: 초기화 메서드 ====================
        /// <summary>
        /// Die Map 시스템을 초기화합니다. (333.dmr 파일 자동 로드)
        /// </summary>
        private void InitializeDieMap()
        {
            try
            {
                // Phase 2: DieMapRenderer 초기화
                if (_dieMapRenderer == null)
                {
                    _dieMapRenderer = new DieMapRenderer();
                }

                _dieMapPath = DIE_MAP_BASE_PATH;

                // DieMapRenderer를 통해 파일 로드
                if (_dieMapRenderer != null)
                {
                    bool loadSuccess = _dieMapRenderer.LoadDieMap(_dieMapPath);
                    if (loadSuccess)
                    {
                        System.Diagnostics.Debug.WriteLine($"[VwVision_Result] Die Map 로드 성공: {_dieMapPath}");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine($"[VwVision_Result] 경고: Die Map 파일을 로드할 수 없습니다. 경로: {_dieMapPath}");
                    }
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"[VwVision_Result] 오류: DieMapRenderer가 초기화되지 않았습니다.");
                }

                // Panel 갱신 (화면에 렌더링)
                panel_Result?.Invalidate();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[VwVision_Result] 오류: Die Map 파일 로드 실패 - {ex.Message}");
            }
        }


        /// <summary>
        /// Die별 측정 결과(%)를 저장합니다. (UI 자동 갱신 포함)
        /// </summary>
        /// <param name="dieKey">키 형식: "ModelIndex_GroupIndex_DieIndex"</param>
        /// <param name="resultPercent">측정 결과 (%)</param>
        public void SetDieResultPercent(string dieKey, double resultPercent)
        {
            _dieResultPercent[dieKey] = resultPercent;

            // DieMapRenderer에도 업데이트
            if (_dieMapRenderer != null)
            {
                _dieMapRenderer.UpdateDieResult(dieKey, resultPercent);
            }

            // Panel 갱신 (화면에 반영)
            panel_Result?.Invalidate();
        }

        /// <summary>
        /// Die별 측정 결과(%)를 가져옵니다.
        /// </summary>
        public double GetDieResultPercent(string dieKey)
        {
            return _dieResultPercent.ContainsKey(dieKey) ? _dieResultPercent[dieKey] : 0.0;
        }

        /// <summary>
        /// 모든 Die 결과를 초기화합니다.
        /// </summary>
        public void ClearAllDieResults()
        {
            _dieResultPercent.Clear();
        }

        // ==================== Phase 3: Panel Paint 이벤트 ====================
        /// <summary>
        /// Panel_Result의 Paint 이벤트 핸들러
        /// Die Map을 화면에 렌더링합니다.
        /// </summary>
        private void Panel_DieMap_Paint(object sender, System.Windows.Forms.PaintEventArgs e)
        {
            // DieMapRenderer가 아직 초기화되지 않으면 검은색만 표시
            if (_dieMapRenderer == null)
            {
                e.Graphics.FillRectangle(System.Drawing.Brushes.Black, e.ClipRectangle);
                return;
            }

            // DieMapRenderer로 렌더링
            _dieMapRenderer.PaintDieMap(e.Graphics, e.ClipRectangle);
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
using SwComponent;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Forms;
using System.IO;
using System.Linq;

namespace SW25.GUI
{
    public partial class VwReport_ErrorList : UserControl, IViewControl
    {
        private string _csvPath = Paths.ERR_CSV + "err.csv";

        public VwReport_ErrorList()
        {
            InitializeComponent();

            dgv_List.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgv_List.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            
            dgv_List.AllowUserToAddRows = false;
            dgv_List.CellDoubleClick += dgv_List_CellDoubleClick;

        }

        public void Open()
        {
            LoadCsv();

        }

        public void Close()
        {

        }

        public void Release()
        {

        }

        public void OnTick()
        {
            if (Data.Level == ELevel.MASTER)
                dgv_List.EditMode = DataGridViewEditMode.EditOnF2;
            else
                dgv_List.EditMode = DataGridViewEditMode.EditProgrammatically;
        }

        public void Get()
        {
        }

        public void Set()
        {
            System.Diagnostics.Debug.WriteLine($"[Set] Error.List.Count = {Error.List.Count}");
            dgv_List.Rows.Clear();
            foreach (var data in Error.List)
            {
                string note = data.Note?.Replace("\\n", Environment.NewLine);

                dgv_List.Rows.Add(data.Code, data.Name, data.Image, note);
            }
        }
        private void LoadCsv()
        {
            if (!File.Exists(_csvPath)) return;

            dgv_List.Rows.Clear();

            var lines = File.ReadAllLines(_csvPath, Encoding.UTF8).Skip(1); // 첫 줄 헤더 스킵

            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                var parts = line.Split(',');
                if (parts.Length < 4) continue;

                string code = parts[0];
                string name = parts[1];
                string image = parts[2];
                string note = parts[3].Replace("\\n", Environment.NewLine);

                dgv_List.Rows.Add(code, name, image, note);
            }
        }
        public void SaveChanges()
        {
            string path = Paths.ERR_CSV + "err.csv";

            try
            {
                StringBuilder sb = new StringBuilder();

                //헤더
                for (int j = 0; j < dgv_List.Columns.Count; j++)
                {
                    sb.Append(EscapeCsv(dgv_List.Columns[j].HeaderText));
                    if (j < dgv_List.Columns.Count - 1)
                        sb.Append(",");
                }
                sb.AppendLine();

                //데이터 행
                for (int i = 0; i < dgv_List.Rows.Count; i++)
                {
                    if (dgv_List.Rows[i].IsNewRow)
                        continue;

                    for (int j = 0; j < dgv_List.Columns.Count; j++)
                    {
                        object val = dgv_List.Rows[i].Cells[j].Value;
                        string strtext = val?.ToString() ?? "";

                        // CSV 포맷에 맞게 이스케이프 처리
                        sb.Append(EscapeCsv(strtext));

                        if (j < dgv_List.Columns.Count - 1)
                            sb.Append(",");
                    }

                    sb.AppendLine();
                }

                //폴더 확인 후 저장
                string dir = Path.GetDirectoryName(path);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                File.WriteAllText(path, sb.ToString(), Encoding.UTF8);

                //MessageBox.Show("저장 완료!");
            }
            catch (Exception ex)
            {
                //MessageBox.Show("CSV 저장 중 오류 발생:\n" + ex.Message);
            }
        }

        //특수문자 이스케이프 함수
        private static string EscapeCsv(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "";

            string s = input.Trim();

            // 줄바꿈을 \n으로 변환
            s = s.Replace("\r\n", "\\n")
                 .Replace("\r", "\\n")
                 .Replace("\n", "\\n");

            // 따옴표 전부 제거
            s = s.Replace("\"", "");

            return s;
        }

        private void dgv_List_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            // 유효한 셀인지 확인
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // 컬럼 이름이 "Image"인 경우에만 파일 선택창 띄우기
            if (dgv_List.Columns[e.ColumnIndex].HeaderText == "IMAGE" ||
                dgv_List.Columns[e.ColumnIndex].Name == "col_IMAGE")
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Title = "이미지 파일 선택";
                    ofd.Filter = "이미지 파일|*.png;*.jpg;*.jpeg;*.bmp;*.gif";

                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        // 파일 이름만 추출 (경로 제외)
                        string fileName = Path.GetFileNameWithoutExtension(ofd.FileName);

                        // 셀 값 변경
                        dgv_List.Rows[e.RowIndex].Cells[e.ColumnIndex].Value = fileName;
                    }
                }
            }
        }

    }
}



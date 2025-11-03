namespace SW25.GUI
{
    partial class VwVision_DieMap
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 구성 요소 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel_DieMap = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.lbl_GridSize = new SwComponent.ExLabel();
            this.txt_GridRows = new SwComponent.ExTextBox();
            this.txt_GridCols = new SwComponent.ExTextBox();
            this.lbl_Rows = new SwComponent.ExLabel();
            this.lbl_Cols = new SwComponent.ExLabel();
            this.lbl_BaseSize = new SwComponent.ExLabel();
            this.txt_BaseWidth = new SwComponent.ExTextBox();
            this.txt_BaseHeight = new SwComponent.ExTextBox();
            this.lbl_BaseWidth = new SwComponent.ExLabel();
            this.lbl_BaseHeight = new SwComponent.ExLabel();
            this.btn_GenerateGrid = new SwComponent.ExButton();
            this.btn_ClearGrid = new SwComponent.ExButton();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.lbl_DieSize = new SwComponent.ExLabel();
            this.txt_DieWidth = new SwComponent.ExTextBox();
            this.txt_DieHeight = new SwComponent.ExTextBox();
            this.lbl_DieWidth = new SwComponent.ExLabel();
            this.lbl_DieHeight = new SwComponent.ExLabel();
            this.btn_SaveMap = new SwComponent.ExButton();
            this.btn_LoadMap = new SwComponent.ExButton();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lbl_TotalDies = new SwComponent.ExLabel();
            this.lbl_SelectedDie = new SwComponent.ExLabel();
            this.txt_TotalDies = new SwComponent.ExTextBox();
            this.txt_SelectedDie = new SwComponent.ExTextBox();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_DieMap
            // 
            this.panel_DieMap.BackColor = System.Drawing.Color.Black;
            this.panel_DieMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_DieMap.Location = new System.Drawing.Point(10, 10);
            this.panel_DieMap.Name = "panel_DieMap";
            this.panel_DieMap.Size = new System.Drawing.Size(991, 728);
            this.panel_DieMap.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.lbl_GridSize);
            this.groupBox1.Controls.Add(this.txt_GridRows);
            this.groupBox1.Controls.Add(this.txt_GridCols);
            this.groupBox1.Controls.Add(this.lbl_Rows);
            this.groupBox1.Controls.Add(this.lbl_Cols);
            this.groupBox1.Controls.Add(this.lbl_BaseSize);
            this.groupBox1.Controls.Add(this.txt_BaseWidth);
            this.groupBox1.Controls.Add(this.txt_BaseHeight);
            this.groupBox1.Controls.Add(this.lbl_BaseWidth);
            this.groupBox1.Controls.Add(this.lbl_BaseHeight);
            this.groupBox1.Controls.Add(this.btn_GenerateGrid);
            this.groupBox1.Controls.Add(this.btn_ClearGrid);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(1059, 10);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 300);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Grid Setup";
            // 
            // lbl_GridSize
            // 
            this.lbl_GridSize.BackColor = System.Drawing.Color.LightBlue;
            this.lbl_GridSize.BorderColor = System.Drawing.Color.Black;
            this.lbl_GridSize.BorderWidth = 1;
            this.lbl_GridSize.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_GridSize.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_GridSize.CornerRadius = 7;
            this.lbl_GridSize.DrawFill = true;
            this.lbl_GridSize.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_GridSize.ForeColor = System.Drawing.Color.Black;
            this.lbl_GridSize.Location = new System.Drawing.Point(20, 30);
            this.lbl_GridSize.Name = "lbl_GridSize";
            this.lbl_GridSize.Size = new System.Drawing.Size(460, 30);
            this.lbl_GridSize.TabIndex = 0;
            this.lbl_GridSize.Text = "Grid Size Configuration";
            this.lbl_GridSize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_GridRows
            // 
            this.txt_GridRows.BackColor = System.Drawing.Color.White;
            this.txt_GridRows.ExMax = 9999D;
            this.txt_GridRows.ExMin = 0D;
            this.txt_GridRows.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_GridRows.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_GridRows.ExWaterMark = null;
            this.txt_GridRows.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_GridRows.IsPadEditing = false;
            this.txt_GridRows.IsWaterMarkSuppressed = false;
            this.txt_GridRows.Location = new System.Drawing.Point(120, 80);
            this.txt_GridRows.Name = "txt_GridRows";
            this.txt_GridRows.Size = new System.Drawing.Size(100, 26);
            this.txt_GridRows.TabIndex = 1;
            this.txt_GridRows.Text = "10";
            this.txt_GridRows.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_GridCols
            // 
            this.txt_GridCols.BackColor = System.Drawing.Color.White;
            this.txt_GridCols.ExMax = 9999D;
            this.txt_GridCols.ExMin = 0D;
            this.txt_GridCols.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_GridCols.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_GridCols.ExWaterMark = null;
            this.txt_GridCols.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_GridCols.IsPadEditing = false;
            this.txt_GridCols.IsWaterMarkSuppressed = false;
            this.txt_GridCols.Location = new System.Drawing.Point(360, 80);
            this.txt_GridCols.Name = "txt_GridCols";
            this.txt_GridCols.Size = new System.Drawing.Size(100, 26);
            this.txt_GridCols.TabIndex = 2;
            this.txt_GridCols.Text = "10";
            this.txt_GridCols.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_Rows
            // 
            this.lbl_Rows.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Rows.BorderColor = System.Drawing.Color.Black;
            this.lbl_Rows.BorderWidth = 1;
            this.lbl_Rows.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Rows.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Rows.CornerRadius = 7;
            this.lbl_Rows.DrawFill = true;
            this.lbl_Rows.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Rows.ForeColor = System.Drawing.Color.Black;
            this.lbl_Rows.Location = new System.Drawing.Point(20, 80);
            this.lbl_Rows.Name = "lbl_Rows";
            this.lbl_Rows.Size = new System.Drawing.Size(80, 26);
            this.lbl_Rows.TabIndex = 3;
            this.lbl_Rows.Text = "Rows";
            this.lbl_Rows.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Cols
            // 
            this.lbl_Cols.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Cols.BorderColor = System.Drawing.Color.Black;
            this.lbl_Cols.BorderWidth = 1;
            this.lbl_Cols.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Cols.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Cols.CornerRadius = 7;
            this.lbl_Cols.DrawFill = true;
            this.lbl_Cols.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Cols.ForeColor = System.Drawing.Color.Black;
            this.lbl_Cols.Location = new System.Drawing.Point(260, 80);
            this.lbl_Cols.Name = "lbl_Cols";
            this.lbl_Cols.Size = new System.Drawing.Size(80, 26);
            this.lbl_Cols.TabIndex = 4;
            this.lbl_Cols.Text = "Columns";
            this.lbl_Cols.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_BaseSize
            // 
            this.lbl_BaseSize.BackColor = System.Drawing.Color.LightSteelBlue;
            this.lbl_BaseSize.BorderColor = System.Drawing.Color.Black;
            this.lbl_BaseSize.BorderWidth = 1;
            this.lbl_BaseSize.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_BaseSize.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_BaseSize.CornerRadius = 7;
            this.lbl_BaseSize.DrawFill = true;
            this.lbl_BaseSize.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_BaseSize.ForeColor = System.Drawing.Color.Black;
            this.lbl_BaseSize.Location = new System.Drawing.Point(20, 120);
            this.lbl_BaseSize.Name = "lbl_BaseSize";
            this.lbl_BaseSize.Size = new System.Drawing.Size(460, 30);
            this.lbl_BaseSize.TabIndex = 7;
            this.lbl_BaseSize.Text = "Base Size (mm)";
            this.lbl_BaseSize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_BaseWidth
            // 
            this.txt_BaseWidth.BackColor = System.Drawing.Color.White;
            this.txt_BaseWidth.ExMax = 9999D;
            this.txt_BaseWidth.ExMin = 0D;
            this.txt_BaseWidth.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_BaseWidth.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_BaseWidth.ExWaterMark = null;
            this.txt_BaseWidth.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_BaseWidth.IsPadEditing = false;
            this.txt_BaseWidth.IsWaterMarkSuppressed = false;
            this.txt_BaseWidth.Location = new System.Drawing.Point(120, 170);
            this.txt_BaseWidth.Name = "txt_BaseWidth";
            this.txt_BaseWidth.Size = new System.Drawing.Size(100, 26);
            this.txt_BaseWidth.TabIndex = 8;
            this.txt_BaseWidth.Text = "300";
            this.txt_BaseWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_BaseHeight
            // 
            this.txt_BaseHeight.BackColor = System.Drawing.Color.White;
            this.txt_BaseHeight.ExMax = 9999D;
            this.txt_BaseHeight.ExMin = 0D;
            this.txt_BaseHeight.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_BaseHeight.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_BaseHeight.ExWaterMark = null;
            this.txt_BaseHeight.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_BaseHeight.IsPadEditing = false;
            this.txt_BaseHeight.IsWaterMarkSuppressed = false;
            this.txt_BaseHeight.Location = new System.Drawing.Point(360, 170);
            this.txt_BaseHeight.Name = "txt_BaseHeight";
            this.txt_BaseHeight.Size = new System.Drawing.Size(100, 26);
            this.txt_BaseHeight.TabIndex = 9;
            this.txt_BaseHeight.Text = "300";
            this.txt_BaseHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_BaseWidth
            // 
            this.lbl_BaseWidth.BackColor = System.Drawing.Color.LightGray;
            this.lbl_BaseWidth.BorderColor = System.Drawing.Color.Black;
            this.lbl_BaseWidth.BorderWidth = 1;
            this.lbl_BaseWidth.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_BaseWidth.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_BaseWidth.CornerRadius = 7;
            this.lbl_BaseWidth.DrawFill = true;
            this.lbl_BaseWidth.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_BaseWidth.ForeColor = System.Drawing.Color.Black;
            this.lbl_BaseWidth.Location = new System.Drawing.Point(20, 170);
            this.lbl_BaseWidth.Name = "lbl_BaseWidth";
            this.lbl_BaseWidth.Size = new System.Drawing.Size(80, 26);
            this.lbl_BaseWidth.TabIndex = 10;
            this.lbl_BaseWidth.Text = "Width";
            this.lbl_BaseWidth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_BaseHeight
            // 
            this.lbl_BaseHeight.BackColor = System.Drawing.Color.LightGray;
            this.lbl_BaseHeight.BorderColor = System.Drawing.Color.Black;
            this.lbl_BaseHeight.BorderWidth = 1;
            this.lbl_BaseHeight.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_BaseHeight.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_BaseHeight.CornerRadius = 7;
            this.lbl_BaseHeight.DrawFill = true;
            this.lbl_BaseHeight.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_BaseHeight.ForeColor = System.Drawing.Color.Black;
            this.lbl_BaseHeight.Location = new System.Drawing.Point(260, 170);
            this.lbl_BaseHeight.Name = "lbl_BaseHeight";
            this.lbl_BaseHeight.Size = new System.Drawing.Size(80, 26);
            this.lbl_BaseHeight.TabIndex = 11;
            this.lbl_BaseHeight.Text = "Height";
            this.lbl_BaseHeight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_GenerateGrid
            // 
            this.btn_GenerateGrid.BackColor = System.Drawing.Color.White;
            this.btn_GenerateGrid.BorderColor = System.Drawing.Color.Black;
            this.btn_GenerateGrid.BorderWidth = 0;
            this.btn_GenerateGrid.CornerMode = SwComponent.CornerMode.Round;
            this.btn_GenerateGrid.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_GenerateGrid.CornerRadius = 5;
            this.btn_GenerateGrid.FlatAppearance.BorderSize = 0;
            this.btn_GenerateGrid.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_GenerateGrid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GenerateGrid.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_GenerateGrid.ForeColor = System.Drawing.Color.Black;
            this.btn_GenerateGrid.Location = new System.Drawing.Point(20, 240);
            this.btn_GenerateGrid.Name = "btn_GenerateGrid";
            this.btn_GenerateGrid.PressColor = System.Drawing.Color.DarkGray;
            this.btn_GenerateGrid.Size = new System.Drawing.Size(140, 40);
            this.btn_GenerateGrid.TabIndex = 5;
            this.btn_GenerateGrid.Text = "Generate Grid";
            this.btn_GenerateGrid.UseVisualStyleBackColor = false;
            // 
            // btn_ClearGrid
            // 
            this.btn_ClearGrid.BackColor = System.Drawing.Color.White;
            this.btn_ClearGrid.BorderColor = System.Drawing.Color.Black;
            this.btn_ClearGrid.BorderWidth = 0;
            this.btn_ClearGrid.CornerMode = SwComponent.CornerMode.Round;
            this.btn_ClearGrid.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_ClearGrid.CornerRadius = 5;
            this.btn_ClearGrid.FlatAppearance.BorderSize = 0;
            this.btn_ClearGrid.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_ClearGrid.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ClearGrid.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_ClearGrid.ForeColor = System.Drawing.Color.Black;
            this.btn_ClearGrid.Location = new System.Drawing.Point(180, 240);
            this.btn_ClearGrid.Name = "btn_ClearGrid";
            this.btn_ClearGrid.PressColor = System.Drawing.Color.DarkGray;
            this.btn_ClearGrid.Size = new System.Drawing.Size(140, 40);
            this.btn_ClearGrid.TabIndex = 6;
            this.btn_ClearGrid.Text = "Clear Grid";
            this.btn_ClearGrid.UseVisualStyleBackColor = false;
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.lbl_DieSize);
            this.groupBox2.Controls.Add(this.txt_DieWidth);
            this.groupBox2.Controls.Add(this.txt_DieHeight);
            this.groupBox2.Controls.Add(this.lbl_DieWidth);
            this.groupBox2.Controls.Add(this.lbl_DieHeight);
            this.groupBox2.Controls.Add(this.btn_SaveMap);
            this.groupBox2.Controls.Add(this.btn_LoadMap);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(1059, 320);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(500, 200);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Die Configuration";
            // 
            // lbl_DieSize
            // 
            this.lbl_DieSize.BackColor = System.Drawing.Color.LightYellow;
            this.lbl_DieSize.BorderColor = System.Drawing.Color.Black;
            this.lbl_DieSize.BorderWidth = 1;
            this.lbl_DieSize.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_DieSize.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_DieSize.CornerRadius = 7;
            this.lbl_DieSize.DrawFill = true;
            this.lbl_DieSize.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DieSize.ForeColor = System.Drawing.Color.Black;
            this.lbl_DieSize.Location = new System.Drawing.Point(20, 30);
            this.lbl_DieSize.Name = "lbl_DieSize";
            this.lbl_DieSize.Size = new System.Drawing.Size(460, 30);
            this.lbl_DieSize.TabIndex = 0;
            this.lbl_DieSize.Text = "Die Size (mm)";
            this.lbl_DieSize.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_DieWidth
            // 
            this.txt_DieWidth.BackColor = System.Drawing.Color.White;
            this.txt_DieWidth.ExMax = 9999D;
            this.txt_DieWidth.ExMin = 0D;
            this.txt_DieWidth.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_DieWidth.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_DieWidth.ExWaterMark = null;
            this.txt_DieWidth.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_DieWidth.IsPadEditing = false;
            this.txt_DieWidth.IsWaterMarkSuppressed = false;
            this.txt_DieWidth.Location = new System.Drawing.Point(120, 80);
            this.txt_DieWidth.Name = "txt_DieWidth";
            this.txt_DieWidth.Size = new System.Drawing.Size(100, 26);
            this.txt_DieWidth.TabIndex = 1;
            this.txt_DieWidth.Text = "1.0";
            this.txt_DieWidth.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_DieHeight
            // 
            this.txt_DieHeight.BackColor = System.Drawing.Color.White;
            this.txt_DieHeight.ExMax = 9999D;
            this.txt_DieHeight.ExMin = 0D;
            this.txt_DieHeight.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_DieHeight.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_DieHeight.ExWaterMark = null;
            this.txt_DieHeight.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_DieHeight.IsPadEditing = false;
            this.txt_DieHeight.IsWaterMarkSuppressed = false;
            this.txt_DieHeight.Location = new System.Drawing.Point(360, 80);
            this.txt_DieHeight.Name = "txt_DieHeight";
            this.txt_DieHeight.Size = new System.Drawing.Size(100, 26);
            this.txt_DieHeight.TabIndex = 2;
            this.txt_DieHeight.Text = "1.0";
            this.txt_DieHeight.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_DieWidth
            // 
            this.lbl_DieWidth.BackColor = System.Drawing.Color.LightGray;
            this.lbl_DieWidth.BorderColor = System.Drawing.Color.Black;
            this.lbl_DieWidth.BorderWidth = 1;
            this.lbl_DieWidth.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_DieWidth.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_DieWidth.CornerRadius = 7;
            this.lbl_DieWidth.DrawFill = true;
            this.lbl_DieWidth.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DieWidth.ForeColor = System.Drawing.Color.Black;
            this.lbl_DieWidth.Location = new System.Drawing.Point(20, 80);
            this.lbl_DieWidth.Name = "lbl_DieWidth";
            this.lbl_DieWidth.Size = new System.Drawing.Size(80, 26);
            this.lbl_DieWidth.TabIndex = 3;
            this.lbl_DieWidth.Text = "Width";
            this.lbl_DieWidth.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_DieHeight
            // 
            this.lbl_DieHeight.BackColor = System.Drawing.Color.LightGray;
            this.lbl_DieHeight.BorderColor = System.Drawing.Color.Black;
            this.lbl_DieHeight.BorderWidth = 1;
            this.lbl_DieHeight.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_DieHeight.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_DieHeight.CornerRadius = 7;
            this.lbl_DieHeight.DrawFill = true;
            this.lbl_DieHeight.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DieHeight.ForeColor = System.Drawing.Color.Black;
            this.lbl_DieHeight.Location = new System.Drawing.Point(260, 80);
            this.lbl_DieHeight.Name = "lbl_DieHeight";
            this.lbl_DieHeight.Size = new System.Drawing.Size(80, 26);
            this.lbl_DieHeight.TabIndex = 4;
            this.lbl_DieHeight.Text = "Height";
            this.lbl_DieHeight.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_SaveMap
            // 
            this.btn_SaveMap.BackColor = System.Drawing.Color.White;
            this.btn_SaveMap.BorderColor = System.Drawing.Color.Black;
            this.btn_SaveMap.BorderWidth = 0;
            this.btn_SaveMap.CornerMode = SwComponent.CornerMode.Round;
            this.btn_SaveMap.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_SaveMap.CornerRadius = 5;
            this.btn_SaveMap.FlatAppearance.BorderSize = 0;
            this.btn_SaveMap.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_SaveMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SaveMap.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SaveMap.ForeColor = System.Drawing.Color.Black;
            this.btn_SaveMap.Location = new System.Drawing.Point(20, 130);
            this.btn_SaveMap.Name = "btn_SaveMap";
            this.btn_SaveMap.PressColor = System.Drawing.Color.DarkGray;
            this.btn_SaveMap.Size = new System.Drawing.Size(140, 40);
            this.btn_SaveMap.TabIndex = 5;
            this.btn_SaveMap.Text = "Save Map";
            this.btn_SaveMap.UseVisualStyleBackColor = false;
            // 
            // btn_LoadMap
            // 
            this.btn_LoadMap.BackColor = System.Drawing.Color.White;
            this.btn_LoadMap.BorderColor = System.Drawing.Color.Black;
            this.btn_LoadMap.BorderWidth = 0;
            this.btn_LoadMap.CornerMode = SwComponent.CornerMode.Round;
            this.btn_LoadMap.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_LoadMap.CornerRadius = 5;
            this.btn_LoadMap.FlatAppearance.BorderSize = 0;
            this.btn_LoadMap.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_LoadMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoadMap.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_LoadMap.ForeColor = System.Drawing.Color.Black;
            this.btn_LoadMap.Location = new System.Drawing.Point(180, 130);
            this.btn_LoadMap.Name = "btn_LoadMap";
            this.btn_LoadMap.PressColor = System.Drawing.Color.DarkGray;
            this.btn_LoadMap.Size = new System.Drawing.Size(140, 40);
            this.btn_LoadMap.TabIndex = 6;
            this.btn_LoadMap.Text = "Load Map";
            this.btn_LoadMap.UseVisualStyleBackColor = false;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lbl_TotalDies);
            this.groupBox3.Controls.Add(this.lbl_SelectedDie);
            this.groupBox3.Controls.Add(this.txt_TotalDies);
            this.groupBox3.Controls.Add(this.txt_SelectedDie);
            this.groupBox3.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox3.Location = new System.Drawing.Point(1059, 530);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(500, 150);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Information";
            // 
            // lbl_TotalDies
            // 
            this.lbl_TotalDies.BackColor = System.Drawing.Color.LightGray;
            this.lbl_TotalDies.BorderColor = System.Drawing.Color.Black;
            this.lbl_TotalDies.BorderWidth = 1;
            this.lbl_TotalDies.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_TotalDies.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_TotalDies.CornerRadius = 7;
            this.lbl_TotalDies.DrawFill = true;
            this.lbl_TotalDies.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_TotalDies.ForeColor = System.Drawing.Color.Black;
            this.lbl_TotalDies.Location = new System.Drawing.Point(20, 40);
            this.lbl_TotalDies.Name = "lbl_TotalDies";
            this.lbl_TotalDies.Size = new System.Drawing.Size(120, 30);
            this.lbl_TotalDies.TabIndex = 0;
            this.lbl_TotalDies.Text = "Total Dies";
            this.lbl_TotalDies.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_SelectedDie
            // 
            this.lbl_SelectedDie.BackColor = System.Drawing.Color.LightGray;
            this.lbl_SelectedDie.BorderColor = System.Drawing.Color.Black;
            this.lbl_SelectedDie.BorderWidth = 1;
            this.lbl_SelectedDie.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_SelectedDie.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_SelectedDie.CornerRadius = 7;
            this.lbl_SelectedDie.DrawFill = true;
            this.lbl_SelectedDie.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_SelectedDie.ForeColor = System.Drawing.Color.Black;
            this.lbl_SelectedDie.Location = new System.Drawing.Point(20, 90);
            this.lbl_SelectedDie.Name = "lbl_SelectedDie";
            this.lbl_SelectedDie.Size = new System.Drawing.Size(120, 30);
            this.lbl_SelectedDie.TabIndex = 1;
            this.lbl_SelectedDie.Text = "Selected Die";
            this.lbl_SelectedDie.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_TotalDies
            // 
            this.txt_TotalDies.BackColor = System.Drawing.Color.White;
            this.txt_TotalDies.ExMax = 9999D;
            this.txt_TotalDies.ExMin = 0D;
            this.txt_TotalDies.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_TotalDies.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_TotalDies.ExWaterMark = null;
            this.txt_TotalDies.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_TotalDies.IsPadEditing = false;
            this.txt_TotalDies.IsWaterMarkSuppressed = false;
            this.txt_TotalDies.Location = new System.Drawing.Point(160, 42);
            this.txt_TotalDies.Name = "txt_TotalDies";
            this.txt_TotalDies.ReadOnly = true;
            this.txt_TotalDies.Size = new System.Drawing.Size(150, 26);
            this.txt_TotalDies.TabIndex = 2;
            this.txt_TotalDies.Text = "0";
            this.txt_TotalDies.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_SelectedDie
            // 
            this.txt_SelectedDie.BackColor = System.Drawing.Color.White;
            this.txt_SelectedDie.ExMax = 9999D;
            this.txt_SelectedDie.ExMin = 0D;
            this.txt_SelectedDie.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_SelectedDie.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_SelectedDie.ExWaterMark = null;
            this.txt_SelectedDie.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_SelectedDie.IsPadEditing = false;
            this.txt_SelectedDie.IsWaterMarkSuppressed = false;
            this.txt_SelectedDie.Location = new System.Drawing.Point(160, 92);
            this.txt_SelectedDie.Name = "txt_SelectedDie";
            this.txt_SelectedDie.ReadOnly = true;
            this.txt_SelectedDie.Size = new System.Drawing.Size(150, 26);
            this.txt_SelectedDie.TabIndex = 3;
            this.txt_SelectedDie.Text = "None";
            this.txt_SelectedDie.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // VwVision_DieMap
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel_DieMap);
            this.Name = "VwVision_DieMap";
            this.Size = new System.Drawing.Size(1570, 920);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_DieMap;
        private System.Windows.Forms.GroupBox groupBox1;
        private SwComponent.ExLabel lbl_GridSize;
        private SwComponent.ExTextBox txt_GridRows;
        private SwComponent.ExTextBox txt_GridCols;
        private SwComponent.ExLabel lbl_Rows;
        private SwComponent.ExLabel lbl_Cols;
        private SwComponent.ExButton btn_GenerateGrid;
        private SwComponent.ExButton btn_ClearGrid;
        private System.Windows.Forms.GroupBox groupBox2;
        private SwComponent.ExLabel lbl_DieSize;
        private SwComponent.ExTextBox txt_DieWidth;
        private SwComponent.ExTextBox txt_DieHeight;
        private SwComponent.ExLabel lbl_DieWidth;
        private SwComponent.ExLabel lbl_DieHeight;
        private SwComponent.ExButton btn_SaveMap;
        private SwComponent.ExButton btn_LoadMap;
        private System.Windows.Forms.GroupBox groupBox3;
        private SwComponent.ExLabel lbl_TotalDies;
        private SwComponent.ExLabel lbl_SelectedDie;
        private SwComponent.ExTextBox txt_TotalDies;
        private SwComponent.ExTextBox txt_SelectedDie;
        private SwComponent.ExLabel lbl_BaseSize;
        private SwComponent.ExTextBox txt_BaseWidth;
        private SwComponent.ExTextBox txt_BaseHeight;
        private SwComponent.ExLabel lbl_BaseWidth;
        private SwComponent.ExLabel lbl_BaseHeight;
    }
}
namespace SW25.GUI
{
    partial class VwVision_Result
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
            this.panel_Result = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.comboBox_ResultFile = new System.Windows.Forms.ComboBox();
            this.comboBox_DeviceList = new System.Windows.Forms.ComboBox();
            this.lbl_DeviceName = new SwComponent.ExLabel();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.checkBox_ShowOK = new System.Windows.Forms.CheckBox();
            this.checkBox_ShowNG = new System.Windows.Forms.CheckBox();
            this.checkBox_ShowGrid = new System.Windows.Forms.CheckBox();
            this.listView_Results = new System.Windows.Forms.ListView();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lbl_SelectedInfo = new SwComponent.ExLabel();
            this.txt_SelectedDiePos = new SwComponent.ExTextBox();
            this.txt_SelectedDieResult = new SwComponent.ExTextBox();
            this.lbl_DiePosition = new SwComponent.ExLabel();
            this.lbl_DieResult = new SwComponent.ExLabel();
            this.btn_ExportResult = new SwComponent.ExButton();
            this.btn_RefreshDisplay = new SwComponent.ExButton();
            this.lbl_TotalCount = new SwComponent.ExLabel();
            this.lbl_OKCount = new SwComponent.ExLabel();
            this.lbl_NGCount = new SwComponent.ExLabel();
            this.lbl_Yield = new SwComponent.ExLabel();
            this.txt_TotalCount = new SwComponent.ExTextBox();
            this.txt_OKCount = new SwComponent.ExTextBox();
            this.txt_NGCount = new SwComponent.ExTextBox();
            this.txt_Yield = new SwComponent.ExTextBox();
            this.btn_LoadResult = new SwComponent.ExButton();
            this.btn_ClearResult = new SwComponent.ExButton();
            this.lbl_ResultFile = new SwComponent.ExLabel();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel_Result
            //
            this.panel_Result.BackColor = System.Drawing.Color.Black;
            this.panel_Result.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_Result.Location = new System.Drawing.Point(10, 10);
            this.panel_Result.Name = "panel_Result";
            this.panel_Result.Size = new System.Drawing.Size(843, 834);
            this.panel_Result.TabIndex = 0;
            this.panel_Result.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_DieMap_Paint);
            //
            // groupBox1
            //
            this.groupBox1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox1.Controls.Add(this.lbl_DeviceName);
            this.groupBox1.Controls.Add(this.comboBox_DeviceList);
            this.groupBox1.Controls.Add(this.btn_LoadResult);
            this.groupBox1.Controls.Add(this.btn_ClearResult);
            this.groupBox1.Controls.Add(this.comboBox_ResultFile);
            this.groupBox1.Controls.Add(this.lbl_ResultFile);
            this.groupBox1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox1.Location = new System.Drawing.Point(881, 14);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(500, 200);
            this.groupBox1.TabIndex = 1;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Device & Result File";
            // 
            // lbl_DeviceName
            //
            this.lbl_DeviceName.BackColor = System.Drawing.Color.LightGreen;
            this.lbl_DeviceName.BorderColor = System.Drawing.Color.Black;
            this.lbl_DeviceName.BorderWidth = 1;
            this.lbl_DeviceName.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_DeviceName.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight)
            | SwComponent.CornerOption.BottomRight)
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_DeviceName.CornerRadius = 7;
            this.lbl_DeviceName.DrawFill = true;
            this.lbl_DeviceName.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DeviceName.ForeColor = System.Drawing.Color.Black;
            this.lbl_DeviceName.Location = new System.Drawing.Point(20, 25);
            this.lbl_DeviceName.Name = "lbl_DeviceName";
            this.lbl_DeviceName.Size = new System.Drawing.Size(460, 20);
            this.lbl_DeviceName.TabIndex = 4;
            this.lbl_DeviceName.Text = "Select Device";
            this.lbl_DeviceName.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // comboBox_DeviceList
            //
            this.comboBox_DeviceList.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.comboBox_DeviceList.FormattingEnabled = true;
            this.comboBox_DeviceList.Location = new System.Drawing.Point(20, 50);
            this.comboBox_DeviceList.Name = "comboBox_DeviceList";
            this.comboBox_DeviceList.Size = new System.Drawing.Size(460, 24);
            this.comboBox_DeviceList.TabIndex = 3;
            this.comboBox_DeviceList.SelectedIndexChanged += new System.EventHandler(this.ComboBox_DeviceList_SelectedIndexChanged);
            //
            // comboBox_ResultFile
            //
            this.comboBox_ResultFile.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.comboBox_ResultFile.FormattingEnabled = true;
            this.comboBox_ResultFile.Location = new System.Drawing.Point(20, 120);
            this.comboBox_ResultFile.Name = "comboBox_ResultFile";
            this.comboBox_ResultFile.Size = new System.Drawing.Size(460, 24);
            this.comboBox_ResultFile.TabIndex = 2;
            // 
            // groupBox2
            //
            this.groupBox2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox2.Controls.Add(this.lbl_TotalCount);
            this.groupBox2.Controls.Add(this.lbl_OKCount);
            this.groupBox2.Controls.Add(this.lbl_NGCount);
            this.groupBox2.Controls.Add(this.lbl_Yield);
            this.groupBox2.Controls.Add(this.txt_TotalCount);
            this.groupBox2.Controls.Add(this.txt_OKCount);
            this.groupBox2.Controls.Add(this.txt_NGCount);
            this.groupBox2.Controls.Add(this.txt_Yield);
            this.groupBox2.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox2.Location = new System.Drawing.Point(881, 220);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(500, 200);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Statistics";
            // 
            // groupBox3
            //
            this.groupBox3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox3.Controls.Add(this.checkBox_ShowOK);
            this.groupBox3.Controls.Add(this.checkBox_ShowNG);
            this.groupBox3.Controls.Add(this.checkBox_ShowGrid);
            this.groupBox3.Controls.Add(this.btn_ExportResult);
            this.groupBox3.Controls.Add(this.btn_RefreshDisplay);
            this.groupBox3.Controls.Add(this.listView_Results);
            this.groupBox3.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox3.Location = new System.Drawing.Point(881, 426);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(500, 300);
            this.groupBox3.TabIndex = 3;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "Display Options";
            // 
            // checkBox_ShowOK
            // 
            this.checkBox_ShowOK.AutoSize = true;
            this.checkBox_ShowOK.BackColor = System.Drawing.Color.LightGreen;
            this.checkBox_ShowOK.Checked = true;
            this.checkBox_ShowOK.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_ShowOK.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.checkBox_ShowOK.Location = new System.Drawing.Point(20, 40);
            this.checkBox_ShowOK.Name = "checkBox_ShowOK";
            this.checkBox_ShowOK.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.checkBox_ShowOK.Size = new System.Drawing.Size(110, 30);
            this.checkBox_ShowOK.TabIndex = 0;
            this.checkBox_ShowOK.Text = "Show OK";
            this.checkBox_ShowOK.UseVisualStyleBackColor = false;
            // 
            // checkBox_ShowNG
            // 
            this.checkBox_ShowNG.AutoSize = true;
            this.checkBox_ShowNG.BackColor = System.Drawing.Color.LightCoral;
            this.checkBox_ShowNG.Checked = true;
            this.checkBox_ShowNG.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_ShowNG.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.checkBox_ShowNG.Location = new System.Drawing.Point(140, 40);
            this.checkBox_ShowNG.Name = "checkBox_ShowNG";
            this.checkBox_ShowNG.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.checkBox_ShowNG.Size = new System.Drawing.Size(110, 30);
            this.checkBox_ShowNG.TabIndex = 1;
            this.checkBox_ShowNG.Text = "Show NG";
            this.checkBox_ShowNG.UseVisualStyleBackColor = false;
            // 
            // checkBox_ShowGrid
            // 
            this.checkBox_ShowGrid.AutoSize = true;
            this.checkBox_ShowGrid.BackColor = System.Drawing.Color.LightGray;
            this.checkBox_ShowGrid.Checked = true;
            this.checkBox_ShowGrid.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_ShowGrid.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.checkBox_ShowGrid.Location = new System.Drawing.Point(260, 40);
            this.checkBox_ShowGrid.Name = "checkBox_ShowGrid";
            this.checkBox_ShowGrid.Padding = new System.Windows.Forms.Padding(10, 5, 10, 5);
            this.checkBox_ShowGrid.Size = new System.Drawing.Size(119, 30);
            this.checkBox_ShowGrid.TabIndex = 2;
            this.checkBox_ShowGrid.Text = "Show Grid";
            this.checkBox_ShowGrid.UseVisualStyleBackColor = false;
            // 
            // listView_Results
            // 
            this.listView_Results.FullRowSelect = true;
            this.listView_Results.GridLines = true;
            this.listView_Results.HideSelection = false;
            this.listView_Results.Location = new System.Drawing.Point(20, 160);
            this.listView_Results.MultiSelect = false;
            this.listView_Results.Name = "listView_Results";
            this.listView_Results.Size = new System.Drawing.Size(460, 130);
            this.listView_Results.TabIndex = 5;
            this.listView_Results.UseCompatibleStateImageBehavior = false;
            this.listView_Results.View = System.Windows.Forms.View.Details;
            this.listView_Results.SelectedIndexChanged += new System.EventHandler(this.ListView_Results_SelectedIndexChanged);
            //
            // groupBox4
            // 
            this.groupBox4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.groupBox4.Controls.Add(this.lbl_SelectedInfo);
            this.groupBox4.Controls.Add(this.txt_SelectedDiePos);
            this.groupBox4.Controls.Add(this.txt_SelectedDieResult);
            this.groupBox4.Controls.Add(this.lbl_DiePosition);
            this.groupBox4.Controls.Add(this.lbl_DieResult);
            this.groupBox4.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.groupBox4.Location = new System.Drawing.Point(881, 744);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(500, 150);
            this.groupBox4.TabIndex = 4;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Selected Die Info";
            // 
            // lbl_SelectedInfo
            // 
            this.lbl_SelectedInfo.BackColor = System.Drawing.Color.LightYellow;
            this.lbl_SelectedInfo.BorderColor = System.Drawing.Color.Black;
            this.lbl_SelectedInfo.BorderWidth = 1;
            this.lbl_SelectedInfo.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_SelectedInfo.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_SelectedInfo.CornerRadius = 7;
            this.lbl_SelectedInfo.DrawFill = true;
            this.lbl_SelectedInfo.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_SelectedInfo.ForeColor = System.Drawing.Color.Black;
            this.lbl_SelectedInfo.Location = new System.Drawing.Point(20, 25);
            this.lbl_SelectedInfo.Name = "lbl_SelectedInfo";
            this.lbl_SelectedInfo.Size = new System.Drawing.Size(460, 20);
            this.lbl_SelectedInfo.TabIndex = 0;
            this.lbl_SelectedInfo.Text = "Click on a die to view details";
            this.lbl_SelectedInfo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_SelectedDiePos
            // 
            this.txt_SelectedDiePos.BackColor = System.Drawing.Color.White;
            this.txt_SelectedDiePos.ExMax = 9999D;
            this.txt_SelectedDiePos.ExMin = 0D;
            this.txt_SelectedDiePos.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_SelectedDiePos.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_SelectedDiePos.ExWaterMark = null;
            this.txt_SelectedDiePos.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_SelectedDiePos.IsPadEditing = false;
            this.txt_SelectedDiePos.IsWaterMarkSuppressed = false;
            this.txt_SelectedDiePos.Location = new System.Drawing.Point(160, 60);
            this.txt_SelectedDiePos.Name = "txt_SelectedDiePos";
            this.txt_SelectedDiePos.ReadOnly = true;
            this.txt_SelectedDiePos.Size = new System.Drawing.Size(150, 26);
            this.txt_SelectedDiePos.TabIndex = 1;
            this.txt_SelectedDiePos.Text = "None";
            this.txt_SelectedDiePos.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_SelectedDieResult
            // 
            this.txt_SelectedDieResult.BackColor = System.Drawing.Color.White;
            this.txt_SelectedDieResult.ExMax = 9999D;
            this.txt_SelectedDieResult.ExMin = 0D;
            this.txt_SelectedDieResult.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_SelectedDieResult.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_SelectedDieResult.ExWaterMark = null;
            this.txt_SelectedDieResult.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_SelectedDieResult.IsPadEditing = false;
            this.txt_SelectedDieResult.IsWaterMarkSuppressed = false;
            this.txt_SelectedDieResult.Location = new System.Drawing.Point(160, 100);
            this.txt_SelectedDieResult.Name = "txt_SelectedDieResult";
            this.txt_SelectedDieResult.ReadOnly = true;
            this.txt_SelectedDieResult.Size = new System.Drawing.Size(150, 26);
            this.txt_SelectedDieResult.TabIndex = 2;
            this.txt_SelectedDieResult.Text = "None";
            this.txt_SelectedDieResult.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_DiePosition
            // 
            this.lbl_DiePosition.BackColor = System.Drawing.Color.LightGray;
            this.lbl_DiePosition.BorderColor = System.Drawing.Color.Black;
            this.lbl_DiePosition.BorderWidth = 1;
            this.lbl_DiePosition.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_DiePosition.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_DiePosition.CornerRadius = 7;
            this.lbl_DiePosition.DrawFill = true;
            this.lbl_DiePosition.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DiePosition.ForeColor = System.Drawing.Color.Black;
            this.lbl_DiePosition.Location = new System.Drawing.Point(20, 60);
            this.lbl_DiePosition.Name = "lbl_DiePosition";
            this.lbl_DiePosition.Size = new System.Drawing.Size(120, 26);
            this.lbl_DiePosition.TabIndex = 3;
            this.lbl_DiePosition.Text = "Position";
            this.lbl_DiePosition.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_DieResult
            // 
            this.lbl_DieResult.BackColor = System.Drawing.Color.LightGray;
            this.lbl_DieResult.BorderColor = System.Drawing.Color.Black;
            this.lbl_DieResult.BorderWidth = 1;
            this.lbl_DieResult.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_DieResult.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_DieResult.CornerRadius = 7;
            this.lbl_DieResult.DrawFill = true;
            this.lbl_DieResult.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DieResult.ForeColor = System.Drawing.Color.Black;
            this.lbl_DieResult.Location = new System.Drawing.Point(20, 100);
            this.lbl_DieResult.Name = "lbl_DieResult";
            this.lbl_DieResult.Size = new System.Drawing.Size(120, 26);
            this.lbl_DieResult.TabIndex = 4;
            this.lbl_DieResult.Text = "Result";
            this.lbl_DieResult.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_ExportResult
            // 
            this.btn_ExportResult.BackColor = System.Drawing.Color.White;
            this.btn_ExportResult.BorderColor = System.Drawing.Color.Black;
            this.btn_ExportResult.BorderWidth = 0;
            this.btn_ExportResult.CornerMode = SwComponent.CornerMode.Round;
            this.btn_ExportResult.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_ExportResult.CornerRadius = 5;
            this.btn_ExportResult.FlatAppearance.BorderSize = 0;
            this.btn_ExportResult.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_ExportResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ExportResult.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_ExportResult.ForeColor = System.Drawing.Color.Black;
            this.btn_ExportResult.Location = new System.Drawing.Point(20, 90);
            this.btn_ExportResult.Name = "btn_ExportResult";
            this.btn_ExportResult.PressColor = System.Drawing.Color.DarkGray;
            this.btn_ExportResult.Size = new System.Drawing.Size(140, 40);
            this.btn_ExportResult.TabIndex = 3;
            this.btn_ExportResult.Text = "Export Result";
            this.btn_ExportResult.UseVisualStyleBackColor = false;
            this.btn_ExportResult.Click += new System.EventHandler(this.Btn_ExportResults_Click);
            //
            // btn_RefreshDisplay
            // 
            this.btn_RefreshDisplay.BackColor = System.Drawing.Color.White;
            this.btn_RefreshDisplay.BorderColor = System.Drawing.Color.Black;
            this.btn_RefreshDisplay.BorderWidth = 0;
            this.btn_RefreshDisplay.CornerMode = SwComponent.CornerMode.Round;
            this.btn_RefreshDisplay.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_RefreshDisplay.CornerRadius = 5;
            this.btn_RefreshDisplay.FlatAppearance.BorderSize = 0;
            this.btn_RefreshDisplay.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_RefreshDisplay.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RefreshDisplay.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_RefreshDisplay.ForeColor = System.Drawing.Color.Black;
            this.btn_RefreshDisplay.Location = new System.Drawing.Point(280, 120);
            this.btn_RefreshDisplay.Name = "btn_RefreshDisplay";
            this.btn_RefreshDisplay.PressColor = System.Drawing.Color.DarkGray;
            this.btn_RefreshDisplay.Size = new System.Drawing.Size(120, 30);
            this.btn_RefreshDisplay.TabIndex = 4;
            this.btn_RefreshDisplay.Text = "Refresh";
            this.btn_RefreshDisplay.UseVisualStyleBackColor = false;
            this.btn_RefreshDisplay.Click += new System.EventHandler(this.Btn_RefreshDisplay_Click);
            //
            // lbl_TotalCount
            // 
            this.lbl_TotalCount.BackColor = System.Drawing.Color.LightGray;
            this.lbl_TotalCount.BorderColor = System.Drawing.Color.Black;
            this.lbl_TotalCount.BorderWidth = 1;
            this.lbl_TotalCount.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_TotalCount.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_TotalCount.CornerRadius = 7;
            this.lbl_TotalCount.DrawFill = true;
            this.lbl_TotalCount.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_TotalCount.ForeColor = System.Drawing.Color.Black;
            this.lbl_TotalCount.Location = new System.Drawing.Point(20, 30);
            this.lbl_TotalCount.Name = "lbl_TotalCount";
            this.lbl_TotalCount.Size = new System.Drawing.Size(120, 30);
            this.lbl_TotalCount.TabIndex = 0;
            this.lbl_TotalCount.Text = "Total Count";
            this.lbl_TotalCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_OKCount
            // 
            this.lbl_OKCount.BackColor = System.Drawing.Color.LightGreen;
            this.lbl_OKCount.BorderColor = System.Drawing.Color.Black;
            this.lbl_OKCount.BorderWidth = 1;
            this.lbl_OKCount.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_OKCount.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_OKCount.CornerRadius = 7;
            this.lbl_OKCount.DrawFill = true;
            this.lbl_OKCount.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_OKCount.ForeColor = System.Drawing.Color.Black;
            this.lbl_OKCount.Location = new System.Drawing.Point(20, 70);
            this.lbl_OKCount.Name = "lbl_OKCount";
            this.lbl_OKCount.Size = new System.Drawing.Size(120, 30);
            this.lbl_OKCount.TabIndex = 1;
            this.lbl_OKCount.Text = "OK Count";
            this.lbl_OKCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_NGCount
            // 
            this.lbl_NGCount.BackColor = System.Drawing.Color.LightCoral;
            this.lbl_NGCount.BorderColor = System.Drawing.Color.Black;
            this.lbl_NGCount.BorderWidth = 1;
            this.lbl_NGCount.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_NGCount.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_NGCount.CornerRadius = 7;
            this.lbl_NGCount.DrawFill = true;
            this.lbl_NGCount.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_NGCount.ForeColor = System.Drawing.Color.Black;
            this.lbl_NGCount.Location = new System.Drawing.Point(20, 110);
            this.lbl_NGCount.Name = "lbl_NGCount";
            this.lbl_NGCount.Size = new System.Drawing.Size(120, 30);
            this.lbl_NGCount.TabIndex = 2;
            this.lbl_NGCount.Text = "NG Count";
            this.lbl_NGCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Yield
            // 
            this.lbl_Yield.BackColor = System.Drawing.Color.LightYellow;
            this.lbl_Yield.BorderColor = System.Drawing.Color.Black;
            this.lbl_Yield.BorderWidth = 1;
            this.lbl_Yield.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Yield.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Yield.CornerRadius = 7;
            this.lbl_Yield.DrawFill = true;
            this.lbl_Yield.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Yield.ForeColor = System.Drawing.Color.Black;
            this.lbl_Yield.Location = new System.Drawing.Point(20, 150);
            this.lbl_Yield.Name = "lbl_Yield";
            this.lbl_Yield.Size = new System.Drawing.Size(120, 30);
            this.lbl_Yield.TabIndex = 3;
            this.lbl_Yield.Text = "Yield (%)";
            this.lbl_Yield.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_TotalCount
            // 
            this.txt_TotalCount.BackColor = System.Drawing.Color.White;
            this.txt_TotalCount.ExMax = 9999D;
            this.txt_TotalCount.ExMin = 0D;
            this.txt_TotalCount.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_TotalCount.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_TotalCount.ExWaterMark = null;
            this.txt_TotalCount.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_TotalCount.IsPadEditing = false;
            this.txt_TotalCount.IsWaterMarkSuppressed = false;
            this.txt_TotalCount.Location = new System.Drawing.Point(160, 32);
            this.txt_TotalCount.Name = "txt_TotalCount";
            this.txt_TotalCount.ReadOnly = true;
            this.txt_TotalCount.Size = new System.Drawing.Size(150, 26);
            this.txt_TotalCount.TabIndex = 4;
            this.txt_TotalCount.Text = "0";
            this.txt_TotalCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_OKCount
            // 
            this.txt_OKCount.BackColor = System.Drawing.Color.White;
            this.txt_OKCount.ExMax = 9999D;
            this.txt_OKCount.ExMin = 0D;
            this.txt_OKCount.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_OKCount.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_OKCount.ExWaterMark = null;
            this.txt_OKCount.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_OKCount.IsPadEditing = false;
            this.txt_OKCount.IsWaterMarkSuppressed = false;
            this.txt_OKCount.Location = new System.Drawing.Point(160, 72);
            this.txt_OKCount.Name = "txt_OKCount";
            this.txt_OKCount.ReadOnly = true;
            this.txt_OKCount.Size = new System.Drawing.Size(150, 26);
            this.txt_OKCount.TabIndex = 5;
            this.txt_OKCount.Text = "0";
            this.txt_OKCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_NGCount
            // 
            this.txt_NGCount.BackColor = System.Drawing.Color.White;
            this.txt_NGCount.ExMax = 9999D;
            this.txt_NGCount.ExMin = 0D;
            this.txt_NGCount.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_NGCount.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_NGCount.ExWaterMark = null;
            this.txt_NGCount.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_NGCount.IsPadEditing = false;
            this.txt_NGCount.IsWaterMarkSuppressed = false;
            this.txt_NGCount.Location = new System.Drawing.Point(160, 112);
            this.txt_NGCount.Name = "txt_NGCount";
            this.txt_NGCount.ReadOnly = true;
            this.txt_NGCount.Size = new System.Drawing.Size(150, 26);
            this.txt_NGCount.TabIndex = 6;
            this.txt_NGCount.Text = "0";
            this.txt_NGCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // txt_Yield
            // 
            this.txt_Yield.BackColor = System.Drawing.Color.White;
            this.txt_Yield.ExMax = 9999D;
            this.txt_Yield.ExMin = 0D;
            this.txt_Yield.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Yield.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_Yield.ExWaterMark = null;
            this.txt_Yield.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Bold);
            this.txt_Yield.IsPadEditing = false;
            this.txt_Yield.IsWaterMarkSuppressed = false;
            this.txt_Yield.Location = new System.Drawing.Point(160, 152);
            this.txt_Yield.Name = "txt_Yield";
            this.txt_Yield.ReadOnly = true;
            this.txt_Yield.Size = new System.Drawing.Size(150, 26);
            this.txt_Yield.TabIndex = 7;
            this.txt_Yield.Text = "0.0";
            this.txt_Yield.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // btn_LoadResult
            // 
            this.btn_LoadResult.BackColor = System.Drawing.Color.White;
            this.btn_LoadResult.BorderColor = System.Drawing.Color.Black;
            this.btn_LoadResult.BorderWidth = 0;
            this.btn_LoadResult.CornerMode = SwComponent.CornerMode.Round;
            this.btn_LoadResult.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_LoadResult.CornerRadius = 5;
            this.btn_LoadResult.FlatAppearance.BorderSize = 0;
            this.btn_LoadResult.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_LoadResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoadResult.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_LoadResult.ForeColor = System.Drawing.Color.Black;
            this.btn_LoadResult.Location = new System.Drawing.Point(20, 90);
            this.btn_LoadResult.Name = "btn_LoadResult";
            this.btn_LoadResult.PressColor = System.Drawing.Color.DarkGray;
            this.btn_LoadResult.Size = new System.Drawing.Size(140, 40);
            this.btn_LoadResult.TabIndex = 0;
            this.btn_LoadResult.Text = "Load Result";
            this.btn_LoadResult.UseVisualStyleBackColor = false;
            this.btn_LoadResult.Click += new System.EventHandler(this.Btn_LoadResults_Click);
            //
            // btn_ClearResult
            // 
            this.btn_ClearResult.BackColor = System.Drawing.Color.White;
            this.btn_ClearResult.BorderColor = System.Drawing.Color.Black;
            this.btn_ClearResult.BorderWidth = 0;
            this.btn_ClearResult.CornerMode = SwComponent.CornerMode.Round;
            this.btn_ClearResult.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_ClearResult.CornerRadius = 5;
            this.btn_ClearResult.FlatAppearance.BorderSize = 0;
            this.btn_ClearResult.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.btn_ClearResult.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ClearResult.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_ClearResult.ForeColor = System.Drawing.Color.Black;
            this.btn_ClearResult.Location = new System.Drawing.Point(180, 90);
            this.btn_ClearResult.Name = "btn_ClearResult";
            this.btn_ClearResult.PressColor = System.Drawing.Color.DarkGray;
            this.btn_ClearResult.Size = new System.Drawing.Size(140, 40);
            this.btn_ClearResult.TabIndex = 1;
            this.btn_ClearResult.Text = "Clear Result";
            this.btn_ClearResult.UseVisualStyleBackColor = false;
            this.btn_ClearResult.Click += new System.EventHandler(this.Btn_ClearResults_Click);
            //
            // lbl_ResultFile
            //
            this.lbl_ResultFile.BackColor = System.Drawing.Color.LightBlue;
            this.lbl_ResultFile.BorderColor = System.Drawing.Color.Black;
            this.lbl_ResultFile.BorderWidth = 1;
            this.lbl_ResultFile.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_ResultFile.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight)
            | SwComponent.CornerOption.BottomRight)
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_ResultFile.CornerRadius = 7;
            this.lbl_ResultFile.DrawFill = true;
            this.lbl_ResultFile.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_ResultFile.ForeColor = System.Drawing.Color.Black;
            this.lbl_ResultFile.Location = new System.Drawing.Point(20, 95);
            this.lbl_ResultFile.Name = "lbl_ResultFile";
            this.lbl_ResultFile.Size = new System.Drawing.Size(460, 20);
            this.lbl_ResultFile.TabIndex = 5;
            this.lbl_ResultFile.Text = "Select Result File";
            this.lbl_ResultFile.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwVision_Result
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.panel_Result);
            this.Name = "VwVision_Result";
            this.Size = new System.Drawing.Size(1410, 880);
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_Result;
        private System.Windows.Forms.GroupBox groupBox1;
        private SwComponent.ExButton btn_LoadResult;
        private SwComponent.ExButton btn_ClearResult;
        private System.Windows.Forms.ComboBox comboBox_ResultFile;
        private System.Windows.Forms.ComboBox comboBox_DeviceList;
        private SwComponent.ExLabel lbl_ResultFile;
        private SwComponent.ExLabel lbl_DeviceName;
        private System.Windows.Forms.GroupBox groupBox2;
        private SwComponent.ExLabel lbl_TotalCount;
        private SwComponent.ExLabel lbl_OKCount;
        private SwComponent.ExLabel lbl_NGCount;
        private SwComponent.ExLabel lbl_Yield;
        private SwComponent.ExTextBox txt_TotalCount;
        private SwComponent.ExTextBox txt_OKCount;
        private SwComponent.ExTextBox txt_NGCount;
        private SwComponent.ExTextBox txt_Yield;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.CheckBox checkBox_ShowOK;
        private System.Windows.Forms.CheckBox checkBox_ShowNG;
        private System.Windows.Forms.CheckBox checkBox_ShowGrid;
        private SwComponent.ExButton btn_ExportResult;
        private System.Windows.Forms.GroupBox groupBox4;
        private SwComponent.ExLabel lbl_SelectedInfo;
        private SwComponent.ExTextBox txt_SelectedDiePos;
        private SwComponent.ExTextBox txt_SelectedDieResult;
        private SwComponent.ExLabel lbl_DiePosition;
        private SwComponent.ExLabel lbl_DieResult;
        private SwComponent.ExButton btn_RefreshDisplay;
        private System.Windows.Forms.ListView listView_Results;
    }
}
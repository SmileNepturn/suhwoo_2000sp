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
            this.nud_DieCount = new System.Windows.Forms.NumericUpDown();
            this.dgv_DieLayout = new System.Windows.Forms.DataGridView();
            this.col_Index = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PosX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PosY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Width = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Height = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_GroupSettings = new System.Windows.Forms.DataGridView();
            this.col_GroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SettingRepRows = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SettingRepCols = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_OffsetX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_OffsetY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.listbox_Groups = new System.Windows.Forms.ListBox();
            this.nud_RepRows = new System.Windows.Forms.NumericUpDown();
            this.nud_RepCols = new System.Windows.Forms.NumericUpDown();
            this.btn_RemoveGroup = new SwComponent.ExButton();
            this.btn_AddGroup = new SwComponent.ExButton();
            this.lbl_GroupSelection = new SwComponent.ExLabel();
            this.btn_ZoomReset = new SwComponent.ExButton();
            this.btn_Zoom100 = new SwComponent.ExButton();
            this.btn_Zoom150 = new SwComponent.ExButton();
            this.btn_Zoom200 = new SwComponent.ExButton();
            this.lbl_ZoomLevel = new SwComponent.ExLabel();
            this.txt_RepDistY = new SwComponent.ExTextBox();
            this.lbl_RepDistY = new SwComponent.ExLabel();
            this.txt_RepDistX = new SwComponent.ExTextBox();
            this.lbl_RepDistX = new SwComponent.ExLabel();
            this.lbl_RepCols = new SwComponent.ExLabel();
            this.lbl_RepRows = new SwComponent.ExLabel();
            this.btn_LoadMap = new SwComponent.ExButton();
            this.btn_SaveMap = new SwComponent.ExButton();
            this.label38 = new System.Windows.Forms.Label();
            this.btn_UpdateDieCount = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.btn_ApplyReplication = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nud_DieCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DieLayout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_GroupSettings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepCols)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_DieMap
            // 
            this.panel_DieMap.BackColor = System.Drawing.Color.Black;
            this.panel_DieMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_DieMap.Location = new System.Drawing.Point(10, 10);
            this.panel_DieMap.Name = "panel_DieMap";
            this.panel_DieMap.Size = new System.Drawing.Size(1021, 907);
            this.panel_DieMap.TabIndex = 0;
            // 
            // nud_DieCount
            // 
            this.nud_DieCount.Font = new System.Drawing.Font("Arial", 17F, System.Drawing.FontStyle.Bold);
            this.nud_DieCount.Location = new System.Drawing.Point(1192, 8);
            this.nud_DieCount.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_DieCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_DieCount.Name = "nud_DieCount";
            this.nud_DieCount.Size = new System.Drawing.Size(70, 34);
            this.nud_DieCount.TabIndex = 4;
            this.nud_DieCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nud_DieCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // dgv_DieLayout
            // 
            this.dgv_DieLayout.AllowUserToAddRows = false;
            this.dgv_DieLayout.AllowUserToDeleteRows = false;
            this.dgv_DieLayout.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_DieLayout.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_DieLayout.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_Index,
            this.col_PosX,
            this.col_PosY,
            this.col_Width,
            this.col_Height});
            this.dgv_DieLayout.Font = new System.Drawing.Font("Arial", 9F);
            this.dgv_DieLayout.Location = new System.Drawing.Point(1062, 80);
            this.dgv_DieLayout.Name = "dgv_DieLayout";
            this.dgv_DieLayout.RowHeadersWidth = 40;
            this.dgv_DieLayout.Size = new System.Drawing.Size(500, 200);
            this.dgv_DieLayout.TabIndex = 7;
            // 
            // col_Index
            // 
            this.col_Index.HeaderText = "Index";
            this.col_Index.Name = "col_Index";
            this.col_Index.ReadOnly = true;
            // 
            // col_PosX
            // 
            this.col_PosX.HeaderText = "Pos X (mm)";
            this.col_PosX.Name = "col_PosX";
            // 
            // col_PosY
            // 
            this.col_PosY.HeaderText = "Pos Y (mm)";
            this.col_PosY.Name = "col_PosY";
            // 
            // col_Width
            // 
            this.col_Width.HeaderText = "Width (mm)";
            this.col_Width.Name = "col_Width";
            // 
            // col_Height
            //
            this.col_Height.HeaderText = "Height (mm)";
            this.col_Height.Name = "col_Height";
            //
            // dgv_GroupSettings
            //
            this.dgv_GroupSettings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_GroupSettings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_GroupName,
            this.col_SettingRepRows,
            this.col_SettingRepCols,
            this.col_OffsetX,
            this.col_OffsetY});
            this.dgv_GroupSettings.Font = new System.Drawing.Font("Arial", 9F);
            this.dgv_GroupSettings.Location = new System.Drawing.Point(1062, 290);
            this.dgv_GroupSettings.Name = "dgv_GroupSettings";
            this.dgv_GroupSettings.RowHeadersWidth = 40;
            this.dgv_GroupSettings.Size = new System.Drawing.Size(500, 60);
            this.dgv_GroupSettings.TabIndex = 8;
            //
            // col_GroupName
            //
            this.col_GroupName.HeaderText = "Group";
            this.col_GroupName.Name = "col_GroupName";
            this.col_GroupName.ReadOnly = true;
            this.col_GroupName.Width = 80;
            //
            // col_SettingRepRows
            //
            this.col_SettingRepRows.HeaderText = "Rows";
            this.col_SettingRepRows.Name = "col_SettingRepRows";
            this.col_SettingRepRows.Width = 70;
            //
            // col_SettingRepCols
            //
            this.col_SettingRepCols.HeaderText = "Cols";
            this.col_SettingRepCols.Name = "col_SettingRepCols";
            this.col_SettingRepCols.Width = 70;
            //
            // col_OffsetX
            //
            this.col_OffsetX.HeaderText = "Offset X";
            this.col_OffsetX.Name = "col_OffsetX";
            this.col_OffsetX.Width = 80;
            //
            // col_OffsetY
            //
            this.col_OffsetY.HeaderText = "Offset Y";
            this.col_OffsetY.Name = "col_OffsetY";
            this.col_OffsetY.Width = 80;
            //
            // listbox_Groups
            // 
            this.listbox_Groups.BackColor = System.Drawing.Color.White;
            this.listbox_Groups.Font = new System.Drawing.Font("Arial", 9F);
            this.listbox_Groups.ItemHeight = 15;
            this.listbox_Groups.Location = new System.Drawing.Point(1059, 485);
            this.listbox_Groups.Name = "listbox_Groups";
            this.listbox_Groups.Size = new System.Drawing.Size(235, 229);
            this.listbox_Groups.TabIndex = 19;
            // 
            // nud_RepRows
            // 
            this.nud_RepRows.Font = new System.Drawing.Font("Arial", 9F);
            this.nud_RepRows.Location = new System.Drawing.Point(1241, 325);
            this.nud_RepRows.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nud_RepRows.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_RepRows.Name = "nud_RepRows";
            this.nud_RepRows.Size = new System.Drawing.Size(60, 21);
            this.nud_RepRows.TabIndex = 10;
            this.nud_RepRows.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nud_RepRows.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // nud_RepCols
            // 
            this.nud_RepCols.Font = new System.Drawing.Font("Arial", 9F);
            this.nud_RepCols.Location = new System.Drawing.Point(1361, 331);
            this.nud_RepCols.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.nud_RepCols.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_RepCols.Name = "nud_RepCols";
            this.nud_RepCols.Size = new System.Drawing.Size(60, 21);
            this.nud_RepCols.TabIndex = 12;
            this.nud_RepCols.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nud_RepCols.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // btn_RemoveGroup
            // 
            this.btn_RemoveGroup.BackColor = System.Drawing.Color.White;
            this.btn_RemoveGroup.BorderColor = System.Drawing.Color.Black;
            this.btn_RemoveGroup.BorderWidth = 0;
            this.btn_RemoveGroup.CornerMode = SwComponent.CornerMode.Round;
            this.btn_RemoveGroup.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_RemoveGroup.CornerRadius = 5;
            this.btn_RemoveGroup.FlatAppearance.BorderSize = 0;
            this.btn_RemoveGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RemoveGroup.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_RemoveGroup.ForeColor = System.Drawing.Color.Black;
            this.btn_RemoveGroup.Location = new System.Drawing.Point(1304, 525);
            this.btn_RemoveGroup.Name = "btn_RemoveGroup";
            this.btn_RemoveGroup.PressColor = System.Drawing.Color.DarkGray;
            this.btn_RemoveGroup.Size = new System.Drawing.Size(80, 30);
            this.btn_RemoveGroup.TabIndex = 21;
            this.btn_RemoveGroup.Text = "- Remove";
            this.btn_RemoveGroup.UseVisualStyleBackColor = false;
            // 
            // btn_AddGroup
            // 
            this.btn_AddGroup.BackColor = System.Drawing.Color.White;
            this.btn_AddGroup.BorderColor = System.Drawing.Color.Black;
            this.btn_AddGroup.BorderWidth = 0;
            this.btn_AddGroup.CornerMode = SwComponent.CornerMode.Round;
            this.btn_AddGroup.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_AddGroup.CornerRadius = 5;
            this.btn_AddGroup.FlatAppearance.BorderSize = 0;
            this.btn_AddGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AddGroup.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_AddGroup.ForeColor = System.Drawing.Color.Black;
            this.btn_AddGroup.Location = new System.Drawing.Point(1304, 485);
            this.btn_AddGroup.Name = "btn_AddGroup";
            this.btn_AddGroup.PressColor = System.Drawing.Color.DarkGray;
            this.btn_AddGroup.Size = new System.Drawing.Size(80, 30);
            this.btn_AddGroup.TabIndex = 20;
            this.btn_AddGroup.Text = "+ Add";
            this.btn_AddGroup.UseVisualStyleBackColor = false;
            // 
            // lbl_GroupSelection
            // 
            this.lbl_GroupSelection.BackColor = System.Drawing.Color.LightGreen;
            this.lbl_GroupSelection.BorderColor = System.Drawing.Color.Black;
            this.lbl_GroupSelection.BorderWidth = 1;
            this.lbl_GroupSelection.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_GroupSelection.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_GroupSelection.CornerRadius = 5;
            this.lbl_GroupSelection.DrawFill = true;
            this.lbl_GroupSelection.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_GroupSelection.ForeColor = System.Drawing.Color.Black;
            this.lbl_GroupSelection.Location = new System.Drawing.Point(1059, 450);
            this.lbl_GroupSelection.Name = "lbl_GroupSelection";
            this.lbl_GroupSelection.Size = new System.Drawing.Size(400, 25);
            this.lbl_GroupSelection.TabIndex = 18;
            this.lbl_GroupSelection.Text = "Group Selection";
            this.lbl_GroupSelection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_ZoomReset
            // 
            this.btn_ZoomReset.BackColor = System.Drawing.Color.White;
            this.btn_ZoomReset.BorderColor = System.Drawing.Color.Black;
            this.btn_ZoomReset.BorderWidth = 0;
            this.btn_ZoomReset.CornerMode = SwComponent.CornerMode.Round;
            this.btn_ZoomReset.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_ZoomReset.CornerRadius = 12;
            this.btn_ZoomReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ZoomReset.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_ZoomReset.ForeColor = System.Drawing.Color.Black;
            this.btn_ZoomReset.Location = new System.Drawing.Point(1304, 587);
            this.btn_ZoomReset.Name = "btn_ZoomReset";
            this.btn_ZoomReset.PressColor = System.Drawing.Color.DarkGray;
            this.btn_ZoomReset.Size = new System.Drawing.Size(100, 30);
            this.btn_ZoomReset.TabIndex = 19;
            this.btn_ZoomReset.Text = "Reset Zoom";
            this.btn_ZoomReset.UseVisualStyleBackColor = false;
            // 
            // btn_Zoom100
            // 
            this.btn_Zoom100.BackColor = System.Drawing.Color.White;
            this.btn_Zoom100.BorderColor = System.Drawing.Color.Black;
            this.btn_Zoom100.BorderWidth = 0;
            this.btn_Zoom100.CornerMode = SwComponent.CornerMode.Round;
            this.btn_Zoom100.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_Zoom100.CornerRadius = 12;
            this.btn_Zoom100.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Zoom100.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Zoom100.ForeColor = System.Drawing.Color.Black;
            this.btn_Zoom100.Location = new System.Drawing.Point(1304, 623);
            this.btn_Zoom100.Name = "btn_Zoom100";
            this.btn_Zoom100.PressColor = System.Drawing.Color.DarkGray;
            this.btn_Zoom100.Size = new System.Drawing.Size(100, 30);
            this.btn_Zoom100.TabIndex = 20;
            this.btn_Zoom100.Text = "100%";
            this.btn_Zoom100.UseVisualStyleBackColor = false;
            // 
            // btn_Zoom150
            // 
            this.btn_Zoom150.BackColor = System.Drawing.Color.White;
            this.btn_Zoom150.BorderColor = System.Drawing.Color.Black;
            this.btn_Zoom150.BorderWidth = 0;
            this.btn_Zoom150.CornerMode = SwComponent.CornerMode.Round;
            this.btn_Zoom150.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_Zoom150.CornerRadius = 12;
            this.btn_Zoom150.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Zoom150.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Zoom150.ForeColor = System.Drawing.Color.Black;
            this.btn_Zoom150.Location = new System.Drawing.Point(1304, 659);
            this.btn_Zoom150.Name = "btn_Zoom150";
            this.btn_Zoom150.PressColor = System.Drawing.Color.DarkGray;
            this.btn_Zoom150.Size = new System.Drawing.Size(100, 30);
            this.btn_Zoom150.TabIndex = 21;
            this.btn_Zoom150.Text = "150%";
            this.btn_Zoom150.UseVisualStyleBackColor = false;
            // 
            // btn_Zoom200
            // 
            this.btn_Zoom200.BackColor = System.Drawing.Color.White;
            this.btn_Zoom200.BorderColor = System.Drawing.Color.Black;
            this.btn_Zoom200.BorderWidth = 0;
            this.btn_Zoom200.CornerMode = SwComponent.CornerMode.Round;
            this.btn_Zoom200.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.btn_Zoom200.CornerRadius = 12;
            this.btn_Zoom200.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Zoom200.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_Zoom200.ForeColor = System.Drawing.Color.Black;
            this.btn_Zoom200.Location = new System.Drawing.Point(1304, 695);
            this.btn_Zoom200.Name = "btn_Zoom200";
            this.btn_Zoom200.PressColor = System.Drawing.Color.DarkGray;
            this.btn_Zoom200.Size = new System.Drawing.Size(100, 30);
            this.btn_Zoom200.TabIndex = 22;
            this.btn_Zoom200.Text = "200%";
            this.btn_Zoom200.UseVisualStyleBackColor = false;
            // 
            // lbl_ZoomLevel
            // 
            this.lbl_ZoomLevel.AutoSize = true;
            this.lbl_ZoomLevel.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_ZoomLevel.BorderColor = System.Drawing.Color.Black;
            this.lbl_ZoomLevel.BorderWidth = 1;
            this.lbl_ZoomLevel.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_ZoomLevel.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_ZoomLevel.CornerRadius = 7;
            this.lbl_ZoomLevel.DrawFill = true;
            this.lbl_ZoomLevel.Font = new System.Drawing.Font("Arial", 20F, System.Drawing.FontStyle.Bold);
            this.lbl_ZoomLevel.ForeColor = System.Drawing.Color.Black;
            this.lbl_ZoomLevel.Location = new System.Drawing.Point(1037, 885);
            this.lbl_ZoomLevel.Name = "lbl_ZoomLevel";
            this.lbl_ZoomLevel.Size = new System.Drawing.Size(179, 32);
            this.lbl_ZoomLevel.TabIndex = 18;
            this.lbl_ZoomLevel.Text = "Zoom: 100%";
            // 
            // txt_RepDistY
            // 
            this.txt_RepDistY.BackColor = System.Drawing.Color.White;
            this.txt_RepDistY.ExMax = 9999D;
            this.txt_RepDistY.ExMin = 0D;
            this.txt_RepDistY.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_RepDistY.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_RepDistY.ExWaterMark = null;
            this.txt_RepDistY.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.txt_RepDistY.IsPadEditing = false;
            this.txt_RepDistY.IsWaterMarkSuppressed = false;
            this.txt_RepDistY.Location = new System.Drawing.Point(1312, 366);
            this.txt_RepDistY.Name = "txt_RepDistY";
            this.txt_RepDistY.Size = new System.Drawing.Size(60, 21);
            this.txt_RepDistY.TabIndex = 16;
            this.txt_RepDistY.Text = "10";
            this.txt_RepDistY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_RepDistY
            // 
            this.lbl_RepDistY.BackColor = System.Drawing.Color.LightGray;
            this.lbl_RepDistY.BorderColor = System.Drawing.Color.Black;
            this.lbl_RepDistY.BorderWidth = 1;
            this.lbl_RepDistY.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_RepDistY.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_RepDistY.CornerRadius = 5;
            this.lbl_RepDistY.DrawFill = true;
            this.lbl_RepDistY.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_RepDistY.ForeColor = System.Drawing.Color.Black;
            this.lbl_RepDistY.Location = new System.Drawing.Point(1222, 366);
            this.lbl_RepDistY.Name = "lbl_RepDistY";
            this.lbl_RepDistY.Size = new System.Drawing.Size(80, 25);
            this.lbl_RepDistY.TabIndex = 15;
            this.lbl_RepDistY.Text = "Dist Y (mm)";
            this.lbl_RepDistY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_RepDistX
            // 
            this.txt_RepDistX.BackColor = System.Drawing.Color.White;
            this.txt_RepDistX.ExMax = 9999D;
            this.txt_RepDistX.ExMin = 0D;
            this.txt_RepDistX.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_RepDistX.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_RepDistX.ExWaterMark = null;
            this.txt_RepDistX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.txt_RepDistX.IsPadEditing = false;
            this.txt_RepDistX.IsWaterMarkSuppressed = false;
            this.txt_RepDistX.Location = new System.Drawing.Point(1152, 366);
            this.txt_RepDistX.Name = "txt_RepDistX";
            this.txt_RepDistX.Size = new System.Drawing.Size(60, 21);
            this.txt_RepDistX.TabIndex = 14;
            this.txt_RepDistX.Text = "10";
            this.txt_RepDistX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lbl_RepDistX
            // 
            this.lbl_RepDistX.BackColor = System.Drawing.Color.LightGray;
            this.lbl_RepDistX.BorderColor = System.Drawing.Color.Black;
            this.lbl_RepDistX.BorderWidth = 1;
            this.lbl_RepDistX.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_RepDistX.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_RepDistX.CornerRadius = 5;
            this.lbl_RepDistX.DrawFill = true;
            this.lbl_RepDistX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_RepDistX.ForeColor = System.Drawing.Color.Black;
            this.lbl_RepDistX.Location = new System.Drawing.Point(1062, 366);
            this.lbl_RepDistX.Name = "lbl_RepDistX";
            this.lbl_RepDistX.Size = new System.Drawing.Size(80, 25);
            this.lbl_RepDistX.TabIndex = 13;
            this.lbl_RepDistX.Text = "Dist X (mm)";
            this.lbl_RepDistX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_RepCols
            // 
            this.lbl_RepCols.BackColor = System.Drawing.Color.LightGray;
            this.lbl_RepCols.BorderColor = System.Drawing.Color.Black;
            this.lbl_RepCols.BorderWidth = 1;
            this.lbl_RepCols.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_RepCols.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_RepCols.CornerRadius = 5;
            this.lbl_RepCols.DrawFill = true;
            this.lbl_RepCols.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_RepCols.ForeColor = System.Drawing.Color.Black;
            this.lbl_RepCols.Location = new System.Drawing.Point(1271, 331);
            this.lbl_RepCols.Name = "lbl_RepCols";
            this.lbl_RepCols.Size = new System.Drawing.Size(80, 25);
            this.lbl_RepCols.TabIndex = 11;
            this.lbl_RepCols.Text = "Col Count";
            this.lbl_RepCols.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_RepRows
            // 
            this.lbl_RepRows.BackColor = System.Drawing.Color.LightGray;
            this.lbl_RepRows.BorderColor = System.Drawing.Color.Black;
            this.lbl_RepRows.BorderWidth = 1;
            this.lbl_RepRows.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_RepRows.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_RepRows.CornerRadius = 5;
            this.lbl_RepRows.DrawFill = true;
            this.lbl_RepRows.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_RepRows.ForeColor = System.Drawing.Color.Black;
            this.lbl_RepRows.Location = new System.Drawing.Point(1438, 348);
            this.lbl_RepRows.Name = "lbl_RepRows";
            this.lbl_RepRows.Size = new System.Drawing.Size(80, 25);
            this.lbl_RepRows.TabIndex = 9;
            this.lbl_RepRows.Text = "Row Count";
            this.lbl_RepRows.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.btn_LoadMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoadMap.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_LoadMap.ForeColor = System.Drawing.Color.Black;
            this.btn_LoadMap.Location = new System.Drawing.Point(1171, 737);
            this.btn_LoadMap.Name = "btn_LoadMap";
            this.btn_LoadMap.PressColor = System.Drawing.Color.DarkGray;
            this.btn_LoadMap.Size = new System.Drawing.Size(100, 40);
            this.btn_LoadMap.TabIndex = 2;
            this.btn_LoadMap.Text = "Load";
            this.btn_LoadMap.UseVisualStyleBackColor = false;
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
            this.btn_SaveMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SaveMap.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SaveMap.ForeColor = System.Drawing.Color.Black;
            this.btn_SaveMap.Location = new System.Drawing.Point(1061, 737);
            this.btn_SaveMap.Name = "btn_SaveMap";
            this.btn_SaveMap.PressColor = System.Drawing.Color.DarkGray;
            this.btn_SaveMap.Size = new System.Drawing.Size(100, 40);
            this.btn_SaveMap.TabIndex = 1;
            this.btn_SaveMap.Text = "Save";
            this.btn_SaveMap.UseVisualStyleBackColor = false;
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.Color.DarkGray;
            this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label38.Location = new System.Drawing.Point(1059, 7);
            this.label38.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label38.Name = "label38";
            this.label38.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label38.Size = new System.Drawing.Size(130, 35);
            this.label38.TabIndex = 519;
            this.label38.Text = "DIE COUNT";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_UpdateDieCount
            // 
            this.btn_UpdateDieCount.BackColor = System.Drawing.Color.LightGray;
            this.btn_UpdateDieCount.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_UpdateDieCount.FlatAppearance.BorderSize = 2;
            this.btn_UpdateDieCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UpdateDieCount.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_UpdateDieCount.ForeColor = System.Drawing.Color.Black;
            this.btn_UpdateDieCount.Location = new System.Drawing.Point(1274, 7);
            this.btn_UpdateDieCount.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_UpdateDieCount.Name = "btn_UpdateDieCount";
            this.btn_UpdateDieCount.Size = new System.Drawing.Size(185, 35);
            this.btn_UpdateDieCount.TabIndex = 520;
            this.btn_UpdateDieCount.Text = "UPDATE";
            this.btn_UpdateDieCount.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(1060, 46);
            this.label1.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label1.Size = new System.Drawing.Size(501, 32);
            this.label1.TabIndex = 519;
            this.label1.Text = "Die Layout Configuration (Index, PosX, PosY, Width, Height)";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(1061, 285);
            this.label2.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label2.Size = new System.Drawing.Size(501, 32);
            this.label2.TabIndex = 519;
            this.label2.Text = "Group Replication Configuration";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_ApplyReplication
            // 
            this.btn_ApplyReplication.BackColor = System.Drawing.Color.LightGray;
            this.btn_ApplyReplication.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_ApplyReplication.FlatAppearance.BorderSize = 2;
            this.btn_ApplyReplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ApplyReplication.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_ApplyReplication.ForeColor = System.Drawing.Color.Black;
            this.btn_ApplyReplication.Location = new System.Drawing.Point(1062, 407);
            this.btn_ApplyReplication.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_ApplyReplication.Name = "btn_ApplyReplication";
            this.btn_ApplyReplication.Size = new System.Drawing.Size(499, 35);
            this.btn_ApplyReplication.TabIndex = 520;
            this.btn_ApplyReplication.Text = "Apply Replication";
            this.btn_ApplyReplication.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DarkGray;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(1062, 325);
            this.label3.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label3.Size = new System.Drawing.Size(130, 35);
            this.label3.TabIndex = 519;
            this.label3.Text = "ROW COUNT";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VwVision_DieMap
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btn_ApplyReplication);
            this.Controls.Add(this.btn_UpdateDieCount);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label38);
            this.Controls.Add(this.btn_RemoveGroup);
            this.Controls.Add(this.btn_AddGroup);
            this.Controls.Add(this.listbox_Groups);
            this.Controls.Add(this.lbl_GroupSelection);
            this.Controls.Add(this.btn_Zoom200);
            this.Controls.Add(this.btn_Zoom150);
            this.Controls.Add(this.btn_Zoom100);
            this.Controls.Add(this.btn_ZoomReset);
            this.Controls.Add(this.lbl_ZoomLevel);
            this.Controls.Add(this.txt_RepDistY);
            this.Controls.Add(this.lbl_RepDistY);
            this.Controls.Add(this.txt_RepDistX);
            this.Controls.Add(this.lbl_RepDistX);
            this.Controls.Add(this.nud_RepCols);
            this.Controls.Add(this.lbl_RepCols);
            this.Controls.Add(this.nud_RepRows);
            this.Controls.Add(this.lbl_RepRows);
            this.Controls.Add(this.dgv_GroupSettings);
            this.Controls.Add(this.dgv_DieLayout);
            this.Controls.Add(this.nud_DieCount);
            this.Controls.Add(this.btn_LoadMap);
            this.Controls.Add(this.btn_SaveMap);
            this.Controls.Add(this.panel_DieMap);
            this.Name = "VwVision_DieMap";
            this.Size = new System.Drawing.Size(1570, 920);
            ((System.ComponentModel.ISupportInitialize)(this.nud_DieCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DieLayout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_GroupSettings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepCols)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_DieMap;
        private SwComponent.ExButton btn_SaveMap;
        private SwComponent.ExButton btn_LoadMap;
        private System.Windows.Forms.NumericUpDown nud_DieCount;
        private System.Windows.Forms.DataGridView dgv_DieLayout;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Index;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PosX;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PosY;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Width;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Height;
        private System.Windows.Forms.DataGridView dgv_GroupSettings;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_GroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SettingRepRows;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SettingRepCols;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_OffsetX;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_OffsetY;
        private SwComponent.ExLabel lbl_GroupSelection;
        private System.Windows.Forms.ListBox listbox_Groups;
        private SwComponent.ExButton btn_AddGroup;
        private SwComponent.ExButton btn_RemoveGroup;
        private SwComponent.ExLabel lbl_RepRows;
        private System.Windows.Forms.NumericUpDown nud_RepRows;
        private SwComponent.ExLabel lbl_RepCols;
        private System.Windows.Forms.NumericUpDown nud_RepCols;
        private SwComponent.ExLabel lbl_RepDistX;
        private SwComponent.ExTextBox txt_RepDistX;
        private SwComponent.ExLabel lbl_RepDistY;
        private SwComponent.ExTextBox txt_RepDistY;
        private SwComponent.ExLabel lbl_ZoomLevel;
        private SwComponent.ExButton btn_ZoomReset;
        private SwComponent.ExButton btn_Zoom100;
        private SwComponent.ExButton btn_Zoom150;
        private SwComponent.ExButton btn_Zoom200;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Button btn_UpdateDieCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Button btn_ApplyReplication;
        private System.Windows.Forms.Label label3;
    }
}

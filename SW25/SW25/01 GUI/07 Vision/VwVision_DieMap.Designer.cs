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
            this.btn_SaveMap = new SwComponent.ExButton();
            this.btn_LoadMap = new SwComponent.ExButton();

            // Die Count Configuration
            this.lbl_DieCount = new SwComponent.ExLabel();
            this.nud_DieCount = new System.Windows.Forms.NumericUpDown();
            this.btn_UpdateDieCount = new SwComponent.ExButton();

            // Die Layout Configuration
            this.lbl_DieLayout = new SwComponent.ExLabel();
            this.dgv_DieLayout = new System.Windows.Forms.DataGridView();
            this.col_Index = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PosX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_PosY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Width = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_Height = new System.Windows.Forms.DataGridViewTextBoxColumn();

            // Group Selection Configuration
            this.lbl_GroupSelection = new SwComponent.ExLabel();
            this.listbox_Groups = new System.Windows.Forms.ListBox();
            this.btn_AddGroup = new SwComponent.ExButton();
            this.btn_RemoveGroup = new SwComponent.ExButton();

            // Group Replication Configuration
            this.lbl_Replication = new SwComponent.ExLabel();
            this.lbl_RepRows = new SwComponent.ExLabel();
            this.nud_RepRows = new System.Windows.Forms.NumericUpDown();
            this.lbl_RepCols = new SwComponent.ExLabel();
            this.nud_RepCols = new System.Windows.Forms.NumericUpDown();
            this.lbl_RepDistX = new SwComponent.ExLabel();
            this.txt_RepDistX = new SwComponent.ExTextBox();
            this.lbl_RepDistY = new SwComponent.ExLabel();
            this.txt_RepDistY = new SwComponent.ExTextBox();
            this.btn_ApplyReplication = new SwComponent.ExButton();

            ((System.ComponentModel.ISupportInitialize)(this.nud_DieCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DieLayout)).BeginInit();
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
            this.panel_DieMap.Size = new System.Drawing.Size(1000, 600);
            this.panel_DieMap.TabIndex = 0;

            //
            // btn_SaveMap
            //
            this.btn_SaveMap.BackColor = System.Drawing.Color.White;
            this.btn_SaveMap.BorderColor = System.Drawing.Color.Black;
            this.btn_SaveMap.BorderWidth = 0;
            this.btn_SaveMap.CornerMode = SwComponent.CornerMode.Round;
            this.btn_SaveMap.CornerRadius = 5;
            this.btn_SaveMap.FlatAppearance.BorderSize = 0;
            this.btn_SaveMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SaveMap.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SaveMap.ForeColor = System.Drawing.Color.Black;
            this.btn_SaveMap.Location = new System.Drawing.Point(1020, 10);
            this.btn_SaveMap.Name = "btn_SaveMap";
            this.btn_SaveMap.PressColor = System.Drawing.Color.DarkGray;
            this.btn_SaveMap.Size = new System.Drawing.Size(100, 40);
            this.btn_SaveMap.TabIndex = 1;
            this.btn_SaveMap.Text = "Save";
            this.btn_SaveMap.UseVisualStyleBackColor = false;

            //
            // btn_LoadMap
            //
            this.btn_LoadMap.BackColor = System.Drawing.Color.White;
            this.btn_LoadMap.BorderColor = System.Drawing.Color.Black;
            this.btn_LoadMap.BorderWidth = 0;
            this.btn_LoadMap.CornerMode = SwComponent.CornerMode.Round;
            this.btn_LoadMap.CornerRadius = 5;
            this.btn_LoadMap.FlatAppearance.BorderSize = 0;
            this.btn_LoadMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoadMap.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_LoadMap.ForeColor = System.Drawing.Color.Black;
            this.btn_LoadMap.Location = new System.Drawing.Point(1130, 10);
            this.btn_LoadMap.Name = "btn_LoadMap";
            this.btn_LoadMap.PressColor = System.Drawing.Color.DarkGray;
            this.btn_LoadMap.Size = new System.Drawing.Size(100, 40);
            this.btn_LoadMap.TabIndex = 2;
            this.btn_LoadMap.Text = "Load";
            this.btn_LoadMap.UseVisualStyleBackColor = false;

            //
            // lbl_DieCount
            //
            this.lbl_DieCount.BackColor = System.Drawing.Color.LightBlue;
            this.lbl_DieCount.BorderColor = System.Drawing.Color.Black;
            this.lbl_DieCount.BorderWidth = 1;
            this.lbl_DieCount.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_DieCount.CornerRadius = 5;
            this.lbl_DieCount.DrawFill = true;
            this.lbl_DieCount.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DieCount.ForeColor = System.Drawing.Color.Black;
            this.lbl_DieCount.Location = new System.Drawing.Point(10, 620);
            this.lbl_DieCount.Name = "lbl_DieCount";
            this.lbl_DieCount.Size = new System.Drawing.Size(120, 30);
            this.lbl_DieCount.TabIndex = 3;
            this.lbl_DieCount.Text = "Die Count";
            this.lbl_DieCount.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // nud_DieCount
            //
            this.nud_DieCount.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.nud_DieCount.Location = new System.Drawing.Point(140, 620);
            this.nud_DieCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_DieCount.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            this.nud_DieCount.Name = "nud_DieCount";
            this.nud_DieCount.Size = new System.Drawing.Size(70, 26);
            this.nud_DieCount.TabIndex = 4;
            this.nud_DieCount.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_DieCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // btn_UpdateDieCount
            //
            this.btn_UpdateDieCount.BackColor = System.Drawing.Color.White;
            this.btn_UpdateDieCount.BorderColor = System.Drawing.Color.Black;
            this.btn_UpdateDieCount.BorderWidth = 0;
            this.btn_UpdateDieCount.CornerMode = SwComponent.CornerMode.Round;
            this.btn_UpdateDieCount.CornerRadius = 5;
            this.btn_UpdateDieCount.FlatAppearance.BorderSize = 0;
            this.btn_UpdateDieCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UpdateDieCount.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_UpdateDieCount.ForeColor = System.Drawing.Color.Black;
            this.btn_UpdateDieCount.Location = new System.Drawing.Point(220, 620);
            this.btn_UpdateDieCount.Name = "btn_UpdateDieCount";
            this.btn_UpdateDieCount.PressColor = System.Drawing.Color.DarkGray;
            this.btn_UpdateDieCount.Size = new System.Drawing.Size(80, 30);
            this.btn_UpdateDieCount.TabIndex = 5;
            this.btn_UpdateDieCount.Text = "Update";
            this.btn_UpdateDieCount.UseVisualStyleBackColor = false;

            //
            // lbl_GroupSelection
            //
            this.lbl_GroupSelection.BackColor = System.Drawing.Color.LightGreen;
            this.lbl_GroupSelection.BorderColor = System.Drawing.Color.Black;
            this.lbl_GroupSelection.BorderWidth = 1;
            this.lbl_GroupSelection.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_GroupSelection.CornerRadius = 5;
            this.lbl_GroupSelection.DrawFill = true;
            this.lbl_GroupSelection.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_GroupSelection.ForeColor = System.Drawing.Color.Black;
            this.lbl_GroupSelection.Location = new System.Drawing.Point(820, 620);
            this.lbl_GroupSelection.Name = "lbl_GroupSelection";
            this.lbl_GroupSelection.Size = new System.Drawing.Size(400, 25);
            this.lbl_GroupSelection.TabIndex = 18;
            this.lbl_GroupSelection.Text = "Group Selection";
            this.lbl_GroupSelection.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // listbox_Groups
            //
            this.listbox_Groups.BackColor = System.Drawing.Color.White;
            this.listbox_Groups.Font = new System.Drawing.Font("Arial", 9F);
            this.listbox_Groups.Location = new System.Drawing.Point(820, 655);
            this.listbox_Groups.Name = "listbox_Groups";
            this.listbox_Groups.Size = new System.Drawing.Size(235, 235);
            this.listbox_Groups.TabIndex = 19;
            this.listbox_Groups.SelectionMode = System.Windows.Forms.SelectionMode.One;

            //
            // btn_AddGroup
            //
            this.btn_AddGroup.BackColor = System.Drawing.Color.White;
            this.btn_AddGroup.BorderColor = System.Drawing.Color.Black;
            this.btn_AddGroup.BorderWidth = 0;
            this.btn_AddGroup.CornerMode = SwComponent.CornerMode.Round;
            this.btn_AddGroup.CornerRadius = 5;
            this.btn_AddGroup.FlatAppearance.BorderSize = 0;
            this.btn_AddGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AddGroup.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_AddGroup.ForeColor = System.Drawing.Color.Black;
            this.btn_AddGroup.Location = new System.Drawing.Point(1065, 655);
            this.btn_AddGroup.Name = "btn_AddGroup";
            this.btn_AddGroup.PressColor = System.Drawing.Color.DarkGray;
            this.btn_AddGroup.Size = new System.Drawing.Size(80, 30);
            this.btn_AddGroup.TabIndex = 20;
            this.btn_AddGroup.Text = "+ Add";
            this.btn_AddGroup.UseVisualStyleBackColor = false;

            //
            // btn_RemoveGroup
            //
            this.btn_RemoveGroup.BackColor = System.Drawing.Color.White;
            this.btn_RemoveGroup.BorderColor = System.Drawing.Color.Black;
            this.btn_RemoveGroup.BorderWidth = 0;
            this.btn_RemoveGroup.CornerMode = SwComponent.CornerMode.Round;
            this.btn_RemoveGroup.CornerRadius = 5;
            this.btn_RemoveGroup.FlatAppearance.BorderSize = 0;
            this.btn_RemoveGroup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RemoveGroup.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_RemoveGroup.ForeColor = System.Drawing.Color.Black;
            this.btn_RemoveGroup.Location = new System.Drawing.Point(1065, 695);
            this.btn_RemoveGroup.Name = "btn_RemoveGroup";
            this.btn_RemoveGroup.PressColor = System.Drawing.Color.DarkGray;
            this.btn_RemoveGroup.Size = new System.Drawing.Size(80, 30);
            this.btn_RemoveGroup.TabIndex = 21;
            this.btn_RemoveGroup.Text = "- Remove";
            this.btn_RemoveGroup.UseVisualStyleBackColor = false;

            //
            // lbl_DieLayout
            //
            this.lbl_DieLayout.BackColor = System.Drawing.Color.LightYellow;
            this.lbl_DieLayout.BorderColor = System.Drawing.Color.Black;
            this.lbl_DieLayout.BorderWidth = 1;
            this.lbl_DieLayout.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_DieLayout.CornerRadius = 5;
            this.lbl_DieLayout.DrawFill = true;
            this.lbl_DieLayout.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_DieLayout.ForeColor = System.Drawing.Color.Black;
            this.lbl_DieLayout.Location = new System.Drawing.Point(10, 660);
            this.lbl_DieLayout.Name = "lbl_DieLayout";
            this.lbl_DieLayout.Size = new System.Drawing.Size(500, 25);
            this.lbl_DieLayout.TabIndex = 6;
            this.lbl_DieLayout.Text = "Die Layout Configuration (Index, PosX, PosY, Width, Height)";
            this.lbl_DieLayout.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // dgv_DieLayout
            //
            this.dgv_DieLayout.AllowUserToAddRows = false;
            this.dgv_DieLayout.AllowUserToDeleteRows = false;
            this.dgv_DieLayout.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_DieLayout.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.col_Index,
                this.col_PosX,
                this.col_PosY,
                this.col_Width,
                this.col_Height});
            this.dgv_DieLayout.Font = new System.Drawing.Font("Arial", 9F);
            this.dgv_DieLayout.Location = new System.Drawing.Point(10, 690);
            this.dgv_DieLayout.Name = "dgv_DieLayout";
            this.dgv_DieLayout.RowHeadersWidth = 40;
            this.dgv_DieLayout.Size = new System.Drawing.Size(500, 200);
            this.dgv_DieLayout.TabIndex = 7;
            this.dgv_DieLayout.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_DieLayout.RowHeadersVisible = true;

            //
            // col_Index
            //
            this.col_Index.HeaderText = "Index";
            this.col_Index.Name = "col_Index";
            this.col_Index.ReadOnly = true;
            this.col_Index.Width = 60;

            //
            // col_PosX
            //
            this.col_PosX.HeaderText = "Pos X (mm)";
            this.col_PosX.Name = "col_PosX";
            this.col_PosX.Width = 80;

            //
            // col_PosY
            //
            this.col_PosY.HeaderText = "Pos Y (mm)";
            this.col_PosY.Name = "col_PosY";
            this.col_PosY.Width = 80;

            //
            // col_Width
            //
            this.col_Width.HeaderText = "Width (mm)";
            this.col_Width.Name = "col_Width";
            this.col_Width.Width = 80;

            //
            // col_Height
            //
            this.col_Height.HeaderText = "Height (mm)";
            this.col_Height.Name = "col_Height";
            this.col_Height.Width = 80;

            //
            // lbl_Replication
            //
            this.lbl_Replication.BackColor = System.Drawing.Color.LightCoral;
            this.lbl_Replication.BorderColor = System.Drawing.Color.Black;
            this.lbl_Replication.BorderWidth = 1;
            this.lbl_Replication.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Replication.CornerRadius = 5;
            this.lbl_Replication.DrawFill = true;
            this.lbl_Replication.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Replication.ForeColor = System.Drawing.Color.Black;
            this.lbl_Replication.Location = new System.Drawing.Point(530, 620);
            this.lbl_Replication.Name = "lbl_Replication";
            this.lbl_Replication.Size = new System.Drawing.Size(280, 25);
            this.lbl_Replication.TabIndex = 8;
            this.lbl_Replication.Text = "Group Replication Configuration";
            this.lbl_Replication.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // lbl_RepRows
            //
            this.lbl_RepRows.BackColor = System.Drawing.Color.LightGray;
            this.lbl_RepRows.BorderColor = System.Drawing.Color.Black;
            this.lbl_RepRows.BorderWidth = 1;
            this.lbl_RepRows.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_RepRows.CornerRadius = 5;
            this.lbl_RepRows.DrawFill = true;
            this.lbl_RepRows.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_RepRows.ForeColor = System.Drawing.Color.Black;
            this.lbl_RepRows.Location = new System.Drawing.Point(530, 655);
            this.lbl_RepRows.Name = "lbl_RepRows";
            this.lbl_RepRows.Size = new System.Drawing.Size(80, 25);
            this.lbl_RepRows.TabIndex = 9;
            this.lbl_RepRows.Text = "Row Count";
            this.lbl_RepRows.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // nud_RepRows
            //
            this.nud_RepRows.Font = new System.Drawing.Font("Arial", 9F);
            this.nud_RepRows.Location = new System.Drawing.Point(620, 655);
            this.nud_RepRows.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_RepRows.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nud_RepRows.Name = "nud_RepRows";
            this.nud_RepRows.Size = new System.Drawing.Size(60, 22);
            this.nud_RepRows.TabIndex = 10;
            this.nud_RepRows.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_RepRows.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // lbl_RepCols
            //
            this.lbl_RepCols.BackColor = System.Drawing.Color.LightGray;
            this.lbl_RepCols.BorderColor = System.Drawing.Color.Black;
            this.lbl_RepCols.BorderWidth = 1;
            this.lbl_RepCols.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_RepCols.CornerRadius = 5;
            this.lbl_RepCols.DrawFill = true;
            this.lbl_RepCols.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_RepCols.ForeColor = System.Drawing.Color.Black;
            this.lbl_RepCols.Location = new System.Drawing.Point(690, 655);
            this.lbl_RepCols.Name = "lbl_RepCols";
            this.lbl_RepCols.Size = new System.Drawing.Size(80, 25);
            this.lbl_RepCols.TabIndex = 11;
            this.lbl_RepCols.Text = "Col Count";
            this.lbl_RepCols.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // nud_RepCols
            //
            this.nud_RepCols.Font = new System.Drawing.Font("Arial", 9F);
            this.nud_RepCols.Location = new System.Drawing.Point(780, 655);
            this.nud_RepCols.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_RepCols.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.nud_RepCols.Name = "nud_RepCols";
            this.nud_RepCols.Size = new System.Drawing.Size(60, 22);
            this.nud_RepCols.TabIndex = 12;
            this.nud_RepCols.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.nud_RepCols.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // lbl_RepDistX
            //
            this.lbl_RepDistX.BackColor = System.Drawing.Color.LightGray;
            this.lbl_RepDistX.BorderColor = System.Drawing.Color.Black;
            this.lbl_RepDistX.BorderWidth = 1;
            this.lbl_RepDistX.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_RepDistX.CornerRadius = 5;
            this.lbl_RepDistX.DrawFill = true;
            this.lbl_RepDistX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_RepDistX.ForeColor = System.Drawing.Color.Black;
            this.lbl_RepDistX.Location = new System.Drawing.Point(530, 690);
            this.lbl_RepDistX.Name = "lbl_RepDistX";
            this.lbl_RepDistX.Size = new System.Drawing.Size(80, 25);
            this.lbl_RepDistX.TabIndex = 13;
            this.lbl_RepDistX.Text = "Dist X (mm)";
            this.lbl_RepDistX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // txt_RepDistX
            //
            this.txt_RepDistX.BackColor = System.Drawing.Color.White;
            this.txt_RepDistX.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.txt_RepDistX.Location = new System.Drawing.Point(620, 690);
            this.txt_RepDistX.Name = "txt_RepDistX";
            this.txt_RepDistX.Size = new System.Drawing.Size(60, 24);
            this.txt_RepDistX.TabIndex = 14;
            this.txt_RepDistX.Text = "10";
            this.txt_RepDistX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // lbl_RepDistY
            //
            this.lbl_RepDistY.BackColor = System.Drawing.Color.LightGray;
            this.lbl_RepDistY.BorderColor = System.Drawing.Color.Black;
            this.lbl_RepDistY.BorderWidth = 1;
            this.lbl_RepDistY.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_RepDistY.CornerRadius = 5;
            this.lbl_RepDistY.DrawFill = true;
            this.lbl_RepDistY.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_RepDistY.ForeColor = System.Drawing.Color.Black;
            this.lbl_RepDistY.Location = new System.Drawing.Point(690, 690);
            this.lbl_RepDistY.Name = "lbl_RepDistY";
            this.lbl_RepDistY.Size = new System.Drawing.Size(80, 25);
            this.lbl_RepDistY.TabIndex = 15;
            this.lbl_RepDistY.Text = "Dist Y (mm)";
            this.lbl_RepDistY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            //
            // txt_RepDistY
            //
            this.txt_RepDistY.BackColor = System.Drawing.Color.White;
            this.txt_RepDistY.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.txt_RepDistY.Location = new System.Drawing.Point(780, 690);
            this.txt_RepDistY.Name = "txt_RepDistY";
            this.txt_RepDistY.Size = new System.Drawing.Size(60, 24);
            this.txt_RepDistY.TabIndex = 16;
            this.txt_RepDistY.Text = "10";
            this.txt_RepDistY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;

            //
            // btn_ApplyReplication
            //
            this.btn_ApplyReplication.BackColor = System.Drawing.Color.White;
            this.btn_ApplyReplication.BorderColor = System.Drawing.Color.Black;
            this.btn_ApplyReplication.BorderWidth = 0;
            this.btn_ApplyReplication.CornerMode = SwComponent.CornerMode.Round;
            this.btn_ApplyReplication.CornerRadius = 5;
            this.btn_ApplyReplication.FlatAppearance.BorderSize = 0;
            this.btn_ApplyReplication.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ApplyReplication.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Bold);
            this.btn_ApplyReplication.ForeColor = System.Drawing.Color.Black;
            this.btn_ApplyReplication.Location = new System.Drawing.Point(530, 730);
            this.btn_ApplyReplication.Name = "btn_ApplyReplication";
            this.btn_ApplyReplication.PressColor = System.Drawing.Color.DarkGray;
            this.btn_ApplyReplication.Size = new System.Drawing.Size(280, 30);
            this.btn_ApplyReplication.TabIndex = 17;
            this.btn_ApplyReplication.Text = "Apply Replication";
            this.btn_ApplyReplication.UseVisualStyleBackColor = false;

            //
            // VwVision_DieMap
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.btn_RemoveGroup);
            this.Controls.Add(this.btn_AddGroup);
            this.Controls.Add(this.listbox_Groups);
            this.Controls.Add(this.lbl_GroupSelection);
            this.Controls.Add(this.btn_ApplyReplication);
            this.Controls.Add(this.txt_RepDistY);
            this.Controls.Add(this.lbl_RepDistY);
            this.Controls.Add(this.txt_RepDistX);
            this.Controls.Add(this.lbl_RepDistX);
            this.Controls.Add(this.nud_RepCols);
            this.Controls.Add(this.lbl_RepCols);
            this.Controls.Add(this.nud_RepRows);
            this.Controls.Add(this.lbl_RepRows);
            this.Controls.Add(this.lbl_Replication);
            this.Controls.Add(this.dgv_DieLayout);
            this.Controls.Add(this.lbl_DieLayout);
            this.Controls.Add(this.btn_UpdateDieCount);
            this.Controls.Add(this.nud_DieCount);
            this.Controls.Add(this.lbl_DieCount);
            this.Controls.Add(this.btn_LoadMap);
            this.Controls.Add(this.btn_SaveMap);
            this.Controls.Add(this.panel_DieMap);
            this.Name = "VwVision_DieMap";
            this.Size = new System.Drawing.Size(1250, 920);
            ((System.ComponentModel.ISupportInitialize)(this.nud_DieCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DieLayout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepCols)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panel_DieMap;
        private SwComponent.ExButton btn_SaveMap;
        private SwComponent.ExButton btn_LoadMap;
        private SwComponent.ExLabel lbl_DieCount;
        private System.Windows.Forms.NumericUpDown nud_DieCount;
        private SwComponent.ExButton btn_UpdateDieCount;
        private SwComponent.ExLabel lbl_DieLayout;
        private System.Windows.Forms.DataGridView dgv_DieLayout;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Index;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PosX;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PosY;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Width;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Height;
        private SwComponent.ExLabel lbl_GroupSelection;
        private System.Windows.Forms.ListBox listbox_Groups;
        private SwComponent.ExButton btn_AddGroup;
        private SwComponent.ExButton btn_RemoveGroup;
        private SwComponent.ExLabel lbl_Replication;
        private SwComponent.ExLabel lbl_RepRows;
        private System.Windows.Forms.NumericUpDown nud_RepRows;
        private SwComponent.ExLabel lbl_RepCols;
        private System.Windows.Forms.NumericUpDown nud_RepCols;
        private SwComponent.ExLabel lbl_RepDistX;
        private SwComponent.ExTextBox txt_RepDistX;
        private SwComponent.ExLabel lbl_RepDistY;
        private SwComponent.ExTextBox txt_RepDistY;
        private SwComponent.ExButton btn_ApplyReplication;
    }
}

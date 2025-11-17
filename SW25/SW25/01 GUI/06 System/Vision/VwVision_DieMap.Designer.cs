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
            this.dgv_GroupRows = new System.Windows.Forms.DataGridView();
            this.col_GroupName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SettingRepRows = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_SettingRepCols = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_OffsetX = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.col_OffsetY = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.nud_RepRows = new System.Windows.Forms.NumericUpDown();
            this.nud_RepCols = new System.Windows.Forms.NumericUpDown();
            this.label38 = new System.Windows.Forms.Label();
            this.btn_UpdateDieCount = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btn_UpdateGroupCount = new System.Windows.Forms.Button();
            this.pnl_Die = new System.Windows.Forms.Panel();
            this.dataGridView1 = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_ZoomReset = new System.Windows.Forms.Button();
            this.btn_Zoom100 = new System.Windows.Forms.Button();
            this.btn_Zoom150 = new System.Windows.Forms.Button();
            this.btn_Zoom200 = new System.Windows.Forms.Button();
            this.lbl_ZoomLevel = new SwComponent.ExLabel();
            this.listBox_DieMapFiles = new System.Windows.Forms.ListBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_LoadMap = new System.Windows.Forms.Button();
            this.btn_DeleteMap = new System.Windows.Forms.Button();
            this.btn_Refresh = new System.Windows.Forms.Button();
            this.btn_NewMap = new System.Windows.Forms.Button();
            this.btn_SaveAsMap = new System.Windows.Forms.Button();
            this.btn_SaveMap = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label_DieMapTitle = new System.Windows.Forms.Label();
            this.btn_UpdateModelCount = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.nud_ModelCount = new System.Windows.Forms.NumericUpDown();
            this.label7 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.dgv_ModelSettings = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn7 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn8 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn9 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn10 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dgv_GroupCols = new System.Windows.Forms.DataGridView();
            this.dataGridViewTextBoxColumn11 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn12 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn13 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn14 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.dataGridViewTextBoxColumn15 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.nud_DieCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DieLayout)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_GroupRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepRows)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepCols)).BeginInit();
            this.pnl_Die.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nud_ModelCount)).BeginInit();
            this.panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ModelSettings)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_GroupCols)).BeginInit();
            this.SuspendLayout();
            // 
            // panel_DieMap
            // 
            this.panel_DieMap.BackColor = System.Drawing.Color.Black;
            this.panel_DieMap.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel_DieMap.Location = new System.Drawing.Point(10, 49);
            this.panel_DieMap.Name = "panel_DieMap";
            this.panel_DieMap.Size = new System.Drawing.Size(821, 829);
            this.panel_DieMap.TabIndex = 0;
            this.panel_DieMap.Paint += new System.Windows.Forms.PaintEventHandler(this.Panel_DieMap_Paint);
            this.panel_DieMap.MouseClick += new System.Windows.Forms.MouseEventHandler(this.Panel_DieMap_MouseClick);
            this.panel_DieMap.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Panel_DieMap_MouseDown);
            this.panel_DieMap.MouseMove += new System.Windows.Forms.MouseEventHandler(this.Panel_DieMap_MouseMove);
            this.panel_DieMap.MouseUp += new System.Windows.Forms.MouseEventHandler(this.Panel_DieMap_MouseUp);
            this.panel_DieMap.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.Panel_DieMap_MouseWheel);
            this.panel_DieMap.Resize += new System.EventHandler(this.Panel_DieMap_Resize);
            // 
            // nud_DieCount
            // 
            this.nud_DieCount.Font = new System.Drawing.Font("Arial", 17F, System.Drawing.FontStyle.Bold);
            this.nud_DieCount.Location = new System.Drawing.Point(145, 3);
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
            this.nud_DieCount.ValueChanged += new System.EventHandler(this.Nud_DieCount_ValueChanged);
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
            this.dgv_DieLayout.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.dgv_DieLayout.Location = new System.Drawing.Point(11, 78);
            this.dgv_DieLayout.Name = "dgv_DieLayout";
            this.dgv_DieLayout.RowHeadersWidth = 40;
            this.dgv_DieLayout.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv_DieLayout.Size = new System.Drawing.Size(559, 183);
            this.dgv_DieLayout.TabIndex = 7;
            this.dgv_DieLayout.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_DieLayout_CellClick);
            this.dgv_DieLayout.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_DieLayout_CellValueChanged);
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
            // dgv_GroupRows
            // 
            this.dgv_GroupRows.AllowUserToAddRows = false;
            this.dgv_GroupRows.AllowUserToDeleteRows = false;
            this.dgv_GroupRows.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_GroupRows.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.col_GroupName,
            this.col_SettingRepRows,
            this.col_SettingRepCols,
            this.col_OffsetX,
            this.col_OffsetY});
            this.dgv_GroupRows.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.dgv_GroupRows.Location = new System.Drawing.Point(10, 74);
            this.dgv_GroupRows.Name = "dgv_GroupRows";
            this.dgv_GroupRows.RowHeadersWidth = 40;
            this.dgv_GroupRows.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv_GroupRows.Size = new System.Drawing.Size(278, 168);
            this.dgv_GroupRows.TabIndex = 8;
            this.dgv_GroupRows.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_GroupSettings_CellClick);
            this.dgv_GroupRows.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_GroupSettings_CellValueChanged);
            this.dgv_GroupRows.SelectionChanged += new System.EventHandler(this.Dgv_GroupSettings_SelectionChanged);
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
            this.col_SettingRepRows.HeaderText = "Dist X";
            this.col_SettingRepRows.Name = "col_SettingRepRows";
            // 
            // col_SettingRepCols
            // 
            this.col_SettingRepCols.HeaderText = "Dist Y";
            this.col_SettingRepCols.Name = "col_SettingRepCols";
            // 
            // col_OffsetX
            // 
            this.col_OffsetX.HeaderText = "Offset X";
            this.col_OffsetX.Name = "col_OffsetX";
            // 
            // col_OffsetY
            // 
            this.col_OffsetY.HeaderText = "Offset Y";
            this.col_OffsetY.Name = "col_OffsetY";
            // 
            // nud_RepRows
            // 
            this.nud_RepRows.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.nud_RepRows.Location = new System.Drawing.Point(110, 36);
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
            this.nud_RepRows.Size = new System.Drawing.Size(89, 35);
            this.nud_RepRows.TabIndex = 10;
            this.nud_RepRows.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nud_RepRows.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_RepRows.ValueChanged += new System.EventHandler(this.Nud_RepRows_ValueChanged);
            // 
            // nud_RepCols
            // 
            this.nud_RepCols.Font = new System.Drawing.Font("Arial", 18F, System.Drawing.FontStyle.Bold);
            this.nud_RepCols.Location = new System.Drawing.Point(308, 36);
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
            this.nud_RepCols.Size = new System.Drawing.Size(89, 35);
            this.nud_RepCols.TabIndex = 12;
            this.nud_RepCols.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nud_RepCols.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_RepCols.ValueChanged += new System.EventHandler(this.Nud_RepCols_ValueChanged);
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.Color.DarkGray;
            this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label38.Location = new System.Drawing.Point(12, 3);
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
            this.btn_UpdateDieCount.Location = new System.Drawing.Point(220, 2);
            this.btn_UpdateDieCount.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_UpdateDieCount.Name = "btn_UpdateDieCount";
            this.btn_UpdateDieCount.Size = new System.Drawing.Size(185, 35);
            this.btn_UpdateDieCount.TabIndex = 520;
            this.btn_UpdateDieCount.Text = "UPDATE";
            this.btn_UpdateDieCount.UseVisualStyleBackColor = false;
            this.btn_UpdateDieCount.Click += new System.EventHandler(this.Btn_UpdateDieCount_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(11, 41);
            this.label1.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label1.Size = new System.Drawing.Size(559, 32);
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
            this.label2.Location = new System.Drawing.Point(11, 2);
            this.label2.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label2.Size = new System.Drawing.Size(561, 32);
            this.label2.TabIndex = 519;
            this.label2.Text = "Group Replication Configuration";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DarkGray;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(10, 36);
            this.label3.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label3.Size = new System.Drawing.Size(97, 35);
            this.label3.TabIndex = 519;
            this.label3.Text = "ROW COUNT";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DarkGray;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(208, 36);
            this.label4.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label4.Size = new System.Drawing.Size(97, 35);
            this.label4.TabIndex = 519;
            this.label4.Text = "COL COUNT";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_UpdateGroupCount
            // 
            this.btn_UpdateGroupCount.BackColor = System.Drawing.Color.LightGray;
            this.btn_UpdateGroupCount.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_UpdateGroupCount.FlatAppearance.BorderSize = 2;
            this.btn_UpdateGroupCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UpdateGroupCount.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_UpdateGroupCount.ForeColor = System.Drawing.Color.Black;
            this.btn_UpdateGroupCount.Location = new System.Drawing.Point(398, 36);
            this.btn_UpdateGroupCount.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_UpdateGroupCount.Name = "btn_UpdateGroupCount";
            this.btn_UpdateGroupCount.Size = new System.Drawing.Size(174, 35);
            this.btn_UpdateGroupCount.TabIndex = 520;
            this.btn_UpdateGroupCount.Text = "UPDATE";
            this.btn_UpdateGroupCount.UseVisualStyleBackColor = false;
            this.btn_UpdateGroupCount.Click += new System.EventHandler(this.Btn_UpdateGroupCount_Click);
            // 
            // pnl_Die
            // 
            this.pnl_Die.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Die.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Die.Controls.Add(this.dataGridView1);
            this.pnl_Die.Controls.Add(this.label38);
            this.pnl_Die.Controls.Add(this.nud_DieCount);
            this.pnl_Die.Controls.Add(this.btn_UpdateDieCount);
            this.pnl_Die.Controls.Add(this.label1);
            this.pnl_Die.Controls.Add(this.dgv_DieLayout);
            this.pnl_Die.Location = new System.Drawing.Point(833, 201);
            this.pnl_Die.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.pnl_Die.Name = "pnl_Die";
            this.pnl_Die.Size = new System.Drawing.Size(587, 266);
            this.pnl_Die.TabIndex = 521;
            // 
            // dataGridView1
            // 
            this.dataGridView1.AllowUserToAddRows = false;
            this.dataGridView1.AllowUserToDeleteRows = false;
            this.dataGridView1.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dataGridView1.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn1,
            this.dataGridViewTextBoxColumn2,
            this.dataGridViewTextBoxColumn3,
            this.dataGridViewTextBoxColumn4,
            this.dataGridViewTextBoxColumn5});
            this.dataGridView1.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.dataGridView1.Location = new System.Drawing.Point(11, -64);
            this.dataGridView1.Name = "dataGridView1";
            this.dataGridView1.RowHeadersWidth = 40;
            this.dataGridView1.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dataGridView1.Size = new System.Drawing.Size(562, 50);
            this.dataGridView1.TabIndex = 8;
            this.dataGridView1.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_GroupSettings_CellClick);
            this.dataGridView1.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_GroupSettings_CellValueChanged);
            this.dataGridView1.SelectionChanged += new System.EventHandler(this.Dgv_GroupSettings_SelectionChanged);
            // 
            // dataGridViewTextBoxColumn1
            // 
            this.dataGridViewTextBoxColumn1.HeaderText = "Group";
            this.dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            this.dataGridViewTextBoxColumn1.ReadOnly = true;
            this.dataGridViewTextBoxColumn1.Width = 80;
            // 
            // dataGridViewTextBoxColumn2
            // 
            this.dataGridViewTextBoxColumn2.HeaderText = "Dist X";
            this.dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // dataGridViewTextBoxColumn3
            // 
            this.dataGridViewTextBoxColumn3.HeaderText = "Dist Y";
            this.dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // dataGridViewTextBoxColumn4
            // 
            this.dataGridViewTextBoxColumn4.HeaderText = "Offset X";
            this.dataGridViewTextBoxColumn4.Name = "dataGridViewTextBoxColumn4";
            // 
            // dataGridViewTextBoxColumn5
            // 
            this.dataGridViewTextBoxColumn5.HeaderText = "Offset Y";
            this.dataGridViewTextBoxColumn5.Name = "dataGridViewTextBoxColumn5";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.btn_UpdateGroupCount);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.nud_RepRows);
            this.panel1.Controls.Add(this.dgv_GroupCols);
            this.panel1.Controls.Add(this.dgv_GroupRows);
            this.panel1.Controls.Add(this.nud_RepCols);
            this.panel1.Location = new System.Drawing.Point(833, 467);
            this.panel1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(589, 247);
            this.panel1.TabIndex = 522;
            // 
            // btn_ZoomReset
            // 
            this.btn_ZoomReset.BackColor = System.Drawing.Color.LightGray;
            this.btn_ZoomReset.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_ZoomReset.FlatAppearance.BorderSize = 2;
            this.btn_ZoomReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ZoomReset.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_ZoomReset.ForeColor = System.Drawing.Color.Black;
            this.btn_ZoomReset.Location = new System.Drawing.Point(442, 882);
            this.btn_ZoomReset.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_ZoomReset.Name = "btn_ZoomReset";
            this.btn_ZoomReset.Size = new System.Drawing.Size(148, 35);
            this.btn_ZoomReset.TabIndex = 520;
            this.btn_ZoomReset.Text = "RESET ZOOM";
            this.btn_ZoomReset.UseVisualStyleBackColor = false;
            this.btn_ZoomReset.Click += new System.EventHandler(this.Btn_ZoomReset_Click);
            // 
            // btn_Zoom100
            // 
            this.btn_Zoom100.BackColor = System.Drawing.Color.LightGray;
            this.btn_Zoom100.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Zoom100.FlatAppearance.BorderSize = 2;
            this.btn_Zoom100.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Zoom100.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Zoom100.ForeColor = System.Drawing.Color.Black;
            this.btn_Zoom100.Location = new System.Drawing.Point(170, 882);
            this.btn_Zoom100.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Zoom100.Name = "btn_Zoom100";
            this.btn_Zoom100.Size = new System.Drawing.Size(87, 35);
            this.btn_Zoom100.TabIndex = 520;
            this.btn_Zoom100.Text = "100%";
            this.btn_Zoom100.UseVisualStyleBackColor = false;
            this.btn_Zoom100.Click += new System.EventHandler(this.Btn_Zoom100_Click);
            // 
            // btn_Zoom150
            // 
            this.btn_Zoom150.BackColor = System.Drawing.Color.LightGray;
            this.btn_Zoom150.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Zoom150.FlatAppearance.BorderSize = 2;
            this.btn_Zoom150.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Zoom150.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Zoom150.ForeColor = System.Drawing.Color.Black;
            this.btn_Zoom150.Location = new System.Drawing.Point(260, 882);
            this.btn_Zoom150.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Zoom150.Name = "btn_Zoom150";
            this.btn_Zoom150.Size = new System.Drawing.Size(87, 35);
            this.btn_Zoom150.TabIndex = 520;
            this.btn_Zoom150.Text = "150%";
            this.btn_Zoom150.UseVisualStyleBackColor = false;
            this.btn_Zoom150.Click += new System.EventHandler(this.Btn_Zoom150_Click);
            // 
            // btn_Zoom200
            // 
            this.btn_Zoom200.BackColor = System.Drawing.Color.LightGray;
            this.btn_Zoom200.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Zoom200.FlatAppearance.BorderSize = 2;
            this.btn_Zoom200.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Zoom200.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Zoom200.ForeColor = System.Drawing.Color.Black;
            this.btn_Zoom200.Location = new System.Drawing.Point(351, 882);
            this.btn_Zoom200.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Zoom200.Name = "btn_Zoom200";
            this.btn_Zoom200.Size = new System.Drawing.Size(87, 35);
            this.btn_Zoom200.TabIndex = 520;
            this.btn_Zoom200.Text = "200%";
            this.btn_Zoom200.UseVisualStyleBackColor = false;
            this.btn_Zoom200.Click += new System.EventHandler(this.Btn_Zoom200_Click);
            // 
            // lbl_ZoomLevel
            // 
            this.lbl_ZoomLevel.AutoSize = true;
            this.lbl_ZoomLevel.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_ZoomLevel.BorderColor = System.Drawing.Color.Black;
            this.lbl_ZoomLevel.BorderWidth = 1;
            this.lbl_ZoomLevel.CornerMode = SwComponent.CornerMode.None;
            this.lbl_ZoomLevel.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_ZoomLevel.CornerRadius = 7;
            this.lbl_ZoomLevel.DrawFill = true;
            this.lbl_ZoomLevel.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.lbl_ZoomLevel.Font = new System.Drawing.Font("Arial", 17F, System.Drawing.FontStyle.Bold);
            this.lbl_ZoomLevel.ForeColor = System.Drawing.Color.Black;
            this.lbl_ZoomLevel.Location = new System.Drawing.Point(14, 886);
            this.lbl_ZoomLevel.Name = "lbl_ZoomLevel";
            this.lbl_ZoomLevel.Size = new System.Drawing.Size(142, 27);
            this.lbl_ZoomLevel.TabIndex = 18;
            this.lbl_ZoomLevel.Text = "Zoom: 100%";
            // 
            // listBox_DieMapFiles
            // 
            this.listBox_DieMapFiles.BackColor = System.Drawing.Color.White;
            this.listBox_DieMapFiles.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.listBox_DieMapFiles.Font = new System.Drawing.Font("Arial", 10F);
            this.listBox_DieMapFiles.FormattingEnabled = true;
            this.listBox_DieMapFiles.ItemHeight = 16;
            this.listBox_DieMapFiles.Location = new System.Drawing.Point(12, 42);
            this.listBox_DieMapFiles.Name = "listBox_DieMapFiles";
            this.listBox_DieMapFiles.Size = new System.Drawing.Size(257, 146);
            this.listBox_DieMapFiles.TabIndex = 0;
            this.listBox_DieMapFiles.DoubleClick += new System.EventHandler(this.ListBox_DieMapFiles_DoubleClick);
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.btn_LoadMap);
            this.panel2.Controls.Add(this.btn_DeleteMap);
            this.panel2.Controls.Add(this.btn_Refresh);
            this.panel2.Controls.Add(this.btn_NewMap);
            this.panel2.Controls.Add(this.btn_SaveAsMap);
            this.panel2.Controls.Add(this.btn_SaveMap);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.listBox_DieMapFiles);
            this.panel2.Location = new System.Drawing.Point(834, 717);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(588, 201);
            this.panel2.TabIndex = 523;
            // 
            // btn_LoadMap
            // 
            this.btn_LoadMap.BackColor = System.Drawing.Color.LightGray;
            this.btn_LoadMap.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_LoadMap.FlatAppearance.BorderSize = 2;
            this.btn_LoadMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoadMap.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_LoadMap.ForeColor = System.Drawing.Color.Black;
            this.btn_LoadMap.Location = new System.Drawing.Point(282, 42);
            this.btn_LoadMap.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_LoadMap.Name = "btn_LoadMap";
            this.btn_LoadMap.Size = new System.Drawing.Size(145, 45);
            this.btn_LoadMap.TabIndex = 520;
            this.btn_LoadMap.Text = "LOAD";
            this.btn_LoadMap.UseVisualStyleBackColor = false;
            this.btn_LoadMap.Click += new System.EventHandler(this.Btn_LoadMap_Click);
            // 
            // btn_DeleteMap
            // 
            this.btn_DeleteMap.BackColor = System.Drawing.Color.LightGray;
            this.btn_DeleteMap.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_DeleteMap.FlatAppearance.BorderSize = 2;
            this.btn_DeleteMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DeleteMap.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_DeleteMap.ForeColor = System.Drawing.Color.Black;
            this.btn_DeleteMap.Location = new System.Drawing.Point(430, 143);
            this.btn_DeleteMap.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_DeleteMap.Name = "btn_DeleteMap";
            this.btn_DeleteMap.Size = new System.Drawing.Size(141, 45);
            this.btn_DeleteMap.TabIndex = 520;
            this.btn_DeleteMap.Text = "Delete";
            this.btn_DeleteMap.UseVisualStyleBackColor = false;
            this.btn_DeleteMap.Click += new System.EventHandler(this.Btn_DeleteFile_Click);
            // 
            // btn_Refresh
            // 
            this.btn_Refresh.BackColor = System.Drawing.Color.LightGray;
            this.btn_Refresh.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Refresh.FlatAppearance.BorderSize = 2;
            this.btn_Refresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Refresh.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Refresh.ForeColor = System.Drawing.Color.Black;
            this.btn_Refresh.Location = new System.Drawing.Point(282, 143);
            this.btn_Refresh.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Refresh.Name = "btn_Refresh";
            this.btn_Refresh.Size = new System.Drawing.Size(145, 45);
            this.btn_Refresh.TabIndex = 520;
            this.btn_Refresh.Text = "Refresh";
            this.btn_Refresh.UseVisualStyleBackColor = false;
            this.btn_Refresh.Click += new System.EventHandler(this.Btn_RefreshList_Click);
            // 
            // btn_NewMap
            // 
            this.btn_NewMap.BackColor = System.Drawing.Color.LightGray;
            this.btn_NewMap.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_NewMap.FlatAppearance.BorderSize = 2;
            this.btn_NewMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_NewMap.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_NewMap.ForeColor = System.Drawing.Color.Black;
            this.btn_NewMap.Location = new System.Drawing.Point(282, 92);
            this.btn_NewMap.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_NewMap.Name = "btn_NewMap";
            this.btn_NewMap.Size = new System.Drawing.Size(145, 45);
            this.btn_NewMap.TabIndex = 520;
            this.btn_NewMap.Text = "New";
            this.btn_NewMap.UseVisualStyleBackColor = false;
            this.btn_NewMap.Click += new System.EventHandler(this.Btn_NewMap_Click);
            // 
            // btn_SaveAsMap
            // 
            this.btn_SaveAsMap.BackColor = System.Drawing.Color.LightGray;
            this.btn_SaveAsMap.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_SaveAsMap.FlatAppearance.BorderSize = 2;
            this.btn_SaveAsMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SaveAsMap.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_SaveAsMap.ForeColor = System.Drawing.Color.Black;
            this.btn_SaveAsMap.Location = new System.Drawing.Point(429, 92);
            this.btn_SaveAsMap.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_SaveAsMap.Name = "btn_SaveAsMap";
            this.btn_SaveAsMap.Size = new System.Drawing.Size(143, 45);
            this.btn_SaveAsMap.TabIndex = 520;
            this.btn_SaveAsMap.Text = "SaveAs";
            this.btn_SaveAsMap.UseVisualStyleBackColor = false;
            this.btn_SaveAsMap.Click += new System.EventHandler(this.Btn_SaveAsMap_Click);
            // 
            // btn_SaveMap
            // 
            this.btn_SaveMap.BackColor = System.Drawing.Color.LightGray;
            this.btn_SaveMap.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_SaveMap.FlatAppearance.BorderSize = 2;
            this.btn_SaveMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SaveMap.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_SaveMap.ForeColor = System.Drawing.Color.Black;
            this.btn_SaveMap.Location = new System.Drawing.Point(428, 42);
            this.btn_SaveMap.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_SaveMap.Name = "btn_SaveMap";
            this.btn_SaveMap.Size = new System.Drawing.Size(145, 45);
            this.btn_SaveMap.TabIndex = 520;
            this.btn_SaveMap.Text = "SAVE";
            this.btn_SaveMap.UseVisualStyleBackColor = false;
            this.btn_SaveMap.Click += new System.EventHandler(this.Btn_SaveMap_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DimGray;
            this.label5.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(10, 7);
            this.label5.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label5.Size = new System.Drawing.Size(561, 32);
            this.label5.TabIndex = 520;
            this.label5.Text = "FILE MANAGEMENT";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label_DieMapTitle
            // 
            this.label_DieMapTitle.BackColor = System.Drawing.Color.DarkGray;
            this.label_DieMapTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label_DieMapTitle.ForeColor = System.Drawing.Color.Black;
            this.label_DieMapTitle.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label_DieMapTitle.Location = new System.Drawing.Point(10, 11);
            this.label_DieMapTitle.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label_DieMapTitle.Name = "label_DieMapTitle";
            this.label_DieMapTitle.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label_DieMapTitle.Size = new System.Drawing.Size(821, 35);
            this.label_DieMapTitle.TabIndex = 519;
            this.label_DieMapTitle.Text = "-";
            this.label_DieMapTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_UpdateModelCount
            // 
            this.btn_UpdateModelCount.BackColor = System.Drawing.Color.LightGray;
            this.btn_UpdateModelCount.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_UpdateModelCount.FlatAppearance.BorderSize = 2;
            this.btn_UpdateModelCount.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_UpdateModelCount.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_UpdateModelCount.ForeColor = System.Drawing.Color.Black;
            this.btn_UpdateModelCount.Location = new System.Drawing.Point(221, 34);
            this.btn_UpdateModelCount.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_UpdateModelCount.Name = "btn_UpdateModelCount";
            this.btn_UpdateModelCount.Size = new System.Drawing.Size(185, 35);
            this.btn_UpdateModelCount.TabIndex = 520;
            this.btn_UpdateModelCount.Text = "UPDATE";
            this.btn_UpdateModelCount.UseVisualStyleBackColor = false;
            this.btn_UpdateModelCount.Click += new System.EventHandler(this.Btn_UpdateModelCount_Click);
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.DimGray;
            this.label6.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(12, 0);
            this.label6.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label6.Size = new System.Drawing.Size(561, 32);
            this.label6.TabIndex = 520;
            this.label6.Text = "Model Configuration";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // nud_ModelCount
            // 
            this.nud_ModelCount.Font = new System.Drawing.Font("Arial", 17F, System.Drawing.FontStyle.Bold);
            this.nud_ModelCount.Location = new System.Drawing.Point(146, 35);
            this.nud_ModelCount.Maximum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.nud_ModelCount.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_ModelCount.Name = "nud_ModelCount";
            this.nud_ModelCount.Size = new System.Drawing.Size(70, 34);
            this.nud_ModelCount.TabIndex = 4;
            this.nud_ModelCount.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.nud_ModelCount.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nud_ModelCount.ValueChanged += new System.EventHandler(this.Nud_DieCount_ValueChanged);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DarkGray;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(13, 35);
            this.label7.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label7.Size = new System.Drawing.Size(130, 35);
            this.label7.TabIndex = 519;
            this.label7.Text = "Model Count";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.dgv_ModelSettings);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this.nud_ModelCount);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this.btn_UpdateModelCount);
            this.panel3.Location = new System.Drawing.Point(834, 11);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(588, 188);
            this.panel3.TabIndex = 523;
            // 
            // dgv_ModelSettings
            // 
            this.dgv_ModelSettings.AllowUserToAddRows = false;
            this.dgv_ModelSettings.AllowUserToDeleteRows = false;
            this.dgv_ModelSettings.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_ModelSettings.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn6,
            this.dataGridViewTextBoxColumn7,
            this.dataGridViewTextBoxColumn8,
            this.dataGridViewTextBoxColumn9,
            this.dataGridViewTextBoxColumn10});
            this.dgv_ModelSettings.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.dgv_ModelSettings.Location = new System.Drawing.Point(12, 74);
            this.dgv_ModelSettings.Name = "dgv_ModelSettings";
            this.dgv_ModelSettings.RowHeadersWidth = 40;
            this.dgv_ModelSettings.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv_ModelSettings.Size = new System.Drawing.Size(562, 111);
            this.dgv_ModelSettings.TabIndex = 521;
            this.dgv_ModelSettings.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_ModelSettings_CellClick);
            // 
            // dataGridViewTextBoxColumn6
            // 
            this.dataGridViewTextBoxColumn6.HeaderText = "Group";
            this.dataGridViewTextBoxColumn6.Name = "dataGridViewTextBoxColumn6";
            this.dataGridViewTextBoxColumn6.ReadOnly = true;
            this.dataGridViewTextBoxColumn6.Width = 80;
            // 
            // dataGridViewTextBoxColumn7
            // 
            this.dataGridViewTextBoxColumn7.HeaderText = "Dist X";
            this.dataGridViewTextBoxColumn7.Name = "dataGridViewTextBoxColumn7";
            // 
            // dataGridViewTextBoxColumn8
            // 
            this.dataGridViewTextBoxColumn8.HeaderText = "Dist Y";
            this.dataGridViewTextBoxColumn8.Name = "dataGridViewTextBoxColumn8";
            // 
            // dataGridViewTextBoxColumn9
            // 
            this.dataGridViewTextBoxColumn9.HeaderText = "Offset X";
            this.dataGridViewTextBoxColumn9.Name = "dataGridViewTextBoxColumn9";
            // 
            // dataGridViewTextBoxColumn10
            // 
            this.dataGridViewTextBoxColumn10.HeaderText = "Offset Y";
            this.dataGridViewTextBoxColumn10.Name = "dataGridViewTextBoxColumn10";
            // 
            // dgv_GroupCols
            // 
            this.dgv_GroupCols.AllowUserToAddRows = false;
            this.dgv_GroupCols.AllowUserToDeleteRows = false;
            this.dgv_GroupCols.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_GroupCols.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.dataGridViewTextBoxColumn11,
            this.dataGridViewTextBoxColumn12,
            this.dataGridViewTextBoxColumn13,
            this.dataGridViewTextBoxColumn14,
            this.dataGridViewTextBoxColumn15});
            this.dgv_GroupCols.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.dgv_GroupCols.Location = new System.Drawing.Point(292, 74);
            this.dgv_GroupCols.Name = "dgv_GroupCols";
            this.dgv_GroupCols.RowHeadersWidth = 40;
            this.dgv_GroupCols.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.CellSelect;
            this.dgv_GroupCols.Size = new System.Drawing.Size(278, 168);
            this.dgv_GroupCols.TabIndex = 8;
            this.dgv_GroupCols.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_GroupSettings_CellClick);
            this.dgv_GroupCols.CellValueChanged += new System.Windows.Forms.DataGridViewCellEventHandler(this.Dgv_GroupSettings_CellValueChanged);
            this.dgv_GroupCols.SelectionChanged += new System.EventHandler(this.Dgv_GroupSettings_SelectionChanged);
            // 
            // dataGridViewTextBoxColumn11
            // 
            this.dataGridViewTextBoxColumn11.HeaderText = "Group";
            this.dataGridViewTextBoxColumn11.Name = "dataGridViewTextBoxColumn11";
            this.dataGridViewTextBoxColumn11.ReadOnly = true;
            this.dataGridViewTextBoxColumn11.Width = 80;
            // 
            // dataGridViewTextBoxColumn12
            // 
            this.dataGridViewTextBoxColumn12.HeaderText = "Dist X";
            this.dataGridViewTextBoxColumn12.Name = "dataGridViewTextBoxColumn12";
            // 
            // dataGridViewTextBoxColumn13
            // 
            this.dataGridViewTextBoxColumn13.HeaderText = "Dist Y";
            this.dataGridViewTextBoxColumn13.Name = "dataGridViewTextBoxColumn13";
            // 
            // dataGridViewTextBoxColumn14
            // 
            this.dataGridViewTextBoxColumn14.HeaderText = "Offset X";
            this.dataGridViewTextBoxColumn14.Name = "dataGridViewTextBoxColumn14";
            // 
            // dataGridViewTextBoxColumn15
            // 
            this.dataGridViewTextBoxColumn15.HeaderText = "Offset Y";
            this.dataGridViewTextBoxColumn15.Name = "dataGridViewTextBoxColumn15";
            // 
            // VwVision_DieMap
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.label_DieMapTitle);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btn_Zoom200);
            this.Controls.Add(this.btn_Zoom150);
            this.Controls.Add(this.btn_Zoom100);
            this.Controls.Add(this.btn_ZoomReset);
            this.Controls.Add(this.lbl_ZoomLevel);
            this.Controls.Add(this.panel_DieMap);
            this.Controls.Add(this.pnl_Die);
            this.Controls.Add(this.panel1);
            this.Name = "VwVision_DieMap";
            this.Size = new System.Drawing.Size(1450, 920);
            ((System.ComponentModel.ISupportInitialize)(this.nud_DieCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_DieLayout)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_GroupRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepRows)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nud_RepCols)).EndInit();
            this.pnl_Die.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dataGridView1)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nud_ModelCount)).EndInit();
            this.panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_ModelSettings)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_GroupCols)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel panel_DieMap;
        private System.Windows.Forms.NumericUpDown nud_DieCount;
        private System.Windows.Forms.DataGridView dgv_DieLayout;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Index;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PosX;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_PosY;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Width;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_Height;
        private System.Windows.Forms.DataGridView dgv_GroupRows;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_GroupName;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SettingRepRows;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_SettingRepCols;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_OffsetX;
        private System.Windows.Forms.DataGridViewTextBoxColumn col_OffsetY;
        private System.Windows.Forms.NumericUpDown nud_RepRows;
        private System.Windows.Forms.NumericUpDown nud_RepCols;
        private SwComponent.ExLabel lbl_ZoomLevel;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Button btn_UpdateDieCount;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Button btn_UpdateGroupCount;
        private System.Windows.Forms.Panel pnl_Die;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_ZoomReset;
        private System.Windows.Forms.Button btn_Zoom100;
        private System.Windows.Forms.Button btn_Zoom150;
        private System.Windows.Forms.Button btn_Zoom200;
        private System.Windows.Forms.ListBox listBox_DieMapFiles;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_LoadMap;
        private System.Windows.Forms.Button btn_SaveMap;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btn_NewMap;
        private System.Windows.Forms.Button btn_SaveAsMap;
        private System.Windows.Forms.Button btn_DeleteMap;
        private System.Windows.Forms.Button btn_Refresh;
        private System.Windows.Forms.Label label_DieMapTitle;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn4;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn5;
        private System.Windows.Forms.Button btn_UpdateModelCount;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.NumericUpDown nud_ModelCount;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgv_ModelSettings;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn6;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn7;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn8;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn9;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn10;
        private System.Windows.Forms.DataGridView dgv_GroupCols;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn11;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn12;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn13;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn14;
        private System.Windows.Forms.DataGridViewTextBoxColumn dataGridViewTextBoxColumn15;
    }
}

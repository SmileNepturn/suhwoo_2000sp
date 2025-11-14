namespace SW25.GUI
{
    partial class VwVision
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
            Release();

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
            this.pnl_View = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.rdb_DieMap = new System.Windows.Forms.RadioButton();
            this.rdb_Result = new System.Windows.Forms.RadioButton();
            this.rdb_Lighting = new System.Windows.Forms.RadioButton();
            this.rdb_Keyence = new System.Windows.Forms.RadioButton();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(134, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1570, 920);
            this.pnl_View.TabIndex = 1;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.AntiqueWhite;
            this.flowLayoutPanel1.Controls.Add(this.rdb_DieMap);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Result);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Lighting);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Keyence);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(123, 920);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // rdb_DieMap
            // 
            this.rdb_DieMap.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_DieMap.BackColor = System.Drawing.Color.DimGray;
            this.rdb_DieMap.Checked = true;
            this.rdb_DieMap.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_DieMap.FlatAppearance.BorderSize = 0;
            this.rdb_DieMap.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_DieMap.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_DieMap.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_DieMap.ForeColor = System.Drawing.Color.Black;
            this.rdb_DieMap.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_DieMap.Location = new System.Drawing.Point(0, 0);
            this.rdb_DieMap.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_DieMap.Name = "rdb_DieMap";
            this.rdb_DieMap.Size = new System.Drawing.Size(120, 85);
            this.rdb_DieMap.TabIndex = 193;
            this.rdb_DieMap.TabStop = true;
            this.rdb_DieMap.Text = "DIE MAP";
            this.rdb_DieMap.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_DieMap.UseVisualStyleBackColor = false;
            this.rdb_DieMap.CheckedChanged += new System.EventHandler(this.rdb_Tab_CheckedChanged);
            // 
            // rdb_Result
            // 
            this.rdb_Result.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Result.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Result.Checked = true;
            this.rdb_Result.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Result.FlatAppearance.BorderSize = 0;
            this.rdb_Result.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Result.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Result.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Result.ForeColor = System.Drawing.Color.Black;
            this.rdb_Result.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Result.Location = new System.Drawing.Point(0, 87);
            this.rdb_Result.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Result.Name = "rdb_Result";
            this.rdb_Result.Size = new System.Drawing.Size(120, 85);
            this.rdb_Result.TabIndex = 193;
            this.rdb_Result.TabStop = true;
            this.rdb_Result.Text = "RESULT";
            this.rdb_Result.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Result.UseVisualStyleBackColor = false;
            this.rdb_Result.CheckedChanged += new System.EventHandler(this.rdb_Tab_CheckedChanged);
            // 
            // rdb_Lighting
            // 
            this.rdb_Lighting.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Lighting.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Lighting.Checked = true;
            this.rdb_Lighting.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Lighting.FlatAppearance.BorderSize = 0;
            this.rdb_Lighting.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Lighting.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Lighting.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Lighting.ForeColor = System.Drawing.Color.Black;
            this.rdb_Lighting.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Lighting.Location = new System.Drawing.Point(0, 174);
            this.rdb_Lighting.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Lighting.Name = "rdb_Lighting";
            this.rdb_Lighting.Size = new System.Drawing.Size(120, 85);
            this.rdb_Lighting.TabIndex = 193;
            this.rdb_Lighting.TabStop = true;
            this.rdb_Lighting.Text = "LIGHTING";
            this.rdb_Lighting.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Lighting.UseVisualStyleBackColor = false;
            this.rdb_Lighting.CheckedChanged += new System.EventHandler(this.rdb_Tab_CheckedChanged);
            // 
            // rdb_Keyence
            // 
            this.rdb_Keyence.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Keyence.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Keyence.Checked = true;
            this.rdb_Keyence.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Keyence.FlatAppearance.BorderSize = 0;
            this.rdb_Keyence.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Keyence.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Keyence.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Keyence.ForeColor = System.Drawing.Color.Black;
            this.rdb_Keyence.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Keyence.Location = new System.Drawing.Point(0, 261);
            this.rdb_Keyence.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Keyence.Name = "rdb_Keyence";
            this.rdb_Keyence.Size = new System.Drawing.Size(120, 85);
            this.rdb_Keyence.TabIndex = 193;
            this.rdb_Keyence.TabStop = true;
            this.rdb_Keyence.Text = "KEYENCE";
            this.rdb_Keyence.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Keyence.UseVisualStyleBackColor = false;
            this.rdb_Keyence.CheckedChanged += new System.EventHandler(this.rdb_Tab_CheckedChanged);
            // 
            // VwVision
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "VwVision";
            this.Size = new System.Drawing.Size(1570, 920);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.RadioButton rdb_Lighting;
        private System.Windows.Forms.RadioButton rdb_Keyence;
        private System.Windows.Forms.RadioButton rdb_DieMap;
        private System.Windows.Forms.RadioButton rdb_Result;
    }
}

namespace SW25.GUI
{
    partial class VwManual_TableSet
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.rdb_Stage2 = new System.Windows.Forms.RadioButton();
            this.rdb_Stage1 = new System.Windows.Forms.RadioButton();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.pnl_View);
            this.panel1.Location = new System.Drawing.Point(130, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1430, 900);
            this.panel1.TabIndex = 196;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(10, 10);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1410, 880);
            this.pnl_View.TabIndex = 192;
            // 
            // rdb_Stage2
            // 
            this.rdb_Stage2.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage2.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Stage2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage2.FlatAppearance.BorderSize = 0;
            this.rdb_Stage2.FlatAppearance.CheckedBackColor = System.Drawing.Color.Aqua;
            this.rdb_Stage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage2.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage2.Location = new System.Drawing.Point(11, 159);
            this.rdb_Stage2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Stage2.Name = "rdb_Stage2";
            this.rdb_Stage2.Size = new System.Drawing.Size(120, 85);
            this.rdb_Stage2.TabIndex = 194;
            this.rdb_Stage2.Tag = "2";
            this.rdb_Stage2.Text = "Stage2";
            this.rdb_Stage2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage2.UseVisualStyleBackColor = false;
            this.rdb_Stage2.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Stage1
            // 
            this.rdb_Stage1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage1.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Stage1.Checked = true;
            this.rdb_Stage1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage1.FlatAppearance.BorderSize = 0;
            this.rdb_Stage1.FlatAppearance.CheckedBackColor = System.Drawing.Color.Aqua;
            this.rdb_Stage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage1.Location = new System.Drawing.Point(11, 72);
            this.rdb_Stage1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Stage1.Name = "rdb_Stage1";
            this.rdb_Stage1.Size = new System.Drawing.Size(120, 85);
            this.rdb_Stage1.TabIndex = 193;
            this.rdb_Stage1.TabStop = true;
            this.rdb_Stage1.Tag = "1";
            this.rdb_Stage1.Text = "Stage1";
            this.rdb_Stage1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage1.UseVisualStyleBackColor = false;
            this.rdb_Stage1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.lbl_Name.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.lbl_Name.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.Location = new System.Drawing.Point(11, 10);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(120, 60);
            this.lbl_Name.TabIndex = 453;
            this.lbl_Name.Text = "TABLE";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwManual_TableSet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.lbl_Name);
            this.Controls.Add(this.rdb_Stage1);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.rdb_Stage2);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "VwManual_TableSet";
            this.Size = new System.Drawing.Size(1570, 920);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.RadioButton rdb_Stage2;
        private System.Windows.Forms.RadioButton rdb_Stage1;
        private System.Windows.Forms.Label lbl_Name;
    }
}


namespace SW25.GUI.OptionUI
{
    partial class VwSett_OptMea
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.rdb_Gen = new System.Windows.Forms.RadioButton();
            this.rdb_Lsr = new System.Windows.Forms.RadioButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.pnl_View);
            this.panel1.Location = new System.Drawing.Point(120, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1540, 900);
            this.panel1.TabIndex = 194;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(10, 10);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1520, 880);
            this.pnl_View.TabIndex = 192;
            // 
            // rdb_Gen
            // 
            this.rdb_Gen.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Gen.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Gen.Checked = true;
            this.rdb_Gen.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Gen.FlatAppearance.BorderSize = 0;
            this.rdb_Gen.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Gen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Gen.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Gen.ForeColor = System.Drawing.Color.Black;
            this.rdb_Gen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Gen.Location = new System.Drawing.Point(0, 0);
            this.rdb_Gen.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Gen.Name = "rdb_Gen";
            this.rdb_Gen.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Gen.Size = new System.Drawing.Size(120, 85);
            this.rdb_Gen.TabIndex = 192;
            this.rdb_Gen.TabStop = true;
            this.rdb_Gen.Tag = "1";
            this.rdb_Gen.Text = "GENERAL";
            this.rdb_Gen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Gen.UseVisualStyleBackColor = false;
            this.rdb_Gen.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Lsr
            // 
            this.rdb_Lsr.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Lsr.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Lsr.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Lsr.FlatAppearance.BorderSize = 0;
            this.rdb_Lsr.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Lsr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Lsr.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Lsr.ForeColor = System.Drawing.Color.Black;
            this.rdb_Lsr.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Lsr.Location = new System.Drawing.Point(0, 105);
            this.rdb_Lsr.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Lsr.Name = "rdb_Lsr";
            this.rdb_Lsr.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Lsr.Size = new System.Drawing.Size(120, 85);
            this.rdb_Lsr.TabIndex = 193;
            this.rdb_Lsr.Tag = "1";
            this.rdb_Lsr.Text = "LASER";
            this.rdb_Lsr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Lsr.UseVisualStyleBackColor = false;
            this.rdb_Lsr.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.rdb_Gen);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Lsr);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(120, 900);
            this.flowLayoutPanel1.TabIndex = 0;
            // 
            // VwSett_OptMea
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSett_OptMea";
            this.Size = new System.Drawing.Size(1660, 900);
            this.panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.RadioButton rdb_Gen;
        private System.Windows.Forms.RadioButton rdb_Lsr;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}


namespace SW25.GUI.PositionUI
{
    partial class VwSett_PosBse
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
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdb_Dim1 = new System.Windows.Forms.RadioButton();
            this.rdb_Grd1 = new System.Windows.Forms.RadioButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(10, 10);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1520, 880);
            this.pnl_View.TabIndex = 192;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.pnl_View);
            this.panel1.Location = new System.Drawing.Point(120, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1540, 900);
            this.panel1.TabIndex = 193;
            // 
            // rdb_Dim1
            // 
            this.rdb_Dim1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Dim1.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Dim1.Checked = true;
            this.rdb_Dim1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Dim1.FlatAppearance.BorderSize = 0;
            this.rdb_Dim1.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Dim1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Dim1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Dim1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Dim1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Dim1.Location = new System.Drawing.Point(0, 0);
            this.rdb_Dim1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Dim1.Name = "rdb_Dim1";
            this.rdb_Dim1.Size = new System.Drawing.Size(120, 85);
            this.rdb_Dim1.TabIndex = 192;
            this.rdb_Dim1.TabStop = true;
            this.rdb_Dim1.Tag = "1";
            this.rdb_Dim1.Text = "DIMENSION";
            this.rdb_Dim1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Dim1.UseVisualStyleBackColor = false;
            this.rdb_Dim1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Grd1
            // 
            this.rdb_Grd1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Grd1.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Grd1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Grd1.FlatAppearance.BorderSize = 0;
            this.rdb_Grd1.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Grd1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Grd1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Grd1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Grd1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Grd1.Location = new System.Drawing.Point(0, 105);
            this.rdb_Grd1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 20);
            this.rdb_Grd1.Name = "rdb_Grd1";
            this.rdb_Grd1.Size = new System.Drawing.Size(120, 85);
            this.rdb_Grd1.TabIndex = 353;
            this.rdb_Grd1.Tag = "1";
            this.rdb_Grd1.Text = "GRIND";
            this.rdb_Grd1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Grd1.UseVisualStyleBackColor = false;
            this.rdb_Grd1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.rdb_Dim1);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Grd1);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(120, 900);
            this.flowLayoutPanel1.TabIndex = 194;
            // 
            // VwSett_PosBse
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSett_PosBse";
            this.Size = new System.Drawing.Size(1660, 900);
            this.panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdb_Dim1;
        private System.Windows.Forms.RadioButton rdb_Grd1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
    }
}

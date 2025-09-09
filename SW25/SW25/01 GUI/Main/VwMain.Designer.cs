
namespace SW25.GUI
{
    partial class VwMain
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.rdb_Grind = new System.Windows.Forms.RadioButton();
            this.rdb_Manual = new System.Windows.Forms.RadioButton();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel1.Controls.Add(this.rdb_Grind);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Manual);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(150, 920);
            this.flowLayoutPanel1.TabIndex = 192;
            // 
            // rdb_Grind
            // 
            this.rdb_Grind.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Grind.BackColor = System.Drawing.Color.Gray;
            this.rdb_Grind.Checked = true;
            this.rdb_Grind.FlatAppearance.BorderSize = 0;
            this.rdb_Grind.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Grind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Grind.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Grind.ForeColor = System.Drawing.Color.Black;
            this.rdb_Grind.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Grind.Location = new System.Drawing.Point(0, 10);
            this.rdb_Grind.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Grind.Name = "rdb_Grind";
            this.rdb_Grind.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Grind.Size = new System.Drawing.Size(150, 60);
            this.rdb_Grind.TabIndex = 181;
            this.rdb_Grind.TabStop = true;
            this.rdb_Grind.Tag = "1";
            this.rdb_Grind.Text = "MAIN";
            this.rdb_Grind.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Grind.UseVisualStyleBackColor = false;
            this.rdb_Grind.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Manual
            // 
            this.rdb_Manual.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Manual.BackColor = System.Drawing.Color.Gray;
            this.rdb_Manual.FlatAppearance.BorderSize = 0;
            this.rdb_Manual.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Manual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Manual.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Manual.ForeColor = System.Drawing.Color.Black;
            this.rdb_Manual.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Manual.Location = new System.Drawing.Point(0, 80);
            this.rdb_Manual.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Manual.Name = "rdb_Manual";
            this.rdb_Manual.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Manual.Size = new System.Drawing.Size(150, 60);
            this.rdb_Manual.TabIndex = 182;
            this.rdb_Manual.Tag = "2";
            this.rdb_Manual.Text = "MANUAL";
            this.rdb_Manual.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Manual.UseVisualStyleBackColor = false;
            this.rdb_Manual.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Location = new System.Drawing.Point(160, 10);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1730, 920);
            this.pnl_View.TabIndex = 193;
            // 
            // VwMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Name = "VwMain";
            this.Size = new System.Drawing.Size(1900, 940);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.RadioButton rdb_Grind;
        private System.Windows.Forms.RadioButton rdb_Manual;
        private System.Windows.Forms.Panel pnl_View;
    }
}

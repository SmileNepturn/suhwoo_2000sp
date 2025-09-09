
namespace SW25.MessageUI
{
    partial class VwMsgWait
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
            this.rdb_Main = new System.Windows.Forms.RadioButton();
            this.rdb_Probe = new System.Windows.Forms.RadioButton();
            this.rdb_Laser = new System.Windows.Forms.RadioButton();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.LightGray;
            this.pnl_View.Location = new System.Drawing.Point(20, 90);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1880, 970);
            this.pnl_View.TabIndex = 0;
            // 
            // rdb_Main
            // 
            this.rdb_Main.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Main.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Main.Checked = true;
            this.rdb_Main.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.rdb_Main.FlatAppearance.BorderSize = 0;
            this.rdb_Main.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Main.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Main.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Main.Location = new System.Drawing.Point(20, 20);
            this.rdb_Main.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.rdb_Main.Name = "rdb_Main";
            this.rdb_Main.Size = new System.Drawing.Size(150, 70);
            this.rdb_Main.TabIndex = 2;
            this.rdb_Main.TabStop = true;
            this.rdb_Main.Text = "MAIN";
            this.rdb_Main.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Main.UseVisualStyleBackColor = false;
            this.rdb_Main.Click += new System.EventHandler(this.rdb_Menu_Click);
            // 
            // rdb_Probe
            // 
            this.rdb_Probe.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Probe.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Probe.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.rdb_Probe.FlatAppearance.BorderSize = 0;
            this.rdb_Probe.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Probe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Probe.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Probe.Location = new System.Drawing.Point(190, 20);
            this.rdb_Probe.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.rdb_Probe.Name = "rdb_Probe";
            this.rdb_Probe.Size = new System.Drawing.Size(150, 70);
            this.rdb_Probe.TabIndex = 3;
            this.rdb_Probe.Text = "PROBE";
            this.rdb_Probe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Probe.UseVisualStyleBackColor = false;
            this.rdb_Probe.Click += new System.EventHandler(this.rdb_Menu_Click);
            // 
            // rdb_Laser
            // 
            this.rdb_Laser.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Laser.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Laser.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.rdb_Laser.FlatAppearance.BorderSize = 0;
            this.rdb_Laser.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Laser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Laser.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Laser.Location = new System.Drawing.Point(360, 20);
            this.rdb_Laser.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.rdb_Laser.Name = "rdb_Laser";
            this.rdb_Laser.Size = new System.Drawing.Size(150, 70);
            this.rdb_Laser.TabIndex = 4;
            this.rdb_Laser.Text = "LASER";
            this.rdb_Laser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Laser.UseVisualStyleBackColor = false;
            this.rdb_Laser.Click += new System.EventHandler(this.rdb_Menu_Click);
            // 
            // VwMsgWait
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.rdb_Laser);
            this.Controls.Add(this.rdb_Probe);
            this.Controls.Add(this.rdb_Main);
            this.Controls.Add(this.pnl_View);
            this.DoubleBuffered = true;
            this.Name = "VwMsgWait";
            this.Size = new System.Drawing.Size(1920, 1080);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.RadioButton rdb_Main;
        private System.Windows.Forms.RadioButton rdb_Probe;
        private System.Windows.Forms.RadioButton rdb_Laser;
    }
}

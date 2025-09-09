
namespace SW25.GUI.RecipeUI
{
    partial class VwSett_RcpEdt_Etc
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
            this.label4 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rdb_Laser = new System.Windows.Forms.RadioButton();
            this.rdb_Probe = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(760, 160);
            this.panel1.TabIndex = 326;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.Dock = System.Windows.Forms.DockStyle.Top;
            this.label4.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(0, 0);
            this.label4.Margin = new System.Windows.Forms.Padding(0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(760, 30);
            this.label4.TabIndex = 318;
            this.label4.Text = "MEASURE OPTION";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this.rdb_Laser);
            this.panel3.Controls.Add(this.rdb_Probe);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(0, 30);
            this.panel3.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(760, 100);
            this.panel3.TabIndex = 320;
            // 
            // rdb_Laser
            // 
            this.rdb_Laser.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Laser.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Laser.Checked = true;
            this.rdb_Laser.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Laser.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_Laser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Laser.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_Laser.Location = new System.Drawing.Point(655, 40);
            this.rdb_Laser.Name = "rdb_Laser";
            this.rdb_Laser.Size = new System.Drawing.Size(95, 50);
            this.rdb_Laser.TabIndex = 314;
            this.rdb_Laser.TabStop = true;
            this.rdb_Laser.Text = "Laser";
            this.rdb_Laser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Laser.UseVisualStyleBackColor = false;
            // 
            // rdb_Probe
            // 
            this.rdb_Probe.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Probe.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Probe.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Probe.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_Probe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Probe.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_Probe.Location = new System.Drawing.Point(550, 40);
            this.rdb_Probe.Name = "rdb_Probe";
            this.rdb_Probe.Size = new System.Drawing.Size(95, 50);
            this.rdb_Probe.TabIndex = 313;
            this.rdb_Probe.Text = "Probe";
            this.rdb_Probe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Probe.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(10, 40);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(535, 50);
            this.label1.TabIndex = 312;
            this.label1.Text = "reference measuring instrument used to calculate the grinding start height";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(200, 30);
            this.label2.TabIndex = 310;
            this.label2.Text = "Reference Standard";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // VwSett_RcpEdt_Etc
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightGray;
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSett_RcpEdt_Etc";
            this.Size = new System.Drawing.Size(1520, 830);
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rdb_Laser;
        private System.Windows.Forms.RadioButton rdb_Probe;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
    }
}

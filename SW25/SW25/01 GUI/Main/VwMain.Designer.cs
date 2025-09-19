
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
            this.rdb_Main = new System.Windows.Forms.RadioButton();
            this.rdb_Manual = new System.Windows.Forms.RadioButton();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.radioButton3 = new System.Windows.Forms.RadioButton();
            this.radioButton4 = new System.Windows.Forms.RadioButton();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel1.Controls.Add(this.rdb_Main);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Manual);
            this.flowLayoutPanel1.Controls.Add(this.radioButton1);
            this.flowLayoutPanel1.Controls.Add(this.radioButton2);
            this.flowLayoutPanel1.Controls.Add(this.radioButton3);
            this.flowLayoutPanel1.Controls.Add(this.radioButton4);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(150, 920);
            this.flowLayoutPanel1.TabIndex = 192;
            // 
            // rdb_Main
            // 
            this.rdb_Main.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Main.BackColor = System.Drawing.Color.Gray;
            this.rdb_Main.Checked = true;
            this.rdb_Main.FlatAppearance.BorderSize = 0;
            this.rdb_Main.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Main.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Main.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Main.ForeColor = System.Drawing.Color.Black;
            this.rdb_Main.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Main.Location = new System.Drawing.Point(0, 10);
            this.rdb_Main.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Main.Name = "rdb_Main";
            this.rdb_Main.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Main.Size = new System.Drawing.Size(150, 60);
            this.rdb_Main.TabIndex = 181;
            this.rdb_Main.TabStop = true;
            this.rdb_Main.Tag = "1";
            this.rdb_Main.Text = "MAIN";
            this.rdb_Main.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Main.UseVisualStyleBackColor = false;
            this.rdb_Main.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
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
            // radioButton1
            // 
            this.radioButton1.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton1.BackColor = System.Drawing.Color.Gray;
            this.radioButton1.FlatAppearance.BorderSize = 0;
            this.radioButton1.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.radioButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButton1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.radioButton1.ForeColor = System.Drawing.Color.Black;
            this.radioButton1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radioButton1.Location = new System.Drawing.Point(0, 150);
            this.radioButton1.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.radioButton1.Size = new System.Drawing.Size(150, 60);
            this.radioButton1.TabIndex = 183;
            this.radioButton1.Tag = "2";
            this.radioButton1.Text = "DEVICE";
            this.radioButton1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton1.UseVisualStyleBackColor = false;
            // 
            // radioButton2
            // 
            this.radioButton2.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton2.BackColor = System.Drawing.Color.Gray;
            this.radioButton2.FlatAppearance.BorderSize = 0;
            this.radioButton2.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.radioButton2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButton2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.radioButton2.ForeColor = System.Drawing.Color.Black;
            this.radioButton2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radioButton2.Location = new System.Drawing.Point(0, 220);
            this.radioButton2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.radioButton2.Size = new System.Drawing.Size(150, 60);
            this.radioButton2.TabIndex = 184;
            this.radioButton2.Tag = "2";
            this.radioButton2.Text = "REPORT";
            this.radioButton2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton2.UseVisualStyleBackColor = false;
            // 
            // radioButton3
            // 
            this.radioButton3.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton3.BackColor = System.Drawing.Color.Gray;
            this.radioButton3.FlatAppearance.BorderSize = 0;
            this.radioButton3.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.radioButton3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButton3.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.radioButton3.ForeColor = System.Drawing.Color.Black;
            this.radioButton3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radioButton3.Location = new System.Drawing.Point(0, 290);
            this.radioButton3.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.radioButton3.Name = "radioButton3";
            this.radioButton3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.radioButton3.Size = new System.Drawing.Size(150, 60);
            this.radioButton3.TabIndex = 185;
            this.radioButton3.Tag = "2";
            this.radioButton3.Text = "OPTION";
            this.radioButton3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton3.UseVisualStyleBackColor = false;
            // 
            // radioButton4
            // 
            this.radioButton4.Appearance = System.Windows.Forms.Appearance.Button;
            this.radioButton4.BackColor = System.Drawing.Color.Gray;
            this.radioButton4.FlatAppearance.BorderSize = 0;
            this.radioButton4.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.radioButton4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.radioButton4.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.radioButton4.ForeColor = System.Drawing.Color.Black;
            this.radioButton4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.radioButton4.Location = new System.Drawing.Point(0, 360);
            this.radioButton4.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.radioButton4.Name = "radioButton4";
            this.radioButton4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.radioButton4.Size = new System.Drawing.Size(150, 60);
            this.radioButton4.TabIndex = 186;
            this.radioButton4.Tag = "2";
            this.radioButton4.Text = "SYSTEM";
            this.radioButton4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.radioButton4.UseVisualStyleBackColor = false;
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
        private System.Windows.Forms.RadioButton rdb_Main;
        private System.Windows.Forms.RadioButton rdb_Manual;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton3;
        private System.Windows.Forms.RadioButton radioButton4;
    }
}

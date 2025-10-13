
namespace SW25.GUI
{
    partial class VwMain_Main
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VwMain_Main));
            this.pnl_View = new System.Windows.Forms.Panel();
            this.rdb_Main = new System.Windows.Forms.RadioButton();
            this.rdb_Stage1 = new System.Windows.Forms.RadioButton();
            this.rdb_Stage2 = new System.Windows.Forms.RadioButton();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_GEM = new System.Windows.Forms.Button();
            this.exButton1 = new SwComponent.ExButton();
            this.btn_Grren = new System.Windows.Forms.Button();
            this.btn_Warm = new System.Windows.Forms.Button();
            this.btn_Safty = new System.Windows.Forms.Button();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_View.Location = new System.Drawing.Point(160, 70);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1560, 837);
            this.pnl_View.TabIndex = 331;
            // 
            // rdb_Main
            // 
            this.rdb_Main.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Main.BackColor = System.Drawing.Color.Silver;
            this.rdb_Main.Checked = true;
            this.rdb_Main.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.rdb_Main.FlatAppearance.BorderSize = 0;
            this.rdb_Main.FlatAppearance.CheckedBackColor = System.Drawing.Color.WhiteSmoke;
            this.rdb_Main.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Main.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Main.Location = new System.Drawing.Point(200, 10);
            this.rdb_Main.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.rdb_Main.Name = "rdb_Main";
            this.rdb_Main.Size = new System.Drawing.Size(150, 60);
            this.rdb_Main.TabIndex = 1;
            this.rdb_Main.TabStop = true;
            this.rdb_Main.Text = "MAIN";
            this.rdb_Main.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Main.UseVisualStyleBackColor = false;
            this.rdb_Main.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Stage1
            // 
            this.rdb_Stage1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage1.BackColor = System.Drawing.Color.Silver;
            this.rdb_Stage1.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.rdb_Stage1.FlatAppearance.BorderSize = 0;
            this.rdb_Stage1.FlatAppearance.CheckedBackColor = System.Drawing.Color.WhiteSmoke;
            this.rdb_Stage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage1.Location = new System.Drawing.Point(370, 10);
            this.rdb_Stage1.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.rdb_Stage1.Name = "rdb_Stage1";
            this.rdb_Stage1.Size = new System.Drawing.Size(150, 60);
            this.rdb_Stage1.TabIndex = 332;
            this.rdb_Stage1.Text = "STAGE 1";
            this.rdb_Stage1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage1.UseVisualStyleBackColor = false;
            this.rdb_Stage1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Stage2
            // 
            this.rdb_Stage2.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage2.BackColor = System.Drawing.Color.Silver;
            this.rdb_Stage2.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.rdb_Stage2.FlatAppearance.BorderSize = 0;
            this.rdb_Stage2.FlatAppearance.CheckedBackColor = System.Drawing.Color.WhiteSmoke;
            this.rdb_Stage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage2.Location = new System.Drawing.Point(540, 10);
            this.rdb_Stage2.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.rdb_Stage2.Name = "rdb_Stage2";
            this.rdb_Stage2.Size = new System.Drawing.Size(150, 60);
            this.rdb_Stage2.TabIndex = 333;
            this.rdb_Stage2.Text = "STAGE 2";
            this.rdb_Stage2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage2.UseVisualStyleBackColor = false;
            this.rdb_Stage2.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this.btn_GEM);
            this.panel1.Controls.Add(this.exButton1);
            this.panel1.Controls.Add(this.btn_Grren);
            this.panel1.Controls.Add(this.btn_Warm);
            this.panel1.Controls.Add(this.btn_Safty);
            this.panel1.Controls.Add(this.btn_Stop);
            this.panel1.Controls.Add(this.btn_Reset);
            this.panel1.Location = new System.Drawing.Point(10, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(140, 900);
            this.panel1.TabIndex = 357;
            // 
            // btn_GEM
            // 
            this.btn_GEM.BackColor = System.Drawing.Color.DarkGray;
            this.btn_GEM.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_GEM.FlatAppearance.BorderSize = 2;
            this.btn_GEM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GEM.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GEM.ForeColor = System.Drawing.Color.Black;
            this.btn_GEM.Image = ((System.Drawing.Image)(resources.GetObject("btn_GEM.Image")));
            this.btn_GEM.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_GEM.Location = new System.Drawing.Point(10, 494);
            this.btn_GEM.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_GEM.Name = "btn_GEM";
            this.btn_GEM.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btn_GEM.Size = new System.Drawing.Size(120, 120);
            this.btn_GEM.TabIndex = 363;
            this.btn_GEM.Text = "GEM";
            this.btn_GEM.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_GEM.UseVisualStyleBackColor = false;
            this.btn_GEM.Click += new System.EventHandler(this.btn_GEM_Click);
            // 
            // exButton1
            // 
            this.exButton1.BackColor = System.Drawing.Color.LightGray;
            this.exButton1.BorderColor = System.Drawing.Color.DarkGray;
            this.exButton1.BorderWidth = 1;
            this.exButton1.CornerMode = SwComponent.CornerMode.Round;
            this.exButton1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exButton1.CornerRadius = 5;
            this.exButton1.FlatAppearance.MouseDownBackColor = System.Drawing.Color.White;
            this.exButton1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exButton1.Location = new System.Drawing.Point(7, 408);
            this.exButton1.Name = "exButton1";
            this.exButton1.PressColor = System.Drawing.Color.Lime;
            this.exButton1.Size = new System.Drawing.Size(127, 73);
            this.exButton1.TabIndex = 362;
            this.exButton1.Text = "exButton1";
            this.exButton1.UseVisualStyleBackColor = false;
            this.exButton1.Visible = false;
            // 
            // btn_Grren
            // 
            this.btn_Grren.BackColor = System.Drawing.Color.DarkGray;
            this.btn_Grren.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Grren.FlatAppearance.BorderSize = 2;
            this.btn_Grren.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Grren.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Grren.ForeColor = System.Drawing.Color.Black;
            this.btn_Grren.Image = ((System.Drawing.Image)(resources.GetObject("btn_Grren.Image")));
            this.btn_Grren.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Grren.Location = new System.Drawing.Point(10, 270);
            this.btn_Grren.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Grren.Name = "btn_Grren";
            this.btn_Grren.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btn_Grren.Size = new System.Drawing.Size(120, 120);
            this.btn_Grren.TabIndex = 361;
            this.btn_Grren.Text = "GREEN";
            this.btn_Grren.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Grren.UseVisualStyleBackColor = false;
            this.btn_Grren.Visible = false;
            this.btn_Grren.Click += new System.EventHandler(this.btn_Grren_Click);
            // 
            // btn_Warm
            // 
            this.btn_Warm.BackColor = System.Drawing.Color.DarkGray;
            this.btn_Warm.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Warm.FlatAppearance.BorderSize = 2;
            this.btn_Warm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Warm.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Warm.ForeColor = System.Drawing.Color.Black;
            this.btn_Warm.Image = global::SW25.Properties.Resources.Warm_Icon;
            this.btn_Warm.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Warm.Location = new System.Drawing.Point(10, 140);
            this.btn_Warm.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Warm.Name = "btn_Warm";
            this.btn_Warm.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btn_Warm.Size = new System.Drawing.Size(120, 120);
            this.btn_Warm.TabIndex = 360;
            this.btn_Warm.Text = "WARM UP";
            this.btn_Warm.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Warm.UseVisualStyleBackColor = false;
            this.btn_Warm.Click += new System.EventHandler(this.btn_Warm_Click);
            // 
            // btn_Safty
            // 
            this.btn_Safty.BackColor = System.Drawing.Color.DarkGray;
            this.btn_Safty.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Safty.FlatAppearance.BorderSize = 2;
            this.btn_Safty.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Safty.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Safty.ForeColor = System.Drawing.Color.Black;
            this.btn_Safty.Image = global::SW25.Properties.Resources.Safty_Icon;
            this.btn_Safty.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Safty.Location = new System.Drawing.Point(10, 10);
            this.btn_Safty.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Safty.Name = "btn_Safty";
            this.btn_Safty.Padding = new System.Windows.Forms.Padding(0, 5, 0, 5);
            this.btn_Safty.Size = new System.Drawing.Size(120, 120);
            this.btn_Safty.TabIndex = 358;
            this.btn_Safty.Text = "\r\nSAFTY";
            this.btn_Safty.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Safty.UseVisualStyleBackColor = false;
            this.btn_Safty.Click += new System.EventHandler(this.btn_Safty_Click);
            // 
            // btn_Stop
            // 
            this.btn_Stop.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Stop.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Stop.FlatAppearance.BorderSize = 2;
            this.btn_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Stop.ForeColor = System.Drawing.Color.Black;
            this.btn_Stop.Location = new System.Drawing.Point(10, 640);
            this.btn_Stop.Margin = new System.Windows.Forms.Padding(10, 0, 0, 10);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(120, 120);
            this.btn_Stop.TabIndex = 322;
            this.btn_Stop.Text = "STOP";
            this.btn_Stop.UseVisualStyleBackColor = false;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btn_Reset
            // 
            this.btn_Reset.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Reset.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Reset.FlatAppearance.BorderSize = 2;
            this.btn_Reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Reset.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Reset.ForeColor = System.Drawing.Color.Black;
            this.btn_Reset.Location = new System.Drawing.Point(10, 770);
            this.btn_Reset.Margin = new System.Windows.Forms.Padding(10, 0, 0, 10);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(120, 120);
            this.btn_Reset.TabIndex = 323;
            this.btn_Reset.Text = "RESET";
            this.btn_Reset.UseVisualStyleBackColor = false;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // VwMain_Main
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.rdb_Stage2);
            this.Controls.Add(this.rdb_Stage1);
            this.Controls.Add(this.rdb_Main);
            this.Controls.Add(this.pnl_View);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwMain_Main";
            this.Size = new System.Drawing.Size(1730, 920);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Button btn_Reset;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.RadioButton rdb_Main;
        private System.Windows.Forms.RadioButton rdb_Stage1;
        private System.Windows.Forms.RadioButton rdb_Stage2;
        private System.Windows.Forms.Button btn_Safty;
        private System.Windows.Forms.Button btn_Warm;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Grren;
        private SwComponent.ExButton exButton1;
        private System.Windows.Forms.Button btn_GEM;
    }
}

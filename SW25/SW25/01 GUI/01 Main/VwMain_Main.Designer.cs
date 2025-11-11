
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
            this.lbl_Name = new System.Windows.Forms.Label();
            this.btn_GEM = new System.Windows.Forms.Button();
            this.btn_Grren = new System.Windows.Forms.Button();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.btn_Start = new System.Windows.Forms.Button();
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
            this.rdb_Main.FlatAppearance.CheckedBackColor = System.Drawing.Color.Aqua;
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
            this.rdb_Stage1.FlatAppearance.CheckedBackColor = System.Drawing.Color.Aqua;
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
            this.rdb_Stage2.FlatAppearance.CheckedBackColor = System.Drawing.Color.Aqua;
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
            this.panel1.BackColor = System.Drawing.Color.DimGray;
            this.panel1.Controls.Add(this.btn_Start);
            this.panel1.Controls.Add(this.lbl_Name);
            this.panel1.Controls.Add(this.btn_GEM);
            this.panel1.Controls.Add(this.btn_Grren);
            this.panel1.Controls.Add(this.btn_Stop);
            this.panel1.Controls.Add(this.btn_Reset);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(160, 920);
            this.panel1.TabIndex = 357;
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.lbl_Name.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.Location = new System.Drawing.Point(13, 10);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(139, 40);
            this.lbl_Name.TabIndex = 454;
            this.lbl_Name.Text = "MAIN";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_GEM
            // 
            this.btn_GEM.BackColor = System.Drawing.Color.Gainsboro;
            this.btn_GEM.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_GEM.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_GEM.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_GEM.ForeColor = System.Drawing.Color.Black;
            this.btn_GEM.Image = ((System.Drawing.Image)(resources.GetObject("btn_GEM.Image")));
            this.btn_GEM.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_GEM.Location = new System.Drawing.Point(20, 70);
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
            // btn_Grren
            // 
            this.btn_Grren.BackColor = System.Drawing.Color.Gainsboro;
            this.btn_Grren.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Grren.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Grren.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Grren.ForeColor = System.Drawing.Color.Black;
            this.btn_Grren.Image = ((System.Drawing.Image)(resources.GetObject("btn_Grren.Image")));
            this.btn_Grren.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Grren.Location = new System.Drawing.Point(20, 200);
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
            // btn_Stop
            // 
            this.btn_Stop.BackColor = System.Drawing.Color.IndianRed;
            this.btn_Stop.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Stop.ForeColor = System.Drawing.Color.Black;
            this.btn_Stop.Location = new System.Drawing.Point(20, 660);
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
            this.btn_Reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Reset.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Reset.ForeColor = System.Drawing.Color.Black;
            this.btn_Reset.Location = new System.Drawing.Point(20, 790);
            this.btn_Reset.Margin = new System.Windows.Forms.Padding(10, 0, 0, 10);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(120, 120);
            this.btn_Reset.TabIndex = 323;
            this.btn_Reset.Text = "RESET";
            this.btn_Reset.UseVisualStyleBackColor = false;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // btn_Start
            // 
            this.btn_Start.BackColor = System.Drawing.Color.LightGreen;
            this.btn_Start.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Start.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Start.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Start.ForeColor = System.Drawing.Color.Black;
            this.btn_Start.Location = new System.Drawing.Point(20, 530);
            this.btn_Start.Margin = new System.Windows.Forms.Padding(10, 0, 0, 10);
            this.btn_Start.Name = "btn_Start";
            this.btn_Start.Size = new System.Drawing.Size(120, 120);
            this.btn_Start.TabIndex = 455;
            this.btn_Start.Text = "START";
            this.btn_Start.UseVisualStyleBackColor = false;
            this.btn_Start.Click += new System.EventHandler(this.btn_Start_Click);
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
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Grren;
        private System.Windows.Forms.Button btn_GEM;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Button btn_Start;
    }
}

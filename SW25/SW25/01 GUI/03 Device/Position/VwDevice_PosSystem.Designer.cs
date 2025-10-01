
namespace SW25.GUI
{
    partial class VwDevice_PosSystem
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
            this.rdb_InConv = new System.Windows.Forms.RadioButton();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Save = new System.Windows.Forms.Button();
            this.rdb_InRail = new System.Windows.Forms.RadioButton();
            this.rdb_Picker1 = new System.Windows.Forms.RadioButton();
            this.rdb_Stage1 = new System.Windows.Forms.RadioButton();
            this.rdb_Stage2 = new System.Windows.Forms.RadioButton();
            this.rdb_Picker2 = new System.Windows.Forms.RadioButton();
            this.rdb_Dryer = new System.Windows.Forms.RadioButton();
            this.rdb_OutConv = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(10, 10);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1410, 880);
            this.pnl_View.TabIndex = 192;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.pnl_View);
            this.panel1.Location = new System.Drawing.Point(130, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1430, 900);
            this.panel1.TabIndex = 193;
            // 
            // rdb_InConv
            // 
            this.rdb_InConv.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_InConv.BackColor = System.Drawing.Color.DimGray;
            this.rdb_InConv.Checked = true;
            this.rdb_InConv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_InConv.FlatAppearance.BorderSize = 0;
            this.rdb_InConv.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_InConv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_InConv.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_InConv.ForeColor = System.Drawing.Color.Black;
            this.rdb_InConv.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_InConv.Location = new System.Drawing.Point(0, 0);
            this.rdb_InConv.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_InConv.Name = "rdb_InConv";
            this.rdb_InConv.Size = new System.Drawing.Size(120, 85);
            this.rdb_InConv.TabIndex = 192;
            this.rdb_InConv.TabStop = true;
            this.rdb_InConv.Tag = "1";
            this.rdb_InConv.Text = "InConveyor";
            this.rdb_InConv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_InConv.UseVisualStyleBackColor = false;
            this.rdb_InConv.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.Controls.Add(this.rdb_InConv);
            this.flowLayoutPanel1.Controls.Add(this.rdb_InRail);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Picker1);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Stage1);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Stage2);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Picker2);
            this.flowLayoutPanel1.Controls.Add(this.rdb_Dryer);
            this.flowLayoutPanel1.Controls.Add(this.rdb_OutConv);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(10, 10);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(120, 800);
            this.flowLayoutPanel1.TabIndex = 195;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Save.FlatAppearance.BorderSize = 2;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.Black;
            this.btn_Save.Location = new System.Drawing.Point(10, 815);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(117, 74);
            this.btn_Save.TabIndex = 353;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // rdb_InRail
            // 
            this.rdb_InRail.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_InRail.BackColor = System.Drawing.Color.DimGray;
            this.rdb_InRail.Checked = true;
            this.rdb_InRail.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_InRail.FlatAppearance.BorderSize = 0;
            this.rdb_InRail.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_InRail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_InRail.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_InRail.ForeColor = System.Drawing.Color.Black;
            this.rdb_InRail.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_InRail.Location = new System.Drawing.Point(0, 87);
            this.rdb_InRail.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_InRail.Name = "rdb_InRail";
            this.rdb_InRail.Size = new System.Drawing.Size(120, 85);
            this.rdb_InRail.TabIndex = 193;
            this.rdb_InRail.TabStop = true;
            this.rdb_InRail.Tag = "2";
            this.rdb_InRail.Text = "InRail";
            this.rdb_InRail.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_InRail.UseVisualStyleBackColor = false;
            this.rdb_InRail.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Picker1
            // 
            this.rdb_Picker1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Picker1.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Picker1.Checked = true;
            this.rdb_Picker1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Picker1.FlatAppearance.BorderSize = 0;
            this.rdb_Picker1.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Picker1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Picker1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Picker1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Picker1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Picker1.Location = new System.Drawing.Point(0, 174);
            this.rdb_Picker1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Picker1.Name = "rdb_Picker1";
            this.rdb_Picker1.Size = new System.Drawing.Size(120, 85);
            this.rdb_Picker1.TabIndex = 194;
            this.rdb_Picker1.TabStop = true;
            this.rdb_Picker1.Tag = "3";
            this.rdb_Picker1.Text = "Picker 1";
            this.rdb_Picker1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Picker1.UseVisualStyleBackColor = false;
            this.rdb_Picker1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Stage1
            // 
            this.rdb_Stage1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage1.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Stage1.Checked = true;
            this.rdb_Stage1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage1.FlatAppearance.BorderSize = 0;
            this.rdb_Stage1.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Stage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage1.Location = new System.Drawing.Point(0, 261);
            this.rdb_Stage1.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Stage1.Name = "rdb_Stage1";
            this.rdb_Stage1.Size = new System.Drawing.Size(120, 85);
            this.rdb_Stage1.TabIndex = 195;
            this.rdb_Stage1.TabStop = true;
            this.rdb_Stage1.Tag = "4";
            this.rdb_Stage1.Text = "Stage 1";
            this.rdb_Stage1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage1.UseVisualStyleBackColor = false;
            this.rdb_Stage1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Stage2
            // 
            this.rdb_Stage2.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage2.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Stage2.Checked = true;
            this.rdb_Stage2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage2.FlatAppearance.BorderSize = 0;
            this.rdb_Stage2.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Stage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage2.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage2.Location = new System.Drawing.Point(0, 348);
            this.rdb_Stage2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Stage2.Name = "rdb_Stage2";
            this.rdb_Stage2.Size = new System.Drawing.Size(120, 85);
            this.rdb_Stage2.TabIndex = 196;
            this.rdb_Stage2.TabStop = true;
            this.rdb_Stage2.Tag = "5";
            this.rdb_Stage2.Text = "Stage 2";
            this.rdb_Stage2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage2.UseVisualStyleBackColor = false;
            this.rdb_Stage2.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Picker2
            // 
            this.rdb_Picker2.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Picker2.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Picker2.Checked = true;
            this.rdb_Picker2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Picker2.FlatAppearance.BorderSize = 0;
            this.rdb_Picker2.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Picker2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Picker2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Picker2.ForeColor = System.Drawing.Color.Black;
            this.rdb_Picker2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Picker2.Location = new System.Drawing.Point(0, 435);
            this.rdb_Picker2.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Picker2.Name = "rdb_Picker2";
            this.rdb_Picker2.Size = new System.Drawing.Size(120, 85);
            this.rdb_Picker2.TabIndex = 197;
            this.rdb_Picker2.TabStop = true;
            this.rdb_Picker2.Tag = "6";
            this.rdb_Picker2.Text = "Picker 2";
            this.rdb_Picker2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Picker2.UseVisualStyleBackColor = false;
            this.rdb_Picker2.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Dryer
            // 
            this.rdb_Dryer.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Dryer.BackColor = System.Drawing.Color.DimGray;
            this.rdb_Dryer.Checked = true;
            this.rdb_Dryer.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Dryer.FlatAppearance.BorderSize = 0;
            this.rdb_Dryer.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_Dryer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Dryer.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Dryer.ForeColor = System.Drawing.Color.Black;
            this.rdb_Dryer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Dryer.Location = new System.Drawing.Point(0, 522);
            this.rdb_Dryer.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_Dryer.Name = "rdb_Dryer";
            this.rdb_Dryer.Size = new System.Drawing.Size(120, 85);
            this.rdb_Dryer.TabIndex = 198;
            this.rdb_Dryer.TabStop = true;
            this.rdb_Dryer.Tag = "7";
            this.rdb_Dryer.Text = "Dryer";
            this.rdb_Dryer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Dryer.UseVisualStyleBackColor = false;
            this.rdb_Dryer.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_OutConv
            // 
            this.rdb_OutConv.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_OutConv.BackColor = System.Drawing.Color.DimGray;
            this.rdb_OutConv.Checked = true;
            this.rdb_OutConv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_OutConv.FlatAppearance.BorderSize = 0;
            this.rdb_OutConv.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGray;
            this.rdb_OutConv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_OutConv.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_OutConv.ForeColor = System.Drawing.Color.Black;
            this.rdb_OutConv.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_OutConv.Location = new System.Drawing.Point(0, 609);
            this.rdb_OutConv.Margin = new System.Windows.Forms.Padding(0, 0, 0, 2);
            this.rdb_OutConv.Name = "rdb_OutConv";
            this.rdb_OutConv.Size = new System.Drawing.Size(120, 85);
            this.rdb_OutConv.TabIndex = 199;
            this.rdb_OutConv.TabStop = true;
            this.rdb_OutConv.Tag = "8";
            this.rdb_OutConv.Text = "Out\r\nConveyor";
            this.rdb_OutConv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_OutConv.UseVisualStyleBackColor = false;
            this.rdb_OutConv.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // VwDevice_PosSystem
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.panel1);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwDevice_PosSystem";
            this.Size = new System.Drawing.Size(1570, 920);
            this.panel1.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdb_InConv;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.RadioButton rdb_InRail;
        private System.Windows.Forms.RadioButton rdb_Picker1;
        private System.Windows.Forms.RadioButton rdb_Stage1;
        private System.Windows.Forms.RadioButton rdb_Stage2;
        private System.Windows.Forms.RadioButton rdb_Picker2;
        private System.Windows.Forms.RadioButton rdb_Dryer;
        private System.Windows.Forms.RadioButton rdb_OutConv;
    }
}

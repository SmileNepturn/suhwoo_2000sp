
namespace SW25.GUI
{
    partial class VwSett_Tol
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
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.pnl_Menu = new System.Windows.Forms.FlowLayoutPanel();
            this.rdb_Mot = new System.Windows.Forms.RadioButton();
            this.rdb_Spl = new System.Windows.Forms.RadioButton();
            this.rdb_Prb = new System.Windows.Forms.RadioButton();
            this.rdb_Lsr = new System.Windows.Forms.RadioButton();
            this.rdb_Lamp = new System.Windows.Forms.RadioButton();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Save = new System.Windows.Forms.Button();
            this.pnl_Base.SuspendLayout();
            this.pnl_Menu.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.AntiqueWhite;
            this.pnl_Base.Controls.Add(this.flowLayoutPanel1);
            this.pnl_Base.Controls.Add(this.pnl_View);
            this.pnl_Base.Controls.Add(this.pnl_Menu);
            this.pnl_Base.Controls.Add(this.lbl_Name);
            this.pnl_Base.Location = new System.Drawing.Point(10, 10);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(1880, 920);
            this.pnl_Base.TabIndex = 0;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(210, 10);
            this.pnl_View.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1660, 900);
            this.pnl_View.TabIndex = 186;
            // 
            // pnl_Menu
            // 
            this.pnl_Menu.BackColor = System.Drawing.Color.Bisque;
            this.pnl_Menu.Controls.Add(this.rdb_Mot);
            this.pnl_Menu.Controls.Add(this.rdb_Spl);
            this.pnl_Menu.Controls.Add(this.rdb_Prb);
            this.pnl_Menu.Controls.Add(this.rdb_Lsr);
            this.pnl_Menu.Controls.Add(this.rdb_Lamp);
            this.pnl_Menu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnl_Menu.Location = new System.Drawing.Point(0, 60);
            this.pnl_Menu.Name = "pnl_Menu";
            this.pnl_Menu.Size = new System.Drawing.Size(200, 735);
            this.pnl_Menu.TabIndex = 185;
            // 
            // rdb_Mot
            // 
            this.rdb_Mot.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Mot.BackColor = System.Drawing.Color.Gray;
            this.rdb_Mot.Checked = true;
            this.rdb_Mot.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Mot.FlatAppearance.BorderSize = 2;
            this.rdb_Mot.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Mot.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Mot.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Mot.ForeColor = System.Drawing.Color.Black;
            this.rdb_Mot.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Mot.Location = new System.Drawing.Point(20, 20);
            this.rdb_Mot.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Mot.Name = "rdb_Mot";
            this.rdb_Mot.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Mot.Size = new System.Drawing.Size(160, 85);
            this.rdb_Mot.TabIndex = 182;
            this.rdb_Mot.TabStop = true;
            this.rdb_Mot.Tag = "1";
            this.rdb_Mot.Text = "MOTION";
            this.rdb_Mot.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Mot.UseVisualStyleBackColor = false;
            this.rdb_Mot.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Spl
            // 
            this.rdb_Spl.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Spl.BackColor = System.Drawing.Color.Gray;
            this.rdb_Spl.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Spl.FlatAppearance.BorderSize = 2;
            this.rdb_Spl.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Spl.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Spl.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Spl.ForeColor = System.Drawing.Color.Black;
            this.rdb_Spl.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Spl.Location = new System.Drawing.Point(20, 125);
            this.rdb_Spl.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Spl.Name = "rdb_Spl";
            this.rdb_Spl.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Spl.Size = new System.Drawing.Size(160, 85);
            this.rdb_Spl.TabIndex = 183;
            this.rdb_Spl.Tag = "1";
            this.rdb_Spl.Text = "SPINDLE";
            this.rdb_Spl.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Spl.UseVisualStyleBackColor = false;
            this.rdb_Spl.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Prb
            // 
            this.rdb_Prb.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Prb.BackColor = System.Drawing.Color.Gray;
            this.rdb_Prb.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Prb.FlatAppearance.BorderSize = 2;
            this.rdb_Prb.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Prb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Prb.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Prb.ForeColor = System.Drawing.Color.Black;
            this.rdb_Prb.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Prb.Location = new System.Drawing.Point(20, 230);
            this.rdb_Prb.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Prb.Name = "rdb_Prb";
            this.rdb_Prb.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Prb.Size = new System.Drawing.Size(160, 85);
            this.rdb_Prb.TabIndex = 184;
            this.rdb_Prb.Tag = "1";
            this.rdb_Prb.Text = "PROBE";
            this.rdb_Prb.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Prb.UseVisualStyleBackColor = false;
            this.rdb_Prb.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Lsr
            // 
            this.rdb_Lsr.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Lsr.BackColor = System.Drawing.Color.Gray;
            this.rdb_Lsr.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Lsr.FlatAppearance.BorderSize = 2;
            this.rdb_Lsr.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Lsr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Lsr.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Lsr.ForeColor = System.Drawing.Color.Black;
            this.rdb_Lsr.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Lsr.Location = new System.Drawing.Point(20, 335);
            this.rdb_Lsr.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Lsr.Name = "rdb_Lsr";
            this.rdb_Lsr.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Lsr.Size = new System.Drawing.Size(160, 85);
            this.rdb_Lsr.TabIndex = 185;
            this.rdb_Lsr.Tag = "1";
            this.rdb_Lsr.Text = "LASER";
            this.rdb_Lsr.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Lsr.UseVisualStyleBackColor = false;
            this.rdb_Lsr.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Lamp
            // 
            this.rdb_Lamp.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Lamp.BackColor = System.Drawing.Color.Gray;
            this.rdb_Lamp.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Lamp.FlatAppearance.BorderSize = 2;
            this.rdb_Lamp.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Lamp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Lamp.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Lamp.ForeColor = System.Drawing.Color.Black;
            this.rdb_Lamp.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Lamp.Location = new System.Drawing.Point(20, 440);
            this.rdb_Lamp.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Lamp.Name = "rdb_Lamp";
            this.rdb_Lamp.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Lamp.Size = new System.Drawing.Size(160, 85);
            this.rdb_Lamp.TabIndex = 186;
            this.rdb_Lamp.Tag = "1";
            this.rdb_Lamp.Text = "TOWER LAMP";
            this.rdb_Lamp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Lamp.UseVisualStyleBackColor = false;
            this.rdb_Lamp.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.lbl_Name.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.Location = new System.Drawing.Point(0, 0);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(200, 60);
            this.lbl_Name.TabIndex = 6;
            this.lbl_Name.Text = "TOOLS";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Bisque;
            this.flowLayoutPanel1.Controls.Add(this.btn_Save);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 795);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 125);
            this.flowLayoutPanel1.TabIndex = 355;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Save.FlatAppearance.BorderSize = 2;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.Black;
            this.btn_Save.Location = new System.Drawing.Point(20, 20);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(160, 85);
            this.btn_Save.TabIndex = 351;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // VwSett_Tol
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.pnl_Base);
            this.DoubleBuffered = true;
            this.Name = "VwSett_Tol";
            this.Size = new System.Drawing.Size(1900, 940);
            this.pnl_Base.ResumeLayout(false);
            this.pnl_Menu.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.FlowLayoutPanel pnl_Menu;
        private System.Windows.Forms.RadioButton rdb_Mot;
        private System.Windows.Forms.RadioButton rdb_Spl;
        private System.Windows.Forms.RadioButton rdb_Prb;
        private System.Windows.Forms.RadioButton rdb_Lsr;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.RadioButton rdb_Lamp;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btn_Save;
    }
}

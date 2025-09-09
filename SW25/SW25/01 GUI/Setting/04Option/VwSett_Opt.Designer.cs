
namespace SW25.GUI
{
    partial class VwSett_Opt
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
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.btn_Save = new System.Windows.Forms.Button();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.pnl_Menu = new System.Windows.Forms.FlowLayoutPanel();
            this.rdb_Gen = new System.Windows.Forms.RadioButton();
            this.rdb_Grd = new System.Windows.Forms.RadioButton();
            this.rdb_Mea = new System.Windows.Forms.RadioButton();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.rdb_Lv = new System.Windows.Forms.RadioButton();
            this.pnl_Base.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.pnl_Menu.SuspendLayout();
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
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Bisque;
            this.flowLayoutPanel1.Controls.Add(this.btn_Save);
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 795);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 125);
            this.flowLayoutPanel1.TabIndex = 354;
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
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Location = new System.Drawing.Point(210, 10);
            this.pnl_View.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1660, 900);
            this.pnl_View.TabIndex = 188;
            // 
            // pnl_Menu
            // 
            this.pnl_Menu.BackColor = System.Drawing.Color.Bisque;
            this.pnl_Menu.Controls.Add(this.rdb_Gen);
            this.pnl_Menu.Controls.Add(this.rdb_Grd);
            this.pnl_Menu.Controls.Add(this.rdb_Mea);
            this.pnl_Menu.Controls.Add(this.rdb_Lv);
            this.pnl_Menu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnl_Menu.Location = new System.Drawing.Point(0, 60);
            this.pnl_Menu.Name = "pnl_Menu";
            this.pnl_Menu.Size = new System.Drawing.Size(200, 735);
            this.pnl_Menu.TabIndex = 187;
            // 
            // rdb_Gen
            // 
            this.rdb_Gen.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Gen.BackColor = System.Drawing.Color.Gray;
            this.rdb_Gen.Checked = true;
            this.rdb_Gen.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Gen.FlatAppearance.BorderSize = 2;
            this.rdb_Gen.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Gen.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Gen.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Gen.ForeColor = System.Drawing.Color.Black;
            this.rdb_Gen.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Gen.Location = new System.Drawing.Point(20, 20);
            this.rdb_Gen.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Gen.Name = "rdb_Gen";
            this.rdb_Gen.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Gen.Size = new System.Drawing.Size(160, 85);
            this.rdb_Gen.TabIndex = 182;
            this.rdb_Gen.TabStop = true;
            this.rdb_Gen.Tag = "1";
            this.rdb_Gen.Text = "GENERAL";
            this.rdb_Gen.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Gen.UseVisualStyleBackColor = false;
            this.rdb_Gen.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Grd
            // 
            this.rdb_Grd.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Grd.BackColor = System.Drawing.Color.Gray;
            this.rdb_Grd.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Grd.FlatAppearance.BorderSize = 2;
            this.rdb_Grd.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Grd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Grd.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Grd.ForeColor = System.Drawing.Color.Black;
            this.rdb_Grd.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Grd.Location = new System.Drawing.Point(20, 125);
            this.rdb_Grd.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Grd.Name = "rdb_Grd";
            this.rdb_Grd.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Grd.Size = new System.Drawing.Size(160, 85);
            this.rdb_Grd.TabIndex = 183;
            this.rdb_Grd.Tag = "1";
            this.rdb_Grd.Text = "GRIND";
            this.rdb_Grd.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Grd.UseVisualStyleBackColor = false;
            this.rdb_Grd.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Mea
            // 
            this.rdb_Mea.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Mea.BackColor = System.Drawing.Color.Gray;
            this.rdb_Mea.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Mea.FlatAppearance.BorderSize = 2;
            this.rdb_Mea.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Mea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Mea.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Mea.ForeColor = System.Drawing.Color.Black;
            this.rdb_Mea.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Mea.Location = new System.Drawing.Point(20, 230);
            this.rdb_Mea.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Mea.Name = "rdb_Mea";
            this.rdb_Mea.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Mea.Size = new System.Drawing.Size(160, 85);
            this.rdb_Mea.TabIndex = 184;
            this.rdb_Mea.Tag = "2";
            this.rdb_Mea.Text = "MEASURE";
            this.rdb_Mea.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Mea.UseVisualStyleBackColor = false;
            this.rdb_Mea.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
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
            this.lbl_Name.Text = "OPTIONS";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdb_Lv
            // 
            this.rdb_Lv.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Lv.BackColor = System.Drawing.Color.Gray;
            this.rdb_Lv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Lv.FlatAppearance.BorderSize = 2;
            this.rdb_Lv.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Lv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Lv.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Lv.ForeColor = System.Drawing.Color.Black;
            this.rdb_Lv.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Lv.Location = new System.Drawing.Point(20, 335);
            this.rdb_Lv.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Lv.Name = "rdb_Lv";
            this.rdb_Lv.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Lv.Size = new System.Drawing.Size(160, 85);
            this.rdb_Lv.TabIndex = 185;
            this.rdb_Lv.Tag = "2";
            this.rdb_Lv.Text = "LEVEL";
            this.rdb_Lv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Lv.UseVisualStyleBackColor = false;
            this.rdb_Lv.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // VwSett_Opt
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.pnl_Base);
            this.Name = "VwSett_Opt";
            this.Size = new System.Drawing.Size(1900, 940);
            this.pnl_Base.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.pnl_Menu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel pnl_Menu;
        private System.Windows.Forms.RadioButton rdb_Gen;
        private System.Windows.Forms.RadioButton rdb_Grd;
        private System.Windows.Forms.RadioButton rdb_Mea;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.RadioButton rdb_Lv;
    }
}

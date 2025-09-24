
namespace SW25.GUI
{
    partial class VwDevice_Pos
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
            this.rdb_Sys = new System.Windows.Forms.RadioButton();
            this.rdb_Base = new System.Windows.Forms.RadioButton();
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
            this.pnl_View.TabIndex = 190;
            // 
            // pnl_Menu
            // 
            this.pnl_Menu.BackColor = System.Drawing.Color.Bisque;
            this.pnl_Menu.Controls.Add(this.rdb_Sys);
            this.pnl_Menu.Controls.Add(this.rdb_Base);
            this.pnl_Menu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnl_Menu.Location = new System.Drawing.Point(0, 60);
            this.pnl_Menu.Name = "pnl_Menu";
            this.pnl_Menu.Size = new System.Drawing.Size(200, 735);
            this.pnl_Menu.TabIndex = 189;
            // 
            // rdb_Sys
            // 
            this.rdb_Sys.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Sys.BackColor = System.Drawing.Color.Gray;
            this.rdb_Sys.Checked = true;
            this.rdb_Sys.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Sys.FlatAppearance.BorderSize = 2;
            this.rdb_Sys.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Sys.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Sys.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Sys.ForeColor = System.Drawing.Color.Black;
            this.rdb_Sys.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Sys.Location = new System.Drawing.Point(20, 20);
            this.rdb_Sys.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Sys.Name = "rdb_Sys";
            this.rdb_Sys.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Sys.Size = new System.Drawing.Size(160, 85);
            this.rdb_Sys.TabIndex = 182;
            this.rdb_Sys.TabStop = true;
            this.rdb_Sys.Tag = "1";
            this.rdb_Sys.Text = "SYSTEM\r\nPOSITION";
            this.rdb_Sys.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Sys.UseVisualStyleBackColor = false;
            this.rdb_Sys.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Base
            // 
            this.rdb_Base.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Base.BackColor = System.Drawing.Color.Gray;
            this.rdb_Base.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Base.FlatAppearance.BorderSize = 2;
            this.rdb_Base.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Base.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Base.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Base.ForeColor = System.Drawing.Color.Black;
            this.rdb_Base.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Base.Location = new System.Drawing.Point(20, 125);
            this.rdb_Base.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Base.Name = "rdb_Base";
            this.rdb_Base.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Base.Size = new System.Drawing.Size(160, 85);
            this.rdb_Base.TabIndex = 183;
            this.rdb_Base.Tag = "1";
            this.rdb_Base.Text = "BASE\r\nPOSITION";
            this.rdb_Base.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Base.UseVisualStyleBackColor = false;
            this.rdb_Base.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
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
            this.lbl_Name.Text = "POSITION";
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
            // VwSett_Pos
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.pnl_Base);
            this.DoubleBuffered = true;
            this.Name = "VwSett_Pos";
            this.Size = new System.Drawing.Size(1900, 940);
            this.pnl_Base.ResumeLayout(false);
            this.pnl_Menu.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel pnl_Menu;
        private System.Windows.Forms.RadioButton rdb_Sys;
        private System.Windows.Forms.RadioButton rdb_Base;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btn_Save;
    }
}

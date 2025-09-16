
namespace SW25.GUI
{
    partial class VwSett_Mitn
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
            this.pnl_View = new System.Windows.Forms.Panel();
            this.ckb_AirPurge = new System.Windows.Forms.CheckBox();
            this.ckb_AllWater = new System.Windows.Forms.CheckBox();
            this.btn_DrsReplace = new System.Windows.Forms.Button();
            this.btn_WhlReplace = new System.Windows.Forms.Button();
            this.pnl_Menu = new System.Windows.Forms.FlowLayoutPanel();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.pnl_Base.SuspendLayout();
            this.pnl_View.SuspendLayout();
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
            this.flowLayoutPanel1.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(0, 795);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(200, 125);
            this.flowLayoutPanel1.TabIndex = 356;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.Transparent;
            this.pnl_View.Controls.Add(this.ckb_AirPurge);
            this.pnl_View.Controls.Add(this.ckb_AllWater);
            this.pnl_View.Controls.Add(this.btn_DrsReplace);
            this.pnl_View.Controls.Add(this.btn_WhlReplace);
            this.pnl_View.Location = new System.Drawing.Point(210, 10);
            this.pnl_View.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1660, 900);
            this.pnl_View.TabIndex = 189;
            // 
            // ckb_AirPurge
            // 
            this.ckb_AirPurge.Appearance = System.Windows.Forms.Appearance.Button;
            this.ckb_AirPurge.BackColor = System.Drawing.Color.LightGray;
            this.ckb_AirPurge.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.ckb_AirPurge.FlatAppearance.BorderSize = 2;
            this.ckb_AirPurge.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGreen;
            this.ckb_AirPurge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckb_AirPurge.Font = new System.Drawing.Font("Arial Black", 12F);
            this.ckb_AirPurge.Location = new System.Drawing.Point(230, 300);
            this.ckb_AirPurge.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.ckb_AirPurge.Name = "ckb_AirPurge";
            this.ckb_AirPurge.Size = new System.Drawing.Size(155, 120);
            this.ckb_AirPurge.TabIndex = 451;
            this.ckb_AirPurge.Tag = "PORBE\\nSHUTTER\\n";
            this.ckb_AirPurge.Text = "AIR PURGE\r\nON";
            this.ckb_AirPurge.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ckb_AirPurge.UseVisualStyleBackColor = false;
            this.ckb_AirPurge.Click += new System.EventHandler(this.ckb_AirPurge_Click);
            // 
            // ckb_AllWater
            // 
            this.ckb_AllWater.Appearance = System.Windows.Forms.Appearance.Button;
            this.ckb_AllWater.BackColor = System.Drawing.Color.LightGray;
            this.ckb_AllWater.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.ckb_AllWater.FlatAppearance.BorderSize = 2;
            this.ckb_AllWater.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGreen;
            this.ckb_AllWater.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.ckb_AllWater.Font = new System.Drawing.Font("Arial Black", 12F);
            this.ckb_AllWater.Location = new System.Drawing.Point(20, 300);
            this.ckb_AllWater.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.ckb_AllWater.Name = "ckb_AllWater";
            this.ckb_AllWater.Size = new System.Drawing.Size(155, 120);
            this.ckb_AllWater.TabIndex = 450;
            this.ckb_AllWater.Tag = "PORBE\\nSHUTTER\\n";
            this.ckb_AllWater.Text = "ALL WATER\r\nVALVE\r\nON";
            this.ckb_AllWater.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.ckb_AllWater.UseVisualStyleBackColor = false;
            this.ckb_AllWater.Click += new System.EventHandler(this.ckb_AllWater_Click);
            // 
            // btn_DrsReplace
            // 
            this.btn_DrsReplace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btn_DrsReplace.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_DrsReplace.FlatAppearance.BorderSize = 0;
            this.btn_DrsReplace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_DrsReplace.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_DrsReplace.ForeColor = System.Drawing.Color.White;
            this.btn_DrsReplace.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_DrsReplace.Location = new System.Drawing.Point(230, 20);
            this.btn_DrsReplace.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_DrsReplace.Name = "btn_DrsReplace";
            this.btn_DrsReplace.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_DrsReplace.Size = new System.Drawing.Size(190, 120);
            this.btn_DrsReplace.TabIndex = 373;
            this.btn_DrsReplace.Text = "MOVE\r\nDRESSER REPLACE";
            this.btn_DrsReplace.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_DrsReplace.UseVisualStyleBackColor = false;
            this.btn_DrsReplace.Click += new System.EventHandler(this.btn_DrsReplace_Click);
            // 
            // btn_WhlReplace
            // 
            this.btn_WhlReplace.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btn_WhlReplace.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_WhlReplace.FlatAppearance.BorderSize = 0;
            this.btn_WhlReplace.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_WhlReplace.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_WhlReplace.ForeColor = System.Drawing.Color.White;
            this.btn_WhlReplace.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_WhlReplace.Location = new System.Drawing.Point(20, 20);
            this.btn_WhlReplace.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_WhlReplace.Name = "btn_WhlReplace";
            this.btn_WhlReplace.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_WhlReplace.Size = new System.Drawing.Size(190, 120);
            this.btn_WhlReplace.TabIndex = 372;
            this.btn_WhlReplace.Text = "MOVE\r\nWHEEL REPLACE";
            this.btn_WhlReplace.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_WhlReplace.UseVisualStyleBackColor = false;
            this.btn_WhlReplace.Click += new System.EventHandler(this.btn_WhlReplace_Click);
            // 
            // pnl_Menu
            // 
            this.pnl_Menu.BackColor = System.Drawing.Color.Bisque;
            this.pnl_Menu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnl_Menu.Location = new System.Drawing.Point(0, 60);
            this.pnl_Menu.Name = "pnl_Menu";
            this.pnl_Menu.Size = new System.Drawing.Size(200, 735);
            this.pnl_Menu.TabIndex = 188;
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
            this.lbl_Name.Text = "MAINTENANCE";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwSett_Mitn
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.pnl_Base);
            this.DoubleBuffered = true;
            this.Name = "VwSett_Mitn";
            this.Size = new System.Drawing.Size(1900, 940);
            this.pnl_Base.ResumeLayout(false);
            this.pnl_View.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.FlowLayoutPanel pnl_Menu;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Button btn_DrsReplace;
        private System.Windows.Forms.Button btn_WhlReplace;
        private System.Windows.Forms.CheckBox ckb_AirPurge;
        private System.Windows.Forms.CheckBox ckb_AllWater;
    }
}

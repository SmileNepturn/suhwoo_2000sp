
namespace SW25.GUI
{
    partial class VwSett_Err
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
            this.rdb_List = new System.Windows.Forms.RadioButton();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.rdb_Hist = new System.Windows.Forms.RadioButton();
            this.pnl_Base.SuspendLayout();
            this.pnl_Menu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.AntiqueWhite;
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
            this.pnl_View.TabIndex = 192;
            // 
            // pnl_Menu
            // 
            this.pnl_Menu.BackColor = System.Drawing.Color.Bisque;
            this.pnl_Menu.Controls.Add(this.rdb_List);
            this.pnl_Menu.Controls.Add(this.rdb_Hist);
            this.pnl_Menu.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.pnl_Menu.Location = new System.Drawing.Point(0, 60);
            this.pnl_Menu.Name = "pnl_Menu";
            this.pnl_Menu.Size = new System.Drawing.Size(200, 860);
            this.pnl_Menu.TabIndex = 191;
            // 
            // rdb_List
            // 
            this.rdb_List.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_List.BackColor = System.Drawing.Color.Gray;
            this.rdb_List.Checked = true;
            this.rdb_List.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_List.FlatAppearance.BorderSize = 2;
            this.rdb_List.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_List.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_List.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_List.ForeColor = System.Drawing.Color.Black;
            this.rdb_List.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_List.Location = new System.Drawing.Point(20, 20);
            this.rdb_List.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_List.Name = "rdb_List";
            this.rdb_List.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_List.Size = new System.Drawing.Size(160, 85);
            this.rdb_List.TabIndex = 182;
            this.rdb_List.Tag = "1";
            this.rdb_List.Text = "LIST";
            this.rdb_List.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_List.UseVisualStyleBackColor = false;
            this.rdb_List.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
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
            this.lbl_Name.Text = "ERROR";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdb_Hist
            // 
            this.rdb_Hist.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Hist.BackColor = System.Drawing.Color.Gray;
            this.rdb_Hist.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Hist.FlatAppearance.BorderSize = 2;
            this.rdb_Hist.FlatAppearance.CheckedBackColor = System.Drawing.Color.Orange;
            this.rdb_Hist.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Hist.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Hist.ForeColor = System.Drawing.Color.Black;
            this.rdb_Hist.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Hist.Location = new System.Drawing.Point(20, 125);
            this.rdb_Hist.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.rdb_Hist.Name = "rdb_Hist";
            this.rdb_Hist.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Hist.Size = new System.Drawing.Size(160, 85);
            this.rdb_Hist.TabIndex = 183;
            this.rdb_Hist.Tag = "1";
            this.rdb_Hist.Text = "HISTORY";
            this.rdb_Hist.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Hist.UseVisualStyleBackColor = false;
            this.rdb_Hist.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // VwSett_Err
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.pnl_Base);
            this.Name = "VwSett_Err";
            this.Size = new System.Drawing.Size(1900, 940);
            this.pnl_Base.ResumeLayout(false);
            this.pnl_Menu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel pnl_Menu;
        private System.Windows.Forms.RadioButton rdb_List;
        private System.Windows.Forms.RadioButton rdb_Hist;
    }
}

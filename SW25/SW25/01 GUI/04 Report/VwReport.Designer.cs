
namespace SW25.GUI
{
    partial class VwReport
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
            this.pnl_SubMenu = new System.Windows.Forms.FlowLayoutPanel();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.rdb_Alarm = new SwComponent.ExRadioButton();
            this.rdb_SPC = new SwComponent.ExRadioButton();
            this.rdb_ErrorList = new SwComponent.ExRadioButton();
            this.btn_Save = new System.Windows.Forms.Button();
            this.pnl_SubMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Location = new System.Drawing.Point(160, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1700, 920);
            this.pnl_View.TabIndex = 195;
            // 
            // pnl_SubMenu
            // 
            this.pnl_SubMenu.BackColor = System.Drawing.Color.DimGray;
            this.pnl_SubMenu.Controls.Add(this.lbl_Name);
            this.pnl_SubMenu.Controls.Add(this.rdb_Alarm);
            this.pnl_SubMenu.Controls.Add(this.rdb_SPC);
            this.pnl_SubMenu.Controls.Add(this.rdb_ErrorList);
            this.pnl_SubMenu.Location = new System.Drawing.Point(10, 10);
            this.pnl_SubMenu.Name = "pnl_SubMenu";
            this.pnl_SubMenu.Size = new System.Drawing.Size(150, 772);
            this.pnl_SubMenu.TabIndex = 194;
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.lbl_Name.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.Location = new System.Drawing.Point(3, 0);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(139, 40);
            this.lbl_Name.TabIndex = 453;
            this.lbl_Name.Text = "REPORT";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdb_Alarm
            // 
            this.rdb_Alarm.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Alarm.BackColor = System.Drawing.Color.Gray;
            this.rdb_Alarm.BorderColor = System.Drawing.Color.Black;
            this.rdb_Alarm.BorderWidth = 0;
            this.rdb_Alarm.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Alarm.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Alarm.CornerRadius = 5;
            this.rdb_Alarm.FlatAppearance.BorderSize = 0;
            this.rdb_Alarm.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Alarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Alarm.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Alarm.ForeColor = System.Drawing.Color.Black;
            this.rdb_Alarm.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Alarm.Location = new System.Drawing.Point(0, 50);
            this.rdb_Alarm.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Alarm.Name = "rdb_Alarm";
            this.rdb_Alarm.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Alarm.Size = new System.Drawing.Size(150, 60);
            this.rdb_Alarm.TabIndex = 187;
            this.rdb_Alarm.TabStop = true;
            this.rdb_Alarm.Text = "ALARM";
            this.rdb_Alarm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Alarm.UseVisualStyleBackColor = false;
            this.rdb_Alarm.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_SPC
            // 
            this.rdb_SPC.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_SPC.BackColor = System.Drawing.Color.Gray;
            this.rdb_SPC.BorderColor = System.Drawing.Color.Black;
            this.rdb_SPC.BorderWidth = 0;
            this.rdb_SPC.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_SPC.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_SPC.CornerRadius = 5;
            this.rdb_SPC.FlatAppearance.BorderSize = 0;
            this.rdb_SPC.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_SPC.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_SPC.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_SPC.ForeColor = System.Drawing.Color.Black;
            this.rdb_SPC.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_SPC.Location = new System.Drawing.Point(0, 120);
            this.rdb_SPC.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_SPC.Name = "rdb_SPC";
            this.rdb_SPC.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_SPC.Size = new System.Drawing.Size(150, 60);
            this.rdb_SPC.TabIndex = 188;
            this.rdb_SPC.TabStop = true;
            this.rdb_SPC.Text = "SPC";
            this.rdb_SPC.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_SPC.UseVisualStyleBackColor = false;
            this.rdb_SPC.Visible = false;
            this.rdb_SPC.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_ErrorList
            // 
            this.rdb_ErrorList.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_ErrorList.BackColor = System.Drawing.Color.Gray;
            this.rdb_ErrorList.BorderColor = System.Drawing.Color.Black;
            this.rdb_ErrorList.BorderWidth = 0;
            this.rdb_ErrorList.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_ErrorList.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_ErrorList.CornerRadius = 5;
            this.rdb_ErrorList.FlatAppearance.BorderSize = 0;
            this.rdb_ErrorList.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_ErrorList.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_ErrorList.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_ErrorList.ForeColor = System.Drawing.Color.Black;
            this.rdb_ErrorList.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_ErrorList.Location = new System.Drawing.Point(0, 190);
            this.rdb_ErrorList.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_ErrorList.Name = "rdb_ErrorList";
            this.rdb_ErrorList.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_ErrorList.Size = new System.Drawing.Size(150, 60);
            this.rdb_ErrorList.TabIndex = 454;
            this.rdb_ErrorList.TabStop = true;
            this.rdb_ErrorList.Text = "ERROR LIST";
            this.rdb_ErrorList.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_ErrorList.UseVisualStyleBackColor = false;
            this.rdb_ErrorList.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Save.FlatAppearance.BorderSize = 2;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.Black;
            this.btn_Save.Location = new System.Drawing.Point(10, 805);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(142, 80);
            this.btn_Save.TabIndex = 352;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // VwReport
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.Controls.Add(this.btn_Save);
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.pnl_SubMenu);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwReport";
            this.Size = new System.Drawing.Size(1730, 920);
            this.pnl_SubMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel pnl_SubMenu;
        private SwComponent.ExRadioButton rdb_Alarm;
        private SwComponent.ExRadioButton rdb_SPC;
        private System.Windows.Forms.Label lbl_Name;
        private SwComponent.ExRadioButton rdb_ErrorList;
        private System.Windows.Forms.Button btn_Save;
    }
}

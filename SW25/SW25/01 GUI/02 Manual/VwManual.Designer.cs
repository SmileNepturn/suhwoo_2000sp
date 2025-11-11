
namespace SW25.GUI
{
    partial class VwManual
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
            this.rdb_General = new SwComponent.ExRadioButton();
            this.rdb_Loader = new SwComponent.ExRadioButton();
            this.rdb_Picker = new SwComponent.ExRadioButton();
            this.rdb_Stage1 = new SwComponent.ExRadioButton();
            this.rdb_Stage2 = new SwComponent.ExRadioButton();
            this.rdb_Dryer = new SwComponent.ExRadioButton();
            this.rdb_Dressing = new SwComponent.ExRadioButton();
            this.rdb_Table = new SwComponent.ExRadioButton();
            this.btn_Reset = new System.Windows.Forms.Button();
            this.pnl_SubMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Location = new System.Drawing.Point(160, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1570, 920);
            this.pnl_View.TabIndex = 195;
            // 
            // pnl_SubMenu
            // 
            this.pnl_SubMenu.BackColor = System.Drawing.Color.Transparent;
            this.pnl_SubMenu.Controls.Add(this.lbl_Name);
            this.pnl_SubMenu.Controls.Add(this.rdb_General);
            this.pnl_SubMenu.Controls.Add(this.rdb_Loader);
            this.pnl_SubMenu.Controls.Add(this.rdb_Picker);
            this.pnl_SubMenu.Controls.Add(this.rdb_Stage1);
            this.pnl_SubMenu.Controls.Add(this.rdb_Stage2);
            this.pnl_SubMenu.Controls.Add(this.rdb_Dryer);
            this.pnl_SubMenu.Controls.Add(this.rdb_Dressing);
            this.pnl_SubMenu.Controls.Add(this.rdb_Table);
            this.pnl_SubMenu.Location = new System.Drawing.Point(10, 10);
            this.pnl_SubMenu.Name = "pnl_SubMenu";
            this.pnl_SubMenu.Size = new System.Drawing.Size(150, 695);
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
            this.lbl_Name.Text = "MANUAL";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdb_General
            // 
            this.rdb_General.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_General.BackColor = System.Drawing.Color.Gray;
            this.rdb_General.BorderColor = System.Drawing.Color.Black;
            this.rdb_General.BorderWidth = 0;
            this.rdb_General.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_General.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_General.CornerRadius = 5;
            this.rdb_General.FlatAppearance.BorderSize = 0;
            this.rdb_General.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_General.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_General.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_General.ForeColor = System.Drawing.Color.Black;
            this.rdb_General.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_General.Location = new System.Drawing.Point(0, 50);
            this.rdb_General.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_General.Name = "rdb_General";
            this.rdb_General.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_General.Size = new System.Drawing.Size(150, 60);
            this.rdb_General.TabIndex = 187;
            this.rdb_General.TabStop = true;
            this.rdb_General.Text = "GENERAL";
            this.rdb_General.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_General.UseVisualStyleBackColor = false;
            this.rdb_General.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Loader
            // 
            this.rdb_Loader.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Loader.BackColor = System.Drawing.Color.Gray;
            this.rdb_Loader.BorderColor = System.Drawing.Color.Black;
            this.rdb_Loader.BorderWidth = 0;
            this.rdb_Loader.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Loader.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Loader.CornerRadius = 5;
            this.rdb_Loader.FlatAppearance.BorderSize = 0;
            this.rdb_Loader.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Loader.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Loader.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Loader.ForeColor = System.Drawing.Color.Black;
            this.rdb_Loader.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Loader.Location = new System.Drawing.Point(0, 120);
            this.rdb_Loader.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Loader.Name = "rdb_Loader";
            this.rdb_Loader.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Loader.Size = new System.Drawing.Size(150, 60);
            this.rdb_Loader.TabIndex = 188;
            this.rdb_Loader.TabStop = true;
            this.rdb_Loader.Text = "LOADER";
            this.rdb_Loader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Loader.UseVisualStyleBackColor = false;
            this.rdb_Loader.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Picker
            // 
            this.rdb_Picker.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Picker.BackColor = System.Drawing.Color.Gray;
            this.rdb_Picker.BorderColor = System.Drawing.Color.Black;
            this.rdb_Picker.BorderWidth = 0;
            this.rdb_Picker.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Picker.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Picker.CornerRadius = 5;
            this.rdb_Picker.FlatAppearance.BorderSize = 0;
            this.rdb_Picker.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Picker.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Picker.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Picker.ForeColor = System.Drawing.Color.Black;
            this.rdb_Picker.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Picker.Location = new System.Drawing.Point(0, 190);
            this.rdb_Picker.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Picker.Name = "rdb_Picker";
            this.rdb_Picker.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Picker.Size = new System.Drawing.Size(150, 60);
            this.rdb_Picker.TabIndex = 455;
            this.rdb_Picker.TabStop = true;
            this.rdb_Picker.Text = "PICKER";
            this.rdb_Picker.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Picker.UseVisualStyleBackColor = false;
            this.rdb_Picker.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Stage1
            // 
            this.rdb_Stage1.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage1.BackColor = System.Drawing.Color.Gray;
            this.rdb_Stage1.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage1.BorderWidth = 0;
            this.rdb_Stage1.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Stage1.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Stage1.CornerRadius = 5;
            this.rdb_Stage1.FlatAppearance.BorderSize = 0;
            this.rdb_Stage1.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Stage1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage1.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage1.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage1.Location = new System.Drawing.Point(0, 260);
            this.rdb_Stage1.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Stage1.Name = "rdb_Stage1";
            this.rdb_Stage1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Stage1.Size = new System.Drawing.Size(150, 60);
            this.rdb_Stage1.TabIndex = 456;
            this.rdb_Stage1.TabStop = true;
            this.rdb_Stage1.Text = "STAGE1";
            this.rdb_Stage1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage1.UseVisualStyleBackColor = false;
            this.rdb_Stage1.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Stage2
            // 
            this.rdb_Stage2.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Stage2.BackColor = System.Drawing.Color.Gray;
            this.rdb_Stage2.BorderColor = System.Drawing.Color.Black;
            this.rdb_Stage2.BorderWidth = 0;
            this.rdb_Stage2.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Stage2.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Stage2.CornerRadius = 5;
            this.rdb_Stage2.FlatAppearance.BorderSize = 0;
            this.rdb_Stage2.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Stage2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Stage2.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Stage2.ForeColor = System.Drawing.Color.Black;
            this.rdb_Stage2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Stage2.Location = new System.Drawing.Point(0, 330);
            this.rdb_Stage2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Stage2.Name = "rdb_Stage2";
            this.rdb_Stage2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Stage2.Size = new System.Drawing.Size(150, 60);
            this.rdb_Stage2.TabIndex = 454;
            this.rdb_Stage2.TabStop = true;
            this.rdb_Stage2.Text = "STAGE2";
            this.rdb_Stage2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Stage2.UseVisualStyleBackColor = false;
            this.rdb_Stage2.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Dryer
            // 
            this.rdb_Dryer.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Dryer.BackColor = System.Drawing.Color.Gray;
            this.rdb_Dryer.BorderColor = System.Drawing.Color.Black;
            this.rdb_Dryer.BorderWidth = 0;
            this.rdb_Dryer.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Dryer.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Dryer.CornerRadius = 5;
            this.rdb_Dryer.FlatAppearance.BorderSize = 0;
            this.rdb_Dryer.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Dryer.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Dryer.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Dryer.ForeColor = System.Drawing.Color.Black;
            this.rdb_Dryer.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Dryer.Location = new System.Drawing.Point(0, 400);
            this.rdb_Dryer.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Dryer.Name = "rdb_Dryer";
            this.rdb_Dryer.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Dryer.Size = new System.Drawing.Size(150, 60);
            this.rdb_Dryer.TabIndex = 457;
            this.rdb_Dryer.TabStop = true;
            this.rdb_Dryer.Text = "DRAYER";
            this.rdb_Dryer.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Dryer.UseVisualStyleBackColor = false;
            this.rdb_Dryer.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Dressing
            // 
            this.rdb_Dressing.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Dressing.BackColor = System.Drawing.Color.Gray;
            this.rdb_Dressing.BorderColor = System.Drawing.Color.Black;
            this.rdb_Dressing.BorderWidth = 0;
            this.rdb_Dressing.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Dressing.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Dressing.CornerRadius = 5;
            this.rdb_Dressing.FlatAppearance.BorderSize = 0;
            this.rdb_Dressing.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Dressing.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Dressing.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Dressing.ForeColor = System.Drawing.Color.Black;
            this.rdb_Dressing.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Dressing.Location = new System.Drawing.Point(0, 470);
            this.rdb_Dressing.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Dressing.Name = "rdb_Dressing";
            this.rdb_Dressing.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Dressing.Size = new System.Drawing.Size(150, 60);
            this.rdb_Dressing.TabIndex = 458;
            this.rdb_Dressing.TabStop = true;
            this.rdb_Dressing.Text = "DRESSING";
            this.rdb_Dressing.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Dressing.UseVisualStyleBackColor = false;
            this.rdb_Dressing.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Table
            // 
            this.rdb_Table.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Table.BackColor = System.Drawing.Color.Gray;
            this.rdb_Table.BorderColor = System.Drawing.Color.Black;
            this.rdb_Table.BorderWidth = 0;
            this.rdb_Table.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Table.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Table.CornerRadius = 5;
            this.rdb_Table.FlatAppearance.BorderSize = 0;
            this.rdb_Table.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Table.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Table.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Table.ForeColor = System.Drawing.Color.Black;
            this.rdb_Table.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Table.Location = new System.Drawing.Point(0, 540);
            this.rdb_Table.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Table.Name = "rdb_Table";
            this.rdb_Table.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Table.Size = new System.Drawing.Size(150, 60);
            this.rdb_Table.TabIndex = 459;
            this.rdb_Table.TabStop = true;
            this.rdb_Table.Text = "TABLE";
            this.rdb_Table.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Table.UseVisualStyleBackColor = false;
            this.rdb_Table.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // btn_Reset
            // 
            this.btn_Reset.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Reset.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Reset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Reset.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.btn_Reset.ForeColor = System.Drawing.Color.Black;
            this.btn_Reset.Location = new System.Drawing.Point(10, 762);
            this.btn_Reset.Margin = new System.Windows.Forms.Padding(10, 0, 0, 10);
            this.btn_Reset.Name = "btn_Reset";
            this.btn_Reset.Size = new System.Drawing.Size(140, 115);
            this.btn_Reset.TabIndex = 324;
            this.btn_Reset.Text = "RESET";
            this.btn_Reset.UseVisualStyleBackColor = false;
            this.btn_Reset.Click += new System.EventHandler(this.btn_Reset_Click);
            // 
            // VwManual
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.Controls.Add(this.btn_Reset);
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.pnl_SubMenu);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwManual";
            this.Size = new System.Drawing.Size(1730, 920);
            this.pnl_SubMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel pnl_SubMenu;
        private SwComponent.ExRadioButton rdb_General;
        private SwComponent.ExRadioButton rdb_Loader;
        private System.Windows.Forms.Label lbl_Name;
        private SwComponent.ExRadioButton rdb_Picker;
        private SwComponent.ExRadioButton rdb_Stage1;
        private SwComponent.ExRadioButton rdb_Stage2;
        private SwComponent.ExRadioButton rdb_Dryer;
        private SwComponent.ExRadioButton rdb_Dressing;
        private SwComponent.ExRadioButton rdb_Table;
        private System.Windows.Forms.Button btn_Reset;
    }
}


namespace SW25.GUI
{
    partial class VwOption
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
            this.rdb_Grind = new SwComponent.ExRadioButton();
            this.rdb_Handler = new SwComponent.ExRadioButton();
            this.rdb_Measure = new SwComponent.ExRadioButton();
            this.rdb_Level = new SwComponent.ExRadioButton();
            this.rdb_Laser = new SwComponent.ExRadioButton();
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
            this.pnl_SubMenu.BackColor = System.Drawing.Color.Transparent;
            this.pnl_SubMenu.Controls.Add(this.lbl_Name);
            this.pnl_SubMenu.Controls.Add(this.rdb_General);
            this.pnl_SubMenu.Controls.Add(this.rdb_Grind);
            this.pnl_SubMenu.Controls.Add(this.rdb_Handler);
            this.pnl_SubMenu.Controls.Add(this.rdb_Measure);
            this.pnl_SubMenu.Controls.Add(this.rdb_Laser);
            this.pnl_SubMenu.Controls.Add(this.rdb_Level);
            this.pnl_SubMenu.Location = new System.Drawing.Point(10, 10);
            this.pnl_SubMenu.Name = "pnl_SubMenu";
            this.pnl_SubMenu.Size = new System.Drawing.Size(150, 920);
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
            this.lbl_Name.Text = "OPTION";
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
            // rdb_Grind
            // 
            this.rdb_Grind.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Grind.BackColor = System.Drawing.Color.Gray;
            this.rdb_Grind.BorderColor = System.Drawing.Color.Black;
            this.rdb_Grind.BorderWidth = 0;
            this.rdb_Grind.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Grind.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Grind.CornerRadius = 5;
            this.rdb_Grind.FlatAppearance.BorderSize = 0;
            this.rdb_Grind.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Grind.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Grind.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Grind.ForeColor = System.Drawing.Color.Black;
            this.rdb_Grind.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Grind.Location = new System.Drawing.Point(0, 120);
            this.rdb_Grind.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Grind.Name = "rdb_Grind";
            this.rdb_Grind.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Grind.Size = new System.Drawing.Size(150, 60);
            this.rdb_Grind.TabIndex = 188;
            this.rdb_Grind.TabStop = true;
            this.rdb_Grind.Text = "GRIND";
            this.rdb_Grind.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Grind.UseVisualStyleBackColor = false;
            this.rdb_Grind.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Handler
            // 
            this.rdb_Handler.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Handler.BackColor = System.Drawing.Color.Gray;
            this.rdb_Handler.BorderColor = System.Drawing.Color.Black;
            this.rdb_Handler.BorderWidth = 0;
            this.rdb_Handler.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Handler.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Handler.CornerRadius = 5;
            this.rdb_Handler.FlatAppearance.BorderSize = 0;
            this.rdb_Handler.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Handler.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Handler.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Handler.ForeColor = System.Drawing.Color.Black;
            this.rdb_Handler.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Handler.Location = new System.Drawing.Point(0, 190);
            this.rdb_Handler.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Handler.Name = "rdb_Handler";
            this.rdb_Handler.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Handler.Size = new System.Drawing.Size(150, 60);
            this.rdb_Handler.TabIndex = 455;
            this.rdb_Handler.TabStop = true;
            this.rdb_Handler.Text = "HANDLER";
            this.rdb_Handler.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Handler.UseVisualStyleBackColor = false;
            this.rdb_Handler.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Measure
            // 
            this.rdb_Measure.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Measure.BackColor = System.Drawing.Color.Gray;
            this.rdb_Measure.BorderColor = System.Drawing.Color.Black;
            this.rdb_Measure.BorderWidth = 0;
            this.rdb_Measure.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Measure.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Measure.CornerRadius = 5;
            this.rdb_Measure.FlatAppearance.BorderSize = 0;
            this.rdb_Measure.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Measure.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Measure.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Measure.ForeColor = System.Drawing.Color.Black;
            this.rdb_Measure.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Measure.Location = new System.Drawing.Point(0, 260);
            this.rdb_Measure.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Measure.Name = "rdb_Measure";
            this.rdb_Measure.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Measure.Size = new System.Drawing.Size(150, 60);
            this.rdb_Measure.TabIndex = 456;
            this.rdb_Measure.TabStop = true;
            this.rdb_Measure.Text = "MEASURE";
            this.rdb_Measure.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Measure.UseVisualStyleBackColor = false;
            this.rdb_Measure.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Level
            // 
            this.rdb_Level.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Level.BackColor = System.Drawing.Color.Gray;
            this.rdb_Level.BorderColor = System.Drawing.Color.Black;
            this.rdb_Level.BorderWidth = 0;
            this.rdb_Level.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Level.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Level.CornerRadius = 5;
            this.rdb_Level.FlatAppearance.BorderSize = 0;
            this.rdb_Level.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Level.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Level.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Level.ForeColor = System.Drawing.Color.Black;
            this.rdb_Level.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Level.Location = new System.Drawing.Point(0, 400);
            this.rdb_Level.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Level.Name = "rdb_Level";
            this.rdb_Level.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Level.Size = new System.Drawing.Size(150, 60);
            this.rdb_Level.TabIndex = 454;
            this.rdb_Level.TabStop = true;
            this.rdb_Level.Text = "LEVEL";
            this.rdb_Level.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Level.UseVisualStyleBackColor = false;
            this.rdb_Level.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Laser
            // 
            this.rdb_Laser.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Laser.BackColor = System.Drawing.Color.Gray;
            this.rdb_Laser.BorderColor = System.Drawing.Color.Black;
            this.rdb_Laser.BorderWidth = 0;
            this.rdb_Laser.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Laser.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Laser.CornerRadius = 5;
            this.rdb_Laser.FlatAppearance.BorderSize = 0;
            this.rdb_Laser.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Laser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Laser.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Laser.ForeColor = System.Drawing.Color.Black;
            this.rdb_Laser.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Laser.Location = new System.Drawing.Point(0, 330);
            this.rdb_Laser.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Laser.Name = "rdb_Laser";
            this.rdb_Laser.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Laser.Size = new System.Drawing.Size(150, 60);
            this.rdb_Laser.TabIndex = 457;
            this.rdb_Laser.TabStop = true;
            this.rdb_Laser.Text = "LASER";
            this.rdb_Laser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Laser.UseVisualStyleBackColor = false;
            this.rdb_Laser.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // VwOption
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.pnl_SubMenu);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwOption";
            this.Size = new System.Drawing.Size(1730, 920);
            this.pnl_SubMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel pnl_SubMenu;
        private SwComponent.ExRadioButton rdb_General;
        private SwComponent.ExRadioButton rdb_Grind;
        private System.Windows.Forms.Label lbl_Name;
        private SwComponent.ExRadioButton rdb_Handler;
        private SwComponent.ExRadioButton rdb_Measure;
        private SwComponent.ExRadioButton rdb_Level;
        private SwComponent.ExRadioButton rdb_Laser;
    }
}

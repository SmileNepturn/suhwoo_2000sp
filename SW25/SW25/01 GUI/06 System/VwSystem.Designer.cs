
namespace SW25.GUI
{
    partial class VwSystem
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
            this.rdb_DIO = new SwComponent.ExRadioButton();
            this.rdb_AIO = new SwComponent.ExRadioButton();
            this.rdb_Motion = new SwComponent.ExRadioButton();
            this.rdb_Spindle = new SwComponent.ExRadioButton();
            this.rdb_Probe = new SwComponent.ExRadioButton();
            this.rdb_Laser = new SwComponent.ExRadioButton();
            this.rdb_Tower = new SwComponent.ExRadioButton();
            this.rdb_Master = new SwComponent.ExRadioButton();
            this.rdb_Vision = new SwComponent.ExRadioButton();
            this.btn_Save = new System.Windows.Forms.Button();
            this.rdb_Vision = new SwComponent.ExRadioButton();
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
            this.pnl_SubMenu.Controls.Add(this.rdb_DIO);
            this.pnl_SubMenu.Controls.Add(this.rdb_AIO);
            this.pnl_SubMenu.Controls.Add(this.rdb_Motion);
            this.pnl_SubMenu.Controls.Add(this.rdb_Spindle);
            this.pnl_SubMenu.Controls.Add(this.rdb_Probe);
            this.pnl_SubMenu.Controls.Add(this.rdb_Laser);
            this.pnl_SubMenu.Controls.Add(this.rdb_Tower);
            this.pnl_SubMenu.Controls.Add(this.rdb_Vision);
            this.pnl_SubMenu.Controls.Add(this.rdb_Master);
            this.pnl_SubMenu.Controls.Add(this.rdb_Vision);
            this.pnl_SubMenu.Location = new System.Drawing.Point(10, 10);
            this.pnl_SubMenu.Name = "pnl_SubMenu";
            this.pnl_SubMenu.Size = new System.Drawing.Size(150, 711);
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
            this.lbl_Name.Text = "SYSTEM";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // rdb_DIO
            // 
            this.rdb_DIO.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_DIO.BackColor = System.Drawing.Color.Gray;
            this.rdb_DIO.BorderColor = System.Drawing.Color.Black;
            this.rdb_DIO.BorderWidth = 0;
            this.rdb_DIO.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_DIO.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_DIO.CornerRadius = 5;
            this.rdb_DIO.FlatAppearance.BorderSize = 0;
            this.rdb_DIO.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_DIO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_DIO.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_DIO.ForeColor = System.Drawing.Color.Black;
            this.rdb_DIO.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_DIO.Location = new System.Drawing.Point(0, 50);
            this.rdb_DIO.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_DIO.Name = "rdb_DIO";
            this.rdb_DIO.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_DIO.Size = new System.Drawing.Size(150, 60);
            this.rdb_DIO.TabIndex = 187;
            this.rdb_DIO.TabStop = true;
            this.rdb_DIO.Text = "DIGITAL I/O";
            this.rdb_DIO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_DIO.UseVisualStyleBackColor = false;
            this.rdb_DIO.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_AIO
            // 
            this.rdb_AIO.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_AIO.BackColor = System.Drawing.Color.Gray;
            this.rdb_AIO.BorderColor = System.Drawing.Color.Black;
            this.rdb_AIO.BorderWidth = 0;
            this.rdb_AIO.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_AIO.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_AIO.CornerRadius = 5;
            this.rdb_AIO.FlatAppearance.BorderSize = 0;
            this.rdb_AIO.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_AIO.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_AIO.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_AIO.ForeColor = System.Drawing.Color.Black;
            this.rdb_AIO.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_AIO.Location = new System.Drawing.Point(0, 120);
            this.rdb_AIO.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_AIO.Name = "rdb_AIO";
            this.rdb_AIO.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_AIO.Size = new System.Drawing.Size(150, 60);
            this.rdb_AIO.TabIndex = 459;
            this.rdb_AIO.TabStop = true;
            this.rdb_AIO.Text = "ANALOG I/O";
            this.rdb_AIO.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_AIO.UseVisualStyleBackColor = false;
            this.rdb_AIO.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Motion
            // 
            this.rdb_Motion.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Motion.BackColor = System.Drawing.Color.Gray;
            this.rdb_Motion.BorderColor = System.Drawing.Color.Black;
            this.rdb_Motion.BorderWidth = 0;
            this.rdb_Motion.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Motion.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Motion.CornerRadius = 5;
            this.rdb_Motion.FlatAppearance.BorderSize = 0;
            this.rdb_Motion.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Motion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Motion.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Motion.ForeColor = System.Drawing.Color.Black;
            this.rdb_Motion.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Motion.Location = new System.Drawing.Point(0, 190);
            this.rdb_Motion.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Motion.Name = "rdb_Motion";
            this.rdb_Motion.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Motion.Size = new System.Drawing.Size(150, 60);
            this.rdb_Motion.TabIndex = 188;
            this.rdb_Motion.TabStop = true;
            this.rdb_Motion.Text = "MOTION";
            this.rdb_Motion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Motion.UseVisualStyleBackColor = false;
            this.rdb_Motion.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Spindle
            // 
            this.rdb_Spindle.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Spindle.BackColor = System.Drawing.Color.Gray;
            this.rdb_Spindle.BorderColor = System.Drawing.Color.Black;
            this.rdb_Spindle.BorderWidth = 0;
            this.rdb_Spindle.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Spindle.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Spindle.CornerRadius = 5;
            this.rdb_Spindle.FlatAppearance.BorderSize = 0;
            this.rdb_Spindle.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Spindle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Spindle.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Spindle.ForeColor = System.Drawing.Color.Black;
            this.rdb_Spindle.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Spindle.Location = new System.Drawing.Point(0, 260);
            this.rdb_Spindle.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Spindle.Name = "rdb_Spindle";
            this.rdb_Spindle.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Spindle.Size = new System.Drawing.Size(150, 60);
            this.rdb_Spindle.TabIndex = 455;
            this.rdb_Spindle.TabStop = true;
            this.rdb_Spindle.Text = "SPINDLE";
            this.rdb_Spindle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Spindle.UseVisualStyleBackColor = false;
            this.rdb_Spindle.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Probe
            // 
            this.rdb_Probe.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Probe.BackColor = System.Drawing.Color.Gray;
            this.rdb_Probe.BorderColor = System.Drawing.Color.Black;
            this.rdb_Probe.BorderWidth = 0;
            this.rdb_Probe.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Probe.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Probe.CornerRadius = 5;
            this.rdb_Probe.FlatAppearance.BorderSize = 0;
            this.rdb_Probe.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Probe.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Probe.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Probe.ForeColor = System.Drawing.Color.Black;
            this.rdb_Probe.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Probe.Location = new System.Drawing.Point(0, 330);
            this.rdb_Probe.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Probe.Name = "rdb_Probe";
            this.rdb_Probe.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Probe.Size = new System.Drawing.Size(150, 60);
            this.rdb_Probe.TabIndex = 456;
            this.rdb_Probe.TabStop = true;
            this.rdb_Probe.Text = "PROBE";
            this.rdb_Probe.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Probe.UseVisualStyleBackColor = false;
            this.rdb_Probe.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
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
            this.rdb_Laser.Location = new System.Drawing.Point(0, 400);
            this.rdb_Laser.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Laser.Name = "rdb_Laser";
            this.rdb_Laser.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Laser.Size = new System.Drawing.Size(150, 60);
            this.rdb_Laser.TabIndex = 454;
            this.rdb_Laser.TabStop = true;
            this.rdb_Laser.Text = "LASER";
            this.rdb_Laser.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Laser.UseVisualStyleBackColor = false;
            this.rdb_Laser.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Tower
            // 
            this.rdb_Tower.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Tower.BackColor = System.Drawing.Color.Gray;
            this.rdb_Tower.BorderColor = System.Drawing.Color.Black;
            this.rdb_Tower.BorderWidth = 0;
            this.rdb_Tower.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Tower.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Tower.CornerRadius = 5;
            this.rdb_Tower.FlatAppearance.BorderSize = 0;
            this.rdb_Tower.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Tower.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Tower.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Tower.ForeColor = System.Drawing.Color.Black;
            this.rdb_Tower.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Tower.Location = new System.Drawing.Point(0, 470);
            this.rdb_Tower.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Tower.Name = "rdb_Tower";
            this.rdb_Tower.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Tower.Size = new System.Drawing.Size(150, 60);
            this.rdb_Tower.TabIndex = 457;
            this.rdb_Tower.TabStop = true;
            this.rdb_Tower.Text = "TOWER LAMP";
            this.rdb_Tower.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Tower.UseVisualStyleBackColor = false;
            this.rdb_Tower.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Master
            // 
            this.rdb_Master.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Master.BackColor = System.Drawing.Color.Gray;
            this.rdb_Master.BorderColor = System.Drawing.Color.Black;
            this.rdb_Master.BorderWidth = 0;
            this.rdb_Master.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Master.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Master.CornerRadius = 5;
            this.rdb_Master.FlatAppearance.BorderSize = 0;
            this.rdb_Master.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Master.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Master.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Master.ForeColor = System.Drawing.Color.Black;
            this.rdb_Master.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Master.Location = new System.Drawing.Point(0, 610);
            this.rdb_Master.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Master.Name = "rdb_Master";
            this.rdb_Master.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Master.Size = new System.Drawing.Size(150, 60);
            this.rdb_Master.TabIndex = 458;
            this.rdb_Master.TabStop = true;
            this.rdb_Master.Text = "MASTER";
            this.rdb_Master.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Master.UseVisualStyleBackColor = false;
            this.rdb_Master.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Vision
            // 
            this.rdb_Vision.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Vision.BackColor = System.Drawing.Color.Gray;
            this.rdb_Vision.BorderColor = System.Drawing.Color.Black;
            this.rdb_Vision.BorderWidth = 0;
            this.rdb_Vision.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Vision.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Vision.CornerRadius = 5;
            this.rdb_Vision.FlatAppearance.BorderSize = 0;
            this.rdb_Vision.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Vision.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Vision.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Vision.ForeColor = System.Drawing.Color.Black;
            this.rdb_Vision.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Vision.Location = new System.Drawing.Point(0, 540);
            this.rdb_Vision.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Vision.Name = "rdb_Vision";
            this.rdb_Vision.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Vision.Size = new System.Drawing.Size(150, 60);
            this.rdb_Vision.TabIndex = 460;
            this.rdb_Vision.TabStop = true;
            this.rdb_Vision.Text = "VISION";
            this.rdb_Vision.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Vision.UseVisualStyleBackColor = false;
            this.rdb_Vision.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Save.FlatAppearance.BorderSize = 2;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.Black;
            this.btn_Save.Location = new System.Drawing.Point(10, 835);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(140, 75);
            this.btn_Save.TabIndex = 352;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // rdb_Vision
            // 
            this.rdb_Vision.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Vision.BackColor = System.Drawing.Color.Gray;
            this.rdb_Vision.BorderColor = System.Drawing.Color.Black;
            this.rdb_Vision.BorderWidth = 0;
            this.rdb_Vision.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Vision.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Vision.CornerRadius = 5;
            this.rdb_Vision.FlatAppearance.BorderSize = 0;
            this.rdb_Vision.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Vision.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Vision.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Vision.ForeColor = System.Drawing.Color.Black;
            this.rdb_Vision.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Vision.Location = new System.Drawing.Point(0, 610);
            this.rdb_Vision.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Vision.Name = "rdb_Vision";
            this.rdb_Vision.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Vision.Size = new System.Drawing.Size(150, 60);
            this.rdb_Vision.TabIndex = 460;
            this.rdb_Vision.TabStop = true;
            this.rdb_Vision.Text = "VISION";
            this.rdb_Vision.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Vision.UseVisualStyleBackColor = false;
            this.rdb_Vision.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // VwSystem
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.DimGray;
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.pnl_SubMenu);
            this.Controls.Add(this.btn_Save);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSystem";
            this.Size = new System.Drawing.Size(1730, 920);
            this.pnl_SubMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.FlowLayoutPanel pnl_SubMenu;
        private SwComponent.ExRadioButton rdb_DIO;
        private SwComponent.ExRadioButton rdb_Motion;
        private System.Windows.Forms.Label lbl_Name;
        private SwComponent.ExRadioButton rdb_Spindle;
        private SwComponent.ExRadioButton rdb_Probe;
        private SwComponent.ExRadioButton rdb_Laser;
        private SwComponent.ExRadioButton rdb_Tower;
        private SwComponent.ExRadioButton rdb_Master;
        private SwComponent.ExRadioButton rdb_AIO;
        private System.Windows.Forms.Button btn_Save;
        private SwComponent.ExRadioButton rdb_Vision;
    }
}

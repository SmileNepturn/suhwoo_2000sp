
namespace SW25.GUI
{
    partial class VwMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VwMain));
            this.pnl_View = new System.Windows.Forms.Panel();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdb_Main = new System.Windows.Forms.RadioButton();
            this.rdb_System = new System.Windows.Forms.RadioButton();
            this.rdb_Exit = new SwComponent.ExRadioButton();
            this.rdb_Report = new System.Windows.Forms.RadioButton();
            this.rdb_Device = new System.Windows.Forms.RadioButton();
            this.rdb_Manual = new System.Windows.Forms.RadioButton();
            this.rdb_Option = new System.Windows.Forms.RadioButton();
            this.rdb_Vision = new System.Windows.Forms.RadioButton();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Location = new System.Drawing.Point(160, 10);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1730, 920);
            this.pnl_View.TabIndex = 193;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.rdb_Main);
            this.panel1.Controls.Add(this.rdb_System);
            this.panel1.Controls.Add(this.rdb_Exit);
            this.panel1.Controls.Add(this.rdb_Report);
            this.panel1.Controls.Add(this.rdb_Device);
            this.panel1.Controls.Add(this.rdb_Manual);
            this.panel1.Controls.Add(this.rdb_Option);
            this.panel1.Controls.Add(this.rdb_Vision);
            this.panel1.Location = new System.Drawing.Point(3, 10);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(159, 920);
            this.panel1.TabIndex = 194;
            // 
            // rdb_Main
            // 
            this.rdb_Main.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Main.BackColor = System.Drawing.Color.Gray;
            this.rdb_Main.Checked = true;
            this.rdb_Main.FlatAppearance.BorderSize = 0;
            this.rdb_Main.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Main.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Main.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Main.ForeColor = System.Drawing.Color.Black;
            this.rdb_Main.Image = ((System.Drawing.Image)(resources.GetObject("rdb_Main.Image")));
            this.rdb_Main.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rdb_Main.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Main.Location = new System.Drawing.Point(3, 0);
            this.rdb_Main.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Main.Name = "rdb_Main";
            this.rdb_Main.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Main.Size = new System.Drawing.Size(150, 90);
            this.rdb_Main.TabIndex = 181;
            this.rdb_Main.TabStop = true;
            this.rdb_Main.Tag = "1";
            this.rdb_Main.Text = "MAIN";
            this.rdb_Main.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_Main.UseVisualStyleBackColor = false;
            this.rdb_Main.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_System
            // 
            this.rdb_System.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_System.BackColor = System.Drawing.Color.Gray;
            this.rdb_System.FlatAppearance.BorderSize = 0;
            this.rdb_System.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_System.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_System.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_System.ForeColor = System.Drawing.Color.Black;
            this.rdb_System.Image = ((System.Drawing.Image)(resources.GetObject("rdb_System.Image")));
            this.rdb_System.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rdb_System.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_System.Location = new System.Drawing.Point(3, 500);
            this.rdb_System.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_System.Name = "rdb_System";
            this.rdb_System.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_System.Size = new System.Drawing.Size(150, 90);
            this.rdb_System.TabIndex = 186;
            this.rdb_System.Tag = "2";
            this.rdb_System.Text = "SYSTEM";
            this.rdb_System.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_System.UseVisualStyleBackColor = false;
            this.rdb_System.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Exit
            // 
            this.rdb_Exit.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Exit.BackColor = System.Drawing.Color.Sienna;
            this.rdb_Exit.BorderColor = System.Drawing.Color.Black;
            this.rdb_Exit.BorderWidth = 0;
            this.rdb_Exit.CornerMode = SwComponent.CornerMode.Round;
            this.rdb_Exit.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.rdb_Exit.CornerRadius = 5;
            this.rdb_Exit.FlatAppearance.BorderSize = 0;
            this.rdb_Exit.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Exit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Exit.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Exit.ForeColor = System.Drawing.Color.Black;
            this.rdb_Exit.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Exit.Location = new System.Drawing.Point(6, 850);
            this.rdb_Exit.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.rdb_Exit.Name = "rdb_Exit";
            this.rdb_Exit.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Exit.Size = new System.Drawing.Size(145, 60);
            this.rdb_Exit.TabIndex = 187;
            this.rdb_Exit.TabStop = true;
            this.rdb_Exit.Text = "EXIT";
            this.rdb_Exit.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Exit.UseVisualStyleBackColor = false;
            this.rdb_Exit.Click += new System.EventHandler(this.rdb_Exit_Click);
            // 
            // rdb_Report
            // 
            this.rdb_Report.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Report.BackColor = System.Drawing.Color.Gray;
            this.rdb_Report.FlatAppearance.BorderSize = 0;
            this.rdb_Report.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Report.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Report.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Report.ForeColor = System.Drawing.Color.Black;
            this.rdb_Report.Image = ((System.Drawing.Image)(resources.GetObject("rdb_Report.Image")));
            this.rdb_Report.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rdb_Report.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Report.Location = new System.Drawing.Point(3, 100);
            this.rdb_Report.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Report.Name = "rdb_Report";
            this.rdb_Report.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Report.Size = new System.Drawing.Size(150, 90);
            this.rdb_Report.TabIndex = 184;
            this.rdb_Report.Tag = "2";
            this.rdb_Report.Text = "REPORT";
            this.rdb_Report.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_Report.UseVisualStyleBackColor = false;
            this.rdb_Report.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Device
            // 
            this.rdb_Device.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Device.BackColor = System.Drawing.Color.Gray;
            this.rdb_Device.FlatAppearance.BorderSize = 0;
            this.rdb_Device.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Device.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Device.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Device.ForeColor = System.Drawing.Color.Black;
            this.rdb_Device.Image = ((System.Drawing.Image)(resources.GetObject("rdb_Device.Image")));
            this.rdb_Device.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rdb_Device.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Device.Location = new System.Drawing.Point(3, 300);
            this.rdb_Device.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Device.Name = "rdb_Device";
            this.rdb_Device.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Device.Size = new System.Drawing.Size(150, 90);
            this.rdb_Device.TabIndex = 183;
            this.rdb_Device.Tag = "2";
            this.rdb_Device.Text = "DEVICE";
            this.rdb_Device.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_Device.UseVisualStyleBackColor = false;
            this.rdb_Device.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Manual
            // 
            this.rdb_Manual.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Manual.BackColor = System.Drawing.Color.Gray;
            this.rdb_Manual.FlatAppearance.BorderSize = 0;
            this.rdb_Manual.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Manual.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Manual.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Manual.ForeColor = System.Drawing.Color.Black;
            this.rdb_Manual.Image = ((System.Drawing.Image)(resources.GetObject("rdb_Manual.Image")));
            this.rdb_Manual.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rdb_Manual.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Manual.Location = new System.Drawing.Point(3, 200);
            this.rdb_Manual.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Manual.Name = "rdb_Manual";
            this.rdb_Manual.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Manual.Size = new System.Drawing.Size(150, 90);
            this.rdb_Manual.TabIndex = 182;
            this.rdb_Manual.Tag = "2";
            this.rdb_Manual.Text = "MANUAL";
            this.rdb_Manual.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_Manual.UseVisualStyleBackColor = false;
            this.rdb_Manual.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Option
            // 
            this.rdb_Option.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Option.BackColor = System.Drawing.Color.Gray;
            this.rdb_Option.FlatAppearance.BorderSize = 0;
            this.rdb_Option.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Option.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Option.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Option.ForeColor = System.Drawing.Color.Black;
            this.rdb_Option.Image = ((System.Drawing.Image)(resources.GetObject("rdb_Option.Image")));
            this.rdb_Option.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rdb_Option.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Option.Location = new System.Drawing.Point(3, 400);
            this.rdb_Option.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Option.Name = "rdb_Option";
            this.rdb_Option.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Option.Size = new System.Drawing.Size(150, 90);
            this.rdb_Option.TabIndex = 185;
            this.rdb_Option.Tag = "2";
            this.rdb_Option.Text = "OPTION";
            this.rdb_Option.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_Option.UseVisualStyleBackColor = false;
            this.rdb_Option.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // rdb_Vision
            // 
            this.rdb_Vision.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Vision.BackColor = System.Drawing.Color.Gray;
            this.rdb_Vision.FlatAppearance.BorderSize = 0;
            this.rdb_Vision.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this.rdb_Vision.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Vision.Font = new System.Drawing.Font("Arial Black", 11F, System.Drawing.FontStyle.Bold);
            this.rdb_Vision.ForeColor = System.Drawing.Color.Black;
            this.rdb_Vision.Image = ((System.Drawing.Image)(resources.GetObject("rdb_Vision.Image")));
            this.rdb_Vision.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.rdb_Vision.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.rdb_Vision.Location = new System.Drawing.Point(3, 601);
            this.rdb_Vision.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.rdb_Vision.Name = "rdb_Vision";
            this.rdb_Vision.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.rdb_Vision.Size = new System.Drawing.Size(150, 90);
            this.rdb_Vision.TabIndex = 188;
            this.rdb_Vision.Tag = "2";
            this.rdb_Vision.Text = "VISION";
            this.rdb_Vision.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.rdb_Vision.UseVisualStyleBackColor = false;
            this.rdb_Vision.CheckedChanged += new System.EventHandler(this.rdb_Menu_CheckedChanged);
            // 
            // VwMain
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_View);
            this.Name = "VwMain";
            this.Size = new System.Drawing.Size(1900, 940);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.RadioButton rdb_Main;
        private System.Windows.Forms.RadioButton rdb_Manual;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.RadioButton rdb_Device;
        private System.Windows.Forms.RadioButton rdb_Report;
        private System.Windows.Forms.RadioButton rdb_Option;
        private System.Windows.Forms.RadioButton rdb_System;
        //private System.Windows.Forms.RadioButton rdb_Vision;
        private SwComponent.ExRadioButton rdb_Exit;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdb_Vision;
    }
}

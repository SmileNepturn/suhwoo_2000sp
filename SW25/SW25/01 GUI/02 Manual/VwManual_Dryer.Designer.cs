
namespace SW25.GUI
{
    partial class VwManual_Dryer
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VwManual_Dryer));
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lbl_WhlClean = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.exLabel2 = new SwComponent.ExLabel();
            this.exLabel1 = new SwComponent.ExLabel();
            this.btn_Wait = new System.Windows.Forms.Button();
            this.exPanel2 = new SwComponent.ExPanel();
            this.label15 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.exPanel1 = new SwComponent.ExPanel();
            this.label30 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.pnl_Base.SuspendLayout();
            this.pnl_View.SuspendLayout();
            this.panel2.SuspendLayout();
            this.exPanel2.SuspendLayout();
            this.exPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.AntiqueWhite;
            this.pnl_Base.Controls.Add(this.pnl_View);
            this.pnl_Base.Location = new System.Drawing.Point(0, 0);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(1710, 920);
            this.pnl_Base.TabIndex = 0;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Controls.Add(this.button1);
            this.pnl_View.Controls.Add(this.btn_Wait);
            this.pnl_View.Controls.Add(this.label11);
            this.pnl_View.Controls.Add(this.label12);
            this.pnl_View.Controls.Add(this.label13);
            this.pnl_View.Controls.Add(this.label14);
            this.pnl_View.Controls.Add(this.label21);
            this.pnl_View.Controls.Add(this.label20);
            this.pnl_View.Controls.Add(this.label19);
            this.pnl_View.Controls.Add(this.lbl_WhlClean);
            this.pnl_View.Controls.Add(this.exLabel2);
            this.pnl_View.Controls.Add(this.exLabel1);
            this.pnl_View.Controls.Add(this.panel1);
            this.pnl_View.Controls.Add(this.lbl_Name);
            this.pnl_View.Controls.Add(this.panel2);
            this.pnl_View.Location = new System.Drawing.Point(0, 0);
            this.pnl_View.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1570, 920);
            this.pnl_View.TabIndex = 189;
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.lbl_Name.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.Location = new System.Drawing.Point(10, 10);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(200, 60);
            this.lbl_Name.TabIndex = 452;
            this.lbl_Name.Text = "Dryer";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.Location = new System.Drawing.Point(220, 147);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(538, 438);
            this.panel1.TabIndex = 453;
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.Controls.Add(this.exPanel2);
            this.panel2.Controls.Add(this.exPanel1);
            this.panel2.Location = new System.Drawing.Point(794, 147);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(594, 485);
            this.panel2.TabIndex = 454;
            // 
            // label21
            // 
            this.label21.BackColor = System.Drawing.Color.LightGray;
            this.label21.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label21.ForeColor = System.Drawing.Color.Black;
            this.label21.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label21.Location = new System.Drawing.Point(1434, 198);
            this.label21.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(121, 50);
            this.label21.TabIndex = 489;
            this.label21.Text = "VACUUM";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label20
            // 
            this.label20.BackColor = System.Drawing.Color.LightGray;
            this.label20.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label20.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label20.ForeColor = System.Drawing.Color.Black;
            this.label20.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label20.Location = new System.Drawing.Point(10, 200);
            this.label20.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(121, 50);
            this.label20.TabIndex = 488;
            this.label20.Text = "VACUUM";
            this.label20.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.LightGray;
            this.label19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label19.Location = new System.Drawing.Point(1434, 138);
            this.label19.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(121, 50);
            this.label19.TabIndex = 487;
            this.label19.Text = "VACUUM";
            this.label19.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_WhlClean
            // 
            this.lbl_WhlClean.BackColor = System.Drawing.Color.LightGray;
            this.lbl_WhlClean.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_WhlClean.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.lbl_WhlClean.ForeColor = System.Drawing.Color.Black;
            this.lbl_WhlClean.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_WhlClean.Location = new System.Drawing.Point(10, 138);
            this.lbl_WhlClean.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.lbl_WhlClean.Name = "lbl_WhlClean";
            this.lbl_WhlClean.Size = new System.Drawing.Size(121, 50);
            this.lbl_WhlClean.TabIndex = 486;
            this.lbl_WhlClean.Text = "VACUUM";
            this.lbl_WhlClean.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.LightGray;
            this.label11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(1434, 335);
            this.label11.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(121, 50);
            this.label11.TabIndex = 493;
            this.label11.Text = "VACUUM";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.LightGray;
            this.label12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(10, 337);
            this.label12.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(121, 50);
            this.label12.TabIndex = 492;
            this.label12.Text = "VACUUM";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.LightGray;
            this.label13.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(1434, 275);
            this.label13.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(121, 50);
            this.label13.TabIndex = 491;
            this.label13.Text = "VACUUM";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.LightGray;
            this.label14.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(10, 275);
            this.label14.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(121, 50);
            this.label14.TabIndex = 490;
            this.label14.Text = "VACUUM";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // exLabel2
            // 
            this.exLabel2.AutoSize = true;
            this.exLabel2.BackColor = System.Drawing.Color.White;
            this.exLabel2.BorderColor = System.Drawing.Color.Black;
            this.exLabel2.BorderWidth = 1;
            this.exLabel2.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel2.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel2.CornerRadius = 7;
            this.exLabel2.DrawFill = true;
            this.exLabel2.Font = new System.Drawing.Font("Arial Black", 12F);
            this.exLabel2.ForeColor = System.Drawing.Color.Black;
            this.exLabel2.Location = new System.Drawing.Point(228, 79);
            this.exLabel2.Name = "exLabel2";
            this.exLabel2.Size = new System.Drawing.Size(530, 23);
            this.exLabel2.TabIndex = 481;
            this.exLabel2.Text = "                                                 Dry                             " +
    "                    ";
            // 
            // exLabel1
            // 
            this.exLabel1.AutoSize = true;
            this.exLabel1.BackColor = System.Drawing.Color.White;
            this.exLabel1.BorderColor = System.Drawing.Color.Black;
            this.exLabel1.BorderWidth = 1;
            this.exLabel1.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel1.CornerRadius = 7;
            this.exLabel1.DrawFill = true;
            this.exLabel1.Font = new System.Drawing.Font("Arial Black", 12F);
            this.exLabel1.ForeColor = System.Drawing.Color.Black;
            this.exLabel1.Location = new System.Drawing.Point(790, 79);
            this.exLabel1.Name = "exLabel1";
            this.exLabel1.Size = new System.Drawing.Size(604, 23);
            this.exLabel1.TabIndex = 480;
            this.exLabel1.Text = "                                                Out Conveyor                     " +
    "                          ";
            // 
            // btn_Wait
            // 
            this.btn_Wait.BackColor = System.Drawing.Color.Gray;
            this.btn_Wait.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Wait.FlatAppearance.BorderSize = 0;
            this.btn_Wait.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Wait.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Wait.ForeColor = System.Drawing.Color.White;
            this.btn_Wait.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Wait.Location = new System.Drawing.Point(1268, 574);
            this.btn_Wait.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Wait.Name = "btn_Wait";
            this.btn_Wait.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Wait.Size = new System.Drawing.Size(120, 100);
            this.btn_Wait.TabIndex = 494;
            this.btn_Wait.Text = "MOVE WAIT";
            this.btn_Wait.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Wait.UseVisualStyleBackColor = false;
            // 
            // exPanel2
            // 
            this.exPanel2.BackColor = System.Drawing.SystemColors.Control;
            this.exPanel2.BorderColor = System.Drawing.Color.Silver;
            this.exPanel2.BorderWidth = 1;
            this.exPanel2.Controls.Add(this.label15);
            this.exPanel2.Controls.Add(this.label16);
            this.exPanel2.Controls.Add(this.label18);
            this.exPanel2.CornerMode = SwComponent.CornerMode.Bevel;
            this.exPanel2.CornerOption = SwComponent.CornerOption.TopLeft;
            this.exPanel2.CornerRadius = 12;
            this.exPanel2.DrawFill = true;
            this.exPanel2.ForeColor = System.Drawing.Color.Black;
            this.exPanel2.Location = new System.Drawing.Point(12, 415);
            this.exPanel2.Name = "exPanel2";
            this.exPanel2.Size = new System.Drawing.Size(172, 57);
            this.exPanel2.TabIndex = 505;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label15.Location = new System.Drawing.Point(39, 6);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(110, 15);
            this.label15.TabIndex = 502;
            this.label15.Text = "Picker #1 Y-Aixs";
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.Gainsboro;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label16.ForeColor = System.Drawing.Color.Black;
            this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label16.Location = new System.Drawing.Point(1, 26);
            this.label16.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(88, 30);
            this.label16.TabIndex = 340;
            this.label16.Text = "Position[mm]";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label18
            // 
            this.label18.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label18.ForeColor = System.Drawing.Color.Black;
            this.label18.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label18.Location = new System.Drawing.Point(89, 26);
            this.label18.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(80, 30);
            this.label18.TabIndex = 339;
            this.label18.Text = "000.0000";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // exPanel1
            // 
            this.exPanel1.BackColor = System.Drawing.SystemColors.Control;
            this.exPanel1.BorderColor = System.Drawing.Color.Silver;
            this.exPanel1.BorderWidth = 1;
            this.exPanel1.Controls.Add(this.label30);
            this.exPanel1.Controls.Add(this.label17);
            this.exPanel1.Controls.Add(this.label22);
            this.exPanel1.CornerMode = SwComponent.CornerMode.Bevel;
            this.exPanel1.CornerOption = SwComponent.CornerOption.TopLeft;
            this.exPanel1.CornerRadius = 12;
            this.exPanel1.DrawFill = true;
            this.exPanel1.ForeColor = System.Drawing.Color.Black;
            this.exPanel1.Location = new System.Drawing.Point(419, 280);
            this.exPanel1.Name = "exPanel1";
            this.exPanel1.Size = new System.Drawing.Size(172, 57);
            this.exPanel1.TabIndex = 504;
            // 
            // label30
            // 
            this.label30.AutoSize = true;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label30.Location = new System.Drawing.Point(39, 6);
            this.label30.Name = "label30";
            this.label30.Size = new System.Drawing.Size(111, 15);
            this.label30.TabIndex = 502;
            this.label30.Text = "Picker #1 X-Aixs";
            // 
            // label17
            // 
            this.label17.BackColor = System.Drawing.Color.Gainsboro;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label17.ForeColor = System.Drawing.Color.Black;
            this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label17.Location = new System.Drawing.Point(1, 26);
            this.label17.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(88, 30);
            this.label17.TabIndex = 340;
            this.label17.Text = "Position[mm]";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.WhiteSmoke;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.label22.ForeColor = System.Drawing.Color.Black;
            this.label22.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label22.Location = new System.Drawing.Point(89, 26);
            this.label22.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(80, 30);
            this.label22.TabIndex = 339;
            this.label22.Text = "000.0000";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.Gray;
            this.button1.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button1.FlatAppearance.BorderSize = 0;
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.button1.ForeColor = System.Drawing.Color.White;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button1.Location = new System.Drawing.Point(638, 574);
            this.button1.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.button1.Size = new System.Drawing.Size(120, 100);
            this.button1.TabIndex = 495;
            this.button1.Text = "MOVE WAIT";
            this.button1.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // VwManual_Dryer
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnl_Base);
            this.DoubleBuffered = true;
            this.Name = "VwManual_Dryer";
            this.Size = new System.Drawing.Size(1720, 920);
            this.pnl_Base.ResumeLayout(false);
            this.pnl_View.ResumeLayout(false);
            this.pnl_View.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.exPanel2.ResumeLayout(false);
            this.exPanel2.PerformLayout();
            this.exPanel1.ResumeLayout(false);
            this.exPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel1;
        private SwComponent.ExLabel exLabel1;
        private SwComponent.ExLabel exLabel2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label lbl_WhlClean;
        private System.Windows.Forms.Button btn_Wait;
        private SwComponent.ExPanel exPanel2;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label18;
        private SwComponent.ExPanel exPanel1;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Button button1;
    }
}

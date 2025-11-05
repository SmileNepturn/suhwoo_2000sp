
namespace SW25.GUI
{
    partial class VwManual_General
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VwManual_General));
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.button3 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btn_Homming = new System.Windows.Forms.Button();
            this.btn_Safety = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.exLabel7 = new SwComponent.ExLabel();
            this.exLabel6 = new SwComponent.ExLabel();
            this.exLabel5 = new SwComponent.ExLabel();
            this.exLabel4 = new SwComponent.ExLabel();
            this.exLabel3 = new SwComponent.ExLabel();
            this.exLabel2 = new SwComponent.ExLabel();
            this.pnl_All = new System.Windows.Forms.Panel();
            this.exLabel1 = new SwComponent.ExLabel();
            this.pnl_Stage1 = new System.Windows.Forms.Panel();
            this.pnl_Stage2 = new System.Windows.Forms.Panel();
            this.pnl_InConv = new System.Windows.Forms.Panel();
            this.pnl_InRail = new System.Windows.Forms.Panel();
            this.pnl_Picker1 = new System.Windows.Forms.Panel();
            this.pnl_Picker2 = new System.Windows.Forms.Panel();
            this.pnl_Dryer = new System.Windows.Forms.Panel();
            this.lbl_Stage1 = new SwComponent.ExLabel();
            this.pnl_OutConv = new System.Windows.Forms.Panel();
            this.btn_WarmUp = new System.Windows.Forms.Button();
            this.pnl_View.SuspendLayout();
            this.pnl_All.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.AntiqueWhite;
            this.pnl_Base.Location = new System.Drawing.Point(10, 10);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(1710, 920);
            this.pnl_Base.TabIndex = 0;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Controls.Add(this.lbl_Name);
            this.pnl_View.Controls.Add(this.button3);
            this.pnl_View.Controls.Add(this.button2);
            this.pnl_View.Controls.Add(this.btn_Homming);
            this.pnl_View.Controls.Add(this.btn_Safety);
            this.pnl_View.Controls.Add(this.button4);
            this.pnl_View.Controls.Add(this.exLabel7);
            this.pnl_View.Controls.Add(this.exLabel6);
            this.pnl_View.Controls.Add(this.exLabel5);
            this.pnl_View.Controls.Add(this.exLabel4);
            this.pnl_View.Controls.Add(this.exLabel3);
            this.pnl_View.Controls.Add(this.exLabel2);
            this.pnl_View.Controls.Add(this.pnl_All);
            this.pnl_View.Controls.Add(this.btn_WarmUp);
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
            this.lbl_Name.Size = new System.Drawing.Size(174, 60);
            this.lbl_Name.TabIndex = 516;
            this.lbl_Name.Text = "GENERAL";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // button3
            // 
            this.button3.BackColor = System.Drawing.Color.Gray;
            this.button3.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button3.FlatAppearance.BorderSize = 0;
            this.button3.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button3.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.button3.ForeColor = System.Drawing.Color.White;
            this.button3.Image = ((System.Drawing.Image)(resources.GetObject("button3.Image")));
            this.button3.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button3.Location = new System.Drawing.Point(1348, 10);
            this.button3.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(200, 120);
            this.button3.TabIndex = 484;
            this.button3.Text = " ALL  \r\nSERVO\r\nOFF  ";
            this.button3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button3.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.Gray;
            this.button2.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button2.FlatAppearance.BorderSize = 0;
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.button2.ForeColor = System.Drawing.Color.White;
            this.button2.Image = ((System.Drawing.Image)(resources.GetObject("button2.Image")));
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(1128, 10);
            this.button2.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(200, 120);
            this.button2.TabIndex = 485;
            this.button2.Text = " ALL  \r\nSERVO\r\nON   ";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // btn_Homming
            // 
            this.btn_Homming.BackColor = System.Drawing.Color.Gray;
            this.btn_Homming.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Homming.FlatAppearance.BorderSize = 0;
            this.btn_Homming.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Homming.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Homming.ForeColor = System.Drawing.Color.White;
            this.btn_Homming.Image = global::SW25.Properties.Resources.initial2;
            this.btn_Homming.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Homming.Location = new System.Drawing.Point(918, 10);
            this.btn_Homming.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Homming.Name = "btn_Homming";
            this.btn_Homming.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Homming.Size = new System.Drawing.Size(190, 120);
            this.btn_Homming.TabIndex = 504;
            this.btn_Homming.Text = "ALL HOMING";
            this.btn_Homming.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Homming.UseVisualStyleBackColor = false;
            // 
            // btn_Safety
            // 
            this.btn_Safety.BackColor = System.Drawing.Color.Gray;
            this.btn_Safety.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Safety.FlatAppearance.BorderSize = 0;
            this.btn_Safety.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Safety.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Safety.ForeColor = System.Drawing.Color.White;
            this.btn_Safety.Image = ((System.Drawing.Image)(resources.GetObject("btn_Safety.Image")));
            this.btn_Safety.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Safety.Location = new System.Drawing.Point(357, 10);
            this.btn_Safety.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Safety.Name = "btn_Safety";
            this.btn_Safety.Padding = new System.Windows.Forms.Padding(0, 10, 0, 5);
            this.btn_Safety.Size = new System.Drawing.Size(130, 120);
            this.btn_Safety.TabIndex = 481;
            this.btn_Safety.Text = "SAFETY";
            this.btn_Safety.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Safety.UseVisualStyleBackColor = false;
            this.btn_Safety.Click += new System.EventHandler(this.btn_Safety_Click);
            // 
            // button4
            // 
            this.button4.BackColor = System.Drawing.Color.Gray;
            this.button4.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.button4.FlatAppearance.BorderSize = 0;
            this.button4.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button4.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.button4.ForeColor = System.Drawing.Color.White;
            this.button4.Image = ((System.Drawing.Image)(resources.GetObject("button4.Image")));
            this.button4.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.button4.Location = new System.Drawing.Point(507, 10);
            this.button4.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.button4.Name = "button4";
            this.button4.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.button4.Size = new System.Drawing.Size(130, 120);
            this.button4.TabIndex = 483;
            this.button4.Text = "ROOM LAMP";
            this.button4.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.button4.UseVisualStyleBackColor = false;
            // 
            // exLabel7
            // 
            this.exLabel7.AutoSize = true;
            this.exLabel7.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel7.BorderColor = System.Drawing.Color.Black;
            this.exLabel7.BorderWidth = 1;
            this.exLabel7.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel7.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel7.CornerRadius = 7;
            this.exLabel7.DrawFill = true;
            this.exLabel7.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.exLabel7.ForeColor = System.Drawing.Color.Black;
            this.exLabel7.Location = new System.Drawing.Point(1147, 846);
            this.exLabel7.Name = "exLabel7";
            this.exLabel7.Padding = new System.Windows.Forms.Padding(3);
            this.exLabel7.Size = new System.Drawing.Size(145, 24);
            this.exLabel7.TabIndex = 503;
            this.exLabel7.Text = "OUT CONVEYER";
            // 
            // exLabel6
            // 
            this.exLabel6.AutoSize = true;
            this.exLabel6.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel6.BorderColor = System.Drawing.Color.Black;
            this.exLabel6.BorderWidth = 1;
            this.exLabel6.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel6.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel6.CornerRadius = 7;
            this.exLabel6.DrawFill = true;
            this.exLabel6.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.exLabel6.ForeColor = System.Drawing.Color.Black;
            this.exLabel6.Location = new System.Drawing.Point(856, 846);
            this.exLabel6.Name = "exLabel6";
            this.exLabel6.Padding = new System.Windows.Forms.Padding(3);
            this.exLabel6.Size = new System.Drawing.Size(98, 24);
            this.exLabel6.TabIndex = 502;
            this.exLabel6.Text = "PICKER #1";
            // 
            // exLabel5
            // 
            this.exLabel5.AutoSize = true;
            this.exLabel5.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel5.BorderColor = System.Drawing.Color.Black;
            this.exLabel5.BorderWidth = 1;
            this.exLabel5.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel5.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel5.CornerRadius = 7;
            this.exLabel5.DrawFill = true;
            this.exLabel5.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.exLabel5.ForeColor = System.Drawing.Color.Black;
            this.exLabel5.Location = new System.Drawing.Point(1070, 846);
            this.exLabel5.Name = "exLabel5";
            this.exLabel5.Padding = new System.Windows.Forms.Padding(3);
            this.exLabel5.Size = new System.Drawing.Size(71, 24);
            this.exLabel5.TabIndex = 501;
            this.exLabel5.Text = "DRYER";
            // 
            // exLabel4
            // 
            this.exLabel4.AutoSize = true;
            this.exLabel4.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel4.BorderColor = System.Drawing.Color.Black;
            this.exLabel4.BorderWidth = 1;
            this.exLabel4.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel4.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel4.CornerRadius = 7;
            this.exLabel4.DrawFill = true;
            this.exLabel4.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.exLabel4.ForeColor = System.Drawing.Color.Black;
            this.exLabel4.Location = new System.Drawing.Point(416, 846);
            this.exLabel4.Name = "exLabel4";
            this.exLabel4.Padding = new System.Windows.Forms.Padding(3);
            this.exLabel4.Size = new System.Drawing.Size(71, 24);
            this.exLabel4.TabIndex = 500;
            this.exLabel4.Text = "IN-RAIL";
            // 
            // exLabel3
            // 
            this.exLabel3.AutoSize = true;
            this.exLabel3.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel3.BorderColor = System.Drawing.Color.Black;
            this.exLabel3.BorderWidth = 1;
            this.exLabel3.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel3.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel3.CornerRadius = 7;
            this.exLabel3.DrawFill = true;
            this.exLabel3.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.exLabel3.ForeColor = System.Drawing.Color.Black;
            this.exLabel3.Location = new System.Drawing.Point(554, 846);
            this.exLabel3.Name = "exLabel3";
            this.exLabel3.Padding = new System.Windows.Forms.Padding(3);
            this.exLabel3.Size = new System.Drawing.Size(98, 24);
            this.exLabel3.TabIndex = 499;
            this.exLabel3.Text = "PICKER #1";
            // 
            // exLabel2
            // 
            this.exLabel2.AutoSize = true;
            this.exLabel2.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel2.BorderColor = System.Drawing.Color.Black;
            this.exLabel2.BorderWidth = 1;
            this.exLabel2.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel2.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel2.CornerRadius = 7;
            this.exLabel2.DrawFill = true;
            this.exLabel2.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.exLabel2.ForeColor = System.Drawing.Color.Black;
            this.exLabel2.Location = new System.Drawing.Point(262, 846);
            this.exLabel2.Name = "exLabel2";
            this.exLabel2.Padding = new System.Windows.Forms.Padding(3);
            this.exLabel2.Size = new System.Drawing.Size(145, 24);
            this.exLabel2.TabIndex = 498;
            this.exLabel2.Text = "OUT CONVEYER";
            // 
            // pnl_All
            // 
            this.pnl_All.BackgroundImage = global::SW25.Properties.Resources.HOMINGORI;
            this.pnl_All.Controls.Add(this.exLabel1);
            this.pnl_All.Controls.Add(this.pnl_Stage1);
            this.pnl_All.Controls.Add(this.pnl_Stage2);
            this.pnl_All.Controls.Add(this.pnl_InConv);
            this.pnl_All.Controls.Add(this.pnl_InRail);
            this.pnl_All.Controls.Add(this.pnl_Picker1);
            this.pnl_All.Controls.Add(this.pnl_Picker2);
            this.pnl_All.Controls.Add(this.pnl_Dryer);
            this.pnl_All.Controls.Add(this.lbl_Stage1);
            this.pnl_All.Controls.Add(this.pnl_OutConv);
            this.pnl_All.Location = new System.Drawing.Point(265, 135);
            this.pnl_All.Name = "pnl_All";
            this.pnl_All.Size = new System.Drawing.Size(1027, 706);
            this.pnl_All.TabIndex = 489;
            // 
            // exLabel1
            // 
            this.exLabel1.AutoSize = true;
            this.exLabel1.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel1.BorderColor = System.Drawing.Color.Black;
            this.exLabel1.BorderWidth = 1;
            this.exLabel1.CornerMode = SwComponent.CornerMode.Round;
            this.exLabel1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.exLabel1.CornerRadius = 7;
            this.exLabel1.DrawFill = true;
            this.exLabel1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.exLabel1.ForeColor = System.Drawing.Color.Black;
            this.exLabel1.Location = new System.Drawing.Point(866, 104);
            this.exLabel1.Name = "exLabel1";
            this.exLabel1.Padding = new System.Windows.Forms.Padding(3);
            this.exLabel1.Size = new System.Drawing.Size(92, 24);
            this.exLabel1.TabIndex = 497;
            this.exLabel1.Text = "STAGE #2";
            // 
            // pnl_Stage1
            // 
            this.pnl_Stage1.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Stage1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_Stage1.BackgroundImage")));
            this.pnl_Stage1.Location = new System.Drawing.Point(122, 2);
            this.pnl_Stage1.Name = "pnl_Stage1";
            this.pnl_Stage1.Size = new System.Drawing.Size(324, 479);
            this.pnl_Stage1.TabIndex = 496;
            // 
            // pnl_Stage2
            // 
            this.pnl_Stage2.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Stage2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_Stage2.BackgroundImage")));
            this.pnl_Stage2.Location = new System.Drawing.Point(518, 2);
            this.pnl_Stage2.Name = "pnl_Stage2";
            this.pnl_Stage2.Size = new System.Drawing.Size(325, 479);
            this.pnl_Stage2.TabIndex = 495;
            // 
            // pnl_InConv
            // 
            this.pnl_InConv.BackColor = System.Drawing.Color.Transparent;
            this.pnl_InConv.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_InConv.BackgroundImage")));
            this.pnl_InConv.Location = new System.Drawing.Point(4, 480);
            this.pnl_InConv.Name = "pnl_InConv";
            this.pnl_InConv.Size = new System.Drawing.Size(125, 226);
            this.pnl_InConv.TabIndex = 495;
            // 
            // pnl_InRail
            // 
            this.pnl_InRail.BackColor = System.Drawing.Color.Transparent;
            this.pnl_InRail.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_InRail.BackgroundImage")));
            this.pnl_InRail.Location = new System.Drawing.Point(128, 480);
            this.pnl_InRail.Name = "pnl_InRail";
            this.pnl_InRail.Size = new System.Drawing.Size(125, 226);
            this.pnl_InRail.TabIndex = 494;
            // 
            // pnl_Picker1
            // 
            this.pnl_Picker1.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Picker1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_Picker1.BackgroundImage")));
            this.pnl_Picker1.Location = new System.Drawing.Point(252, 480);
            this.pnl_Picker1.Name = "pnl_Picker1";
            this.pnl_Picker1.Size = new System.Drawing.Size(224, 226);
            this.pnl_Picker1.TabIndex = 493;
            // 
            // pnl_Picker2
            // 
            this.pnl_Picker2.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Picker2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_Picker2.BackgroundImage")));
            this.pnl_Picker2.Location = new System.Drawing.Point(475, 480);
            this.pnl_Picker2.Name = "pnl_Picker2";
            this.pnl_Picker2.Size = new System.Drawing.Size(206, 226);
            this.pnl_Picker2.TabIndex = 492;
            // 
            // pnl_Dryer
            // 
            this.pnl_Dryer.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Dryer.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_Dryer.BackgroundImage")));
            this.pnl_Dryer.Location = new System.Drawing.Point(680, 480);
            this.pnl_Dryer.Name = "pnl_Dryer";
            this.pnl_Dryer.Size = new System.Drawing.Size(221, 226);
            this.pnl_Dryer.TabIndex = 491;
            // 
            // lbl_Stage1
            // 
            this.lbl_Stage1.AutoSize = true;
            this.lbl_Stage1.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_Stage1.BorderColor = System.Drawing.Color.Black;
            this.lbl_Stage1.BorderWidth = 1;
            this.lbl_Stage1.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Stage1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Stage1.CornerRadius = 7;
            this.lbl_Stage1.DrawFill = true;
            this.lbl_Stage1.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lbl_Stage1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stage1.Location = new System.Drawing.Point(17, 104);
            this.lbl_Stage1.Name = "lbl_Stage1";
            this.lbl_Stage1.Padding = new System.Windows.Forms.Padding(3);
            this.lbl_Stage1.Size = new System.Drawing.Size(92, 24);
            this.lbl_Stage1.TabIndex = 475;
            this.lbl_Stage1.Text = "STAGE #1";
            // 
            // pnl_OutConv
            // 
            this.pnl_OutConv.BackColor = System.Drawing.Color.Transparent;
            this.pnl_OutConv.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pnl_OutConv.BackgroundImage")));
            this.pnl_OutConv.Location = new System.Drawing.Point(900, 480);
            this.pnl_OutConv.Name = "pnl_OutConv";
            this.pnl_OutConv.Size = new System.Drawing.Size(125, 226);
            this.pnl_OutConv.TabIndex = 490;
            // 
            // btn_WarmUp
            // 
            this.btn_WarmUp.BackColor = System.Drawing.Color.Gray;
            this.btn_WarmUp.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_WarmUp.FlatAppearance.BorderSize = 0;
            this.btn_WarmUp.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_WarmUp.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_WarmUp.ForeColor = System.Drawing.Color.White;
            this.btn_WarmUp.Image = global::SW25.Properties.Resources.warmup_;
            this.btn_WarmUp.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_WarmUp.Location = new System.Drawing.Point(207, 10);
            this.btn_WarmUp.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_WarmUp.Name = "btn_WarmUp";
            this.btn_WarmUp.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_WarmUp.Size = new System.Drawing.Size(130, 120);
            this.btn_WarmUp.TabIndex = 482;
            this.btn_WarmUp.Text = "WARM UP";
            this.btn_WarmUp.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_WarmUp.UseVisualStyleBackColor = false;
            this.btn_WarmUp.Click += new System.EventHandler(this.btn_WarmUp_Click);
            // 
            // VwManual_General
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.pnl_Base);
            this.DoubleBuffered = true;
            this.Name = "VwManual_General";
            this.Size = new System.Drawing.Size(1570, 920);
            this.pnl_View.ResumeLayout(false);
            this.pnl_View.PerformLayout();
            this.pnl_All.ResumeLayout(false);
            this.pnl_All.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Panel pnl_View;
        private SwComponent.ExLabel lbl_Stage1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Button btn_WarmUp;
        private System.Windows.Forms.Button btn_Safety;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Panel pnl_OutConv;
        private System.Windows.Forms.Panel pnl_All;
        private System.Windows.Forms.Panel pnl_Dryer;
        private System.Windows.Forms.Panel pnl_Picker2;
        private System.Windows.Forms.Panel pnl_Picker1;
        private System.Windows.Forms.Panel pnl_InRail;
        private System.Windows.Forms.Panel pnl_InConv;
        private System.Windows.Forms.Panel pnl_Stage2;
        private System.Windows.Forms.Panel pnl_Stage1;
        private SwComponent.ExLabel exLabel7;
        private SwComponent.ExLabel exLabel6;
        private SwComponent.ExLabel exLabel5;
        private SwComponent.ExLabel exLabel4;
        private SwComponent.ExLabel exLabel3;
        private SwComponent.ExLabel exLabel2;
        private SwComponent.ExLabel exLabel1;
        private System.Windows.Forms.Button btn_Homming;
        private System.Windows.Forms.Label lbl_Name;
    }
}

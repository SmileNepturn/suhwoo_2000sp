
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
            this.button1 = new System.Windows.Forms.Button();
            this.button2 = new System.Windows.Forms.Button();
            this.btn_Lamp = new System.Windows.Forms.Button();
            this.btn_AllHoming = new System.Windows.Forms.Button();
            this.btn_Safety = new System.Windows.Forms.Button();
            this.btn_WarmUp = new System.Windows.Forms.Button();
            this.lbl_Stage1 = new SwComponent.ExLabel();
            this.lbl_InConv = new SwComponent.ExLabel();
            this.lbl_InRail = new SwComponent.ExLabel();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Picker1 = new SwComponent.ExLabel();
            this.label3 = new System.Windows.Forms.Label();
            this.lbl_Stage2_Table = new SwComponent.ExLabel();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_Picker2 = new SwComponent.ExLabel();
            this.lbl_Stage1_Table = new SwComponent.ExLabel();
            this.label6 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.lbl_Dryer = new SwComponent.ExLabel();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl_OutConv = new SwComponent.ExLabel();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_Stage2 = new SwComponent.ExLabel();
            this.label10 = new System.Windows.Forms.Label();
            this.pnl_View.SuspendLayout();
            this.panel1.SuspendLayout();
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
            this.pnl_View.Controls.Add(this.button1);
            this.pnl_View.Controls.Add(this.button2);
            this.pnl_View.Controls.Add(this.btn_Lamp);
            this.pnl_View.Controls.Add(this.btn_AllHoming);
            this.pnl_View.Controls.Add(this.btn_Safety);
            this.pnl_View.Controls.Add(this.btn_WarmUp);
            this.pnl_View.Controls.Add(this.lbl_Stage1);
            this.pnl_View.Controls.Add(this.lbl_InConv);
            this.pnl_View.Controls.Add(this.lbl_InRail);
            this.pnl_View.Controls.Add(this.label1);
            this.pnl_View.Controls.Add(this.lbl_Picker1);
            this.pnl_View.Controls.Add(this.label3);
            this.pnl_View.Controls.Add(this.lbl_Stage2_Table);
            this.pnl_View.Controls.Add(this.label5);
            this.pnl_View.Controls.Add(this.lbl_Picker2);
            this.pnl_View.Controls.Add(this.lbl_Stage1_Table);
            this.pnl_View.Controls.Add(this.label6);
            this.pnl_View.Controls.Add(this.label4);
            this.pnl_View.Controls.Add(this.lbl_Dryer);
            this.pnl_View.Controls.Add(this.label7);
            this.pnl_View.Controls.Add(this.lbl_OutConv);
            this.pnl_View.Controls.Add(this.label8);
            this.pnl_View.Controls.Add(this.label9);
            this.pnl_View.Controls.Add(this.panel1);
            this.pnl_View.Location = new System.Drawing.Point(0, 0);
            this.pnl_View.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1570, 920);
            this.pnl_View.TabIndex = 189;
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.Color.MediumTurquoise;
            this.button1.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.button1.Image = global::SW25.Properties.Resources.motor_on;
            this.button1.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button1.Location = new System.Drawing.Point(139, 10);
            this.button1.Name = "button1";
            this.button1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.button1.Size = new System.Drawing.Size(251, 120);
            this.button1.TabIndex = 478;
            this.button1.Text = "ALL   \r\nSERVO \r\nON     ";
            this.button1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button1.UseVisualStyleBackColor = false;
            // 
            // button2
            // 
            this.button2.BackColor = System.Drawing.Color.MediumTurquoise;
            this.button2.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.button2.Image = global::SW25.Properties.Resources.motor_off;
            this.button2.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.button2.Location = new System.Drawing.Point(139, 142);
            this.button2.Name = "button2";
            this.button2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.button2.Size = new System.Drawing.Size(251, 120);
            this.button2.TabIndex = 479;
            this.button2.Text = "ALL   \r\nSERVO \r\nOFF    ";
            this.button2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.button2.UseVisualStyleBackColor = false;
            // 
            // btn_Lamp
            // 
            this.btn_Lamp.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btn_Lamp.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Lamp.Image = ((System.Drawing.Image)(resources.GetObject("btn_Lamp.Image")));
            this.btn_Lamp.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Lamp.Location = new System.Drawing.Point(13, 268);
            this.btn_Lamp.Name = "btn_Lamp";
            this.btn_Lamp.Size = new System.Drawing.Size(120, 120);
            this.btn_Lamp.TabIndex = 480;
            this.btn_Lamp.Text = "ROOM LAMP";
            this.btn_Lamp.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Lamp.UseVisualStyleBackColor = false;
            this.btn_Lamp.Click += new System.EventHandler(this.ckb_Lamp_Click);
            // 
            // btn_AllHoming
            // 
            this.btn_AllHoming.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btn_AllHoming.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_AllHoming.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_AllHoming.Location = new System.Drawing.Point(414, 10);
            this.btn_AllHoming.Name = "btn_AllHoming";
            this.btn_AllHoming.Size = new System.Drawing.Size(200, 120);
            this.btn_AllHoming.TabIndex = 457;
            this.btn_AllHoming.Text = "ALL HOMING";
            this.btn_AllHoming.UseVisualStyleBackColor = false;
            // 
            // btn_Safety
            // 
            this.btn_Safety.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btn_Safety.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Safety.Image = global::SW25.Properties.Resources.Safty_Icon;
            this.btn_Safety.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Safety.Location = new System.Drawing.Point(13, 10);
            this.btn_Safety.Name = "btn_Safety";
            this.btn_Safety.Padding = new System.Windows.Forms.Padding(0, 15, 0, 0);
            this.btn_Safety.Size = new System.Drawing.Size(120, 120);
            this.btn_Safety.TabIndex = 477;
            this.btn_Safety.Text = "SAFETY";
            this.btn_Safety.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Safety.UseVisualStyleBackColor = false;
            // 
            // btn_WarmUp
            // 
            this.btn_WarmUp.BackColor = System.Drawing.Color.MediumTurquoise;
            this.btn_WarmUp.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_WarmUp.Image = global::SW25.Properties.Resources.Warm_Icon;
            this.btn_WarmUp.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_WarmUp.Location = new System.Drawing.Point(13, 142);
            this.btn_WarmUp.Name = "btn_WarmUp";
            this.btn_WarmUp.Padding = new System.Windows.Forms.Padding(0, 15, 5, 0);
            this.btn_WarmUp.Size = new System.Drawing.Size(120, 120);
            this.btn_WarmUp.TabIndex = 476;
            this.btn_WarmUp.Text = "  WARM UP";
            this.btn_WarmUp.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_WarmUp.UseVisualStyleBackColor = false;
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
            this.lbl_Stage1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stage1.Location = new System.Drawing.Point(500, 325);
            this.lbl_Stage1.Name = "lbl_Stage1";
            this.lbl_Stage1.Size = new System.Drawing.Size(13, 12);
            this.lbl_Stage1.TabIndex = 475;
            this.lbl_Stage1.Text = "  ";
            // 
            // lbl_InConv
            // 
            this.lbl_InConv.AutoSize = true;
            this.lbl_InConv.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InConv.BorderColor = System.Drawing.Color.Black;
            this.lbl_InConv.BorderWidth = 1;
            this.lbl_InConv.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_InConv.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_InConv.CornerRadius = 7;
            this.lbl_InConv.DrawFill = true;
            this.lbl_InConv.ForeColor = System.Drawing.Color.Black;
            this.lbl_InConv.Location = new System.Drawing.Point(455, 806);
            this.lbl_InConv.Name = "lbl_InConv";
            this.lbl_InConv.Size = new System.Drawing.Size(13, 12);
            this.lbl_InConv.TabIndex = 459;
            this.lbl_InConv.Text = "  ";
            // 
            // lbl_InRail
            // 
            this.lbl_InRail.AutoSize = true;
            this.lbl_InRail.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InRail.BorderColor = System.Drawing.Color.Black;
            this.lbl_InRail.BorderWidth = 1;
            this.lbl_InRail.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_InRail.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_InRail.CornerRadius = 7;
            this.lbl_InRail.DrawFill = true;
            this.lbl_InRail.ForeColor = System.Drawing.Color.Black;
            this.lbl_InRail.Location = new System.Drawing.Point(732, 808);
            this.lbl_InRail.Name = "lbl_InRail";
            this.lbl_InRail.Size = new System.Drawing.Size(13, 12);
            this.lbl_InRail.TabIndex = 460;
            this.lbl_InRail.Text = "  ";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(469, 803);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(96, 17);
            this.label1.TabIndex = 459;
            this.label1.Text = "IN Conveyer";
            // 
            // lbl_Picker1
            // 
            this.lbl_Picker1.AutoSize = true;
            this.lbl_Picker1.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_Picker1.BorderColor = System.Drawing.Color.Black;
            this.lbl_Picker1.BorderWidth = 1;
            this.lbl_Picker1.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Picker1.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Picker1.CornerRadius = 7;
            this.lbl_Picker1.DrawFill = true;
            this.lbl_Picker1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Picker1.Location = new System.Drawing.Point(601, 808);
            this.lbl_Picker1.Name = "lbl_Picker1";
            this.lbl_Picker1.Size = new System.Drawing.Size(13, 12);
            this.lbl_Picker1.TabIndex = 464;
            this.lbl_Picker1.Text = "  ";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.Location = new System.Drawing.Point(745, 805);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(55, 17);
            this.label3.TabIndex = 461;
            this.label3.Text = "In-Rail";
            // 
            // lbl_Stage2_Table
            // 
            this.lbl_Stage2_Table.AutoSize = true;
            this.lbl_Stage2_Table.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_Stage2_Table.BorderColor = System.Drawing.Color.Black;
            this.lbl_Stage2_Table.BorderWidth = 1;
            this.lbl_Stage2_Table.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Stage2_Table.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Stage2_Table.CornerRadius = 7;
            this.lbl_Stage2_Table.DrawFill = true;
            this.lbl_Stage2_Table.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stage2_Table.Location = new System.Drawing.Point(991, 808);
            this.lbl_Stage2_Table.Name = "lbl_Stage2_Table";
            this.lbl_Stage2_Table.Size = new System.Drawing.Size(13, 12);
            this.lbl_Stage2_Table.TabIndex = 466;
            this.lbl_Stage2_Table.Text = "  ";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label5.Location = new System.Drawing.Point(614, 805);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(76, 17);
            this.label5.TabIndex = 465;
            this.label5.Text = "Picker #1";
            // 
            // lbl_Picker2
            // 
            this.lbl_Picker2.AutoSize = true;
            this.lbl_Picker2.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_Picker2.BorderColor = System.Drawing.Color.Black;
            this.lbl_Picker2.BorderWidth = 1;
            this.lbl_Picker2.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Picker2.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Picker2.CornerRadius = 7;
            this.lbl_Picker2.DrawFill = true;
            this.lbl_Picker2.ForeColor = System.Drawing.Color.Black;
            this.lbl_Picker2.Location = new System.Drawing.Point(1158, 808);
            this.lbl_Picker2.Name = "lbl_Picker2";
            this.lbl_Picker2.Size = new System.Drawing.Size(13, 12);
            this.lbl_Picker2.TabIndex = 468;
            this.lbl_Picker2.Text = "  ";
            // 
            // lbl_Stage1_Table
            // 
            this.lbl_Stage1_Table.AutoSize = true;
            this.lbl_Stage1_Table.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_Stage1_Table.BorderColor = System.Drawing.Color.Black;
            this.lbl_Stage1_Table.BorderWidth = 1;
            this.lbl_Stage1_Table.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Stage1_Table.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Stage1_Table.CornerRadius = 7;
            this.lbl_Stage1_Table.DrawFill = true;
            this.lbl_Stage1_Table.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stage1_Table.Location = new System.Drawing.Point(830, 808);
            this.lbl_Stage1_Table.Name = "lbl_Stage1_Table";
            this.lbl_Stage1_Table.Size = new System.Drawing.Size(13, 12);
            this.lbl_Stage1_Table.TabIndex = 462;
            this.lbl_Stage1_Table.Text = "  ";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.Location = new System.Drawing.Point(1004, 805);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(83, 34);
            this.label6.TabIndex = 467;
            this.label6.Text = "STAGE #2\r\n  TABLE";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.Location = new System.Drawing.Point(843, 805);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(83, 34);
            this.label4.TabIndex = 463;
            this.label4.Text = "STAGE #1\r\n  TABLE";
            // 
            // lbl_Dryer
            // 
            this.lbl_Dryer.AutoSize = true;
            this.lbl_Dryer.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_Dryer.BorderColor = System.Drawing.Color.Black;
            this.lbl_Dryer.BorderWidth = 1;
            this.lbl_Dryer.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Dryer.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Dryer.CornerRadius = 7;
            this.lbl_Dryer.DrawFill = true;
            this.lbl_Dryer.ForeColor = System.Drawing.Color.Black;
            this.lbl_Dryer.Location = new System.Drawing.Point(1283, 808);
            this.lbl_Dryer.Name = "lbl_Dryer";
            this.lbl_Dryer.Size = new System.Drawing.Size(13, 12);
            this.lbl_Dryer.TabIndex = 470;
            this.lbl_Dryer.Text = "  ";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.Location = new System.Drawing.Point(1171, 805);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(76, 17);
            this.label7.TabIndex = 469;
            this.label7.Text = "Picker #2";
            // 
            // lbl_OutConv
            // 
            this.lbl_OutConv.AutoSize = true;
            this.lbl_OutConv.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_OutConv.BorderColor = System.Drawing.Color.Black;
            this.lbl_OutConv.BorderWidth = 1;
            this.lbl_OutConv.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_OutConv.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_OutConv.CornerRadius = 7;
            this.lbl_OutConv.DrawFill = true;
            this.lbl_OutConv.ForeColor = System.Drawing.Color.Black;
            this.lbl_OutConv.Location = new System.Drawing.Point(1429, 806);
            this.lbl_OutConv.Name = "lbl_OutConv";
            this.lbl_OutConv.Size = new System.Drawing.Size(13, 12);
            this.lbl_OutConv.TabIndex = 472;
            this.lbl_OutConv.Text = "  ";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label8.Location = new System.Drawing.Point(1296, 805);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(48, 17);
            this.label8.TabIndex = 471;
            this.label8.Text = "Dryer";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(1441, 803);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(114, 17);
            this.label9.TabIndex = 473;
            this.label9.Text = "OUT Conveyer";
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = global::SW25.Properties.Resources.POSITION;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.lbl_Stage2);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Location = new System.Drawing.Point(516, 97);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(984, 702);
            this.panel1.TabIndex = 458;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(900, 224);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(83, 17);
            this.label2.TabIndex = 475;
            this.label2.Text = "STAGE #2";
            // 
            // lbl_Stage2
            // 
            this.lbl_Stage2.AutoSize = true;
            this.lbl_Stage2.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_Stage2.BorderColor = System.Drawing.Color.Black;
            this.lbl_Stage2.BorderWidth = 1;
            this.lbl_Stage2.CornerMode = SwComponent.CornerMode.Round;
            this.lbl_Stage2.CornerOption = ((SwComponent.CornerOption)((((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.TopRight) 
            | SwComponent.CornerOption.BottomRight) 
            | SwComponent.CornerOption.BottomLeft)));
            this.lbl_Stage2.CornerRadius = 7;
            this.lbl_Stage2.DrawFill = true;
            this.lbl_Stage2.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stage2.Location = new System.Drawing.Point(887, 227);
            this.lbl_Stage2.Name = "lbl_Stage2";
            this.lbl_Stage2.Size = new System.Drawing.Size(13, 12);
            this.lbl_Stage2.TabIndex = 474;
            this.lbl_Stage2.Text = "  ";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label10.Location = new System.Drawing.Point(-2, 225);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(83, 17);
            this.label10.TabIndex = 476;
            this.label10.Text = "STAGE #1\r\n";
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
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Panel pnl_View;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_AllHoming;
        private System.Windows.Forms.Label label1;
        private SwComponent.ExLabel lbl_InConv;
        private SwComponent.ExLabel lbl_OutConv;
        private System.Windows.Forms.Label label9;
        private SwComponent.ExLabel lbl_Dryer;
        private System.Windows.Forms.Label label8;
        private SwComponent.ExLabel lbl_Picker2;
        private System.Windows.Forms.Label label7;
        private SwComponent.ExLabel lbl_Stage2_Table;
        private System.Windows.Forms.Label label6;
        private SwComponent.ExLabel lbl_Picker1;
        private System.Windows.Forms.Label label5;
        private SwComponent.ExLabel lbl_Stage1_Table;
        private System.Windows.Forms.Label label4;
        private SwComponent.ExLabel lbl_InRail;
        private System.Windows.Forms.Label label3;
        private SwComponent.ExLabel lbl_Stage1;
        private System.Windows.Forms.Label label2;
        private SwComponent.ExLabel lbl_Stage2;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button btn_Lamp;
        private System.Windows.Forms.Button btn_Safety;
        private System.Windows.Forms.Button btn_WarmUp;
    }
}

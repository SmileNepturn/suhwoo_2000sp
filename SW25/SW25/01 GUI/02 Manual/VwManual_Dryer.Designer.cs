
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
            this.btn_Wait_Dry = new System.Windows.Forms.Button();
            this.btn_SendOut_Dry = new System.Windows.Forms.Button();
            this.btn_RunDry_Dry = new System.Windows.Forms.Button();
            this.label11 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.lbl_WhlClean = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_Wait_OutConveyor = new System.Windows.Forms.Button();
            this.btn_SendOut_OutConveyor = new System.Windows.Forms.Button();
            this.exPanel3 = new SwComponent.ExPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.lbl_OutConvY2 = new System.Windows.Forms.Label();
            this.lbl_OutConvY1 = new System.Windows.Forms.Label();
            this.lbl_OutConvR2 = new System.Windows.Forms.Label();
            this.lbl_OutConvR1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.exPanel9 = new SwComponent.ExPanel();
            this.label3 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.lbl_DrySR = new System.Windows.Forms.Label();
            this.lbl_DryR = new System.Windows.Forms.Label();
            this.lbl_DryZ = new System.Windows.Forms.Label();
            this.lbl_DryX = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.exLabel2 = new SwComponent.ExLabel();
            this.exLabel1 = new SwComponent.ExLabel();
            this.btn_stop_Dry = new System.Windows.Forms.Button();
            this.btn_Stop_OutConveyor = new System.Windows.Forms.Button();
            this.pnl_Base.SuspendLayout();
            this.pnl_View.SuspendLayout();
            this.exPanel3.SuspendLayout();
            this.exPanel9.SuspendLayout();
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
            this.pnl_View.Controls.Add(this.btn_Stop_OutConveyor);
            this.pnl_View.Controls.Add(this.btn_SendOut_OutConveyor);
            this.pnl_View.Controls.Add(this.btn_stop_Dry);
            this.pnl_View.Controls.Add(this.btn_Wait_Dry);
            this.pnl_View.Controls.Add(this.exPanel3);
            this.pnl_View.Controls.Add(this.btn_Wait_OutConveyor);
            this.pnl_View.Controls.Add(this.exPanel9);
            this.pnl_View.Controls.Add(this.btn_SendOut_Dry);
            this.pnl_View.Controls.Add(this.btn_RunDry_Dry);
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
            // btn_Wait_Dry
            // 
            this.btn_Wait_Dry.BackColor = System.Drawing.Color.Gray;
            this.btn_Wait_Dry.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Wait_Dry.FlatAppearance.BorderSize = 0;
            this.btn_Wait_Dry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Wait_Dry.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Wait_Dry.ForeColor = System.Drawing.Color.White;
            this.btn_Wait_Dry.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Wait_Dry.Location = new System.Drawing.Point(539, 65);
            this.btn_Wait_Dry.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Wait_Dry.Name = "btn_Wait_Dry";
            this.btn_Wait_Dry.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Wait_Dry.Size = new System.Drawing.Size(100, 80);
            this.btn_Wait_Dry.TabIndex = 467;
            this.btn_Wait_Dry.Text = "MOVE WAIT";
            this.btn_Wait_Dry.UseVisualStyleBackColor = false;
            // 
            // btn_SendOut_Dry
            // 
            this.btn_SendOut_Dry.BackColor = System.Drawing.Color.Gray;
            this.btn_SendOut_Dry.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_SendOut_Dry.FlatAppearance.BorderSize = 0;
            this.btn_SendOut_Dry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SendOut_Dry.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_SendOut_Dry.ForeColor = System.Drawing.Color.White;
            this.btn_SendOut_Dry.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_SendOut_Dry.Location = new System.Drawing.Point(656, 688);
            this.btn_SendOut_Dry.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_SendOut_Dry.Name = "btn_SendOut_Dry";
            this.btn_SendOut_Dry.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_SendOut_Dry.Size = new System.Drawing.Size(100, 80);
            this.btn_SendOut_Dry.TabIndex = 496;
            this.btn_SendOut_Dry.Text = "Send Out";
            this.btn_SendOut_Dry.UseVisualStyleBackColor = false;
            // 
            // btn_RunDry_Dry
            // 
            this.btn_RunDry_Dry.BackColor = System.Drawing.Color.Gray;
            this.btn_RunDry_Dry.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_RunDry_Dry.FlatAppearance.BorderSize = 0;
            this.btn_RunDry_Dry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_RunDry_Dry.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_RunDry_Dry.ForeColor = System.Drawing.Color.White;
            this.btn_RunDry_Dry.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_RunDry_Dry.Location = new System.Drawing.Point(536, 688);
            this.btn_RunDry_Dry.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_RunDry_Dry.Name = "btn_RunDry_Dry";
            this.btn_RunDry_Dry.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_RunDry_Dry.Size = new System.Drawing.Size(100, 80);
            this.btn_RunDry_Dry.TabIndex = 495;
            this.btn_RunDry_Dry.Text = "Run Dry";
            this.btn_RunDry_Dry.UseVisualStyleBackColor = false;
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
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.Location = new System.Drawing.Point(218, 200);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(538, 438);
            this.panel1.TabIndex = 453;
            // 
            // lbl_Name
            // 
            this.lbl_Name.BackColor = System.Drawing.Color.DarkOrange;
            this.lbl_Name.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Name.ForeColor = System.Drawing.Color.Black;
            this.lbl_Name.Location = new System.Drawing.Point(10, 10);
            this.lbl_Name.Name = "lbl_Name";
            this.lbl_Name.Size = new System.Drawing.Size(174, 60);
            this.lbl_Name.TabIndex = 452;
            this.lbl_Name.Text = "Dryer";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.Location = new System.Drawing.Point(794, 200);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(594, 485);
            this.panel2.TabIndex = 454;
            // 
            // btn_Wait_OutConveyor
            // 
            this.btn_Wait_OutConveyor.BackColor = System.Drawing.Color.Gray;
            this.btn_Wait_OutConveyor.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Wait_OutConveyor.FlatAppearance.BorderSize = 0;
            this.btn_Wait_OutConveyor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Wait_OutConveyor.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Wait_OutConveyor.ForeColor = System.Drawing.Color.White;
            this.btn_Wait_OutConveyor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Wait_OutConveyor.Location = new System.Drawing.Point(1183, 65);
            this.btn_Wait_OutConveyor.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Wait_OutConveyor.Name = "btn_Wait_OutConveyor";
            this.btn_Wait_OutConveyor.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Wait_OutConveyor.Size = new System.Drawing.Size(100, 80);
            this.btn_Wait_OutConveyor.TabIndex = 468;
            this.btn_Wait_OutConveyor.Text = "MOVE WAIT";
            this.btn_Wait_OutConveyor.UseVisualStyleBackColor = false;
            // 
            // btn_SendOut_OutConveyor
            // 
            this.btn_SendOut_OutConveyor.BackColor = System.Drawing.Color.Gray;
            this.btn_SendOut_OutConveyor.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_SendOut_OutConveyor.FlatAppearance.BorderSize = 0;
            this.btn_SendOut_OutConveyor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SendOut_OutConveyor.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_SendOut_OutConveyor.ForeColor = System.Drawing.Color.White;
            this.btn_SendOut_OutConveyor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_SendOut_OutConveyor.Location = new System.Drawing.Point(1288, 688);
            this.btn_SendOut_OutConveyor.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_SendOut_OutConveyor.Name = "btn_SendOut_OutConveyor";
            this.btn_SendOut_OutConveyor.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_SendOut_OutConveyor.Size = new System.Drawing.Size(100, 80);
            this.btn_SendOut_OutConveyor.TabIndex = 494;
            this.btn_SendOut_OutConveyor.Text = "Send Out";
            this.btn_SendOut_OutConveyor.UseVisualStyleBackColor = false;
            // 
            // exPanel3
            // 
            this.exPanel3.BackColor = System.Drawing.Color.Gainsboro;
            this.exPanel3.BorderColor = System.Drawing.Color.Transparent;
            this.exPanel3.BorderWidth = 1;
            this.exPanel3.Controls.Add(this.label1);
            this.exPanel3.Controls.Add(this.label2);
            this.exPanel3.Controls.Add(this.lbl_OutConvY2);
            this.exPanel3.Controls.Add(this.lbl_OutConvY1);
            this.exPanel3.Controls.Add(this.lbl_OutConvR2);
            this.exPanel3.Controls.Add(this.lbl_OutConvR1);
            this.exPanel3.Controls.Add(this.label8);
            this.exPanel3.Controls.Add(this.label9);
            this.exPanel3.Controls.Add(this.label10);
            this.exPanel3.CornerMode = SwComponent.CornerMode.Bevel;
            this.exPanel3.CornerOption = SwComponent.CornerOption.TopLeft;
            this.exPanel3.CornerRadius = 12;
            this.exPanel3.DrawFill = true;
            this.exPanel3.ForeColor = System.Drawing.Color.Black;
            this.exPanel3.Location = new System.Drawing.Point(794, 65);
            this.exPanel3.Name = "exPanel3";
            this.exPanel3.Size = new System.Drawing.Size(172, 156);
            this.exPanel3.TabIndex = 510;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.SystemColors.Control;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(1, 125);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(65, 30);
            this.label1.TabIndex = 507;
            this.label1.Text = "Y2 Axis";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.SystemColors.Control;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(1, 94);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 30);
            this.label2.TabIndex = 506;
            this.label2.Text = "Y1 Axis";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_OutConvY2
            // 
            this.lbl_OutConvY2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_OutConvY2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_OutConvY2.ForeColor = System.Drawing.Color.Black;
            this.lbl_OutConvY2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_OutConvY2.Location = new System.Drawing.Point(67, 125);
            this.lbl_OutConvY2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_OutConvY2.Name = "lbl_OutConvY2";
            this.lbl_OutConvY2.Size = new System.Drawing.Size(104, 30);
            this.lbl_OutConvY2.TabIndex = 339;
            this.lbl_OutConvY2.Text = "000.0000";
            this.lbl_OutConvY2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_OutConvY1
            // 
            this.lbl_OutConvY1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_OutConvY1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_OutConvY1.ForeColor = System.Drawing.Color.Black;
            this.lbl_OutConvY1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_OutConvY1.Location = new System.Drawing.Point(67, 94);
            this.lbl_OutConvY1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_OutConvY1.Name = "lbl_OutConvY1";
            this.lbl_OutConvY1.Size = new System.Drawing.Size(104, 30);
            this.lbl_OutConvY1.TabIndex = 339;
            this.lbl_OutConvY1.Text = "000.0000";
            this.lbl_OutConvY1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_OutConvR2
            // 
            this.lbl_OutConvR2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_OutConvR2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_OutConvR2.ForeColor = System.Drawing.Color.Black;
            this.lbl_OutConvR2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_OutConvR2.Location = new System.Drawing.Point(67, 63);
            this.lbl_OutConvR2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_OutConvR2.Name = "lbl_OutConvR2";
            this.lbl_OutConvR2.Size = new System.Drawing.Size(104, 30);
            this.lbl_OutConvR2.TabIndex = 339;
            this.lbl_OutConvR2.Text = "000.0000";
            this.lbl_OutConvR2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_OutConvR1
            // 
            this.lbl_OutConvR1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_OutConvR1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_OutConvR1.ForeColor = System.Drawing.Color.Black;
            this.lbl_OutConvR1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_OutConvR1.Location = new System.Drawing.Point(67, 32);
            this.lbl_OutConvR1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_OutConvR1.Name = "lbl_OutConvR1";
            this.lbl_OutConvR1.Size = new System.Drawing.Size(104, 30);
            this.lbl_OutConvR1.TabIndex = 339;
            this.lbl_OutConvR1.Text = "000.0000";
            this.lbl_OutConvR1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.SystemColors.Control;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(1, 63);
            this.label8.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 30);
            this.label8.TabIndex = 504;
            this.label8.Text = "R2 Axis";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label9.Location = new System.Drawing.Point(14, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(147, 15);
            this.label9.TabIndex = 502;
            this.label9.Text = "Out Conveyor Position";
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.SystemColors.Control;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(1, 32);
            this.label10.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 30);
            this.label10.TabIndex = 340;
            this.label10.Text = "R1 Axis";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // exPanel9
            // 
            this.exPanel9.BackColor = System.Drawing.Color.Gainsboro;
            this.exPanel9.BorderColor = System.Drawing.Color.Transparent;
            this.exPanel9.BorderWidth = 1;
            this.exPanel9.Controls.Add(this.label3);
            this.exPanel9.Controls.Add(this.label38);
            this.exPanel9.Controls.Add(this.lbl_DrySR);
            this.exPanel9.Controls.Add(this.lbl_DryR);
            this.exPanel9.Controls.Add(this.lbl_DryZ);
            this.exPanel9.Controls.Add(this.lbl_DryX);
            this.exPanel9.Controls.Add(this.label36);
            this.exPanel9.Controls.Add(this.label33);
            this.exPanel9.Controls.Add(this.label34);
            this.exPanel9.CornerMode = SwComponent.CornerMode.Bevel;
            this.exPanel9.CornerOption = SwComponent.CornerOption.TopLeft;
            this.exPanel9.CornerRadius = 12;
            this.exPanel9.DrawFill = true;
            this.exPanel9.ForeColor = System.Drawing.Color.Black;
            this.exPanel9.Location = new System.Drawing.Point(218, 65);
            this.exPanel9.Name = "exPanel9";
            this.exPanel9.Size = new System.Drawing.Size(172, 156);
            this.exPanel9.TabIndex = 509;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.SystemColors.Control;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(1, 125);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(65, 30);
            this.label3.TabIndex = 507;
            this.label3.Text = "SR Axis";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.SystemColors.Control;
            this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label38.Location = new System.Drawing.Point(1, 94);
            this.label38.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(65, 30);
            this.label38.TabIndex = 506;
            this.label38.Text = "R Axis";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_DrySR
            // 
            this.lbl_DrySR.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_DrySR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_DrySR.ForeColor = System.Drawing.Color.Black;
            this.lbl_DrySR.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_DrySR.Location = new System.Drawing.Point(67, 125);
            this.lbl_DrySR.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_DrySR.Name = "lbl_DrySR";
            this.lbl_DrySR.Size = new System.Drawing.Size(104, 30);
            this.lbl_DrySR.TabIndex = 339;
            this.lbl_DrySR.Text = "000.0000";
            this.lbl_DrySR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_DryR
            // 
            this.lbl_DryR.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_DryR.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_DryR.ForeColor = System.Drawing.Color.Black;
            this.lbl_DryR.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_DryR.Location = new System.Drawing.Point(67, 94);
            this.lbl_DryR.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_DryR.Name = "lbl_DryR";
            this.lbl_DryR.Size = new System.Drawing.Size(104, 30);
            this.lbl_DryR.TabIndex = 339;
            this.lbl_DryR.Text = "000.0000";
            this.lbl_DryR.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_DryZ
            // 
            this.lbl_DryZ.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_DryZ.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_DryZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_DryZ.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_DryZ.Location = new System.Drawing.Point(67, 32);
            this.lbl_DryZ.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_DryZ.Name = "lbl_DryZ";
            this.lbl_DryZ.Size = new System.Drawing.Size(104, 30);
            this.lbl_DryZ.TabIndex = 339;
            this.lbl_DryZ.Text = "000.0000";
            this.lbl_DryZ.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_DryX
            // 
            this.lbl_DryX.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_DryX.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_DryX.ForeColor = System.Drawing.Color.Black;
            this.lbl_DryX.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_DryX.Location = new System.Drawing.Point(67, 63);
            this.lbl_DryX.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_DryX.Name = "lbl_DryX";
            this.lbl_DryX.Size = new System.Drawing.Size(104, 30);
            this.lbl_DryX.TabIndex = 339;
            this.lbl_DryX.Text = "000.0000";
            this.lbl_DryX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label36
            // 
            this.label36.BackColor = System.Drawing.SystemColors.Control;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label36.ForeColor = System.Drawing.Color.Black;
            this.label36.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label36.Location = new System.Drawing.Point(1, 63);
            this.label36.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(65, 30);
            this.label36.TabIndex = 504;
            this.label36.Text = "X Axis";
            this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label33.Location = new System.Drawing.Point(47, 9);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(84, 15);
            this.label33.TabIndex = 502;
            this.label33.Text = "Dry Position";
            // 
            // label34
            // 
            this.label34.BackColor = System.Drawing.SystemColors.Control;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label34.ForeColor = System.Drawing.Color.Black;
            this.label34.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label34.Location = new System.Drawing.Point(1, 32);
            this.label34.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(65, 30);
            this.label34.TabIndex = 340;
            this.label34.Text = "Z Axis";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.exLabel2.Location = new System.Drawing.Point(214, 10);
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
            this.exLabel1.Location = new System.Drawing.Point(790, 10);
            this.exLabel1.Name = "exLabel1";
            this.exLabel1.Size = new System.Drawing.Size(604, 23);
            this.exLabel1.TabIndex = 480;
            this.exLabel1.Text = "                                                Out Conveyor                     " +
    "                          ";
            // 
            // btn_stop_Dry
            // 
            this.btn_stop_Dry.BackColor = System.Drawing.Color.IndianRed;
            this.btn_stop_Dry.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_stop_Dry.FlatAppearance.BorderSize = 0;
            this.btn_stop_Dry.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_stop_Dry.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_stop_Dry.ForeColor = System.Drawing.Color.White;
            this.btn_stop_Dry.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_stop_Dry.Location = new System.Drawing.Point(644, 65);
            this.btn_stop_Dry.Margin = new System.Windows.Forms.Padding(5, 20, 0, 0);
            this.btn_stop_Dry.Name = "btn_stop_Dry";
            this.btn_stop_Dry.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_stop_Dry.Size = new System.Drawing.Size(100, 80);
            this.btn_stop_Dry.TabIndex = 511;
            this.btn_stop_Dry.Text = "STOP";
            this.btn_stop_Dry.UseVisualStyleBackColor = false;
            // 
            // btn_Stop_OutConveyor
            // 
            this.btn_Stop_OutConveyor.BackColor = System.Drawing.Color.IndianRed;
            this.btn_Stop_OutConveyor.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Stop_OutConveyor.FlatAppearance.BorderSize = 0;
            this.btn_Stop_OutConveyor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop_OutConveyor.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Stop_OutConveyor.ForeColor = System.Drawing.Color.White;
            this.btn_Stop_OutConveyor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Stop_OutConveyor.Location = new System.Drawing.Point(1288, 65);
            this.btn_Stop_OutConveyor.Margin = new System.Windows.Forms.Padding(5, 20, 0, 0);
            this.btn_Stop_OutConveyor.Name = "btn_Stop_OutConveyor";
            this.btn_Stop_OutConveyor.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Stop_OutConveyor.Size = new System.Drawing.Size(100, 80);
            this.btn_Stop_OutConveyor.TabIndex = 512;
            this.btn_Stop_OutConveyor.Text = "STOP";
            this.btn_Stop_OutConveyor.UseVisualStyleBackColor = false;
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
            this.exPanel3.ResumeLayout(false);
            this.exPanel3.PerformLayout();
            this.exPanel9.ResumeLayout(false);
            this.exPanel9.PerformLayout();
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
        private System.Windows.Forms.Label lbl_OutConvY2;
        private System.Windows.Forms.Label lbl_OutConvR2;
        private System.Windows.Forms.Button btn_RunDry_Dry;
        private System.Windows.Forms.Label lbl_DrySR;
        private System.Windows.Forms.Label lbl_DryZ;
        private System.Windows.Forms.Label lbl_DryR;
        private System.Windows.Forms.Label lbl_DryX;
        private System.Windows.Forms.Label lbl_OutConvR1;
        private System.Windows.Forms.Label lbl_OutConvY1;
        private System.Windows.Forms.Button btn_SendOut_Dry;
        private System.Windows.Forms.Button btn_SendOut_OutConveyor;
        private SwComponent.ExPanel exPanel9;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label34;
        private SwComponent.ExPanel exPanel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Button btn_Wait_Dry;
        private System.Windows.Forms.Button btn_Wait_OutConveyor;
        private System.Windows.Forms.Button btn_Stop_OutConveyor;
        private System.Windows.Forms.Button btn_stop_Dry;
    }
}

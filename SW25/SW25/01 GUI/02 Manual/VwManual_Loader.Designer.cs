
namespace SW25.GUI
{
    partial class VwManual_Loader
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(VwManual_Loader));
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.pnl_View = new System.Windows.Forms.Panel();
            this.lbl_InRail_In = new SwComponent.ExLabel2();
            this.lbl_INConv_Ionizer_On = new SwComponent.ExLabel2();
            this.lbl_InRail_Air = new SwComponent.ExLabel2();
            this.lbl_INConv_Ionizer_Alarm = new SwComponent.ExLabel2();
            this.lbl_InRail_Vacuum = new SwComponent.ExLabel2();
            this.lbl_INConv_Ionizer_Level = new SwComponent.ExLabel2();
            this.lbl_InRail_VacuumBreak = new SwComponent.ExLabel2();
            this.btn_Loading_InRail = new System.Windows.Forms.Button();
            this.btn_Wait_InConv = new System.Windows.Forms.Button();
            this.exPanel1 = new SwComponent.ExPanel();
            this.label15 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.lbl_InConBY = new System.Windows.Forms.Label();
            this.lbl_InConY2 = new System.Windows.Forms.Label();
            this.lbl_InConY1 = new System.Windows.Forms.Label();
            this.lbl_InConR2 = new System.Windows.Forms.Label();
            this.lbl_InConR1 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.btn_stop_InConveyor = new System.Windows.Forms.Button();
            this.exPanel10 = new SwComponent.ExPanel();
            this.label38 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.lbl_RailZ = new System.Windows.Forms.Label();
            this.lbl_RailY = new System.Windows.Forms.Label();
            this.lbl_RailX = new System.Windows.Forms.Label();
            this.label33 = new System.Windows.Forms.Label();
            this.label34 = new System.Windows.Forms.Label();
            this.btn_Stop_InRail = new System.Windows.Forms.Button();
            this.btn_Wait_InRail = new System.Windows.Forms.Button();
            this.btn_unLoading_InRail = new System.Windows.Forms.Button();
            this.btn_Loading_InConv = new System.Windows.Forms.Button();
            this.btn_Send_InConv = new System.Windows.Forms.Button();
            this.btn_Align_InRail = new System.Windows.Forms.Button();
            this.btn_BarcodeRead_InConv = new System.Windows.Forms.Button();
            this.exLabel2 = new SwComponent.ExLabel();
            this.exLabel1 = new SwComponent.ExLabel();
            this.lbl_Name = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_InRail_Gripper_In = new SwComponent.ExLabel2();
            this.lbl_InRail_On = new SwComponent.ExLabel2();
            this.lbl_ClampR_Close = new SwComponent.ExLabel2();
            this.lbl_ClampR_Open = new SwComponent.ExLabel2();
            this.exLabel212 = new SwComponent.ExLabel2();
            this.lbl_ClampL_Close = new SwComponent.ExLabel2();
            this.lbl_ClampL_Open = new SwComponent.ExLabel2();
            this.exLabel211 = new SwComponent.ExLabel2();
            this.panel2 = new System.Windows.Forms.Panel();
            this.lbl_InConv_Arrive = new SwComponent.ExLabel2();
            this.lbl_InConv_In = new SwComponent.ExLabel2();
            this.pnl_View.SuspendLayout();
            this.exPanel1.SuspendLayout();
            this.exPanel10.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.AntiqueWhite;
            this.pnl_Base.Location = new System.Drawing.Point(0, 0);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(1710, 920);
            this.pnl_Base.TabIndex = 0;
            // 
            // pnl_View
            // 
            this.pnl_View.BackColor = System.Drawing.Color.White;
            this.pnl_View.Controls.Add(this.lbl_InRail_In);
            this.pnl_View.Controls.Add(this.lbl_INConv_Ionizer_On);
            this.pnl_View.Controls.Add(this.lbl_InRail_Air);
            this.pnl_View.Controls.Add(this.lbl_INConv_Ionizer_Alarm);
            this.pnl_View.Controls.Add(this.lbl_InRail_Vacuum);
            this.pnl_View.Controls.Add(this.lbl_INConv_Ionizer_Level);
            this.pnl_View.Controls.Add(this.lbl_InRail_VacuumBreak);
            this.pnl_View.Controls.Add(this.btn_Loading_InRail);
            this.pnl_View.Controls.Add(this.btn_Wait_InConv);
            this.pnl_View.Controls.Add(this.exPanel1);
            this.pnl_View.Controls.Add(this.btn_stop_InConveyor);
            this.pnl_View.Controls.Add(this.exPanel10);
            this.pnl_View.Controls.Add(this.btn_Stop_InRail);
            this.pnl_View.Controls.Add(this.btn_Wait_InRail);
            this.pnl_View.Controls.Add(this.btn_unLoading_InRail);
            this.pnl_View.Controls.Add(this.btn_Loading_InConv);
            this.pnl_View.Controls.Add(this.btn_Send_InConv);
            this.pnl_View.Controls.Add(this.btn_Align_InRail);
            this.pnl_View.Controls.Add(this.btn_BarcodeRead_InConv);
            this.pnl_View.Controls.Add(this.exLabel2);
            this.pnl_View.Controls.Add(this.exLabel1);
            this.pnl_View.Controls.Add(this.lbl_Name);
            this.pnl_View.Controls.Add(this.panel1);
            this.pnl_View.Controls.Add(this.panel2);
            this.pnl_View.Location = new System.Drawing.Point(0, 0);
            this.pnl_View.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.pnl_View.Name = "pnl_View";
            this.pnl_View.Size = new System.Drawing.Size(1570, 920);
            this.pnl_View.TabIndex = 189;
            // 
            // lbl_InRail_In
            // 
            this.lbl_InRail_In.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InRail_In.BorderColor = System.Drawing.Color.Gray;
            this.lbl_InRail_In.BorderWidth = 1;
            this.lbl_InRail_In.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_InRail_In.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_InRail_In.CornerRadius = 15;
            this.lbl_InRail_In.DrawFill = true;
            this.lbl_InRail_In.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InRail_In.ForeColor = System.Drawing.Color.Black;
            this.lbl_InRail_In.Location = new System.Drawing.Point(864, 358);
            this.lbl_InRail_In.Name = "lbl_InRail_In";
            this.lbl_InRail_In.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.lbl_InRail_In.Size = new System.Drawing.Size(95, 26);
            this.lbl_InRail_In.TabIndex = 527;
            this.lbl_InRail_In.Text = "In-Rail In";
            this.lbl_InRail_In.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_INConv_Ionizer_On
            // 
            this.lbl_INConv_Ionizer_On.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_INConv_Ionizer_On.BorderColor = System.Drawing.Color.Gray;
            this.lbl_INConv_Ionizer_On.BorderWidth = 1;
            this.lbl_INConv_Ionizer_On.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_INConv_Ionizer_On.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_INConv_Ionizer_On.CornerRadius = 15;
            this.lbl_INConv_Ionizer_On.DrawFill = true;
            this.lbl_INConv_Ionizer_On.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_INConv_Ionizer_On.ForeColor = System.Drawing.Color.Black;
            this.lbl_INConv_Ionizer_On.Location = new System.Drawing.Point(209, 651);
            this.lbl_INConv_Ionizer_On.Margin = new System.Windows.Forms.Padding(3, 0, 3, 5);
            this.lbl_INConv_Ionizer_On.Name = "lbl_INConv_Ionizer_On";
            this.lbl_INConv_Ionizer_On.Size = new System.Drawing.Size(105, 26);
            this.lbl_INConv_Ionizer_On.TabIndex = 519;
            this.lbl_INConv_Ionizer_On.Text = "Ionizer On";
            this.lbl_INConv_Ionizer_On.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InRail_Air
            // 
            this.lbl_InRail_Air.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InRail_Air.BorderColor = System.Drawing.Color.Gray;
            this.lbl_InRail_Air.BorderWidth = 1;
            this.lbl_InRail_Air.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_InRail_Air.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_InRail_Air.CornerRadius = 15;
            this.lbl_InRail_Air.DrawFill = true;
            this.lbl_InRail_Air.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InRail_Air.ForeColor = System.Drawing.Color.Black;
            this.lbl_InRail_Air.Location = new System.Drawing.Point(889, 651);
            this.lbl_InRail_Air.Name = "lbl_InRail_Air";
            this.lbl_InRail_Air.Size = new System.Drawing.Size(95, 26);
            this.lbl_InRail_Air.TabIndex = 518;
            this.lbl_InRail_Air.Text = "Air";
            this.lbl_InRail_Air.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_INConv_Ionizer_Alarm
            // 
            this.lbl_INConv_Ionizer_Alarm.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_INConv_Ionizer_Alarm.BorderColor = System.Drawing.Color.Gray;
            this.lbl_INConv_Ionizer_Alarm.BorderWidth = 1;
            this.lbl_INConv_Ionizer_Alarm.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_INConv_Ionizer_Alarm.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_INConv_Ionizer_Alarm.CornerRadius = 15;
            this.lbl_INConv_Ionizer_Alarm.DrawFill = true;
            this.lbl_INConv_Ionizer_Alarm.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_INConv_Ionizer_Alarm.ForeColor = System.Drawing.Color.Black;
            this.lbl_INConv_Ionizer_Alarm.Location = new System.Drawing.Point(209, 682);
            this.lbl_INConv_Ionizer_Alarm.Margin = new System.Windows.Forms.Padding(3, 0, 3, 5);
            this.lbl_INConv_Ionizer_Alarm.Name = "lbl_INConv_Ionizer_Alarm";
            this.lbl_INConv_Ionizer_Alarm.Size = new System.Drawing.Size(105, 26);
            this.lbl_INConv_Ionizer_Alarm.TabIndex = 518;
            this.lbl_INConv_Ionizer_Alarm.Text = "Ionizer Alarm";
            this.lbl_INConv_Ionizer_Alarm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InRail_Vacuum
            // 
            this.lbl_InRail_Vacuum.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InRail_Vacuum.BorderColor = System.Drawing.Color.Gray;
            this.lbl_InRail_Vacuum.BorderWidth = 1;
            this.lbl_InRail_Vacuum.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_InRail_Vacuum.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_InRail_Vacuum.CornerRadius = 15;
            this.lbl_InRail_Vacuum.DrawFill = true;
            this.lbl_InRail_Vacuum.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InRail_Vacuum.ForeColor = System.Drawing.Color.Black;
            this.lbl_InRail_Vacuum.Location = new System.Drawing.Point(889, 682);
            this.lbl_InRail_Vacuum.Name = "lbl_InRail_Vacuum";
            this.lbl_InRail_Vacuum.Size = new System.Drawing.Size(95, 26);
            this.lbl_InRail_Vacuum.TabIndex = 517;
            this.lbl_InRail_Vacuum.Text = "Vacuum ";
            this.lbl_InRail_Vacuum.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_INConv_Ionizer_Level
            // 
            this.lbl_INConv_Ionizer_Level.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_INConv_Ionizer_Level.BorderColor = System.Drawing.Color.Gray;
            this.lbl_INConv_Ionizer_Level.BorderWidth = 1;
            this.lbl_INConv_Ionizer_Level.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_INConv_Ionizer_Level.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_INConv_Ionizer_Level.CornerRadius = 15;
            this.lbl_INConv_Ionizer_Level.DrawFill = true;
            this.lbl_INConv_Ionizer_Level.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_INConv_Ionizer_Level.ForeColor = System.Drawing.Color.Black;
            this.lbl_INConv_Ionizer_Level.Location = new System.Drawing.Point(209, 713);
            this.lbl_INConv_Ionizer_Level.Name = "lbl_INConv_Ionizer_Level";
            this.lbl_INConv_Ionizer_Level.Size = new System.Drawing.Size(105, 26);
            this.lbl_INConv_Ionizer_Level.TabIndex = 516;
            this.lbl_INConv_Ionizer_Level.Text = "Ionizer Level Error";
            this.lbl_INConv_Ionizer_Level.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InRail_VacuumBreak
            // 
            this.lbl_InRail_VacuumBreak.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InRail_VacuumBreak.BorderColor = System.Drawing.Color.Gray;
            this.lbl_InRail_VacuumBreak.BorderWidth = 1;
            this.lbl_InRail_VacuumBreak.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_InRail_VacuumBreak.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_InRail_VacuumBreak.CornerRadius = 15;
            this.lbl_InRail_VacuumBreak.DrawFill = true;
            this.lbl_InRail_VacuumBreak.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InRail_VacuumBreak.ForeColor = System.Drawing.Color.Black;
            this.lbl_InRail_VacuumBreak.Location = new System.Drawing.Point(889, 713);
            this.lbl_InRail_VacuumBreak.Name = "lbl_InRail_VacuumBreak";
            this.lbl_InRail_VacuumBreak.Size = new System.Drawing.Size(95, 26);
            this.lbl_InRail_VacuumBreak.TabIndex = 516;
            this.lbl_InRail_VacuumBreak.Text = "Vacuum Break  ";
            this.lbl_InRail_VacuumBreak.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Loading_InRail
            // 
            this.btn_Loading_InRail.BackColor = System.Drawing.Color.Gray;
            this.btn_Loading_InRail.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Loading_InRail.FlatAppearance.BorderSize = 0;
            this.btn_Loading_InRail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Loading_InRail.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Loading_InRail.ForeColor = System.Drawing.Color.White;
            this.btn_Loading_InRail.Image = ((System.Drawing.Image)(resources.GetObject("btn_Loading_InRail.Image")));
            this.btn_Loading_InRail.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Loading_InRail.Location = new System.Drawing.Point(877, 785);
            this.btn_Loading_InRail.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Loading_InRail.Name = "btn_Loading_InRail";
            this.btn_Loading_InRail.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Loading_InRail.Size = new System.Drawing.Size(146, 110);
            this.btn_Loading_InRail.TabIndex = 514;
            this.btn_Loading_InRail.Text = "Loading";
            this.btn_Loading_InRail.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Loading_InRail.UseVisualStyleBackColor = false;
            this.btn_Loading_InRail.Click += new System.EventHandler(this.btn_Manual_Click);
            // 
            // btn_Wait_InConv
            // 
            this.btn_Wait_InConv.BackColor = System.Drawing.Color.Gray;
            this.btn_Wait_InConv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Wait_InConv.FlatAppearance.BorderSize = 0;
            this.btn_Wait_InConv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Wait_InConv.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Wait_InConv.ForeColor = System.Drawing.Color.White;
            this.btn_Wait_InConv.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Wait_InConv.Location = new System.Drawing.Point(569, 53);
            this.btn_Wait_InConv.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Wait_InConv.Name = "btn_Wait_InConv";
            this.btn_Wait_InConv.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Wait_InConv.Size = new System.Drawing.Size(100, 80);
            this.btn_Wait_InConv.TabIndex = 468;
            this.btn_Wait_InConv.Text = "MOVE WAIT";
            this.btn_Wait_InConv.UseVisualStyleBackColor = false;
            this.btn_Wait_InConv.Click += new System.EventHandler(this.btn_Manual_Click);
            // 
            // exPanel1
            // 
            this.exPanel1.BackColor = System.Drawing.Color.Gainsboro;
            this.exPanel1.BorderColor = System.Drawing.Color.Transparent;
            this.exPanel1.BorderWidth = 1;
            this.exPanel1.Controls.Add(this.label15);
            this.exPanel1.Controls.Add(this.label7);
            this.exPanel1.Controls.Add(this.lbl_InConBY);
            this.exPanel1.Controls.Add(this.lbl_InConY2);
            this.exPanel1.Controls.Add(this.lbl_InConY1);
            this.exPanel1.Controls.Add(this.lbl_InConR2);
            this.exPanel1.Controls.Add(this.lbl_InConR1);
            this.exPanel1.Controls.Add(this.label8);
            this.exPanel1.Controls.Add(this.label10);
            this.exPanel1.Controls.Add(this.label13);
            this.exPanel1.Controls.Add(this.label14);
            this.exPanel1.CornerMode = SwComponent.CornerMode.Bevel;
            this.exPanel1.CornerOption = SwComponent.CornerOption.TopLeft;
            this.exPanel1.CornerRadius = 12;
            this.exPanel1.DrawFill = true;
            this.exPanel1.ForeColor = System.Drawing.Color.Black;
            this.exPanel1.Location = new System.Drawing.Point(209, 65);
            this.exPanel1.Name = "exPanel1";
            this.exPanel1.Size = new System.Drawing.Size(172, 188);
            this.exPanel1.TabIndex = 511;
            // 
            // label15
            // 
            this.label15.BackColor = System.Drawing.SystemColors.Control;
            this.label15.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label15.ForeColor = System.Drawing.Color.Black;
            this.label15.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label15.Location = new System.Drawing.Point(1, 157);
            this.label15.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(65, 30);
            this.label15.TabIndex = 508;
            this.label15.Text = "BY Axis";
            this.label15.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.SystemColors.Control;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(1, 126);
            this.label7.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(65, 30);
            this.label7.TabIndex = 507;
            this.label7.Text = "Y2 Axis";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InConBY
            // 
            this.lbl_InConBY.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_InConBY.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InConBY.ForeColor = System.Drawing.Color.Black;
            this.lbl_InConBY.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_InConBY.Location = new System.Drawing.Point(67, 157);
            this.lbl_InConBY.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_InConBY.Name = "lbl_InConBY";
            this.lbl_InConBY.Size = new System.Drawing.Size(104, 30);
            this.lbl_InConBY.TabIndex = 339;
            this.lbl_InConBY.Text = "000.0000";
            this.lbl_InConBY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InConY2
            // 
            this.lbl_InConY2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_InConY2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InConY2.ForeColor = System.Drawing.Color.Black;
            this.lbl_InConY2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_InConY2.Location = new System.Drawing.Point(67, 126);
            this.lbl_InConY2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_InConY2.Name = "lbl_InConY2";
            this.lbl_InConY2.Size = new System.Drawing.Size(104, 30);
            this.lbl_InConY2.TabIndex = 339;
            this.lbl_InConY2.Text = "000.0000";
            this.lbl_InConY2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InConY1
            // 
            this.lbl_InConY1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_InConY1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InConY1.ForeColor = System.Drawing.Color.Black;
            this.lbl_InConY1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_InConY1.Location = new System.Drawing.Point(67, 95);
            this.lbl_InConY1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_InConY1.Name = "lbl_InConY1";
            this.lbl_InConY1.Size = new System.Drawing.Size(104, 30);
            this.lbl_InConY1.TabIndex = 339;
            this.lbl_InConY1.Text = "000.0000";
            this.lbl_InConY1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InConR2
            // 
            this.lbl_InConR2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_InConR2.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InConR2.ForeColor = System.Drawing.Color.Black;
            this.lbl_InConR2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_InConR2.Location = new System.Drawing.Point(67, 64);
            this.lbl_InConR2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_InConR2.Name = "lbl_InConR2";
            this.lbl_InConR2.Size = new System.Drawing.Size(104, 30);
            this.lbl_InConR2.TabIndex = 339;
            this.lbl_InConR2.Text = "000.0000";
            this.lbl_InConR2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InConR1
            // 
            this.lbl_InConR1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_InConR1.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InConR1.ForeColor = System.Drawing.Color.Black;
            this.lbl_InConR1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_InConR1.Location = new System.Drawing.Point(67, 33);
            this.lbl_InConR1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_InConR1.Name = "lbl_InConR1";
            this.lbl_InConR1.Size = new System.Drawing.Size(104, 30);
            this.lbl_InConR1.TabIndex = 339;
            this.lbl_InConR1.Text = "000.0000";
            this.lbl_InConR1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.SystemColors.Control;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(1, 95);
            this.label8.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(65, 30);
            this.label8.TabIndex = 506;
            this.label8.Text = "Y1 Axis";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.SystemColors.Control;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(1, 64);
            this.label10.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(65, 30);
            this.label10.TabIndex = 504;
            this.label10.Text = "R2 Axis";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label13.Location = new System.Drawing.Point(22, 9);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(137, 15);
            this.label13.TabIndex = 502;
            this.label13.Text = "In Conveyor Position";
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.SystemColors.Control;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(1, 33);
            this.label14.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(65, 30);
            this.label14.TabIndex = 340;
            this.label14.Text = "R1 Axis";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_stop_InConveyor
            // 
            this.btn_stop_InConveyor.BackColor = System.Drawing.Color.IndianRed;
            this.btn_stop_InConveyor.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_stop_InConveyor.FlatAppearance.BorderSize = 0;
            this.btn_stop_InConveyor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_stop_InConveyor.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_stop_InConveyor.ForeColor = System.Drawing.Color.White;
            this.btn_stop_InConveyor.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_stop_InConveyor.Location = new System.Drawing.Point(676, 53);
            this.btn_stop_InConveyor.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_stop_InConveyor.Name = "btn_stop_InConveyor";
            this.btn_stop_InConveyor.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_stop_InConveyor.Size = new System.Drawing.Size(100, 80);
            this.btn_stop_InConveyor.TabIndex = 512;
            this.btn_stop_InConveyor.Text = "STOP";
            this.btn_stop_InConveyor.UseVisualStyleBackColor = false;
            // 
            // exPanel10
            // 
            this.exPanel10.BackColor = System.Drawing.Color.Gainsboro;
            this.exPanel10.BorderColor = System.Drawing.Color.Transparent;
            this.exPanel10.BorderWidth = 1;
            this.exPanel10.Controls.Add(this.label38);
            this.exPanel10.Controls.Add(this.label36);
            this.exPanel10.Controls.Add(this.lbl_RailZ);
            this.exPanel10.Controls.Add(this.lbl_RailY);
            this.exPanel10.Controls.Add(this.lbl_RailX);
            this.exPanel10.Controls.Add(this.label33);
            this.exPanel10.Controls.Add(this.label34);
            this.exPanel10.CornerMode = SwComponent.CornerMode.Bevel;
            this.exPanel10.CornerOption = SwComponent.CornerOption.TopLeft;
            this.exPanel10.CornerRadius = 12;
            this.exPanel10.DrawFill = true;
            this.exPanel10.ForeColor = System.Drawing.Color.Black;
            this.exPanel10.Location = new System.Drawing.Point(889, 65);
            this.exPanel10.Name = "exPanel10";
            this.exPanel10.Size = new System.Drawing.Size(172, 126);
            this.exPanel10.TabIndex = 512;
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.SystemColors.Control;
            this.label38.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label38.ForeColor = System.Drawing.Color.Black;
            this.label38.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label38.Location = new System.Drawing.Point(1, 95);
            this.label38.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label38.Name = "label38";
            this.label38.Size = new System.Drawing.Size(65, 30);
            this.label38.TabIndex = 506;
            this.label38.Text = "Z Axis";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label36
            // 
            this.label36.BackColor = System.Drawing.SystemColors.Control;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label36.ForeColor = System.Drawing.Color.Black;
            this.label36.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label36.Location = new System.Drawing.Point(1, 64);
            this.label36.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(65, 30);
            this.label36.TabIndex = 504;
            this.label36.Text = "Y Axis";
            this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_RailZ
            // 
            this.lbl_RailZ.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_RailZ.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_RailZ.ForeColor = System.Drawing.Color.Black;
            this.lbl_RailZ.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_RailZ.Location = new System.Drawing.Point(67, 95);
            this.lbl_RailZ.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_RailZ.Name = "lbl_RailZ";
            this.lbl_RailZ.Size = new System.Drawing.Size(104, 30);
            this.lbl_RailZ.TabIndex = 339;
            this.lbl_RailZ.Text = "000.0000";
            this.lbl_RailZ.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_RailY
            // 
            this.lbl_RailY.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_RailY.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_RailY.ForeColor = System.Drawing.Color.Black;
            this.lbl_RailY.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_RailY.Location = new System.Drawing.Point(67, 64);
            this.lbl_RailY.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_RailY.Name = "lbl_RailY";
            this.lbl_RailY.Size = new System.Drawing.Size(104, 30);
            this.lbl_RailY.TabIndex = 339;
            this.lbl_RailY.Text = "000.0000";
            this.lbl_RailY.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_RailX
            // 
            this.lbl_RailX.BackColor = System.Drawing.Color.WhiteSmoke;
            this.lbl_RailX.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_RailX.ForeColor = System.Drawing.Color.Black;
            this.lbl_RailX.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_RailX.Location = new System.Drawing.Point(67, 33);
            this.lbl_RailX.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_RailX.Name = "lbl_RailX";
            this.lbl_RailX.Size = new System.Drawing.Size(104, 30);
            this.lbl_RailX.TabIndex = 339;
            this.lbl_RailX.Text = "000.0000";
            this.lbl_RailX.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label33
            // 
            this.label33.AutoSize = true;
            this.label33.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label33.Location = new System.Drawing.Point(36, 9);
            this.label33.Name = "label33";
            this.label33.Size = new System.Drawing.Size(106, 15);
            this.label33.TabIndex = 502;
            this.label33.Text = "In-Rail Position";
            // 
            // label34
            // 
            this.label34.BackColor = System.Drawing.SystemColors.Control;
            this.label34.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F, System.Drawing.FontStyle.Bold);
            this.label34.ForeColor = System.Drawing.Color.Black;
            this.label34.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label34.Location = new System.Drawing.Point(1, 33);
            this.label34.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label34.Name = "label34";
            this.label34.Size = new System.Drawing.Size(65, 30);
            this.label34.TabIndex = 340;
            this.label34.Text = "X Axis";
            this.label34.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Stop_InRail
            // 
            this.btn_Stop_InRail.BackColor = System.Drawing.Color.IndianRed;
            this.btn_Stop_InRail.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Stop_InRail.FlatAppearance.BorderSize = 0;
            this.btn_Stop_InRail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop_InRail.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Stop_InRail.ForeColor = System.Drawing.Color.White;
            this.btn_Stop_InRail.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Stop_InRail.Location = new System.Drawing.Point(1388, 53);
            this.btn_Stop_InRail.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Stop_InRail.Name = "btn_Stop_InRail";
            this.btn_Stop_InRail.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Stop_InRail.Size = new System.Drawing.Size(100, 80);
            this.btn_Stop_InRail.TabIndex = 513;
            this.btn_Stop_InRail.Text = "STOP";
            this.btn_Stop_InRail.UseVisualStyleBackColor = false;
            // 
            // btn_Wait_InRail
            // 
            this.btn_Wait_InRail.BackColor = System.Drawing.Color.Gray;
            this.btn_Wait_InRail.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Wait_InRail.FlatAppearance.BorderSize = 0;
            this.btn_Wait_InRail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Wait_InRail.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Wait_InRail.ForeColor = System.Drawing.Color.White;
            this.btn_Wait_InRail.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Wait_InRail.Location = new System.Drawing.Point(1268, 53);
            this.btn_Wait_InRail.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Wait_InRail.Name = "btn_Wait_InRail";
            this.btn_Wait_InRail.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Wait_InRail.Size = new System.Drawing.Size(100, 80);
            this.btn_Wait_InRail.TabIndex = 467;
            this.btn_Wait_InRail.Text = "MOVE WAIT";
            this.btn_Wait_InRail.UseVisualStyleBackColor = false;
            this.btn_Wait_InRail.Click += new System.EventHandler(this.btn_Manual_Click);
            // 
            // btn_unLoading_InRail
            // 
            this.btn_unLoading_InRail.BackColor = System.Drawing.Color.Gray;
            this.btn_unLoading_InRail.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_unLoading_InRail.FlatAppearance.BorderSize = 0;
            this.btn_unLoading_InRail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_unLoading_InRail.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_unLoading_InRail.ForeColor = System.Drawing.Color.White;
            this.btn_unLoading_InRail.Image = global::SW25.Properties.Resources.unloading_rail;
            this.btn_unLoading_InRail.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_unLoading_InRail.Location = new System.Drawing.Point(1201, 785);
            this.btn_unLoading_InRail.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_unLoading_InRail.Name = "btn_unLoading_InRail";
            this.btn_unLoading_InRail.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_unLoading_InRail.Size = new System.Drawing.Size(146, 110);
            this.btn_unLoading_InRail.TabIndex = 511;
            this.btn_unLoading_InRail.Text = "UnLoading";
            this.btn_unLoading_InRail.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_unLoading_InRail.UseVisualStyleBackColor = false;
            this.btn_unLoading_InRail.Visible = false;
            this.btn_unLoading_InRail.Click += new System.EventHandler(this.btn_Manual_Click);
            // 
            // btn_Loading_InConv
            // 
            this.btn_Loading_InConv.BackColor = System.Drawing.Color.Gray;
            this.btn_Loading_InConv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Loading_InConv.FlatAppearance.BorderSize = 0;
            this.btn_Loading_InConv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Loading_InConv.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Loading_InConv.ForeColor = System.Drawing.Color.White;
            this.btn_Loading_InConv.Image = global::SW25.Properties.Resources.loading;
            this.btn_Loading_InConv.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Loading_InConv.Location = new System.Drawing.Point(209, 785);
            this.btn_Loading_InConv.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Loading_InConv.Name = "btn_Loading_InConv";
            this.btn_Loading_InConv.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Loading_InConv.Size = new System.Drawing.Size(146, 110);
            this.btn_Loading_InConv.TabIndex = 510;
            this.btn_Loading_InConv.Text = "Loading";
            this.btn_Loading_InConv.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Loading_InConv.UseVisualStyleBackColor = false;
            this.btn_Loading_InConv.Click += new System.EventHandler(this.btn_Manual_Click);
            // 
            // btn_Send_InConv
            // 
            this.btn_Send_InConv.BackColor = System.Drawing.Color.Gray;
            this.btn_Send_InConv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Send_InConv.FlatAppearance.BorderSize = 0;
            this.btn_Send_InConv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Send_InConv.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Send_InConv.ForeColor = System.Drawing.Color.White;
            this.btn_Send_InConv.Image = global::SW25.Properties.Resources.unloading;
            this.btn_Send_InConv.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Send_InConv.Location = new System.Drawing.Point(533, 785);
            this.btn_Send_InConv.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Send_InConv.Name = "btn_Send_InConv";
            this.btn_Send_InConv.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Send_InConv.Size = new System.Drawing.Size(146, 110);
            this.btn_Send_InConv.TabIndex = 509;
            this.btn_Send_InConv.Text = "Send In-Rail";
            this.btn_Send_InConv.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Send_InConv.UseVisualStyleBackColor = false;
            this.btn_Send_InConv.Click += new System.EventHandler(this.btn_Manual_Click);
            // 
            // btn_Align_InRail
            // 
            this.btn_Align_InRail.BackColor = System.Drawing.Color.Gray;
            this.btn_Align_InRail.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Align_InRail.FlatAppearance.BorderSize = 0;
            this.btn_Align_InRail.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Align_InRail.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Align_InRail.ForeColor = System.Drawing.Color.White;
            this.btn_Align_InRail.Image = ((System.Drawing.Image)(resources.GetObject("btn_Align_InRail.Image")));
            this.btn_Align_InRail.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Align_InRail.Location = new System.Drawing.Point(1039, 785);
            this.btn_Align_InRail.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Align_InRail.Name = "btn_Align_InRail";
            this.btn_Align_InRail.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Align_InRail.Size = new System.Drawing.Size(146, 110);
            this.btn_Align_InRail.TabIndex = 502;
            this.btn_Align_InRail.Text = "Align";
            this.btn_Align_InRail.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Align_InRail.UseVisualStyleBackColor = false;
            this.btn_Align_InRail.Click += new System.EventHandler(this.btn_Manual_Click);
            // 
            // btn_BarcodeRead_InConv
            // 
            this.btn_BarcodeRead_InConv.BackColor = System.Drawing.Color.Gray;
            this.btn_BarcodeRead_InConv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_BarcodeRead_InConv.FlatAppearance.BorderSize = 0;
            this.btn_BarcodeRead_InConv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_BarcodeRead_InConv.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_BarcodeRead_InConv.ForeColor = System.Drawing.Color.White;
            this.btn_BarcodeRead_InConv.Image = global::SW25.Properties.Resources.Barcode;
            this.btn_BarcodeRead_InConv.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_BarcodeRead_InConv.Location = new System.Drawing.Point(371, 785);
            this.btn_BarcodeRead_InConv.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_BarcodeRead_InConv.Name = "btn_BarcodeRead_InConv";
            this.btn_BarcodeRead_InConv.Size = new System.Drawing.Size(146, 110);
            this.btn_BarcodeRead_InConv.TabIndex = 506;
            this.btn_BarcodeRead_InConv.Text = "Barcode Read";
            this.btn_BarcodeRead_InConv.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_BarcodeRead_InConv.UseVisualStyleBackColor = false;
            this.btn_BarcodeRead_InConv.Click += new System.EventHandler(this.btn_Manual_Click);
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
            this.exLabel2.Location = new System.Drawing.Point(887, 10);
            this.exLabel2.Name = "exLabel2";
            this.exLabel2.Size = new System.Drawing.Size(605, 23);
            this.exLabel2.TabIndex = 489;
            this.exLabel2.Text = "                                                      In-rail                    " +
    "                                   ";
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
            this.exLabel1.Location = new System.Drawing.Point(214, 10);
            this.exLabel1.Name = "exLabel1";
            this.exLabel1.Size = new System.Drawing.Size(570, 23);
            this.exLabel1.TabIndex = 488;
            this.exLabel1.Text = "                                              In Conveyor                        " +
    "                     ";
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
            this.lbl_Name.Text = "Loader";
            this.lbl_Name.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel1
            // 
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.Controls.Add(this.lbl_InRail_Gripper_In);
            this.panel1.Controls.Add(this.lbl_InRail_On);
            this.panel1.Controls.Add(this.lbl_ClampR_Close);
            this.panel1.Controls.Add(this.lbl_ClampR_Open);
            this.panel1.Controls.Add(this.exLabel212);
            this.panel1.Controls.Add(this.lbl_ClampL_Close);
            this.panel1.Controls.Add(this.lbl_ClampL_Open);
            this.panel1.Controls.Add(this.exLabel211);
            this.panel1.Location = new System.Drawing.Point(889, 242);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(599, 466);
            this.panel1.TabIndex = 486;
            // 
            // lbl_InRail_Gripper_In
            // 
            this.lbl_InRail_Gripper_In.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InRail_Gripper_In.BorderColor = System.Drawing.Color.Gray;
            this.lbl_InRail_Gripper_In.BorderWidth = 1;
            this.lbl_InRail_Gripper_In.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_InRail_Gripper_In.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_InRail_Gripper_In.CornerRadius = 15;
            this.lbl_InRail_Gripper_In.DrawFill = true;
            this.lbl_InRail_Gripper_In.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InRail_Gripper_In.ForeColor = System.Drawing.Color.Black;
            this.lbl_InRail_Gripper_In.Location = new System.Drawing.Point(247, 51);
            this.lbl_InRail_Gripper_In.Name = "lbl_InRail_Gripper_In";
            this.lbl_InRail_Gripper_In.Size = new System.Drawing.Size(95, 26);
            this.lbl_InRail_Gripper_In.TabIndex = 553;
            this.lbl_InRail_Gripper_In.Text = "In-Rail Gripper In";
            this.lbl_InRail_Gripper_In.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_InRail_On
            // 
            this.lbl_InRail_On.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InRail_On.BorderColor = System.Drawing.Color.Gray;
            this.lbl_InRail_On.BorderWidth = 1;
            this.lbl_InRail_On.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_InRail_On.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_InRail_On.CornerRadius = 15;
            this.lbl_InRail_On.DrawFill = true;
            this.lbl_InRail_On.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InRail_On.ForeColor = System.Drawing.Color.Black;
            this.lbl_InRail_On.Location = new System.Drawing.Point(147, 82);
            this.lbl_InRail_On.Name = "lbl_InRail_On";
            this.lbl_InRail_On.Size = new System.Drawing.Size(95, 26);
            this.lbl_InRail_On.TabIndex = 528;
            this.lbl_InRail_On.Text = "In-Rail On";
            this.lbl_InRail_On.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_ClampR_Close
            // 
            this.lbl_ClampR_Close.BackColor = System.Drawing.Color.Silver;
            this.lbl_ClampR_Close.BorderColor = System.Drawing.Color.Silver;
            this.lbl_ClampR_Close.BorderWidth = 1;
            this.lbl_ClampR_Close.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_ClampR_Close.CornerOption = SwComponent.CornerOption.BottomRight;
            this.lbl_ClampR_Close.CornerRadius = 6;
            this.lbl_ClampR_Close.DrawFill = true;
            this.lbl_ClampR_Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_ClampR_Close.ForeColor = System.Drawing.Color.Black;
            this.lbl_ClampR_Close.Location = new System.Drawing.Point(502, 60);
            this.lbl_ClampR_Close.Margin = new System.Windows.Forms.Padding(3, 0, 3, 5);
            this.lbl_ClampR_Close.Name = "lbl_ClampR_Close";
            this.lbl_ClampR_Close.Size = new System.Drawing.Size(50, 26);
            this.lbl_ClampR_Close.TabIndex = 552;
            this.lbl_ClampR_Close.Text = "Close";
            this.lbl_ClampR_Close.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_ClampR_Open
            // 
            this.lbl_ClampR_Open.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbl_ClampR_Open.BorderColor = System.Drawing.Color.Silver;
            this.lbl_ClampR_Open.BorderWidth = 1;
            this.lbl_ClampR_Open.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_ClampR_Open.CornerOption = SwComponent.CornerOption.BottomRight;
            this.lbl_ClampR_Open.CornerRadius = 6;
            this.lbl_ClampR_Open.DrawFill = true;
            this.lbl_ClampR_Open.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_ClampR_Open.ForeColor = System.Drawing.Color.Black;
            this.lbl_ClampR_Open.Location = new System.Drawing.Point(451, 60);
            this.lbl_ClampR_Open.Margin = new System.Windows.Forms.Padding(3, 0, 3, 5);
            this.lbl_ClampR_Open.Name = "lbl_ClampR_Open";
            this.lbl_ClampR_Open.Size = new System.Drawing.Size(50, 26);
            this.lbl_ClampR_Open.TabIndex = 551;
            this.lbl_ClampR_Open.Text = "Open";
            this.lbl_ClampR_Open.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // exLabel212
            // 
            this.exLabel212.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel212.BorderColor = System.Drawing.Color.Gray;
            this.exLabel212.BorderWidth = 1;
            this.exLabel212.CornerMode = SwComponent.CornerMode.Bevel;
            this.exLabel212.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.exLabel212.CornerRadius = 17;
            this.exLabel212.DrawFill = true;
            this.exLabel212.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.exLabel212.ForeColor = System.Drawing.Color.Black;
            this.exLabel212.Location = new System.Drawing.Point(385, 57);
            this.exLabel212.Margin = new System.Windows.Forms.Padding(3, 0, 3, 5);
            this.exLabel212.Name = "exLabel212";
            this.exLabel212.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.exLabel212.Size = new System.Drawing.Size(170, 32);
            this.exLabel212.TabIndex = 550;
            this.exLabel212.Text = "Clamp-R";
            this.exLabel212.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_ClampL_Close
            // 
            this.lbl_ClampL_Close.BackColor = System.Drawing.Color.Silver;
            this.lbl_ClampL_Close.BorderColor = System.Drawing.Color.Silver;
            this.lbl_ClampL_Close.BorderWidth = 1;
            this.lbl_ClampL_Close.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_ClampL_Close.CornerOption = SwComponent.CornerOption.BottomRight;
            this.lbl_ClampL_Close.CornerRadius = 6;
            this.lbl_ClampL_Close.DrawFill = true;
            this.lbl_ClampL_Close.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_ClampL_Close.ForeColor = System.Drawing.Color.Black;
            this.lbl_ClampL_Close.Location = new System.Drawing.Point(465, 26);
            this.lbl_ClampL_Close.Margin = new System.Windows.Forms.Padding(3, 0, 3, 5);
            this.lbl_ClampL_Close.Name = "lbl_ClampL_Close";
            this.lbl_ClampL_Close.Size = new System.Drawing.Size(50, 26);
            this.lbl_ClampL_Close.TabIndex = 549;
            this.lbl_ClampL_Close.Text = "Close";
            this.lbl_ClampL_Close.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_ClampL_Open
            // 
            this.lbl_ClampL_Open.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.lbl_ClampL_Open.BorderColor = System.Drawing.Color.Silver;
            this.lbl_ClampL_Open.BorderWidth = 1;
            this.lbl_ClampL_Open.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_ClampL_Open.CornerOption = SwComponent.CornerOption.BottomRight;
            this.lbl_ClampL_Open.CornerRadius = 6;
            this.lbl_ClampL_Open.DrawFill = true;
            this.lbl_ClampL_Open.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_ClampL_Open.ForeColor = System.Drawing.Color.Black;
            this.lbl_ClampL_Open.Location = new System.Drawing.Point(414, 26);
            this.lbl_ClampL_Open.Margin = new System.Windows.Forms.Padding(3, 0, 3, 5);
            this.lbl_ClampL_Open.Name = "lbl_ClampL_Open";
            this.lbl_ClampL_Open.Size = new System.Drawing.Size(50, 26);
            this.lbl_ClampL_Open.TabIndex = 548;
            this.lbl_ClampL_Open.Text = "Open";
            this.lbl_ClampL_Open.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // exLabel211
            // 
            this.exLabel211.BackColor = System.Drawing.SystemColors.Control;
            this.exLabel211.BorderColor = System.Drawing.Color.Gray;
            this.exLabel211.BorderWidth = 1;
            this.exLabel211.CornerMode = SwComponent.CornerMode.Bevel;
            this.exLabel211.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.exLabel211.CornerRadius = 17;
            this.exLabel211.DrawFill = true;
            this.exLabel211.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.exLabel211.ForeColor = System.Drawing.Color.Black;
            this.exLabel211.Location = new System.Drawing.Point(348, 23);
            this.exLabel211.Margin = new System.Windows.Forms.Padding(3, 0, 3, 5);
            this.exLabel211.Name = "exLabel211";
            this.exLabel211.Padding = new System.Windows.Forms.Padding(15, 0, 0, 0);
            this.exLabel211.Size = new System.Drawing.Size(170, 32);
            this.exLabel211.TabIndex = 547;
            this.exLabel211.Text = "Clamp-L";
            this.exLabel211.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel2.BackgroundImage")));
            this.panel2.Controls.Add(this.lbl_InConv_Arrive);
            this.panel2.Controls.Add(this.lbl_InConv_In);
            this.panel2.Location = new System.Drawing.Point(209, 242);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(567, 449);
            this.panel2.TabIndex = 487;
            // 
            // lbl_InConv_Arrive
            // 
            this.lbl_InConv_Arrive.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InConv_Arrive.BorderColor = System.Drawing.Color.Gray;
            this.lbl_InConv_Arrive.BorderWidth = 1;
            this.lbl_InConv_Arrive.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_InConv_Arrive.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopLeft | SwComponent.CornerOption.BottomLeft)));
            this.lbl_InConv_Arrive.CornerRadius = 15;
            this.lbl_InConv_Arrive.DrawFill = true;
            this.lbl_InConv_Arrive.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InConv_Arrive.ForeColor = System.Drawing.Color.Black;
            this.lbl_InConv_Arrive.Location = new System.Drawing.Point(465, 189);
            this.lbl_InConv_Arrive.Name = "lbl_InConv_Arrive";
            this.lbl_InConv_Arrive.Size = new System.Drawing.Size(99, 26);
            this.lbl_InConv_Arrive.TabIndex = 515;
            this.lbl_InConv_Arrive.Text = "Conveyer Arrive ";
            this.lbl_InConv_Arrive.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_InConv_In
            // 
            this.lbl_InConv_In.BackColor = System.Drawing.SystemColors.Control;
            this.lbl_InConv_In.BorderColor = System.Drawing.Color.Gray;
            this.lbl_InConv_In.BorderWidth = 1;
            this.lbl_InConv_In.CornerMode = SwComponent.CornerMode.Bevel;
            this.lbl_InConv_In.CornerOption = ((SwComponent.CornerOption)((SwComponent.CornerOption.TopRight | SwComponent.CornerOption.BottomRight)));
            this.lbl_InConv_In.CornerRadius = 15;
            this.lbl_InConv_In.DrawFill = true;
            this.lbl_InConv_In.Font = new System.Drawing.Font("Microsoft Sans Serif", 8F);
            this.lbl_InConv_In.ForeColor = System.Drawing.Color.Black;
            this.lbl_InConv_In.Location = new System.Drawing.Point(78, 129);
            this.lbl_InConv_In.Name = "lbl_InConv_In";
            this.lbl_InConv_In.Size = new System.Drawing.Size(81, 26);
            this.lbl_InConv_In.TabIndex = 514;
            this.lbl_InConv_In.Text = "Conveyer In   ";
            this.lbl_InConv_In.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwManual_Loader
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.Controls.Add(this.pnl_View);
            this.Controls.Add(this.pnl_Base);
            this.DoubleBuffered = true;
            this.Name = "VwManual_Loader";
            this.Size = new System.Drawing.Size(1720, 920);
            this.pnl_View.ResumeLayout(false);
            this.pnl_View.PerformLayout();
            this.exPanel1.ResumeLayout(false);
            this.exPanel1.PerformLayout();
            this.exPanel10.ResumeLayout(false);
            this.exPanel10.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.Panel pnl_View;
        private SwComponent.ExLabel exLabel2;
        private SwComponent.ExLabel exLabel1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_RailZ;
        private System.Windows.Forms.Label lbl_RailX;
        private System.Windows.Forms.Label lbl_RailY;
        private System.Windows.Forms.Label lbl_InConY1;
        private System.Windows.Forms.Label lbl_InConR2;
        private System.Windows.Forms.Button btn_Align_InRail;
        private System.Windows.Forms.Button btn_BarcodeRead_InConv;
        private System.Windows.Forms.Label lbl_InConBY;
        private System.Windows.Forms.Label lbl_InConY2;
        private System.Windows.Forms.Label lbl_InConR1;
        private System.Windows.Forms.Button btn_Send_InConv;
        private System.Windows.Forms.Button btn_Loading_InConv;
        private System.Windows.Forms.Button btn_unLoading_InRail;
        private SwComponent.ExPanel exPanel10;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label33;
        private System.Windows.Forms.Label label34;
        private SwComponent.ExPanel exPanel1;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lbl_Name;
        private System.Windows.Forms.Button btn_Wait_InRail;
        private System.Windows.Forms.Button btn_Wait_InConv;
        private System.Windows.Forms.Button btn_Stop_InRail;
        private System.Windows.Forms.Button btn_stop_InConveyor;
        private System.Windows.Forms.Button btn_Loading_InRail;
        private SwComponent.ExLabel2 lbl_InRail_Air;
        private SwComponent.ExLabel2 lbl_InRail_Vacuum;
        private SwComponent.ExLabel2 lbl_InRail_VacuumBreak;
        private SwComponent.ExLabel2 lbl_INConv_Ionizer_On;
        private SwComponent.ExLabel2 lbl_INConv_Ionizer_Alarm;
        private SwComponent.ExLabel2 lbl_INConv_Ionizer_Level;
        private SwComponent.ExLabel2 lbl_InConv_Arrive;
        private SwComponent.ExLabel2 lbl_InConv_In;
        private SwComponent.ExLabel2 lbl_ClampR_Close;
        private SwComponent.ExLabel2 lbl_ClampR_Open;
        private SwComponent.ExLabel2 exLabel212;
        private SwComponent.ExLabel2 lbl_ClampL_Close;
        private SwComponent.ExLabel2 lbl_ClampL_Open;
        private SwComponent.ExLabel2 exLabel211;
        private SwComponent.ExLabel2 lbl_InRail_In;
        private SwComponent.ExLabel2 lbl_InRail_Gripper_In;
        private SwComponent.ExLabel2 lbl_InRail_On;
    }
}

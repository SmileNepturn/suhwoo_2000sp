
namespace SW25.MessageUI
{
    partial class VwMsgGreen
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
            this.lbl_Title = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Close = new System.Windows.Forms.Button();
            this.pnl_Cool = new System.Windows.Forms.Panel();
            this.rdb_CoolOn = new System.Windows.Forms.RadioButton();
            this.rdb_CoolOff = new System.Windows.Forms.RadioButton();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rdb_GreenOn = new System.Windows.Forms.RadioButton();
            this.rdb_GreenOff = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnl_Standby = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txt_Time = new SwComponent.ExTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.pnl_Pump = new System.Windows.Forms.Panel();
            this.rdb_PumpOn = new System.Windows.Forms.RadioButton();
            this.rdb_PumpOff = new System.Windows.Forms.RadioButton();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_Remain = new System.Windows.Forms.Label();
            this.lbl_Text = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnl_Cool.SuspendLayout();
            this.panel3.SuspendLayout();
            this.pnl_Standby.SuspendLayout();
            this.pnl_Pump.SuspendLayout();
            this.SuspendLayout();
            // 
            // lbl_Title
            // 
            this.lbl_Title.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Title.Font = new System.Drawing.Font("Arial Black", 15F, System.Drawing.FontStyle.Bold);
            this.lbl_Title.ForeColor = System.Drawing.Color.Black;
            this.lbl_Title.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Title.Location = new System.Drawing.Point(10, 10);
            this.lbl_Title.Name = "lbl_Title";
            this.lbl_Title.Padding = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.lbl_Title.Size = new System.Drawing.Size(400, 50);
            this.lbl_Title.TabIndex = 311;
            this.lbl_Title.Text = "GREEN MODE";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.lbl_Text);
            this.panel1.Controls.Add(this.pnl_Pump);
            this.panel1.Controls.Add(this.pnl_Standby);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.pnl_Cool);
            this.panel1.Location = new System.Drawing.Point(10, 80);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(780, 500);
            this.panel1.TabIndex = 314;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Save.FlatAppearance.BorderSize = 2;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.White;
            this.btn_Save.Location = new System.Drawing.Point(10, 600);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(150, 90);
            this.btn_Save.TabIndex = 352;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Close
            // 
            this.btn_Close.BackColor = System.Drawing.Color.DimGray;
            this.btn_Close.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Close.FlatAppearance.BorderSize = 2;
            this.btn_Close.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Close.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Close.ForeColor = System.Drawing.Color.White;
            this.btn_Close.Location = new System.Drawing.Point(640, 600);
            this.btn_Close.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Close.Name = "btn_Close";
            this.btn_Close.Size = new System.Drawing.Size(150, 90);
            this.btn_Close.TabIndex = 313;
            this.btn_Close.Text = "CLOSE";
            this.btn_Close.UseVisualStyleBackColor = false;
            this.btn_Close.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // pnl_Cool
            // 
            this.pnl_Cool.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Cool.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Cool.Controls.Add(this.rdb_CoolOn);
            this.pnl_Cool.Controls.Add(this.rdb_CoolOff);
            this.pnl_Cool.Controls.Add(this.label10);
            this.pnl_Cool.Controls.Add(this.label11);
            this.pnl_Cool.Location = new System.Drawing.Point(10, 230);
            this.pnl_Cool.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnl_Cool.Name = "pnl_Cool";
            this.pnl_Cool.Size = new System.Drawing.Size(760, 100);
            this.pnl_Cool.TabIndex = 318;
            // 
            // rdb_CoolOn
            // 
            this.rdb_CoolOn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_CoolOn.BackColor = System.Drawing.Color.LightGray;
            this.rdb_CoolOn.Checked = true;
            this.rdb_CoolOn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_CoolOn.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_CoolOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_CoolOn.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_CoolOn.Location = new System.Drawing.Point(655, 40);
            this.rdb_CoolOn.Name = "rdb_CoolOn";
            this.rdb_CoolOn.Size = new System.Drawing.Size(95, 50);
            this.rdb_CoolOn.TabIndex = 314;
            this.rdb_CoolOn.TabStop = true;
            this.rdb_CoolOn.Text = "Enable";
            this.rdb_CoolOn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_CoolOn.UseVisualStyleBackColor = false;
            // 
            // rdb_CoolOff
            // 
            this.rdb_CoolOff.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_CoolOff.BackColor = System.Drawing.Color.LightGray;
            this.rdb_CoolOff.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_CoolOff.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_CoolOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_CoolOff.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_CoolOff.Location = new System.Drawing.Point(550, 40);
            this.rdb_CoolOff.Name = "rdb_CoolOff";
            this.rdb_CoolOff.Size = new System.Drawing.Size(95, 50);
            this.rdb_CoolOff.TabIndex = 313;
            this.rdb_CoolOff.Text = "Disable";
            this.rdb_CoolOff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_CoolOff.UseVisualStyleBackColor = false;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(10, 40);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label10.Size = new System.Drawing.Size(535, 50);
            this.label10.TabIndex = 312;
            this.label10.Text = "When the equipment is in an idle state, the spindle coolant will automatically tu" +
    "rn off after a specified period of time.";
            this.label10.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.Black;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(10, 10);
            this.label11.Name = "label11";
            this.label11.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label11.Size = new System.Drawing.Size(450, 30);
            this.label11.TabIndex = 310;
            this.label11.Text = "Auto Spindle Coolant Off";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.lbl_Remain);
            this.panel3.Controls.Add(this.rdb_GreenOn);
            this.panel3.Controls.Add(this.rdb_GreenOff);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(10, 10);
            this.panel3.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(760, 100);
            this.panel3.TabIndex = 319;
            // 
            // rdb_GreenOn
            // 
            this.rdb_GreenOn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_GreenOn.BackColor = System.Drawing.Color.LightGray;
            this.rdb_GreenOn.Checked = true;
            this.rdb_GreenOn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_GreenOn.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_GreenOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_GreenOn.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_GreenOn.Location = new System.Drawing.Point(655, 40);
            this.rdb_GreenOn.Name = "rdb_GreenOn";
            this.rdb_GreenOn.Size = new System.Drawing.Size(95, 50);
            this.rdb_GreenOn.TabIndex = 314;
            this.rdb_GreenOn.TabStop = true;
            this.rdb_GreenOn.Text = "Enable";
            this.rdb_GreenOn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_GreenOn.UseVisualStyleBackColor = false;
            // 
            // rdb_GreenOff
            // 
            this.rdb_GreenOff.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_GreenOff.BackColor = System.Drawing.Color.LightGray;
            this.rdb_GreenOff.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_GreenOff.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_GreenOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_GreenOff.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_GreenOff.Location = new System.Drawing.Point(550, 40);
            this.rdb_GreenOff.Name = "rdb_GreenOff";
            this.rdb_GreenOff.Size = new System.Drawing.Size(95, 50);
            this.rdb_GreenOff.TabIndex = 313;
            this.rdb_GreenOff.Text = "Disable";
            this.rdb_GreenOff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_GreenOff.UseVisualStyleBackColor = false;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(10, 40);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(535, 50);
            this.label1.TabIndex = 312;
            this.label1.Text = "When the equipment is in the Idle state and the specified time is exceeded, Green" +
    " Mode will be activated.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(10, 10);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(200, 30);
            this.label2.TabIndex = 310;
            this.label2.Text = "Green Mode ";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Standby
            // 
            this.pnl_Standby.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Standby.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Standby.Controls.Add(this.label8);
            this.pnl_Standby.Controls.Add(this.txt_Time);
            this.pnl_Standby.Controls.Add(this.label3);
            this.pnl_Standby.Controls.Add(this.label4);
            this.pnl_Standby.Location = new System.Drawing.Point(10, 120);
            this.pnl_Standby.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnl_Standby.Name = "pnl_Standby";
            this.pnl_Standby.Size = new System.Drawing.Size(760, 100);
            this.pnl_Standby.TabIndex = 319;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(10, 40);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(535, 50);
            this.label3.TabIndex = 312;
            this.label3.Text = "Green Mode is activated after a specified time has elapsed in the Idle state.";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(10, 10);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(450, 30);
            this.label4.TabIndex = 310;
            this.label4.Text = "Standby Time";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // txt_Time
            // 
            this.txt_Time.ExMax = 60D;
            this.txt_Time.ExMin = 0D;
            this.txt_Time.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Time.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Time.ExWaterMark = "0";
            this.txt_Time.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_Time.ForeColor = System.Drawing.Color.Black;
            this.txt_Time.IsWaterMarkSuppressed = false;
            this.txt_Time.Location = new System.Drawing.Point(550, 50);
            this.txt_Time.Name = "txt_Time";
            this.txt_Time.Size = new System.Drawing.Size(150, 40);
            this.txt_Time.TabIndex = 313;
            this.txt_Time.Text = "0";
            this.txt_Time.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(700, 60);
            this.label8.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 30);
            this.label8.TabIndex = 353;
            this.label8.Text = "min";
            this.label8.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // pnl_Pump
            // 
            this.pnl_Pump.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Pump.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Pump.Controls.Add(this.rdb_PumpOn);
            this.pnl_Pump.Controls.Add(this.rdb_PumpOff);
            this.pnl_Pump.Controls.Add(this.label5);
            this.pnl_Pump.Controls.Add(this.label6);
            this.pnl_Pump.Location = new System.Drawing.Point(10, 340);
            this.pnl_Pump.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnl_Pump.Name = "pnl_Pump";
            this.pnl_Pump.Size = new System.Drawing.Size(760, 100);
            this.pnl_Pump.TabIndex = 319;
            // 
            // rdb_PumpOn
            // 
            this.rdb_PumpOn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_PumpOn.BackColor = System.Drawing.Color.LightGray;
            this.rdb_PumpOn.Checked = true;
            this.rdb_PumpOn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_PumpOn.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_PumpOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_PumpOn.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_PumpOn.Location = new System.Drawing.Point(655, 40);
            this.rdb_PumpOn.Name = "rdb_PumpOn";
            this.rdb_PumpOn.Size = new System.Drawing.Size(95, 50);
            this.rdb_PumpOn.TabIndex = 314;
            this.rdb_PumpOn.TabStop = true;
            this.rdb_PumpOn.Text = "Enable";
            this.rdb_PumpOn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_PumpOn.UseVisualStyleBackColor = false;
            // 
            // rdb_PumpOff
            // 
            this.rdb_PumpOff.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_PumpOff.BackColor = System.Drawing.Color.LightGray;
            this.rdb_PumpOff.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_PumpOff.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_PumpOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_PumpOff.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_PumpOff.Location = new System.Drawing.Point(550, 40);
            this.rdb_PumpOff.Name = "rdb_PumpOff";
            this.rdb_PumpOff.Size = new System.Drawing.Size(95, 50);
            this.rdb_PumpOff.TabIndex = 313;
            this.rdb_PumpOff.Text = "Disable";
            this.rdb_PumpOff.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_PumpOff.UseVisualStyleBackColor = false;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(10, 40);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(535, 50);
            this.label5.TabIndex = 312;
            this.label5.Text = "When the equipment is in an idle state, the pump will automatically turn off afte" +
    "r a specified period of time.";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(10, 10);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label6.Size = new System.Drawing.Size(450, 30);
            this.label6.TabIndex = 310;
            this.label6.Text = "Auto Pump Off";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Remain
            // 
            this.lbl_Remain.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Remain.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.lbl_Remain.ForeColor = System.Drawing.Color.DimGray;
            this.lbl_Remain.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Remain.Location = new System.Drawing.Point(439, 10);
            this.lbl_Remain.Name = "lbl_Remain";
            this.lbl_Remain.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Remain.Size = new System.Drawing.Size(311, 30);
            this.lbl_Remain.TabIndex = 315;
            this.lbl_Remain.Text = "Remain Time : 000min";
            this.lbl_Remain.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_Text
            // 
            this.lbl_Text.BackColor = System.Drawing.Color.Lime;
            this.lbl_Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Text.ForeColor = System.Drawing.Color.Black;
            this.lbl_Text.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Text.Location = new System.Drawing.Point(10, 460);
            this.lbl_Text.Name = "lbl_Text";
            this.lbl_Text.Size = new System.Drawing.Size(760, 30);
            this.lbl_Text.TabIndex = 323;
            this.lbl_Text.Text = "New Passward";
            this.lbl_Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Text.Visible = false;
            // 
            // VwMsgGreen
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Close);
            this.Controls.Add(this.lbl_Title);
            this.Controls.Add(this.btn_Save);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgGreen";
            this.Size = new System.Drawing.Size(800, 700);
            this.panel1.ResumeLayout(false);
            this.pnl_Cool.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.pnl_Standby.ResumeLayout(false);
            this.pnl_Standby.PerformLayout();
            this.pnl_Pump.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Close;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Panel pnl_Standby;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rdb_GreenOn;
        private System.Windows.Forms.RadioButton rdb_GreenOff;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel pnl_Cool;
        private System.Windows.Forms.RadioButton rdb_CoolOn;
        private System.Windows.Forms.RadioButton rdb_CoolOff;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private SwComponent.ExTextBox txt_Time;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Panel pnl_Pump;
        private System.Windows.Forms.RadioButton rdb_PumpOn;
        private System.Windows.Forms.RadioButton rdb_PumpOff;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_Remain;
        private System.Windows.Forms.Label lbl_Text;
    }
}


namespace SW25.GUI
{
    partial class VwSystem_Spindle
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
            this.label12 = new System.Windows.Forms.Label();
            this.pnl_Stat = new System.Windows.Forms.Panel();
            this.lbl_Cool = new System.Windows.Forms.Label();
            this.btn_Clear = new System.Windows.Forms.Button();
            this.btn_SrvOff = new System.Windows.Forms.Button();
            this.btn_SrvOn = new System.Windows.Forms.Button();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.lbl_Busy = new System.Windows.Forms.Label();
            this.lbl_Alarm = new System.Windows.Forms.Label();
            this.lbl_Servo = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.lbl_Vel = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.panel6 = new System.Windows.Forms.Panel();
            this.label21 = new System.Windows.Forms.Label();
            this.lbl_Load = new System.Windows.Forms.Label();
            this.label24 = new System.Windows.Forms.Label();
            this.pnl_Run = new System.Windows.Forms.Panel();
            this.txt_Pos = new SwComponent.ExTextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.btn_Run = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Cur = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.panel8 = new System.Windows.Forms.Panel();
            this.lbx_Spindle = new System.Windows.Forms.ListBox();
            this.label2 = new System.Windows.Forms.Label();
            this.panel12 = new System.Windows.Forms.Panel();
            this.txt_MinVel = new SwComponent.ExTextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.txt_MaxVel = new SwComponent.ExTextBox();
            this.label47 = new System.Windows.Forms.Label();
            this.label52 = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.label44 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lbl_ErrorCode = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.pnl_Stat.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel6.SuspendLayout();
            this.pnl_Run.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel8.SuspendLayout();
            this.panel12.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.DimGray;
            this.label12.Dock = System.Windows.Forms.DockStyle.Top;
            this.label12.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(0, 0);
            this.label12.Name = "label12";
            this.label12.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label12.Size = new System.Drawing.Size(520, 30);
            this.label12.TabIndex = 309;
            this.label12.Text = "STATUS";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Stat
            // 
            this.pnl_Stat.BackColor = System.Drawing.Color.White;
            this.pnl_Stat.Controls.Add(this.lbl_Cool);
            this.pnl_Stat.Controls.Add(this.btn_Clear);
            this.pnl_Stat.Controls.Add(this.btn_SrvOff);
            this.pnl_Stat.Controls.Add(this.btn_SrvOn);
            this.pnl_Stat.Controls.Add(this.btn_Stop);
            this.pnl_Stat.Controls.Add(this.lbl_Busy);
            this.pnl_Stat.Controls.Add(this.lbl_Alarm);
            this.pnl_Stat.Controls.Add(this.lbl_Servo);
            this.pnl_Stat.Controls.Add(this.label12);
            this.pnl_Stat.Location = new System.Drawing.Point(765, 10);
            this.pnl_Stat.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.pnl_Stat.Name = "pnl_Stat";
            this.pnl_Stat.Size = new System.Drawing.Size(520, 286);
            this.pnl_Stat.TabIndex = 310;
            // 
            // lbl_Cool
            // 
            this.lbl_Cool.BackColor = System.Drawing.Color.Lime;
            this.lbl_Cool.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Cool.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Cool.Location = new System.Drawing.Point(246, 40);
            this.lbl_Cool.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Cool.Name = "lbl_Cool";
            this.lbl_Cool.Size = new System.Drawing.Size(108, 40);
            this.lbl_Cool.TabIndex = 329;
            this.lbl_Cool.Text = "COOLANT";
            this.lbl_Cool.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_Clear
            // 
            this.btn_Clear.BackColor = System.Drawing.Color.LightGray;
            this.btn_Clear.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Clear.FlatAppearance.BorderSize = 2;
            this.btn_Clear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Clear.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Clear.ForeColor = System.Drawing.Color.Black;
            this.btn_Clear.Location = new System.Drawing.Point(246, 140);
            this.btn_Clear.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Clear.Name = "btn_Clear";
            this.btn_Clear.Size = new System.Drawing.Size(108, 60);
            this.btn_Clear.TabIndex = 328;
            this.btn_Clear.Text = "CLEAR";
            this.btn_Clear.UseVisualStyleBackColor = false;
            this.btn_Clear.Click += new System.EventHandler(this.btn_Clear_Click);
            // 
            // btn_SrvOff
            // 
            this.btn_SrvOff.BackColor = System.Drawing.Color.LightGray;
            this.btn_SrvOff.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_SrvOff.FlatAppearance.BorderSize = 2;
            this.btn_SrvOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SrvOff.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SrvOff.ForeColor = System.Drawing.Color.Black;
            this.btn_SrvOff.Location = new System.Drawing.Point(128, 140);
            this.btn_SrvOff.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_SrvOff.Name = "btn_SrvOff";
            this.btn_SrvOff.Size = new System.Drawing.Size(108, 60);
            this.btn_SrvOff.TabIndex = 327;
            this.btn_SrvOff.Text = "SERVO OFF";
            this.btn_SrvOff.UseVisualStyleBackColor = false;
            this.btn_SrvOff.Click += new System.EventHandler(this.btn_SrvOff_Click);
            // 
            // btn_SrvOn
            // 
            this.btn_SrvOn.BackColor = System.Drawing.Color.LightGray;
            this.btn_SrvOn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_SrvOn.FlatAppearance.BorderSize = 2;
            this.btn_SrvOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_SrvOn.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_SrvOn.ForeColor = System.Drawing.Color.Black;
            this.btn_SrvOn.Location = new System.Drawing.Point(10, 140);
            this.btn_SrvOn.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_SrvOn.Name = "btn_SrvOn";
            this.btn_SrvOn.Size = new System.Drawing.Size(108, 60);
            this.btn_SrvOn.TabIndex = 326;
            this.btn_SrvOn.Text = "SERVO  ON";
            this.btn_SrvOn.UseVisualStyleBackColor = false;
            this.btn_SrvOn.Click += new System.EventHandler(this.btn_SrvOn_Click);
            // 
            // btn_Stop
            // 
            this.btn_Stop.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Stop.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Stop.FlatAppearance.BorderSize = 2;
            this.btn_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.btn_Stop.ForeColor = System.Drawing.Color.White;
            this.btn_Stop.Location = new System.Drawing.Point(398, 140);
            this.btn_Stop.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(108, 130);
            this.btn_Stop.TabIndex = 325;
            this.btn_Stop.Text = "STOP";
            this.btn_Stop.UseVisualStyleBackColor = false;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // lbl_Busy
            // 
            this.lbl_Busy.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Busy.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Busy.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Busy.Location = new System.Drawing.Point(10, 90);
            this.lbl_Busy.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Busy.Name = "lbl_Busy";
            this.lbl_Busy.Size = new System.Drawing.Size(108, 40);
            this.lbl_Busy.TabIndex = 312;
            this.lbl_Busy.Text = "BUSY";
            this.lbl_Busy.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Alarm
            // 
            this.lbl_Alarm.BackColor = System.Drawing.Color.Red;
            this.lbl_Alarm.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Alarm.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Alarm.Location = new System.Drawing.Point(128, 40);
            this.lbl_Alarm.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Alarm.Name = "lbl_Alarm";
            this.lbl_Alarm.Size = new System.Drawing.Size(108, 40);
            this.lbl_Alarm.TabIndex = 311;
            this.lbl_Alarm.Text = "ALARM";
            this.lbl_Alarm.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Servo
            // 
            this.lbl_Servo.BackColor = System.Drawing.Color.Lime;
            this.lbl_Servo.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Servo.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Servo.Location = new System.Drawing.Point(10, 40);
            this.lbl_Servo.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Servo.Name = "lbl_Servo";
            this.lbl_Servo.Size = new System.Drawing.Size(108, 40);
            this.lbl_Servo.TabIndex = 310;
            this.lbl_Servo.Text = "SERVO";
            this.lbl_Servo.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.DimGray;
            this.panel4.Controls.Add(this.label11);
            this.panel4.Controls.Add(this.lbl_Vel);
            this.panel4.Controls.Add(this.label22);
            this.panel4.Location = new System.Drawing.Point(1295, 186);
            this.panel4.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(263, 110);
            this.panel4.TabIndex = 316;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.LightGray;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(220, 40);
            this.label11.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(50, 50);
            this.label11.TabIndex = 313;
            this.label11.Text = "rpm";
            this.label11.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbl_Vel
            // 
            this.lbl_Vel.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Vel.Font = new System.Drawing.Font("Arial Black", 20F, System.Drawing.FontStyle.Bold);
            this.lbl_Vel.ForeColor = System.Drawing.Color.White;
            this.lbl_Vel.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Vel.Location = new System.Drawing.Point(10, 40);
            this.lbl_Vel.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.lbl_Vel.Name = "lbl_Vel";
            this.lbl_Vel.Size = new System.Drawing.Size(210, 50);
            this.lbl_Vel.TabIndex = 312;
            this.lbl_Vel.Text = "000.0000";
            this.lbl_Vel.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.DimGray;
            this.label22.Dock = System.Windows.Forms.DockStyle.Top;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label22.ForeColor = System.Drawing.Color.LightGray;
            this.label22.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label22.Location = new System.Drawing.Point(0, 0);
            this.label22.Name = "label22";
            this.label22.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label22.Size = new System.Drawing.Size(263, 30);
            this.label22.TabIndex = 309;
            this.label22.Text = "Velocity";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel6
            // 
            this.panel6.BackColor = System.Drawing.Color.DimGray;
            this.panel6.Controls.Add(this.label21);
            this.panel6.Controls.Add(this.lbl_Load);
            this.panel6.Controls.Add(this.label24);
            this.panel6.Location = new System.Drawing.Point(1295, 306);
            this.panel6.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel6.Name = "panel6";
            this.panel6.Size = new System.Drawing.Size(263, 110);
            this.panel6.TabIndex = 318;
            // 
            // label21
            // 
            this.label21.BackColor = System.Drawing.Color.Transparent;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label21.ForeColor = System.Drawing.Color.LightGray;
            this.label21.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label21.Location = new System.Drawing.Point(220, 40);
            this.label21.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(50, 50);
            this.label21.TabIndex = 313;
            this.label21.Text = "%";
            this.label21.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbl_Load
            // 
            this.lbl_Load.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Load.Font = new System.Drawing.Font("Arial Black", 20F, System.Drawing.FontStyle.Bold);
            this.lbl_Load.ForeColor = System.Drawing.Color.White;
            this.lbl_Load.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Load.Location = new System.Drawing.Point(10, 40);
            this.lbl_Load.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.lbl_Load.Name = "lbl_Load";
            this.lbl_Load.Size = new System.Drawing.Size(210, 50);
            this.lbl_Load.TabIndex = 312;
            this.lbl_Load.Text = "000.0000";
            this.lbl_Load.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label24
            // 
            this.label24.BackColor = System.Drawing.Color.DimGray;
            this.label24.Dock = System.Windows.Forms.DockStyle.Top;
            this.label24.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label24.ForeColor = System.Drawing.Color.LightGray;
            this.label24.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label24.Location = new System.Drawing.Point(0, 0);
            this.label24.Name = "label24";
            this.label24.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label24.Size = new System.Drawing.Size(263, 30);
            this.label24.TabIndex = 309;
            this.label24.Text = "Load";
            this.label24.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnl_Run
            // 
            this.pnl_Run.BackColor = System.Drawing.Color.White;
            this.pnl_Run.Controls.Add(this.txt_Pos);
            this.pnl_Run.Controls.Add(this.label5);
            this.pnl_Run.Controls.Add(this.btn_Run);
            this.pnl_Run.Controls.Add(this.label7);
            this.pnl_Run.Controls.Add(this.label30);
            this.pnl_Run.Location = new System.Drawing.Point(765, 306);
            this.pnl_Run.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.pnl_Run.Name = "pnl_Run";
            this.pnl_Run.Size = new System.Drawing.Size(520, 230);
            this.pnl_Run.TabIndex = 318;
            // 
            // txt_Pos
            // 
            this.txt_Pos.ExMax = 3000D;
            this.txt_Pos.ExMin = 0D;
            this.txt_Pos.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Pos.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Pos.ExWaterMark = "0";
            this.txt_Pos.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_Pos.ForeColor = System.Drawing.Color.Black;
            this.txt_Pos.IsPadEditing = false;
            this.txt_Pos.IsWaterMarkSuppressed = false;
            this.txt_Pos.Location = new System.Drawing.Point(215, 40);
            this.txt_Pos.Name = "txt_Pos";
            this.txt_Pos.Size = new System.Drawing.Size(150, 30);
            this.txt_Pos.TabIndex = 345;
            this.txt_Pos.Text = "0";
            this.txt_Pos.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(365, 40);
            this.label5.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(50, 30);
            this.label5.TabIndex = 346;
            this.label5.Text = "rpm";
            this.label5.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // btn_Run
            // 
            this.btn_Run.BackColor = System.Drawing.Color.LightGray;
            this.btn_Run.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Run.FlatAppearance.BorderSize = 2;
            this.btn_Run.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Run.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Run.ForeColor = System.Drawing.Color.Black;
            this.btn_Run.Location = new System.Drawing.Point(10, 127);
            this.btn_Run.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Run.Name = "btn_Run";
            this.btn_Run.Size = new System.Drawing.Size(210, 90);
            this.btn_Run.TabIndex = 316;
            this.btn_Run.Text = "RUN";
            this.btn_Run.UseVisualStyleBackColor = false;
            this.btn_Run.Click += new System.EventHandler(this.btn_Run_Click);
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(10, 40);
            this.label7.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label7.Size = new System.Drawing.Size(200, 30);
            this.label7.TabIndex = 344;
            this.label7.Text = "Speed";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label30
            // 
            this.label30.BackColor = System.Drawing.Color.DimGray;
            this.label30.Dock = System.Windows.Forms.DockStyle.Top;
            this.label30.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label30.ForeColor = System.Drawing.Color.White;
            this.label30.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label30.Location = new System.Drawing.Point(0, 0);
            this.label30.Name = "label30";
            this.label30.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label30.Size = new System.Drawing.Size(520, 30);
            this.label30.TabIndex = 309;
            this.label30.Text = "MANUAL RUN";
            this.label30.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.DimGray;
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.lbl_Cur);
            this.panel3.Controls.Add(this.label3);
            this.panel3.Location = new System.Drawing.Point(1295, 426);
            this.panel3.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(263, 110);
            this.panel3.TabIndex = 319;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.LightGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(220, 40);
            this.label1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 50);
            this.label1.TabIndex = 313;
            this.label1.Text = "A";
            this.label1.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // lbl_Cur
            // 
            this.lbl_Cur.BackColor = System.Drawing.Color.Transparent;
            this.lbl_Cur.Font = new System.Drawing.Font("Arial Black", 20F, System.Drawing.FontStyle.Bold);
            this.lbl_Cur.ForeColor = System.Drawing.Color.White;
            this.lbl_Cur.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Cur.Location = new System.Drawing.Point(10, 40);
            this.lbl_Cur.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.lbl_Cur.Name = "lbl_Cur";
            this.lbl_Cur.Size = new System.Drawing.Size(210, 50);
            this.lbl_Cur.TabIndex = 312;
            this.lbl_Cur.Text = "000.0000";
            this.lbl_Cur.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Dock = System.Windows.Forms.DockStyle.Top;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.LightGray;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(263, 30);
            this.label3.TabIndex = 309;
            this.label3.Text = "Current";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel8.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel8.Controls.Add(this.lbx_Spindle);
            this.panel8.Controls.Add(this.label2);
            this.panel8.Location = new System.Drawing.Point(10, 10);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(300, 890);
            this.panel8.TabIndex = 329;
            // 
            // lbx_Spindle
            // 
            this.lbx_Spindle.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.lbx_Spindle.Dock = System.Windows.Forms.DockStyle.Left;
            this.lbx_Spindle.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.lbx_Spindle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbx_Spindle.FormattingEnabled = true;
            this.lbx_Spindle.IntegralHeight = false;
            this.lbx_Spindle.ItemHeight = 50;
            this.lbx_Spindle.Items.AddRange(new object[] {
            "A",
            "B",
            "C"});
            this.lbx_Spindle.Location = new System.Drawing.Point(0, 30);
            this.lbx_Spindle.Name = "lbx_Spindle";
            this.lbx_Spindle.Size = new System.Drawing.Size(300, 858);
            this.lbx_Spindle.TabIndex = 337;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(298, 30);
            this.label2.TabIndex = 336;
            this.label2.Text = "SPINDLE";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel12
            // 
            this.panel12.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel12.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel12.Controls.Add(this.txt_MinVel);
            this.panel12.Controls.Add(this.label8);
            this.panel12.Controls.Add(this.label9);
            this.panel12.Controls.Add(this.txt_MaxVel);
            this.panel12.Controls.Add(this.label47);
            this.panel12.Controls.Add(this.label52);
            this.panel12.Controls.Add(this.btn_Save);
            this.panel12.Controls.Add(this.label44);
            this.panel12.Location = new System.Drawing.Point(320, 10);
            this.panel12.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel12.Name = "panel12";
            this.panel12.Size = new System.Drawing.Size(435, 190);
            this.panel12.TabIndex = 330;
            // 
            // txt_MinVel
            // 
            this.txt_MinVel.ExMax = 20D;
            this.txt_MinVel.ExMin = 0D;
            this.txt_MinVel.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_MinVel.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_MinVel.ExWaterMark = "0";
            this.txt_MinVel.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_MinVel.ForeColor = System.Drawing.Color.Black;
            this.txt_MinVel.IsPadEditing = false;
            this.txt_MinVel.IsWaterMarkSuppressed = false;
            this.txt_MinVel.Location = new System.Drawing.Point(215, 89);
            this.txt_MinVel.Name = "txt_MinVel";
            this.txt_MinVel.Size = new System.Drawing.Size(150, 30);
            this.txt_MinVel.TabIndex = 345;
            this.txt_MinVel.Tag = "RPM_MIN";
            this.txt_MinVel.Text = "0";
            this.txt_MinVel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(365, 89);
            this.label8.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(50, 30);
            this.label8.TabIndex = 346;
            this.label8.Text = "rpm";
            this.label8.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(125, 89);
            this.label9.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label9.Size = new System.Drawing.Size(85, 30);
            this.label9.TabIndex = 344;
            this.label9.Text = "Min";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txt_MaxVel
            // 
            this.txt_MaxVel.ExMax = 3000D;
            this.txt_MaxVel.ExMin = 0D;
            this.txt_MaxVel.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_MaxVel.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_MaxVel.ExWaterMark = "0";
            this.txt_MaxVel.Font = new System.Drawing.Font("Arial", 15F);
            this.txt_MaxVel.ForeColor = System.Drawing.Color.Black;
            this.txt_MaxVel.IsPadEditing = false;
            this.txt_MaxVel.IsWaterMarkSuppressed = false;
            this.txt_MaxVel.Location = new System.Drawing.Point(215, 49);
            this.txt_MaxVel.Name = "txt_MaxVel";
            this.txt_MaxVel.Size = new System.Drawing.Size(150, 30);
            this.txt_MaxVel.TabIndex = 341;
            this.txt_MaxVel.Tag = "RPM_MAX";
            this.txt_MaxVel.Text = "0";
            this.txt_MaxVel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label47
            // 
            this.label47.BackColor = System.Drawing.Color.Transparent;
            this.label47.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label47.ForeColor = System.Drawing.Color.DimGray;
            this.label47.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label47.Location = new System.Drawing.Point(365, 49);
            this.label47.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label47.Name = "label47";
            this.label47.Size = new System.Drawing.Size(50, 30);
            this.label47.TabIndex = 342;
            this.label47.Text = "rpm";
            this.label47.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label52
            // 
            this.label52.BackColor = System.Drawing.Color.Transparent;
            this.label52.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label52.ForeColor = System.Drawing.Color.Black;
            this.label52.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label52.Location = new System.Drawing.Point(125, 49);
            this.label52.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label52.Name = "label52";
            this.label52.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label52.Size = new System.Drawing.Size(85, 30);
            this.label52.TabIndex = 340;
            this.label52.Text = "Max";
            this.label52.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.LightGray;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Save.FlatAppearance.BorderSize = 2;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.Black;
            this.btn_Save.Location = new System.Drawing.Point(10, 705);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(200, 90);
            this.btn_Save.TabIndex = 335;
            this.btn_Save.Text = "APPLY && SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            // 
            // label44
            // 
            this.label44.BackColor = System.Drawing.Color.DimGray;
            this.label44.Dock = System.Windows.Forms.DockStyle.Top;
            this.label44.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label44.ForeColor = System.Drawing.Color.White;
            this.label44.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label44.Location = new System.Drawing.Point(0, 0);
            this.label44.Name = "label44";
            this.label44.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label44.Size = new System.Drawing.Size(433, 30);
            this.label44.TabIndex = 309;
            this.label44.Text = "PARAMETERS";
            this.label44.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(198)))), ((int)(((byte)(40)))), ((int)(((byte)(40)))));
            this.panel1.Controls.Add(this.lbl_ErrorCode);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Location = new System.Drawing.Point(1295, 10);
            this.panel1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(263, 110);
            this.panel1.TabIndex = 336;
            // 
            // lbl_ErrorCode
            // 
            this.lbl_ErrorCode.BackColor = System.Drawing.Color.Transparent;
            this.lbl_ErrorCode.Font = new System.Drawing.Font("Arial Black", 20F, System.Drawing.FontStyle.Bold);
            this.lbl_ErrorCode.ForeColor = System.Drawing.Color.White;
            this.lbl_ErrorCode.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_ErrorCode.Location = new System.Drawing.Point(10, 40);
            this.lbl_ErrorCode.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.lbl_ErrorCode.Name = "lbl_ErrorCode";
            this.lbl_ErrorCode.Size = new System.Drawing.Size(210, 50);
            this.lbl_ErrorCode.TabIndex = 312;
            this.lbl_ErrorCode.Text = "000.0000";
            this.lbl_ErrorCode.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(102)))), ((int)(((byte)(102)))));
            this.label6.Dock = System.Windows.Forms.DockStyle.Top;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label6.Size = new System.Drawing.Size(263, 30);
            this.label6.TabIndex = 309;
            this.label6.Text = "ERROR CODE";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwSystem_Spindle
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel12);
            this.Controls.Add(this.panel8);
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pnl_Run);
            this.Controls.Add(this.panel6);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.pnl_Stat);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSystem_Spindle";
            this.Size = new System.Drawing.Size(1570, 920);
            this.pnl_Stat.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel6.ResumeLayout(false);
            this.pnl_Run.ResumeLayout(false);
            this.pnl_Run.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel8.ResumeLayout(false);
            this.panel12.ResumeLayout(false);
            this.panel12.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Panel pnl_Stat;
        private System.Windows.Forms.Label lbl_Busy;
        private System.Windows.Forms.Label lbl_Alarm;
        private System.Windows.Forms.Label lbl_Servo;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.Label lbl_Vel;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label lbl_Load;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Panel pnl_Run;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Button btn_Run;
        private System.Windows.Forms.Button btn_Clear;
        private System.Windows.Forms.Button btn_SrvOff;
        private System.Windows.Forms.Button btn_SrvOn;
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lbl_Cur;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.ListBox lbx_Spindle;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel12;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Label label44;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lbl_ErrorCode;
        private System.Windows.Forms.Label label6;
        private SwComponent.ExTextBox txt_MaxVel;
        private System.Windows.Forms.Label label47;
        private System.Windows.Forms.Label label52;
        private SwComponent.ExTextBox txt_Pos;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label7;
        private SwComponent.ExTextBox txt_MinVel;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label lbl_Cool;
    }
}

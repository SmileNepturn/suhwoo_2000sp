
namespace SW25.MessageUI
{
    partial class VwMsgWarm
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
            this.btn_Warm = new System.Windows.Forms.Button();
            this.lbl_Rem = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.lbl_Elp = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.btn_Save = new System.Windows.Forms.Button();
            this.btn_Ok = new System.Windows.Forms.Button();
            this.pnl_Standby = new System.Windows.Forms.Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.txt_Vel = new SwComponent.ExTextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.txt_Time = new SwComponent.ExTextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.label11 = new System.Windows.Forms.Label();
            this.txt_Inter = new SwComponent.ExTextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.lbl_Text = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.pnl_Standby.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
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
            this.lbl_Title.Text = "WARM UP";
            this.lbl_Title.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.LightGray;
            this.panel1.Controls.Add(this.lbl_Text);
            this.panel1.Controls.Add(this.panel4);
            this.panel1.Controls.Add(this.panel3);
            this.panel1.Controls.Add(this.panel2);
            this.panel1.Controls.Add(this.pnl_Standby);
            this.panel1.Location = new System.Drawing.Point(10, 80);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(780, 570);
            this.panel1.TabIndex = 314;
            // 
            // btn_Warm
            // 
            this.btn_Warm.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btn_Warm.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Warm.FlatAppearance.BorderSize = 0;
            this.btn_Warm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Warm.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Warm.ForeColor = System.Drawing.Color.White;
            this.btn_Warm.Location = new System.Drawing.Point(550, 30);
            this.btn_Warm.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Warm.Name = "btn_Warm";
            this.btn_Warm.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Warm.Size = new System.Drawing.Size(190, 120);
            this.btn_Warm.TabIndex = 361;
            this.btn_Warm.Text = "WARM UP";
            this.btn_Warm.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Warm.UseVisualStyleBackColor = false;
            this.btn_Warm.Click += new System.EventHandler(this.btn_Warm_Click);
            // 
            // lbl_Rem
            // 
            this.lbl_Rem.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Rem.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Rem.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Rem.ForeColor = System.Drawing.Color.Black;
            this.lbl_Rem.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Rem.Location = new System.Drawing.Point(20, 120);
            this.lbl_Rem.Name = "lbl_Rem";
            this.lbl_Rem.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Rem.Size = new System.Drawing.Size(120, 30);
            this.lbl_Rem.TabIndex = 358;
            this.lbl_Rem.Text = "00/00";
            this.lbl_Rem.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Rem.Visible = false;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(10, 90);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label6.Size = new System.Drawing.Size(190, 30);
            this.label6.TabIndex = 357;
            this.label6.Text = "Remaining Time [min]";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label6.Visible = false;
            // 
            // lbl_Elp
            // 
            this.lbl_Elp.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Elp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_Elp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Elp.ForeColor = System.Drawing.Color.Black;
            this.lbl_Elp.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Elp.Location = new System.Drawing.Point(20, 50);
            this.lbl_Elp.Name = "lbl_Elp";
            this.lbl_Elp.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.lbl_Elp.Size = new System.Drawing.Size(120, 30);
            this.lbl_Elp.TabIndex = 356;
            this.lbl_Elp.Text = "00/00";
            this.lbl_Elp.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Elp.Visible = false;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(10, 20);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(190, 30);
            this.label3.TabIndex = 355;
            this.label3.Text = "Elapsed Time [min]";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.label3.Visible = false;
            // 
            // btn_Save
            // 
            this.btn_Save.BackColor = System.Drawing.Color.SteelBlue;
            this.btn_Save.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Save.FlatAppearance.BorderSize = 2;
            this.btn_Save.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Save.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Save.ForeColor = System.Drawing.Color.White;
            this.btn_Save.Location = new System.Drawing.Point(10, 670);
            this.btn_Save.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Save.Name = "btn_Save";
            this.btn_Save.Size = new System.Drawing.Size(150, 90);
            this.btn_Save.TabIndex = 352;
            this.btn_Save.Text = "SAVE";
            this.btn_Save.UseVisualStyleBackColor = false;
            this.btn_Save.Click += new System.EventHandler(this.btn_Save_Click);
            // 
            // btn_Ok
            // 
            this.btn_Ok.BackColor = System.Drawing.Color.DimGray;
            this.btn_Ok.FlatAppearance.BorderColor = System.Drawing.Color.White;
            this.btn_Ok.FlatAppearance.BorderSize = 2;
            this.btn_Ok.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Ok.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Ok.ForeColor = System.Drawing.Color.White;
            this.btn_Ok.Location = new System.Drawing.Point(640, 670);
            this.btn_Ok.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Ok.Name = "btn_Ok";
            this.btn_Ok.Size = new System.Drawing.Size(150, 90);
            this.btn_Ok.TabIndex = 313;
            this.btn_Ok.Text = "CLOSE";
            this.btn_Ok.UseVisualStyleBackColor = false;
            this.btn_Ok.Click += new System.EventHandler(this.btn_Close_Click);
            // 
            // pnl_Standby
            // 
            this.pnl_Standby.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Standby.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_Standby.Controls.Add(this.label8);
            this.pnl_Standby.Controls.Add(this.txt_Vel);
            this.pnl_Standby.Controls.Add(this.label4);
            this.pnl_Standby.Controls.Add(this.label5);
            this.pnl_Standby.Location = new System.Drawing.Point(10, 10);
            this.pnl_Standby.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.pnl_Standby.Name = "pnl_Standby";
            this.pnl_Standby.Size = new System.Drawing.Size(760, 100);
            this.pnl_Standby.TabIndex = 365;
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
            this.label8.Text = "rpm";
            this.label8.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_Vel
            // 
            this.txt_Vel.ExMax = 1000D;
            this.txt_Vel.ExMin = 100D;
            this.txt_Vel.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Vel.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Vel.ExWaterMark = "0";
            this.txt_Vel.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_Vel.ForeColor = System.Drawing.Color.Black;
            this.txt_Vel.IsWaterMarkSuppressed = false;
            this.txt_Vel.Location = new System.Drawing.Point(550, 50);
            this.txt_Vel.Name = "txt_Vel";
            this.txt_Vel.Size = new System.Drawing.Size(150, 40);
            this.txt_Vel.TabIndex = 313;
            this.txt_Vel.Text = "0";
            this.txt_Vel.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(10, 40);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(535, 50);
            this.label4.TabIndex = 312;
            this.label4.Text = "Spindle speed during warm-up operation.\r\nMin:100rpm  Max:1000rpm";
            this.label4.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(10, 10);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(450, 30);
            this.label5.TabIndex = 310;
            this.label5.Text = "Spindle Speed";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.txt_Time);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Location = new System.Drawing.Point(10, 120);
            this.panel2.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(760, 100);
            this.panel2.TabIndex = 366;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.DimGray;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(700, 60);
            this.label7.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(50, 30);
            this.label7.TabIndex = 353;
            this.label7.Text = "min";
            this.label7.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_Time
            // 
            this.txt_Time.ExMax = 1000D;
            this.txt_Time.ExMin = 100D;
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
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(10, 40);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label9.Size = new System.Drawing.Size(535, 50);
            this.label9.TabIndex = 312;
            this.label9.Text = "Warm-up operation time.\r\nMin:20min  Max:60min";
            this.label9.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(10, 10);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label10.Size = new System.Drawing.Size(450, 30);
            this.label10.TabIndex = 310;
            this.label10.Text = "Warm-up Time";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.label11);
            this.panel3.Controls.Add(this.txt_Inter);
            this.panel3.Controls.Add(this.label12);
            this.panel3.Controls.Add(this.label13);
            this.panel3.Location = new System.Drawing.Point(10, 230);
            this.panel3.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(760, 100);
            this.panel3.TabIndex = 367;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(700, 60);
            this.label11.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(50, 30);
            this.label11.TabIndex = 353;
            this.label11.Text = "min";
            this.label11.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_Inter
            // 
            this.txt_Inter.ExMax = 1000D;
            this.txt_Inter.ExMin = 100D;
            this.txt_Inter.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Inter.ExType = SwComponent.ExTextBoxType.INT;
            this.txt_Inter.ExWaterMark = "0";
            this.txt_Inter.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_Inter.ForeColor = System.Drawing.Color.Black;
            this.txt_Inter.IsWaterMarkSuppressed = false;
            this.txt_Inter.Location = new System.Drawing.Point(550, 50);
            this.txt_Inter.Name = "txt_Inter";
            this.txt_Inter.Size = new System.Drawing.Size(150, 40);
            this.txt_Inter.TabIndex = 313;
            this.txt_Inter.Text = "0";
            this.txt_Inter.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.DimGray;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(10, 40);
            this.label12.Name = "label12";
            this.label12.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label12.Size = new System.Drawing.Size(535, 52);
            this.label12.TabIndex = 312;
            this.label12.Text = "Warm-up is required after a specified time has passed since entering the Idle sta" +
    "te.\r\nMin:20min  Max:60min";
            this.label12.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.Black;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(10, 10);
            this.label13.Name = "label13";
            this.label13.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label13.Size = new System.Drawing.Size(450, 30);
            this.label13.TabIndex = 310;
            this.label13.Text = "Warm-up Interval";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.btn_Stop);
            this.panel4.Controls.Add(this.btn_Warm);
            this.panel4.Controls.Add(this.lbl_Elp);
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.lbl_Rem);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Location = new System.Drawing.Point(10, 340);
            this.panel4.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(760, 170);
            this.panel4.TabIndex = 368;
            // 
            // btn_Stop
            // 
            this.btn_Stop.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Stop.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Stop.FlatAppearance.BorderSize = 0;
            this.btn_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Stop.ForeColor = System.Drawing.Color.White;
            this.btn_Stop.Location = new System.Drawing.Point(340, 30);
            this.btn_Stop.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Stop.Size = new System.Drawing.Size(190, 120);
            this.btn_Stop.TabIndex = 362;
            this.btn_Stop.Text = "STOP";
            this.btn_Stop.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Stop.UseVisualStyleBackColor = false;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // lbl_Text
            // 
            this.lbl_Text.BackColor = System.Drawing.Color.Lime;
            this.lbl_Text.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lbl_Text.ForeColor = System.Drawing.Color.Black;
            this.lbl_Text.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Text.Location = new System.Drawing.Point(10, 525);
            this.lbl_Text.Name = "lbl_Text";
            this.lbl_Text.Size = new System.Drawing.Size(760, 30);
            this.lbl_Text.TabIndex = 369;
            this.lbl_Text.Text = "New Passward";
            this.lbl_Text.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lbl_Text.Visible = false;
            // 
            // VwMsgWarm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btn_Ok);
            this.Controls.Add(this.lbl_Title);
            this.Controls.Add(this.btn_Save);
            this.Font = new System.Drawing.Font("Arial", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Name = "VwMsgWarm";
            this.Size = new System.Drawing.Size(800, 770);
            this.panel1.ResumeLayout(false);
            this.pnl_Standby.ResumeLayout(false);
            this.pnl_Standby.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label lbl_Title;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btn_Ok;
        private System.Windows.Forms.Button btn_Save;
        private System.Windows.Forms.Label lbl_Rem;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label lbl_Elp;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Button btn_Warm;
        private System.Windows.Forms.Panel pnl_Standby;
        private System.Windows.Forms.Label label8;
        private SwComponent.ExTextBox txt_Vel;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label7;
        private SwComponent.ExTextBox txt_Time;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label11;
        private SwComponent.ExTextBox txt_Inter;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Label lbl_Text;
    }
}

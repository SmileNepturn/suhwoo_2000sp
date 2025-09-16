
namespace SW25.PosUI
{
    partial class VwPosList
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.pnl_In = new System.Windows.Forms.FlowLayoutPanel();
            this.label38 = new System.Windows.Forms.Label();
            this.pnl_Base = new System.Windows.Forms.Panel();
            this.pnl_Pos = new System.Windows.Forms.FlowLayoutPanel();
            this.label39 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.btn_MeaMeca = new System.Windows.Forms.Button();
            this.lbl_Stat4 = new System.Windows.Forms.Label();
            this.lbl_Stat3 = new System.Windows.Forms.Label();
            this.lbl_Stat2 = new System.Windows.Forms.Label();
            this.lbl_Stat1 = new System.Windows.Forms.Label();
            this.lbl_Stat0 = new System.Windows.Forms.Label();
            this.lbl_Pos4 = new System.Windows.Forms.Label();
            this.lbl_Pos3 = new System.Windows.Forms.Label();
            this.lbl_Pos2 = new System.Windows.Forms.Label();
            this.lbl_Pos1 = new System.Windows.Forms.Label();
            this.lbl_Pos0 = new System.Windows.Forms.Label();
            this.txt_Abs = new SwComponent.ExTextBox();
            this.txt_Cus = new SwComponent.ExTextBox();
            this.rdb_5um = new System.Windows.Forms.RadioButton();
            this.rdb_50um = new System.Windows.Forms.RadioButton();
            this.rdb_500um = new System.Windows.Forms.RadioButton();
            this.btn_JogN = new System.Windows.Forms.Button();
            this.rdb_Abs = new System.Windows.Forms.RadioButton();
            this.btn_JogP = new System.Windows.Forms.Button();
            this.rdb_Cus = new System.Windows.Forms.RadioButton();
            this.rdb_1um = new System.Windows.Forms.RadioButton();
            this.rdb_10um = new System.Windows.Forms.RadioButton();
            this.rdb_100um = new System.Windows.Forms.RadioButton();
            this.rdb_Jog = new System.Windows.Forms.RadioButton();
            this.label19 = new System.Windows.Forms.Label();
            this.cmb_Axis = new System.Windows.Forms.ComboBox();
            this.lbl_AxisName4 = new System.Windows.Forms.Label();
            this.lbl_AxisName3 = new System.Windows.Forms.Label();
            this.lbl_AxisName2 = new System.Windows.Forms.Label();
            this.lbl_AxisName1 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lbl_AxisName0 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_Out = new System.Windows.Forms.FlowLayoutPanel();
            this.label1 = new System.Windows.Forms.Label();
            this.lbl_Stat5 = new System.Windows.Forms.Label();
            this.lbl_Pos5 = new System.Windows.Forms.Label();
            this.lbl_AxisName5 = new System.Windows.Forms.Label();
			
            this.panel3.SuspendLayout();
            this.pnl_Base.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.pnl_In);
            this.panel3.Controls.Add(this.label38);
            this.panel3.Location = new System.Drawing.Point(0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(200, 880);
            this.panel3.TabIndex = 357;
            // 
            // pnl_In
            // 
            this.pnl_In.AutoScroll = true;
            this.pnl_In.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_In.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_In.Location = new System.Drawing.Point(0, 30);
            this.pnl_In.Name = "pnl_In";
            this.pnl_In.Size = new System.Drawing.Size(200, 850);
            this.pnl_In.TabIndex = 312;
            // 
            // label38
            // 
            this.label38.BackColor = System.Drawing.Color.DimGray;
            this.label38.Dock = System.Windows.Forms.DockStyle.Top;
            this.label38.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label38.ForeColor = System.Drawing.Color.White;
            this.label38.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label38.Location = new System.Drawing.Point(0, 0);
            this.label38.Name = "label38";
            this.label38.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label38.Size = new System.Drawing.Size(200, 30);
            this.label38.TabIndex = 311;
            this.label38.Text = "INPUT";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Base.Controls.Add(this.pnl_Pos);
            this.pnl_Base.Controls.Add(this.label39);
            this.pnl_Base.Location = new System.Drawing.Point(815, 0);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(705, 880);
            this.pnl_Base.TabIndex = 362;
            // 
            // pnl_Pos
            // 
            this.pnl_Pos.AutoScroll = true;
            this.pnl_Pos.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Pos.Location = new System.Drawing.Point(0, 30);
            this.pnl_Pos.Name = "pnl_Pos";
            this.pnl_Pos.Size = new System.Drawing.Size(705, 850);
            this.pnl_Pos.TabIndex = 360;
            // 
            // label39
            // 
            this.label39.BackColor = System.Drawing.Color.DimGray;
            this.label39.Dock = System.Windows.Forms.DockStyle.Top;
            this.label39.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label39.ForeColor = System.Drawing.Color.White;
            this.label39.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label39.Location = new System.Drawing.Point(0, 0);
            this.label39.Name = "label39";
            this.label39.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label39.Size = new System.Drawing.Size(705, 30);
            this.label39.TabIndex = 311;
            this.label39.Text = "POSITION";
            this.label39.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this.lbl_Stat5);
            this.panel2.Controls.Add(this.lbl_Pos5);
            this.panel2.Controls.Add(this.lbl_AxisName5);
            this.panel2.Controls.Add(this.btn_Stop);
            this.panel2.Controls.Add(this.btn_MeaMeca);
            this.panel2.Controls.Add(this.lbl_Stat4);
            this.panel2.Controls.Add(this.lbl_Stat3);
            this.panel2.Controls.Add(this.lbl_Stat2);
            this.panel2.Controls.Add(this.lbl_Stat1);
            this.panel2.Controls.Add(this.lbl_Stat0);
            this.panel2.Controls.Add(this.lbl_Pos4);
            this.panel2.Controls.Add(this.lbl_Pos3);
            this.panel2.Controls.Add(this.lbl_Pos2);
            this.panel2.Controls.Add(this.lbl_Pos1);
            this.panel2.Controls.Add(this.lbl_Pos0);
            this.panel2.Controls.Add(this.txt_Abs);
            this.panel2.Controls.Add(this.txt_Cus);
            this.panel2.Controls.Add(this.rdb_5um);
            this.panel2.Controls.Add(this.rdb_50um);
            this.panel2.Controls.Add(this.rdb_500um);
            this.panel2.Controls.Add(this.btn_JogN);
            this.panel2.Controls.Add(this.rdb_Abs);
            this.panel2.Controls.Add(this.btn_JogP);
            this.panel2.Controls.Add(this.rdb_Cus);
            this.panel2.Controls.Add(this.rdb_1um);
            this.panel2.Controls.Add(this.rdb_10um);
            this.panel2.Controls.Add(this.rdb_100um);
            this.panel2.Controls.Add(this.rdb_Jog);
            this.panel2.Controls.Add(this.label19);
            this.panel2.Controls.Add(this.cmb_Axis);
            this.panel2.Controls.Add(this.lbl_AxisName4);
            this.panel2.Controls.Add(this.lbl_AxisName3);
            this.panel2.Controls.Add(this.lbl_AxisName2);
            this.panel2.Controls.Add(this.lbl_AxisName1);
            this.panel2.Controls.Add(this.label6);
            this.panel2.Controls.Add(this.label5);
            this.panel2.Controls.Add(this.lbl_AxisName0);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(420, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(384, 880);
            this.panel2.TabIndex = 361;
            // 
            // btn_Stop
            // 
            this.btn_Stop.BackColor = System.Drawing.Color.Firebrick;
            this.btn_Stop.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Stop.FlatAppearance.BorderSize = 2;
            this.btn_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Stop.ForeColor = System.Drawing.Color.White;
            this.btn_Stop.Location = new System.Drawing.Point(8, 746);
            this.btn_Stop.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(120, 120);
            this.btn_Stop.TabIndex = 404;
            this.btn_Stop.Tag = "1";
            this.btn_Stop.Text = "MOTION\r\nSTOP";
            this.btn_Stop.UseVisualStyleBackColor = false;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click_1);
            // 
            // btn_MeaMeca
            // 
            this.btn_MeaMeca.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btn_MeaMeca.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_MeaMeca.FlatAppearance.BorderSize = 0;
            this.btn_MeaMeca.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_MeaMeca.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_MeaMeca.ForeColor = System.Drawing.Color.White;
            this.btn_MeaMeca.Location = new System.Drawing.Point(183, 746);
            this.btn_MeaMeca.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_MeaMeca.Name = "btn_MeaMeca";
            this.btn_MeaMeca.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_MeaMeca.Size = new System.Drawing.Size(190, 120);
            this.btn_MeaMeca.TabIndex = 403;
            this.btn_MeaMeca.Text = "MEASURE MECA";
            this.btn_MeaMeca.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_MeaMeca.UseVisualStyleBackColor = false;
            this.btn_MeaMeca.Visible = false;
            this.btn_MeaMeca.Click += new System.EventHandler(this.btn_MeaMeca_Click);
            // 
            // lbl_Stat4
            // 
            this.lbl_Stat4.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Stat4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Stat4.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stat4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Stat4.Location = new System.Drawing.Point(280, 200);
            this.lbl_Stat4.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Stat4.Name = "lbl_Stat4";
            this.lbl_Stat4.Size = new System.Drawing.Size(90, 30);
            this.lbl_Stat4.TabIndex = 390;
            this.lbl_Stat4.Text = "000.0000";
            this.lbl_Stat4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Stat3
            // 
            this.lbl_Stat3.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Stat3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Stat3.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stat3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Stat3.Location = new System.Drawing.Point(280, 168);
            this.lbl_Stat3.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Stat3.Name = "lbl_Stat3";
            this.lbl_Stat3.Size = new System.Drawing.Size(90, 30);
            this.lbl_Stat3.TabIndex = 389;
            this.lbl_Stat3.Text = "000.0000";
            this.lbl_Stat3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Stat2
            // 
            this.lbl_Stat2.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Stat2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Stat2.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stat2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Stat2.Location = new System.Drawing.Point(280, 136);
            this.lbl_Stat2.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Stat2.Name = "lbl_Stat2";
            this.lbl_Stat2.Size = new System.Drawing.Size(90, 30);
            this.lbl_Stat2.TabIndex = 388;
            this.lbl_Stat2.Text = "000.0000";
            this.lbl_Stat2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Stat1
            // 
            this.lbl_Stat1.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Stat1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Stat1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stat1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Stat1.Location = new System.Drawing.Point(280, 104);
            this.lbl_Stat1.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Stat1.Name = "lbl_Stat1";
            this.lbl_Stat1.Size = new System.Drawing.Size(90, 30);
            this.lbl_Stat1.TabIndex = 387;
            this.lbl_Stat1.Text = "000.0000";
            this.lbl_Stat1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Stat0
            // 
            this.lbl_Stat0.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Stat0.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Stat0.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stat0.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Stat0.Location = new System.Drawing.Point(280, 72);
            this.lbl_Stat0.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Stat0.Name = "lbl_Stat0";
            this.lbl_Stat0.Size = new System.Drawing.Size(90, 30);
            this.lbl_Stat0.TabIndex = 386;
            this.lbl_Stat0.Text = "000.0000";
            this.lbl_Stat0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Pos4
            // 
            this.lbl_Pos4.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Pos4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Pos4.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Pos4.Location = new System.Drawing.Point(158, 200);
            this.lbl_Pos4.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Pos4.Name = "lbl_Pos4";
            this.lbl_Pos4.Size = new System.Drawing.Size(120, 30);
            this.lbl_Pos4.TabIndex = 385;
            this.lbl_Pos4.Text = "000.0000";
            this.lbl_Pos4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Pos3
            // 
            this.lbl_Pos3.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Pos3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Pos3.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Pos3.Location = new System.Drawing.Point(158, 168);
            this.lbl_Pos3.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Pos3.Name = "lbl_Pos3";
            this.lbl_Pos3.Size = new System.Drawing.Size(120, 30);
            this.lbl_Pos3.TabIndex = 384;
            this.lbl_Pos3.Text = "000.0000";
            this.lbl_Pos3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Pos2
            // 
            this.lbl_Pos2.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Pos2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Pos2.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Pos2.Location = new System.Drawing.Point(158, 136);
            this.lbl_Pos2.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Pos2.Name = "lbl_Pos2";
            this.lbl_Pos2.Size = new System.Drawing.Size(120, 30);
            this.lbl_Pos2.TabIndex = 383;
            this.lbl_Pos2.Text = "000.0000";
            this.lbl_Pos2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Pos1
            // 
            this.lbl_Pos1.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Pos1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Pos1.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Pos1.Location = new System.Drawing.Point(158, 104);
            this.lbl_Pos1.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Pos1.Name = "lbl_Pos1";
            this.lbl_Pos1.Size = new System.Drawing.Size(120, 30);
            this.lbl_Pos1.TabIndex = 382;
            this.lbl_Pos1.Text = "000.0000";
            this.lbl_Pos1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Pos0
            // 
            this.lbl_Pos0.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Pos0.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Pos0.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos0.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Pos0.Location = new System.Drawing.Point(158, 72);
            this.lbl_Pos0.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Pos0.Name = "lbl_Pos0";
            this.lbl_Pos0.Size = new System.Drawing.Size(120, 30);
            this.lbl_Pos0.TabIndex = 381;
            this.lbl_Pos0.Text = "000.0000";
            this.lbl_Pos0.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // txt_Abs
            // 
            this.txt_Abs.ExMax = 9999D;
            this.txt_Abs.ExMin = -9999D;
            this.txt_Abs.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Abs.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_Abs.ExWaterMark = null;
            this.txt_Abs.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.txt_Abs.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txt_Abs.IsPadEditing = false;
            this.txt_Abs.IsWaterMarkSuppressed = false;
            this.txt_Abs.Location = new System.Drawing.Point(9, 546);
            this.txt_Abs.Name = "txt_Abs";
            this.txt_Abs.Size = new System.Drawing.Size(243, 38);
            this.txt_Abs.TabIndex = 380;
            this.txt_Abs.Text = "000.0000";
            this.txt_Abs.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.txt_Abs.Visible = false;
            // 
            // txt_Cus
            // 
            this.txt_Cus.ExMax = 9999D;
            this.txt_Cus.ExMin = -9999D;
            this.txt_Cus.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Cus.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_Cus.ExWaterMark = null;
            this.txt_Cus.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F);
            this.txt_Cus.ForeColor = System.Drawing.SystemColors.GrayText;
            this.txt_Cus.IsPadEditing = false;
            this.txt_Cus.IsWaterMarkSuppressed = false;
            this.txt_Cus.Location = new System.Drawing.Point(9, 500);
            this.txt_Cus.Name = "txt_Cus";
            this.txt_Cus.Size = new System.Drawing.Size(242, 38);
            this.txt_Cus.TabIndex = 379;
            this.txt_Cus.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // rdb_5um
            // 
            this.rdb_5um.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_5um.BackColor = System.Drawing.Color.LightGray;
            this.rdb_5um.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_5um.FlatAppearance.BorderSize = 2;
            this.rdb_5um.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_5um.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_5um.Location = new System.Drawing.Point(253, 452);
            this.rdb_5um.Name = "rdb_5um";
            this.rdb_5um.Size = new System.Drawing.Size(120, 40);
            this.rdb_5um.TabIndex = 378;
            this.rdb_5um.Tag = "0.005";
            this.rdb_5um.Text = "0.005mm";
            this.rdb_5um.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_5um.UseVisualStyleBackColor = false;
            this.rdb_5um.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // rdb_50um
            // 
            this.rdb_50um.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_50um.BackColor = System.Drawing.Color.LightGray;
            this.rdb_50um.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_50um.FlatAppearance.BorderSize = 2;
            this.rdb_50um.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_50um.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_50um.Location = new System.Drawing.Point(131, 452);
            this.rdb_50um.Name = "rdb_50um";
            this.rdb_50um.Size = new System.Drawing.Size(120, 40);
            this.rdb_50um.TabIndex = 377;
            this.rdb_50um.Tag = "0.05";
            this.rdb_50um.Text = "0.05mm";
            this.rdb_50um.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_50um.UseVisualStyleBackColor = false;
            this.rdb_50um.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // rdb_500um
            // 
            this.rdb_500um.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_500um.BackColor = System.Drawing.Color.LightGray;
            this.rdb_500um.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_500um.FlatAppearance.BorderSize = 2;
            this.rdb_500um.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_500um.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_500um.Location = new System.Drawing.Point(9, 452);
            this.rdb_500um.Name = "rdb_500um";
            this.rdb_500um.Size = new System.Drawing.Size(120, 40);
            this.rdb_500um.TabIndex = 376;
            this.rdb_500um.Tag = "0.5";
            this.rdb_500um.Text = "0.5mm";
            this.rdb_500um.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_500um.UseVisualStyleBackColor = false;
            this.rdb_500um.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // btn_JogN
            // 
            this.btn_JogN.BackColor = System.Drawing.Color.Firebrick;
            this.btn_JogN.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_JogN.FlatAppearance.BorderSize = 2;
            this.btn_JogN.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_JogN.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_JogN.ForeColor = System.Drawing.Color.White;
            this.btn_JogN.Location = new System.Drawing.Point(8, 606);
            this.btn_JogN.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_JogN.Name = "btn_JogN";
            this.btn_JogN.Size = new System.Drawing.Size(120, 120);
            this.btn_JogN.TabIndex = 367;
            this.btn_JogN.Tag = "1";
            this.btn_JogN.Text = "JOG\r\nNEGATIVE\r\n(-)";
            this.btn_JogN.UseVisualStyleBackColor = false;
            this.btn_JogN.Click += new System.EventHandler(this.btn_Jog_Click);
            this.btn_JogN.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_Jog_MouseDown);
            this.btn_JogN.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_Jog_MouseUp);
            // 
            // rdb_Abs
            // 
            this.rdb_Abs.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Abs.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Abs.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Abs.FlatAppearance.BorderSize = 2;
            this.rdb_Abs.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_Abs.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Abs.Location = new System.Drawing.Point(253, 544);
            this.rdb_Abs.Name = "rdb_Abs";
            this.rdb_Abs.Size = new System.Drawing.Size(120, 40);
            this.rdb_Abs.TabIndex = 375;
            this.rdb_Abs.Text = "Absolute";
            this.rdb_Abs.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Abs.UseVisualStyleBackColor = false;
            this.rdb_Abs.Visible = false;
            this.rdb_Abs.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // btn_JogP
            // 
            this.btn_JogP.BackColor = System.Drawing.Color.RoyalBlue;
            this.btn_JogP.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_JogP.FlatAppearance.BorderSize = 2;
            this.btn_JogP.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_JogP.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_JogP.ForeColor = System.Drawing.Color.White;
            this.btn_JogP.Location = new System.Drawing.Point(253, 606);
            this.btn_JogP.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_JogP.Name = "btn_JogP";
            this.btn_JogP.Size = new System.Drawing.Size(120, 120);
            this.btn_JogP.TabIndex = 366;
            this.btn_JogP.Tag = "0";
            this.btn_JogP.Text = "JOG\r\nPOSITIVE\r\n(+)";
            this.btn_JogP.UseVisualStyleBackColor = false;
            this.btn_JogP.Click += new System.EventHandler(this.btn_Jog_Click);
            this.btn_JogP.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btn_Jog_MouseDown);
            this.btn_JogP.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btn_Jog_MouseUp);
            // 
            // rdb_Cus
            // 
            this.rdb_Cus.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Cus.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Cus.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Cus.FlatAppearance.BorderSize = 2;
            this.rdb_Cus.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_Cus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Cus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.rdb_Cus.Location = new System.Drawing.Point(253, 498);
            this.rdb_Cus.Name = "rdb_Cus";
            this.rdb_Cus.Size = new System.Drawing.Size(120, 40);
            this.rdb_Cus.TabIndex = 374;
            this.rdb_Cus.Text = "Custom";
            this.rdb_Cus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Cus.UseVisualStyleBackColor = false;
            this.rdb_Cus.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // rdb_1um
            // 
            this.rdb_1um.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_1um.BackColor = System.Drawing.Color.LightGray;
            this.rdb_1um.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_1um.FlatAppearance.BorderSize = 2;
            this.rdb_1um.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_1um.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_1um.Location = new System.Drawing.Point(253, 406);
            this.rdb_1um.Name = "rdb_1um";
            this.rdb_1um.Size = new System.Drawing.Size(120, 40);
            this.rdb_1um.TabIndex = 371;
            this.rdb_1um.Tag = "0.001";
            this.rdb_1um.Text = "0.001mm";
            this.rdb_1um.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_1um.UseVisualStyleBackColor = false;
            this.rdb_1um.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // rdb_10um
            // 
            this.rdb_10um.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_10um.BackColor = System.Drawing.Color.LightGray;
            this.rdb_10um.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_10um.FlatAppearance.BorderSize = 2;
            this.rdb_10um.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_10um.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_10um.Location = new System.Drawing.Point(131, 406);
            this.rdb_10um.Name = "rdb_10um";
            this.rdb_10um.Size = new System.Drawing.Size(120, 40);
            this.rdb_10um.TabIndex = 370;
            this.rdb_10um.Tag = "0.01";
            this.rdb_10um.Text = "0.01mm";
            this.rdb_10um.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_10um.UseVisualStyleBackColor = false;
            this.rdb_10um.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // rdb_100um
            // 
            this.rdb_100um.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_100um.BackColor = System.Drawing.Color.LightGray;
            this.rdb_100um.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_100um.FlatAppearance.BorderSize = 2;
            this.rdb_100um.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_100um.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_100um.Location = new System.Drawing.Point(9, 406);
            this.rdb_100um.Name = "rdb_100um";
            this.rdb_100um.Size = new System.Drawing.Size(120, 40);
            this.rdb_100um.TabIndex = 369;
            this.rdb_100um.Tag = "0.1";
            this.rdb_100um.Text = "0.1mm";
            this.rdb_100um.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_100um.UseVisualStyleBackColor = false;
            this.rdb_100um.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // rdb_Jog
            // 
            this.rdb_Jog.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Jog.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Jog.Checked = true;
            this.rdb_Jog.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Jog.FlatAppearance.BorderSize = 2;
            this.rdb_Jog.FlatAppearance.CheckedBackColor = System.Drawing.Color.Lime;
            this.rdb_Jog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Jog.Location = new System.Drawing.Point(9, 360);
            this.rdb_Jog.Name = "rdb_Jog";
            this.rdb_Jog.Size = new System.Drawing.Size(120, 40);
            this.rdb_Jog.TabIndex = 366;
            this.rdb_Jog.TabStop = true;
            this.rdb_Jog.Text = "JOG";
            this.rdb_Jog.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Jog.UseVisualStyleBackColor = false;
            this.rdb_Jog.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
            // 
            // label19
            // 
            this.label19.BackColor = System.Drawing.Color.Transparent;
            this.label19.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label19.ForeColor = System.Drawing.Color.Black;
            this.label19.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label19.Location = new System.Drawing.Point(10, 267);
            this.label19.Margin = new System.Windows.Forms.Padding(10, 2, 3, 0);
            this.label19.Name = "label19";
            this.label19.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label19.Size = new System.Drawing.Size(120, 30);
            this.label19.TabIndex = 365;
            this.label19.Text = "Axis";
            this.label19.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // cmb_Axis
            // 
            this.cmb_Axis.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Axis.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F);
            this.cmb_Axis.FormattingEnabled = true;
            this.cmb_Axis.Location = new System.Drawing.Point(9, 300);
            this.cmb_Axis.Name = "cmb_Axis";
            this.cmb_Axis.Size = new System.Drawing.Size(365, 33);
            this.cmb_Axis.TabIndex = 364;
            this.cmb_Axis.SelectedIndexChanged += new System.EventHandler(this.cmb_Axis_SelectedIndexChanged);
            // 
            // lbl_AxisName4
            // 
            this.lbl_AxisName4.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_AxisName4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_AxisName4.ForeColor = System.Drawing.Color.Black;
            this.lbl_AxisName4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_AxisName4.Location = new System.Drawing.Point(10, 200);
            this.lbl_AxisName4.Margin = new System.Windows.Forms.Padding(10, 2, 3, 0);
            this.lbl_AxisName4.Name = "lbl_AxisName4";
            this.lbl_AxisName4.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.lbl_AxisName4.Size = new System.Drawing.Size(145, 30);
            this.lbl_AxisName4.TabIndex = 354;
            this.lbl_AxisName4.Text = "Dresser Z-Axis";
            this.lbl_AxisName4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_AxisName3
            // 
            this.lbl_AxisName3.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_AxisName3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_AxisName3.ForeColor = System.Drawing.Color.Black;
            this.lbl_AxisName3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_AxisName3.Location = new System.Drawing.Point(10, 168);
            this.lbl_AxisName3.Margin = new System.Windows.Forms.Padding(10, 2, 3, 0);
            this.lbl_AxisName3.Name = "lbl_AxisName3";
            this.lbl_AxisName3.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.lbl_AxisName3.Size = new System.Drawing.Size(145, 30);
            this.lbl_AxisName3.TabIndex = 353;
            this.lbl_AxisName3.Text = "Probe Z-Axis";
            this.lbl_AxisName3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_AxisName2
            // 
            this.lbl_AxisName2.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_AxisName2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_AxisName2.ForeColor = System.Drawing.Color.Black;
            this.lbl_AxisName2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_AxisName2.Location = new System.Drawing.Point(10, 136);
            this.lbl_AxisName2.Margin = new System.Windows.Forms.Padding(10, 2, 3, 0);
            this.lbl_AxisName2.Name = "lbl_AxisName2";
            this.lbl_AxisName2.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.lbl_AxisName2.Size = new System.Drawing.Size(145, 30);
            this.lbl_AxisName2.TabIndex = 352;
            this.lbl_AxisName2.Text = "Probe X-Axis";
            this.lbl_AxisName2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_AxisName1
            // 
            this.lbl_AxisName1.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_AxisName1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_AxisName1.ForeColor = System.Drawing.Color.Black;
            this.lbl_AxisName1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_AxisName1.Location = new System.Drawing.Point(10, 104);
            this.lbl_AxisName1.Margin = new System.Windows.Forms.Padding(10, 2, 3, 0);
            this.lbl_AxisName1.Name = "lbl_AxisName1";
            this.lbl_AxisName1.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.lbl_AxisName1.Size = new System.Drawing.Size(145, 30);
            this.lbl_AxisName1.TabIndex = 351;
            this.lbl_AxisName1.Text = "Spindle Z-Axis";
            this.lbl_AxisName1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.DarkGray;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(280, 40);
            this.label6.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(90, 30);
            this.label6.TabIndex = 350;
            this.label6.Text = "Status";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DarkGray;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(158, 40);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(120, 30);
            this.label5.TabIndex = 349;
            this.label5.Text = "Position[mm]";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_AxisName0
            // 
            this.lbl_AxisName0.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_AxisName0.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_AxisName0.ForeColor = System.Drawing.Color.Black;
            this.lbl_AxisName0.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_AxisName0.Location = new System.Drawing.Point(10, 72);
            this.lbl_AxisName0.Margin = new System.Windows.Forms.Padding(10, 2, 3, 0);
            this.lbl_AxisName0.Name = "lbl_AxisName0";
            this.lbl_AxisName0.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.lbl_AxisName0.Size = new System.Drawing.Size(145, 30);
            this.lbl_AxisName0.TabIndex = 347;
            this.lbl_AxisName0.Text = "Table Y-Axis";
            this.lbl_AxisName0.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(384, 30);
            this.label2.TabIndex = 311;
            this.label2.Text = "MOTION";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.pnl_Out);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(210, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(200, 880);
            this.panel1.TabIndex = 360;
            // 
            // pnl_Out
            // 
            this.pnl_Out.AutoScroll = true;
            this.pnl_Out.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Out.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Out.Location = new System.Drawing.Point(0, 30);
            this.pnl_Out.Name = "pnl_Out";
            this.pnl_Out.Size = new System.Drawing.Size(200, 850);
            this.pnl_Out.TabIndex = 313;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(200, 30);
            this.label1.TabIndex = 311;
            this.label1.Text = "OUTPUT";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lbl_Stat5
            // 
            this.lbl_Stat5.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Stat5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Stat5.ForeColor = System.Drawing.Color.Black;
            this.lbl_Stat5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Stat5.Location = new System.Drawing.Point(280, 232);
            this.lbl_Stat5.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Stat5.Name = "lbl_Stat5";
            this.lbl_Stat5.Size = new System.Drawing.Size(90, 30);
            this.lbl_Stat5.TabIndex = 407;
            this.lbl_Stat5.Text = "000.0000";
            this.lbl_Stat5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Pos5
            // 
            this.lbl_Pos5.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Pos5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Pos5.ForeColor = System.Drawing.Color.Black;
            this.lbl_Pos5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Pos5.Location = new System.Drawing.Point(158, 232);
            this.lbl_Pos5.Margin = new System.Windows.Forms.Padding(2, 2, 0, 0);
            this.lbl_Pos5.Name = "lbl_Pos5";
            this.lbl_Pos5.Size = new System.Drawing.Size(120, 30);
            this.lbl_Pos5.TabIndex = 406;
            this.lbl_Pos5.Text = "000.0000";
            this.lbl_Pos5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_AxisName5
            // 
            this.lbl_AxisName5.BackColor = System.Drawing.Color.DarkGray;
            this.lbl_AxisName5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.lbl_AxisName5.ForeColor = System.Drawing.Color.Black;
            this.lbl_AxisName5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_AxisName5.Location = new System.Drawing.Point(10, 232);
            this.lbl_AxisName5.Margin = new System.Windows.Forms.Padding(10, 2, 3, 0);
            this.lbl_AxisName5.Name = "lbl_AxisName5";
            this.lbl_AxisName5.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.lbl_AxisName5.Size = new System.Drawing.Size(145, 30);
            this.lbl_AxisName5.TabIndex = 405;
            this.lbl_AxisName5.Text = "Vision X-Axis";
            this.lbl_AxisName5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VwPosList
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.pnl_Base);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel3);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(129)));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "VwPosList";
            this.Size = new System.Drawing.Size(1520, 880);
            this.panel3.ResumeLayout(false);
            this.pnl_Base.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.FlowLayoutPanel pnl_In;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Panel pnl_Base;
        private System.Windows.Forms.FlowLayoutPanel pnl_Pos;
        private System.Windows.Forms.Label label39;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label lbl_Stat4;
        private System.Windows.Forms.Label lbl_Stat3;
        private System.Windows.Forms.Label lbl_Stat2;
        private System.Windows.Forms.Label lbl_Stat1;
        private System.Windows.Forms.Label lbl_Stat0;
        private System.Windows.Forms.Label lbl_Pos4;
        private System.Windows.Forms.Label lbl_Pos3;
        private System.Windows.Forms.Label lbl_Pos2;
        private System.Windows.Forms.Label lbl_Pos1;
        private System.Windows.Forms.Label lbl_Pos0;
        private SwComponent.ExTextBox txt_Abs;
        private SwComponent.ExTextBox txt_Cus;
        private System.Windows.Forms.RadioButton rdb_5um;
        private System.Windows.Forms.RadioButton rdb_50um;
        private System.Windows.Forms.RadioButton rdb_500um;
        private System.Windows.Forms.Button btn_JogN;
        private System.Windows.Forms.RadioButton rdb_Abs;
        private System.Windows.Forms.Button btn_JogP;
        private System.Windows.Forms.RadioButton rdb_Cus;
        private System.Windows.Forms.RadioButton rdb_1um;
        private System.Windows.Forms.RadioButton rdb_10um;
        private System.Windows.Forms.RadioButton rdb_100um;
        private System.Windows.Forms.RadioButton rdb_Jog;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.ComboBox cmb_Axis;
        private System.Windows.Forms.Label lbl_AxisName4;
        private System.Windows.Forms.Label lbl_AxisName3;
        private System.Windows.Forms.Label lbl_AxisName2;
        private System.Windows.Forms.Label lbl_AxisName1;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lbl_AxisName0;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.FlowLayoutPanel pnl_Out;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_MeaMeca;
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Label lbl_Stat5;
        private System.Windows.Forms.Label lbl_Pos5;
        private System.Windows.Forms.Label lbl_AxisName5;
    }
}

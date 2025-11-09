
namespace SW25.GUI.MasterUI
{
    partial class VwSett_Mst1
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
            this.pnl_Base = new System.Windows.Forms.FlowLayoutPanel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.txt_VgrdDep = new SwComponent.ExTextBox();
            this.rdb_VgrdEnable = new System.Windows.Forms.RadioButton();
            this.rdb_VgrdDisable = new System.Windows.Forms.RadioButton();
            this.label10 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.rdb_SplLogEn = new System.Windows.Forms.RadioButton();
            this.rdb_SplLogDn = new System.Windows.Forms.RadioButton();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.panel3 = new System.Windows.Forms.Panel();
            this.rdb_Csv = new System.Windows.Forms.RadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.panel4 = new System.Windows.Forms.Panel();
            this.label3 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.txt_TsTblGap = new SwComponent.ExTextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.pnl_Base.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel3.SuspendLayout();
            this.panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Base.Controls.Add(this.panel2);
            this.pnl_Base.Controls.Add(this.panel1);
            this.pnl_Base.Controls.Add(this.panel3);
            this.pnl_Base.Controls.Add(this.panel4);
            this.pnl_Base.Location = new System.Drawing.Point(0, 0);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(830, 900);
            this.pnl_Base.TabIndex = 0;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.label7);
            this.panel2.Controls.Add(this.label9);
            this.panel2.Controls.Add(this.label13);
            this.panel2.Controls.Add(this.txt_VgrdDep);
            this.panel2.Controls.Add(this.rdb_VgrdEnable);
            this.panel2.Controls.Add(this.rdb_VgrdDisable);
            this.panel2.Controls.Add(this.label10);
            this.panel2.Controls.Add(this.label11);
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Margin = new System.Windows.Forms.Padding(0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(820, 216);
            this.panel2.TabIndex = 315;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label7.ForeColor = System.Drawing.Color.Red;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(600, 130);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label7.Size = new System.Drawing.Size(150, 20);
            this.label7.TabIndex = 319;
            this.label7.Text = "max:70";
            this.label7.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(750, 160);
            this.label9.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(50, 30);
            this.label9.TabIndex = 318;
            this.label9.Text = "mm";
            this.label9.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.DimGray;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(10, 120);
            this.label13.Name = "label13";
            this.label13.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label13.Size = new System.Drawing.Size(570, 70);
            this.label13.TabIndex = 317;
            this.label13.Text = "가상모드로 그라인딩시 상승 시킬 Z축 양";
            this.label13.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_VgrdDep
            // 
            this.txt_VgrdDep.ExMax = 70D;
            this.txt_VgrdDep.ExMin = 0D;
            this.txt_VgrdDep.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_VgrdDep.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_VgrdDep.ExWaterMark = "0";
            this.txt_VgrdDep.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_VgrdDep.ForeColor = System.Drawing.Color.Black;
            this.txt_VgrdDep.IsPadEditing = false;
            this.txt_VgrdDep.IsWaterMarkSuppressed = false;
            this.txt_VgrdDep.Location = new System.Drawing.Point(600, 150);
            this.txt_VgrdDep.Name = "txt_VgrdDep";
            this.txt_VgrdDep.Size = new System.Drawing.Size(150, 40);
            this.txt_VgrdDep.TabIndex = 316;
            this.txt_VgrdDep.Text = "0";
            this.txt_VgrdDep.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // rdb_VgrdEnable
            // 
            this.rdb_VgrdEnable.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_VgrdEnable.BackColor = System.Drawing.Color.LightGray;
            this.rdb_VgrdEnable.Checked = true;
            this.rdb_VgrdEnable.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_VgrdEnable.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGreen;
            this.rdb_VgrdEnable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_VgrdEnable.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_VgrdEnable.Location = new System.Drawing.Point(705, 60);
            this.rdb_VgrdEnable.Name = "rdb_VgrdEnable";
            this.rdb_VgrdEnable.Size = new System.Drawing.Size(95, 50);
            this.rdb_VgrdEnable.TabIndex = 314;
            this.rdb_VgrdEnable.TabStop = true;
            this.rdb_VgrdEnable.Text = "Enable";
            this.rdb_VgrdEnable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_VgrdEnable.UseVisualStyleBackColor = false;
            // 
            // rdb_VgrdDisable
            // 
            this.rdb_VgrdDisable.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_VgrdDisable.BackColor = System.Drawing.Color.LightGray;
            this.rdb_VgrdDisable.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_VgrdDisable.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightCoral;
            this.rdb_VgrdDisable.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_VgrdDisable.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_VgrdDisable.Location = new System.Drawing.Point(600, 60);
            this.rdb_VgrdDisable.Name = "rdb_VgrdDisable";
            this.rdb_VgrdDisable.Size = new System.Drawing.Size(95, 50);
            this.rdb_VgrdDisable.TabIndex = 313;
            this.rdb_VgrdDisable.Text = "Disable";
            this.rdb_VgrdDisable.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_VgrdDisable.UseVisualStyleBackColor = false;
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
            this.label10.Size = new System.Drawing.Size(570, 70);
            this.label10.TabIndex = 312;
            this.label10.Text = "가상모드로 그라인딩 사용 유무";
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
            this.label11.Text = "Virtual Grinding";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.rdb_SplLogEn);
            this.panel1.Controls.Add(this.rdb_SplLogDn);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(0, 226);
            this.panel1.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(820, 130);
            this.panel1.TabIndex = 320;
            // 
            // rdb_SplLogEn
            // 
            this.rdb_SplLogEn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_SplLogEn.BackColor = System.Drawing.Color.LightGray;
            this.rdb_SplLogEn.Checked = true;
            this.rdb_SplLogEn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_SplLogEn.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGreen;
            this.rdb_SplLogEn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_SplLogEn.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_SplLogEn.Location = new System.Drawing.Point(705, 60);
            this.rdb_SplLogEn.Name = "rdb_SplLogEn";
            this.rdb_SplLogEn.Size = new System.Drawing.Size(95, 50);
            this.rdb_SplLogEn.TabIndex = 314;
            this.rdb_SplLogEn.TabStop = true;
            this.rdb_SplLogEn.Text = "Enable";
            this.rdb_SplLogEn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_SplLogEn.UseVisualStyleBackColor = false;
            // 
            // rdb_SplLogDn
            // 
            this.rdb_SplLogDn.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_SplLogDn.BackColor = System.Drawing.Color.LightGray;
            this.rdb_SplLogDn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_SplLogDn.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightCoral;
            this.rdb_SplLogDn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_SplLogDn.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_SplLogDn.Location = new System.Drawing.Point(600, 60);
            this.rdb_SplLogDn.Name = "rdb_SplLogDn";
            this.rdb_SplLogDn.Size = new System.Drawing.Size(95, 50);
            this.rdb_SplLogDn.TabIndex = 313;
            this.rdb_SplLogDn.Text = "Disable";
            this.rdb_SplLogDn.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_SplLogDn.UseVisualStyleBackColor = false;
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
            this.label4.Size = new System.Drawing.Size(570, 70);
            this.label4.TabIndex = 312;
            this.label4.Text = "스핀들 로그 강제로 저장";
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
            this.label5.Text = "Spindle Log";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel3.Controls.Add(this.rdb_Csv);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label2);
            this.panel3.Location = new System.Drawing.Point(0, 366);
            this.panel3.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(820, 130);
            this.panel3.TabIndex = 321;
            // 
            // rdb_Csv
            // 
            this.rdb_Csv.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdb_Csv.BackColor = System.Drawing.Color.LightGray;
            this.rdb_Csv.Checked = true;
            this.rdb_Csv.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.rdb_Csv.FlatAppearance.CheckedBackColor = System.Drawing.Color.LightGreen;
            this.rdb_Csv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdb_Csv.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            this.rdb_Csv.Location = new System.Drawing.Point(600, 60);
            this.rdb_Csv.Name = "rdb_Csv";
            this.rdb_Csv.Size = new System.Drawing.Size(200, 50);
            this.rdb_Csv.TabIndex = 314;
            this.rdb_Csv.TabStop = true;
            this.rdb_Csv.Text = "Enable";
            this.rdb_Csv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdb_Csv.UseVisualStyleBackColor = false;
            this.rdb_Csv.CheckedChanged += new System.EventHandler(this.rdb_CheckedChanged);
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
            this.label1.Size = new System.Drawing.Size(570, 70);
            this.label1.TabIndex = 312;
            this.label1.Text = "CSV저장시 좌측부터 1번열 사용여부\r\n활성화 되면 좌측부터 1번열 값을 저장\r\n기본값은 비활성화";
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
            this.label2.Size = new System.Drawing.Size(450, 30);
            this.label2.TabIndex = 310;
            this.label2.Text = "Probe CSV Column Reverse";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel1.Location = new System.Drawing.Point(830, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(830, 900);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel4.Controls.Add(this.label3);
            this.panel4.Controls.Add(this.label6);
            this.panel4.Controls.Add(this.txt_TsTblGap);
            this.panel4.Controls.Add(this.label12);
            this.panel4.Controls.Add(this.label14);
            this.panel4.Location = new System.Drawing.Point(0, 506);
            this.panel4.Margin = new System.Windows.Forms.Padding(0, 10, 0, 0);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(820, 130);
            this.panel4.TabIndex = 323;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label3.ForeColor = System.Drawing.Color.Red;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(600, 57);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(150, 20);
            this.label3.TabIndex = 319;
            this.label3.Text = "min:0.4";
            this.label3.TextAlign = System.Drawing.ContentAlignment.BottomRight;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(750, 87);
            this.label6.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(50, 30);
            this.label6.TabIndex = 318;
            this.label6.Text = "mm";
            this.label6.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // txt_TsTblGap
            // 
            this.txt_TsTblGap.ExMax = 9999D;
            this.txt_TsTblGap.ExMin = 0.4D;
            this.txt_TsTblGap.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_TsTblGap.ExType = SwComponent.ExTextBoxType.DOUBLE;
            this.txt_TsTblGap.ExWaterMark = "0";
            this.txt_TsTblGap.Font = new System.Drawing.Font("Arial", 21F);
            this.txt_TsTblGap.ForeColor = System.Drawing.Color.Black;
            this.txt_TsTblGap.IsPadEditing = false;
            this.txt_TsTblGap.IsWaterMarkSuppressed = false;
            this.txt_TsTblGap.Location = new System.Drawing.Point(600, 77);
            this.txt_TsTblGap.Name = "txt_TsTblGap";
            this.txt_TsTblGap.Size = new System.Drawing.Size(150, 40);
            this.txt_TsTblGap.TabIndex = 316;
            this.txt_TsTblGap.Text = "0";
            this.txt_TsTblGap.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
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
            this.label12.Size = new System.Drawing.Size(570, 70);
            this.label12.TabIndex = 312;
            this.label12.Text = "툴세터와 테이블의 차이값 리미트";
            this.label12.TextAlign = System.Drawing.ContentAlignment.BottomLeft;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.Black;
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(10, 10);
            this.label14.Name = "label14";
            this.label14.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label14.Size = new System.Drawing.Size(450, 30);
            this.label14.TabIndex = 310;
            this.label14.Text = "Tool Setter - Table Gap";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // VwSett_Mst1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(230)))), ((int)(((byte)(230)))));
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.pnl_Base);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSett_Mst1";
            this.Size = new System.Drawing.Size(1660, 900);
            this.pnl_Base.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel3.ResumeLayout(false);
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnl_Base;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.RadioButton rdb_VgrdEnable;
        private System.Windows.Forms.RadioButton rdb_VgrdDisable;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label13;
        private SwComponent.ExTextBox txt_VgrdDep;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.RadioButton rdb_SplLogEn;
        private System.Windows.Forms.RadioButton rdb_SplLogDn;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.RadioButton rdb_Csv;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label6;
        private SwComponent.ExTextBox txt_TsTblGap;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label14;
    }
}

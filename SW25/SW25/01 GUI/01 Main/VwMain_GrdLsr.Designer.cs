
namespace SW25.GUI
{
    partial class VwMain_GrdLsr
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
            this.plot_3 = new ScottPlot.FormsPlot();
            this.plot_1 = new ScottPlot.FormsPlot();
            this.plot_2 = new ScottPlot.FormsPlot();
            this.pnl_Result = new System.Windows.Forms.Panel();
            this.lbl_H3TTV = new System.Windows.Forms.Label();
            this.lbl_H3Avg = new System.Windows.Forms.Label();
            this.lbl_H3Max = new System.Windows.Forms.Label();
            this.lbl_H3Min = new System.Windows.Forms.Label();
            this.label43 = new System.Windows.Forms.Label();
            this.lbl_H1TTV = new System.Windows.Forms.Label();
            this.lbl_H2TTV = new System.Windows.Forms.Label();
            this.lbl_H1Avg = new System.Windows.Forms.Label();
            this.lbl_H2Avg = new System.Windows.Forms.Label();
            this.lbl_H1Max = new System.Windows.Forms.Label();
            this.lbl_H2Max = new System.Windows.Forms.Label();
            this.label30 = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.label32 = new System.Windows.Forms.Label();
            this.lbl_H1Min = new System.Windows.Forms.Label();
            this.lbl_H2Min = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.label36 = new System.Windows.Forms.Label();
            this.label37 = new System.Windows.Forms.Label();
            this.label38 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pnl_Key = new System.Windows.Forms.FlowLayoutPanel();
            this.label48 = new System.Windows.Forms.Label();
            this.btn_Lsr = new System.Windows.Forms.Button();
            this.pnl_Result.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // plot_3
            // 
            this.plot_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plot_3.Location = new System.Drawing.Point(10, 566);
            this.plot_3.Margin = new System.Windows.Forms.Padding(0, 113, 0, 0);
            this.plot_3.Name = "plot_3";
            this.plot_3.Size = new System.Drawing.Size(1170, 250);
            this.plot_3.TabIndex = 345;
            // 
            // plot_1
            // 
            this.plot_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plot_1.Location = new System.Drawing.Point(10, 10);
            this.plot_1.Margin = new System.Windows.Forms.Padding(0, 64, 0, 0);
            this.plot_1.Name = "plot_1";
            this.plot_1.Size = new System.Drawing.Size(1170, 250);
            this.plot_1.TabIndex = 343;
            // 
            // plot_2
            // 
            this.plot_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plot_2.Location = new System.Drawing.Point(10, 288);
            this.plot_2.Margin = new System.Windows.Forms.Padding(0, 85, 0, 0);
            this.plot_2.Name = "plot_2";
            this.plot_2.Size = new System.Drawing.Size(1170, 250);
            this.plot_2.TabIndex = 344;
            // 
            // pnl_Result
            // 
            this.pnl_Result.BackColor = System.Drawing.Color.White;
            this.pnl_Result.Controls.Add(this.lbl_H3TTV);
            this.pnl_Result.Controls.Add(this.lbl_H3Avg);
            this.pnl_Result.Controls.Add(this.lbl_H3Max);
            this.pnl_Result.Controls.Add(this.lbl_H3Min);
            this.pnl_Result.Controls.Add(this.label43);
            this.pnl_Result.Controls.Add(this.lbl_H1TTV);
            this.pnl_Result.Controls.Add(this.lbl_H2TTV);
            this.pnl_Result.Controls.Add(this.lbl_H1Avg);
            this.pnl_Result.Controls.Add(this.lbl_H2Avg);
            this.pnl_Result.Controls.Add(this.lbl_H1Max);
            this.pnl_Result.Controls.Add(this.lbl_H2Max);
            this.pnl_Result.Controls.Add(this.label30);
            this.pnl_Result.Controls.Add(this.label31);
            this.pnl_Result.Controls.Add(this.label32);
            this.pnl_Result.Controls.Add(this.lbl_H1Min);
            this.pnl_Result.Controls.Add(this.lbl_H2Min);
            this.pnl_Result.Controls.Add(this.label35);
            this.pnl_Result.Controls.Add(this.label36);
            this.pnl_Result.Controls.Add(this.label37);
            this.pnl_Result.Controls.Add(this.label38);
            this.pnl_Result.Location = new System.Drawing.Point(1190, 566);
            this.pnl_Result.Name = "pnl_Result";
            this.pnl_Result.Size = new System.Drawing.Size(360, 250);
            this.pnl_Result.TabIndex = 375;
            // 
            // lbl_H3TTV
            // 
            this.lbl_H3TTV.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3TTV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3TTV.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3TTV.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3TTV.Location = new System.Drawing.Point(270, 180);
            this.lbl_H3TTV.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3TTV.Name = "lbl_H3TTV";
            this.lbl_H3TTV.Size = new System.Drawing.Size(80, 30);
            this.lbl_H3TTV.TabIndex = 347;
            this.lbl_H3TTV.Text = "-";
            this.lbl_H3TTV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H3Avg
            // 
            this.lbl_H3Avg.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3Avg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3Avg.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3Avg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3Avg.Location = new System.Drawing.Point(270, 145);
            this.lbl_H3Avg.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3Avg.Name = "lbl_H3Avg";
            this.lbl_H3Avg.Size = new System.Drawing.Size(80, 30);
            this.lbl_H3Avg.TabIndex = 346;
            this.lbl_H3Avg.Text = "-";
            this.lbl_H3Avg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H3Max
            // 
            this.lbl_H3Max.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3Max.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3Max.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3Max.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3Max.Location = new System.Drawing.Point(270, 110);
            this.lbl_H3Max.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3Max.Name = "lbl_H3Max";
            this.lbl_H3Max.Size = new System.Drawing.Size(80, 30);
            this.lbl_H3Max.TabIndex = 345;
            this.lbl_H3Max.Text = "-";
            this.lbl_H3Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H3Min
            // 
            this.lbl_H3Min.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3Min.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3Min.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3Min.Location = new System.Drawing.Point(270, 75);
            this.lbl_H3Min.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3Min.Name = "lbl_H3Min";
            this.lbl_H3Min.Size = new System.Drawing.Size(80, 30);
            this.lbl_H3Min.TabIndex = 344;
            this.lbl_H3Min.Text = "000.0000";
            this.lbl_H3Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label43
            // 
            this.label43.BackColor = System.Drawing.Color.DarkGray;
            this.label43.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label43.ForeColor = System.Drawing.Color.Black;
            this.label43.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label43.Location = new System.Drawing.Point(270, 40);
            this.label43.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label43.Name = "label43";
            this.label43.Size = new System.Drawing.Size(80, 30);
            this.label43.TabIndex = 343;
            this.label43.Text = "Head #3";
            this.label43.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1TTV
            // 
            this.lbl_H1TTV.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1TTV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1TTV.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1TTV.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1TTV.Location = new System.Drawing.Point(100, 180);
            this.lbl_H1TTV.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1TTV.Name = "lbl_H1TTV";
            this.lbl_H1TTV.Size = new System.Drawing.Size(80, 30);
            this.lbl_H1TTV.TabIndex = 342;
            this.lbl_H1TTV.Text = "-";
            this.lbl_H1TTV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2TTV
            // 
            this.lbl_H2TTV.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2TTV.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2TTV.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2TTV.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2TTV.Location = new System.Drawing.Point(185, 180);
            this.lbl_H2TTV.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2TTV.Name = "lbl_H2TTV";
            this.lbl_H2TTV.Size = new System.Drawing.Size(80, 30);
            this.lbl_H2TTV.TabIndex = 341;
            this.lbl_H2TTV.Text = "-";
            this.lbl_H2TTV.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1Avg
            // 
            this.lbl_H1Avg.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1Avg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1Avg.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1Avg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1Avg.Location = new System.Drawing.Point(100, 145);
            this.lbl_H1Avg.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1Avg.Name = "lbl_H1Avg";
            this.lbl_H1Avg.Size = new System.Drawing.Size(80, 30);
            this.lbl_H1Avg.TabIndex = 340;
            this.lbl_H1Avg.Text = "-";
            this.lbl_H1Avg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2Avg
            // 
            this.lbl_H2Avg.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2Avg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2Avg.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2Avg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2Avg.Location = new System.Drawing.Point(185, 145);
            this.lbl_H2Avg.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2Avg.Name = "lbl_H2Avg";
            this.lbl_H2Avg.Size = new System.Drawing.Size(80, 30);
            this.lbl_H2Avg.TabIndex = 339;
            this.lbl_H2Avg.Text = "-";
            this.lbl_H2Avg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1Max
            // 
            this.lbl_H1Max.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1Max.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1Max.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1Max.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1Max.Location = new System.Drawing.Point(100, 110);
            this.lbl_H1Max.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1Max.Name = "lbl_H1Max";
            this.lbl_H1Max.Size = new System.Drawing.Size(80, 30);
            this.lbl_H1Max.TabIndex = 338;
            this.lbl_H1Max.Text = "-";
            this.lbl_H1Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2Max
            // 
            this.lbl_H2Max.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2Max.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2Max.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2Max.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2Max.Location = new System.Drawing.Point(185, 110);
            this.lbl_H2Max.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2Max.Name = "lbl_H2Max";
            this.lbl_H2Max.Size = new System.Drawing.Size(80, 30);
            this.lbl_H2Max.TabIndex = 337;
            this.lbl_H2Max.Text = "-";
            this.lbl_H2Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label30
            // 
            this.label30.BackColor = System.Drawing.Color.LightGray;
            this.label30.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label30.ForeColor = System.Drawing.Color.Black;
            this.label30.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label30.Location = new System.Drawing.Point(10, 180);
            this.label30.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label30.Name = "label30";
            this.label30.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label30.Size = new System.Drawing.Size(85, 30);
            this.label30.TabIndex = 336;
            this.label30.Text = "TTV";
            this.label30.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label31
            // 
            this.label31.BackColor = System.Drawing.Color.LightGray;
            this.label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label31.ForeColor = System.Drawing.Color.Black;
            this.label31.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label31.Location = new System.Drawing.Point(10, 145);
            this.label31.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label31.Name = "label31";
            this.label31.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label31.Size = new System.Drawing.Size(85, 30);
            this.label31.TabIndex = 335;
            this.label31.Text = "Avg";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label32
            // 
            this.label32.BackColor = System.Drawing.Color.LightGray;
            this.label32.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label32.ForeColor = System.Drawing.Color.Black;
            this.label32.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label32.Location = new System.Drawing.Point(10, 110);
            this.label32.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label32.Name = "label32";
            this.label32.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label32.Size = new System.Drawing.Size(85, 30);
            this.label32.TabIndex = 334;
            this.label32.Text = "Max";
            this.label32.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lbl_H1Min
            // 
            this.lbl_H1Min.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1Min.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1Min.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1Min.Location = new System.Drawing.Point(100, 75);
            this.lbl_H1Min.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1Min.Name = "lbl_H1Min";
            this.lbl_H1Min.Size = new System.Drawing.Size(80, 30);
            this.lbl_H1Min.TabIndex = 333;
            this.lbl_H1Min.Text = "-";
            this.lbl_H1Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2Min
            // 
            this.lbl_H2Min.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2Min.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2Min.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2Min.Location = new System.Drawing.Point(185, 75);
            this.lbl_H2Min.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2Min.Name = "lbl_H2Min";
            this.lbl_H2Min.Size = new System.Drawing.Size(80, 30);
            this.lbl_H2Min.TabIndex = 332;
            this.lbl_H2Min.Text = "000.0000";
            this.lbl_H2Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label35
            // 
            this.label35.BackColor = System.Drawing.Color.LightGray;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label35.ForeColor = System.Drawing.Color.Black;
            this.label35.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label35.Location = new System.Drawing.Point(10, 75);
            this.label35.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label35.Name = "label35";
            this.label35.Padding = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.label35.Size = new System.Drawing.Size(85, 30);
            this.label35.TabIndex = 331;
            this.label35.Text = "Min";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label36
            // 
            this.label36.BackColor = System.Drawing.Color.DarkGray;
            this.label36.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label36.ForeColor = System.Drawing.Color.Black;
            this.label36.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label36.Location = new System.Drawing.Point(100, 40);
            this.label36.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label36.Name = "label36";
            this.label36.Size = new System.Drawing.Size(80, 30);
            this.label36.TabIndex = 329;
            this.label36.Text = "Head #1";
            this.label36.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label37
            // 
            this.label37.BackColor = System.Drawing.Color.DarkGray;
            this.label37.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label37.ForeColor = System.Drawing.Color.Black;
            this.label37.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label37.Location = new System.Drawing.Point(185, 40);
            this.label37.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label37.Name = "label37";
            this.label37.Size = new System.Drawing.Size(80, 30);
            this.label37.TabIndex = 328;
            this.label37.Text = "Head #2";
            this.label37.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.label38.Size = new System.Drawing.Size(360, 30);
            this.label38.TabIndex = 311;
            this.label38.Text = "RESULT";
            this.label38.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.White;
            this.panel1.Controls.Add(this.pnl_Key);
            this.panel1.Controls.Add(this.label48);
            this.panel1.Location = new System.Drawing.Point(1190, 140);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(360, 398);
            this.panel1.TabIndex = 376;
            // 
            // pnl_Key
            // 
            this.pnl_Key.AutoScroll = true;
            this.pnl_Key.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Key.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.pnl_Key.Location = new System.Drawing.Point(0, 30);
            this.pnl_Key.Name = "pnl_Key";
            this.pnl_Key.Size = new System.Drawing.Size(360, 368);
            this.pnl_Key.TabIndex = 312;
            // 
            // label48
            // 
            this.label48.BackColor = System.Drawing.Color.DimGray;
            this.label48.Dock = System.Windows.Forms.DockStyle.Top;
            this.label48.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label48.ForeColor = System.Drawing.Color.White;
            this.label48.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label48.Location = new System.Drawing.Point(0, 0);
            this.label48.Name = "label48";
            this.label48.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label48.Size = new System.Drawing.Size(360, 30);
            this.label48.TabIndex = 311;
            this.label48.Text = "LIST";
            this.label48.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btn_Lsr
            // 
            this.btn_Lsr.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(80)))), ((int)(((byte)(80)))), ((int)(((byte)(80)))));
            this.btn_Lsr.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Lsr.FlatAppearance.BorderSize = 0;
            this.btn_Lsr.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Lsr.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Lsr.ForeColor = System.Drawing.Color.White;
            this.btn_Lsr.Image = global::SW25.Properties.Resources.laser_1;
            this.btn_Lsr.ImageAlign = System.Drawing.ContentAlignment.TopCenter;
            this.btn_Lsr.Location = new System.Drawing.Point(1360, 10);
            this.btn_Lsr.Margin = new System.Windows.Forms.Padding(20, 20, 0, 0);
            this.btn_Lsr.Name = "btn_Lsr";
            this.btn_Lsr.Padding = new System.Windows.Forms.Padding(0, 0, 0, 5);
            this.btn_Lsr.Size = new System.Drawing.Size(190, 120);
            this.btn_Lsr.TabIndex = 374;
            this.btn_Lsr.Text = "MEASURE LASER";
            this.btn_Lsr.TextAlign = System.Drawing.ContentAlignment.BottomCenter;
            this.btn_Lsr.UseVisualStyleBackColor = false;
            this.btn_Lsr.Click += new System.EventHandler(this.btn_Lsr_Click);
            // 
            // VwMain_GrdLsr
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.WhiteSmoke;
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.pnl_Result);
            this.Controls.Add(this.btn_Lsr);
            this.Controls.Add(this.plot_3);
            this.Controls.Add(this.plot_1);
            this.Controls.Add(this.plot_2);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.Name = "VwMain_GrdLsr";
            this.Size = new System.Drawing.Size(1560, 830);
            this.pnl_Result.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private ScottPlot.FormsPlot plot_3;
        private ScottPlot.FormsPlot plot_1;
        private ScottPlot.FormsPlot plot_2;
        private System.Windows.Forms.Button btn_Lsr;
        private System.Windows.Forms.Panel pnl_Result;
        private System.Windows.Forms.Label lbl_H3TTV;
        private System.Windows.Forms.Label lbl_H3Avg;
        private System.Windows.Forms.Label lbl_H3Max;
        private System.Windows.Forms.Label lbl_H3Min;
        private System.Windows.Forms.Label label43;
        private System.Windows.Forms.Label lbl_H1TTV;
        private System.Windows.Forms.Label lbl_H2TTV;
        private System.Windows.Forms.Label lbl_H1Avg;
        private System.Windows.Forms.Label lbl_H2Avg;
        private System.Windows.Forms.Label lbl_H1Max;
        private System.Windows.Forms.Label lbl_H2Max;
        private System.Windows.Forms.Label label30;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label label32;
        private System.Windows.Forms.Label lbl_H1Min;
        private System.Windows.Forms.Label lbl_H2Min;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label label36;
        private System.Windows.Forms.Label label37;
        private System.Windows.Forms.Label label38;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.FlowLayoutPanel pnl_Key;
    }
}


namespace SW25.MessageUI.Wait
{
    partial class VwMsgWait_Laser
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
            this.panel3 = new System.Windows.Forms.Panel();
            this.pnl_Key = new System.Windows.Forms.FlowLayoutPanel();
            this.label48 = new System.Windows.Forms.Label();
            this.pnl_Result = new System.Windows.Forms.Panel();
            this.lbl_H3PrbMax = new System.Windows.Forms.Label();
            this.lbl_H2PrbMax = new System.Windows.Forms.Label();
            this.lbl_H1PrbMax = new System.Windows.Forms.Label();
            this.label35 = new System.Windows.Forms.Label();
            this.lbl_H3PrbMin = new System.Windows.Forms.Label();
            this.lbl_H2PrbMin = new System.Windows.Forms.Label();
            this.lbl_H1PrbMin = new System.Windows.Forms.Label();
            this.label31 = new System.Windows.Forms.Label();
            this.lbl_Thk = new System.Windows.Forms.Label();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.lbl_H3Avg = new System.Windows.Forms.Label();
            this.lbl_H2Avg = new System.Windows.Forms.Label();
            this.lbl_H1Avg = new System.Windows.Forms.Label();
            this.lbl_H3Max = new System.Windows.Forms.Label();
            this.lbl_H2Max = new System.Windows.Forms.Label();
            this.lbl_H1Max = new System.Windows.Forms.Label();
            this.lbl_H3Min = new System.Windows.Forms.Label();
            this.lbl_H2Min = new System.Windows.Forms.Label();
            this.lbl_H1Min = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label39 = new System.Windows.Forms.Label();
            this.plot_3 = new ScottPlot.FormsPlot();
            this.plot_1 = new ScottPlot.FormsPlot();
            this.plot_2 = new ScottPlot.FormsPlot();
            this.lbl_H3Ttv = new System.Windows.Forms.Label();
            this.lbl_H2Ttv = new System.Windows.Forms.Label();
            this.lbl_H1Ttv = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.panel3.SuspendLayout();
            this.pnl_Result.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.White;
            this.panel3.Controls.Add(this.pnl_Key);
            this.panel3.Controls.Add(this.label48);
            this.panel3.Location = new System.Drawing.Point(1419, 10);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(450, 398);
            this.panel3.TabIndex = 382;
            // 
            // pnl_Key
            // 
            this.pnl_Key.AutoScroll = true;
            this.pnl_Key.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnl_Key.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.pnl_Key.Location = new System.Drawing.Point(0, 30);
            this.pnl_Key.Name = "pnl_Key";
            this.pnl_Key.Size = new System.Drawing.Size(450, 368);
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
            this.label48.Size = new System.Drawing.Size(450, 30);
            this.label48.TabIndex = 311;
            this.label48.Text = "LIST";
            this.label48.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Result
            // 
            this.pnl_Result.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Result.Controls.Add(this.lbl_H3Ttv);
            this.pnl_Result.Controls.Add(this.lbl_H2Ttv);
            this.pnl_Result.Controls.Add(this.lbl_H1Ttv);
            this.pnl_Result.Controls.Add(this.label13);
            this.pnl_Result.Controls.Add(this.lbl_H3PrbMax);
            this.pnl_Result.Controls.Add(this.label18);
            this.pnl_Result.Controls.Add(this.lbl_Thk);
            this.pnl_Result.Controls.Add(this.lbl_H2PrbMax);
            this.pnl_Result.Controls.Add(this.lbl_H1PrbMax);
            this.pnl_Result.Controls.Add(this.label35);
            this.pnl_Result.Controls.Add(this.lbl_H3PrbMin);
            this.pnl_Result.Controls.Add(this.lbl_H2PrbMin);
            this.pnl_Result.Controls.Add(this.lbl_H1PrbMin);
            this.pnl_Result.Controls.Add(this.label31);
            this.pnl_Result.Controls.Add(this.label17);
            this.pnl_Result.Controls.Add(this.label16);
            this.pnl_Result.Controls.Add(this.label14);
            this.pnl_Result.Controls.Add(this.lbl_H3Avg);
            this.pnl_Result.Controls.Add(this.lbl_H2Avg);
            this.pnl_Result.Controls.Add(this.lbl_H1Avg);
            this.pnl_Result.Controls.Add(this.lbl_H3Max);
            this.pnl_Result.Controls.Add(this.lbl_H2Max);
            this.pnl_Result.Controls.Add(this.lbl_H1Max);
            this.pnl_Result.Controls.Add(this.lbl_H3Min);
            this.pnl_Result.Controls.Add(this.lbl_H2Min);
            this.pnl_Result.Controls.Add(this.lbl_H1Min);
            this.pnl_Result.Controls.Add(this.label4);
            this.pnl_Result.Controls.Add(this.label3);
            this.pnl_Result.Controls.Add(this.label2);
            this.pnl_Result.Controls.Add(this.label39);
            this.pnl_Result.Location = new System.Drawing.Point(1419, 421);
            this.pnl_Result.Margin = new System.Windows.Forms.Padding(10, 10, 10, 0);
            this.pnl_Result.Name = "pnl_Result";
            this.pnl_Result.Size = new System.Drawing.Size(450, 330);
            this.pnl_Result.TabIndex = 381;
            // 
            // lbl_H3PrbMax
            // 
            this.lbl_H3PrbMax.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3PrbMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3PrbMax.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3PrbMax.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3PrbMax.Location = new System.Drawing.Point(335, 250);
            this.lbl_H3PrbMax.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3PrbMax.Name = "lbl_H3PrbMax";
            this.lbl_H3PrbMax.Size = new System.Drawing.Size(100, 30);
            this.lbl_H3PrbMax.TabIndex = 379;
            this.lbl_H3PrbMax.Text = "0.0000";
            this.lbl_H3PrbMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2PrbMax
            // 
            this.lbl_H2PrbMax.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2PrbMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2PrbMax.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2PrbMax.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2PrbMax.Location = new System.Drawing.Point(230, 250);
            this.lbl_H2PrbMax.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2PrbMax.Name = "lbl_H2PrbMax";
            this.lbl_H2PrbMax.Size = new System.Drawing.Size(100, 30);
            this.lbl_H2PrbMax.TabIndex = 378;
            this.lbl_H2PrbMax.Text = "0.0000";
            this.lbl_H2PrbMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1PrbMax
            // 
            this.lbl_H1PrbMax.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1PrbMax.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1PrbMax.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1PrbMax.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1PrbMax.Location = new System.Drawing.Point(125, 250);
            this.lbl_H1PrbMax.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1PrbMax.Name = "lbl_H1PrbMax";
            this.lbl_H1PrbMax.Size = new System.Drawing.Size(100, 30);
            this.lbl_H1PrbMax.TabIndex = 377;
            this.lbl_H1PrbMax.Text = "0.0000";
            this.lbl_H1PrbMax.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label35
            // 
            this.label35.BackColor = System.Drawing.Color.DimGray;
            this.label35.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label35.ForeColor = System.Drawing.Color.White;
            this.label35.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label35.Location = new System.Drawing.Point(10, 250);
            this.label35.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label35.Name = "label35";
            this.label35.Size = new System.Drawing.Size(110, 30);
            this.label35.TabIndex = 376;
            this.label35.Text = "Probe Max";
            this.label35.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H3PrbMin
            // 
            this.lbl_H3PrbMin.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3PrbMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3PrbMin.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3PrbMin.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3PrbMin.Location = new System.Drawing.Point(335, 215);
            this.lbl_H3PrbMin.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3PrbMin.Name = "lbl_H3PrbMin";
            this.lbl_H3PrbMin.Size = new System.Drawing.Size(100, 30);
            this.lbl_H3PrbMin.TabIndex = 375;
            this.lbl_H3PrbMin.Text = "0.0000";
            this.lbl_H3PrbMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2PrbMin
            // 
            this.lbl_H2PrbMin.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2PrbMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2PrbMin.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2PrbMin.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2PrbMin.Location = new System.Drawing.Point(230, 215);
            this.lbl_H2PrbMin.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2PrbMin.Name = "lbl_H2PrbMin";
            this.lbl_H2PrbMin.Size = new System.Drawing.Size(100, 30);
            this.lbl_H2PrbMin.TabIndex = 374;
            this.lbl_H2PrbMin.Text = "0.0000";
            this.lbl_H2PrbMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1PrbMin
            // 
            this.lbl_H1PrbMin.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1PrbMin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1PrbMin.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1PrbMin.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1PrbMin.Location = new System.Drawing.Point(125, 215);
            this.lbl_H1PrbMin.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1PrbMin.Name = "lbl_H1PrbMin";
            this.lbl_H1PrbMin.Size = new System.Drawing.Size(100, 30);
            this.lbl_H1PrbMin.TabIndex = 373;
            this.lbl_H1PrbMin.Text = "0.0000";
            this.lbl_H1PrbMin.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label31
            // 
            this.label31.BackColor = System.Drawing.Color.DimGray;
            this.label31.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label31.ForeColor = System.Drawing.Color.White;
            this.label31.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label31.Location = new System.Drawing.Point(10, 215);
            this.label31.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label31.Name = "label31";
            this.label31.Size = new System.Drawing.Size(110, 30);
            this.label31.TabIndex = 372;
            this.label31.Text = "Probe Min";
            this.label31.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_Thk
            // 
            this.lbl_Thk.BackColor = System.Drawing.Color.LightGray;
            this.lbl_Thk.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_Thk.ForeColor = System.Drawing.Color.Black;
            this.lbl_Thk.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_Thk.Location = new System.Drawing.Point(125, 285);
            this.lbl_Thk.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_Thk.Name = "lbl_Thk";
            this.lbl_Thk.Size = new System.Drawing.Size(310, 30);
            this.lbl_Thk.TabIndex = 369;
            this.lbl_Thk.Text = "0.0000";
            this.lbl_Thk.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label18
            // 
            this.label18.BackColor = System.Drawing.Color.DimGray;
            this.label18.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label18.ForeColor = System.Drawing.Color.White;
            this.label18.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label18.Location = new System.Drawing.Point(10, 285);
            this.label18.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(110, 30);
            this.label18.TabIndex = 368;
            this.label18.Text = "Thickness";
            this.label18.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label17
            // 
            this.label17.BackColor = System.Drawing.Color.DimGray;
            this.label17.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label17.ForeColor = System.Drawing.Color.White;
            this.label17.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label17.Location = new System.Drawing.Point(335, 40);
            this.label17.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(100, 30);
            this.label17.TabIndex = 367;
            this.label17.Text = "Head #3";
            this.label17.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.DimGray;
            this.label16.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label16.Location = new System.Drawing.Point(230, 40);
            this.label16.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(100, 30);
            this.label16.TabIndex = 366;
            this.label16.Text = "Head #2";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.DimGray;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.White;
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(125, 40);
            this.label14.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(100, 30);
            this.label14.TabIndex = 365;
            this.label14.Text = "Head #1";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H3Avg
            // 
            this.lbl_H3Avg.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3Avg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3Avg.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3Avg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3Avg.Location = new System.Drawing.Point(335, 145);
            this.lbl_H3Avg.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3Avg.Name = "lbl_H3Avg";
            this.lbl_H3Avg.Size = new System.Drawing.Size(100, 30);
            this.lbl_H3Avg.TabIndex = 364;
            this.lbl_H3Avg.Text = "0.0000";
            this.lbl_H3Avg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2Avg
            // 
            this.lbl_H2Avg.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2Avg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2Avg.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2Avg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2Avg.Location = new System.Drawing.Point(230, 145);
            this.lbl_H2Avg.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2Avg.Name = "lbl_H2Avg";
            this.lbl_H2Avg.Size = new System.Drawing.Size(100, 30);
            this.lbl_H2Avg.TabIndex = 363;
            this.lbl_H2Avg.Text = "0.0000";
            this.lbl_H2Avg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1Avg
            // 
            this.lbl_H1Avg.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1Avg.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1Avg.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1Avg.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1Avg.Location = new System.Drawing.Point(125, 145);
            this.lbl_H1Avg.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1Avg.Name = "lbl_H1Avg";
            this.lbl_H1Avg.Size = new System.Drawing.Size(100, 30);
            this.lbl_H1Avg.TabIndex = 362;
            this.lbl_H1Avg.Text = "0.0000";
            this.lbl_H1Avg.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H3Max
            // 
            this.lbl_H3Max.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3Max.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3Max.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3Max.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3Max.Location = new System.Drawing.Point(335, 110);
            this.lbl_H3Max.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3Max.Name = "lbl_H3Max";
            this.lbl_H3Max.Size = new System.Drawing.Size(100, 30);
            this.lbl_H3Max.TabIndex = 361;
            this.lbl_H3Max.Text = "0.0000";
            this.lbl_H3Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2Max
            // 
            this.lbl_H2Max.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2Max.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2Max.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2Max.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2Max.Location = new System.Drawing.Point(230, 110);
            this.lbl_H2Max.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2Max.Name = "lbl_H2Max";
            this.lbl_H2Max.Size = new System.Drawing.Size(100, 30);
            this.lbl_H2Max.TabIndex = 360;
            this.lbl_H2Max.Text = "0.0000";
            this.lbl_H2Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1Max
            // 
            this.lbl_H1Max.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1Max.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1Max.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1Max.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1Max.Location = new System.Drawing.Point(125, 110);
            this.lbl_H1Max.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1Max.Name = "lbl_H1Max";
            this.lbl_H1Max.Size = new System.Drawing.Size(100, 30);
            this.lbl_H1Max.TabIndex = 359;
            this.lbl_H1Max.Text = "0.0000";
            this.lbl_H1Max.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H3Min
            // 
            this.lbl_H3Min.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3Min.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3Min.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3Min.Location = new System.Drawing.Point(335, 75);
            this.lbl_H3Min.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3Min.Name = "lbl_H3Min";
            this.lbl_H3Min.Size = new System.Drawing.Size(100, 30);
            this.lbl_H3Min.TabIndex = 358;
            this.lbl_H3Min.Text = "0.0000";
            this.lbl_H3Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2Min
            // 
            this.lbl_H2Min.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2Min.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2Min.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2Min.Location = new System.Drawing.Point(230, 75);
            this.lbl_H2Min.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2Min.Name = "lbl_H2Min";
            this.lbl_H2Min.Size = new System.Drawing.Size(100, 30);
            this.lbl_H2Min.TabIndex = 357;
            this.lbl_H2Min.Text = "0.0000";
            this.lbl_H2Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1Min
            // 
            this.lbl_H1Min.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1Min.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1Min.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1Min.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1Min.Location = new System.Drawing.Point(125, 75);
            this.lbl_H1Min.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1Min.Name = "lbl_H1Min";
            this.lbl_H1Min.Size = new System.Drawing.Size(100, 30);
            this.lbl_H1Min.TabIndex = 356;
            this.lbl_H1Min.Text = "0.0000";
            this.lbl_H1Min.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DimGray;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.White;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(10, 145);
            this.label4.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(110, 30);
            this.label4.TabIndex = 355;
            this.label4.Text = "Avg";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(10, 110);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(110, 30);
            this.label3.TabIndex = 354;
            this.label3.Text = "Max";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(10, 75);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(110, 30);
            this.label2.TabIndex = 353;
            this.label2.Text = "Min";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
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
            this.label39.Size = new System.Drawing.Size(450, 30);
            this.label39.TabIndex = 312;
            this.label39.Text = "RESULT";
            this.label39.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // plot_3
            // 
            this.plot_3.BackColor = System.Drawing.Color.White;
            this.plot_3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plot_3.Location = new System.Drawing.Point(10, 640);
            this.plot_3.Margin = new System.Windows.Forms.Padding(0, 113, 0, 0);
            this.plot_3.Name = "plot_3";
            this.plot_3.Size = new System.Drawing.Size(1400, 320);
            this.plot_3.TabIndex = 380;
            // 
            // plot_1
            // 
            this.plot_1.BackColor = System.Drawing.Color.White;
            this.plot_1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plot_1.Location = new System.Drawing.Point(10, 10);
            this.plot_1.Margin = new System.Windows.Forms.Padding(0, 64, 0, 0);
            this.plot_1.Name = "plot_1";
            this.plot_1.Size = new System.Drawing.Size(1400, 320);
            this.plot_1.TabIndex = 378;
            // 
            // plot_2
            // 
            this.plot_2.BackColor = System.Drawing.Color.White;
            this.plot_2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.plot_2.Location = new System.Drawing.Point(10, 329);
            this.plot_2.Margin = new System.Windows.Forms.Padding(0, 85, 0, 0);
            this.plot_2.Name = "plot_2";
            this.plot_2.Size = new System.Drawing.Size(1400, 320);
            this.plot_2.TabIndex = 379;
            // 
            // lbl_H3Ttv
            // 
            this.lbl_H3Ttv.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H3Ttv.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H3Ttv.ForeColor = System.Drawing.Color.Black;
            this.lbl_H3Ttv.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H3Ttv.Location = new System.Drawing.Point(335, 180);
            this.lbl_H3Ttv.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H3Ttv.Name = "lbl_H3Ttv";
            this.lbl_H3Ttv.Size = new System.Drawing.Size(100, 30);
            this.lbl_H3Ttv.TabIndex = 383;
            this.lbl_H3Ttv.Text = "0.0000";
            this.lbl_H3Ttv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H2Ttv
            // 
            this.lbl_H2Ttv.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H2Ttv.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H2Ttv.ForeColor = System.Drawing.Color.Black;
            this.lbl_H2Ttv.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H2Ttv.Location = new System.Drawing.Point(230, 180);
            this.lbl_H2Ttv.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H2Ttv.Name = "lbl_H2Ttv";
            this.lbl_H2Ttv.Size = new System.Drawing.Size(100, 30);
            this.lbl_H2Ttv.TabIndex = 382;
            this.lbl_H2Ttv.Text = "0.0000";
            this.lbl_H2Ttv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lbl_H1Ttv
            // 
            this.lbl_H1Ttv.BackColor = System.Drawing.Color.LightGray;
            this.lbl_H1Ttv.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lbl_H1Ttv.ForeColor = System.Drawing.Color.Black;
            this.lbl_H1Ttv.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lbl_H1Ttv.Location = new System.Drawing.Point(125, 180);
            this.lbl_H1Ttv.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.lbl_H1Ttv.Name = "lbl_H1Ttv";
            this.lbl_H1Ttv.Size = new System.Drawing.Size(100, 30);
            this.lbl_H1Ttv.TabIndex = 381;
            this.lbl_H1Ttv.Text = "0.0000";
            this.lbl_H1Ttv.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.DimGray;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.White;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(10, 180);
            this.label13.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(110, 30);
            this.label13.TabIndex = 380;
            this.label13.Text = "TTV";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // VwMsgWait_Laser
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.LightGray;
            this.Controls.Add(this.panel3);
            this.Controls.Add(this.pnl_Result);
            this.Controls.Add(this.plot_3);
            this.Controls.Add(this.plot_1);
            this.Controls.Add(this.plot_2);
            this.DoubleBuffered = true;
            this.Name = "VwMsgWait_Laser";
            this.Size = new System.Drawing.Size(1880, 970);
            this.panel3.ResumeLayout(false);
            this.pnl_Result.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.FlowLayoutPanel pnl_Key;
        private System.Windows.Forms.Label label48;
        private System.Windows.Forms.Panel pnl_Result;
        private System.Windows.Forms.Label lbl_H3PrbMax;
        private System.Windows.Forms.Label lbl_H2PrbMax;
        private System.Windows.Forms.Label lbl_H1PrbMax;
        private System.Windows.Forms.Label label35;
        private System.Windows.Forms.Label lbl_H3PrbMin;
        private System.Windows.Forms.Label lbl_H2PrbMin;
        private System.Windows.Forms.Label lbl_H1PrbMin;
        private System.Windows.Forms.Label label31;
        private System.Windows.Forms.Label lbl_Thk;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label lbl_H3Avg;
        private System.Windows.Forms.Label lbl_H2Avg;
        private System.Windows.Forms.Label lbl_H1Avg;
        private System.Windows.Forms.Label lbl_H3Max;
        private System.Windows.Forms.Label lbl_H2Max;
        private System.Windows.Forms.Label lbl_H1Max;
        private System.Windows.Forms.Label lbl_H3Min;
        private System.Windows.Forms.Label lbl_H2Min;
        private System.Windows.Forms.Label lbl_H1Min;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label39;
        private ScottPlot.FormsPlot plot_3;
        private ScottPlot.FormsPlot plot_1;
        private ScottPlot.FormsPlot plot_2;
        private System.Windows.Forms.Label lbl_H3Ttv;
        private System.Windows.Forms.Label lbl_H2Ttv;
        private System.Windows.Forms.Label lbl_H1Ttv;
        private System.Windows.Forms.Label label13;
    }
}

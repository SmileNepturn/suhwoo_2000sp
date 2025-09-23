
namespace SW25.GUI.OptionUI
{
    partial class VwOption_Level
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
            this.pnl_AutoLevel = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.flowLayoutPanel1 = new System.Windows.Forms.FlowLayoutPanel();
            this.flowLayoutPanel2 = new System.Windows.Forms.FlowLayoutPanel();
            this.cmb_MainSetting = new System.Windows.Forms.ComboBox();
            this.cmb_MainExit = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_MainManual = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.cmb_SetSpc = new System.Windows.Forms.ComboBox();
            this.label4 = new System.Windows.Forms.Label();
            this.cmb_SetPad = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.cmb_SetRcp = new System.Windows.Forms.ComboBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.cmb_SetOpt = new System.Windows.Forms.ComboBox();
            this.label8 = new System.Windows.Forms.Label();
            this.cmb_SetErr = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmb_SetPos = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.cmb_SetTbl = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.cmb_SetTol = new System.Windows.Forms.ComboBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmb_SetIo = new System.Windows.Forms.ComboBox();
            this.label14 = new System.Windows.Forms.Label();
            this.pnl_Base.SuspendLayout();
            this.pnl_AutoLevel.SuspendLayout();
            this.flowLayoutPanel1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnl_Base
            // 
            this.pnl_Base.BackColor = System.Drawing.Color.Transparent;
            this.pnl_Base.Controls.Add(this.pnl_AutoLevel);
            this.pnl_Base.Location = new System.Drawing.Point(0, 0);
            this.pnl_Base.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_Base.Name = "pnl_Base";
            this.pnl_Base.Size = new System.Drawing.Size(540, 900);
            this.pnl_Base.TabIndex = 0;
            // 
            // pnl_AutoLevel
            // 
            this.pnl_AutoLevel.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_AutoLevel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnl_AutoLevel.Controls.Add(this.cmb_MainManual);
            this.pnl_AutoLevel.Controls.Add(this.label3);
            this.pnl_AutoLevel.Controls.Add(this.cmb_MainExit);
            this.pnl_AutoLevel.Controls.Add(this.label2);
            this.pnl_AutoLevel.Controls.Add(this.cmb_MainSetting);
            this.pnl_AutoLevel.Controls.Add(this.label1);
            this.pnl_AutoLevel.Controls.Add(this.label12);
            this.pnl_AutoLevel.Location = new System.Drawing.Point(0, 0);
            this.pnl_AutoLevel.Margin = new System.Windows.Forms.Padding(0);
            this.pnl_AutoLevel.Name = "pnl_AutoLevel";
            this.pnl_AutoLevel.Size = new System.Drawing.Size(540, 200);
            this.pnl_AutoLevel.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.DimGray;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(10, 40);
            this.label1.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label1.Size = new System.Drawing.Size(230, 40);
            this.label1.TabIndex = 312;
            this.label1.Text = "SETTING Button";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.Transparent;
            this.label12.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.Black;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(10, 10);
            this.label12.Name = "label12";
            this.label12.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label12.Size = new System.Drawing.Size(450, 30);
            this.label12.TabIndex = 310;
            this.label12.Text = "Main";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // flowLayoutPanel1
            // 
            this.flowLayoutPanel1.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel1.Controls.Add(this.panel1);
            this.flowLayoutPanel1.Location = new System.Drawing.Point(560, 0);
            this.flowLayoutPanel1.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.flowLayoutPanel1.Name = "flowLayoutPanel1";
            this.flowLayoutPanel1.Size = new System.Drawing.Size(540, 900);
            this.flowLayoutPanel1.TabIndex = 1;
            // 
            // flowLayoutPanel2
            // 
            this.flowLayoutPanel2.BackColor = System.Drawing.Color.Transparent;
            this.flowLayoutPanel2.Location = new System.Drawing.Point(1120, 0);
            this.flowLayoutPanel2.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.flowLayoutPanel2.Name = "flowLayoutPanel2";
            this.flowLayoutPanel2.Size = new System.Drawing.Size(540, 900);
            this.flowLayoutPanel2.TabIndex = 2;
            // 
            // cmb_MainSetting
            // 
            this.cmb_MainSetting.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_MainSetting.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_MainSetting.FormattingEnabled = true;
            this.cmb_MainSetting.Location = new System.Drawing.Point(250, 40);
            this.cmb_MainSetting.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_MainSetting.Name = "cmb_MainSetting";
            this.cmb_MainSetting.Size = new System.Drawing.Size(275, 40);
            this.cmb_MainSetting.TabIndex = 329;
            // 
            // cmb_MainExit
            // 
            this.cmb_MainExit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_MainExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_MainExit.FormattingEnabled = true;
            this.cmb_MainExit.Location = new System.Drawing.Point(250, 90);
            this.cmb_MainExit.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_MainExit.Name = "cmb_MainExit";
            this.cmb_MainExit.Size = new System.Drawing.Size(275, 40);
            this.cmb_MainExit.TabIndex = 331;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.DimGray;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(10, 90);
            this.label2.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(230, 40);
            this.label2.TabIndex = 330;
            this.label2.Text = "EXIT Button";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_MainManual
            // 
            this.cmb_MainManual.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_MainManual.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_MainManual.FormattingEnabled = true;
            this.cmb_MainManual.Location = new System.Drawing.Point(250, 140);
            this.cmb_MainManual.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_MainManual.Name = "cmb_MainManual";
            this.cmb_MainManual.Size = new System.Drawing.Size(275, 40);
            this.cmb_MainManual.TabIndex = 333;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.Transparent;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.DimGray;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(10, 140);
            this.label3.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label3.Size = new System.Drawing.Size(230, 40);
            this.label3.TabIndex = 332;
            this.label3.Text = "MANUAL Tab";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel1.Controls.Add(this.cmb_SetIo);
            this.panel1.Controls.Add(this.label14);
            this.panel1.Controls.Add(this.cmb_SetTol);
            this.panel1.Controls.Add(this.label13);
            this.panel1.Controls.Add(this.cmb_SetTbl);
            this.panel1.Controls.Add(this.label11);
            this.panel1.Controls.Add(this.cmb_SetPos);
            this.panel1.Controls.Add(this.label10);
            this.panel1.Controls.Add(this.cmb_SetErr);
            this.panel1.Controls.Add(this.label9);
            this.panel1.Controls.Add(this.cmb_SetOpt);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.cmb_SetSpc);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.cmb_SetPad);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.cmb_SetRcp);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label7);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(540, 500);
            this.panel1.TabIndex = 1;
            // 
            // cmb_SetSpc
            // 
            this.cmb_SetSpc.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetSpc.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetSpc.FormattingEnabled = true;
            this.cmb_SetSpc.Location = new System.Drawing.Point(250, 140);
            this.cmb_SetSpc.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetSpc.Name = "cmb_SetSpc";
            this.cmb_SetSpc.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetSpc.TabIndex = 333;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.DimGray;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(10, 140);
            this.label4.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label4.Size = new System.Drawing.Size(230, 40);
            this.label4.TabIndex = 332;
            this.label4.Text = "SPC Button";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_SetPad
            // 
            this.cmb_SetPad.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetPad.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetPad.FormattingEnabled = true;
            this.cmb_SetPad.Location = new System.Drawing.Point(250, 90);
            this.cmb_SetPad.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetPad.Name = "cmb_SetPad";
            this.cmb_SetPad.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetPad.TabIndex = 331;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Transparent;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.DimGray;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(10, 90);
            this.label5.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label5.Size = new System.Drawing.Size(230, 40);
            this.label5.TabIndex = 330;
            this.label5.Text = "PAD Button";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_SetRcp
            // 
            this.cmb_SetRcp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetRcp.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetRcp.FormattingEnabled = true;
            this.cmb_SetRcp.Location = new System.Drawing.Point(250, 40);
            this.cmb_SetRcp.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetRcp.Name = "cmb_SetRcp";
            this.cmb_SetRcp.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetRcp.TabIndex = 329;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.Transparent;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.DimGray;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(10, 40);
            this.label6.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label6.Size = new System.Drawing.Size(230, 40);
            this.label6.TabIndex = 312;
            this.label6.Text = "RECIPE Button";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.Transparent;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(10, 10);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label7.Size = new System.Drawing.Size(450, 30);
            this.label7.TabIndex = 310;
            this.label7.Text = "Setting";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // cmb_SetOpt
            // 
            this.cmb_SetOpt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetOpt.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetOpt.FormattingEnabled = true;
            this.cmb_SetOpt.Location = new System.Drawing.Point(250, 190);
            this.cmb_SetOpt.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetOpt.Name = "cmb_SetOpt";
            this.cmb_SetOpt.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetOpt.TabIndex = 335;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.DimGray;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(10, 190);
            this.label8.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label8.Size = new System.Drawing.Size(230, 40);
            this.label8.TabIndex = 334;
            this.label8.Text = "OPTION Button";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_SetErr
            // 
            this.cmb_SetErr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetErr.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetErr.FormattingEnabled = true;
            this.cmb_SetErr.Location = new System.Drawing.Point(250, 240);
            this.cmb_SetErr.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetErr.Name = "cmb_SetErr";
            this.cmb_SetErr.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetErr.TabIndex = 337;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.Transparent;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.DimGray;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(10, 240);
            this.label9.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label9.Size = new System.Drawing.Size(230, 40);
            this.label9.TabIndex = 336;
            this.label9.Text = "ERROR Button";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_SetPos
            // 
            this.cmb_SetPos.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetPos.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetPos.FormattingEnabled = true;
            this.cmb_SetPos.Location = new System.Drawing.Point(250, 290);
            this.cmb_SetPos.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetPos.Name = "cmb_SetPos";
            this.cmb_SetPos.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetPos.TabIndex = 339;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Transparent;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.DimGray;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(10, 290);
            this.label10.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label10.Size = new System.Drawing.Size(230, 40);
            this.label10.TabIndex = 338;
            this.label10.Text = "POSITION Button";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_SetTbl
            // 
            this.cmb_SetTbl.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetTbl.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetTbl.FormattingEnabled = true;
            this.cmb_SetTbl.Location = new System.Drawing.Point(250, 340);
            this.cmb_SetTbl.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetTbl.Name = "cmb_SetTbl";
            this.cmb_SetTbl.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetTbl.TabIndex = 341;
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.Color.Transparent;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label11.ForeColor = System.Drawing.Color.DimGray;
            this.label11.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label11.Location = new System.Drawing.Point(10, 340);
            this.label11.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label11.Name = "label11";
            this.label11.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label11.Size = new System.Drawing.Size(230, 40);
            this.label11.TabIndex = 340;
            this.label11.Text = "TABLE Button";
            this.label11.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_SetTol
            // 
            this.cmb_SetTol.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetTol.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetTol.FormattingEnabled = true;
            this.cmb_SetTol.Location = new System.Drawing.Point(250, 390);
            this.cmb_SetTol.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetTol.Name = "cmb_SetTol";
            this.cmb_SetTol.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetTol.TabIndex = 343;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.Transparent;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.DimGray;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(10, 390);
            this.label13.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label13.Name = "label13";
            this.label13.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label13.Size = new System.Drawing.Size(230, 40);
            this.label13.TabIndex = 342;
            this.label13.Text = "TOOLS Button";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmb_SetIo
            // 
            this.cmb_SetIo.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_SetIo.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_SetIo.FormattingEnabled = true;
            this.cmb_SetIo.Location = new System.Drawing.Point(250, 440);
            this.cmb_SetIo.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_SetIo.Name = "cmb_SetIo";
            this.cmb_SetIo.Size = new System.Drawing.Size(275, 40);
            this.cmb_SetIo.TabIndex = 345;
            // 
            // label14
            // 
            this.label14.BackColor = System.Drawing.Color.Transparent;
            this.label14.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label14.ForeColor = System.Drawing.Color.DimGray;
            this.label14.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label14.Location = new System.Drawing.Point(10, 440);
            this.label14.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.label14.Name = "label14";
            this.label14.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.label14.Size = new System.Drawing.Size(230, 40);
            this.label14.TabIndex = 344;
            this.label14.Text = "IO Button";
            this.label14.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // VwSett_OptLv
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.flowLayoutPanel2);
            this.Controls.Add(this.flowLayoutPanel1);
            this.Controls.Add(this.pnl_Base);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSett_OptLv";
            this.Size = new System.Drawing.Size(1660, 900);
            this.pnl_Base.ResumeLayout(false);
            this.pnl_AutoLevel.ResumeLayout(false);
            this.flowLayoutPanel1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel pnl_Base;
        private System.Windows.Forms.Panel pnl_AutoLevel;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel2;
        private System.Windows.Forms.ComboBox cmb_MainExit;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_MainSetting;
        private System.Windows.Forms.ComboBox cmb_MainManual;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ComboBox cmb_SetSpc;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_SetPad;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmb_SetRcp;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmb_SetIo;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.ComboBox cmb_SetTol;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.ComboBox cmb_SetTbl;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.ComboBox cmb_SetPos;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.ComboBox cmb_SetErr;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmb_SetOpt;
        private System.Windows.Forms.Label label8;
    }
}

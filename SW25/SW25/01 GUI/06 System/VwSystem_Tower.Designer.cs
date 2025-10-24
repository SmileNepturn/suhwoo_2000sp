
namespace SW25.GUI
{
    partial class VwSystem_Tower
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
            this.panel8 = new System.Windows.Forms.Panel();
            this.cmb_BInit = new System.Windows.Forms.ComboBox();
            this.cmb_GInit = new System.Windows.Forms.ComboBox();
            this.cmb_YInit = new System.Windows.Forms.ComboBox();
            this.cmb_RInit = new System.Windows.Forms.ComboBox();
            this.cmb_BStop = new System.Windows.Forms.ComboBox();
            this.cmb_GStop = new System.Windows.Forms.ComboBox();
            this.cmb_YStop = new System.Windows.Forms.ComboBox();
            this.cmb_RStop = new System.Windows.Forms.ComboBox();
            this.cmb_BErr = new System.Windows.Forms.ComboBox();
            this.cmb_GErr = new System.Windows.Forms.ComboBox();
            this.cmb_YErr = new System.Windows.Forms.ComboBox();
            this.cmb_RErr = new System.Windows.Forms.ComboBox();
            this.cmb_BMan = new System.Windows.Forms.ComboBox();
            this.cmb_GMan = new System.Windows.Forms.ComboBox();
            this.cmb_YMan = new System.Windows.Forms.ComboBox();
            this.cmb_RMan = new System.Windows.Forms.ComboBox();
            this.cmb_BAuto = new System.Windows.Forms.ComboBox();
            this.cmb_GAuto = new System.Windows.Forms.ComboBox();
            this.cmb_YAuto = new System.Windows.Forms.ComboBox();
            this.cmb_RAuto = new System.Windows.Forms.ComboBox();
            this.cmb_BIdle = new System.Windows.Forms.ComboBox();
            this.label9 = new System.Windows.Forms.Label();
            this.cmb_GIdle = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.cmb_YIdle = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cmb_RIdle = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.pnl_Test = new System.Windows.Forms.Panel();
            this.btn_Stop = new System.Windows.Forms.Button();
            this.btn_Test = new System.Windows.Forms.Button();
            this.cmb_Stat = new System.Windows.Forms.ComboBox();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.panel8.SuspendLayout();
            this.pnl_Test.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel8
            // 
            this.panel8.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel8.Controls.Add(this.cmb_BInit);
            this.panel8.Controls.Add(this.cmb_GInit);
            this.panel8.Controls.Add(this.cmb_YInit);
            this.panel8.Controls.Add(this.cmb_RInit);
            this.panel8.Controls.Add(this.cmb_BStop);
            this.panel8.Controls.Add(this.cmb_GStop);
            this.panel8.Controls.Add(this.cmb_YStop);
            this.panel8.Controls.Add(this.cmb_RStop);
            this.panel8.Controls.Add(this.cmb_BErr);
            this.panel8.Controls.Add(this.cmb_GErr);
            this.panel8.Controls.Add(this.cmb_YErr);
            this.panel8.Controls.Add(this.cmb_RErr);
            this.panel8.Controls.Add(this.cmb_BMan);
            this.panel8.Controls.Add(this.cmb_GMan);
            this.panel8.Controls.Add(this.cmb_YMan);
            this.panel8.Controls.Add(this.cmb_RMan);
            this.panel8.Controls.Add(this.cmb_BAuto);
            this.panel8.Controls.Add(this.cmb_GAuto);
            this.panel8.Controls.Add(this.cmb_YAuto);
            this.panel8.Controls.Add(this.cmb_RAuto);
            this.panel8.Controls.Add(this.cmb_BIdle);
            this.panel8.Controls.Add(this.label9);
            this.panel8.Controls.Add(this.cmb_GIdle);
            this.panel8.Controls.Add(this.label7);
            this.panel8.Controls.Add(this.cmb_YIdle);
            this.panel8.Controls.Add(this.label1);
            this.panel8.Controls.Add(this.cmb_RIdle);
            this.panel8.Controls.Add(this.label10);
            this.panel8.Controls.Add(this.label8);
            this.panel8.Controls.Add(this.label4);
            this.panel8.Controls.Add(this.label13);
            this.panel8.Controls.Add(this.label6);
            this.panel8.Controls.Add(this.label5);
            this.panel8.Controls.Add(this.label3);
            this.panel8.Controls.Add(this.label2);
            this.panel8.Location = new System.Drawing.Point(10, 10);
            this.panel8.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.panel8.Name = "panel8";
            this.panel8.Size = new System.Drawing.Size(1195, 445);
            this.panel8.TabIndex = 329;
            // 
            // cmb_BInit
            // 
            this.cmb_BInit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_BInit.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_BInit.FormattingEnabled = true;
            this.cmb_BInit.Items.AddRange(new object[] {
            "OFF",
            "BUZZER 1",
            "BUZZER 2",
            "BUZZER 3"});
            this.cmb_BInit.Location = new System.Drawing.Point(925, 390);
            this.cmb_BInit.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_BInit.Name = "cmb_BInit";
            this.cmb_BInit.Size = new System.Drawing.Size(250, 40);
            this.cmb_BInit.TabIndex = 421;
            // 
            // cmb_GInit
            // 
            this.cmb_GInit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_GInit.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_GInit.FormattingEnabled = true;
            this.cmb_GInit.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_GInit.Location = new System.Drawing.Point(670, 390);
            this.cmb_GInit.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_GInit.Name = "cmb_GInit";
            this.cmb_GInit.Size = new System.Drawing.Size(250, 40);
            this.cmb_GInit.TabIndex = 420;
            // 
            // cmb_YInit
            // 
            this.cmb_YInit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_YInit.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_YInit.FormattingEnabled = true;
            this.cmb_YInit.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_YInit.Location = new System.Drawing.Point(415, 390);
            this.cmb_YInit.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_YInit.Name = "cmb_YInit";
            this.cmb_YInit.Size = new System.Drawing.Size(250, 40);
            this.cmb_YInit.TabIndex = 419;
            // 
            // cmb_RInit
            // 
            this.cmb_RInit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_RInit.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_RInit.FormattingEnabled = true;
            this.cmb_RInit.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_RInit.Location = new System.Drawing.Point(160, 390);
            this.cmb_RInit.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_RInit.Name = "cmb_RInit";
            this.cmb_RInit.Size = new System.Drawing.Size(250, 40);
            this.cmb_RInit.TabIndex = 418;
            // 
            // cmb_BStop
            // 
            this.cmb_BStop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_BStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_BStop.FormattingEnabled = true;
            this.cmb_BStop.Items.AddRange(new object[] {
            "OFF",
            "BUZZER 1",
            "BUZZER 2",
            "BUZZER 3"});
            this.cmb_BStop.Location = new System.Drawing.Point(925, 330);
            this.cmb_BStop.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_BStop.Name = "cmb_BStop";
            this.cmb_BStop.Size = new System.Drawing.Size(250, 40);
            this.cmb_BStop.TabIndex = 417;
            // 
            // cmb_GStop
            // 
            this.cmb_GStop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_GStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_GStop.FormattingEnabled = true;
            this.cmb_GStop.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_GStop.Location = new System.Drawing.Point(670, 330);
            this.cmb_GStop.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_GStop.Name = "cmb_GStop";
            this.cmb_GStop.Size = new System.Drawing.Size(250, 40);
            this.cmb_GStop.TabIndex = 416;
            // 
            // cmb_YStop
            // 
            this.cmb_YStop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_YStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_YStop.FormattingEnabled = true;
            this.cmb_YStop.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_YStop.Location = new System.Drawing.Point(415, 330);
            this.cmb_YStop.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_YStop.Name = "cmb_YStop";
            this.cmb_YStop.Size = new System.Drawing.Size(250, 40);
            this.cmb_YStop.TabIndex = 415;
            // 
            // cmb_RStop
            // 
            this.cmb_RStop.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_RStop.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_RStop.FormattingEnabled = true;
            this.cmb_RStop.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_RStop.Location = new System.Drawing.Point(160, 330);
            this.cmb_RStop.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_RStop.Name = "cmb_RStop";
            this.cmb_RStop.Size = new System.Drawing.Size(250, 40);
            this.cmb_RStop.TabIndex = 414;
            // 
            // cmb_BErr
            // 
            this.cmb_BErr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_BErr.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_BErr.FormattingEnabled = true;
            this.cmb_BErr.Items.AddRange(new object[] {
            "OFF",
            "BUZZER 1",
            "BUZZER 2",
            "BUZZER 3"});
            this.cmb_BErr.Location = new System.Drawing.Point(925, 270);
            this.cmb_BErr.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_BErr.Name = "cmb_BErr";
            this.cmb_BErr.Size = new System.Drawing.Size(250, 40);
            this.cmb_BErr.TabIndex = 413;
            // 
            // cmb_GErr
            // 
            this.cmb_GErr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_GErr.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_GErr.FormattingEnabled = true;
            this.cmb_GErr.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_GErr.Location = new System.Drawing.Point(670, 270);
            this.cmb_GErr.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_GErr.Name = "cmb_GErr";
            this.cmb_GErr.Size = new System.Drawing.Size(250, 40);
            this.cmb_GErr.TabIndex = 412;
            // 
            // cmb_YErr
            // 
            this.cmb_YErr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_YErr.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_YErr.FormattingEnabled = true;
            this.cmb_YErr.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_YErr.Location = new System.Drawing.Point(415, 270);
            this.cmb_YErr.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_YErr.Name = "cmb_YErr";
            this.cmb_YErr.Size = new System.Drawing.Size(250, 40);
            this.cmb_YErr.TabIndex = 411;
            // 
            // cmb_RErr
            // 
            this.cmb_RErr.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_RErr.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_RErr.FormattingEnabled = true;
            this.cmb_RErr.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_RErr.Location = new System.Drawing.Point(160, 270);
            this.cmb_RErr.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_RErr.Name = "cmb_RErr";
            this.cmb_RErr.Size = new System.Drawing.Size(250, 40);
            this.cmb_RErr.TabIndex = 410;
            // 
            // cmb_BMan
            // 
            this.cmb_BMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_BMan.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_BMan.FormattingEnabled = true;
            this.cmb_BMan.Items.AddRange(new object[] {
            "OFF",
            "BUZZER 1",
            "BUZZER 2",
            "BUZZER 3"});
            this.cmb_BMan.Location = new System.Drawing.Point(925, 210);
            this.cmb_BMan.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_BMan.Name = "cmb_BMan";
            this.cmb_BMan.Size = new System.Drawing.Size(250, 40);
            this.cmb_BMan.TabIndex = 409;
            // 
            // cmb_GMan
            // 
            this.cmb_GMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_GMan.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_GMan.FormattingEnabled = true;
            this.cmb_GMan.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_GMan.Location = new System.Drawing.Point(670, 210);
            this.cmb_GMan.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_GMan.Name = "cmb_GMan";
            this.cmb_GMan.Size = new System.Drawing.Size(250, 40);
            this.cmb_GMan.TabIndex = 408;
            // 
            // cmb_YMan
            // 
            this.cmb_YMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_YMan.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_YMan.FormattingEnabled = true;
            this.cmb_YMan.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_YMan.Location = new System.Drawing.Point(415, 210);
            this.cmb_YMan.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_YMan.Name = "cmb_YMan";
            this.cmb_YMan.Size = new System.Drawing.Size(250, 40);
            this.cmb_YMan.TabIndex = 407;
            // 
            // cmb_RMan
            // 
            this.cmb_RMan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_RMan.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_RMan.FormattingEnabled = true;
            this.cmb_RMan.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_RMan.Location = new System.Drawing.Point(160, 210);
            this.cmb_RMan.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_RMan.Name = "cmb_RMan";
            this.cmb_RMan.Size = new System.Drawing.Size(250, 40);
            this.cmb_RMan.TabIndex = 406;
            // 
            // cmb_BAuto
            // 
            this.cmb_BAuto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_BAuto.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_BAuto.FormattingEnabled = true;
            this.cmb_BAuto.Items.AddRange(new object[] {
            "OFF",
            "BUZZER 1",
            "BUZZER 2",
            "BUZZER 3"});
            this.cmb_BAuto.Location = new System.Drawing.Point(925, 150);
            this.cmb_BAuto.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_BAuto.Name = "cmb_BAuto";
            this.cmb_BAuto.Size = new System.Drawing.Size(250, 40);
            this.cmb_BAuto.TabIndex = 405;
            // 
            // cmb_GAuto
            // 
            this.cmb_GAuto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_GAuto.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_GAuto.FormattingEnabled = true;
            this.cmb_GAuto.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_GAuto.Location = new System.Drawing.Point(670, 150);
            this.cmb_GAuto.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_GAuto.Name = "cmb_GAuto";
            this.cmb_GAuto.Size = new System.Drawing.Size(250, 40);
            this.cmb_GAuto.TabIndex = 404;
            // 
            // cmb_YAuto
            // 
            this.cmb_YAuto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_YAuto.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_YAuto.FormattingEnabled = true;
            this.cmb_YAuto.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_YAuto.Location = new System.Drawing.Point(415, 150);
            this.cmb_YAuto.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_YAuto.Name = "cmb_YAuto";
            this.cmb_YAuto.Size = new System.Drawing.Size(250, 40);
            this.cmb_YAuto.TabIndex = 403;
            // 
            // cmb_RAuto
            // 
            this.cmb_RAuto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_RAuto.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_RAuto.FormattingEnabled = true;
            this.cmb_RAuto.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_RAuto.Location = new System.Drawing.Point(160, 150);
            this.cmb_RAuto.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_RAuto.Name = "cmb_RAuto";
            this.cmb_RAuto.Size = new System.Drawing.Size(250, 40);
            this.cmb_RAuto.TabIndex = 402;
            // 
            // cmb_BIdle
            // 
            this.cmb_BIdle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_BIdle.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_BIdle.FormattingEnabled = true;
            this.cmb_BIdle.Items.AddRange(new object[] {
            "OFF",
            "BUZZER 1",
            "BUZZER 2",
            "BUZZER 3"});
            this.cmb_BIdle.Location = new System.Drawing.Point(925, 90);
            this.cmb_BIdle.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_BIdle.Name = "cmb_BIdle";
            this.cmb_BIdle.Size = new System.Drawing.Size(250, 40);
            this.cmb_BIdle.TabIndex = 401;
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.DimGray;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.White;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(925, 40);
            this.label9.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(250, 45);
            this.label9.TabIndex = 400;
            this.label9.Text = "BUZZER";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmb_GIdle
            // 
            this.cmb_GIdle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_GIdle.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_GIdle.FormattingEnabled = true;
            this.cmb_GIdle.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_GIdle.Location = new System.Drawing.Point(670, 90);
            this.cmb_GIdle.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_GIdle.Name = "cmb_GIdle";
            this.cmb_GIdle.Size = new System.Drawing.Size(250, 40);
            this.cmb_GIdle.TabIndex = 399;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DimGray;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Lime;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(670, 40);
            this.label7.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(250, 45);
            this.label7.TabIndex = 398;
            this.label7.Text = "GREEN";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmb_YIdle
            // 
            this.cmb_YIdle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_YIdle.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_YIdle.FormattingEnabled = true;
            this.cmb_YIdle.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_YIdle.Location = new System.Drawing.Point(415, 90);
            this.cmb_YIdle.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_YIdle.Name = "cmb_YIdle";
            this.cmb_YIdle.Size = new System.Drawing.Size(250, 40);
            this.cmb_YIdle.TabIndex = 397;
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DimGray;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Yellow;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(415, 40);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(250, 45);
            this.label1.TabIndex = 396;
            this.label1.Text = "YELLOW";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // cmb_RIdle
            // 
            this.cmb_RIdle.BackColor = System.Drawing.SystemColors.Window;
            this.cmb_RIdle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_RIdle.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_RIdle.FormattingEnabled = true;
            this.cmb_RIdle.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_RIdle.Location = new System.Drawing.Point(160, 90);
            this.cmb_RIdle.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_RIdle.Name = "cmb_RIdle";
            this.cmb_RIdle.Size = new System.Drawing.Size(250, 40);
            this.cmb_RIdle.TabIndex = 395;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.Silver;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(12, 390);
            this.label10.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label10.Size = new System.Drawing.Size(135, 40);
            this.label10.TabIndex = 393;
            this.label10.Text = "INITIAL";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.LightGray;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(12, 330);
            this.label8.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label8.Size = new System.Drawing.Size(135, 40);
            this.label8.TabIndex = 391;
            this.label8.Text = "To STOP";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.Silver;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(12, 270);
            this.label4.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label4.Size = new System.Drawing.Size(135, 40);
            this.label4.TabIndex = 389;
            this.label4.Text = "ERROR";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label13
            // 
            this.label13.BackColor = System.Drawing.Color.DimGray;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label13.ForeColor = System.Drawing.Color.Red;
            this.label13.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label13.Location = new System.Drawing.Point(160, 40);
            this.label13.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(250, 45);
            this.label13.TabIndex = 388;
            this.label13.Text = "RED";
            this.label13.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.LightGray;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.Black;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(12, 210);
            this.label6.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label6.Size = new System.Drawing.Size(135, 40);
            this.label6.TabIndex = 381;
            this.label6.Text = "MANUAL";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Silver;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.Black;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(12, 150);
            this.label5.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label5.Size = new System.Drawing.Size(135, 40);
            this.label5.TabIndex = 380;
            this.label5.Text = "AUTO";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.LightGray;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(12, 90);
            this.label3.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label3.Size = new System.Drawing.Size(135, 40);
            this.label3.TabIndex = 379;
            this.label3.Text = "IDLE";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DimGray;
            this.label2.Dock = System.Windows.Forms.DockStyle.Top;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.White;
            this.label2.Location = new System.Drawing.Point(0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label2.Size = new System.Drawing.Size(1195, 30);
            this.label2.TabIndex = 336;
            this.label2.Text = "TOWER LAMP SETTING";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // pnl_Test
            // 
            this.pnl_Test.BackColor = System.Drawing.Color.WhiteSmoke;
            this.pnl_Test.Controls.Add(this.btn_Stop);
            this.pnl_Test.Controls.Add(this.btn_Test);
            this.pnl_Test.Controls.Add(this.cmb_Stat);
            this.pnl_Test.Controls.Add(this.label21);
            this.pnl_Test.Controls.Add(this.label22);
            this.pnl_Test.Location = new System.Drawing.Point(1213, 10);
            this.pnl_Test.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.pnl_Test.Name = "pnl_Test";
            this.pnl_Test.Size = new System.Drawing.Size(350, 445);
            this.pnl_Test.TabIndex = 330;
            // 
            // btn_Stop
            // 
            this.btn_Stop.BackColor = System.Drawing.Color.LightCoral;
            this.btn_Stop.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Stop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.Firebrick;
            this.btn_Stop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Stop.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Stop.ForeColor = System.Drawing.Color.White;
            this.btn_Stop.Location = new System.Drawing.Point(10, 90);
            this.btn_Stop.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Stop.Name = "btn_Stop";
            this.btn_Stop.Size = new System.Drawing.Size(120, 100);
            this.btn_Stop.TabIndex = 398;
            this.btn_Stop.Text = "STOP";
            this.btn_Stop.UseVisualStyleBackColor = false;
            this.btn_Stop.Click += new System.EventHandler(this.btn_Stop_Click);
            // 
            // btn_Test
            // 
            this.btn_Test.BackColor = System.Drawing.Color.DeepSkyBlue;
            this.btn_Test.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_Test.FlatAppearance.MouseDownBackColor = System.Drawing.Color.MidnightBlue;
            this.btn_Test.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_Test.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_Test.ForeColor = System.Drawing.Color.White;
            this.btn_Test.Location = new System.Drawing.Point(150, 90);
            this.btn_Test.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.btn_Test.Name = "btn_Test";
            this.btn_Test.Size = new System.Drawing.Size(120, 100);
            this.btn_Test.TabIndex = 397;
            this.btn_Test.Text = "TEST";
            this.btn_Test.UseVisualStyleBackColor = false;
            this.btn_Test.Click += new System.EventHandler(this.btn_Test_Click);
            // 
            // cmb_Stat
            // 
            this.cmb_Stat.BackColor = System.Drawing.SystemColors.Window;
            this.cmb_Stat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmb_Stat.Font = new System.Drawing.Font("Microsoft Sans Serif", 21F);
            this.cmb_Stat.FormattingEnabled = true;
            this.cmb_Stat.Items.AddRange(new object[] {
            "OFF",
            "ON",
            "BLINK"});
            this.cmb_Stat.Location = new System.Drawing.Point(150, 40);
            this.cmb_Stat.Margin = new System.Windows.Forms.Padding(10, 10, 0, 0);
            this.cmb_Stat.Name = "cmb_Stat";
            this.cmb_Stat.Size = new System.Drawing.Size(184, 40);
            this.cmb_Stat.TabIndex = 396;
            // 
            // label21
            // 
            this.label21.BackColor = System.Drawing.Color.LightGray;
            this.label21.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label21.ForeColor = System.Drawing.Color.Black;
            this.label21.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label21.Location = new System.Drawing.Point(10, 40);
            this.label21.Margin = new System.Windows.Forms.Padding(5, 5, 0, 0);
            this.label21.Name = "label21";
            this.label21.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label21.Size = new System.Drawing.Size(120, 40);
            this.label21.TabIndex = 379;
            this.label21.Text = "State";
            this.label21.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label22
            // 
            this.label22.BackColor = System.Drawing.Color.DimGray;
            this.label22.Dock = System.Windows.Forms.DockStyle.Top;
            this.label22.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            this.label22.ForeColor = System.Drawing.Color.White;
            this.label22.Location = new System.Drawing.Point(0, 0);
            this.label22.Name = "label22";
            this.label22.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.label22.Size = new System.Drawing.Size(350, 30);
            this.label22.TabIndex = 336;
            this.label22.Text = "TEST";
            this.label22.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // VwSystem_Tower
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.AntiqueWhite;
            this.Controls.Add(this.pnl_Test);
            this.Controls.Add(this.panel8);
            this.Font = new System.Drawing.Font("Arial", 10F);
            this.Name = "VwSystem_Tower";
            this.Size = new System.Drawing.Size(1570, 920);
            this.panel8.ResumeLayout(false);
            this.pnl_Test.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel panel8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.ComboBox cmb_BInit;
        private System.Windows.Forms.ComboBox cmb_GInit;
        private System.Windows.Forms.ComboBox cmb_YInit;
        private System.Windows.Forms.ComboBox cmb_RInit;
        private System.Windows.Forms.ComboBox cmb_BStop;
        private System.Windows.Forms.ComboBox cmb_GStop;
        private System.Windows.Forms.ComboBox cmb_YStop;
        private System.Windows.Forms.ComboBox cmb_RStop;
        private System.Windows.Forms.ComboBox cmb_BErr;
        private System.Windows.Forms.ComboBox cmb_GErr;
        private System.Windows.Forms.ComboBox cmb_YErr;
        private System.Windows.Forms.ComboBox cmb_RErr;
        private System.Windows.Forms.ComboBox cmb_BMan;
        private System.Windows.Forms.ComboBox cmb_GMan;
        private System.Windows.Forms.ComboBox cmb_YMan;
        private System.Windows.Forms.ComboBox cmb_RMan;
        private System.Windows.Forms.ComboBox cmb_BAuto;
        private System.Windows.Forms.ComboBox cmb_GAuto;
        private System.Windows.Forms.ComboBox cmb_YAuto;
        private System.Windows.Forms.ComboBox cmb_RAuto;
        private System.Windows.Forms.ComboBox cmb_BIdle;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.ComboBox cmb_GIdle;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.ComboBox cmb_YIdle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmb_RIdle;
        private System.Windows.Forms.Panel pnl_Test;
        private System.Windows.Forms.ComboBox cmb_Stat;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Button btn_Stop;
        private System.Windows.Forms.Button btn_Test;
    }
}

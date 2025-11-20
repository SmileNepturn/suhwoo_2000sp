namespace SW25.GUI
{
    partial class VwVision_KeyenceTest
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
            this._txtIpAddress = new System.Windows.Forms.TextBox();
            this._txtPort = new System.Windows.Forms.TextBox();
            this._lblConnectionStatus = new System.Windows.Forms.Label();
            this._progressBar = new System.Windows.Forms.ProgressBar();
            this._cmbCommands = new System.Windows.Forms.ComboBox();
            this._txtParameters = new System.Windows.Forms.TextBox();
            this._txtDescription = new System.Windows.Forms.TextBox();
            this._lblLastResponse = new System.Windows.Forms.Label();
            this._txtLog = new System.Windows.Forms.TextBox();
            this.panel3 = new System.Windows.Forms.Panel();
            this._btnDisconnect = new System.Windows.Forms.Button();
            this._btnConnect = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this._btnClearLog = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this._btnResetError = new System.Windows.Forms.Button();
            this._btnGetStatus = new System.Windows.Forms.Button();
            this._btnTrigger = new System.Windows.Forms.Button();
            this._btnSendCommand = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel4 = new System.Windows.Forms.Panel();
            this.btnLightDisconnect = new System.Windows.Forms.Button();
            this.btnLightConnect = new System.Windows.Forms.Button();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.txtLightPort = new System.Windows.Forms.TextBox();
            this.txtLightIpAddress = new System.Windows.Forms.TextBox();
            this.lblLightConnectionStatus = new System.Windows.Forms.Label();
            this.label12 = new System.Windows.Forms.Label();
            this.LightprogressBar = new System.Windows.Forms.ProgressBar();
            this.panel5 = new System.Windows.Forms.Panel();
            this.btn_AllOff = new System.Windows.Forms.Button();
            this.btn_AllOn = new System.Windows.Forms.Button();
            this.trackBar_Light = new System.Windows.Forms.TrackBar();
            this.txt_Light_Value = new SwComponent.ExTextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.panel3.SuspendLayout();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.panel4.SuspendLayout();
            this.panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Light)).BeginInit();
            this.SuspendLayout();
            // 
            // _txtIpAddress
            // 
            this._txtIpAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F);
            this._txtIpAddress.Location = new System.Drawing.Point(146, 35);
            this._txtIpAddress.Name = "_txtIpAddress";
            this._txtIpAddress.Size = new System.Drawing.Size(169, 33);
            this._txtIpAddress.TabIndex = 1;
            this._txtIpAddress.Text = "192.168.0.10";
            // 
            // _txtPort
            // 
            this._txtPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F);
            this._txtPort.Location = new System.Drawing.Point(450, 36);
            this._txtPort.Name = "_txtPort";
            this._txtPort.Size = new System.Drawing.Size(123, 33);
            this._txtPort.TabIndex = 3;
            this._txtPort.Text = "8500";
            this._txtPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // _lblConnectionStatus
            // 
            this._lblConnectionStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this._lblConnectionStatus.ForeColor = System.Drawing.Color.Red;
            this._lblConnectionStatus.Location = new System.Drawing.Point(15, 83);
            this._lblConnectionStatus.Name = "_lblConnectionStatus";
            this._lblConnectionStatus.Size = new System.Drawing.Size(300, 20);
            this._lblConnectionStatus.TabIndex = 6;
            this._lblConnectionStatus.Text = "Connection Status: Not Connected";
            // 
            // _progressBar
            // 
            this._progressBar.Location = new System.Drawing.Point(13, 115);
            this._progressBar.Name = "_progressBar";
            this._progressBar.Size = new System.Drawing.Size(560, 32);
            this._progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this._progressBar.TabIndex = 7;
            this._progressBar.Visible = false;
            // 
            // _cmbCommands
            // 
            this._cmbCommands.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbCommands.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this._cmbCommands.FormattingEnabled = true;
            this._cmbCommands.Location = new System.Drawing.Point(148, 39);
            this._cmbCommands.Name = "_cmbCommands";
            this._cmbCommands.Size = new System.Drawing.Size(737, 33);
            this._cmbCommands.TabIndex = 1;
            this._cmbCommands.SelectedIndexChanged += new System.EventHandler(this.Cmb_Commands_SelectedIndexChanged);
            // 
            // _txtParameters
            // 
            this._txtParameters.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F);
            this._txtParameters.Location = new System.Drawing.Point(1023, 39);
            this._txtParameters.Name = "_txtParameters";
            this._txtParameters.Size = new System.Drawing.Size(206, 32);
            this._txtParameters.TabIndex = 3;
            // 
            // _txtDescription
            // 
            this._txtDescription.BackColor = System.Drawing.Color.LightGray;
            this._txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this._txtDescription.Location = new System.Drawing.Point(13, 114);
            this._txtDescription.Multiline = true;
            this._txtDescription.Name = "_txtDescription";
            this._txtDescription.ReadOnly = true;
            this._txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtDescription.Size = new System.Drawing.Size(1216, 150);
            this._txtDescription.TabIndex = 9;
            // 
            // _lblLastResponse
            // 
            this._lblLastResponse.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this._lblLastResponse.Location = new System.Drawing.Point(13, 40);
            this._lblLastResponse.Name = "_lblLastResponse";
            this._lblLastResponse.Size = new System.Drawing.Size(569, 20);
            this._lblLastResponse.TabIndex = 0;
            this._lblLastResponse.Text = " Last Response: None";
            // 
            // _txtLog
            // 
            this._txtLog.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            this._txtLog.Location = new System.Drawing.Point(13, 63);
            this._txtLog.Multiline = true;
            this._txtLog.Name = "_txtLog";
            this._txtLog.ReadOnly = true;
            this._txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtLog.Size = new System.Drawing.Size(569, 310);
            this._txtLog.TabIndex = 1;
            // 
            // panel3
            // 
            this.panel3.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel3.Controls.Add(this._btnDisconnect);
            this.panel3.Controls.Add(this._btnConnect);
            this.panel3.Controls.Add(this.label1);
            this.panel3.Controls.Add(this.label7);
            this.panel3.Controls.Add(this._txtPort);
            this.panel3.Controls.Add(this._txtIpAddress);
            this.panel3.Controls.Add(this._lblConnectionStatus);
            this.panel3.Controls.Add(this.label6);
            this.panel3.Controls.Add(this._progressBar);
            this.panel3.Location = new System.Drawing.Point(10, 22);
            this.panel3.Name = "panel3";
            this.panel3.Size = new System.Drawing.Size(740, 150);
            this.panel3.TabIndex = 524;
            // 
            // _btnDisconnect
            // 
            this._btnDisconnect.BackColor = System.Drawing.Color.LightGray;
            this._btnDisconnect.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this._btnDisconnect.FlatAppearance.BorderSize = 2;
            this._btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDisconnect.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this._btnDisconnect.ForeColor = System.Drawing.Color.Black;
            this._btnDisconnect.Location = new System.Drawing.Point(582, 90);
            this._btnDisconnect.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this._btnDisconnect.Name = "_btnDisconnect";
            this._btnDisconnect.Size = new System.Drawing.Size(148, 57);
            this._btnDisconnect.TabIndex = 525;
            this._btnDisconnect.Text = "Disconnect";
            this._btnDisconnect.UseVisualStyleBackColor = false;
            this._btnDisconnect.Click += new System.EventHandler(this.Btn_Disconnect_Click);
            // 
            // _btnConnect
            // 
            this._btnConnect.BackColor = System.Drawing.Color.LightGray;
            this._btnConnect.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this._btnConnect.FlatAppearance.BorderSize = 2;
            this._btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnConnect.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this._btnConnect.ForeColor = System.Drawing.Color.Black;
            this._btnConnect.Location = new System.Drawing.Point(582, 35);
            this._btnConnect.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this._btnConnect.Name = "_btnConnect";
            this._btnConnect.Size = new System.Drawing.Size(148, 51);
            this._btnConnect.TabIndex = 525;
            this._btnConnect.Text = "Connect";
            this._btnConnect.UseVisualStyleBackColor = false;
            this._btnConnect.Click += new System.EventHandler(this.Btn_Connect_Click);
            // 
            // label1
            // 
            this.label1.BackColor = System.Drawing.Color.DarkGray;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.Black;
            this.label1.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label1.Location = new System.Drawing.Point(317, 35);
            this.label1.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label1.Name = "label1";
            this.label1.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label1.Size = new System.Drawing.Size(130, 34);
            this.label1.TabIndex = 519;
            this.label1.Text = "Port No.";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            this.label7.BackColor = System.Drawing.Color.DarkGray;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label7.ForeColor = System.Drawing.Color.Black;
            this.label7.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label7.Location = new System.Drawing.Point(13, 35);
            this.label7.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label7.Name = "label7";
            this.label7.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label7.Size = new System.Drawing.Size(130, 34);
            this.label7.TabIndex = 519;
            this.label7.Text = "IP Address";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label6
            // 
            this.label6.BackColor = System.Drawing.Color.DimGray;
            this.label6.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label6.ForeColor = System.Drawing.Color.White;
            this.label6.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label6.Location = new System.Drawing.Point(0, 0);
            this.label6.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label6.Name = "label6";
            this.label6.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label6.Size = new System.Drawing.Size(740, 32);
            this.label6.TabIndex = 520;
            this.label6.Text = "KEYENCE CONNECT SETTING";
            this.label6.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel1.Controls.Add(this._txtLog);
            this.panel1.Controls.Add(this._lblLastResponse);
            this.panel1.Controls.Add(this._btnClearLog);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Location = new System.Drawing.Point(10, 178);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(740, 387);
            this.panel1.TabIndex = 526;
            // 
            // _btnClearLog
            // 
            this._btnClearLog.BackColor = System.Drawing.Color.LightGray;
            this._btnClearLog.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this._btnClearLog.FlatAppearance.BorderSize = 2;
            this._btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClearLog.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this._btnClearLog.ForeColor = System.Drawing.Color.Black;
            this._btnClearLog.Location = new System.Drawing.Point(582, 63);
            this._btnClearLog.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this._btnClearLog.Name = "_btnClearLog";
            this._btnClearLog.Size = new System.Drawing.Size(148, 125);
            this._btnClearLog.TabIndex = 525;
            this._btnClearLog.Text = "Clear Log";
            this._btnClearLog.UseVisualStyleBackColor = false;
            this._btnClearLog.Click += new System.EventHandler(this.Btn_ClearLog_Click);
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.DimGray;
            this.label5.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label5.ForeColor = System.Drawing.Color.White;
            this.label5.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label5.Name = "label5";
            this.label5.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label5.Size = new System.Drawing.Size(740, 32);
            this.label5.TabIndex = 520;
            this.label5.Text = "COMMUNICATION MONITOR";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel2.Controls.Add(this._txtDescription);
            this.panel2.Controls.Add(this._btnResetError);
            this.panel2.Controls.Add(this._btnGetStatus);
            this.panel2.Controls.Add(this._btnTrigger);
            this.panel2.Controls.Add(this._btnSendCommand);
            this.panel2.Controls.Add(this._cmbCommands);
            this.panel2.Controls.Add(this._txtParameters);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label8);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(10, 571);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1413, 278);
            this.panel2.TabIndex = 527;
            // 
            // _btnResetError
            // 
            this._btnResetError.BackColor = System.Drawing.Color.LightGray;
            this._btnResetError.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this._btnResetError.FlatAppearance.BorderSize = 2;
            this._btnResetError.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnResetError.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this._btnResetError.ForeColor = System.Drawing.Color.Black;
            this._btnResetError.Location = new System.Drawing.Point(1252, 215);
            this._btnResetError.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this._btnResetError.Name = "_btnResetError";
            this._btnResetError.Size = new System.Drawing.Size(148, 49);
            this._btnResetError.TabIndex = 525;
            this._btnResetError.Text = "Error Reset";
            this._btnResetError.UseVisualStyleBackColor = false;
            this._btnResetError.Click += new System.EventHandler(this.Btn_ResetError_Click);
            // 
            // _btnGetStatus
            // 
            this._btnGetStatus.BackColor = System.Drawing.Color.LightGray;
            this._btnGetStatus.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this._btnGetStatus.FlatAppearance.BorderSize = 2;
            this._btnGetStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnGetStatus.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this._btnGetStatus.ForeColor = System.Drawing.Color.Black;
            this._btnGetStatus.Location = new System.Drawing.Point(1252, 155);
            this._btnGetStatus.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this._btnGetStatus.Name = "_btnGetStatus";
            this._btnGetStatus.Size = new System.Drawing.Size(148, 49);
            this._btnGetStatus.TabIndex = 525;
            this._btnGetStatus.Text = "Get Mode";
            this._btnGetStatus.UseVisualStyleBackColor = false;
            this._btnGetStatus.Click += new System.EventHandler(this.Btn_GetStatus_Click);
            // 
            // _btnTrigger
            // 
            this._btnTrigger.BackColor = System.Drawing.Color.LightGray;
            this._btnTrigger.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this._btnTrigger.FlatAppearance.BorderSize = 2;
            this._btnTrigger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnTrigger.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this._btnTrigger.ForeColor = System.Drawing.Color.Black;
            this._btnTrigger.Location = new System.Drawing.Point(1252, 96);
            this._btnTrigger.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this._btnTrigger.Name = "_btnTrigger";
            this._btnTrigger.Size = new System.Drawing.Size(148, 49);
            this._btnTrigger.TabIndex = 525;
            this._btnTrigger.Text = "Trigger";
            this._btnTrigger.UseVisualStyleBackColor = false;
            this._btnTrigger.Click += new System.EventHandler(this.Btn_Trigger_Click);
            // 
            // _btnSendCommand
            // 
            this._btnSendCommand.BackColor = System.Drawing.Color.LightGray;
            this._btnSendCommand.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this._btnSendCommand.FlatAppearance.BorderSize = 2;
            this._btnSendCommand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSendCommand.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this._btnSendCommand.ForeColor = System.Drawing.Color.Black;
            this._btnSendCommand.Location = new System.Drawing.Point(1252, 37);
            this._btnSendCommand.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this._btnSendCommand.Name = "_btnSendCommand";
            this._btnSendCommand.Size = new System.Drawing.Size(148, 49);
            this._btnSendCommand.TabIndex = 525;
            this._btnSendCommand.Text = "Send Cmd";
            this._btnSendCommand.UseVisualStyleBackColor = false;
            this._btnSendCommand.Click += new System.EventHandler(this.Btn_SendCommand_Click);
            // 
            // label3
            // 
            this.label3.BackColor = System.Drawing.Color.DimGray;
            this.label3.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label3.ForeColor = System.Drawing.Color.White;
            this.label3.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label3.Location = new System.Drawing.Point(0, 0);
            this.label3.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label3.Name = "label3";
            this.label3.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label3.Size = new System.Drawing.Size(1413, 32);
            this.label3.TabIndex = 520;
            this.label3.Text = "SEND COMMANDE";
            this.label3.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.BackColor = System.Drawing.Color.DarkGray;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label4.ForeColor = System.Drawing.Color.Black;
            this.label4.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label4.Location = new System.Drawing.Point(890, 39);
            this.label4.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label4.Name = "label4";
            this.label4.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label4.Size = new System.Drawing.Size(130, 32);
            this.label4.TabIndex = 519;
            this.label4.Text = "Parameter";
            this.label4.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label8
            // 
            this.label8.BackColor = System.Drawing.Color.DarkGray;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label8.ForeColor = System.Drawing.Color.Black;
            this.label8.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label8.Location = new System.Drawing.Point(15, 77);
            this.label8.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label8.Name = "label8";
            this.label8.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label8.Size = new System.Drawing.Size(264, 34);
            this.label8.TabIndex = 519;
            this.label8.Text = "Command Description";
            this.label8.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            this.label2.BackColor = System.Drawing.Color.DarkGray;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label2.Location = new System.Drawing.Point(15, 39);
            this.label2.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label2.Name = "label2";
            this.label2.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label2.Size = new System.Drawing.Size(130, 32);
            this.label2.TabIndex = 519;
            this.label2.Text = "Command";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // panel4
            // 
            this.panel4.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel4.Controls.Add(this.btnLightDisconnect);
            this.panel4.Controls.Add(this.btnLightConnect);
            this.panel4.Controls.Add(this.label9);
            this.panel4.Controls.Add(this.label10);
            this.panel4.Controls.Add(this.txtLightPort);
            this.panel4.Controls.Add(this.txtLightIpAddress);
            this.panel4.Controls.Add(this.lblLightConnectionStatus);
            this.panel4.Controls.Add(this.label12);
            this.panel4.Controls.Add(this.LightprogressBar);
            this.panel4.Location = new System.Drawing.Point(756, 23);
            this.panel4.Name = "panel4";
            this.panel4.Size = new System.Drawing.Size(668, 150);
            this.panel4.TabIndex = 524;
            // 
            // btnLightDisconnect
            // 
            this.btnLightDisconnect.BackColor = System.Drawing.Color.LightGray;
            this.btnLightDisconnect.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnLightDisconnect.FlatAppearance.BorderSize = 2;
            this.btnLightDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLightDisconnect.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnLightDisconnect.ForeColor = System.Drawing.Color.Black;
            this.btnLightDisconnect.Location = new System.Drawing.Point(541, 90);
            this.btnLightDisconnect.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLightDisconnect.Name = "btnLightDisconnect";
            this.btnLightDisconnect.Size = new System.Drawing.Size(123, 57);
            this.btnLightDisconnect.TabIndex = 525;
            this.btnLightDisconnect.Text = "Disconnect";
            this.btnLightDisconnect.UseVisualStyleBackColor = false;
            this.btnLightDisconnect.Click += new System.EventHandler(this.BtnLightDisconnect_Click);
            // 
            // btnLightConnect
            // 
            this.btnLightConnect.BackColor = System.Drawing.Color.LightGray;
            this.btnLightConnect.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btnLightConnect.FlatAppearance.BorderSize = 2;
            this.btnLightConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLightConnect.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btnLightConnect.ForeColor = System.Drawing.Color.Black;
            this.btnLightConnect.Location = new System.Drawing.Point(540, 35);
            this.btnLightConnect.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnLightConnect.Name = "btnLightConnect";
            this.btnLightConnect.Size = new System.Drawing.Size(123, 51);
            this.btnLightConnect.TabIndex = 525;
            this.btnLightConnect.Text = "Connect";
            this.btnLightConnect.UseVisualStyleBackColor = false;
            this.btnLightConnect.Click += new System.EventHandler(this.BtnLightConnect_Click);
            // 
            // label9
            // 
            this.label9.BackColor = System.Drawing.Color.DarkGray;
            this.label9.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label9.ForeColor = System.Drawing.Color.Black;
            this.label9.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label9.Location = new System.Drawing.Point(296, 35);
            this.label9.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label9.Name = "label9";
            this.label9.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label9.Size = new System.Drawing.Size(109, 34);
            this.label9.TabIndex = 519;
            this.label9.Text = "Port No.";
            this.label9.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.Color.DarkGray;
            this.label10.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.label10.ForeColor = System.Drawing.Color.Black;
            this.label10.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label10.Location = new System.Drawing.Point(13, 35);
            this.label10.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label10.Name = "label10";
            this.label10.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label10.Size = new System.Drawing.Size(107, 34);
            this.label10.TabIndex = 519;
            this.label10.Text = "IP Address";
            this.label10.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // txtLightPort
            // 
            this.txtLightPort.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F);
            this.txtLightPort.Location = new System.Drawing.Point(409, 36);
            this.txtLightPort.Name = "txtLightPort";
            this.txtLightPort.Size = new System.Drawing.Size(123, 33);
            this.txtLightPort.TabIndex = 3;
            this.txtLightPort.Text = "8500";
            this.txtLightPort.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // txtLightIpAddress
            // 
            this.txtLightIpAddress.Font = new System.Drawing.Font("Microsoft Sans Serif", 17F);
            this.txtLightIpAddress.Location = new System.Drawing.Point(125, 35);
            this.txtLightIpAddress.Name = "txtLightIpAddress";
            this.txtLightIpAddress.Size = new System.Drawing.Size(169, 33);
            this.txtLightIpAddress.TabIndex = 1;
            this.txtLightIpAddress.Text = "192.168.0.10";
            // 
            // lblLightConnectionStatus
            // 
            this.lblLightConnectionStatus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblLightConnectionStatus.ForeColor = System.Drawing.Color.Red;
            this.lblLightConnectionStatus.Location = new System.Drawing.Point(15, 83);
            this.lblLightConnectionStatus.Name = "lblLightConnectionStatus";
            this.lblLightConnectionStatus.Size = new System.Drawing.Size(300, 20);
            this.lblLightConnectionStatus.TabIndex = 6;
            this.lblLightConnectionStatus.Text = "Connection Status: Not Connected";
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.Color.DimGray;
            this.label12.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label12.ForeColor = System.Drawing.Color.White;
            this.label12.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label12.Location = new System.Drawing.Point(0, 0);
            this.label12.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label12.Name = "label12";
            this.label12.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label12.Size = new System.Drawing.Size(667, 32);
            this.label12.TabIndex = 520;
            this.label12.Text = "LIGHTING CONNECT SETTING";
            this.label12.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // LightprogressBar
            // 
            this.LightprogressBar.Location = new System.Drawing.Point(13, 115);
            this.LightprogressBar.Name = "LightprogressBar";
            this.LightprogressBar.Size = new System.Drawing.Size(519, 32);
            this.LightprogressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.LightprogressBar.TabIndex = 7;
            this.LightprogressBar.Visible = false;
            // 
            // panel5
            // 
            this.panel5.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panel5.Controls.Add(this.btn_AllOff);
            this.panel5.Controls.Add(this.btn_AllOn);
            this.panel5.Controls.Add(this.trackBar_Light);
            this.panel5.Controls.Add(this.txt_Light_Value);
            this.panel5.Controls.Add(this.label16);
            this.panel5.Location = new System.Drawing.Point(756, 179);
            this.panel5.Name = "panel5";
            this.panel5.Size = new System.Drawing.Size(668, 387);
            this.panel5.TabIndex = 524;
            // 
            // btn_AllOff
            // 
            this.btn_AllOff.BackColor = System.Drawing.Color.LightGray;
            this.btn_AllOff.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_AllOff.FlatAppearance.BorderSize = 2;
            this.btn_AllOff.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllOff.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_AllOff.ForeColor = System.Drawing.Color.Black;
            this.btn_AllOff.Location = new System.Drawing.Point(206, 62);
            this.btn_AllOff.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_AllOff.Name = "btn_AllOff";
            this.btn_AllOff.Size = new System.Drawing.Size(148, 125);
            this.btn_AllOff.TabIndex = 525;
            this.btn_AllOff.Text = "Light Off";
            this.btn_AllOff.UseVisualStyleBackColor = false;
            this.btn_AllOff.Click += new System.EventHandler(this.BtnAllOff_Click);
            // 
            // btn_AllOn
            // 
            this.btn_AllOn.BackColor = System.Drawing.Color.LightGray;
            this.btn_AllOn.FlatAppearance.BorderColor = System.Drawing.Color.Black;
            this.btn_AllOn.FlatAppearance.BorderSize = 2;
            this.btn_AllOn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_AllOn.Font = new System.Drawing.Font("Arial Black", 12F, System.Drawing.FontStyle.Bold);
            this.btn_AllOn.ForeColor = System.Drawing.Color.Black;
            this.btn_AllOn.Location = new System.Drawing.Point(38, 62);
            this.btn_AllOn.Margin = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btn_AllOn.Name = "btn_AllOn";
            this.btn_AllOn.Size = new System.Drawing.Size(148, 125);
            this.btn_AllOn.TabIndex = 525;
            this.btn_AllOn.Text = "Light On";
            this.btn_AllOn.UseVisualStyleBackColor = false;
            this.btn_AllOn.Click += new System.EventHandler(this.BtnAllOn_Click);
            // 
            // trackBar_Light
            // 
            this.trackBar_Light.Location = new System.Drawing.Point(38, 292);
            this.trackBar_Light.Maximum = 255;
            this.trackBar_Light.Name = "trackBar_Light";
            this.trackBar_Light.Size = new System.Drawing.Size(445, 45);
            this.trackBar_Light.TabIndex = 521;
            this.trackBar_Light.TickStyle = System.Windows.Forms.TickStyle.None;
            this.trackBar_Light.ValueChanged += new System.EventHandler(this.TrackBar_Light_ValueChanged);
            // 
            // txt_Light_Value
            // 
            this.txt_Light_Value.BackColor = System.Drawing.Color.White;
            this.txt_Light_Value.ExMax = 9999D;
            this.txt_Light_Value.ExMin = 0D;
            this.txt_Light_Value.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            this.txt_Light_Value.ExType = SwComponent.ExTextBoxType.STRING;
            this.txt_Light_Value.ExWaterMark = null;
            this.txt_Light_Value.Font = new System.Drawing.Font("Arial", 17F, System.Drawing.FontStyle.Bold);
            this.txt_Light_Value.IsPadEditing = false;
            this.txt_Light_Value.IsWaterMarkSuppressed = false;
            this.txt_Light_Value.Location = new System.Drawing.Point(540, 292);
            this.txt_Light_Value.Name = "txt_Light_Value";
            this.txt_Light_Value.Size = new System.Drawing.Size(91, 34);
            this.txt_Light_Value.TabIndex = 522;
            this.txt_Light_Value.Text = "0";
            this.txt_Light_Value.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.txt_Light_Value.TextChanged += new System.EventHandler(this.TxtLightValue_TextChanged);
            // 
            // label16
            // 
            this.label16.BackColor = System.Drawing.Color.DimGray;
            this.label16.Font = new System.Drawing.Font("Arial Black", 10F, System.Drawing.FontStyle.Bold);
            this.label16.ForeColor = System.Drawing.Color.White;
            this.label16.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.label16.Location = new System.Drawing.Point(0, 0);
            this.label16.Margin = new System.Windows.Forms.Padding(10, 2, 0, 0);
            this.label16.Name = "label16";
            this.label16.Padding = new System.Windows.Forms.Padding(0, 0, 5, 0);
            this.label16.Size = new System.Drawing.Size(667, 32);
            this.label16.TabIndex = 520;
            this.label16.Text = "LIGHTING CONTROL";
            this.label16.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // VwVision_KeyenceTest
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.panel5);
            this.Controls.Add(this.panel4);
            this.Controls.Add(this.panel3);
            this.Name = "VwVision_KeyenceTest";
            this.Size = new System.Drawing.Size(1450, 920);
            this.panel3.ResumeLayout(false);
            this.panel3.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel4.ResumeLayout(false);
            this.panel4.PerformLayout();
            this.panel5.ResumeLayout(false);
            this.panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBar_Light)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.TextBox _txtIpAddress;
        private System.Windows.Forms.TextBox _txtPort;
        private System.Windows.Forms.Label _lblConnectionStatus;
        private System.Windows.Forms.ProgressBar _progressBar;
        private System.Windows.Forms.ComboBox _cmbCommands;
        private System.Windows.Forms.TextBox _txtParameters;
        private System.Windows.Forms.TextBox _txtDescription;
        private System.Windows.Forms.Label _lblLastResponse;
        private System.Windows.Forms.TextBox _txtLog;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button _btnDisconnect;
        private System.Windows.Forms.Button _btnConnect;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button _btnClearLog;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button _btnResetError;
        private System.Windows.Forms.Button _btnGetStatus;
        private System.Windows.Forms.Button _btnTrigger;
        private System.Windows.Forms.Button _btnSendCommand;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Button btnLightDisconnect;
        private System.Windows.Forms.Button btnLightConnect;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtLightPort;
        private System.Windows.Forms.TextBox txtLightIpAddress;
        private System.Windows.Forms.Label lblLightConnectionStatus;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ProgressBar LightprogressBar;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.TrackBar trackBar_Light;
        private SwComponent.ExTextBox txt_Light_Value;
        private System.Windows.Forms.Button btn_AllOff;
        private System.Windows.Forms.Button btn_AllOn;
    }
}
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
            this._groupConnection = new System.Windows.Forms.GroupBox();
            this._lblIpAddress = new System.Windows.Forms.Label();
            this._txtIpAddress = new System.Windows.Forms.TextBox();
            this._lblPort = new System.Windows.Forms.Label();
            this._txtPort = new System.Windows.Forms.TextBox();
            this._btnConnect = new System.Windows.Forms.Button();
            this._btnDisconnect = new System.Windows.Forms.Button();
            this._lblConnectionStatus = new System.Windows.Forms.Label();
            this._progressBar = new System.Windows.Forms.ProgressBar();
            this._groupCommands = new System.Windows.Forms.GroupBox();
            this.lblCommand = new System.Windows.Forms.Label();
            this._cmbCommands = new System.Windows.Forms.ComboBox();
            this.lblParameters = new System.Windows.Forms.Label();
            this._txtParameters = new System.Windows.Forms.TextBox();
            this._btnSendCommand = new System.Windows.Forms.Button();
            this._btnTrigger = new System.Windows.Forms.Button();
            this._btnGetStatus = new System.Windows.Forms.Button();
            this._btnResetError = new System.Windows.Forms.Button();
            this.lblDescription = new System.Windows.Forms.Label();
            this._txtDescription = new System.Windows.Forms.TextBox();
            this._groupMonitor = new System.Windows.Forms.GroupBox();
            this._lblLastResponse = new System.Windows.Forms.Label();
            this._txtLog = new System.Windows.Forms.TextBox();
            this._btnClearLog = new System.Windows.Forms.Button();
            this._groupConnection.SuspendLayout();
            this._groupCommands.SuspendLayout();
            this._groupMonitor.SuspendLayout();
            this.SuspendLayout();
            // 
            // _groupConnection
            // 
            this._groupConnection.BackColor = System.Drawing.Color.WhiteSmoke;
            this._groupConnection.Controls.Add(this._lblIpAddress);
            this._groupConnection.Controls.Add(this._txtIpAddress);
            this._groupConnection.Controls.Add(this._lblPort);
            this._groupConnection.Controls.Add(this._txtPort);
            this._groupConnection.Controls.Add(this._btnConnect);
            this._groupConnection.Controls.Add(this._btnDisconnect);
            this._groupConnection.Controls.Add(this._lblConnectionStatus);
            this._groupConnection.Controls.Add(this._progressBar);
            this._groupConnection.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this._groupConnection.Location = new System.Drawing.Point(10, 10);
            this._groupConnection.Name = "_groupConnection";
            this._groupConnection.Size = new System.Drawing.Size(400, 120);
            this._groupConnection.TabIndex = 0;
            this._groupConnection.TabStop = false;
            this._groupConnection.Text = "Keyence 연결 설정";
            // 
            // _lblIpAddress
            // 
            this._lblIpAddress.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this._lblIpAddress.Location = new System.Drawing.Point(10, 25);
            this._lblIpAddress.Name = "_lblIpAddress";
            this._lblIpAddress.Size = new System.Drawing.Size(60, 20);
            this._lblIpAddress.TabIndex = 0;
            this._lblIpAddress.Text = "IP 주소:";
            // 
            // _txtIpAddress
            // 
            this._txtIpAddress.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this._txtIpAddress.Location = new System.Drawing.Point(80, 22);
            this._txtIpAddress.Name = "_txtIpAddress";
            this._txtIpAddress.Size = new System.Drawing.Size(120, 23);
            this._txtIpAddress.TabIndex = 1;
            this._txtIpAddress.Text = "192.168.1.100";
            // 
            // _lblPort
            // 
            this._lblPort.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this._lblPort.Location = new System.Drawing.Point(210, 25);
            this._lblPort.Name = "_lblPort";
            this._lblPort.Size = new System.Drawing.Size(40, 20);
            this._lblPort.TabIndex = 2;
            this._lblPort.Text = "포트:";
            // 
            // _txtPort
            // 
            this._txtPort.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this._txtPort.Location = new System.Drawing.Point(255, 22);
            this._txtPort.Name = "_txtPort";
            this._txtPort.Size = new System.Drawing.Size(60, 23);
            this._txtPort.TabIndex = 3;
            this._txtPort.Text = "8501";
            // 
            // _btnConnect
            // 
            this._btnConnect.BackColor = System.Drawing.Color.White;
            this._btnConnect.FlatAppearance.BorderSize = 0;
            this._btnConnect.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this._btnConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnConnect.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this._btnConnect.ForeColor = System.Drawing.Color.Black;
            this._btnConnect.Location = new System.Drawing.Point(325, 20);
            this._btnConnect.Name = "_btnConnect";
            this._btnConnect.Size = new System.Drawing.Size(60, 27);
            this._btnConnect.TabIndex = 4;
            this._btnConnect.Text = "연결";
            this._btnConnect.UseVisualStyleBackColor = false;
            this._btnConnect.Click += new System.EventHandler(this.BtnConnect_Click);
            // 
            // _btnDisconnect
            // 
            this._btnDisconnect.BackColor = System.Drawing.Color.White;
            this._btnDisconnect.Enabled = false;
            this._btnDisconnect.FlatAppearance.BorderSize = 0;
            this._btnDisconnect.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this._btnDisconnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnDisconnect.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this._btnDisconnect.ForeColor = System.Drawing.Color.Black;
            this._btnDisconnect.Location = new System.Drawing.Point(325, 50);
            this._btnDisconnect.Name = "_btnDisconnect";
            this._btnDisconnect.Size = new System.Drawing.Size(60, 27);
            this._btnDisconnect.TabIndex = 5;
            this._btnDisconnect.Text = "해제";
            this._btnDisconnect.UseVisualStyleBackColor = false;
            this._btnDisconnect.Click += new System.EventHandler(this.BtnDisconnect_Click);
            // 
            // _lblConnectionStatus
            // 
            this._lblConnectionStatus.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this._lblConnectionStatus.ForeColor = System.Drawing.Color.Red;
            this._lblConnectionStatus.Location = new System.Drawing.Point(10, 55);
            this._lblConnectionStatus.Name = "_lblConnectionStatus";
            this._lblConnectionStatus.Size = new System.Drawing.Size(300, 20);
            this._lblConnectionStatus.TabIndex = 6;
            this._lblConnectionStatus.Text = "연결 상태: 연결 안됨";
            // 
            // _progressBar
            // 
            this._progressBar.Location = new System.Drawing.Point(10, 85);
            this._progressBar.Name = "_progressBar";
            this._progressBar.Size = new System.Drawing.Size(300, 20);
            this._progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this._progressBar.TabIndex = 7;
            this._progressBar.Visible = false;
            // 
            // _groupCommands
            // 
            this._groupCommands.BackColor = System.Drawing.Color.WhiteSmoke;
            this._groupCommands.Controls.Add(this.lblCommand);
            this._groupCommands.Controls.Add(this._cmbCommands);
            this._groupCommands.Controls.Add(this.lblParameters);
            this._groupCommands.Controls.Add(this._txtParameters);
            this._groupCommands.Controls.Add(this._btnSendCommand);
            this._groupCommands.Controls.Add(this._btnTrigger);
            this._groupCommands.Controls.Add(this._btnGetStatus);
            this._groupCommands.Controls.Add(this._btnResetError);
            this._groupCommands.Controls.Add(this.lblDescription);
            this._groupCommands.Controls.Add(this._txtDescription);
            this._groupCommands.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this._groupCommands.Location = new System.Drawing.Point(10, 140);
            this._groupCommands.Name = "_groupCommands";
            this._groupCommands.Size = new System.Drawing.Size(800, 250);
            this._groupCommands.TabIndex = 1;
            this._groupCommands.TabStop = false;
            this._groupCommands.Text = "명령어 전송";
            // 
            // lblCommand
            // 
            this.lblCommand.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblCommand.Location = new System.Drawing.Point(10, 25);
            this.lblCommand.Name = "lblCommand";
            this.lblCommand.Size = new System.Drawing.Size(60, 20);
            this.lblCommand.TabIndex = 0;
            this.lblCommand.Text = "명령어:";
            // 
            // _cmbCommands
            // 
            this._cmbCommands.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this._cmbCommands.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this._cmbCommands.FormattingEnabled = true;
            this._cmbCommands.Location = new System.Drawing.Point(80, 22);
            this._cmbCommands.Name = "_cmbCommands";
            this._cmbCommands.Size = new System.Drawing.Size(150, 23);
            this._cmbCommands.TabIndex = 1;
            this._cmbCommands.SelectedIndexChanged += new System.EventHandler(this.CmbCommands_SelectedIndexChanged);
            // 
            // lblParameters
            // 
            this.lblParameters.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblParameters.Location = new System.Drawing.Point(240, 25);
            this.lblParameters.Name = "lblParameters";
            this.lblParameters.Size = new System.Drawing.Size(70, 20);
            this.lblParameters.TabIndex = 2;
            this.lblParameters.Text = "파라미터:";
            // 
            // _txtParameters
            // 
            this._txtParameters.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this._txtParameters.Location = new System.Drawing.Point(320, 22);
            this._txtParameters.Name = "_txtParameters";
            this._txtParameters.Size = new System.Drawing.Size(150, 23);
            this._txtParameters.TabIndex = 3;
            // 
            // _btnSendCommand
            // 
            this._btnSendCommand.BackColor = System.Drawing.Color.White;
            this._btnSendCommand.FlatAppearance.BorderSize = 0;
            this._btnSendCommand.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this._btnSendCommand.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnSendCommand.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this._btnSendCommand.ForeColor = System.Drawing.Color.Black;
            this._btnSendCommand.Location = new System.Drawing.Point(480, 20);
            this._btnSendCommand.Name = "_btnSendCommand";
            this._btnSendCommand.Size = new System.Drawing.Size(80, 27);
            this._btnSendCommand.TabIndex = 4;
            this._btnSendCommand.Text = "명령 전송";
            this._btnSendCommand.UseVisualStyleBackColor = false;
            this._btnSendCommand.Click += new System.EventHandler(this.BtnSendCommand_Click);
            // 
            // _btnTrigger
            // 
            this._btnTrigger.BackColor = System.Drawing.Color.White;
            this._btnTrigger.FlatAppearance.BorderSize = 0;
            this._btnTrigger.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this._btnTrigger.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnTrigger.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this._btnTrigger.ForeColor = System.Drawing.Color.Black;
            this._btnTrigger.Location = new System.Drawing.Point(580, 20);
            this._btnTrigger.Name = "_btnTrigger";
            this._btnTrigger.Size = new System.Drawing.Size(60, 27);
            this._btnTrigger.TabIndex = 5;
            this._btnTrigger.Text = "트리거";
            this._btnTrigger.UseVisualStyleBackColor = false;
            this._btnTrigger.Click += new System.EventHandler(this.BtnTrigger_Click);
            // 
            // _btnGetStatus
            // 
            this._btnGetStatus.BackColor = System.Drawing.Color.White;
            this._btnGetStatus.FlatAppearance.BorderSize = 0;
            this._btnGetStatus.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this._btnGetStatus.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnGetStatus.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this._btnGetStatus.ForeColor = System.Drawing.Color.Black;
            this._btnGetStatus.Location = new System.Drawing.Point(650, 20);
            this._btnGetStatus.Name = "_btnGetStatus";
            this._btnGetStatus.Size = new System.Drawing.Size(70, 27);
            this._btnGetStatus.TabIndex = 6;
            this._btnGetStatus.Text = "상태조회";
            this._btnGetStatus.UseVisualStyleBackColor = false;
            this._btnGetStatus.Click += new System.EventHandler(this.BtnGetStatus_Click);
            // 
            // _btnResetError
            // 
            this._btnResetError.BackColor = System.Drawing.Color.White;
            this._btnResetError.FlatAppearance.BorderSize = 0;
            this._btnResetError.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this._btnResetError.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnResetError.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this._btnResetError.ForeColor = System.Drawing.Color.Black;
            this._btnResetError.Location = new System.Drawing.Point(730, 20);
            this._btnResetError.Name = "_btnResetError";
            this._btnResetError.Size = new System.Drawing.Size(70, 27);
            this._btnResetError.TabIndex = 7;
            this._btnResetError.Text = "에러리셋";
            this._btnResetError.UseVisualStyleBackColor = false;
            this._btnResetError.Click += new System.EventHandler(this.BtnResetError_Click);
            // 
            // lblDescription
            // 
            this.lblDescription.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this.lblDescription.Location = new System.Drawing.Point(10, 55);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(80, 20);
            this.lblDescription.TabIndex = 8;
            this.lblDescription.Text = "명령어 설명:";
            // 
            // _txtDescription
            // 
            this._txtDescription.BackColor = System.Drawing.Color.LightGray;
            this._txtDescription.Font = new System.Drawing.Font("맑은 고딕", 9F);
            this._txtDescription.Location = new System.Drawing.Point(10, 80);
            this._txtDescription.Multiline = true;
            this._txtDescription.Name = "_txtDescription";
            this._txtDescription.ReadOnly = true;
            this._txtDescription.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtDescription.Size = new System.Drawing.Size(780, 160);
            this._txtDescription.TabIndex = 9;
            // 
            // _groupMonitor
            // 
            this._groupMonitor.BackColor = System.Drawing.Color.WhiteSmoke;
            this._groupMonitor.Controls.Add(this._lblLastResponse);
            this._groupMonitor.Controls.Add(this._txtLog);
            this._groupMonitor.Controls.Add(this._btnClearLog);
            this._groupMonitor.Font = new System.Drawing.Font("맑은 고딕", 9F, System.Drawing.FontStyle.Bold);
            this._groupMonitor.Location = new System.Drawing.Point(420, 10);
            this._groupMonitor.Name = "_groupMonitor";
            this._groupMonitor.Size = new System.Drawing.Size(600, 120);
            this._groupMonitor.TabIndex = 2;
            this._groupMonitor.TabStop = false;
            this._groupMonitor.Text = "통신 모니터";
            // 
            // _lblLastResponse
            // 
            this._lblLastResponse.Font = new System.Drawing.Font("맑은 고딕", 8F);
            this._lblLastResponse.Location = new System.Drawing.Point(10, 25);
            this._lblLastResponse.Name = "_lblLastResponse";
            this._lblLastResponse.Size = new System.Drawing.Size(580, 20);
            this._lblLastResponse.TabIndex = 0;
            this._lblLastResponse.Text = "마지막 응답: 없음";
            // 
            // _txtLog
            // 
            this._txtLog.Font = new System.Drawing.Font("Consolas", 8F);
            this._txtLog.Location = new System.Drawing.Point(10, 50);
            this._txtLog.Multiline = true;
            this._txtLog.Name = "_txtLog";
            this._txtLog.ReadOnly = true;
            this._txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this._txtLog.Size = new System.Drawing.Size(500, 60);
            this._txtLog.TabIndex = 1;
            // 
            // _btnClearLog
            // 
            this._btnClearLog.BackColor = System.Drawing.Color.White;
            this._btnClearLog.FlatAppearance.BorderSize = 0;
            this._btnClearLog.FlatAppearance.CheckedBackColor = System.Drawing.Color.White;
            this._btnClearLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this._btnClearLog.Font = new System.Drawing.Font("Arial Black", 9F, System.Drawing.FontStyle.Bold);
            this._btnClearLog.ForeColor = System.Drawing.Color.Black;
            this._btnClearLog.Location = new System.Drawing.Point(520, 50);
            this._btnClearLog.Name = "_btnClearLog";
            this._btnClearLog.Size = new System.Drawing.Size(70, 30);
            this._btnClearLog.TabIndex = 2;
            this._btnClearLog.Text = "로그 지우기";
            this._btnClearLog.UseVisualStyleBackColor = false;
            this._btnClearLog.Click += new System.EventHandler(this.BtnClearLog_Click);
            // 
            // VwVision_KeyenceTest
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this._groupMonitor);
            this.Controls.Add(this._groupCommands);
            this.Controls.Add(this._groupConnection);
            this.Name = "VwVision_KeyenceTest";
            this.Size = new System.Drawing.Size(1410, 880);
            this._groupConnection.ResumeLayout(false);
            this._groupConnection.PerformLayout();
            this._groupCommands.ResumeLayout(false);
            this._groupCommands.PerformLayout();
            this._groupMonitor.ResumeLayout(false);
            this._groupMonitor.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox _groupConnection;
        private System.Windows.Forms.GroupBox _groupCommands;
        private System.Windows.Forms.GroupBox _groupMonitor;
        private System.Windows.Forms.Label _lblIpAddress;
        private System.Windows.Forms.TextBox _txtIpAddress;
        private System.Windows.Forms.Label _lblPort;
        private System.Windows.Forms.TextBox _txtPort;
        private System.Windows.Forms.Button _btnConnect;
        private System.Windows.Forms.Button _btnDisconnect;
        private System.Windows.Forms.Label _lblConnectionStatus;
        private System.Windows.Forms.ProgressBar _progressBar;
        private System.Windows.Forms.Label lblCommand;
        private System.Windows.Forms.ComboBox _cmbCommands;
        private System.Windows.Forms.Label lblParameters;
        private System.Windows.Forms.TextBox _txtParameters;
        private System.Windows.Forms.Button _btnSendCommand;
        private System.Windows.Forms.Button _btnTrigger;
        private System.Windows.Forms.Button _btnGetStatus;
        private System.Windows.Forms.Button _btnResetError;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox _txtDescription;
        private System.Windows.Forms.Label _lblLastResponse;
        private System.Windows.Forms.TextBox _txtLog;
        private System.Windows.Forms.Button _btnClearLog;
    }
}
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwComponent;
using SwTools.Vision.Keyence;

namespace SW25.GUI
{
    public partial class VwVision_KeyenceTest : UserControl, IViewControl
    {
        private KeyenceVisionManager _keyenceManager;
        private Timer _timerStatus;
        private bool _isConnected = false;
        private bool _isOperationInProgress = false;
        private List<CommandInfo> _commandList;

        public VwVision_KeyenceTest()
        {
            InitializeComponent();
            InitializeCommandList();
            InitializeKeyenceManager();
            InitializeTimer();
            InitializeEventHandlers();
        }

        private void InitializeCommandList()
        {
            _commandList = new List<CommandInfo>
            {
                new CommandInfo("T0", "Trigger", "Triggers inspection.\nResponse: OK or ER,ErrorCode"),
                new CommandInfo("RS", "Read Status", "Reads the controller status.\nResponse: RUN, STOP, PROG, etc."),
                new CommandInfo("MS", "Set Mode", "Sets the controller mode.\nParameter: RUN, STOP, PROG\nExample: MS RUN"),
                new CommandInfo("RD", "Read Data", "Reads data from the specified device.\nParameter: DeviceName\nExample: RD DM100"),
                new CommandInfo("WR", "Write Data", "Writes data to the specified device.\nParameter: DeviceName Value\nExample: WR DM100 1"),
                new CommandInfo("CS", "Change Scene", "Changes to the specified scene.\nParameter: SceneNumber\nExample: CS 1"),
                new CommandInfo("BC", "Change Bank", "Changes to the specified bank.\nParameter: BankNumber\nExample: BC 0"),
                new CommandInfo("ACE", "Execute Auto Calibration", "Executes automatic calibration.\nResponse: OK or ER,ErrorCode"),
                new CommandInfo("ACC", "Cancel Auto Calibration", "Cancels automatic calibration.\nResponse: OK or ER,ErrorCode"),
                new CommandInfo("ACR", "Auto Calibration Result", "Checks the result of automatic calibration.\nResponse: CalibrationType,ExecutionResult"),
                new CommandInfo("ER", "Error Reset", "Resets the error.\nResponse: OK or ER,ErrorCode"),
                new CommandInfo("GE", "Get Error", "Checks the current error status.\nResponse: ErrorCode or OK"),
                new CommandInfo("VV", "Version Info", "Reads the controller version information.\nResponse: VersionInfo"),
                new CommandInfo("TE", "Enable Teaching", "Enables Teaching mode.\nResponse: OK or ER,ErrorCode"),
                new CommandInfo("TD", "Disable Teaching", "Disables Teaching mode.\nResponse: OK or ER,ErrorCode")
            };

            /*
            _commandList = new List<CommandInfo>
            {
                new CommandInfo("T0", "트리거", "검사를 트리거합니다.\n응답: OK 또는 ER,에러코드"),
                new CommandInfo("RS", "상태 읽기", "컨트롤러 상태를 읽습니다.\n응답: RUN, STOP, PROG 등"),
                new CommandInfo("MS", "모드 설정", "컨트롤러 모드를 설정합니다.\n파라미터: RUN, STOP, PROG\n예: MS RUN"),
                new CommandInfo("RD", "데이터 읽기", "지정된 디바이스의 데이터를 읽습니다.\n파라미터: 디바이스명\n예: RD DM100"),
                new CommandInfo("WR", "데이터 쓰기", "지정된 디바이스에 데이터를 씁니다.\n파라미터: 디바이스명 값\n예: WR DM100 1"),
                new CommandInfo("CS", "씬 변경", "지정된 씬으로 변경합니다.\n파라미터: 씬번호\n예: CS 1"),
                new CommandInfo("BC", "뱅크 변경", "지정된 뱅크로 변경합니다.\n파라미터: 뱅크번호\n예: BC 0"),
                new CommandInfo("ACE", "자동 캘리브레이션 실행", "자동 캘리브레이션을 실행합니다.\n응답: OK 또는 ER,에러코드"),
                new CommandInfo("ACC", "자동 캘리브레이션 취소", "자동 캘리브레이션을 취소합니다.\n응답: OK 또는 ER,에러코드"),
                new CommandInfo("ACR", "자동 캘리브레이션 결과", "자동 캘리브레이션 결과를 확인합니다.\n응답: 캘리브레이션타입,실행결과"),
                new CommandInfo("ER", "에러 리셋", "에러를 리셋합니다.\n응답: OK 또는 ER,에러코드"),
                new CommandInfo("GE", "에러 확인", "현재 에러 상태를 확인합니다.\n응답: 에러코드 또는 OK"),
                new CommandInfo("VV", "버전 정보", "컨트롤러 버전 정보를 읽습니다.\n응답: 버전정보"),
                new CommandInfo("TE", "티칭 활성화", "티칭 모드를 활성화합니다.\n응답: OK 또는 ER,에러코드"),
                new CommandInfo("TD", "티칭 비활성화", "티칭 모드를 비활성화합니다.\n응답: OK 또는 ER,에러코드")
            };
            */

            foreach (var cmd in _commandList)
            {
                _cmbCommands.Items.Add($"{cmd.Command} - {cmd.Name}");
            }
        }

        private void InitializeKeyenceManager()
        {
            // Initial manager will be created on connect
        }

        private void InitializeTimer()
        {
            _timerStatus = new Timer();
            _timerStatus.Interval = 1000; // Check status every 1 second
            _timerStatus.Tick += TimerStatus_Tick;
        }

        private void InitializeEventHandlers()
        {
            // Connect/Disconnect buttons
            _btnConnect.Click += Btn_Connect_Click;
            _btnDisconnect.Click += Btn_Disconnect_Click;

            // Command buttons
            _btnSendCommand.Click += Btn_SendCommand_Click;
            _btnTrigger.Click += Btn_Trigger_Click;
            _btnGetStatus.Click += Btn_GetStatus_Click;
            _btnResetError.Click += Btn_ResetError_Click;

            // Log button
            _btnClearLog.Click += Btn_ClearLog_Click;

            // Command combo box
            _cmbCommands.SelectedIndexChanged += Cmb_Commands_SelectedIndexChanged;
        }

        private async void Btn_Connect_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;

            try
            {
                _isOperationInProgress = true;
                _progressBar.Visible = true;
                _btnConnect.Enabled = false;
                _btnDisconnect.Enabled = false;

                string ipAddress = _txtIpAddress.Text.Trim();
                int port = int.Parse(_txtPort.Text.Trim());

                var settings = new KeyenceConnectionSettings
                {
                    IpAddress = ipAddress,
                    Port = port,
                    Timeout = 5000,
                    RetryCount = 3,
                    RetryDelay = 1000
                };

                _keyenceManager = new KeyenceVisionManager(settings);

                AddLog($"Try Connect: {ipAddress}:{port}");
                bool connected = await _keyenceManager.ConnectWithRetryAsync();

                if (connected)
                {
                    _isConnected = true;
                    _lblConnectionStatus.Text = "Connection Status: Connected";
                    _lblConnectionStatus.ForeColor = Color.Green;
                    _btnConnect.Enabled = false;
                    _btnDisconnect.Enabled = true;
                    _timerStatus.Start();

                    AddLog("Connection successful!");

                    // Check initial status after connection
                    await GetInitialStatus();
                }
                else
                {
                    _lblConnectionStatus.Text = $"Connection Status: Connection Failed - {_keyenceManager.StatusMessage}";
                    _lblConnectionStatus.ForeColor = Color.Red;
                    _btnConnect.Enabled = true;
                    AddLog($"Connection Failed : {_keyenceManager.StatusMessage}");
                }
            }
            catch (Exception ex)
            {
                _lblConnectionStatus.Text = $"Connection Status: Error - {ex.Message}";
                _lblConnectionStatus.ForeColor = Color.Red;
                _btnConnect.Enabled = true;
                AddLog($"Connection Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _progressBar.Visible = false;
            }
        }

        private void Btn_Disconnect_Click(object sender, EventArgs e)
        {
            try
            {
                _timerStatus.Stop();
                _keyenceManager?.Disconnect();
                _isConnected = false;

                _lblConnectionStatus.Text = "Connection Status: Disconnected";
                _lblConnectionStatus.ForeColor = Color.Gray;
                _btnConnect.Enabled = true;
                _btnDisconnect.Enabled = false;

                AddLog("Disconnected");
            }
            catch (Exception ex)
            {
                AddLog($"Disconnection Error: {ex.Message}");
            }
        }

        private async void Btn_SendCommand_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;
            if (!_isConnected)
            {
                AddLog("Error: Keyence is not connected.");
                return;
            }

            try
            {
                _isOperationInProgress = true;
                _btnSendCommand.Enabled = false;

                if (_cmbCommands.SelectedIndex < 0)
                {
                    AddLog("Error: Please select a command.");
                    return;
                }

                var selectedCommand = _commandList[_cmbCommands.SelectedIndex];
                string command = selectedCommand.Command;
                string parameters = _txtParameters.Text.Trim();

                string fullCommand = string.IsNullOrEmpty(parameters) ? command : $"{command} {parameters}";

                AddLog($"Send Command: {fullCommand}");

                // Send command directly through client temporarily
                var client = new KeyenceEthernetClient(_txtIpAddress.Text.Trim(), int.Parse(_txtPort.Text.Trim()));
                if (!client.IsConnected)
                {
                    await client.ConnectAsync();
                }
                var response = await client.SendCommandAsync(fullCommand);
                client.Dispose();
                string responseText = response.IsSuccess ?
                    string.Join(",", response.Data) :
                    $"Error: {response.ErrorMessage}";

                _lblLastResponse.Text = $"Last Response: {responseText}";
                AddLog($"Response: {responseText}");
            }
            catch (Exception ex)
            {
                AddLog($"Command Send Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _btnSendCommand.Enabled = true;
            }
        }

        private async void Btn_Trigger_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;
            if (!_isConnected) return;

            try
            {
                _isOperationInProgress = true;
                _btnTrigger.Enabled = false;

                AddLog("Executing Trigger...");
                bool result = await _keyenceManager.TriggerInspectionAsync();
                AddLog($"Trigger Result: {(result ? "Success" : "Failed")} - {_keyenceManager.StatusMessage}");
            }
            catch (Exception ex)
            {
                AddLog($"Trigger Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _btnTrigger.Enabled = true;
            }
        }

        private async void Btn_GetStatus_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;
            if (!_isConnected) return;

            try
            {
                _isOperationInProgress = true;
                _btnGetStatus.Enabled = false;

                AddLog("Getting Status...");
                string status = await _keyenceManager.GetControllerStatusAsync();
                AddLog($"Controller Status: {status}");
            }
            catch (Exception ex)
            {
                AddLog($"Status Query Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _btnGetStatus.Enabled = true;
            }
        }

        private async void Btn_ResetError_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;
            if (!_isConnected) return;

            try
            {
                _isOperationInProgress = true;
                _btnResetError.Enabled = false;

                AddLog("Executing Error Reset...");
                bool result = await _keyenceManager.ResetErrorAsync();
                AddLog($"Error Reset Result: {(result ? "Success" : "Failed")} - {_keyenceManager.StatusMessage}");
            }
            catch (Exception ex)
            {
                AddLog($"Error Reset Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _btnResetError.Enabled = true;
            }
        }

        private void Btn_ClearLog_Click(object sender, EventArgs e)
        {
            _txtLog.Clear();
        }

        private void Cmb_Commands_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cmbCommands.SelectedIndex >= 0)
            {
                var selectedCommand = _commandList[_cmbCommands.SelectedIndex];
                _txtDescription.Text = selectedCommand.Description;
            }
        }

        private async void TimerStatus_Tick(object sender, EventArgs e)
        {
            if (_isConnected && _keyenceManager != null)
            {
                try
                {
                    // Periodically check connection status
                    if (!_keyenceManager.IsConnected)
                    {
                        _isConnected = false;
                        _lblConnectionStatus.Text = "Connection Status: Connection Lost";
                        _lblConnectionStatus.ForeColor = Color.Red;
                        _btnConnect.Enabled = true;
                        _btnDisconnect.Enabled = false;
                        _timerStatus.Stop();
                        AddLog("Connection has been lost.");
                    }
                }
                catch
                {
                    // Ignore errors during status check
                }
            }
        }

        private async Task GetInitialStatus()
        {
            try
            {
                string status = await _keyenceManager.GetControllerStatusAsync();
                AddLog($"Initial Status: {status}");
            }
            catch (Exception ex)
            {
                AddLog($"Initial Status Check Error: {ex.Message}");
            }
        }

        private void AddLog(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AddLog), message);
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string logMessage = $"[{timestamp}] {message}";

            _txtLog.AppendText(logMessage + Environment.NewLine);
            _txtLog.SelectionStart = _txtLog.Text.Length;
            _txtLog.ScrollToCaret();
        }

        public void Open()
        {
            // Tasks to perform when the view is opened
        }

        public void Close()
        {
            try
            {
                _timerStatus?.Stop();
                _keyenceManager?.Disconnect();
            }
            catch (Exception ex)
            {
                AddLog($"Close Error: {ex.Message}");
            }
        }

        public void Release()
        {
            try
            {
                _timerStatus?.Stop();
                _timerStatus?.Dispose();
                _keyenceManager?.Dispose();
            }
            catch (Exception ex)
            {
                AddLog($"Release Error: {ex.Message}");
            }
        }

        public void OnTick()
        {
            // Tasks to perform periodically
        }

        public void Get()
        {
            // Get data
        }

        public void Set()
        {
            // Set data
        }
    }

    public class CommandInfo
    {
        public string Command { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }

        public CommandInfo(string command, string name, string description)
        {
            Command = command;
            Name = name;
            Description = description;
        }
    }
}

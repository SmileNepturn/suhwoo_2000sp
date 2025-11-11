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
        private Timer _statusTimer;
        private bool _isConnected = false;
        private List<CommandInfo> _commandList;

        public VwVision_KeyenceTest()
        {
            InitializeComponent();
            InitializeCommandList();
            InitializeKeyenceManager();
            InitializeTimer();
        }

        private void InitializeCommandList()
        {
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
            _statusTimer = new Timer();
            _statusTimer.Interval = 1000; // 1초마다 상태 확인
            _statusTimer.Tick += StatusTimer_Tick;
        }

        private async void BtnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                _progressBar.Visible = true;
                _btnConnect.Enabled = false;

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

                AddLog($"연결 시도: {ipAddress}:{port}");
                bool connected = await _keyenceManager.ConnectWithRetryAsync();

                if (connected)
                {
                    _isConnected = true;
                    _lblConnectionStatus.Text = "연결 상태: 연결됨";
                    _lblConnectionStatus.ForeColor = Color.Green;
                    _btnConnect.Enabled = false;
                    _btnDisconnect.Enabled = true;
                    _statusTimer.Start();

                    AddLog("연결 성공!");

                    // 연결 후 초기 상태 확인
                    await GetInitialStatus();
                }
                else
                {
                    _lblConnectionStatus.Text = $"연결 상태: 연결 실패 - {_keyenceManager.StatusMessage}";
                    _lblConnectionStatus.ForeColor = Color.Red;
                    _btnConnect.Enabled = true;
                    AddLog($"연결 실패: {_keyenceManager.StatusMessage}");
                }
            }
            catch (Exception ex)
            {
                _lblConnectionStatus.Text = $"연결 상태: 오류 - {ex.Message}";
                _lblConnectionStatus.ForeColor = Color.Red;
                _btnConnect.Enabled = true;
                AddLog($"연결 오류: {ex.Message}");
            }
            finally
            {
                _progressBar.Visible = false;
            }
        }

        private void BtnDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                _statusTimer.Stop();
                _keyenceManager?.Disconnect();
                _isConnected = false;

                _lblConnectionStatus.Text = "연결 상태: 연결 해제됨";
                _lblConnectionStatus.ForeColor = Color.Gray;
                _btnConnect.Enabled = true;
                _btnDisconnect.Enabled = false;

                AddLog("연결 해제됨");
            }
            catch (Exception ex)
            {
                AddLog($"연결 해제 오류: {ex.Message}");
            }
        }

        private async void BtnSendCommand_Click(object sender, EventArgs e)
        {
            if (!_isConnected)
            {
                AddLog("오류: 키엔스가 연결되지 않았습니다.");
                return;
            }

            try
            {
                if (_cmbCommands.SelectedIndex < 0)
                {
                    AddLog("오류: 명령어를 선택해주세요.");
                    return;
                }

                var selectedCommand = _commandList[_cmbCommands.SelectedIndex];
                string command = selectedCommand.Command;
                string parameters = _txtParameters.Text.Trim();

                string fullCommand = string.IsNullOrEmpty(parameters) ? command : $"{command} {parameters}";

                AddLog($"명령 전송: {fullCommand}");

                // 임시로 직접 클라이언트를 통해 명령 전송
                var client = new KeyenceEthernetClient(_txtIpAddress.Text.Trim(), int.Parse(_txtPort.Text.Trim()));
                if (!client.IsConnected)
                {
                    await client.ConnectAsync();
                }
                var response = await client.SendCommandAsync(fullCommand);
                client.Dispose();
                string responseText = response.IsSuccess ?
                    string.Join(",", response.Data) :
                    $"오류: {response.ErrorMessage}";

                _lblLastResponse.Text = $"마지막 응답: {responseText}";
                AddLog($"응답: {responseText}");
            }
            catch (Exception ex)
            {
                AddLog($"명령 전송 오류: {ex.Message}");
            }
        }

        private async void BtnTrigger_Click(object sender, EventArgs e)
        {
            if (!_isConnected) return;

            try
            {
                AddLog("트리거 실행...");
                bool result = await _keyenceManager.TriggerInspectionAsync();
                AddLog($"트리거 결과: {(result ? "성공" : "실패")} - {_keyenceManager.StatusMessage}");
            }
            catch (Exception ex)
            {
                AddLog($"트리거 오류: {ex.Message}");
            }
        }

        private async void BtnGetStatus_Click(object sender, EventArgs e)
        {
            if (!_isConnected) return;

            try
            {
                AddLog("상태 조회 중...");
                string status = await _keyenceManager.GetControllerStatusAsync();
                AddLog($"컨트롤러 상태: {status}");
            }
            catch (Exception ex)
            {
                AddLog($"상태 조회 오류: {ex.Message}");
            }
        }

        private async void BtnResetError_Click(object sender, EventArgs e)
        {
            if (!_isConnected) return;

            try
            {
                AddLog("에러 리셋 실행...");
                bool result = await _keyenceManager.ResetErrorAsync();
                AddLog($"에러 리셋 결과: {(result ? "성공" : "실패")} - {_keyenceManager.StatusMessage}");
            }
            catch (Exception ex)
            {
                AddLog($"에러 리셋 오류: {ex.Message}");
            }
        }

        private void BtnClearLog_Click(object sender, EventArgs e)
        {
            _txtLog.Clear();
        }

        private void CmbCommands_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cmbCommands.SelectedIndex >= 0)
            {
                var selectedCommand = _commandList[_cmbCommands.SelectedIndex];
                _txtDescription.Text = selectedCommand.Description;
            }
        }

        private async void StatusTimer_Tick(object sender, EventArgs e)
        {
            if (_isConnected && _keyenceManager != null)
            {
                try
                {
                    // 주기적으로 연결 상태 확인
                    if (!_keyenceManager.IsConnected)
                    {
                        _isConnected = false;
                        _lblConnectionStatus.Text = "연결 상태: 연결 끊어짐";
                        _lblConnectionStatus.ForeColor = Color.Red;
                        _btnConnect.Enabled = true;
                        _btnDisconnect.Enabled = false;
                        _statusTimer.Stop();
                        AddLog("연결이 끊어졌습니다.");
                    }
                }
                catch
                {
                    // 상태 확인 중 오류는 무시
                }
            }
        }

        private async Task GetInitialStatus()
        {
            try
            {
                string status = await _keyenceManager.GetControllerStatusAsync();
                AddLog($"초기 상태: {status}");
            }
            catch (Exception ex)
            {
                AddLog($"초기 상태 확인 오류: {ex.Message}");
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
            // View가 열릴 때 수행할 작업
        }

        public void Close()
        {
            try
            {
                _statusTimer?.Stop();
                _keyenceManager?.Disconnect();
            }
            catch (Exception ex)
            {
                AddLog($"Close 오류: {ex.Message}");
            }
        }

        public void Release()
        {
            try
            {
                _statusTimer?.Stop();
                _statusTimer?.Dispose();
                _keyenceManager?.Dispose();
            }
            catch (Exception ex)
            {
                AddLog($"Release 오류: {ex.Message}");
            }
        }

        public void OnTick()
        {
            // 주기적으로 수행할 작업
        }

        public void Get()
        {
            // 데이터 가져오기
        }

        public void Set()
        {
            // 데이터 설정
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
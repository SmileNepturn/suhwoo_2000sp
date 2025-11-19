using System;
using System.Collections.Generic;
using System.Drawing;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Windows.Forms;

namespace SW25.GUI
{
    #region ========== Light Settings and Controllers ==========

    /// <summary>
    /// Serial 기반 조명 컨트롤러 설정 (RS-232)
    /// </summary>
    public class SimpleLightingSetting
    {
        public string Port { get; set; } = "COM1";
        public int BaudRate { get; set; } = 19200;
        public int ReadTimeout { get; set; } = 1000;
        public int RetryCount { get; set; } = 3;
        public bool AutoReconnect { get; set; } = true;
        public bool DebugMode { get; set; } = false;
        public Dictionary<int, int> InitialBrightness { get; set; } =
            new Dictionary<int, int> { { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 } };
    }

    /// <summary>
    /// TCP/IP 기반 조명 컨트롤러 설정
    /// </summary>
    public class TcpLightingSetting
    {
        public string IpAddress { get; set; } = "192.168.0.10";
        public int Port { get; set; } = 8500;
        public int ReadTimeout { get; set; } = 1000;
        public int RetryCount { get; set; } = 3;
        public bool AutoReconnect { get; set; } = true;
        public bool DebugMode { get; set; } = false;
        public Dictionary<int, int> InitialBrightness { get; set; } =
            new Dictionary<int, int> { { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 } };
    }

    /// <summary>
    /// Serial RS-232 기반 조명 컨트롤러
    /// PWM 컨트롤러와 RS-232 통신을 위한 기본 기능 제공
    /// </summary>
    public class SimpleLightingController : IDisposable
    {
        private System.IO.Ports.SerialPort _serial;
        private readonly object _lock = new object();
        private SimpleLightingSetting _setting;

        public bool IsOpen => _serial?.IsOpen ?? false;
        public string StatusMessage { get; private set; } = "초기화됨";

        public SimpleLightingController(SimpleLightingSetting setting)
        {
            _setting = setting ?? throw new ArgumentNullException(nameof(setting));
        }

        public bool Open()
        {
            return Open(_setting.Port, _setting.BaudRate);
        }

        public bool Open(string port, int baud)
        {
            try
            {
                if (IsOpen)
                {
                    StatusMessage = "이미 연결됨";
                    return true;
                }

                _serial = new System.IO.Ports.SerialPort(port, baud, System.IO.Ports.Parity.None, 8, System.IO.Ports.StopBits.One)
                {
                    ReadTimeout = _setting.ReadTimeout,
                    WriteTimeout = _setting.ReadTimeout,
                    NewLine = "\r",
                    Encoding = Encoding.ASCII
                };

                _serial.Open();

                if (_serial.IsOpen)
                {
                    StatusMessage = $"연결 성공: {port} @ {baud}";
                    return true;
                }
                else
                {
                    StatusMessage = "연결 실패";
                    return false;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"연결 오류: {ex.Message}";
                return false;
            }
        }

        public void Close()
        {
            try
            {
                if (_serial != null && _serial.IsOpen)
                {
                    for (int i = 1; i <= 4; i++)
                    {
                        SetChannelBrightness(i, 0);
                    }

                    _serial.Close();
                    StatusMessage = "연결 종료됨";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"종료 오류: {ex.Message}";
            }
        }

        public bool SetChannelBrightness(int channel, int brightness)
        {
            if (!ValidateChannelAndBrightness(channel, brightness))
                return false;

            lock (_lock)
            {
                try
                {
                    string command = BuildChannelCommand(channel, brightness);
                    string response = SendCommandInternal(command);
                    return ParseResponse(response, channel, brightness);
                }
                catch (Exception ex)
                {
                    StatusMessage = $"채널 {channel} 설정 실패: {ex.Message}";
                    return false;
                }
            }
        }

        private bool ValidateChannelAndBrightness(int channel, int brightness)
        {
            if (channel < 1 || channel > 4)
            {
                StatusMessage = "잘못된 채널 번호 (1~4)";
                return false;
            }

            if (brightness < 0 || brightness > 99)
            {
                StatusMessage = "잘못된 밝기 값 (0~99)";
                return false;
            }

            if (!IsOpen)
            {
                StatusMessage = "장치가 연결되지 않음";
                return false;
            }

            return true;
        }

        private string BuildChannelCommand(int channel, int brightness)
        {
            return $"L{channel}{brightness:D3}\r";
        }

        private string SendCommandInternal(string command, int timeoutMs = -1)
        {
            if (!IsOpen)
                throw new InvalidOperationException("장치가 연결되지 않음");

            int timeout = timeoutMs > 0 ? timeoutMs : _setting.ReadTimeout;

            try
            {
                _serial.DiscardInBuffer();
                _serial.DiscardOutBuffer();
                _serial.Write(command);

                if (_setting.DebugMode)
                {
                    StatusMessage = $"전송: {command.Replace("\r", "\\r")}";
                }

                var sw = System.Diagnostics.Stopwatch.StartNew();
                StringBuilder response = new StringBuilder();

                while (sw.ElapsedMilliseconds < timeout)
                {
                    if (_serial.BytesToRead > 0)
                    {
                        char c = (char)_serial.ReadByte();
                        response.Append(c);

                        if (c == '\r')
                        {
                            string result = response.ToString();

                            if (_setting.DebugMode)
                            {
                                StatusMessage = $"수신: {result.Replace("\r", "\\r")}";
                            }

                            return result;
                        }
                    }
                    Thread.Sleep(10);
                }

                throw new TimeoutException($"응답 타임아웃 ({timeout}ms)");
            }
            catch (Exception ex)
            {
                throw new Exception($"통신 오류: {ex.Message}");
            }
        }

        private bool ParseResponse(string response, int expectedChannel, int expectedBrightness)
        {
            if (string.IsNullOrEmpty(response) || response.Length < 5)
                return false;

            try
            {
                char stx = response[0];
                int channel = int.Parse(response[1].ToString());
                int brightness = int.Parse(response.Substring(2, 3));

                switch (stx)
                {
                    case 'L':
                        StatusMessage = $"채널 {channel}: {brightness}% 설정 완료";
                        return channel == expectedChannel;

                    case 'M':
                        StatusMessage = $"로컬 모드 상태 (채널 {channel}: {brightness}%)";
                        return false;

                    case 'E':
                        int errorCode = int.Parse(response.Substring(1, 1));
                        StatusMessage = GetErrorMessage(errorCode);
                        return false;

                    default:
                        StatusMessage = $"알 수 없는 응답: {response}";
                        return false;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"응답 파싱 오류: {ex.Message}";
                return false;
            }
        }

        private string GetErrorMessage(int errorCode)
        {
            switch (errorCode)
            {
                case 1:
                    return "오류 1: 잘못된 채널 번호";
                case 2:
                    return "오류 2: 데이터 범위 초과 (0~99)";
                case 3:
                    return "오류 3: 잘못된 명령어";
                default:
                    return $"알 수 없는 오류 코드: {errorCode}";
            }
        }

        public void Dispose()
        {
            Close();
            _serial?.Dispose();
        }
    }

    /// <summary>
    /// TCP/IP 기반 조명 컨트롤러
    /// SimpleLightingController와 동일한 인터페이스 제공
    /// 프로토콜은 추후 구현 예정
    /// </summary>
    public class TcpLightingController : IDisposable
    {
        private TcpClient _tcpClient;
        private NetworkStream _networkStream;
        private readonly object _lock = new object();
        private TcpLightingSetting _setting;

        public bool IsOpen => _tcpClient?.Connected ?? false;
        public string StatusMessage { get; private set; } = "초기화됨";

        public TcpLightingController(TcpLightingSetting setting)
        {
            _setting = setting ?? throw new ArgumentNullException(nameof(setting));
        }

        public bool Open()
        {
            return Open(_setting.IpAddress, _setting.Port);
        }

        public bool Open(string ipAddress, int port)
        {
            try
            {
                if (IsOpen)
                {
                    StatusMessage = "이미 연결됨";
                    return true;
                }

                _tcpClient = new TcpClient();
                _tcpClient.ReceiveTimeout = _setting.ReadTimeout;
                _tcpClient.SendTimeout = _setting.ReadTimeout;

                IAsyncResult result = _tcpClient.BeginConnect(ipAddress, port, null, null);
                bool success = result.AsyncWaitHandle.WaitOne(TimeSpan.FromMilliseconds(_setting.ReadTimeout));

                if (!success || !_tcpClient.Connected)
                {
                    _tcpClient?.Close();
                    _tcpClient = null;
                    StatusMessage = "연결 실패";
                    return false;
                }

                _tcpClient.EndConnect(result);
                _networkStream = _tcpClient.GetStream();

                StatusMessage = $"연결 성공: {ipAddress}:{port}";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"연결 오류: {ex.Message}";
                _tcpClient?.Close();
                _tcpClient = null;
                return false;
            }
        }

        public void Close()
        {
            try
            {
                if (IsOpen)
                {
                    for (int i = 1; i <= 4; i++)
                    {
                        SetChannelBrightness(i, 0);
                    }
                }

                _networkStream?.Close();
                _tcpClient?.Close();
                StatusMessage = "연결 종료됨";
            }
            catch (Exception ex)
            {
                StatusMessage = $"종료 오류: {ex.Message}";
            }
        }

        public bool SetChannelBrightness(int channel, int brightness)
        {
            if (!ValidateChannelAndBrightness(channel, brightness))
                return false;

            lock (_lock)
            {
                try
                {
                    string command = BuildChannelCommand(channel, brightness);
                    string response = SendCommandInternal(command);
                    return ParseResponse(response, channel, brightness);
                }
                catch (Exception ex)
                {
                    StatusMessage = $"채널 {channel} 설정 실패: {ex.Message}";
                    return false;
                }
            }
        }

        private bool ValidateChannelAndBrightness(int channel, int brightness)
        {
            if (channel < 1 || channel > 4)
            {
                StatusMessage = "잘못된 채널 번호 (1~4)";
                return false;
            }

            if (brightness < 0 || brightness > 99)
            {
                StatusMessage = "잘못된 밝기 값 (0~99)";
                return false;
            }

            if (!IsOpen)
            {
                StatusMessage = "장치가 연결되지 않음";
                return false;
            }

            return true;
        }

        private string BuildChannelCommand(int channel, int brightness)
        {
            return $"L{channel}{brightness:D3}\r";
        }

        private string SendCommandInternal(string command, int timeoutMs = -1)
        {
            if (!IsOpen)
                throw new InvalidOperationException("장치가 연결되지 않음");

            int timeout = timeoutMs > 0 ? timeoutMs : _setting.ReadTimeout;

            try
            {
                byte[] commandBytes = Encoding.ASCII.GetBytes(command);
                _networkStream.Write(commandBytes, 0, commandBytes.Length);
                _networkStream.Flush();

                if (_setting.DebugMode)
                {
                    StatusMessage = $"전송: {command.Replace("\r", "\\r")}";
                }

                var sw = System.Diagnostics.Stopwatch.StartNew();
                StringBuilder response = new StringBuilder();
                byte[] buffer = new byte[1];

                while (sw.ElapsedMilliseconds < timeout)
                {
                    if (_networkStream.DataAvailable)
                    {
                        int bytesRead = _networkStream.Read(buffer, 0, 1);
                        if (bytesRead == 0)
                            break;

                        char c = (char)buffer[0];
                        response.Append(c);

                        if (c == '\r')
                        {
                            string result = response.ToString();

                            if (_setting.DebugMode)
                            {
                                StatusMessage = $"수신: {result.Replace("\r", "\\r")}";
                            }

                            return result;
                        }
                    }
                    Thread.Sleep(10);
                }

                throw new TimeoutException($"응답 타임아웃 ({timeout}ms)");
            }
            catch (Exception ex)
            {
                throw new Exception($"통신 오류: {ex.Message}");
            }
        }

        private bool ParseResponse(string response, int expectedChannel, int expectedBrightness)
        {
            if (string.IsNullOrEmpty(response) || response.Length < 5)
                return false;

            try
            {
                char stx = response[0];
                int channel = int.Parse(response[1].ToString());
                int brightness = int.Parse(response.Substring(2, 3));

                switch (stx)
                {
                    case 'L':
                        StatusMessage = $"채널 {channel}: {brightness}% 설정 완료";
                        return channel == expectedChannel;

                    case 'M':
                        StatusMessage = $"로컬 모드 상태 (채널 {channel}: {brightness}%)";
                        return false;

                    case 'E':
                        int errorCode = int.Parse(response.Substring(1, 1));
                        StatusMessage = GetErrorMessage(errorCode);
                        return false;

                    default:
                        StatusMessage = $"알 수 없는 응답: {response}";
                        return false;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"응답 파싱 오류: {ex.Message}";
                return false;
            }
        }

        private string GetErrorMessage(int errorCode)
        {
            switch (errorCode)
            {
                case 1:
                    return "오류 1: 잘못된 채널 번호";
                case 2:
                    return "오류 2: 데이터 범위 초과 (0~99)";
                case 3:
                    return "오류 3: 잘못된 명령어";
                default:
                    return $"알 수 없는 오류 코드: {errorCode}";
            }
        }

        public void Dispose()
        {
            Close();
            _networkStream?.Dispose();
            _tcpClient?.Dispose();
        }
    }

    #endregion

    public partial class LightingSettingsForm : Form
    {
        private SimpleLightingSetting _setting;

        // UI 컨트롤들
        private GroupBox _groupBoxConnection;
        private Label _lblBaudRate;
        private ComboBox _comboBaudRate;
        private Label _lblTimeout;
        private NumericUpDown _numTimeout;
        private Label _lblRetryCount;
        private NumericUpDown _numRetryCount;
        private CheckBox _chkAutoReconnect;
        private CheckBox _chkDebugMode;

        private GroupBox _groupBoxChannels;
        private Label _lblCh1;
        private NumericUpDown _numCh1;
        private Label _lblCh2;
        private NumericUpDown _numCh2;
        private Label _lblCh3;
        private NumericUpDown _numCh3;
        private Label _lblCh4;
        private NumericUpDown _numCh4;

        private Button _btnOK;
        private Button _btnCancel;
        private Button _btnReset;

        public LightingSettingsForm(SimpleLightingSetting setting)
        {
            _setting = new SimpleLightingSetting
            {
                Port = setting.Port,
                BaudRate = setting.BaudRate,
                ReadTimeout = setting.ReadTimeout,
                RetryCount = setting.RetryCount,
                AutoReconnect = setting.AutoReconnect,
                DebugMode = setting.DebugMode,
                InitialBrightness = new System.Collections.Generic.Dictionary<int, int>(setting.InitialBrightness)
            };

            InitializeComponent();
            LoadSettings();
        }

        private void InitializeComponent()
        {
            this.Text = "조명 고급 설정";
            this.Size = new Size(400, 450);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = FormStartPosition.CenterParent;

            CreateConnectionGroup();
            CreateChannelGroup();
            CreateButtons();
        }

        private void CreateConnectionGroup()
        {
            _groupBoxConnection = new GroupBox
            {
                Text = "통신 설정",
                Location = new Point(10, 10),
                Size = new Size(360, 180)
            };

            _lblBaudRate = new Label
            {
                Text = "Baud Rate:",
                Location = new Point(10, 25),
                Size = new Size(80, 20)
            };

            _comboBaudRate = new ComboBox
            {
                Location = new Point(100, 22),
                Size = new Size(100, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            _comboBaudRate.Items.AddRange(new object[] { "9600", "19200", "38400", "57600", "115200" });

            _lblTimeout = new Label
            {
                Text = "Timeout (ms):",
                Location = new Point(220, 25),
                Size = new Size(80, 20)
            };

            _numTimeout = new NumericUpDown
            {
                Location = new Point(300, 22),
                Size = new Size(50, 25),
                Minimum = 100,
                Maximum = 10000,
                Increment = 100
            };

            _lblRetryCount = new Label
            {
                Text = "재시도 횟수:",
                Location = new Point(10, 55),
                Size = new Size(80, 20)
            };

            _numRetryCount = new NumericUpDown
            {
                Location = new Point(100, 52),
                Size = new Size(50, 25),
                Minimum = 0,
                Maximum = 10
            };

            _chkAutoReconnect = new CheckBox
            {
                Text = "자동 재연결",
                Location = new Point(10, 85),
                Size = new Size(100, 20)
            };

            _chkDebugMode = new CheckBox
            {
                Text = "디버그 모드",
                Location = new Point(120, 85),
                Size = new Size(100, 20)
            };

            _groupBoxConnection.Controls.AddRange(new Control[]
            {
                _lblBaudRate, _comboBaudRate, _lblTimeout, _numTimeout,
                _lblRetryCount, _numRetryCount, _chkAutoReconnect, _chkDebugMode
            });

            this.Controls.Add(_groupBoxConnection);
        }

        private void CreateChannelGroup()
        {
            _groupBoxChannels = new GroupBox
            {
                Text = "초기 밝기 설정 (0~99)",
                Location = new Point(10, 200),
                Size = new Size(360, 120)
            };

            // 채널 1
            _lblCh1 = new Label
            {
                Text = "CH1:",
                Location = new Point(10, 25),
                Size = new Size(40, 20)
            };

            _numCh1 = new NumericUpDown
            {
                Location = new Point(50, 22),
                Size = new Size(50, 25),
                Minimum = 0,
                Maximum = 99
            };

            // 채널 2
            _lblCh2 = new Label
            {
                Text = "CH2:",
                Location = new Point(120, 25),
                Size = new Size(40, 20)
            };

            _numCh2 = new NumericUpDown
            {
                Location = new Point(160, 22),
                Size = new Size(50, 25),
                Minimum = 0,
                Maximum = 99
            };

            // 채널 3
            _lblCh3 = new Label
            {
                Text = "CH3:",
                Location = new Point(10, 55),
                Size = new Size(40, 20)
            };

            _numCh3 = new NumericUpDown
            {
                Location = new Point(50, 52),
                Size = new Size(50, 25),
                Minimum = 0,
                Maximum = 99
            };

            // 채널 4
            _lblCh4 = new Label
            {
                Text = "CH4:",
                Location = new Point(120, 55),
                Size = new Size(40, 20)
            };

            _numCh4 = new NumericUpDown
            {
                Location = new Point(160, 52),
                Size = new Size(50, 25),
                Minimum = 0,
                Maximum = 99
            };

            _groupBoxChannels.Controls.AddRange(new Control[]
            {
                _lblCh1, _numCh1, _lblCh2, _numCh2,
                _lblCh3, _numCh3, _lblCh4, _numCh4
            });

            this.Controls.Add(_groupBoxChannels);
        }

        private void CreateButtons()
        {
            _btnOK = new Button
            {
                Text = "확인",
                Location = new Point(120, 350),
                Size = new Size(75, 30),
                DialogResult = DialogResult.OK
            };
            _btnOK.Click += BtnOK_Click;

            _btnCancel = new Button
            {
                Text = "취소",
                Location = new Point(205, 350),
                Size = new Size(75, 30),
                DialogResult = DialogResult.Cancel
            };

            _btnReset = new Button
            {
                Text = "기본값",
                Location = new Point(290, 350),
                Size = new Size(75, 30)
            };
            _btnReset.Click += BtnReset_Click;

            this.Controls.AddRange(new Control[] { _btnOK, _btnCancel, _btnReset });
            this.AcceptButton = _btnOK;
            this.CancelButton = _btnCancel;
        }

        private void LoadSettings()
        {
            _comboBaudRate.Text = _setting.BaudRate.ToString();
            _numTimeout.Value = _setting.ReadTimeout;
            _numRetryCount.Value = _setting.RetryCount;
            _chkAutoReconnect.Checked = _setting.AutoReconnect;
            _chkDebugMode.Checked = _setting.DebugMode;

            _numCh1.Value = _setting.InitialBrightness.ContainsKey(1) ? _setting.InitialBrightness[1] : 0;
            _numCh2.Value = _setting.InitialBrightness.ContainsKey(2) ? _setting.InitialBrightness[2] : 0;
            _numCh3.Value = _setting.InitialBrightness.ContainsKey(3) ? _setting.InitialBrightness[3] : 0;
            _numCh4.Value = _setting.InitialBrightness.ContainsKey(4) ? _setting.InitialBrightness[4] : 0;
        }

        private void BtnOK_Click(object sender, EventArgs e)
        {
            try
            {
                // 설정값들을 업데이트
                _setting.BaudRate = int.Parse(_comboBaudRate.Text);
                _setting.ReadTimeout = (int)_numTimeout.Value;
                _setting.RetryCount = (int)_numRetryCount.Value;
                _setting.AutoReconnect = _chkAutoReconnect.Checked;
                _setting.DebugMode = _chkDebugMode.Checked;

                _setting.InitialBrightness[1] = (int)_numCh1.Value;
                _setting.InitialBrightness[2] = (int)_numCh2.Value;
                _setting.InitialBrightness[3] = (int)_numCh3.Value;
                _setting.InitialBrightness[4] = (int)_numCh4.Value;

                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"설정 저장 중 오류: {ex.Message}", "설정 오류",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnReset_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("모든 설정을 기본값으로 되돌리시겠습니까?", "설정 초기화",
                              MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                _setting = new SimpleLightingSetting(); // 기본값으로 재생성
                LoadSettings();
            }
        }

        public SimpleLightingSetting GetSettings()
        {
            return _setting;
        }
    }
}
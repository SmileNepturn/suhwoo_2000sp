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
using System.IO.Ports;

namespace SW25.GUI
{
    public partial class VwVision_Lighting : UserControl, IViewControl
    {
        private struct LightingPattern
        {
            public string Name;
            public int WhiteValue;

            public LightingPattern(string name, int whiteValue)
            {
                Name = name;
                WhiteValue = whiteValue;
            }
        }

        private List<LightingPattern> _savedPatterns;
        private bool _isUpdatingFromCode;
        private bool _isOperationInProgress = false;

        // 조명 컨트롤러 관련
        private SimpleLightingController _lightingController;
        private SimpleLightingSetting _lightingSetting;
        private Timer _timerStatus;

        // 추가 UI 컨트롤들
        private GroupBox _groupBoxConnection;
        private Label _lblConnectionStatus;
        private Label _lblStatusValue;
        private Label _lblComPort;
        private ComboBox _comboBoxComPort;
        private Button _btnConnect;
        private Button _btnDisconnect;
        private Button _btnRefresh;
        private Button _btnSettings;

        public VwVision_Lighting()
        {
            InitializeComponent();
            InitializeAdditionalUI();
            InitializeLightingController();
            InitializeLightingSystem();
            InitializeEventHandlers();
            InitializeStatusTimer();
        }

        private void InitializeAdditionalUI()
        {
            // 연결 상태 그룹박스 생성
            _groupBoxConnection = new GroupBox
            {
                Text = "조명 연결 상태",
                Location = new Point(10, 10),
                Size = new Size(300, 150),
                Font = new Font("맑은 고딕", 9F, FontStyle.Bold)
            };

            // 연결 상태 라벨
            _lblConnectionStatus = new Label
            {
                Text = "연결 상태:",
                Location = new Point(10, 25),
                Size = new Size(70, 20),
                Font = new Font("맑은 고딕", 9F)
            };

            _lblStatusValue = new Label
            {
                Text = "연결 안됨",
                Location = new Point(90, 25),
                Size = new Size(200, 20),
                Font = new Font("맑은 고딕", 9F),
                ForeColor = Color.Red
            };

            // COM 포트 라벨
            _lblComPort = new Label
            {
                Text = "COM 포트:",
                Location = new Point(10, 55),
                Size = new Size(70, 20),
                Font = new Font("맑은 고딕", 9F)
            };

            // COM 포트 콤보박스
            _comboBoxComPort = new ComboBox
            {
                Location = new Point(90, 52),
                Size = new Size(80, 25),
                DropDownStyle = ComboBoxStyle.DropDownList
            };

            // 새로고침 버튼
            _btnRefresh = new Button
            {
                Text = "새로고침",
                Location = new Point(180, 52),
                Size = new Size(70, 25),
                Font = new Font("맑은 고딕", 8F)
            };

            // 연결 버튼
            _btnConnect = new Button
            {
                Text = "연결",
                Location = new Point(10, 90),
                Size = new Size(60, 30),
                Font = new Font("맑은 고딕", 9F),
                BackColor = Color.LightGreen
            };

            // 연결해제 버튼
            _btnDisconnect = new Button
            {
                Text = "연결해제",
                Location = new Point(80, 90),
                Size = new Size(70, 30),
                Font = new Font("맑은 고딕", 9F),
                BackColor = Color.LightCoral,
                Enabled = false
            };

            // 설정 버튼
            _btnSettings = new Button
            {
                Text = "고급설정",
                Location = new Point(160, 90),
                Size = new Size(70, 30),
                Font = new Font("맑은 고딕", 9F)
            };

            // 이벤트 핸들러 연결
            _btnConnect.Click += BtnConnect_Click;
            _btnDisconnect.Click += BtnDisconnect_Click;
            _btnRefresh.Click += BtnRefresh_Click;
            _btnSettings.Click += BtnSettings_Click;

            // 그룹박스에 컨트롤 추가
            _groupBoxConnection.Controls.AddRange(new Control[]
            {
                _lblConnectionStatus, _lblStatusValue,
                _lblComPort, _comboBoxComPort, _btnRefresh,
                _btnConnect, _btnDisconnect, _btnSettings
            });

            // 폼에 그룹박스 추가
            this.Controls.Add(_groupBoxConnection);

            // COM 포트 목록 초기화
            RefreshComPorts();
        }

        private void InitializeLightingSystem()
        {
            _savedPatterns = new List<LightingPattern>();
            _isUpdatingFromCode = false;

            trackBar_Ch1.Minimum = 0;
            trackBar_Ch1.Maximum = 100;
            trackBar_Ch1.Value = 0;

            LoadDefaultPatterns();
            UpdateAllChannelValues();
        }

        private void InitializeEventHandlers()
        {
            trackBar_Ch1.ValueChanged += TrackBar_Ch1_ValueChanged;
            // Ch2, Ch3, Ch4는 White 조명 단일 채널로 변경으로 인해 이벤트 핸들러 제거
            txt_Ch1_Value.TextChanged += Txt_Ch1_Value_TextChanged;

            btn_AllOn.Click += Btn_AllOn_Click;
            btn_AllOff.Click += Btn_AllOff_Click;
            btn_SavePattern.Click += Btn_SavePattern_Click;
            btn_LoadPattern.Click += Btn_LoadPattern_Click;

            comboBox_Pattern.SelectedIndexChanged += ComboBox_Pattern_SelectedIndexChanged;
        }

        private void TrackBar_Ch1_ValueChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode)
            {
                txt_Ch1_Value.Text = trackBar_Ch1.Value.ToString();
                SetWhiteLightBrightness(trackBar_Ch1.Value);
            }
        }

        // Ch2, Ch3, Ch4 관련 이벤트 핸들러들은 White 조명 단일 채널로 변경으로 인해 제거됨

        private void Txt_Ch1_Value_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode && int.TryParse(txt_Ch1_Value.Text, out int value))
            {
                if (value >= 0 && value <= 100)
                {
                    _isUpdatingFromCode = true;
                    trackBar_Ch1.Value = value;
                    SetWhiteLightBrightness(value);
                    _isUpdatingFromCode = false;
                }
            }
        }

        // Ch2, Ch3, Ch4 텍스트박스 이벤트 핸들러들은 White 조명 단일 채널로 변경으로 인해 제거됨

        private void Btn_AllOn_Click(object sender, EventArgs e)
        {
            SetWhiteLight(100);
        }

        private void Btn_AllOff_Click(object sender, EventArgs e)
        {
            SetWhiteLight(0);
        }

        private void Btn_SavePattern_Click(object sender, EventArgs e)
        {
            string defaultName = "Pattern_" + (_savedPatterns.Count + 1);
            string patternName = ShowInputDialog("Enter pattern name:", "Save Lighting Pattern", defaultName);

            if (!string.IsNullOrEmpty(patternName))
            {
                LightingPattern newPattern = new LightingPattern(
                    patternName,
                    trackBar_Ch1.Value);

                _savedPatterns.Add(newPattern);
                UpdatePatternComboBox();
                MessageBox.Show($"Pattern '{patternName}' saved successfully!", "Save Complete",
                              MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string ShowInputDialog(string title, string promptText, string defaultValue)
        {
            Form inputForm = new Form();
            inputForm.Width = 400;
            inputForm.Height = 150;
            inputForm.FormBorderStyle = FormBorderStyle.FixedDialog;
            inputForm.Text = title;
            inputForm.StartPosition = FormStartPosition.CenterParent;
            inputForm.MaximizeBox = false;
            inputForm.MinimizeBox = false;

            Label label = new Label() { Left = 20, Top = 20, Text = promptText, Width = 350 };
            TextBox textBox = new TextBox() { Left = 20, Top = 45, Width = 350, Text = defaultValue };
            Button okButton = new Button() { Text = "OK", Left = 220, Width = 75, Top = 75, DialogResult = DialogResult.OK };
            Button cancelButton = new Button() { Text = "Cancel", Left = 300, Width = 75, Top = 75, DialogResult = DialogResult.Cancel };

            okButton.Click += (sender, e) => { inputForm.Close(); };
            cancelButton.Click += (sender, e) => { inputForm.Close(); };

            inputForm.Controls.Add(textBox);
            inputForm.Controls.Add(label);
            inputForm.Controls.Add(okButton);
            inputForm.Controls.Add(cancelButton);
            inputForm.AcceptButton = okButton;
            inputForm.CancelButton = cancelButton;

            return inputForm.ShowDialog() == DialogResult.OK ? textBox.Text : "";
        }

        private void Btn_LoadPattern_Click(object sender, EventArgs e)
        {
            if (comboBox_Pattern.SelectedIndex >= 0 && comboBox_Pattern.SelectedIndex < _savedPatterns.Count)
            {
                LightingPattern selectedPattern = _savedPatterns[comboBox_Pattern.SelectedIndex];
                LoadPattern(selectedPattern);
            }
        }

        private void Cmb_Pattern_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SetWhiteLight(int brightness)
        {
            _isUpdatingFromCode = true;

            trackBar_Ch1.Value = brightness;
            txt_Ch1_Value.Text = brightness.ToString();

            _isUpdatingFromCode = false;

            SetWhiteLightBrightness(brightness);
        }

        private void LoadPattern(LightingPattern pattern)
        {
            _isUpdatingFromCode = true;

            trackBar_Ch1.Value = pattern.WhiteValue;
            txt_Ch1_Value.Text = pattern.WhiteValue.ToString();

            _isUpdatingFromCode = false;

            SetWhiteLightBrightness(pattern.WhiteValue);

            MessageBox.Show($"Pattern '{pattern.Name}' loaded successfully!", "Load Complete",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateAllChannelValues()
        {
            _isUpdatingFromCode = true;
            txt_Ch1_Value.Text = trackBar_Ch1.Value.ToString();
            _isUpdatingFromCode = false;
        }

        private void LoadDefaultPatterns()
        {
            _savedPatterns.Add(new LightingPattern("Full Bright", 100));
            _savedPatterns.Add(new LightingPattern("High Bright", 80));
            _savedPatterns.Add(new LightingPattern("Medium Bright", 50));
            _savedPatterns.Add(new LightingPattern("Low Bright", 20));
            _savedPatterns.Add(new LightingPattern("Very Low", 5));
            _savedPatterns.Add(new LightingPattern("Off", 0));

            UpdatePatternComboBox();
        }

        private void UpdatePatternComboBox()
        {
            comboBox_Pattern.Items.Clear();
            foreach (var pattern in _savedPatterns)
            {
                comboBox_Pattern.Items.Add(pattern.Name);
            }
        }

        private void InitializeLightingController()
        {
            // 기본 설정 로드 또는 생성
            _lightingSetting = LoadLightingSetting();
            _lightingController = new SimpleLightingController(_lightingSetting);
        }

        private void InitializeStatusTimer()
        {
            _timerStatus = new Timer();
            _timerStatus.Interval = 1000; // 1초마다 상태 확인
            _timerStatus.Tick += TimerStatus_Tick;
            _timerStatus.Start();
        }

        private void TimerStatus_Tick(object sender, EventArgs e)
        {
            UpdateConnectionStatus();
        }

        private SimpleLightingSetting LoadLightingSetting()
        {
            try
            {
                // 임시로 기본 설정만 반환
                return new SimpleLightingSetting();
            }
            catch
            {
                // 기본 설정 반환
                return new SimpleLightingSetting();
            }
        }

        private void SaveLightingSetting()
        {
            try
            {
                // 임시로 설정 저장 기능 제거 (추후 구현)
            }
            catch (Exception ex)
            {
                MessageBox.Show($"설정 저장 실패: {ex.Message}", "설정 오류",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void UpdateConnectionStatus()
        {
            if (_lightingController != null && _lblStatusValue != null)
            {
                if (InvokeRequired)
                {
                    Invoke(new Action(UpdateConnectionStatus));
                    return;
                }

                bool isConnected = _lightingController.IsOpen;
                string statusMessage = _lightingController.StatusMessage ?? "상태 불명";

                // 연결 상태에 따른 UI 업데이트
                if (isConnected)
                {
                    _lblStatusValue.Text = $"연결됨 - {statusMessage}";
                    _lblStatusValue.ForeColor = Color.Green;
                    _btnConnect.Enabled = false;
                    _btnDisconnect.Enabled = true;
                    _btnConnect.BackColor = Color.LightGray;
                    _btnDisconnect.BackColor = Color.LightCoral;
                }
                else
                {
                    _lblStatusValue.Text = $"연결 안됨 - {statusMessage}";
                    _lblStatusValue.ForeColor = Color.Red;
                    _btnConnect.Enabled = true;
                    _btnDisconnect.Enabled = false;
                    _btnConnect.BackColor = Color.LightGreen;
                    _btnDisconnect.BackColor = Color.LightGray;
                }

                // COM 포트 설정도 업데이트
                if (_lightingSetting != null && !string.IsNullOrEmpty(_lightingSetting.Port))
                {
                    for (int i = 0; i < _comboBoxComPort.Items.Count; i++)
                    {
                        if (_comboBoxComPort.Items[i].ToString() == _lightingSetting.Port)
                        {
                            if (_comboBoxComPort.SelectedIndex != i)
                                _comboBoxComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }
            }
        }

        private void SetWhiteLightBrightness(int brightness)
        {
            if (_lightingController != null && _lightingController.IsOpen)
            {
                // White 조명은 Ch1을 사용
                bool success = _lightingController.SetChannelBrightness(1, brightness);

                if (!success)
                {
                    // 연결이 끊어진 경우 재연결 시도
                    if (_lightingSetting.AutoReconnect)
                    {
                        Task.Run(() => TryReconnect());
                    }
                }
            }
            else
            {
                // 연결되지 않은 경우 연결 시도
                Task.Run(() => TryConnect());
            }
        }

        private void TryConnect()
        {
            try
            {
                if (_lightingController != null)
                {
                    bool success = _lightingController.Open();

                    // UI 스레드에서 상태 업데이트
                    if (InvokeRequired)
                    {
                        Invoke(new Action(() => UpdateConnectionStatus()));
                    }
                    else
                    {
                        UpdateConnectionStatus();
                    }
                }
            }
            catch (Exception ex)
            {
                // 로그 기록 또는 사용자에게 알림
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show($"조명 연결 실패: {ex.Message}", "연결 오류",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }));
                }
            }
        }

        private void TryReconnect()
        {
            try
            {
                if (_lightingController != null)
                {
                    _lightingController.Close();
                    System.Threading.Thread.Sleep(1000); // 1초 대기
                    TryConnect();
                }
            }
            catch (Exception ex)
            {
                // 재연결 실패 처리
                if (InvokeRequired)
                {
                    Invoke(new Action(() =>
                    {
                        MessageBox.Show($"조명 재연결 실패: {ex.Message}", "재연결 오류",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }));
                }
            }
        }

        public void Open()
        {
            LoadSavedPatterns();

            // 조명 컨트롤러 연결 시도
            if (_lightingController != null)
            {
                Task.Run(() => TryConnect());
            }
        }

        public void Close()
        {
            SaveCurrentPatterns();

            // 조명 컨트롤러 연결 해제
            try
            {
                _lightingController?.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"조명 연결 해제 오류: {ex.Message}", "해제 오류",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void Release()
        {
            // 타이머 해제
            _timerStatus?.Stop();
            _timerStatus?.Dispose();

            // 조명 컨트롤러 해제
            try
            {
                _lightingController?.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"조명 리소스 해제 오류: {ex.Message}", "해제 오류",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void OnTick()
        {

        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void LoadSavedPatterns()
        {

        }

        private void SaveCurrentPatterns()
        {

        }

        #region 추가된 이벤트 핸들러들

        private void Btn_Connect_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;

            if (_comboBoxComPort.SelectedItem != null)
            {
                _isOperationInProgress = true;
                _btnConnect.Enabled = false;

                string selectedPort = _comboBoxComPort.SelectedItem.ToString();
                _lightingSetting.Port = selectedPort;
                SaveLightingSetting();

                Task.Run(() => TryConnect()).ContinueWith(task =>
                {
                    _isOperationInProgress = false;
                    if (InvokeRequired)
                        Invoke(new Action(() => _btnConnect.Enabled = true));
                    else
                        _btnConnect.Enabled = true;
                });
            }
            else
            {
                MessageBox.Show("COM 포트를 선택해주세요.", "포트 선택",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void Btn_Disconnect_Click(object sender, EventArgs e)
        {
            try
            {
                _lightingController?.Close();
                UpdateConnectionStatus();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"연결 해제 중 오류: {ex.Message}", "연결 해제 오류",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void Btn_Refresh_Click(object sender, EventArgs e)
        {
            RefreshComPorts();
        }

        private void Btn_Settings_Click(object sender, EventArgs e)
        {
            ShowAdvancedSettings();
        }

        private void RefreshComPorts()
        {
            try
            {
                _comboBoxComPort.Items.Clear();
                string[] ports = SerialPort.GetPortNames();

                foreach (string port in ports.OrderBy(p => p))
                {
                    _comboBoxComPort.Items.Add(port);
                }

                // 현재 설정된 포트가 있으면 선택
                if (_lightingSetting != null && !string.IsNullOrEmpty(_lightingSetting.Port))
                {
                    for (int i = 0; i < _comboBoxComPort.Items.Count; i++)
                    {
                        if (_comboBoxComPort.Items[i].ToString() == _lightingSetting.Port)
                        {
                            _comboBoxComPort.SelectedIndex = i;
                            break;
                        }
                    }
                }

                if (_comboBoxComPort.Items.Count > 0 && _comboBoxComPort.SelectedIndex == -1)
                {
                    _comboBoxComPort.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"COM 포트 목록 새로고침 실패: {ex.Message}", "새로고침 오류",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ShowAdvancedSettings()
        {
            var settingsForm = new LightingSettingsForm(_lightingSetting);
            if (settingsForm.ShowDialog() == DialogResult.OK)
            {
                _lightingSetting = settingsForm.GetSettings();
                SaveLightingSetting();

                // 새 설정으로 컨트롤러 재생성
                _lightingController?.Dispose();
                _lightingController = new SimpleLightingController(_lightingSetting);

                // 연결이 되어 있다면 새 설정으로 재연결
                if (_lightingController != null && _lightingController.IsOpen)
                {
                    Task.Run(() => TryReconnect());
                }
            }
        }

        #endregion
    }
}
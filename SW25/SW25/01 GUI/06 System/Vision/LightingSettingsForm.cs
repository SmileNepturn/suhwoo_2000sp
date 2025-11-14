using System;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.GUI
{
    // 임시 설정 클래스 (SW25 프로젝트 내에서 사용)
    public class SimpleLightingSetting
    {
        public string Port { get; set; } = "COM1";
        public int BaudRate { get; set; } = 19200;
        public int ReadTimeout { get; set; } = 1000;
        public int RetryCount { get; set; } = 3;
        public bool AutoReconnect { get; set; } = true;
        public bool DebugMode { get; set; } = false;
        public System.Collections.Generic.Dictionary<int, int> InitialBrightness { get; set; } =
            new System.Collections.Generic.Dictionary<int, int> { { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 } };
    }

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
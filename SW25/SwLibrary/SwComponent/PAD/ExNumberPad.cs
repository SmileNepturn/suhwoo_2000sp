using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SwComponent
{
    public partial class ExNumberPad : UserControl
    {
        private bool _isCooldown = false; //0.15초 지났는지 확인용
        private readonly Timer _cooldownTimer = new Timer() { Interval = 150 }; // 0.15초
        public event EventHandler<string> ValueSubmitted;
        public Label lbl_MAX => lbl_Max;
        public Label lbl_MIN => lbl_Min;
        public Label lbl_ERROR => lbl_Error;
        public Button button => btn_minus;

        public ExTextBox ScoreTextBox => txt_Score;

        /// <summary>
        /// Error 깜빡이게
        /// </summary>
        private readonly Timer _errorTimer = new Timer();
        private int _errorBlinkCount = 0;
        public string ScoreText
        {
            get => txt_Score.Text;
            set => txt_Score.Text = value ?? string.Empty;
        }

        public ExNumberPad()
        {
            InitializeComponent();
            _cooldownTimer.Tick += (s, e) =>
            {
                _cooldownTimer.Stop();
                _isCooldown = false; // 쿨다운 해제
            };

            _errorTimer.Interval = 300; // 0.3초마다 토글
            _errorTimer.Tick += (s, e) =>
            {
                if (_errorBlinkCount > 0)
                {
                    lbl_ERROR.Visible = !lbl_ERROR.Visible;
                    _errorBlinkCount--;
                }
                else
                {
                    _errorTimer.Stop();
                    lbl_ERROR.Visible = false; // 끝나면 숨김
                }
            };
            lbl_Error.Visible = false;

            txt_Score.ReadOnly = true;              // 타이핑 불가(표시는 됨)

            txt_Score.KeyDown += (s, e) => { e.SuppressKeyPress = true; e.Handled = true; };
        }
        public void ShowErrorBlink(string message)
        {
            lbl_ERROR.Text = message;
            lbl_ERROR.Visible = true;
            _errorBlinkCount = 6; // 1.8초
            _errorTimer.Start();
        }
        private void NumberButton_Click(object sender, EventArgs e)
        {
            if (!_isCooldown)
            {
                if (sender is Button btn)
                {
                    string input = btn.Text;
                    ValueSubmitted?.Invoke(this, input);
                }
                _isCooldown = true;
                _cooldownTimer.Start();
            }
            else { return; }
        }
        public event EventHandler Confirmed;
        private void button10_Click(object sender, EventArgs e) //ok 클릭 이벤트
        {
            Confirmed?.Invoke(this, EventArgs.Empty);
        }
        public void Confirm()
        {
            Confirmed?.Invoke(this, EventArgs.Empty);
        }
    }
}

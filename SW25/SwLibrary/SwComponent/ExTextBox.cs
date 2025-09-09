using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace SwComponent
{
    public enum ExTextBoxType
    {
        STRING,
        INT,
        DOUBLE,
    }

    public enum ExTextBoxSign
    { 
        /// <summary>
        /// 부호가 있는 (마이너스 가능)
        /// </summary>
        SIGNED,
        /// <summary>
        /// 부호가 없는 (마이너스 불가능)
        /// </summary>
        UNSIGNED,
    }

    public class ExTextBox : TextBox
    {
        /// <summary>
        /// 워터마크 텍스트 색상
        /// </summary>
        private Color _wmColor = SystemColors.GrayText;
        /// <summary>
        /// 노말 텍스트 색상
        /// </summary>
        private Color _txColor;
        /// <summary>
        /// 내부에서 글자색 변경이 이루어지는가?
        /// </summary>
        private bool _isInTrans = false;
        /// <summary>
        /// 워터마크 활성화 or 비활성화 설정
        /// </summary>
        public bool IsWaterMarkSuppressed { get; set; } = false;
        /// <summary>
        /// 현재 택스트에 글자가 있는지 검사
        /// </summary>
        private bool _HasText { get { return !string.IsNullOrEmpty(Text); } }

        public ExTextBox()
        {
            this.Text = ExWaterMark;
        }

        private double m_dMin = 0;
        //[DefaultValue(0)]
        public double ExMin
        {
            get { return m_dMin; }
            set { m_dMin = value; }
        }

        private double m_dMax = 9999;
        //[DefaultValue(9999)]
        public double ExMax
        {
            get { return m_dMax; }
            set { m_dMax = value; }
        }

        private ExTextBoxType _type = ExTextBoxType.STRING;
        public ExTextBoxType ExType
        {
            get { return _type; }
            set { _type = value; }
        }

        private ExTextBoxSign _sign = ExTextBoxSign.SIGNED;
        [DefaultValue(ExTextBoxSign.UNSIGNED)]
        public ExTextBoxSign ExSigned
        {
            get { return _sign; }
            set { _sign = value; }
        }

        private string _wmText;
        [DefaultValue("input")]
        public string ExWaterMark
        {
            get { return _wmText; }
            set { _wmText = value; }
        }

        protected override void OnKeyPress(KeyPressEventArgs e)
        {
            if (IsPadEditing) // PAD 열려있으면 키보드 입력 막기
            {
                e.Handled = true; // 입력 무시
                return;
            }
            base.OnKeyPress(e);

            if (_type != ExTextBoxType.STRING)
            {
                bool bPt = false;
                if (_type == ExTextBoxType.DOUBLE)
                { bPt = true; }

                bool bMi = false;
                if (_sign == ExTextBoxSign.SIGNED)
                { bMi = true; }

                TypingOnlyNumber(e, bPt, bMi);
            }
        }

        protected override void OnLeave(EventArgs e)
        {
            base.OnLeave(e);

            // 패드 편집 중이면 범위 보정/워터마크 등 아무것도 하지 않음
            if (IsPadEditing) return;

            if (_type != ExTextBoxType.STRING)
            {
                double dVal = 0;
                if (Text != "" && double.TryParse(Text, out dVal))
                {
                    if (dVal > m_dMax) { Text = m_dMax.ToString(); }
                    if (dVal < m_dMin) { Text = m_dMin.ToString(); }
                }
            }

            if (this.Text == "" && !IsWaterMarkSuppressed)
            {
                _isInTrans = true;
                this.Text = _wmText;
                this.ForeColor = _wmColor;
                _isInTrans = false;
            }
        }

        protected override void OnEnter(EventArgs e)
        {
            base.OnEnter(e);

            if (this.Text == _wmText && this.ForeColor == _wmColor)
            {
                _isInTrans = true;
                this.Text = "";
                this.ForeColor = _txColor;
                _isInTrans = false;
            }
            this.BeginInvoke((Action)(() => {
                // 전체 선택 안하고, 포커스만 확실하게 메시지 큐 돌림
                this.SelectionLength = 0;
            }));

        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);

            if (!this.Focused && this.Text == "" && !IsWaterMarkSuppressed)
            {
                _isInTrans = true;
                this.Text = _wmText;
                this.ForeColor = _wmColor;
                _isInTrans = false;
            }
        }

        protected override void OnForeColorChanged(EventArgs e)
        {
            base.OnForeColorChanged(e);

            // 외부에서 변경 하는 경우 색상 유지
            if (!_isInTrans)
            {
                _txColor = this.ForeColor;
            }
        }

        protected override void OnCreateControl()
        {
            base.OnCreateControl();
            if (_txColor == default)
                _txColor = this.ForeColor;
        }

        /// <summary>
        /// 숫자 판단 함수.
        /// </summary>
        /// <param name="e"></param>
        /// <param name="bPoint"></param>
        /// <param name="bMinus"></param>
        private void TypingOnlyNumber(KeyPressEventArgs e, bool bPoint, bool bMinus)
        {
            bool isValidInput = false;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                if (bPoint)
                { if (e.KeyChar == '.') isValidInput = true; }
                if (bMinus)
                { if (e.KeyChar == '-') isValidInput = true; }

                if (!isValidInput) e.Handled = true;
            }

            if(bPoint)
            {
                if (e.KeyChar == '.' && (string.IsNullOrEmpty(Text.Trim()) || Text.IndexOf('.') > -1 || this.SelectionStart == 0))
                {
                    e.Handled = true;
                }
            }
            if (bMinus)
            {
                if (e.KeyChar == '-' && (!string.IsNullOrEmpty(Text.Trim()) || Text.IndexOf('-') > -1)) e.Handled = true;
            }
        }

        /// <summary>
        /// 워터마크 표시 상태로 변경.
        /// </summary>
        public void SetWaterMark()
        {
            if (IsWaterMarkSuppressed) return;

            _isInTrans = true;
            this.Text = _wmText;
            this.ForeColor = _wmColor;
            _isInTrans = false;
        }

        public event EventHandler<Point> PadRequested;
        public bool click;
        public bool IsPadEditing { get; set; }
        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);

            if (this.ReadOnly)
                return;

            Point screenPoint = this.PointToScreen(new Point(0, this.Height));

            // 위치 정보 포함 이벤트 발생
            PadRequested?.Invoke(this, screenPoint);
        }

    }
}

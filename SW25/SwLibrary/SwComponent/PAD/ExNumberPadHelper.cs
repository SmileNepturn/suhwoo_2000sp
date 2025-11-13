using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SwComponent.PAD
{
    public class ExNumberPadHelper
    {
        private readonly Control _parent;
        private ExNumberPad _pad;
        private ExTextBox _activeTextBox; // 현재 사용중인 textbox
        private ExTextBox _padTextBox;
        private bool _onecleared = true; // 전체 선택 허용 플래그
        private bool _isSame; // 직전과 같은 텍스트 박스를 다시 연 경우인지

        public ExNumberPadHelper(Control parent)
        {
            _parent = parent ?? throw new ArgumentNullException(nameof(parent));
        }

        public void AttachAllExTextBoxes() //모든 ExTextBox와 폼에 이벤트 연결 준비
        {
            _RegisterExTextBoxEventsRecursive(_parent);
            _RegisterMouseDownRecursive(_parent);
        }

        private void _RegisterExTextBoxEventsRecursive(Control parent) //ExTextBox를 찾아서 패드 띄우기 이벤트 연결
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is ExTextBox etb)
                    etb.PadRequested += _ExTextBox_PadRequested;

                if (ctrl.HasChildren)
                    _RegisterExTextBoxEventsRecursive(ctrl);
            }
        }

        private void _RegisterMouseDownRecursive(Control parent) // 폼의 다른 곳 클릭 시 패드 닫기 이벤트 연결
        {
            parent.MouseDown += _OnFormMouseDown;

            foreach (Control child in parent.Controls)
            {
                _RegisterMouseDownRecursive(child);
            }
        }

        private void _ExTextBox_PadRequested(object sender, Point screenPoint)
        {
            var clickedTextBox = sender as ExTextBox;

            // STRING 타입이면 PAD 안뜨게 막기
            if (clickedTextBox.ExType == ExTextBoxType.STRING)
                return;

            _isSame = _activeTextBox == clickedTextBox;

            // 다른 텍스트박스를 클릭한 경우라면 전체 선택 허용
            if (!_isSame)
            {
                _onecleared = true;
            }
            else
            {
                _onecleared = false;
            }

            Show(clickedTextBox, screenPoint);
        }

        private void _OnFormMouseDown(object sender, MouseEventArgs e)
        {
            if (_pad == null || _activeTextBox == null) return;

            Point clickedPoint = _parent.PointToClient(Control.MousePosition);

            // 패드 영역
            Rectangle padRect = new Rectangle(_pad.Location, _pad.Size);

            // 텍스트박스 영역
            Rectangle textBoxRect = new Rectangle(
                _parent.PointToClient(_activeTextBox.PointToScreen(Point.Empty)),
                _activeTextBox.Size
            );

            // 클릭이 패드나 텍스트박스 내부가 아니면 그냥 닫기
            if (!padRect.Contains(clickedPoint) && !textBoxRect.Contains(clickedPoint))
            {
                Close();
            }
        }

        public void Show(ExTextBox textBox, Point screenPoint)
        {
            if (_pad == null)
            {
                _pad = new ExNumberPad();
                _pad.Visible = false;

                _pad.ValueSubmitted += _Pad_ValueSubmitted;
                _pad.Confirmed += (s, e) =>  // ok 버튼으로 값 이동
                {
                    if (_activeTextBox != null)
                    {
                        string raw = _pad.ScoreTextBox.Text.Trim();   // 패드 txt_Score에서 값 가져오기

                        if (double.TryParse(raw, out double v))
                        {
                            // 1) 범위 클램프
                            if (v < _activeTextBox.ExMin) v = _activeTextBox.ExMin;
                            if (v > _activeTextBox.ExMax) v = _activeTextBox.ExMax;

                            // 2) 형식 맞춰 적용
                            if (_activeTextBox.ExType == ExTextBoxType.INT)
                                _activeTextBox.Text = ((int)v).ToString();
                            else
                                _activeTextBox.Text = v.ToString();

                            // 3) 끝이 '.'이면 정리
                            if (_activeTextBox.Text.EndsWith("."))
                                _activeTextBox.Text = _activeTextBox.Text.TrimEnd('.');
                        }
                        else
                        {
                            _activeTextBox.Text = "0";
                        }
                    }

                    Close();
                };


                _parent.Controls.Add(_pad);
            }

            if (textBox.ExMin >= 0)
                _pad.button.Visible = false;
            else
                _pad.button.Visible = true;

            if (_activeTextBox != null)
                _activeTextBox.BackColor = SystemColors.Window;

            _activeTextBox = textBox ?? throw new ArgumentNullException(nameof(textBox));
            _activeTextBox.IsPadEditing = true; // 패드 사용 시작
            _activeTextBox.BackColor = Color.LightGreen;

            _padTextBox = _pad.ScoreTextBox;               // 패드 txt_Score 연결
            _padTextBox.Text = _activeTextBox.Text ?? "0";
            _pad.lbl_MAX.Text = _activeTextBox.ExMax.ToString();
            _pad.lbl_MIN.Text = _activeTextBox.ExMin.ToString();


            // 같은 TextBox를 다시 클릭한 경우 SelectAll 금지
            if (!_isSame && !string.IsNullOrEmpty(_activeTextBox.Text) && _onecleared)
            {
                _padTextBox.Focus();
                _padTextBox.SelectionStart = 0;
                _padTextBox.SelectionLength = _padTextBox.TextLength;
            }

            // 위치 계산 이하 동일
            Point textBoxScreenPoint = _activeTextBox.PointToScreen(Point.Empty);
            Point textBoxParentPoint = _parent.PointToClient(textBoxScreenPoint);
            Rectangle parentBounds = new Rectangle(Point.Empty, _parent.ClientSize);
            Size padSize = _pad.Size;
            Rectangle textBoxRect = new Rectangle(textBoxParentPoint, _activeTextBox.Size);

            var candidates = new List<Point>
    {
        new Point(textBoxParentPoint.X + _activeTextBox.Width + 12, textBoxParentPoint.Y),
        new Point(textBoxParentPoint.X, textBoxParentPoint.Y + _activeTextBox.Height + 8),
        new Point(textBoxParentPoint.X, textBoxParentPoint.Y - padSize.Height - 8),
        new Point(textBoxParentPoint.X - padSize.Width - 12, textBoxParentPoint.Y)
    };
            
            Point? selected = null;
            foreach (var pt in candidates)
            {
                Rectangle padRect = new Rectangle(pt, padSize);
                if (parentBounds.Contains(padRect) && !padRect.IntersectsWith(textBoxRect))
                {
                    selected = pt;
                    break;
                }
            }

            if (selected.HasValue)
            {
                _pad.Location = selected.Value;
            }
            else
            {
                int x = Math.Max(0, Math.Min(parentBounds.Width - padSize.Width, textBoxParentPoint.X));
                int y = Math.Max(0, Math.Min(parentBounds.Height - padSize.Height, textBoxParentPoint.Y));
                Rectangle fallback = new Rectangle(new Point(x, y), padSize);

                if (!fallback.IntersectsWith(textBoxRect))
                {
                    _pad.Location = fallback.Location;
                }
                else
                {
                    _pad.Location = new Point(
                        textBoxParentPoint.X,
                        Math.Max(0, textBoxParentPoint.Y - padSize.Height - 5)
                    );
                }
            }

            _activeTextBox.IsWaterMarkSuppressed = true;
            _pad.Visible = true;
            _pad.BringToFront();
        }

        public void Close()
        {
            if (_activeTextBox != null)
                _activeTextBox.IsWaterMarkSuppressed = false;

            if (_pad != null)
            {
                _pad.ValueSubmitted -= _Pad_ValueSubmitted;
                _parent.Controls.Remove(_pad);
                _pad.Dispose();
                _pad = null;

                if (_activeTextBox != null)
                {
                    _activeTextBox.IsPadEditing = false;   // 패드 사용 종료
                    _activeTextBox.BackColor = SystemColors.Window;
                    _activeTextBox = null;
                }
            }
        }

        private void _Pad_ValueSubmitted(object sender, string input)
        {
            if (_activeTextBox == null || _padTextBox == null) return;

            string current = _padTextBox.Text ?? string.Empty;

            // === 입력 처리 ===
            if (input == "C")
            {
                current = "";
                _onecleared = false;
            }
            else if (input == "<") // Backspace
            {
                _padTextBox.SelectionStart = _padTextBox.TextLength;
                _padTextBox.SelectionLength = 0;
                if (current.Length > 0)
                    current = current.Substring(0, current.Length - 1);
            }
            else if (input == "-")
            {
                if (current.StartsWith("-"))
                    current = current.Substring(1);
                else
                    current = "-" + current;

                _onecleared = false;
            }
            else if (input == ".")
            {
                if(_activeTextBox.ExType == ExTextBoxType.INT)
                {
                    _pad.ShowErrorBlink("This text box is not of type double.");
                    return;
                }
                if (_onecleared && _padTextBox.SelectionLength == _padTextBox.TextLength)
                {
                    current = "0.";
                    _onecleared = false;
                }
                else if (!current.Contains("."))
                {
                    current += ".";
                }
            }
            else // 숫자
            {
                if (_onecleared && _padTextBox.SelectionLength == _padTextBox.TextLength)
                {
                    current = input;
                    _onecleared = false;
                }
                else
                {
                    current += input;
                }
            }

            // === 선행 0 정리 ===
            if (current.Length > 1 && current.StartsWith("0") && !current.StartsWith("0."))
            {
                current = current.TrimStart('0');
                if (string.IsNullOrEmpty(current)) current = "0";
            }
            else if (current.Length > 2 && current.StartsWith("-0") && !current.StartsWith("-0."))
            {
                current = "-" + current.Substring(2).TrimStart('0');
                if (current == "-") current = "0";
            }

            // 범위 체크 (에러 라벨만 표시, 값은 클램프하지 않음) 
            bool showError = false;
            string errMsg = "";
            double min = _activeTextBox.ExMin;
            double max = _activeTextBox.ExMax;

            if (_activeTextBox.ExType == ExTextBoxType.INT)
            {
                if (int.TryParse(current, out int iv))
                {
                    if (iv < min) { showError = true; errMsg = "The value is below the minimum limit."; }
                    else if (iv > max) { showError = true; errMsg = "The value exceeds the maximum limit."; }
                }
                else
                {
                    // 입력 중(빈 문자열, "-" 등)일 수 있으니 에러 숨김 유지
                    showError = false;
                }
            }
            else // DOUBLE
            {
                if (double.TryParse(current, out double dv))
                {
                    if (dv < min) { showError = true; errMsg = "The value is below the minimum limit."; }
                    else if (dv > max) { showError = true; errMsg = "The value exceeds the maximum limit."; }
                }
                else
                {
                    // 입력 중 임시 문자열이면 에러 숨김
                    showError = false;
                }
            }

            _padTextBox.Text = current;
            _padTextBox.SelectionStart = _padTextBox.TextLength;
            _padTextBox.SelectionLength = 0;
            _padTextBox.Focus();

            if (_pad.lbl_ERROR != null)
            {
                _pad.lbl_ERROR.Visible = showError;
                if (showError) _pad.lbl_ERROR.Text = errMsg;
            }
        }

    }
}
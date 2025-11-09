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
using SwComponent.PAD;
using SwUtil;

namespace SW25.GUI
{
    public partial class VwVision_Position : UserControl, IViewControl
    {
        private struct StepPosition
        {
            public double X;
            public double Y;

            public StepPosition(double x, double y)
            {
                X = x;
                Y = y;
            }
        }

        private StepPosition[] _stepPositions;
        private int _stepCount = 4;
        private List<Control> _dynamicStepControls = new List<Control>();
        private ExNumberPadHelper _padHelper;
        private int _selectedStepIndex = 0;  // 현재 선택된 Step 인덱스
        private double _jogMoveAmount = 1.0;  // 각 조그 버튼 클릭 시 이동량
        private string _currentUnit = "mm";  // 현재 단위 (mm, um)
        private SwComponent.ExButton _selectedMoveButton;  // 현재 선택된 Move Amount 버튼

        // 조그 연속 이동 관련 필드
        private Timer _jogTimer;  // 연속 이동용 타이머
        private string _jogDirection = "";  // 현재 조그 방향
        private const int JOG_INTERVAL_MS = 100;  // 조그 이동 간격 (밀리초)

        public VwVision_Position()
        {
            InitializeComponent();
            InitializeStepPositions();
            InitializeEventHandlers();
            InitializeNumberPad();
            CreateDynamicStepUI();
            InitializeJogTimer();
        }

        private void InitializeJogTimer()
        {
            _jogTimer = new Timer();
            _jogTimer.Interval = JOG_INTERVAL_MS;
            _jogTimer.Tick += JogTimer_Tick;
        }

        private void InitializeStepPositions()
        {
            _stepPositions = new StepPosition[_stepCount];
            for (int i = 0; i < _stepCount; i++)
            {
                _stepPositions[i] = new StepPosition(0.0, 0.0);
            }
        }

        private void InitializeEventHandlers()
        {
            // txt_StepCount의 값이 변경될 때마다 StepCountChanged 메서드 호출
            // 이 메서드는 키패드에서 OK를 누를 때 자동으로 호출됨
        }

        private void InitializeNumberPad()
        {
            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }

            // txt_StepCount의 TextChanged 이벤트 핸들러 추가
            txt_StepCount.TextChanged += txt_StepCount_TextChanged;

            // 조그 컨트롤 콤보박스 초기화
            InitializeJogComboBox();
        }

        private void InitializeJogComboBox()
        {
            // 조그 콤보박스에 Step 항목 추가
            cmb_StepSelect.Items.Clear();
            for (int i = 0; i < _stepCount; i++)
            {
                cmb_StepSelect.Items.Add($"STEP {i + 1}");
            }
            cmb_StepSelect.SelectedIndex = 0;
            _selectedStepIndex = 0;

            // Move Amount 버튼 초기화 (기본값: 1mm)
            _selectedMoveButton = btn_Move1;
            SetMoveButtonSelected(btn_Move1);
            _jogMoveAmount = 1.0;
        }

        private void SetCurrentPosition(int stepIndex)
        {
            double currentX = GetCurrentXPosition();
            double currentY = GetCurrentYPosition();

            _stepPositions[stepIndex] = new StepPosition(currentX, currentY);
            UpdateStepTextBoxes(stepIndex);

            MessageBox.Show($"Step {stepIndex + 1} position set to X:{currentX:F3}, Y:{currentY:F3}",
                          "Position Set", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void MoveToPosition(int stepIndex)
        {
            StepPosition targetPosition = _stepPositions[stepIndex];

            bool success = MoveToCoordinate(targetPosition.X, targetPosition.Y);

            if (success)
            {
                MessageBox.Show($"Moved to Step {stepIndex + 1}: X:{targetPosition.X:F3}, Y:{targetPosition.Y:F3}",
                              "Move Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show($"Failed to move to Step {stepIndex + 1}",
                              "Move Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdateStepPosition(int stepIndex)
        {
            try
            {
                if (stepIndex >= 0 && stepIndex < _stepCount)
                {
                    var txtX = pnl_StepPosition.Controls.Find($"txt_Step{stepIndex + 1}_X", false).FirstOrDefault() as SwComponent.ExTextBox;
                    var txtY = pnl_StepPosition.Controls.Find($"txt_Step{stepIndex + 1}_Y", false).FirstOrDefault() as SwComponent.ExTextBox;

                    if (txtX != null && txtY != null)
                    {
                        double.TryParse(txtX.Text, out double x);
                        double.TryParse(txtY.Text, out double y);
                        _stepPositions[stepIndex] = new StepPosition(x, y);
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating step position: {ex.Message}");
            }
        }

        private void UpdateStepTextBoxes(int stepIndex)
        {
            if (stepIndex >= 0 && stepIndex < _stepCount)
            {
                StepPosition pos = _stepPositions[stepIndex];

                var txtX = pnl_StepPosition.Controls.Find($"txt_Step{stepIndex + 1}_X", false).FirstOrDefault() as SwComponent.ExTextBox;
                var txtY = pnl_StepPosition.Controls.Find($"txt_Step{stepIndex + 1}_Y", false).FirstOrDefault() as SwComponent.ExTextBox;

                if (txtX != null && txtY != null)
                {
                    txtX.Text = pos.X.ToString("F3");
                    txtY.Text = pos.Y.ToString("F3");
                }
            }
        }

        private double GetCurrentXPosition()
        {
            return 0.0;
        }

        private double GetCurrentYPosition()
        {
            return 0.0;
        }

        private bool MoveToCoordinate(double x, double y)
        {
            return true;
        }

        public void Open()
        {
            LoadStepPositions();
        }

        public void Close()
        {
            SaveStepPositions();
        }

        public void Release()
        {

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

        private void LoadStepPositions()
        {
            for (int i = 0; i < _stepCount; i++)
            {
                UpdateStepTextBoxes(i);
            }
        }

        private void SaveStepPositions()
        {

        }

        // txt_StepCount의 값이 변경될 때마다 자동으로 호출되는 메서드
        // 키패드에서 OK를 누르면 이 메서드가 호출됨
        private void StepCountChanged()
        {
            int newStepCount = (int)SwMath.ToInt(txt_StepCount.Text);
            if (newStepCount < 1) newStepCount = 1;
            if (newStepCount > 10) newStepCount = 10;

            txt_StepCount.Text = newStepCount.ToString();

            if (newStepCount != _stepCount)
            {
                _stepCount = newStepCount;
                InitializeStepPositions();
                CreateDynamicStepUI();
                LoadStepPositions();

                // 콤보박스 업데이트
                UpdateStepComboBox();
            }
        }

        // Step Count 변경 시 ComboBox를 업데이트하는 메서드
        private void UpdateStepComboBox()
        {
            // 현재 선택된 인덱스 저장
            int previousSelectedIndex = cmb_StepSelect.SelectedIndex;

            // 콤보박스 항목 재생성
            cmb_StepSelect.Items.Clear();
            for (int i = 0; i < _stepCount; i++)
            {
                cmb_StepSelect.Items.Add($"STEP {i + 1}");
            }

            // 이전 선택 인덱스가 여전히 유효한지 확인하고 설정
            if (previousSelectedIndex >= 0 && previousSelectedIndex < _stepCount)
            {
                cmb_StepSelect.SelectedIndex = previousSelectedIndex;
                _selectedStepIndex = previousSelectedIndex;
            }
            else
            {
                // 유효하지 않으면 첫 번째 Step으로 설정
                cmb_StepSelect.SelectedIndex = 0;
                _selectedStepIndex = 0;
            }
        }

        // ExTextBox의 TextChanged 이벤트 핸들러
        private void txt_StepCount_TextChanged(object sender, EventArgs e)
        {
            // 키패드에서 OK를 누르면 값이 확정되므로 여기서 처리
            // 단, TextChanged 이벤트는 모든 텍스트 변경에 발생하므로
            // 키패드가 닫힐 때만 처리하도록 함
            if (txt_StepCount.IsPadEditing)
            {
                StepCountChanged();
            }
        }

        private void CreateDynamicStepUI()
        {
            ClearDynamicControls();

            int yOffset = 85;
            int rowHeight = 50;

            for (int i = 0; i < _stepCount; i++)
            {
                CreateStepRow(i, yOffset + (i * rowHeight));
            }

            //pnl_StepPosition.Height = yOffset + (_stepCount * rowHeight) + 20;
            //pnl_ROISetting.Location = new System.Drawing.Point(1220, pnl_StepPosition.Bottom + 10);
        }

        private void ClearDynamicControls()
        {
            foreach (Control control in _dynamicStepControls)
            {
                pnl_StepPosition.Controls.Remove(control);
                control.Dispose();
            }
            _dynamicStepControls.Clear();
        }

        private void CreateStepRow(int stepIndex, int yPosition)
        {
            var lblStep = new SwComponent.ExLabel();
            lblStep.BackColor = System.Drawing.Color.DarkGray;
            lblStep.BorderColor = System.Drawing.Color.Black;
            lblStep.BorderWidth = 1;
            lblStep.CornerMode = SwComponent.CornerMode.None;
            lblStep.CornerOption = SwComponent.CornerOption.All;
            lblStep.CornerRadius = 7;
            lblStep.DrawFill = true;
            lblStep.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            lblStep.ForeColor = System.Drawing.Color.White;
            lblStep.Location = new System.Drawing.Point(20, yPosition);
            lblStep.Name = $"lbl_Step{stepIndex + 1}";
            lblStep.Size = new System.Drawing.Size(70, 40);
            lblStep.Text = $"STEP {stepIndex + 1}";
            lblStep.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            var txtX = new SwComponent.ExTextBox();
            txtX.BackColor = System.Drawing.Color.White;
            txtX.ExMax = 9999D;
            txtX.ExMin = 0D;
            txtX.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            txtX.ExType = SwComponent.ExTextBoxType.DOUBLE;
            txtX.ExWaterMark = "0.000";
            txtX.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            txtX.IsPadEditing = false;
            txtX.IsWaterMarkSuppressed = false;
            txtX.Location = new System.Drawing.Point(100, yPosition + 3);
            txtX.Name = $"txt_Step{stepIndex + 1}_X";
            txtX.Size = new System.Drawing.Size(123, 40);
            txtX.Text = "0.000";
            txtX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            txtX.Tag = stepIndex;
            txtX.Multiline = false;
            txtX.ReadOnly = true;  // ReadOnly 설정
            txtX.TextChanged += (s, e) => UpdateStepPosition((int)txtX.Tag);

            var txtY = new SwComponent.ExTextBox();
            txtY.BackColor = System.Drawing.Color.White;
            txtY.ExMax = 9999D;
            txtY.ExMin = 0D;
            txtY.ExSigned = SwComponent.ExTextBoxSign.SIGNED;
            txtY.ExType = SwComponent.ExTextBoxType.DOUBLE;
            txtY.ExWaterMark = "0.000";
            txtY.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            txtY.IsPadEditing = false;
            txtY.IsWaterMarkSuppressed = false;
            txtY.Location = new System.Drawing.Point(230, yPosition + 3);
            txtY.Name = $"txt_Step{stepIndex + 1}_Y";
            txtY.Size = new System.Drawing.Size(123, 40);
            txtY.Text = "0.000";
            txtY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            txtY.Tag = stepIndex;
            txtY.Multiline = false;
            txtY.ReadOnly = true;  // ReadOnly 설정
            txtY.TextChanged += (s, e) => UpdateStepPosition((int)txtY.Tag);

            var btnSet = new SwComponent.ExButton();
            btnSet.BackColor = System.Drawing.Color.LightGray;
            btnSet.BorderColor = System.Drawing.Color.Black;
            btnSet.BorderWidth = 0;
            btnSet.CornerMode = SwComponent.CornerMode.None;
            btnSet.CornerOption = SwComponent.CornerOption.All;
            btnSet.CornerRadius = 5;
            btnSet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnSet.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            btnSet.ForeColor = System.Drawing.Color.Black;
            btnSet.Location = new System.Drawing.Point(360, yPosition);
            btnSet.Name = $"btn_Step{stepIndex + 1}_Set";
            btnSet.PressColor = System.Drawing.Color.DarkGray;
            btnSet.Size = new System.Drawing.Size(80, 40);
            btnSet.Text = "SET";
            btnSet.UseVisualStyleBackColor = false;
            btnSet.Tag = stepIndex;
            btnSet.Click += (s, e) => SetCurrentPosition((int)btnSet.Tag);

            var btnMove = new SwComponent.ExButton();
            btnMove.BackColor = System.Drawing.Color.LightGray;
            btnMove.BorderColor = System.Drawing.Color.Black;
            btnMove.BorderWidth = 0;
            btnMove.CornerMode = SwComponent.CornerMode.None;
            btnMove.CornerOption = SwComponent.CornerOption.All;
            btnMove.CornerRadius = 5;
            btnMove.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btnMove.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold);
            btnMove.ForeColor = System.Drawing.Color.Black;
            btnMove.Location = new System.Drawing.Point(450, yPosition);
            btnMove.Name = $"btn_Step{stepIndex + 1}_Move";
            btnMove.PressColor = System.Drawing.Color.DarkGray;
            btnMove.Size = new System.Drawing.Size(80, 40);
            btnMove.Text = "MOVE";
            btnMove.UseVisualStyleBackColor = false;
            btnMove.Tag = stepIndex;
            btnMove.Click += (s, e) => MoveToPosition((int)btnMove.Tag);

            pnl_StepPosition.Controls.Add(lblStep);
            pnl_StepPosition.Controls.Add(txtX);
            pnl_StepPosition.Controls.Add(txtY);
            pnl_StepPosition.Controls.Add(btnSet);
            pnl_StepPosition.Controls.Add(btnMove);

            _dynamicStepControls.Add(lblStep);
            _dynamicStepControls.Add(txtX);
            _dynamicStepControls.Add(txtY);
            _dynamicStepControls.Add(btnSet);
            _dynamicStepControls.Add(btnMove);
        }

        // ============ 조그 컨트롤 이벤트 핸들러 ============

        private void cmb_StepSelect_SelectedIndexChanged(object sender, EventArgs e)
        {
            _selectedStepIndex = cmb_StepSelect.SelectedIndex;
            UpdateJogDisplayValues();
        }

        // Move Amount 버튼 클릭 이벤트 핸들러
        private void btn_MoveAmount_Click(object sender, EventArgs e)
        {
            SwComponent.ExButton clickedButton = sender as SwComponent.ExButton;
            if (clickedButton == null) return;

            // 선택된 버튼으로 업데이트
            SetMoveButtonSelected(clickedButton);

            // Tag에서 Move Amount 값 가져오기
            if (double.TryParse(clickedButton.Tag.ToString(), out double amount))
            {
                _jogMoveAmount = amount;
            }
        }

        // Move Amount 버튼의 선택 상태를 업데이트하는 메서드
        private void SetMoveButtonSelected(SwComponent.ExButton button)
        {
            // 이전에 선택된 버튼의 상태 복원 (LightGray, Black text)
            if (_selectedMoveButton != null && _selectedMoveButton != button)
            {
                _selectedMoveButton.BackColor = System.Drawing.Color.LightGray;
                _selectedMoveButton.ForeColor = System.Drawing.Color.Black;
            }

            // 현재 선택된 버튼의 상태 설정 (DarkGray, White text)
            button.BackColor = System.Drawing.Color.DarkGray;
            button.ForeColor = System.Drawing.Color.White;
            _selectedMoveButton = button;
        }

        // X 축 왼쪽 버튼
        private void btn_XLeft_MouseDown(object sender, MouseEventArgs e)
        {
            _jogDirection = "X_LEFT";
            _jogTimer.Start();
            JogMove("X_LEFT");  // 첫 이동은 즉시 실행
        }

        private void btn_XLeft_MouseUp(object sender, MouseEventArgs e)
        {
            _jogTimer.Stop();
            _jogDirection = "";
        }

        // X 축 오른쪽 버튼
        private void btn_XRight_MouseDown(object sender, MouseEventArgs e)
        {
            _jogDirection = "X_RIGHT";
            _jogTimer.Start();
            JogMove("X_RIGHT");  // 첫 이동은 즉시 실행
        }

        private void btn_XRight_MouseUp(object sender, MouseEventArgs e)
        {
            _jogTimer.Stop();
            _jogDirection = "";
        }

        // Y 축 위쪽 버튼
        private void btn_YUp_MouseDown(object sender, MouseEventArgs e)
        {
            _jogDirection = "Y_UP";
            _jogTimer.Start();
            JogMove("Y_UP");  // 첫 이동은 즉시 실행
        }

        private void btn_YUp_MouseUp(object sender, MouseEventArgs e)
        {
            _jogTimer.Stop();
            _jogDirection = "";
        }

        // Y 축 아래쪽 버튼
        private void btn_YDown_MouseDown(object sender, MouseEventArgs e)
        {
            _jogDirection = "Y_DOWN";
            _jogTimer.Start();
            JogMove("Y_DOWN");  // 첫 이동은 즉시 실행
        }

        private void btn_YDown_MouseUp(object sender, MouseEventArgs e)
        {
            _jogTimer.Stop();
            _jogDirection = "";
        }

        // 타이머 Tick 이벤트 - 연속 이동 구현
        private void JogTimer_Tick(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_jogDirection))
            {
                JogMove(_jogDirection);
            }
        }

        private void JogMove(string direction)
        {
            // 현재 선택된 Step의 현재 위치값 가져오기
            StepPosition currentPos = _stepPositions[_selectedStepIndex];
            double currentX = currentPos.X;
            double currentY = currentPos.Y;

            // 조그 컨트롤에 따라 위치 업데이트
            switch (direction)
            {
                case "X_LEFT":
                    currentX -= _jogMoveAmount;
                    break;
                case "X_RIGHT":
                    currentX += _jogMoveAmount;
                    break;
                case "Y_UP":
                    currentY += _jogMoveAmount;
                    break;
                case "Y_DOWN":
                    currentY -= _jogMoveAmount;
                    break;
            }

            // 선택된 Step의 위치 업데이트
            _stepPositions[_selectedStepIndex] = new StepPosition(currentX, currentY);
            UpdateStepTextBoxes(_selectedStepIndex);

            // 실제 모터 이동 수행
            MoveToCoordinate(currentX, currentY);

            // 조그 컨트롤 UI의 값 표시 업데이트
            UpdateJogDisplayValues();
        }
        
        private void UpdateJogDisplayValues()
        {
            // Display values are shown via the step position text boxes
            // No separate display labels needed for current jog position
        }
    }
}
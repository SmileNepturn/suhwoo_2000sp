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

        public VwVision_Position()
        {
            InitializeComponent();
            InitializeStepPositions();
            InitializeEventHandlers();
            CreateDynamicStepUI();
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
            btn_ApplySteps.Click += Btn_ApplySteps_Click;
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
                    var txtX = groupBox1.Controls.Find($"txt_Step{stepIndex + 1}_X", false).FirstOrDefault() as SwComponent.ExTextBox;
                    var txtY = groupBox1.Controls.Find($"txt_Step{stepIndex + 1}_Y", false).FirstOrDefault() as SwComponent.ExTextBox;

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

                var txtX = groupBox1.Controls.Find($"txt_Step{stepIndex + 1}_X", false).FirstOrDefault() as SwComponent.ExTextBox;
                var txtY = groupBox1.Controls.Find($"txt_Step{stepIndex + 1}_Y", false).FirstOrDefault() as SwComponent.ExTextBox;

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

        private void Btn_ApplySteps_Click(object sender, EventArgs e)
        {
            int newStepCount = (int)num_StepCount.Value;
            if (newStepCount != _stepCount)
            {
                _stepCount = newStepCount;
                InitializeStepPositions();
                CreateDynamicStepUI();
                LoadStepPositions();
            }
        }

        private void CreateDynamicStepUI()
        {
            ClearDynamicControls();

            int yOffset = 55;
            int rowHeight = 40;

            for (int i = 0; i < _stepCount; i++)
            {
                CreateStepRow(i, yOffset + (i * rowHeight));
            }

            //groupBox1.Height = yOffset + (_stepCount * rowHeight) + 20;
            //groupBox2.Location = new System.Drawing.Point(1220, groupBox1.Bottom + 10);
        }

        private void ClearDynamicControls()
        {
            foreach (Control control in _dynamicStepControls)
            {
                groupBox1.Controls.Remove(control);
                control.Dispose();
            }
            _dynamicStepControls.Clear();
        }

        private void CreateStepRow(int stepIndex, int yPosition)
        {
            var lblStep = new SwComponent.ExLabel();
            lblStep.BackColor = System.Drawing.Color.LightBlue;
            lblStep.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            lblStep.Location = new System.Drawing.Point(20, yPosition);
            lblStep.Name = $"lbl_Step{stepIndex + 1}";
            lblStep.Size = new System.Drawing.Size(70, 30);
            lblStep.Text = $"STEP {stepIndex + 1}";
            lblStep.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            var txtX = new SwComponent.ExTextBox();
            txtX.BackColor = System.Drawing.Color.White;
            txtX.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            txtX.Location = new System.Drawing.Point(100, yPosition + 3);
            txtX.Name = $"txt_Step{stepIndex + 1}_X";
            txtX.Size = new System.Drawing.Size(80, 23);
            txtX.Text = "0.000";
            txtX.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            txtX.Tag = stepIndex;
            txtX.TextChanged += (s, e) => UpdateStepPosition((int)txtX.Tag);

            var txtY = new SwComponent.ExTextBox();
            txtY.BackColor = System.Drawing.Color.White;
            txtY.Font = new System.Drawing.Font("Arial", 10F, System.Drawing.FontStyle.Bold);
            txtY.Location = new System.Drawing.Point(190, yPosition + 3);
            txtY.Name = $"txt_Step{stepIndex + 1}_Y";
            txtY.Size = new System.Drawing.Size(80, 23);
            txtY.Text = "0.000";
            txtY.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            txtY.Tag = stepIndex;
            txtY.TextChanged += (s, e) => UpdateStepPosition((int)txtY.Tag);

            var btnSet = new SwComponent.ExButton();
            btnSet.BackColor = System.Drawing.Color.Orange;
            btnSet.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            btnSet.Location = new System.Drawing.Point(280, yPosition);
            btnSet.Name = $"btn_Step{stepIndex + 1}_Set";
            btnSet.Size = new System.Drawing.Size(50, 30);
            btnSet.Text = "SET";
            btnSet.UseVisualStyleBackColor = false;

            btnSet.Tag = stepIndex;
            btnSet.Click += (s, e) => SetCurrentPosition((int)btnSet.Tag);

            var btnMove = new SwComponent.ExButton();
            btnMove.BackColor = System.Drawing.Color.LightGreen;
            btnMove.Font = new System.Drawing.Font("Arial", 8F, System.Drawing.FontStyle.Bold);
            btnMove.Location = new System.Drawing.Point(340, yPosition);
            btnMove.Name = $"btn_Step{stepIndex + 1}_Move";
            btnMove.Size = new System.Drawing.Size(50, 30);
            btnMove.Text = "MOVE";
            btnMove.UseVisualStyleBackColor = false;
            btnMove.Tag = stepIndex;
            btnMove.Click += (s, e) => MoveToPosition((int)btnMove.Tag);

            groupBox1.Controls.Add(lblStep);
            groupBox1.Controls.Add(txtX);
            groupBox1.Controls.Add(txtY);
            groupBox1.Controls.Add(btnSet);
            groupBox1.Controls.Add(btnMove);

            _dynamicStepControls.Add(lblStep);
            _dynamicStepControls.Add(txtX);
            _dynamicStepControls.Add(txtY);
            _dynamicStepControls.Add(btnSet);
            _dynamicStepControls.Add(btnMove);
        }
    }
}
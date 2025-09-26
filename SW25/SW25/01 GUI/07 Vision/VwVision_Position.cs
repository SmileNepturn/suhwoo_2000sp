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

        public VwVision_Position()
        {
            InitializeComponent();
            InitializeStepPositions();
            InitializeEventHandlers();
        }

        private void InitializeStepPositions()
        {
            _stepPositions = new StepPosition[4];
            for (int i = 0; i < 4; i++)
            {
                _stepPositions[i] = new StepPosition(0.0, 0.0);
            }
        }

        private void InitializeEventHandlers()
        {
            btn_Step1_Set.Click += (s, e) => SetCurrentPosition(0);
            btn_Step1_Move.Click += (s, e) => MoveToPosition(0);
            btn_Step2_Set.Click += (s, e) => SetCurrentPosition(1);
            btn_Step2_Move.Click += (s, e) => MoveToPosition(1);
            btn_Step3_Set.Click += (s, e) => SetCurrentPosition(2);
            btn_Step3_Move.Click += (s, e) => MoveToPosition(2);
            btn_Step4_Set.Click += (s, e) => SetCurrentPosition(3);
            btn_Step4_Move.Click += (s, e) => MoveToPosition(3);

            txt_Step1_X.TextChanged += (s, e) => UpdateStepPosition(0);
            txt_Step1_Y.TextChanged += (s, e) => UpdateStepPosition(0);
            txt_Step2_X.TextChanged += (s, e) => UpdateStepPosition(1);
            txt_Step2_Y.TextChanged += (s, e) => UpdateStepPosition(1);
            txt_Step3_X.TextChanged += (s, e) => UpdateStepPosition(2);
            txt_Step3_Y.TextChanged += (s, e) => UpdateStepPosition(2);
            txt_Step4_X.TextChanged += (s, e) => UpdateStepPosition(3);
            txt_Step4_Y.TextChanged += (s, e) => UpdateStepPosition(3);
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
                double x = 0.0, y = 0.0;

                switch (stepIndex)
                {
                    case 0:
                        double.TryParse(txt_Step1_X.Text, out x);
                        double.TryParse(txt_Step1_Y.Text, out y);
                        break;
                    case 1:
                        double.TryParse(txt_Step2_X.Text, out x);
                        double.TryParse(txt_Step2_Y.Text, out y);
                        break;
                    case 2:
                        double.TryParse(txt_Step3_X.Text, out x);
                        double.TryParse(txt_Step3_Y.Text, out y);
                        break;
                    case 3:
                        double.TryParse(txt_Step4_X.Text, out x);
                        double.TryParse(txt_Step4_Y.Text, out y);
                        break;
                }

                _stepPositions[stepIndex] = new StepPosition(x, y);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error updating step position: {ex.Message}");
            }
        }

        private void UpdateStepTextBoxes(int stepIndex)
        {
            StepPosition pos = _stepPositions[stepIndex];

            switch (stepIndex)
            {
                case 0:
                    txt_Step1_X.Text = pos.X.ToString("F3");
                    txt_Step1_Y.Text = pos.Y.ToString("F3");
                    break;
                case 1:
                    txt_Step2_X.Text = pos.X.ToString("F3");
                    txt_Step2_Y.Text = pos.Y.ToString("F3");
                    break;
                case 2:
                    txt_Step3_X.Text = pos.X.ToString("F3");
                    txt_Step3_Y.Text = pos.Y.ToString("F3");
                    break;
                case 3:
                    txt_Step4_X.Text = pos.X.ToString("F3");
                    txt_Step4_Y.Text = pos.Y.ToString("F3");
                    break;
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
            for (int i = 0; i < 4; i++)
            {
                UpdateStepTextBoxes(i);
            }
        }

        private void SaveStepPositions()
        {

        }
    }
}
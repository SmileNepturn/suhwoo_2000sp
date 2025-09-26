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
    public partial class VwVision_Lighting : UserControl, IViewControl
    {
        private struct LightingPattern
        {
            public string Name;
            public int Ch1Value;
            public int Ch2Value;
            public int Ch3Value;
            public int Ch4Value;

            public LightingPattern(string name, int ch1, int ch2, int ch3, int ch4)
            {
                Name = name;
                Ch1Value = ch1;
                Ch2Value = ch2;
                Ch3Value = ch3;
                Ch4Value = ch4;
            }
        }

        private List<LightingPattern> _savedPatterns;
        private bool _isUpdatingFromCode;

        public VwVision_Lighting()
        {
            InitializeComponent();
            InitializeLightingSystem();
            InitializeEventHandlers();
        }

        private void InitializeLightingSystem()
        {
            _savedPatterns = new List<LightingPattern>();
            _isUpdatingFromCode = false;

            trackBar_Ch1.Minimum = 0;
            trackBar_Ch1.Maximum = 100;
            trackBar_Ch1.Value = 0;

            trackBar_Ch2.Minimum = 0;
            trackBar_Ch2.Maximum = 100;
            trackBar_Ch2.Value = 0;

            trackBar_Ch3.Minimum = 0;
            trackBar_Ch3.Maximum = 100;
            trackBar_Ch3.Value = 0;

            trackBar_Ch4.Minimum = 0;
            trackBar_Ch4.Maximum = 100;
            trackBar_Ch4.Value = 0;

            LoadDefaultPatterns();
            UpdateAllChannelValues();
        }

        private void InitializeEventHandlers()
        {
            trackBar_Ch1.ValueChanged += TrackBar_Ch1_ValueChanged;
            trackBar_Ch2.ValueChanged += TrackBar_Ch2_ValueChanged;
            trackBar_Ch3.ValueChanged += TrackBar_Ch3_ValueChanged;
            trackBar_Ch4.ValueChanged += TrackBar_Ch4_ValueChanged;

            txt_Ch1_Value.TextChanged += Txt_Ch1_Value_TextChanged;
            txt_Ch2_Value.TextChanged += Txt_Ch2_Value_TextChanged;
            txt_Ch3_Value.TextChanged += Txt_Ch3_Value_TextChanged;
            txt_Ch4_Value.TextChanged += Txt_Ch4_Value_TextChanged;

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
                SetChannelBrightness(1, trackBar_Ch1.Value);
            }
        }

        private void TrackBar_Ch2_ValueChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode)
            {
                txt_Ch2_Value.Text = trackBar_Ch2.Value.ToString();
                SetChannelBrightness(2, trackBar_Ch2.Value);
            }
        }

        private void TrackBar_Ch3_ValueChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode)
            {
                txt_Ch3_Value.Text = trackBar_Ch3.Value.ToString();
                SetChannelBrightness(3, trackBar_Ch3.Value);
            }
        }

        private void TrackBar_Ch4_ValueChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode)
            {
                txt_Ch4_Value.Text = trackBar_Ch4.Value.ToString();
                SetChannelBrightness(4, trackBar_Ch4.Value);
            }
        }

        private void Txt_Ch1_Value_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode && int.TryParse(txt_Ch1_Value.Text, out int value))
            {
                if (value >= 0 && value <= 100)
                {
                    _isUpdatingFromCode = true;
                    trackBar_Ch1.Value = value;
                    SetChannelBrightness(1, value);
                    _isUpdatingFromCode = false;
                }
            }
        }

        private void Txt_Ch2_Value_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode && int.TryParse(txt_Ch2_Value.Text, out int value))
            {
                if (value >= 0 && value <= 100)
                {
                    _isUpdatingFromCode = true;
                    trackBar_Ch2.Value = value;
                    SetChannelBrightness(2, value);
                    _isUpdatingFromCode = false;
                }
            }
        }

        private void Txt_Ch3_Value_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode && int.TryParse(txt_Ch3_Value.Text, out int value))
            {
                if (value >= 0 && value <= 100)
                {
                    _isUpdatingFromCode = true;
                    trackBar_Ch3.Value = value;
                    SetChannelBrightness(3, value);
                    _isUpdatingFromCode = false;
                }
            }
        }

        private void Txt_Ch4_Value_TextChanged(object sender, EventArgs e)
        {
            if (!_isUpdatingFromCode && int.TryParse(txt_Ch4_Value.Text, out int value))
            {
                if (value >= 0 && value <= 100)
                {
                    _isUpdatingFromCode = true;
                    trackBar_Ch4.Value = value;
                    SetChannelBrightness(4, value);
                    _isUpdatingFromCode = false;
                }
            }
        }

        private void Btn_AllOn_Click(object sender, EventArgs e)
        {
            SetAllChannels(100);
        }

        private void Btn_AllOff_Click(object sender, EventArgs e)
        {
            SetAllChannels(0);
        }

        private void Btn_SavePattern_Click(object sender, EventArgs e)
        {
            string defaultName = "Pattern_" + (_savedPatterns.Count + 1);
            string patternName = ShowInputDialog("Enter pattern name:", "Save Lighting Pattern", defaultName);

            if (!string.IsNullOrEmpty(patternName))
            {
                LightingPattern newPattern = new LightingPattern(
                    patternName,
                    trackBar_Ch1.Value,
                    trackBar_Ch2.Value,
                    trackBar_Ch3.Value,
                    trackBar_Ch4.Value);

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

        private void ComboBox_Pattern_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void SetAllChannels(int brightness)
        {
            _isUpdatingFromCode = true;

            trackBar_Ch1.Value = brightness;
            trackBar_Ch2.Value = brightness;
            trackBar_Ch3.Value = brightness;
            trackBar_Ch4.Value = brightness;

            txt_Ch1_Value.Text = brightness.ToString();
            txt_Ch2_Value.Text = brightness.ToString();
            txt_Ch3_Value.Text = brightness.ToString();
            txt_Ch4_Value.Text = brightness.ToString();

            _isUpdatingFromCode = false;

            SetChannelBrightness(1, brightness);
            SetChannelBrightness(2, brightness);
            SetChannelBrightness(3, brightness);
            SetChannelBrightness(4, brightness);
        }

        private void LoadPattern(LightingPattern pattern)
        {
            _isUpdatingFromCode = true;

            trackBar_Ch1.Value = pattern.Ch1Value;
            trackBar_Ch2.Value = pattern.Ch2Value;
            trackBar_Ch3.Value = pattern.Ch3Value;
            trackBar_Ch4.Value = pattern.Ch4Value;

            txt_Ch1_Value.Text = pattern.Ch1Value.ToString();
            txt_Ch2_Value.Text = pattern.Ch2Value.ToString();
            txt_Ch3_Value.Text = pattern.Ch3Value.ToString();
            txt_Ch4_Value.Text = pattern.Ch4Value.ToString();

            _isUpdatingFromCode = false;

            SetChannelBrightness(1, pattern.Ch1Value);
            SetChannelBrightness(2, pattern.Ch2Value);
            SetChannelBrightness(3, pattern.Ch3Value);
            SetChannelBrightness(4, pattern.Ch4Value);

            MessageBox.Show($"Pattern '{pattern.Name}' loaded successfully!", "Load Complete",
                          MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void UpdateAllChannelValues()
        {
            _isUpdatingFromCode = true;
            txt_Ch1_Value.Text = trackBar_Ch1.Value.ToString();
            txt_Ch2_Value.Text = trackBar_Ch2.Value.ToString();
            txt_Ch3_Value.Text = trackBar_Ch3.Value.ToString();
            txt_Ch4_Value.Text = trackBar_Ch4.Value.ToString();
            _isUpdatingFromCode = false;
        }

        private void LoadDefaultPatterns()
        {
            _savedPatterns.Add(new LightingPattern("Full Bright", 100, 100, 100, 100));
            _savedPatterns.Add(new LightingPattern("Red Only", 100, 0, 0, 0));
            _savedPatterns.Add(new LightingPattern("Green Only", 0, 100, 0, 0));
            _savedPatterns.Add(new LightingPattern("Blue Only", 0, 0, 100, 0));
            _savedPatterns.Add(new LightingPattern("White Only", 0, 0, 0, 100));
            _savedPatterns.Add(new LightingPattern("Balanced", 50, 50, 50, 50));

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

        private void SetChannelBrightness(int channel, int brightness)
        {

        }

        public void Open()
        {
            LoadSavedPatterns();
        }

        public void Close()
        {
            SaveCurrentPatterns();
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

        private void LoadSavedPatterns()
        {

        }

        private void SaveCurrentPatterns()
        {

        }
    }
}
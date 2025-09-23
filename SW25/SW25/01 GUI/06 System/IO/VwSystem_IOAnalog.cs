using SwComponent;
using SwComponent.PAD;
using SwUtil;
using System;
using System.Linq;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwSystem_IOAnalog : UserControl, IViewControl
    {
        private ExNumberPadHelper _padHelper;

        private Panel[] _pnlBase = new Panel[15];
        private ComboBox[] _cmbs = new ComboBox[15];
        private ExTextBox[] _txtOff = new ExTextBox[15];
        private ExTextBox[] _txtOn = new ExTextBox[15];
        private Label[] _lblOff = new Label[15];
        private Label[] _lblOn = new Label[15];
        private Label[] _lblVal = new Label[15];

        public VwSystem_IOAnalog() 
        {
            InitializeComponent();

            for (int i = 0; i < 15; i++)
            {
                _pnlBase[i] = (Panel)pnl_Base.Controls[$"pnl_{i}"];
                _pnlBase[i].Visible = false;
                _pnlBase[i].Tag = i;
                _cmbs[i] = (ComboBox)_pnlBase[i].Controls[$"cmb_{i}"];
                _cmbs[i].Items.Clear();
                foreach (string name in Io.Manager.AiList)
                {
                    _cmbs[i].Items.Add(name);
                }
                _txtOff[i] = (ExTextBox)_pnlBase[i].Controls[$"txt_Off{i}"];
                _lblOff[i] = (Label)_pnlBase[i].Controls[$"lbl_Off{i}"];
                _txtOn[i] = (ExTextBox)_pnlBase[i].Controls[$"txt_On{i}"];
                _lblOn[i] = (Label)_pnlBase[i].Controls[$"lbl_On{i}"];
                Panel pnl = pnl_Base.Controls[$"pnl_Cur{i}"] as Panel;
                pnl.Visible = false;
                _lblVal[i] = (Label)pnl.Controls[$"lbl_Cur{i}"];

                if (i < Io.Manager.AiList.Count)
                {
                    _cmbs[i].SelectedIndex = i;
                    _pnlBase[i].Visible = true;
                    pnl.Visible = true;
                }
            }

            if (Globals.PAD_OPTION == 1)
            {
                _padHelper = new ExNumberPadHelper(this);
                _padHelper.AttachAllExTextBoxes();
            }
        }

        public void Open()
        {
            Set();
        }

        public void Close()
        {
     
        }

        public void Release()
        {
            
        }

        public void OnTick()
        {
            for (int i = 0; i < 15; i++)
            {
                if (_cmbs[i].SelectedIndex >= 0)
                {
                    string name = _cmbs[i].SelectedItem.ToString();
                    int id = Io.Manager.AnMap.Values.FirstOrDefault(x => x.Name == name).SwID;
                    _lblVal[i].Text = Io.Manager.GetAnalog(id).ToString();
                }
                else
                {
                    _lblVal[i].Text = "-";
                }
            }
        }

        public void Get()
        {
            for (int i = 0; i < 15; i++)
            {
                if (_cmbs[i].SelectedIndex >= 0)
                {
                    string name = _cmbs[i].SelectedItem.ToString();
                    int id = Io.Manager.AnMap.Values.FirstOrDefault(x => x.Name == name).SwID;
                    Io.Manager.AnMap[id].OffDigital = SwMath.ToDouble(_txtOff[i].Text);
                    Io.Manager.AnMap[id].OffAnalog = SwMath.ToDouble(_lblOff[i].Text);
                    Io.Manager.AnMap[id].OnDigital = SwMath.ToDouble(_txtOn[i].Text);
                    Io.Manager.AnMap[id].OnAnalog = SwMath.ToDouble(_lblOn[i].Text);
                }
            }
        }

        public void Set()
        {
            for (int i = 0; i < 15; i++)
            {
                bool isEmpty = true;
                if (_cmbs[i].SelectedIndex >= 0)
                {
                    string name = _cmbs[i].SelectedItem.ToString();
                    var result = Io.Manager.AnMap.Values.FirstOrDefault(x => x.Name == name);
                    if (result.Name != "")
                    {
                        isEmpty = false;
                        _txtOff[i].Text = result.OffDigital.ToString();
                        _lblOff[i].Text = result.OffAnalog.ToString();
                        _txtOn[i].Text = result.OnDigital.ToString();
                        _lblOn[i].Text = result.OnAnalog.ToString();
                    }
                }

                if (isEmpty)
                {
                    _txtOff[i].Text = "";
                    _lblOff[i].Text = "";
                    _txtOn[i].Text = "";
                    _lblOn[i].Text = "";
                }
            }
        }

        private void btn_OffOn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            int tag = int.Parse(btn.Parent.Tag.ToString());

            if (_cmbs[tag].SelectedIndex < 0)
            { return; }

            string name = _cmbs[tag].SelectedItem.ToString();
            var result = Io.Manager.AnMap.Values.FirstOrDefault(x => x.Name == name);
            int analog = BitConverter.ToInt16(Io.Manager.GetBytes(result.Addr, result.Size), 0);
            if (btn.Name.Contains("Off"))
            {
                _lblOff[tag].Text = analog.ToString();
            }
            else
            {
                _lblOn[tag].Text = analog.ToString();
            }
        }
    }
}

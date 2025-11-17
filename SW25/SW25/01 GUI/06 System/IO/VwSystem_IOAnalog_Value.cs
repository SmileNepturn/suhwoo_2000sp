using SwComponent;
using SwTools.IO;
using SwUtil;
using System;
using System.Linq;
using System.Windows.Forms;


namespace SW25.GUI
{
    public partial class VwSystem_IOAnalog_Value : UserControl, IViewControl
    {
        private Panel[] _pnlBase = new Panel[15];
        private ExTextBox[] _txtOff = new ExTextBox[15];
        private ExTextBox[] _txtOn = new ExTextBox[15];
        private Label[] _lblOff = new Label[15];
        private Label[] _lblOn = new Label[15];
        private Label[] _lblVal = new Label[15];
        private Label[] _lblName = new Label[15];
        private string[] _analogsum = new string[Io.Manager.AiList.Count];
        private int _ncurrentPage = 0;
        private int _totalPage = 0;

        public VwSystem_IOAnalog_Value()
        {
            InitializeComponent();
            int j = 0;
            foreach (string name in Io.Manager.AiList)
            {
                _analogsum[j] = name; // 전체 목록 이름 저장
                j++;
            }
            for (int i = 0; i < 15; i++)
            {
                _pnlBase[i] = (Panel)pnl_Base.Controls[$"pnl_{i}"];
                _pnlBase[i].Visible = false;
                _pnlBase[i].Tag = i;

                _lblName[i] = (Label)_pnlBase[i].Controls[$"lbl_{i}"];


                _txtOff[i] = (ExTextBox)_pnlBase[i].Controls[$"txt_Off{i}"];
                _lblOff[i] = (Label)_pnlBase[i].Controls[$"lbl_Off{i}"];
                _txtOn[i] = (ExTextBox)_pnlBase[i].Controls[$"txt_On{i}"];
                _lblOn[i] = (Label)_pnlBase[i].Controls[$"lbl_On{i}"];

                Panel pnlCur = pnl_Base.Controls[$"pnl_Cur{i}"] as Panel;
                _lblVal[i] = (Label)pnlCur.Controls[$"lbl_Cur{i}"];

                _pnlBase[i].Visible = false;
                pnlCur.Visible = false;

                if (i < Io.Manager.AiList.Count)
                {
                    _pnlBase[i].Visible = true;
                    pnlCur.Visible = true;
                }
                _totalPage = (Io.Manager.AiList.Count+14) / 15;
            }
        }
        public void Open()
        {
            Set();
            _ShowPage(0);
        }


        public void Close()
        {

        }

        public void Release()
        {

        }

        public void OnTick()
        {

        }

        public void Get()
        {
            for (int i = 0; i < 15; i++)
            {
                string name = _analogsum[i];
                _lblName[i].Text = name; //name에 이름 넣어주기
                
                int id = Io.Manager.AnMap.Values.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)).SwID;
                Io.Manager.AnMap[id].OffDigital = SwMath.ToDouble(_txtOff[i].Text);
                Io.Manager.AnMap[id].OffAnalog = SwMath.ToDouble(_lblOff[i].Text);
                Io.Manager.AnMap[id].OnDigital = SwMath.ToDouble(_txtOn[i].Text);
                Io.Manager.AnMap[id].OnAnalog = SwMath.ToDouble(_lblOn[i].Text);

            }
        }

        public void Set()
        {
            for (int i = 0; i < 15; i++)
            {
                bool isEmpty = true;

                string name = _analogsum[i];
                
                var result = Io.Manager.AnMap.Values.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
                if (result.Name != "")
                {
                    isEmpty = false;
                    _txtOff[i].Text = result.OffDigital.ToString();
                    _lblOff[i].Text = result.OffAnalog.ToString();
                    _txtOn[i].Text = result.OnDigital.ToString();
                    _lblOn[i].Text = result.OnAnalog.ToString();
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

            string name = _analogsum[tag];
            var result = Io.Manager.AnMap.Values.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase));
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

        private void _ShowPage(int page)
        {
            _ncurrentPage = page;
            int start = page * 15;

            for (int i = 0; i < 15; i++)
            {
                int idx = start + i;

                if (idx < Io.Manager.AiList.Count)
                {
                    if (idx <= Io.Manager.AiList.Count)
                    {
                        string name = _analogsum[idx];
                        var result = Io.Manager.AnMap.Values.FirstOrDefault(x => string.Equals(x.Name, name, StringComparison.OrdinalIgnoreCase)); //대소문자 구분 하지않고 매칭

                        _pnlBase[i].Visible = true;
                        _lblName[i].Text = result.Name;
                        _txtOff[i].Text = result.OffDigital.ToString();
                        _lblOff[i].Text = result.OffAnalog.ToString();
                        _txtOn[i].Text = result.OnDigital.ToString();
                        _lblOn[i].Text = result.OnAnalog.ToString();
                    }
                }
                else
                {
                    _lblName[i].Text = "-";
                    _txtOff[i].Text = "-";
                    _lblOff[i].Text = "-";
                    _txtOn[i].Text = "-";
                    _lblOn[i].Text = "-";
                    _pnlBase[i].Visible = false;
                }
            }

            lbl_Count.Text = $"({_ncurrentPage + 1} / {_totalPage})";
            btn_Prev.Visible = (_ncurrentPage > 0);
            btn_Next.Visible = (_ncurrentPage < _totalPage - 1);

        }
       
        private void btn_Prev_Click(object sender, EventArgs e)
        {
            if (_ncurrentPage > 0)
                _ShowPage(_ncurrentPage - 1);
        }

        private void btn_Next_Click(object sender, EventArgs e)
        {
            int totalPage = (Io.Manager.AiList.Count + 14) / 15;
            if (_ncurrentPage < totalPage - 1)
                _ShowPage(_ncurrentPage + 1);
        }
    }
}


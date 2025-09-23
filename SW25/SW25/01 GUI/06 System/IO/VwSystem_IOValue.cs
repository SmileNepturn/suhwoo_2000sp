using SwComponent;
using SwTools.IO;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace SW25.GUI
{
    public enum EIoType
    {
        INPUT,
        OUTPUT,
    }

    public partial class VwSystem_IOValue : UserControl, IViewControl
    {
        private EIoType _type;
        private Color[] _color = new Color[2];

        private int _currentPage = 0;
        private int _totalPage = 0;

        private int _startByte = 0;

        private List<IoSetting> _allList;
        private List<IoSetting> _pageList;

        private Panel[] _pnls = new Panel[16];
        private Label[] _lbls = new Label[16];
        private Label[] _lblNums = new Label[16];
        private Label[] _lblNotes = new Label[16];

        public VwSystem_IOValue(EIoType io)
        {
            InitializeComponent();
            for (int i = 0; i < 16; i++)
            {
                _pnls[i] = pnl_List.Controls[$"pnl_{i}"] as Panel;
                _lbls[i] = _pnls[i].Controls[$"lbl_Val{i}"] as Label;
                _lblNums[i] = _pnls[i].Controls[$"lbl_Num{i}"] as Label;
                _lblNotes[i] = _pnls[i].Controls[$"lbl_Note{i}"] as Label;
            }

            btn_Prev.Visible = false; //첫 화면에서 UP 버튼 비활성화

            _type = io;
            _color[0] = Color.LightGray;
            _color[1] = (io == EIoType.INPUT) ? Color.Lime : Color.Red;

            _allList = (io == EIoType.INPUT) ? Io.Manager.InList : Io.Manager.OutList;

            _totalPage = _allList.Count / 16;
        }
               
        public void Open()
        {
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
            _UpdateVal();
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void _ShowPage(int page)
        {
            _currentPage = page;
            _startByte = page * 2;
            int start = page * 16;

            for (int i = 0; i < 16; i++)
            {
                int idx = start + i;

                if (idx < _allList.Count)
                {
                    IoSetting item = _allList[idx];

                    _lblNums[i].Text = item.Label;
                    _lblNotes[i].Text = item.Name;
                    _pnls[i].Visible = true;
                }
                else
                {
                    _pnls[i].Visible = false;
                }
            }

            lbl_Count.Text = $"({_currentPage + 1} / {_totalPage})";

            // 버튼 상태 갱신
            btn_Prev.Visible = (_currentPage > 0);
            btn_Next.Visible = (_currentPage < _totalPage - 1);
        }

        private void _UpdateVal()
        {
            for (int i = 0; i < 16; i++)
            {
                int offset = i / 8;
                int bit = i % 8;
                bool isVal = Io.Manager.Get(_startByte + offset, bit, _type == EIoType.INPUT);
                _lbls[i].Text = isVal ? "ON" : "OFF";
                _lbls[i].BackColor = isVal ? _color[1] : _color[0];
            }
        }

        private void btn_Prev_Click(object sender, EventArgs e)
        {
            _ShowPage(_currentPage - 1);
        }

        private void btn_Next_Click(object sender, EventArgs e)
        {
            _ShowPage(_currentPage + 1);
        }

        private void lbl_Val_BackColorChanged(object sender, EventArgs e)
        {
            Label lbl = sender as Label;
            lbl.Text = (lbl.BackColor == _color[1]) ? "ON" : "OFF";
        }

        private void lbl_Val_Click(object sender, EventArgs e)
        {
            // OUTPUT 모드에서만 동작
            if (!Data.IsVirtual && _type == EIoType.INPUT) return;

            Label lbl = sender as Label;
            int index = int.Parse(lbl.Tag.ToString());
            int offset = index / 8;
            int bit = index % 8;
            Io.Manager.Set(_startByte + offset, bit, _type == EIoType.INPUT);
        }
    }
}

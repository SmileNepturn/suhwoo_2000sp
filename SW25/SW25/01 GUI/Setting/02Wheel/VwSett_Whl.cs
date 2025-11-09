using SW25.GUI.WheelUI;
using SwComponent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwSett_Whl : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            LIST,
            EDIT1,
            EDIT2,
        }

        private int _number = 0;

        private readonly ViewManager<EView> _view;
        private readonly VwSett_WhlLst _vwList = new VwSett_WhlLst();
        private readonly VwSett_WhlEdt _vwEdit1 = new VwSett_WhlEdt(Globals.STAGE_1);
        private readonly VwSett_WhlEdt _vwEdit2 = new VwSett_WhlEdt(Globals.STAGE_2);

        public VwSett_Whl() 
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.LIST, _vwList);
            _view.Register(EView.EDIT1, _vwEdit1);
            _view.Register(EView.EDIT2, _vwEdit2);

            _vwList.GoEdit += _GoEdit;

            btn_List.Visible = false;
            btn_Edit.Visible = false;
            btn_Save.Visible = false;
        }

        public void Open()
        {
            _view.Show(EView.LIST);

            btn_List.Visible = false;
            btn_Edit.Visible = false;
            btn_Save.Visible = false;
        }

        public void Close()
        {
            _view.Stop();
        }

        public void Release()
        {
            _view.Dispose();
        }

        public void OnTick()
        {

        }

        public void Get()
        {
            if (_number == Globals.STAGE_1)
            {
                _vwEdit1.Get();
            }
            else
            {
                _vwEdit2.Get();
            }
        }

        public void Set()
        {
            if (_number == Globals.STAGE_1)
            {
                _vwEdit1.Set();
            }
            else
            {
                _vwEdit2.Set();
            }
        }

        private void _GoEdit(bool isSelect)
        {
            btn_Edit.Visible = isSelect;
        }

        private void btn_List_Click(object sender, EventArgs e)
        {
            _view.Show(EView.LIST);

            btn_List.Visible = false;
            btn_Edit.Visible = false;
            btn_Save.Visible = false;
        }

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            _number = Globals.STAGE_1;

            Data.TempPad[_number].Load(_vwList.WheelName);

            if (_number == Globals.STAGE_1)
            {
                _view.Show(EView.EDIT1);
            }
            else
            {
                _view.Show(EView.EDIT2);
            }

            Set();

            btn_List.Visible = true;
            btn_Edit.Visible = false;
            btn_Save.Visible = true;
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Get();
            Data.TempPad[_number].Save();

            // 수정한 패드가 현재 로드된 패드면 로드된 패드 리로드
            if (Data.TempPad[_number].Name == Data.Grind[_number].Pad.Name)
            {
                Data.Grind[_number].Pad.Load(Data.Grind[_number].Pad.Name);
            }

            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"PAD({_number}) -> SAVE Button click");
            MessageManager.ShowNotice(EMessageType.NOTICE, "The pad has been saved successfully.");
        }
    }
}

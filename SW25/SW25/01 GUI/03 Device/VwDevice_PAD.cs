//using SW25.GUI.WheelUI;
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
    public partial class VwDevice_PAD : UserControl, IViewControl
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
        private readonly VwDevice_PADList _vwList = new VwDevice_PADList();
        private readonly VwDevice_PADEdit _vwEdit1 = new VwDevice_PADEdit(Globals.STAGE_1);
        private readonly VwDevice_PADEdit _vwEdit2 = new VwDevice_PADEdit(Globals.STAGE_2);

        public VwDevice_PAD() 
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
            Data.TempPad[Globals.STAGE_1].Load(_vwList.WheelName);
            _view.Show(EView.EDIT1);
            Set();

            btn_List.Visible = true;
            btn_Edit.Visible = false;
            btn_Save.Visible = true;

            // 버튼 위치 조정
            btn_List.Location = new Point(130, 820);
            btn_Save.Location = new Point(10, 820);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Get();

            Data.TempPad[_number].Save();

            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"PAD({_number}) -> SAVE Button click");
            MessageManager.ShowNotice(EMessageType.NOTICE, "The pad has been saved successfully.");
        }
    }
}

using SW25.GUI.RecipeUI;
using SwComponent;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwSett_Rcp : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,

            LIST,
            EDIT,
        }


        private int _number = 0;

        private readonly ViewManager<EView> _view;
        private readonly VwSett_RcpLst _vwList = new VwSett_RcpLst();
        private readonly VwSett_RcpEdt _vwEdit = new VwSett_RcpEdt();

        public VwSett_Rcp() : base()
        {
            InitializeComponent();

            // Panel 바인딩 
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.LIST, _vwList);
            _view.Register(EView.EDIT, _vwEdit);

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
            _vwEdit.Get();
        }

        public void Set()
        {
            _vwEdit.Set();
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
            Data.EditGroup = _vwList.Group;
            Data.EditRecipeName = _vwList.Recipe;
            Data.EditRecipe[_number].Load(_vwList.Group, _vwList.Recipe);
            _view.Show(EView.EDIT);
            Set();

            btn_List.Visible = true;
            btn_Edit.Visible = false;
            btn_Save.Visible = true;
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            EView view = _view.Current;
            _view.Get(view);
            Data.EditRecipe[_number].Save();
            // 수정한 레시피가 현재 로드된 레시피면 로드된 레시피 리로드
            if (Data.EditGroup == Data.Grind[0].Recipe.Group &&
                Data.EditRecipeName == Data.Grind[0].Recipe.Name)
            {
                Data.Grind[0].Recipe.Load();
            }

            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"RECIPE -> SAVE Button click");
            MessageManager.ShowNotice(EMessageType.NOTICE, "The recipe has been saved successfully.");
        }
    }
}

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
    public partial class VwDevice_Recipe : UserControl, IViewControl
    {
        private int _number = 0;

        private enum EView
        {
            NONE,

            LIST,
            EDIT,
        }

        private readonly ViewManager<EView> _view;
        private readonly VwDevice_RecipeList _vwList = new VwDevice_RecipeList();
        private readonly VwRecipe_Edit _vwEdit = new VwRecipe_Edit();

        public VwDevice_Recipe() : base()
        {
            InitializeComponent();

            _number = Globals.STAGE_1;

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
        private void ShowScreen(EView viewType, Size targetSize)
        {
            this.AutoScaleMode = AutoScaleMode.None;
            pnl_View.AutoScroll = false;
            pnl_View.Dock = DockStyle.None;
            pnl_View.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnl_View.Padding = Padding.Empty;
            pnl_View.Margin = Padding.Empty;

            pnl_View.SuspendLayout();
            pnl_View.Size = targetSize;
            pnl_View.Location = Point.Empty;
            pnl_View.ResumeLayout();

            // 화면 전환
            _view.Show(viewType);
        }


        private void ShowScreen(EView viewType)
        {
            this.AutoScaleMode = AutoScaleMode.None;
            pnl_View.AutoScroll = false;
            pnl_View.Dock = DockStyle.None;
            pnl_View.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            pnl_View.Padding = Padding.Empty;
            pnl_View.Margin = Padding.Empty;

            // 화면 전환만 수행
            _view.Show(viewType);
        }

        private void btn_List_Click(object sender, EventArgs e)
        {
            ShowScreen(EView.LIST);

            btn_List.Visible = false;
            btn_Edit.Visible = false;
            btn_Save.Visible = false;
        }



        //
        // 일단 STAGE1으로 고정, 변경필요

        private void btn_Edit_Click(object sender, EventArgs e)
        {
            Data.EditGroup = _vwList.Group;
            Data.EditRecipeName = _vwList.Recipe;
            Data.EditRecipe[_number].Load(_vwList.Group, _vwList.Recipe);

            ShowScreen(EView.EDIT);
            Set();

            btn_List.Visible = true;
            btn_Edit.Visible = false;
            btn_Save.Visible = true;

            // 위치만 초기화 (사이즈 조정 없음)
            pnl_View.Location = Point.Empty;

            // 버튼 위치 조정
            btn_List.Location = new Point(10, 750);
            btn_Save.Location = new Point(10, 820);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            EView view = _view.Current;
            _view.Get(view);
            Data.EditRecipe[_number].Save();
            // 수정한 레시피가 현재 로드된 레시피면 로드된 레시피 리로드
            if (Data.EditGroup == Data.Grind[_number].Recipe.Group &&
                Data.EditRecipeName == Data.Grind[_number].Recipe.Name)
            {
                Data.Grind[_number].Recipe.Load();
            }

            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"RECIPE -> SAVE Button click");
            MessageManager.ShowNotice(EMessageType.NOTICE, "The recipe has been saved successfully.");
        }
    }
}

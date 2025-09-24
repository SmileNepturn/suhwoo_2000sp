//using SW25.GUI.PositionUI;
using SwComponent;
using System;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwDevice_Pos : UserControl, IViewControl
    {
        public enum EView
        {
            NONE,
            SYSTEM,
            BASE,
        }

        private readonly ViewManager<EView> _view;

        public VwDevice_Pos()
        {
            InitializeComponent();

            _view = new ViewManager<EView>(pnl_View);
            _view.Register(EView.SYSTEM, new VwDevice_PosSystem());
            _view.Register(EView.BASE, new VwDevice_PosBase());

            rdb_Sys.Tag = EView.SYSTEM;
            rdb_Base.Tag = EView.BASE;
        }

        public void Open()
        {
            btn_Save.Visible = Data.State == EState.IDLE;

            _view.Show(EView.SYSTEM);
            rdb_Sys.Checked = true;
            OnTick();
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
            btn_Save.Visible = (Data.State == EState.IDLE || Data.State == EState.ERROR);
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            _view.Show((EView)rdb.Tag);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            EView view = _view.Current;
            _view.Get(view);
            switch (view)
            {
                case EView.BASE:
                    PosBase.Save();
                    break;
                case EView.SYSTEM:
                    PosSystem.Save();
                    break;
            }

            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"OPTION -> SAVE({view}) button click.");
            MessageManager.ShowNotice(EMessageType.NOTICE, $"The position({view.ToString().ToLower()}) has been saved successfully.");
        }
    }
}

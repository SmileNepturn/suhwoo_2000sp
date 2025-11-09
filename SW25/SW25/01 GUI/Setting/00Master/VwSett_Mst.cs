using SW25.GUI.MasterUI;
using SwComponent;
using System;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwSett_Mst : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            MASTER1,
        }

        private readonly ViewManager<EView> _view;

        public VwSett_Mst() : base()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.MASTER1, new VwSett_Mst1());
        }

        public void Open()
        {
            _view.Show(EView.MASTER1);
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
            _view.Get();
        }

        public void Set()
        {

        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Get();
            Data.Mst.Save();

            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"MASTER -> SAVE Button click");
            MessageManager.ShowNotice(EMessageType.NOTICE, "The master has been saved successfully.");
        }
    }
}

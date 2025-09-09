using SW25.GUI.OptionUI;
using SwComponent;
using System;
using System.Windows.Forms;

namespace SW25.GUI
{
    public partial class VwSett_Opt : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            GENERAL,
            GRIND,
            MEASURE,
            LEVEL,
        }

        private readonly ViewManager<EView> _view;

        public VwSett_Opt() : base()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);
            _view.Register(EView.GENERAL, new VwSett_OptGen());
            _view.Register(EView.GRIND, new VwSett_OptGrd(0));
            _view.Register(EView.MEASURE, new VwSett_OptMea());
            _view.Register(EView.LEVEL, new VwSett_OptLv());

            rdb_Gen.Tag = EView.GENERAL;
            rdb_Grd.Tag = EView.GRIND;
            rdb_Mea.Tag = EView.MEASURE;
            rdb_Lv.Tag = EView.LEVEL;
        }

        public void Open()
        {
            btn_Save.Visible = Data.State == EState.IDLE;

            _view.Show(EView.GENERAL);
            rdb_Gen.Checked = true;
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
            btn_Save.Visible = Data.State == EState.IDLE;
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
            switch(view)
            {
                case EView.GENERAL:
                    Option.Save_General();
                    break;
                case EView.GRIND:
                    Option.Save_Grind();
                    break;
                case EView.MEASURE:
                    Option.Save_Measure();
                    break;
                case EView.LEVEL:
                    Option.Save_Level();
                    break;
            }

            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"OPTION -> SAVE({view}) Button click");
            MessageManager.ShowNotice(EMessageType.NOTICE, $"The option({view.ToString().ToLower()}) has been saved successfully.");
        }
    }
}

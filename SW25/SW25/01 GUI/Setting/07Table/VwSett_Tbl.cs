using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SW25.GUI.TABLE;
using SwComponent;


namespace SW25.GUI
{
    public partial class VwSett_Tbl : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,

            GRIND,
            DRESSING            
        }

        private readonly ViewManager<EView> _view;
        public VwSett_Tbl()
        {
            InitializeComponent();
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.GRIND, new VwSett_Tbl_TbGrd());
            _view.Register(EView.DRESSING, new VwSett_Tbl_Drs());

            rdb_Grd.Tag = EView.GRIND;
            rdb_Drs.Tag = EView.DRESSING;
        }
        public void Open()
        {
            _view.Show(EView.DRESSING);
            rdb_Drs.Checked = true;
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
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"TABLE -> {rdb.Text} button click.");
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            EView view = _view.Current;
            _view.Get(view);
            switch (view)
            {
                case EView.GRIND:
                    Data.Table[0].Save();
                    break;
                case EView.DRESSING:
                    Data.Table[0].Save();
                    break;
            }

            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"TABLE -> SAVE({view}) button click.");
            MessageManager.ShowNotice(EMessageType.NOTICE, $"The parameter({view.ToString().ToLower()}) has been saved successfully.");
        }
    }
}

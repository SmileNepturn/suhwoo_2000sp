using SW25.PosUI;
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

namespace SW25.GUI.PositionUI
{
    public partial class VwSett_PosSys : UserControl, IViewControl
    {
        public enum Eview
        {
            NONE,
            GRIND1,
        }

        private readonly ViewManager<Eview> _view;

        public VwSett_PosSys() 
        {
            InitializeComponent();

            _view = new ViewManager<Eview>(pnl_View);
            _view.Register(Eview.GRIND1, new VwPosList(ESequence.STAGE1, EPosType.SYSTEM)); 

            rdb_Grd1.Tag = Eview.GRIND1;
        }

        public void Open()
        {
            _view.Show(Eview.GRIND1);
            rdb_Grd1.Checked = true;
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
            _view.Get();
        }

        public void Set()
        {
            _view.Set();
        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            _view.Show((Eview)rdb.Tag);
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"SETTING->POSITION Menu change ({rdb.Tag}");
        }
    }
}

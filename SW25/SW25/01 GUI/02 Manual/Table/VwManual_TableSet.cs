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
    public partial class VwManual_TableSet : UserControl, IViewControl
    {
        public enum Eview
        {
            NONE,
            STAGE1,
            STAGE2,
        }
        private readonly ViewManager<Eview> _view;
        public VwManual_TableSet()
        {
            InitializeComponent();
            _view = new ViewManager<Eview>(pnl_View);
            _view.Register(Eview.STAGE1, new VwManual_Table(ESequence.STAGE1));
            _view.Register(Eview.STAGE2, new VwManual_Table(ESequence.STAGE2));

            rdb_Stage1.Tag = Eview.STAGE1;
            rdb_Stage2.Tag = Eview.STAGE2;
        }
        public void Open()
        {
            _view.Show(Eview.STAGE1);
            rdb_Stage1.Checked = true;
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
            if (_view == null) return;

            RadioButton rdb = sender as RadioButton;
            _view.Show((Eview)rdb.Tag);
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"SETTING->POSITION Menu change ({rdb.Tag})");
        }
    }
}

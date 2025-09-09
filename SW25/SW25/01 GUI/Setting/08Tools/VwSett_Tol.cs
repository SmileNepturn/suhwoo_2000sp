using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SW25.GUI.ToolUI;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwSett_Tol : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,

            MOTION,
            SPINDLE,
            PROBE,
            LASER,
            TLAMP,
        }

        private readonly ViewManager<EView> _view;

        public VwSett_Tol()
        {
            InitializeComponent();

            _view = new ViewManager<EView>(pnl_View);
            _view.Register(EView.MOTION, new VwSett_TolMot());
            _view.Register(EView.SPINDLE, new VwSett_TolSpl());
            _view.Register(EView.PROBE, new VwSett_TolPrb());
            _view.Register(EView.LASER, new VwSett_TolLsr());
            _view.Register(EView.TLAMP, new VwSett_TolLamp());

            rdb_Mot.Tag = EView.MOTION;
            rdb_Spl.Tag = EView.SPINDLE;
            rdb_Prb.Tag = EView.PROBE;
            rdb_Lsr.Tag = EView.LASER;
            rdb_Lamp.Tag = EView.TLAMP;
        }

        public void Open()
        {
            _view.Show(EView.MOTION);
            rdb_Mot.Checked = true;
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
            btn_Save.Visible = Data.IsEnable;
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
            //_Log($"[TOOLS->{rdb.Text}] button click.");
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            bool isSkip = false;
            EView view = _view.Current;
            _view.Get(view);
            switch (view)
            {
                case EView.MOTION:
                    Motion.Manager.Save();
                    break;
                case EView.SPINDLE:
                    Spindle.Manager.Save();
                    break;
                case EView.PROBE:
                    Probe.Manager.Save();
                    break;
                case EView.LASER:
                    isSkip = true;
                    break;
                case EView.TLAMP:
                    TowerLamp.Save();
                    break;
            }

            if (!isSkip)
            {
                LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"TOOLS -> SAVE({view}) Button click");
                MessageManager.ShowNotice(EMessageType.NOTICE, $"The tools({view.ToString().ToLower()}) has been saved successfully.");
            }
        }
    }
}

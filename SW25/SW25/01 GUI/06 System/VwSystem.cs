using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ScottPlot;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwSystem : UserControl, IViewControl
    {
        private enum EView
        {
            NONE,
            DIO,
            AIO,
            MOTION,
            SPINDLE,
            PROBE,
            LASER,
            TOWER,
            MASTER,
            VISION,
        }

        private readonly ViewManager<EView> _view;

        public VwSystem()
        {
            InitializeComponent();

            // Panel 바인딩
            _view = new ViewManager<EView>(pnl_View);

            _view.Register(EView.DIO, new VwSystem_IODigital());
            _view.Register(EView.AIO, new VwSystem_IOAnalog());
            _view.Register(EView.MOTION, new VwSystem_Motion());
            _view.Register(EView.SPINDLE, new VwSystem_Spindle());
            _view.Register(EView.PROBE, new VwSystem_Probe());
            _view.Register(EView.LASER, new VwSystem_Laser());
            _view.Register(EView.TOWER, new VwSystem_Tower());
            _view.Register(EView.MASTER, new VwSystem_Master());
            _view.Register(EView.VISION, new VwVision())
;
            rdb_DIO.Tag = EView.DIO;
            rdb_AIO.Tag = EView.AIO;
            rdb_Motion.Tag = EView.MOTION;
            rdb_Spindle.Tag = EView.SPINDLE;
            rdb_Probe.Tag = EView.PROBE;
            rdb_Laser.Tag = EView.LASER;
            rdb_Tower.Tag = EView.TOWER;
            rdb_Master.Tag = EView.MASTER;
            rdb_Vision.Tag = EView.VISION;
        }

        public void Open()
        {
            rdb_DIO.Checked = true;
            _view.Show(EView.DIO);
            btn_Save.Visible = false;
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

        }

        public void Set()
        {

        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rdb && rdb.Checked)
            {
                _view.Show((EView)rdb.Tag);
                if((EView)rdb.Tag == EView.DIO)
                {
                    btn_Save.Visible = false;
                }
                else
                {
                    btn_Save.Visible = true;
                }
            }
        }

        private void btn_Save_Click(object sender, EventArgs e)  // 항목 추가 필요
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
                //case EView.LASER:
                //    Laser.Manager.Save();
                //    break;
                    
            }

            if (!isSkip)
            {
                LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"TOOLS -> SAVE({view}) Button click");
                MessageManager.ShowNotice(EMessageType.NOTICE, $"The tools({view.ToString().ToLower()}) has been saved successfully.");
            }
        }
    }
}

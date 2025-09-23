using SW25.GUI.IoUI;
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
    
    public partial class VwSystem_IO : UserControl, IViewControl
    {
        public enum EView
        {
            NONE,
            DIGITAL,
            ANALOG,
        }
        private readonly ViewManager<EView> _view;

        public VwSystem_IO() : base()
        {
            InitializeComponent();

            _view = new ViewManager<EView>(pnl_View);
            _view.Register(EView.DIGITAL, new VwSystem_IODigital());
            _view.Register(EView.ANALOG, new VwSystem_IOAnalog());

            rdb_Io.Tag = EView.DIGITAL;
            rdb_Anl.Tag = EView.ANALOG;
        }

        public void Open()
        {
            _view.Show(EView.DIGITAL);
            rdb_Io.Checked = true;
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
            if (_view.Current == EView.ANALOG)
            { btn_Save.Visible = Data.IsEnable; }
            else
            { btn_Save.Visible = false; }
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
            if (view == EView.ANALOG)
            {
                _view.Get(view);
                Io.Manager.SaveAnalog();
                LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, $"IO -> SAVE({view}) Button click");
                MessageManager.ShowNotice(EMessageType.NOTICE, $"The io ({view.ToString().ToLower()}) has been saved successfully.");
            }
        }
    }
}

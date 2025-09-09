using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SwComponent;

namespace SW25.GUI
{
    public partial class VwMain : UserControl, IViewControl
    {
        private enum EViewMain
        {
            NONE,
            MAIN,
            GRIND,
        }

        private readonly ViewManager<EViewMain> _viewManager;

        public VwMain() : base()
        {
            InitializeComponent();

            _viewManager = new ViewManager<EViewMain>(pnl_View);
            _viewManager.Register(EViewMain.MAIN, new VwMain_Grd());
            _viewManager.Register(EViewMain.GRIND, new VwMain_Manual());

            rdb_Grind.Tag = EViewMain.MAIN;
            rdb_Manual.Tag = EViewMain.GRIND;
        }

        public void Open()
        {
            _Level();
            _viewManager.Show(EViewMain.MAIN);
            rdb_Grind.Checked = true;
        }

        public void Close()
        {
            _viewManager.Stop();
        }

        public void Release()
        {
            _viewManager.Dispose();
        }

        public void OnTick()
        {
            _Level();
        }

        public void Get()
        {

        }

        public void Set()
        {

        }

        private void _Level()
        {
            bool isVisible = Data.Level >= Option.Level.Manual;
            if (rdb_Manual.Visible != isVisible)
            {
                rdb_Manual.Visible = isVisible;
                if (!isVisible)
                {
                    // 메뉴얼 화면보는 중에 권한 변경시 탭이동 필요
                    _viewManager.Show(EViewMain.MAIN);
                    rdb_Grind.Checked = true;
                }
            }
        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            _viewManager.Show((EViewMain)rdb.Tag);
        }
    }
}

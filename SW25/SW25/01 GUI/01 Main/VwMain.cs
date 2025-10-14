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
            MANUAL,
            DEVICE,
            REPORT,
            OPTION,
            SYSTEM,
            VISION,

        }

        private readonly ViewManager<EViewMain> _viewManager;
        private Timer _pTmrShutdown;

        public VwMain() : base()
        {
            InitializeComponent();

            _viewManager = new ViewManager<EViewMain>(pnl_View);
            _viewManager.Register(EViewMain.MAIN, new VwMain_Main());
            // _viewManager.Register(EViewMain.MAIN, new VwMain_Grd());
            // _viewManager.Register(EViewMain.GRIND, new VwMain_Manual());
            _viewManager.Register(EViewMain.MANUAL, new VwManual());
            _viewManager.Register(EViewMain.DEVICE, new VwDevice());
            _viewManager.Register(EViewMain.REPORT, new VwReport());
            _viewManager.Register(EViewMain.OPTION, new VwOption());
            _viewManager.Register(EViewMain.SYSTEM, new VwSystem());
            _viewManager.Register(EViewMain.VISION, new VwVision());

            rdb_Main.Tag = EViewMain.MAIN;
            rdb_Manual.Tag = EViewMain.MANUAL;
            rdb_Device.Tag = EViewMain.DEVICE;
            rdb_Report.Tag = EViewMain.REPORT;
            rdb_Option.Tag = EViewMain.OPTION;
            rdb_System.Tag = EViewMain.SYSTEM;
            rdb_Vision.Tag = EViewMain.VISION;


        }


        // 종료를 위한 Shutdown timer 대입
        public void SetShutdownTimer(Timer pTmr)
        {
            _pTmrShutdown = pTmr;
        }

        public void Open()
        {
            _Level();
            _viewManager.Show(EViewMain.MAIN);
            rdb_Main.Checked = true;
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


        // Login한 level별로 표시해준다.
        public void SetUserLevel(ELevel nlevel)
        {

            //bool isVisible = Data.Level >= Option.Level.Setting;
            //if (rdb_Sett.Visible != isVisible)
            //{
            //    rdb_Sett.Visible = isVisible;
            //    if (!isVisible && rdb_Sett.Checked)
            //    {
            //        // 세팅 화면보는 중에 권한 변경시 탭이동 필요
            //        rdb_Main.Checked = true;
            //    }
            //}

            // 종료 가능 Level 인가 ?
            rdb_Exit.Visible = Data.Level >= Option.Level.Exit;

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
                    rdb_Main.Checked = true;
                }
            }
        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            _viewManager.Show((EViewMain)rdb.Tag);
        }

       
        // 프로그램 종료 지령
        private async void rdb_Exit_Click(object sender, EventArgs e)
        {
            bool ret = await MessageManager.ShowDialogAsync("Would you like to exit the program?");
            if (!ret) return;

            _pTmrShutdown?.Start();     // 종료용 Timer가 할당되었다면 실행시킨다.

        }
    }
}

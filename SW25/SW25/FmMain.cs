using SW25.Files;
using SW25.GUI;
using SwComponent;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25
{
    public partial class FmMain : Form
    {
        public static FmMain Instance { get; private set; }

        private Panel pnl_OverlayMessage;
        private Panel pnl_OverlayError;

        #region GUI
        private enum EView
        {
            NONE,
            MAIN,
            SETTING,

            ST_RCP = 11,
            ST_WHL = 12,
            ST_SPC = 13,
            ST_OPT = 20,
            ST_ERR = 21,
            ST_POS = 22,
            ST_TBL = 23,
            ST_TOL = 24,
            ST_IO = 25,
            ST_MST = 40,
        }

        private ViewManager<EView> _viewManager;
        private VwSett _vwSett = new VwSett();

        #endregion

        private Timer _timer = new Timer();

        public FmMain()
        {
            InitializeComponent();

            Instance = this;

            pnl_OverlayMessage = new Panel
            {
                BackColor = Color.Transparent,
                Dock = DockStyle.Fill,
                Visible = false,
                Width = Width,
                Height = Height,
            };
            pnl_OverlayMessage.BringToFront();
            Controls.Add(pnl_OverlayMessage);
            pnl_OverlayError = new Panel
            {
                BackColor = Color.FromArgb(80, 80, 80),
                Dock = DockStyle.Fill,
                Visible = false,
                Width = Width,
                Height = Height,
            };
            pnl_OverlayError.BringToFront();
            Controls.Add(pnl_OverlayError);

            rdb_Main.Tag = EView.MAIN;
            rdb_Sett.Tag = EView.SETTING;

            _Initialize();
        }

        private void _Initialize()
        {
            lbl_Ver.Text = Globals.SWVERSION;                   // 프로그램 버전 표시

            LogManager.Instance.SetDirectory(Paths.LOG);
            LogManager.Instance.Log(ELogType.SYSTEM, ELogLevel.INFO, "■■■■■ SG2000SP PROGRAM START ■■■■■");

            // Tool 폴더에 virtual 폴더 존재지 가상모드로 진행
            if (Directory.Exists(Paths.TOOLS + "virtual"))
            { Data.IsVirtual = true; }

            _InitConfig();
            _InitTools();          
            SeqManager.Initialize();
            LampManager.Initialize();
            SwitchManager.Initialize();
            EtcManager.Initialize();
            _InitGUI();
            _timer.Interval = 100;
            _timer.Tick += _timer_Tick;
            _timer.Start();
        }

        private void _InitConfig()
        {
            // 에러 파일 불러오기
            Error.Load();
            // 라스트 파일 불러오기
            LastConfig.Load();
            Data.Initialize();
            // 옵션 파일 초기화
            Option.Initialize();
            LogManager.Instance.SetDeleteDay(Option.General.LogDeleteDay);
            // 베이스 포지션 초기화
            PosBase.Initialize();
            PosBase.Load();
            // 시스템 포지션 초기화
            PosSystem.Initialize();
            PosSystem.Load();
        }

        private void _InitTools()
        {
            Io.Initialize();
            Io.Manager.Open();
            
            Motion.Initiailize();
            Motion.Manager.Open();

            Spindle.Initialize();
            Spindle.Manager.Open();

            Laser.Initialize();

            Probe.Initialize();

            TowerLamp.Initialize();

            IoUnitManager.Get(EIoUnitID.SPINDLE_COOLANT).Set(true);
        }

        private void _InitGUI()
        {
            PositionManager.Initialize();

            _viewManager = new ViewManager<EView>(pnl_Base);
            _viewManager.Register(EView.MAIN, new VwMain());
            _viewManager.Register(EView.SETTING, _vwSett);
            _viewManager.Register(EView.ST_RCP, new VwSett_Rcp());
            _viewManager.Register(EView.ST_WHL, new VwSett_Whl());
            _viewManager.Register(EView.ST_SPC, new VwSett_Spc());
            _viewManager.Register(EView.ST_OPT, new VwSett_Opt());
            _viewManager.Register(EView.ST_ERR, new VwSett_Err());
            _viewManager.Register(EView.ST_POS, new VwSett_Pos());
            _viewManager.Register(EView.ST_TBL, new VwSett_Tbl());
            _viewManager.Register(EView.ST_TOL, new VwSett_Tol());
            _viewManager.Register(EView.ST_IO, new VwSett_Io());
            _viewManager.Register(EView.ST_MST, new VwSett_Mst());

            _vwSett.DrawView += _DrawSett_Sub;

            rdb_Main.Checked = true;
            rdb_Sett.Checked = false;
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            lbl_State.Text = Data.State.ToString();
            lbl_Date.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            lbl_Level.Text = Data.Level.ToString();
            lbl_Level.BackColor = Globals.COLOR_LEVEL[(int)Data.Level];
            _Level();
        }

        private void _Level()
        {           
            if (Data.Level != ELevel.OPERATOR 
                && Data.AutoLevel != DateTime.MinValue
                && Option.General.AutoLevelMin != 0)
            {
                TimeSpan time = DateTime.Now - Data.AutoLevel;
                if (time.TotalMinutes >= Option.General.AutoLevelMin)
                {
                    Data.Level = ELevel.OPERATOR;
                    _viewManager.Show(EView.MAIN);
                    rdb_Main.Checked = true;
                }
            }

            bool isVisible = Data.Level >= Option.Level.Setting;
            if (rdb_Sett.Visible != isVisible)
            {
                rdb_Sett.Visible = isVisible;
                if (!isVisible && rdb_Sett.Checked)
                {
                    // 세팅 화면보는 중에 권한 변경시 탭이동 필요
                    rdb_Main.Checked = true;
                }
            }

            isVisible = Data.Level >= Option.Level.Exit;
            if (btn_Exit.Visible != isVisible)
            { btn_Exit.Visible = isVisible; }
        }

        private void _DrawSett_Sub(EViewSetting page)
        {
            _viewManager.Show((EView)page);
        }

        public void ShowMessageOverlay(UserControl content)
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(() => ShowMessageOverlay(content)));
                return;
            }

            pnl_OverlayMessage.Controls.Clear();

            content.Location = new Point(
                (pnl_OverlayMessage.Width - content.Width) / 2,
                (pnl_OverlayMessage.Height - content.Height) / 2);

            pnl_OverlayMessage.Controls.Add(content);
            pnl_OverlayMessage.BringToFront();
            pnl_OverlayMessage.Visible = true;

            if (content is ICloseRequestable closable)
            {
                closable.CloseRequested += (s, e) => HideMessageOverlay();
            }

            content.Focus();
        }

        public void ShowErrorOverlay(UserControl errorContent)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => ShowErrorOverlay(errorContent)));
                return;
            }

            // 기존메세지 종료
            HideMessageOverlay();

            pnl_OverlayError.Controls.Clear();
            errorContent.Location = new Point(
                (pnl_OverlayError.Width - errorContent.Width) / 2,
                (pnl_OverlayError.Height - errorContent.Height) / 2);
            pnl_OverlayError.Controls.Add(errorContent);
            pnl_OverlayError.Visible = true;

            if (errorContent is ICloseRequestable closable)
                closable.CloseRequested += (s, e) => HideErrorOverlay();

            pnl_OverlayError.BringToFront();  // 항상 가장 위로
        }

        public void HideMessageOverlay()
        {
            if (this.InvokeRequired)
            {
                this.Invoke(new Action(HideMessageOverlay));
                return;
            }

            pnl_OverlayMessage.Visible = false;
            pnl_OverlayMessage.Controls.Clear();
        }

        public void HideErrorOverlay()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(HideErrorOverlay));
                return;
            }

            pnl_OverlayError.Visible = false;
            pnl_OverlayError.Controls.Clear();
        }

        private void rdb_Menu_CheckedChanged(object sender, EventArgs e)
        {
            if (sender is RadioButton rdb && rdb.Checked)
                _viewManager.Show((EView)rdb.Tag);
        }

        private void rdb_Menu_Click(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            _viewManager.Show((EView)rdb.Tag);
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            MessageManager.ShowLogin();
        }

        private async void btn_Exit_Click(object sender, EventArgs e)
        {
            bool ret = await MessageManager.ShowDialogAsync("Would you like to exit the program?");
            if (!ret) return;

            Action safe(Action a) => () => { try { a(); } catch (Exception ex) { _Log($"Dispose error: {ex.Message}"); } };

            safe(() => SeqManager.Dispose())();
            safe(() => LampManager.Dispose())();
            safe(() => SwitchManager.Dispose())();
            safe(() => EtcManager.Dispose())();

            safe(() => Motion.Manager.Close())();
            safe(() => Io.Manager.Close())();
            safe(() => Spindle.Manager.Close())();
            safe(() => Laser.Manager.GetLaser(0).Close())();

            safe(() => { _timer?.Stop(); _timer?.Dispose(); })();

            safe(() => _viewManager.Dispose())();

            safe(() => LogManager.Instance.Stop())();

            Close();
        }

        private void _Log(string msg)
        {
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, msg);
        }
    }
}

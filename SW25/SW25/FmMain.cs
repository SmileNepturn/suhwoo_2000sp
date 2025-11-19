using SW25.Files;
using SW25.GUI;
using SwComponent;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Windows.Forms;

namespace SW25
{
    public partial class FmMain : Form
    {
        public static FmMain Instance { get; private set; }
        private static VwMain _pMainView = null;                // Main Menu View

        private Panel pnl_OverlayMessage;
        private Panel pnl_OverlayError;
        private int nPreCom = 0;
        private int nPreControl = 0;
        private ESequence nCurrentManualSeq;            // 현재 Manual 실행중인 시퀀스

        private bool _bCloseFlag = false;           // 종료할지 여부
        private ELevel _oldLevel = ELevel.OPERATOR;     // 이전에 login한 level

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
            ST_MITN = 26,
            ST_MST = 40,
        }

        private ViewManager<EView> _view;
        private VwSett _vwSett = new VwSett();

        #endregion

        private Timer _timer = new Timer();

        public FmMain()
        {
            InitializeComponent();

            Instance = this;

            lbl_Ver.Text = Assembly.GetExecutingAssembly().GetName().Version.ToString();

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
            //rdb_Sett.Tag = EView.SETTING;

            _Initialize();
        }

        private void _Initialize()
        {
            LogManager.Instance.SetDirectory(Paths.LOG);
            LogManager.Instance.Log(ELogType.SYSTEM, ELogLevel.INFO, "■■■■■ SG2000SP PROGRAM START ■■■■■");

            // Tool 폴더에 virtual 폴더 존재지 가상모드로 진행
            if (Directory.Exists(Paths.TOOLS + "virtual"))
            { 
                Data.IsVirtual = true; 
            }

            LogManager.Instance.Log(ELogType.SYSTEM, ELogLevel.INFO, $"Ver:{lbl_Ver.Text}, Virtual Mode:{Data.IsVirtual}");

            StripMgr.Initialize(Enum.GetValues(typeof(ESequence)).Length);      // Strip 정보관리자 초기화, 다른 관리자보다 가장먼저 수행시켜주도록 한다.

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

            tmrUpdate.Enabled = true;           // 1초마다 갱신을 시작한다.

            //if (CLicense.isSGEM)
            //CSecsGem.Instance.Start_GEM();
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
            IoUnitManager.Initialize();

            // 시작시 곧바로 Purge 시작 ??
            //IoUnitManager.Get(EIoUnitID.LASER1_PURGE).Set(true);
            //IoUnitManager.Get(EIoUnitID.LASER2_PURGE).Set(true);
            //IoUnitManager.Get(EIoUnitID.LASER3_PURGE).Set(true);


            Motion.Initiailize();
            Motion.Manager.Open();
            Motion.InitAxisID();

            Spindle.Initialize();
            Spindle.Manager.Open();

            Laser.Initialize();

            Probe.Initialize();

            TowerLamp.Initialize();

            Io.Set(EIo.Y_MAIN_ROOM_LAMP, true);
        }

        private void _InitGUI()
        {
            PositionManager.Initialize();

            _view = new ViewManager<EView>(pnl_Base);

            _pMainView = new VwMain();            // Main menu bar
            _view.Register(EView.MAIN, _pMainView);
            _view.Register(EView.SETTING, _vwSett);
            _view.Register(EView.ST_RCP, new VwSett_Rcp());
            _view.Register(EView.ST_WHL, new VwSett_Whl());
            _view.Register(EView.ST_SPC, new VwSett_Spc());
            _view.Register(EView.ST_OPT, new VwSett_Opt());
            _view.Register(EView.ST_ERR, new VwSett_Err());
            _view.Register(EView.ST_POS, new VwSett_Pos());
            _view.Register(EView.ST_TBL, new VwSett_Tbl());
            _view.Register(EView.ST_TOL, new VwSett_Tol());
            _view.Register(EView.ST_IO, new VwSett_Io());
            _view.Register(EView.ST_MITN, new VwSett_Mitn());
            _view.Register(EView.ST_MST, new VwSett_Mst());

            _vwSett.DrawView += _DrawSett_Sub;

            rdb_Main.Checked = true;
            //rdb_Sett.Checked = false;

            _pMainView.SetShutdownTimer(tmrShutdown);            // 종료용 타이머 대입
        }

        private void _timer_Tick(object sender, EventArgs e)
        {
            lbl_State.Text = Data.State.ToString();
            //lbl_Sub.Text = SeqManager.GetManualName(Data.CurSequence[ESequence.STAGE1]);

            if (SeqManager.CurrentManualSeq >= 0)
            {
                nCurrentManualSeq = (ESequence)SeqManager.CurrentManualSeq;
                lbl_Sub.Text = SeqManager.GetManualName( Data.CurSequence[nCurrentManualSeq] );
            }
            else
            {
                lbl_Sub.Text = "";
            }

        }

        private void Gem_Connection()
        {
            if (nPreControl == Globals.nGem_ConnStatus) return; // 전상태와 같은 상태면 갱신 x

            if (Globals.nGem_ConnStatus == 1)
            {
                lbl_Gem_Connection.Text = "Connected";
                lbl_Gem_Connection.BackColor = Color.LimeGreen;
            }
            else
            {
                lbl_Gem_Connection.Text = "Disconnected";
                lbl_Gem_Connection.BackColor = Color.LightCoral;
            }
            nPreControl = Globals.nGem_ControlStatus;
        }

        private void Gem_Control()
        {
            if (nPreCom == Globals.nGem_ControlStatus) return;

            if (Globals.nGem_ControlStatus == 1)
            {
                lbl_Gem_Control.Text = "Remote";
                lbl_Gem_Control.BackColor = Color.LimeGreen;
            }
            else if(Globals.nGem_ControlStatus == 2)
            {
                lbl_Gem_Control.Text = "Local";
                lbl_Gem_Control.BackColor = Color.Yellow;
            }
            else
            {
                lbl_Gem_Control.Text = "Offline";
                lbl_Gem_Control.BackColor = Color.LightCoral;
            }

            nPreCom = Globals.nGem_ControlStatus;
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
                    _view.Show(EView.MAIN);
                    rdb_Main.Checked = true;
                }
            }

            // Login 한 user Level를 지정한다.
            _pMainView.SetUserLevel(Data.Level);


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

            //isVisible = Data.Level >= Option.Level.Exit;

            //if (btn_Exit.Visible != isVisible)
            //{ btn_Exit.Visible = isVisible; }
        }

        private void _DrawSett_Sub(EViewSetting page)
        {
            _view.Show((EView)page);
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
                _view.Show((EView)rdb.Tag);
        }

        private void rdb_Menu_Click(object sender, EventArgs e)
        {
            RadioButton rdb = sender as RadioButton;
            _view.Show((EView)rdb.Tag);
        }

        private void btn_Login_Click(object sender, EventArgs e)
        {
            MessageManager.ShowLogin();
        }

        private async void btn_Exit_Click(object sender, EventArgs e)
        {
            //_bCloseFlag = false;
            //this.Close();

            bool ret = await MessageManager.ShowDialogAsync("Would you like to exit the program?");
            if (!ret) return;


            tmrShutdown.Enabled = true;

            // 종료처리는 tmrShutdown_Tick() 에서 처리한다.

            //return;


            //Action safe(Action a) => () => { try { a(); } catch (Exception ex) { _Log($"Dispose error: {ex.Message}"); } };

            //safe(() => SeqManager.Dispose())();
            //safe(() => LampManager.Dispose())();
            //safe(() => SwitchManager.Dispose())();
            //safe(() => EtcManager.Dispose())();

            //safe(() => Motion.Manager.Close())();
            //safe(() => Io.Manager.Close())();
            //safe(() => Spindle.Manager.Close())();
            //safe(() => Laser.Manager.GetLaser(0).Close())();

            //safe(() => { _timer?.Stop(); _timer?.Dispose(); })();

            //safe(() => _view.Dispose())();

            //safe(() => LogManager.Instance.Stop())();

            //Close();

            ////if (CLicense.isSGEM)
            //{
            //    safe(() => CSecsGem.Instance.IsLoop = false)();           // Loop 중지
            //    safe(() => CSecsGem.Instance.Stop_GEM())();
            //    safe(() => CSecsGem.Instance.StopSender())();
            //}
        }

        private void _Log(string msg)
        {
            LogManager.Instance.Log(ELogType.UI, ELogLevel.INFO, msg);
        }


        // 프로그램이 종료되는 시점에 종료 여부를 물어본다.
        private void FmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            // 정식적인 종료 처리가 아니라면 종료를 취소한다.
            if (_bCloseFlag == false)
            {
                e.Cancel = true;
                return;
            }

        }


        // 프로그램을 종료 시킨다.
        private void tmrShutdown_Tick(object sender, EventArgs e)
        {
            (sender as Timer).Enabled = false;

            Action safe(Action a) => () => { try { a(); } catch (Exception ex) { _Log($"Dispose error: {ex.Message}"); } };

            // SG2000SP는 항상 SECS/GEM을 사용한다.
            //if (CLicense.isSGEM)
            {
                safe(() => CSecsGem.Instance.IsLoop = false)();           // Loop 중지
                safe(() => CSecsGem.Instance.Stop_GEM())();
                safe(() => CSecsGem.Instance.StopSender())();
            }

            safe(() => SeqManager.Dispose())();
            safe(() => LampManager.Dispose())();
            safe(() => SwitchManager.Dispose())();
            safe(() => EtcManager.Dispose())();

            safe(() => Motion.Manager.Close())();
            safe(() => Io.Manager.Close())();
            safe(() => Spindle.Manager.Close())();

            safe(() => Laser.Manager.GetLaser(0).Close())();
            safe(() => Laser.Manager.GetLaser(1).Close())();

            safe(() => { _timer?.Stop(); _timer?.Dispose(); })();

            safe(() => _view.Dispose())();

            safe(() => LogManager.Instance.Stop())();

            _bCloseFlag = true;
            Close();
        }


        // 1초마다 데이터를 갱신한다.
        private void tmrUpdate_Tick(object sender, EventArgs e)
        {
            lbl_Date.Text = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");

            // 각종 주요 설정 상태 표시
            if (lbl_StateDryrun.Visible != Data.IsDryRun)
            {
                lbl_StateDryrun.Visible = Data.IsDryRun;                // 제품없이 물류 진행하는 DryRun mode인가 ?;
            }

            if (lbl_StateVirtualGrind.Visible != Data.IsVirtualGrind)
            {
                lbl_StateVirtualGrind.Visible = Data.IsVirtualGrind;    // 제품없이 Grinding 동작을 수행하는 mode인가 ?
            }

            if (lbl_StateVirtualMachine.Visible != Data.IsVirtual)      // H/W 연결없이 시뮬레이션 동작 모드인가 ?
            {
                lbl_StateVirtualMachine.Visible = Data.IsVirtual;
            }

            if (lbl_StateStandAlone.Visible != Data.IsStandAlone)
            {
                lbl_StateStandAlone.Visible = Data.IsStandAlone;            // 상/하 물류없이 단독으로 제품을 처리하는 모드인가 ?
            }


            // Login한 Level이 변경되었다면
            if (_oldLevel != Data.Level)
            {
                btn_Login.Text = Data.Level.ToString();
                btn_Login.BackColor = Globals.COLOR_LEVEL[(int)Data.Level];

                _Level();

                _oldLevel = Data.Level;
            }

            Gem_Connection();
            Gem_Control();

        }
    }
}

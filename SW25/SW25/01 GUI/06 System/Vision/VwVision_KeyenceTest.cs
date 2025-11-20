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
using SwTools.Vision.Keyence;
using System.IO.Ports;

namespace SW25.GUI
{
    public partial class VwVision_KeyenceTest : UserControl, IViewControl
    {
        private KeyenceVisionManager _keyenceManager;
        private Timer _timerStatus;
        private bool _isConnected = false;
        private bool _isOperationInProgress = false;
        private List<CommandInfo> _commandList;

        // Light control related fields (TCP/IP based)
        private TcpLightingController _lightingController;
        private TcpLightingSetting _lightingSetting;
        private bool _isLightConnected = false;
        private bool _isLightOperationInProgress = false;

        public VwVision_KeyenceTest()
        {
            InitializeComponent();
            InitializeCommandList();
            InitializeKeyenceManager();
            InitializeTimer();
            InitializeLightingSystem();
        }

        private void InitializeCommandList()
        {
            _commandList = new List<CommandInfo>
            {
                // ===== Mode Control (모드 제어) =====
                new CommandInfo("R0", "Switch to Run Mode", "Switch to run mode.\nResponse: R0"),
                new CommandInfo("S0", "Switch to Setup Mode", "Switch to setup mode.\nResponse: S0"),
                new CommandInfo("RM", "Read Run/Setup Mode", "Read run/setup mode.\nResponse: RM,0 (Setup) or RM,1 (Run)"),
                new CommandInfo("RS", "Reset", "Reset system.\nResponse: RS"),
                new CommandInfo("RB", "Restart", "Restart system.\nResponse: RB"),
                new CommandInfo("SS", "Setting Save", "Save current settings.\nResponse: SS"),

                // ===== Trigger Control (트리거 제어) =====
                new CommandInfo("T1", "Trigger 1", "Issue Trigger 1.\nResponse: T1", ""),
                new CommandInfo("T2", "Trigger 2", "Issue Trigger 2.\nResponse: T2", ""),
                new CommandInfo("T3", "Trigger 3", "Issue Trigger 3.\nResponse: T3", ""),
                new CommandInfo("T4", "Trigger 4", "Issue Trigger 4.\nResponse: T4", ""),
                new CommandInfo("TA", "Issue All Triggers", "Issue all triggers T1-T4.\nResponse: TA", ""),
                new CommandInfo("TE", "Enable/Disable Trigger Input", "Enable(1)/Disable(0) trigger input.\nParameter: 0 or 1\nExample: TE,1", "1"),
                new CommandInfo("TQ", "Read Trigger Acceptance", "Read trigger acceptance status.\nResponse: TQ,0 (Disabled) or TQ,1 (Enabled)"),

                // ===== Program Control (프로그램 제어) =====
                new CommandInfo("PW", "Switch Program No.", "Switch program No.\nParameter: SD,ProgramNo\nExample: PW,1,5", "1,5"),
                new CommandInfo("PR", "Program No. Readout", "Read current program No.\nResponse: PR,SD,ProgramNo"),
                new CommandInfo("PN", "Change Program Name", "Change program name.\nParameter: SD,ProgramNo,Name\nExample: PN,1,10,\"NewName\"", "1,10,\"Test\""),
                new CommandInfo("PC", "Copy Program", "Copy program.\nParameter: SrcSD,SrcNo,DstSD,DstNo\nExample: PC,1,5,1,10", "1,5,1,10"),
                new CommandInfo("PD", "Delete Program", "Delete program.\nParameter: SD,ProgramNo\nExample: PD,1,10", "1,10"),
                new CommandInfo("PM", "Move Program", "Move program.\nParameter: SrcSD,SrcNo,DstSD,DstNo\nExample: PM,1,5,1,10", "1,5,1,10"),

                // ===== Recipe Control (레시피 제어) =====
                new CommandInfo("RPR", "Read Recipe No.", "Read current recipe No.\nResponse: RPR,RecipeNo"),
                new CommandInfo("RPW", "Change Recipe No.", "Change recipe No.\nParameter: RecipeNo,SaveFlag\nExample: RPW,5,1", "5,1"),
                new CommandInfo("RPT", "Change Recipe by Name", "Change recipe by name.\nParameter: \"RecipeName\"\nExample: RPT,\"Recipe1\"", "\"Recipe1\""),
                new CommandInfo("RPC", "Copy Recipe", "Copy recipe.\nParameter: SrcNo,DstNo\nExample: RPC,5,10", "5,10"),
                new CommandInfo("RPD", "Delete Recipe", "Delete recipe.\nParameter: RecipeNo\nExample: RPD,10", "10"),
                new CommandInfo("RPM", "Move Recipe", "Move recipe.\nParameter: SrcNo,DstNo\nExample: RPM,5,10", "5,10"),
                new CommandInfo("RPN", "Change Recipe Name", "Change recipe name.\nParameter: RecipeNo,\"Name\"\nExample: RPN,5,\"NewRecipe\"", "5,\"NewRecipe\""),

                // ===== Data I/O - Variable Operations (데이터 입출력 - 변수 작업) =====
                new CommandInfo("MW", "Write to Variable", "Write to variable.\nParameter: VarName,Value\nExample: MW,$Var1,100", "$Var1,100"),
                new CommandInfo("MR", "Read from Variable", "Read from variable.\nParameter: VarName\nExample: MR,$Var1", "$Var1"),
                new CommandInfo("MS", "Simultaneous Write", "Simultaneous write.\nParameter: Var1,Val1,Var2,Val2\nExample: MS,$Var1,10,$Var2,20", "$Var1,10,$Var2,20"),
                new CommandInfo("MWX", "Write to Array Variable", "Write to array variable.\nParameter: ArrayVar[index],Count\nExample: MWX,$Arr[0],5", "$Arr[0],5"),
                new CommandInfo("MRX", "Read from Array Variable", "Read from array variable.\nParameter: ArrayVar[index],Count\nExample: MRX,$Arr[0],5", "$Arr[0],5"),
                new CommandInfo("MSX", "Simultaneous Write to Array", "Simultaneous write to array.\nParameter: ArrayVar[index],Count\nExample: MSX,$Arr[0],3", "$Arr[0],3"),
                new CommandInfo("IW", "Integer Write", "Integer write to variable.\nParameter: VarName,Value\nExample: IW,$IntVar,42", "$IntVar,42"),
                new CommandInfo("IR", "Integer Read", "Integer read from variable.\nParameter: VarName\nExample: IR,$IntVar", "$IntVar"),
                new CommandInfo("IS", "Simultaneous Integer Write", "Simultaneous integer write.\nParameter: Var1,Val1,Var2,Val2\nExample: IS,$Int1,10,$Int2,20", "$Int1,10,$Int2,20"),
                new CommandInfo("IWX", "Integer Write to Array", "Integer write to array.\nParameter: ArrayVar[index],Count\nExample: IWX,$IntArr[0],5", "$IntArr[0],5"),
                new CommandInfo("IRX", "Integer Read from Array", "Integer read from array.\nParameter: ArrayVar[index],Count\nExample: IRX,$IntArr[0],5", "$IntArr[0],5"),
                new CommandInfo("ISX", "Simultaneous Integer Write to Array", "Simultaneous integer write to array.\nParameter: ArrayVar[index],Count\nExample: ISX,$IntArr[0],3", "$IntArr[0],3"),
                new CommandInfo("RP", "Read from Terminal Variable", "Read terminal variable.\nParameter: TerminalVar\nExample: RP,%OutDataA", "%OutDataA"),
                new CommandInfo("WP", "Write to Terminal Variable", "Write to terminal variable.\nParameter: TerminalVar,Value\nExample: WP,%OutDataA,100", "%OutDataA,100"),
                new CommandInfo("WO", "Write Terminal Offset", "Write terminal offset.\nParameter: Scale,Offset\nExample: WO,1000,500", "1000,500"),

                // ===== Image / Registered Image Control (이미지 제어) =====
                new CommandInfo("BS", "Register Image", "Register image.\nParameter: ImageVar,ImageNo\nExample: BS,&Cam1,5", "&Cam1,5"),
                new CommandInfo("NW", "Write Registered Image No.", "Write registered image No.\nParameter: UnitID,ImageNo\nExample: NW,10,5", "10,5"),
                new CommandInfo("NR", "Read Registered Image No.", "Read registered image No.\nParameter: UnitID\nExample: NR,10", "10"),
                new CommandInfo("NU", "Update Referenced Image No.", "Update referenced image No.\nParameter: UnitID or AL\nExample: NU,10", "10"),
                new CommandInfo("BC", "Capture Image", "Capture image.\nParameter: CameraNo\nExample: BC,1", "1"),
                new CommandInfo("RU", "Update Image Reference", "Update image reference.\nParameter: UnitID or AL\nExample: RU,10", "10"),
                new CommandInfo("RI", "Read Image Type", "Read image type.\nParameter: ScreenNo or FC\nExample: RI,0", "0"),
                new CommandInfo("WI", "Change Image Type", "Change image type.\nParameter: ScreenNo,Type\nExample: WI,0,2", "0,2"),

                // ===== Error / Status Management (에러/상태 관리) =====
                new CommandInfo("CE", "Clear Error", "Clear error.\nParameter: ErrorType(0 or 1)\nExample: CE,0", "0"),
                new CommandInfo("RE", "Return to Beginning", "Return to beginning of flowchart.\nResponse: RE"),
                new CommandInfo("RR", "Update Position Reference", "Update position reference.\nParameter: UnitID or AL\nExample: RR,10", "10"),
                new CommandInfo("WG", "Waiting Status Release", "Release waiting status.\nParameter: StatusBits\nExample: WG,16", "16"),

                // ===== Auto Calibration (자동 캘리브레이션) =====
                new CommandInfo("ACE", "Execute Auto Calibration", "Execute auto calibration.\nResponse: ACE"),
                new CommandInfo("ACC", "Cancel Auto Calibration", "Cancel auto calibration.\nResponse: ACC"),
                new CommandInfo("ACR", "Check Auto Calibration Result", "Check auto calibration result.\nResponse: ACR,Type,Result"),
                new CommandInfo("ACS", "End Auto Calibration", "End auto calibration.\nResponse: ACS"),
                new CommandInfo("CSR", "Check Calibration Status", "Check calibration status.\nResponse: CSR,Status"),

                // ===== Shading Correction (음영 보정) =====
                new CommandInfo("SD", "Shading Correction Execute", "Execute shading correction.\nParameter: CameraNo\nExample: SD,1", "1"),
                new CommandInfo("SI", "Shading Correction Read", "Read shading correction.\nParameter: CamNo,SD,FileName\nExample: SI,1,1,\"shade.csv\"", "1,1,\"shade.csv\""),
                new CommandInfo("SE", "Shading Correction Write", "Write shading correction.\nParameter: CameraNo\nExample: SE,1", "1"),
                new CommandInfo("SR", "Shading Correction Reset", "Reset shading correction.\nParameter: CameraNo\nExample: SR,1", "1"),

                // ===== Display Control (화면 제어) =====
                new CommandInfo("FW", "Change Focus Screen", "Change focus screen.\nParameter: ScreenNo or PV/NX\nExample: FW,1", "1"),
                new CommandInfo("FR", "Read Focus Screen No.", "Read focus screen No.\nResponse: FR,ScreenNo"),
                new CommandInfo("GR", "Read Page No.", "Read page No.\nResponse: GR,PageNo"),
                new CommandInfo("GW", "Switch Page No.", "Switch page No.\nParameter: PageNo or PV/NX\nExample: GW,100", "100"),
                new CommandInfo("SC", "Scroll", "Scroll display.\nParameter: ScreenNo,DX,DY\nExample: SC,0,10,10", "0,10,10"),
                new CommandInfo("FT", "Fit", "Fit screen.\nParameter: ScreenNo or FC\nExample: FT,0", "0"),
                new CommandInfo("ZM", "Zoom", "Zoom display.\nParameter: ScreenNo,Method,Ratio,X,Y\nExample: ZM,0,0,200", "0,0,200"),
                new CommandInfo("PMR", "Profile Measurement Read", "Read profile measurement item.\nParameter: ScreenNo or FC\nExample: PMR,0", "0"),
                new CommandInfo("PMW", "Profile Measurement Write", "Write profile measurement item.\nParameter: ScreenNo,ItemNo\nExample: PMW,0,5", "0,5"),
                new CommandInfo("PRR", "Profile Result Read", "Read profile result display.\nParameter: ScreenNo or FC\nExample: PRR,0", "0"),
                new CommandInfo("PRW", "Profile Result Write", "Write profile result display.\nParameter: ScreenNo,Condition,ProfileNo\nExample: PRW,0,1,1", "0,1,1"),
                new CommandInfo("PV", "Display Profile", "Display profile.\nParameter: ScreenNo,ProfileNo\nExample: PV,0,1", "0,1"),
                new CommandInfo("FV", "Show Flowchart in Run Mode", "Show flowchart in run mode.\nParameter: 0 or 1\nExample: FV,1", "1"),
                new CommandInfo("FI", "Read Show/Hide Flowchart", "Read flowchart show/hide status.\nResponse: FI,Status"),
                new CommandInfo("UR", "Read Display Unit ID", "Read display unit ID.\nParameter: ScreenNo or FC\nExample: UR,0", "0"),
                new CommandInfo("UW", "Change Display Unit ID", "Change display unit ID.\nParameter: ScreenNo,UnitID\nExample: UW,0,10", "0,10"),
                new CommandInfo("VR", "Read Display Template ID", "Read display template ID.\nResponse: VR,TemplateID"),
                new CommandInfo("VW", "Change Display Template ID", "Change display template ID.\nParameter: TemplateID or PV/NX\nExample: VW,5", "5"),

                // ===== Output Control (출력 제어) =====
                new CommandInfo("OE", "Enable/Disable Output", "Enable/disable output.\nParameter: 0 or 1\nExample: OE,1", "1"),
                new CommandInfo("OR", "Read Fixed Name", "Read fixed name in file naming rule.\nResponse: OR,Name"),
                new CommandInfo("OW", "Change Fixed Name", "Change fixed name.\nParameter: \"FixedName\"\nExample: OW,\"Output\"", "\"Output\""),
                new CommandInfo("OPR", "Read Destination Folder", "Read destination folder name.\nResponse: OPR,FolderName"),
                new CommandInfo("OPW", "Rewrite Destination Folder", "Rewrite destination folder.\nParameter: \"FolderPath\"\nExample: OPW,\"D:\\\\Output\"", "\"D:\\\\Output\""),
                new CommandInfo("LE", "Start/Stop Modification Log", "Start/stop modification logging.\nParameter: 0 or 1\nExample: LE,1", "1"),
                new CommandInfo("LQ", "Read Modification Log Status", "Read modification logging status.\nResponse: LQ,Status"),

                // ===== Character Library (문자 라이브러리) =====
                new CommandInfo("CA", "Register Character", "Register character to library.\nParameter: UnitID,Line,CharPos,RegChar\nExample: CA,10,1,5,30", "10,1,5,30"),
                new CommandInfo("CD", "Delete Character", "Delete character from library.\nParameter: UnitID,RegChar\nExample: CD,10,30", "10,30"),
                new CommandInfo("CR", "Read REG", "Read REG.\nParameter: UnitID,LineNo\nExample: CR,10,1", "10,1"),
                new CommandInfo("CW", "Write REG", "Write REG.\nParameter: UnitID,LineNo,\"String\"\nExample: CW,10,1,\"TEST\"", "10,1,\"TEST\""),
                new CommandInfo("AT", "Automatic Tuning", "Automatic tuning.\nParameter: UnitID,ImageType\nExample: AT,10,0", "10,0"),

                // ===== Menu Control (메뉴 제어) =====
                new CommandInfo("DO", "Open Menu", "Open menu.\nParameter: MenuID\nExample: DO,10000001", "10000001"),
                new CommandInfo("DC", "Close Menu", "Close menu.\nParameter: MenuID or AL\nExample: DC,10000001", "10000001"),
                new CommandInfo("DR", "Read Menu ID", "Read menu ID.\nResponse: DR,MenuID"),
                new CommandInfo("BU", "Open Edit Unit Menu", "Open edit unit menu.\nParameter: UnitID\nExample: BU,10", "10"),

                // ===== Statistics (통계) =====
                new CommandInfo("TC", "Clear Statistics Data", "Clear statistics data.\nResponse: TC"),
                new CommandInfo("TS", "Save Statistical Data", "Save statistical data.\nResponse: TS"),
                new CommandInfo("HR", "Read Archive Status", "Read archive status.\nResponse: HR,Status"),
                new CommandInfo("HC", "Clear Archived Data", "Clear archived data.\nResponse: HC"),
                new CommandInfo("HE", "Start/Stop Archive", "Start/stop archive.\nParameter: 0 or 1\nExample: HE,1", "1"),
                new CommandInfo("HS", "Save Archived Data", "Save archived data.\nResponse: HS"),

                // ===== Target Classification (타겟 분류) =====
                new CommandInfo("CER", "Read Classification Enabled", "Read target classification enabled.\nParameter: ClassID\nExample: CER,1", "1"),
                new CommandInfo("CEW", "Write Classification Enable", "Write target classification enable.\nParameter: ClassID,Enable\nExample: CEW,1,1", "1,1"),
                new CommandInfo("CLR", "Read Classification Tolerance", "Read classification tolerance.\nParameter: ClassID\nExample: CLR,1", "1"),
                new CommandInfo("CLW", "Write Classification Tolerance", "Write classification tolerance.\nParameter: ClassID,Tolerance\nExample: CLW,1,5.0", "1,5.0"),
                new CommandInfo("CL", "Change Number of Lines", "Change number of lines.\nParameter: LineCount\nExample: CL,10", "10"),

                // ===== Z-direction Measurement (Z방향 측정) =====
                new CommandInfo("CZR", "Read Z Range Center", "Read Z-direction measurement range center.\nParameter: UnitID\nExample: CZR,10", "10"),
                new CommandInfo("CZW", "Change Z Range Center", "Change Z-direction range center.\nParameter: UnitID,ZValue\nExample: CZW,10,100.5", "10,100.5"),

                // ===== Retest Images (재검사 이미지) =====
                new CommandInfo("BTE", "Execute Retest Images", "Execute retest images.\nResponse: BTE"),
                new CommandInfo("BTC", "Cancel Retest Images", "Cancel retest images.\nResponse: BTC"),
                new CommandInfo("BTR", "Check Retest Result", "Check retest images result.\nResponse: BTR,Result"),

                // ===== Background Settings (백그라운드 설정) =====
                new CommandInfo("BPL", "Load Setting in Background", "Load setting in background.\nParameter: SD,ProgramNo\nExample: BPL,1,5", "1,5"),
                new CommandInfo("BPW", "Change Setting in Background", "Change setting in background.\nParameter: SD,ProgramNo\nExample: BPW,1,5", "1,5"),

                // ===== Sectional Inspection (섹션 검사) =====
                new CommandInfo("ASI", "Interrupt Sectional Inspection", "Interrupt sectional inspection.\nResponse: ASI"),

                // ===== Measured Value Correction (측정값 보정) =====
                new CommandInfo("MCC", "Change Measured Value Before Correction", "Change measured value before correction.\nParameter: UnitID,Value\nExample: MCC,10,100.5", "10,100.5"),
                new CommandInfo("MCR", "Measured Value Correction Read", "Measured value correction read.\nParameter: UnitID\nExample: MCR,10", "10"),
                new CommandInfo("MCW", "Measured Value Correction Write", "Measured value correction write.\nParameter: UnitID,Correction\nExample: MCW,10,5.0", "10,5.0"),

                // ===== External Strings (외부 문자열) =====
                new CommandInfo("STR", "Read External String", "Read externally specified string.\nParameter: StringID\nExample: STR,1", "1"),
                new CommandInfo("STW", "Change External String", "Change externally specified string.\nParameter: StringID,\"String\"\nExample: STW,1,\"Text\"", "1,\"Text\""),

                // ===== User Account Management (사용자 계정 관리) =====
                new CommandInfo("UC", "Change User Login", "Change user login.\nParameter: UserID,\"Password\"\nExample: UC,1,\"1234\"", "1,\"1234\""),
                new CommandInfo("UA", "Add User Account", "Add user account.\nParameter: UserID,\"Name\",\"Password\",Authority\nExample: UA,5,\"User5\",\"1234\",1", "5,\"User5\",\"1234\",1"),
                new CommandInfo("UD", "Delete User Account", "Delete user account.\nParameter: UserID,\"Password\"\nExample: UD,5,\"1234\"", "5,\"1234\""),
                new CommandInfo("WH", "Read User Account", "Read user account.\nResponse: WH,UserID,Name,Authority"),
                new CommandInfo("PS", "Change Password", "Change password.\nParameter: UserID,\"OldPW\",\"NewPW\"\nExample: PS,1,\"1234\",\"5678\"", "1,\"1234\",\"5678\""),

                // ===== Date/Time and Version (날짜/시간 및 버전) =====
                new CommandInfo("TR", "Read Date/Time", "Read date/time.\nResponse: TR,YYYY,MM,DD,HH,MM,SS"),
                new CommandInfo("TW", "Write Date/Time", "Write date/time.\nParameter: YYYY,MM,DD,HH,MM,SS\nExample: TW,2025,11,19,14,30,0", "2025,11,19,14,30,0"),
                new CommandInfo("TZR", "Read Time Zone", "Read time zone.\nResponse: TZR,TimeZone"),
                new CommandInfo("TZW", "Write Time Zone", "Write time zone.\nParameter: TimeZone\nExample: TZW,9", "9"),
                new CommandInfo("VI", "Version Information", "Version information readout.\nResponse: VI,Version"),
                new CommandInfo("TM", "Timer", "Timer.\nParameter: TimerValue\nExample: TM,1000", "1000"),

                // ===== Unit Test (유닛 테스트) =====
                new CommandInfo("UT", "Test Unit", "Test unit.\nParameter: UnitID\nExample: UT,10", "10"),
                new CommandInfo("UE", "Reset Unit After Test", "Reset unit after test.\nResponse: UE"),
                new CommandInfo("UQ", "Search Unit No.", "Search unit No.\nParameter: SearchCriteria\nExample: UQ,Vision", "Vision"),
                new CommandInfo("TG", "Teaching", "Teaching.\nParameter: UnitID\nExample: TG,10", "10"),

                // ===== CSV Import/Export (CSV 가져오기/내보내기) =====
                new CommandInfo("ECU", "Export Unit Settings CSV", "Export unit settings CSV.\nResponse: ECU"),
                new CommandInfo("ECV", "Export Variable CSV", "Export variable initial values CSV.\nResponse: ECV"),
                new CommandInfo("ICU", "Import Unit Settings CSV", "Import unit settings CSV.\nParameter: \"FileName\"\nExample: ICU,\"settings.csv\"", "\"settings.csv\""),
                new CommandInfo("ICV", "Import Variable CSV", "Import variable initial values CSV.\nParameter: \"FileName\"\nExample: ICV,\"variables.csv\"", "\"variables.csv\""),

                // ===== VisionDatabase Commands (비전 데이터베이스 명령) =====
                new CommandInfo("DDF", "Delete Output Image", "Delete output image for VisionDatabase.\nResponse: DDF"),
                new CommandInfo("DSR", "Read External Input String", "Read external input string for VisionDatabase.\nResponse: DSR,String"),
                new CommandInfo("DSW", "Change External Input String", "Change external input string for VisionDatabase.\nParameter: \"String\"\nExample: DSW,\"Data\"", "\"Data\""),

                // ===== Other Commands (기타 명령) =====
                new CommandInfo("EC", "Echo", "Echo test.\nParameter: Message\nExample: EC,TestMsg", "TestMsg"),
                new CommandInfo("CC", "Custom Instruction", "Custom instruction execution.\nParameter: InstructionNo\nExample: CC,1", "1"),
                new CommandInfo("LK", "Enable/Disable Device Input", "Enable/disable device input.\nParameter: Enable,Device,\"Password\"\nExample: LK,1,2,\"1234\"", "1,2,\"1234\""),
                new CommandInfo("CPW", "Update Capture Position", "Update capture position.\nParameter: UnitID,X,Y\nExample: CPW,10,100,200", "10,100,200"),
                new CommandInfo("KY", "Console Virtual Input", "Console virtual input.\nParameter: KeyCode\nExample: KY,13", "13"),
            };

            foreach (var cmd in _commandList)
            {
                _cmbCommands.Items.Add($"{cmd.Command} - {cmd.Name}");
            }
        }

        private void InitializeKeyenceManager()
        {
            // Initial manager will be created on connect
        }

        private void InitializeTimer()
        {
            _timerStatus = new Timer();
            _timerStatus.Interval = 1000; // Check status every 1 second
            _timerStatus.Tick += TimerStatus_Tick;
        }

        private async void Btn_Connect_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;

            try
            {
                _isOperationInProgress = true;
                _progressBar.Visible = true;
                _btnConnect.Enabled = false;
                _btnDisconnect.Enabled = false;

                string ipAddress = _txtIpAddress.Text.Trim();
                int port = int.Parse(_txtPort.Text.Trim());

                var settings = new KeyenceConnectionSettings
                {
                    IpAddress = ipAddress,
                    Port = port,
                    Timeout = 50000,
                    RetryCount = 3,
                    RetryDelay = 1000
                };

                _keyenceManager = new KeyenceVisionManager(settings);

                AddLog($"Try Connect: {ipAddress}:{port}");
                bool connected = await _keyenceManager.ConnectWithRetryAsync();

                if (connected)
                {
                    _isConnected = true;
                    _lblConnectionStatus.Text = "Connection Status: Connected";
                    _lblConnectionStatus.ForeColor = Color.Green;
                    _btnConnect.Enabled = false;
                    _btnDisconnect.Enabled = true;
                    _timerStatus.Start();

                    AddLog("Connection successful!");

                    // 백그라운드 리스너 시작
                    try
                    {
                        await _keyenceManager.Client.StartListeningAsync();
                        AddLog("Background listener started - now monitoring for incoming data");

                        // 데이터 수신 이벤트 구독
                        _keyenceManager.Client.DataReceived += KeyenceClient_DataReceived;
                    }
                    catch (Exception ex)
                    {
                        AddLog($"Failed to start listener: {ex.Message}");
                    }

                    // Check initial status after connection
                    await GetInitialStatus();
                }
                else
                {
                    _lblConnectionStatus.Text = $"Connection Status: Connection Failed - {_keyenceManager.StatusMessage}";
                    _lblConnectionStatus.ForeColor = Color.Red;
                    _btnConnect.Enabled = true;
                    AddLog($"Connection Failed : {_keyenceManager.StatusMessage}");
                }
            }
            catch (Exception ex)
            {
                _lblConnectionStatus.Text = $"Connection Status: Error - {ex.Message}";
                _lblConnectionStatus.ForeColor = Color.Red;
                _btnConnect.Enabled = true;
                AddLog($"Connection Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _progressBar.Visible = false;
            }
        }

        /// <summary>
        /// 키엔스로부터 데이터 수신 이벤트 핸들러
        /// 커맨드 응답과 검사 결과를 자동으로 구분하여 처리
        /// </summary>
        private void KeyenceClient_DataReceived(object sender, KeyenceDataReceivedEventArgs e)
        {
            AddLog($"[Data Received] {e.ReceivedTime:HH:mm:ss.fff} | Raw: {e.RawData}");

            // UI 업데이트: 마지막 응답 표시
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    _lblLastResponse.Text = $"Last Response: {e.RawData}";
                }));
            }
            else
            {
                _lblLastResponse.Text = $"Last Response: {e.RawData}";
            }

            // 데이터 처리: 커맨드 응답 vs 검사 결과 구분
            if (e.ParsedData != null && e.ParsedData.Length > 0)
            {
                string commandPrefix = e.ParsedData[0];

                // 1. Keyence 커맨드 응답 판별
                if (IsKeyenceCommand(commandPrefix))
                {
                    HandleCommandResponse(commandPrefix, e.ParsedData);
                }
                // 2. 그 외는 검사 결과 데이터로 처리
                else
                {
                    HandleInspectionResult(e.ParsedData);
                }
            }
        }

        /// <summary>
        /// Keyence 커맨드인지 판별 (KeyenceCommands.cs의 상수들과 비교)
        /// </summary>
        private bool IsKeyenceCommand(string prefix)
        {
            // 모드 제어 명령어
            if (prefix == "R0" || prefix == "S0" || prefix == "RM" || prefix == "RS" || prefix == "RB" || prefix == "SS")
                return true;

            // 트리거 제어 명령어
            if (prefix == "T1" || prefix == "T2" || prefix == "T3" || prefix == "T4" || prefix == "TA" || prefix == "TE" || prefix == "TQ")
                return true;

            // 프로그램 제어 명령어
            if (prefix == "PW" || prefix == "PR" || prefix == "PN" || prefix == "PC" || prefix == "PD" || prefix == "PM")
                return true;

            // 레시피 제어 명령어
            if (prefix == "RPR" || prefix == "RPW" || prefix == "RPT" || prefix == "RPC" || prefix == "RPD" || prefix == "RPM" || prefix == "RPN")
                return true;

            // 데이터 입출력 - 변수 작업 명령어
            if (prefix == "MW" || prefix == "MR" || prefix == "MS" || prefix == "MWX" || prefix == "MRX" || prefix == "MSX" ||
                prefix == "IW" || prefix == "IR" || prefix == "IS" || prefix == "IWX" || prefix == "IRX" || prefix == "ISX" ||
                prefix == "RP" || prefix == "WP" || prefix == "WO")
                return true;

            // 이미지/등록된 이미지 제어 명령어
            if (prefix == "BS" || prefix == "NW" || prefix == "NR" || prefix == "NU" || prefix == "BC" || prefix == "RU" || prefix == "RI" || prefix == "WI")
                return true;

            // 에러/상태 관리 명령어
            if (prefix == "CE" || prefix == "RE" || prefix == "RR" || prefix == "WG")
                return true;

            // 자동 캘리브레이션 명령어
            if (prefix == "ACE" || prefix == "ACC" || prefix == "ACR" || prefix == "ACS" || prefix == "CSR")
                return true;

            // 음영 보정 명령어
            if (prefix == "SD" || prefix == "SI" || prefix == "SE" || prefix == "SR")
                return true;

            // 화면 제어 명령어
            if (prefix == "FW" || prefix == "FR" || prefix == "GR" || prefix == "GW" || prefix == "SC" || prefix == "FT" || prefix == "ZM" ||
                prefix == "PMR" || prefix == "PMW" || prefix == "PRR" || prefix == "PRW" || prefix == "PV" || prefix == "FV" || prefix == "FI" ||
                prefix == "UR" || prefix == "UW" || prefix == "VR" || prefix == "VW")
                return true;

            // 출력 제어 명령어
            if (prefix == "OE" || prefix == "OR" || prefix == "OW" || prefix == "OPR" || prefix == "OPW" || prefix == "LE" || prefix == "LQ")
                return true;

            // 문자 라이브러리 명령어
            if (prefix == "CA" || prefix == "CD" || prefix == "CR" || prefix == "CW" || prefix == "AT")
                return true;

            // 메뉴 제어 명령어
            if (prefix == "DO" || prefix == "DC" || prefix == "DR" || prefix == "BU")
                return true;

            // 통계 명령어
            if (prefix == "TC" || prefix == "TS" || prefix == "HR" || prefix == "HC" || prefix == "HE" || prefix == "HS")
                return true;

            // 타겟 분류 명령어
            if (prefix == "CER" || prefix == "CEW" || prefix == "CLR" || prefix == "CLW" || prefix == "CL")
                return true;

            // Z 방향 측정 명령어
            if (prefix == "CZR" || prefix == "CZW")
                return true;

            // 재검사 이미지 명령어
            if (prefix == "BTE" || prefix == "BTC" || prefix == "BTR")
                return true;

            // 백그라운드 설정 명령어
            if (prefix == "BPL" || prefix == "BPW")
                return true;

            // 섹션 검사 명령어
            if (prefix == "ASI")
                return true;

            // 측정값 보정 명령어
            if (prefix == "MCC" || prefix == "MCR" || prefix == "MCW")
                return true;

            // 외부 문자열 명령어
            if (prefix == "STR" || prefix == "STW")
                return true;

            // 사용자 계정 관리 명령어
            if (prefix == "UC" || prefix == "UA" || prefix == "UD" || prefix == "WH" || prefix == "PS")
                return true;

            // 날짜/시간 및 버전 명령어
            if (prefix == "TR" || prefix == "TW" || prefix == "TZR" || prefix == "TZW" || prefix == "VI" || prefix == "TM")
                return true;

            // 유닛 테스트 명령어
            if (prefix == "UT" || prefix == "UE" || prefix == "UQ" || prefix == "TG")
                return true;

            // CSV 가져오기/내보내기 명령어
            if (prefix == "ECU" || prefix == "ECV" || prefix == "ICU" || prefix == "ICV")
                return true;

            // 비전 데이터베이스 명령어
            if (prefix == "DDF" || prefix == "DSR" || prefix == "DSW")
                return true;

            // 기타 명령어
            if (prefix == "EC" || prefix == "CC" || prefix == "LK" || prefix == "CPW" || prefix == "KY")
                return true;

            // 에러 응답 처리
            if (prefix == "ER")
                return true;

            return false;
        }

        /// <summary>
        /// Keyence 커맨드 응답 처리
        /// 커맨드 종류별로 응답을 분류하여 처리
        /// </summary>
        private void HandleCommandResponse(string command, string[] data)
        {
            AddLog($"[Command Response] {command}");

            switch (command)
            {
                // ===== Mode Control (모드 제어) =====
                case "R0":
                    AddLog("✓ Switched to Run Mode");
                    break;
                case "S0":
                    AddLog("✓ Switched to Setup Mode");
                    break;
                case "RM":
                    HandleStatusResponse(data);
                    break;
                case "RS":
                    AddLog("✓ System Reset");
                    break;
                case "RB":
                    AddLog("✓ System Restart");
                    break;
                case "SS":
                    AddLog("✓ Settings Saved");
                    break;

                // ===== Trigger Control (트리거 제어) =====
                case "T1":
                    AddLog("✓ Trigger 1 Executed");
                    break;
                case "T2":
                    AddLog("✓ Trigger 2 Executed");
                    break;
                case "T3":
                    AddLog("✓ Trigger 3 Executed");
                    break;
                case "T4":
                    AddLog("✓ Trigger 4 Executed");
                    break;
                case "TA":
                    AddLog("✓ All Triggers (T1-T4) Executed");
                    break;
                case "TE":
                    HandleTriggerEnableDisableResponse(data);
                    break;
                case "TQ":
                    HandleTriggerAcceptanceResponse(data);
                    break;

                // ===== Program Control (프로그램 제어) =====
                case "PW":
                    AddLog("✓ Program Switched");
                    break;
                case "PR":
                    HandleProgramReadResponse(data);
                    break;
                case "PN":
                    AddLog("✓ Program Name Changed");
                    break;
                case "PC":
                    AddLog("✓ Program Copied");
                    break;
                case "PD":
                    AddLog("✓ Program Deleted");
                    break;
                case "PM":
                    AddLog("✓ Program Moved");
                    break;

                // ===== Recipe Control (레시피 제어) =====
                case "RPR":
                    HandleRecipeReadResponse(data);
                    break;
                case "RPW":
                    AddLog("✓ Recipe Changed");
                    break;
                case "RPT":
                    AddLog("✓ Recipe Changed by Name");
                    break;
                case "RPC":
                    AddLog("✓ Recipe Copied");
                    break;
                case "RPD":
                    AddLog("✓ Recipe Deleted");
                    break;
                case "RPM":
                    AddLog("✓ Recipe Moved");
                    break;
                case "RPN":
                    AddLog("✓ Recipe Name Changed");
                    break;

                // ===== Data I/O - Variable Operations (데이터 입출력) =====
                case "MW":
                    AddLog("✓ Value Written to Variable");
                    break;
                case "MR":
                    HandleVariableReadResponse(data);
                    break;
                case "MS":
                    AddLog("✓ Simultaneous Write to Variable Completed");
                    break;
                case "MWX":
                    AddLog("✓ Value Written to Array Variable");
                    break;
                case "MRX":
                    HandleArrayVariableReadResponse(data);
                    break;
                case "MSX":
                    AddLog("✓ Simultaneous Write to Array Variable Completed");
                    break;
                case "IW":
                    AddLog("✓ Integer Written to Variable");
                    break;
                case "IR":
                    HandleIntegerVariableReadResponse(data);
                    break;
                case "IS":
                    AddLog("✓ Simultaneous Integer Write Completed");
                    break;
                case "IWX":
                    AddLog("✓ Integer Written to Array Variable");
                    break;
                case "IRX":
                    HandleIntegerArrayVariableReadResponse(data);
                    break;
                case "ISX":
                    AddLog("✓ Simultaneous Integer Write to Array Completed");
                    break;
                case "RP":
                    HandleTerminalVariableReadResponse(data);
                    break;
                case "WP":
                    AddLog("✓ Terminal Variable Written");
                    break;
                case "WO":
                    AddLog("✓ Terminal Offset Written");
                    break;

                // ===== Image Control (이미지 제어) =====
                case "BS":
                    AddLog("✓ Image Registered");
                    break;
                case "NW":
                    AddLog("✓ Registered Image Number Written");
                    break;
                case "NR":
                    HandleRegisteredImageReadResponse(data);
                    break;
                case "NU":
                    AddLog("✓ Referenced Image Number Updated");
                    break;
                case "BC":
                    AddLog("✓ Image Captured");
                    break;
                case "RU":
                    AddLog("✓ Image Reference Updated");
                    break;
                case "RI":
                    HandleImageTypeReadResponse(data);
                    break;
                case "WI":
                    AddLog("✓ Image Type Changed");
                    break;

                // ===== Error / Status Management (에러/상태 관리) =====
                case "CE":
                    AddLog("✓ Error Cleared");
                    break;
                case "RE":
                    AddLog("✓ Returned to Beginning of Flowchart");
                    break;
                case "RR":
                    AddLog("✓ Position Reference Updated");
                    break;
                case "WG":
                    AddLog("✓ Waiting Status Released");
                    break;

                // ===== Auto Calibration (자동 캘리브레이션) =====
                case "ACE":
                    AddLog("✓ Auto Calibration Execution Started");
                    break;
                case "ACC":
                    AddLog("✓ Auto Calibration Cancelled");
                    break;
                case "ACR":
                    HandleAutoCalibrationResultResponse(data);
                    break;
                case "ACS":
                    AddLog("✓ Auto Calibration Ended");
                    break;
                case "CSR":
                    HandleCalibrationStatusResponse(data);
                    break;

                // ===== Shading Correction (음영 보정) =====
                case "SD":
                    AddLog("✓ Shading Correction Executed");
                    break;
                case "SI":
                    HandleShadingCorrectionReadResponse(data);
                    break;
                case "SE":
                    AddLog("✓ Shading Correction Value Written");
                    break;
                case "SR":
                    AddLog("✓ Shading Correction Reset");
                    break;

                // ===== Display Control (화면 제어) =====
                case "FW":
                    AddLog("✓ Focus Screen Changed");
                    break;
                case "FR":
                    HandleFocusScreenReadResponse(data);
                    break;
                case "GR":
                    HandlePageNumberReadResponse(data);
                    break;
                case "GW":
                    AddLog("✓ Page Number Switched");
                    break;
                case "SC":
                    AddLog("✓ Display Scrolled");
                    break;
                case "FT":
                    AddLog("✓ Display Fitted");
                    break;
                case "ZM":
                    AddLog("✓ Display Zoomed");
                    break;
                case "PMR":
                    HandleProfileMeasurementReadResponse(data);
                    break;
                case "PMW":
                    AddLog("✓ Profile Measurement Item Written");
                    break;
                case "PRR":
                    HandleProfileResultReadResponse(data);
                    break;
                case "PRW":
                    AddLog("✓ Profile Result Display Condition Written");
                    break;
                case "PV":
                    AddLog("✓ Profile Displayed");
                    break;
                case "FV":
                    AddLog("✓ Flowchart Display Changed");
                    break;
                case "FI":
                    HandleFlowchartVisibilityResponse(data);
                    break;
                case "UR":
                    HandleDisplayUnitIdReadResponse(data);
                    break;
                case "UW":
                    AddLog("✓ Display Unit ID Changed");
                    break;
                case "VR":
                    HandleDisplayTemplateIdReadResponse(data);
                    break;
                case "VW":
                    AddLog("✓ Display Template ID Changed");
                    break;

                // ===== Output Control (출력 제어) =====
                case "OE":
                    AddLog("✓ Output Enable/Disable Changed");
                    break;
                case "OR":
                    HandleFixedNameReadResponse(data);
                    break;
                case "OW":
                    AddLog("✓ Fixed Name Changed");
                    break;
                case "OPR":
                    HandleDestinationFolderReadResponse(data);
                    break;
                case "OPW":
                    AddLog("✓ Destination Folder Changed");
                    break;
                case "LE":
                    AddLog("✓ Modification Logging Started/Stopped");
                    break;
                case "LQ":
                    HandleModificationLogStatusResponse(data);
                    break;

                // ===== Character Library (문자 라이브러리) =====
                case "CA":
                    AddLog("✓ Character Registered to Library");
                    break;
                case "CD":
                    AddLog("✓ Character Deleted from Library");
                    break;
                case "CR":
                    HandleCharacterReadResponse(data);
                    break;
                case "CW":
                    AddLog("✓ Character Written");
                    break;
                case "AT":
                    AddLog("✓ Automatic Tuning Completed");
                    break;

                // ===== Menu Control (메뉴 제어) =====
                case "DO":
                    AddLog("✓ Menu Opened");
                    break;
                case "DC":
                    AddLog("✓ Menu Closed");
                    break;
                case "DR":
                    HandleMenuIdReadResponse(data);
                    break;
                case "BU":
                    AddLog("✓ Edit Unit Menu Opened");
                    break;

                // ===== Statistics (통계) =====
                case "TC":
                    AddLog("✓ Statistics Data Cleared");
                    break;
                case "TS":
                    AddLog("✓ Statistical Data Saved");
                    break;
                case "HR":
                    HandleArchiveStatusResponse(data);
                    break;
                case "HC":
                    AddLog("✓ Archived Data Cleared");
                    break;
                case "HE":
                    AddLog("✓ Archive Started/Stopped");
                    break;
                case "HS":
                    AddLog("✓ Archived Data Saved");
                    break;

                // ===== Target Classification (타겟 분류) =====
                case "CER":
                    HandleClassificationEnabledResponse(data);
                    break;
                case "CEW":
                    AddLog("✓ Classification Enabled/Disabled Changed");
                    break;
                case "CLR":
                    HandleClassificationToleranceResponse(data);
                    break;
                case "CLW":
                    AddLog("✓ Classification Tolerance Changed");
                    break;
                case "CL":
                    AddLog("✓ Number of Lines Changed");
                    break;

                // ===== Z-direction Measurement (Z방향 측정) =====
                case "CZR":
                    HandleZRangeCenterReadResponse(data);
                    break;
                case "CZW":
                    AddLog("✓ Z Range Center Changed");
                    break;

                // ===== Retest Images (재검사 이미지) =====
                case "BTE":
                    AddLog("✓ Retest Images Execution Started");
                    break;
                case "BTC":
                    AddLog("✓ Retest Images Cancelled");
                    break;
                case "BTR":
                    HandleRetestResultResponse(data);
                    break;

                // ===== Background Settings (백그라운드 설정) =====
                case "BPL":
                    AddLog("✓ Setting Loaded in Background");
                    break;
                case "BPW":
                    AddLog("✓ Setting Changed in Background");
                    break;

                // ===== Sectional Inspection (섹션 검사) =====
                case "ASI":
                    AddLog("✓ Sectional Inspection Interrupted");
                    break;

                // ===== Measured Value Correction (측정값 보정) =====
                case "MCC":
                    AddLog("✓ Measured Value Before Correction Changed");
                    break;
                case "MCR":
                    HandleMeasuredValueCorrectionReadResponse(data);
                    break;
                case "MCW":
                    AddLog("✓ Measured Value Correction Written");
                    break;

                // ===== External Strings (외부 문자열) =====
                case "STR":
                    HandleExternalStringReadResponse(data);
                    break;
                case "STW":
                    AddLog("✓ External String Changed");
                    break;

                // ===== User Account Management (사용자 계정 관리) =====
                case "UC":
                    AddLog("✓ User Login Changed");
                    break;
                case "UA":
                    AddLog("✓ User Account Added");
                    break;
                case "UD":
                    AddLog("✓ User Account Deleted");
                    break;
                case "WH":
                    HandleUserAccountReadResponse(data);
                    break;
                case "PS":
                    AddLog("✓ Password Changed");
                    break;

                // ===== Date/Time and Version (날짜/시간 및 버전) =====
                case "TR":
                    HandleDateTimeReadResponse(data);
                    break;
                case "TW":
                    AddLog("✓ Date/Time Written");
                    break;
                case "TZR":
                    HandleTimeZoneReadResponse(data);
                    break;
                case "TZW":
                    AddLog("✓ Time Zone Written");
                    break;
                case "VI":
                    HandleVersionInfoResponse(data);
                    break;
                case "TM":
                    AddLog("✓ Timer Set");
                    break;

                // ===== Unit Test (유닛 테스트) =====
                case "UT":
                    AddLog("✓ Unit Test Executed");
                    break;
                case "UE":
                    AddLog("✓ Unit Reset After Test");
                    break;
                case "UQ":
                    HandleUnitSearchResponse(data);
                    break;
                case "TG":
                    AddLog("✓ Teaching Completed");
                    break;

                // ===== CSV Import/Export (CSV 가져오기/내보내기) =====
                case "ECU":
                    AddLog("✓ Unit Settings CSV Exported");
                    break;
                case "ECV":
                    AddLog("✓ Variable Initial Values CSV Exported");
                    break;
                case "ICU":
                    AddLog("✓ Unit Settings CSV Imported");
                    break;
                case "ICV":
                    AddLog("✓ Variable Initial Values CSV Imported");
                    break;

                // ===== VisionDatabase Commands (비전 데이터베이스 명령) =====
                case "DDF":
                    AddLog("✓ Output Image Deleted for VisionDatabase");
                    break;
                case "DSR":
                    HandleDatabaseExternalStringReadResponse(data);
                    break;
                case "DSW":
                    AddLog("✓ External Input String Changed for VisionDatabase");
                    break;

                // ===== Other Commands (기타 명령) =====
                case "EC":
                    HandleEchoResponse(data);
                    break;
                case "CC":
                    AddLog("✓ Custom Instruction Executed");
                    break;
                case "LK":
                    AddLog("✓ Device Input Enable/Disable Changed");
                    break;
                case "CPW":
                    AddLog("✓ Capture Position Updated");
                    break;
                case "KY":
                    AddLog("✓ Virtual Key Input Sent");
                    break;

                // ===== Error Response (에러 응답) =====
                case "ER":
                    HandleErrorResponse(data);
                    break;

                default:
                    AddLog($"[Command] {command} (Response received)");
                    break;
            }
        }

        /// <summary>
        /// 검사 결과 데이터 처리
        /// Keyence 커맨드가 아닌 데이터는 검사 결과로 간주
        /// </summary>
        private void HandleInspectionResult(string[] data)
        {
            AddLog($"[Inspection Result] {string.Join(", ", data)}");

            if (data.Length > 0)
            {
                // 결과 데이터 분석
                string resultType = data[0];
                AddLog($"  → Result Type: {resultType}");

                // 추가 데이터 분석
                if (data.Length > 1)
                {
                    for (int i = 1; i < data.Length; i++)
                    {
                        AddLog($"  → Data[{i}]: {data[i]}");
                    }
                }
            }
        }

        // ===== Command Response Handlers (커맨드 응답 핸들러들) =====

        private void HandleStatusResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                string mode = data[1] == "0" ? "Setup Mode" : "Run Mode";
                AddLog($"✓ Controller Status: {mode}");
            }
        }

        private void HandleTriggerEnableDisableResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                string status = data[1] == "1" ? "Enabled" : "Disabled";
                AddLog($"✓ Trigger Input Status: {status}");
            }
        }

        private void HandleTriggerAcceptanceResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                string status = data[1] == "1" ? "Enabled" : "Disabled";
                AddLog($"✓ Trigger Acceptance Status: {status}");
            }
        }

        private void HandleProgramReadResponse(string[] data)
        {
            AddLog($"✓ Current Program: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleRecipeReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Current Recipe: {data[1]}");
            }
        }

        private void HandleVariableReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Variable Value: {string.Join(",", data, 1, data.Length - 1)}");
            }
        }

        private void HandleArrayVariableReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Array Variable Values: {string.Join(",", data, 1, data.Length - 1)}");
            }
        }

        private void HandleIntegerVariableReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Integer Variable Value: {data[1]}");
            }
        }

        private void HandleIntegerArrayVariableReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Integer Array Values: {string.Join(",", data, 1, data.Length - 1)}");
            }
        }

        private void HandleTerminalVariableReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Terminal Variable: {string.Join(",", data, 1, data.Length - 1)}");
            }
        }

        private void HandleRegisteredImageReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Registered Image Number: {data[1]}");
            }
        }

        private void HandleImageTypeReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Image Type: {data[1]}");
            }
        }

        private void HandleAutoCalibrationResultResponse(string[] data)
        {
            AddLog($"✓ Calibration Result: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleCalibrationStatusResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Calibration Status: {data[1]}");
            }
        }

        private void HandleShadingCorrectionReadResponse(string[] data)
        {
            AddLog($"✓ Shading Correction Data: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleFocusScreenReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Focus Screen Number: {data[1]}");
            }
        }

        private void HandlePageNumberReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Current Page Number: {data[1]}");
            }
        }

        private void HandleProfileMeasurementReadResponse(string[] data)
        {
            AddLog($"✓ Profile Measurement Item: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleProfileResultReadResponse(string[] data)
        {
            AddLog($"✓ Profile Result Display Condition: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleFlowchartVisibilityResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                string visibility = data[1] == "1" ? "Visible" : "Hidden";
                AddLog($"✓ Flowchart Visibility: {visibility}");
            }
        }

        private void HandleDisplayUnitIdReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Display Unit ID: {data[1]}");
            }
        }

        private void HandleDisplayTemplateIdReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Display Template ID: {data[1]}");
            }
        }

        private void HandleFixedNameReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Fixed Name: {data[1]}");
            }
        }

        private void HandleDestinationFolderReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Destination Folder: {data[1]}");
            }
        }

        private void HandleModificationLogStatusResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                string status = data[1] == "1" ? "Active" : "Inactive";
                AddLog($"✓ Modification Logging Status: {status}");
            }
        }

        private void HandleCharacterReadResponse(string[] data)
        {
            AddLog($"✓ Character Data: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleMenuIdReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Menu ID: {data[1]}");
            }
        }

        private void HandleArchiveStatusResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Archive Status: {data[1]}");
            }
        }

        private void HandleClassificationEnabledResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                string status = data[1] == "1" ? "Enabled" : "Disabled";
                AddLog($"✓ Classification Enabled: {status}");
            }
        }

        private void HandleClassificationToleranceResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Classification Tolerance: {data[1]}");
            }
        }

        private void HandleZRangeCenterReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Z Range Center: {data[1]}");
            }
        }

        private void HandleRetestResultResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Retest Result: {data[1]}");
            }
        }

        private void HandleMeasuredValueCorrectionReadResponse(string[] data)
        {
            AddLog($"✓ Measured Value Correction: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleExternalStringReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ External String: {data[1]}");
            }
        }

        private void HandleUserAccountReadResponse(string[] data)
        {
            AddLog($"✓ User Account: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleDateTimeReadResponse(string[] data)
        {
            if (data.Length >= 7)
            {
                AddLog($"✓ Date/Time: {data[1]}-{data[2]}-{data[3]} {data[4]}:{data[5]}:{data[6]}");
            }
        }

        private void HandleTimeZoneReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Time Zone: {data[1]}");
            }
        }

        private void HandleVersionInfoResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Version: {data[1]}");
            }
        }

        private void HandleUnitSearchResponse(string[] data)
        {
            AddLog($"✓ Unit Search Result: {string.Join(",", data, 1, data.Length - 1)}");
        }

        private void HandleDatabaseExternalStringReadResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Database External String: {data[1]}");
            }
        }

        private void HandleEchoResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                AddLog($"✓ Echo Response: {string.Join(",", data, 1, data.Length - 1)}");
            }
        }

        private void HandleErrorResponse(string[] data)
        {
            if (data.Length >= 2)
            {
                string errorCode = data[2];
                string errorMessage = GetErrorMessage(errorCode);
                AddLog($"✗ Error [{errorCode}]: {errorMessage}");

                if (data.Length >= 3)
                {
                    AddLog($"  → Additional Error Info: {data[2]}");
                }
            }
        }

        private string GetErrorMessage(string errorCode)
        {
            switch (errorCode)
            {
                case "02":
                    return "Command error (The received command is invalid)";
                case "03":
                    return "Command action disabled (The received command cannot work)";
                case "22":
                    return "Parameter error (The number of parameters is invalid)";
                case "80":
                    return "Password error (The specified password does not match)";
                case "81":
                    return "Command acceptance disabled (The command was received while the device cannot accept it)";
                case "91":
                    return "Timeout error";
                default:
                    return $"Unknown error code: {errorCode}";
            }
        }

        private void Btn_Disconnect_Click(object sender, EventArgs e)
        {
            try
            {
                _timerStatus.Stop();

                // 리스너 정지
                if (_keyenceManager?.Client != null)
                {
                    _keyenceManager.Client.DataReceived -= KeyenceClient_DataReceived;
                }

                _keyenceManager?.Disconnect();
                _isConnected = false;

                _lblConnectionStatus.Text = "Connection Status: Disconnected";
                _lblConnectionStatus.ForeColor = Color.Gray;
                _btnConnect.Enabled = true;
                _btnDisconnect.Enabled = false;

                AddLog("Disconnected");
            }
            catch (Exception ex)
            {
                AddLog($"Disconnection Error: {ex.Message}");
            }
        }

        private async void Btn_SendCommand_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;
            if (!_isConnected)
            {
                AddLog("Error: Keyence is not connected.");
                return;
            }

            try
            {
                _isOperationInProgress = true;
                _btnSendCommand.Enabled = false;

                if (_cmbCommands.SelectedIndex < 0)
                {
                    AddLog("Error: Please select a command.");
                    return;
                }

                var selectedCommand = _commandList[_cmbCommands.SelectedIndex];
                string command = selectedCommand.Command;
                string parameters = _txtParameters.Text.Trim();

                // Build full command (with comma separator: "COMMAND,param1,param2...")
                string fullCommand = string.IsNullOrEmpty(parameters) ? command : $"{command},{parameters}";

                // Validate command format
                if (!ValidateCommandFormat(command, parameters))
                {
                    AddLog($"Warning: Command '{command}' might require parameters.");
                }

                AddLog($"[Command] {selectedCommand.Name} ({command})");
                AddLog($"[Request] {fullCommand}");

                // Send command through existing connection (use _keyenceManager)
                bool sent = await _keyenceManager.SendRawCommandAsync(fullCommand);

                if (sent)
                {
                    AddLog($"[Status] Command sent successfully. Waiting for response...");
                    _lblLastResponse.Text = "Last Response: (waiting...)";
                }
                else
                {
                    _lblLastResponse.Text = $"Last Response: Error - {_keyenceManager.StatusMessage}";
                    AddLog($"[Error] {_keyenceManager.StatusMessage}");
                }
                AddLog("---");
            }
            catch (Exception ex)
            {
                AddLog($"[Error] Command Send Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _btnSendCommand.Enabled = true;
            }
        }

        /// <summary>
        /// Validate command format based on command type
        /// 커맨드 타입에 따라 형식 검증
        /// </summary>
        private bool ValidateCommandFormat(string command, string parameters)
        {
            // Commands that require parameters
            // 파라미터가 필수인 커맨드 목록
            var commandsWithParams = new[] { "PW", "PN", "RPW", "RPN", "MW", "MR", "MS", "IW", "IR", "IS", "BS", "NW", "FW", "GW", "EC" };

            // PW     - Switch Program No.         (프로그램 번호 필수)
            // PN     - Change Program Name       (프로그램 번호, 이름 필수)
            // RPW    - Change Recipe No.         (레시피 번호 필수)
            // RPN    - Change Recipe Name        (레시피 번호, 이름 필수)
            // MW/MR  - Write/Read Variable       (변수명 필수)
            // MS     - Simultaneous Write        (변수명, 값 필수)
            // IW/IR  - Integer Write/Read        (변수명 필수)
            // IS     - Simultaneous Integer Write (변수명, 값 필수)
            // BS     - Register Image            (이미지 번호 필수)
            // NW     - Write Registered Image No. (이미지 번호 필수)
            // FW     - Change Focus Screen       (스크린 번호 필수)
            // GW     - Switch Page No.           (페이지 번호 필수)
            // EC     - Echo                      (테스트 메시지 필수)

            if (commandsWithParams.Contains(command) && string.IsNullOrEmpty(parameters))
            {
                return false; // 파라미터가 필요한데 없음
            }

            return true; // 유효한 형식
        }

        private async void Btn_Trigger_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;
            if (!_isConnected) return;

            try
            {
                _isOperationInProgress = true;
                _btnTrigger.Enabled = false;

                AddLog("Executing Trigger...");
                bool result = await _keyenceManager.TriggerInspectionAsync();
                AddLog($"Trigger Result: {(result ? "Success" : "Failed")} - {_keyenceManager.StatusMessage}");
            }
            catch (Exception ex)
            {
                AddLog($"Trigger Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _btnTrigger.Enabled = true;
            }
        }

        private async void Btn_GetStatus_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;
            if (!_isConnected) return;

            try
            {
                _isOperationInProgress = true;
                _btnGetStatus.Enabled = false;

                AddLog("Getting Status...");
                bool sent = await _keyenceManager.GetControllerStatusAsync();
                if (sent)
                {
                    AddLog("Controller status request sent, waiting for response...");
                }
                else
                {
                    AddLog($"Status Query Error: {_keyenceManager.StatusMessage}");
                }
            }
            catch (Exception ex)
            {
                AddLog($"Status Query Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _btnGetStatus.Enabled = true;
            }
        }

        private async void Btn_ResetError_Click(object sender, EventArgs e)
        {
            if (_isOperationInProgress) return;
            if (!_isConnected) return;

            try
            {
                _isOperationInProgress = true;
                _btnResetError.Enabled = false;

                AddLog("Executing Error Reset...");
                bool result = await _keyenceManager.ResetErrorAsync();
                AddLog($"Error Reset Result: {(result ? "Success" : "Failed")} - {_keyenceManager.StatusMessage}");
            }
            catch (Exception ex)
            {
                AddLog($"Error Reset Error: {ex.Message}");
            }
            finally
            {
                _isOperationInProgress = false;
                _btnResetError.Enabled = true;
            }
        }

        private void Btn_ClearLog_Click(object sender, EventArgs e)
        {
            _txtLog.Clear();
        }

        private void Cmb_Commands_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_cmbCommands.SelectedIndex >= 0)
            {
                var selectedCommand = _commandList[_cmbCommands.SelectedIndex];
                _txtDescription.Text = selectedCommand.Description;

                // Auto-populate example if available
                if (!string.IsNullOrEmpty(selectedCommand.Example))
                {
                    _txtParameters.Text = selectedCommand.Example;
                }
                else
                {
                    _txtParameters.Clear();
                }
            }
        }

        private async void TimerStatus_Tick(object sender, EventArgs e)
        {
            if (_isConnected && _keyenceManager != null)
            {
                try
                {
                    // Periodically check connection status
                    if (!_keyenceManager.IsConnected)
                    {
                        _isConnected = false;
                        _lblConnectionStatus.Text = "Connection Status: Connection Lost";
                        _lblConnectionStatus.ForeColor = Color.Red;
                        _btnConnect.Enabled = true;
                        _btnDisconnect.Enabled = false;
                        _timerStatus.Stop();
                        AddLog("Connection has been lost.");
                    }
                }
                catch
                {
                    // Ignore errors during status check
                }
            }
        }

        private async Task GetInitialStatus()
        {
            try
            {
                bool sent = await _keyenceManager.GetControllerStatusAsync();
                if (sent)
                {
                    AddLog($"Initial status request sent, waiting for response...");
                }
                else
                {
                    AddLog($"Initial Status Check Error: {_keyenceManager.StatusMessage}");
                }
            }
            catch (Exception ex)
            {
                AddLog($"Initial Status Check Error: {ex.Message}");
            }
        }

        private void AddLog(string message)
        {
            if (InvokeRequired)
            {
                Invoke(new Action<string>(AddLog), message);
                return;
            }

            string timestamp = DateTime.Now.ToString("HH:mm:ss");
            string logMessage = $"[{timestamp}] {message}";

            _txtLog.AppendText(logMessage + Environment.NewLine);
            _txtLog.SelectionStart = _txtLog.Text.Length;
            _txtLog.ScrollToCaret();
        }

        public void Open()
        {
            // Tasks to perform when the view is opened
        }

        public void Close()
        {
            try
            {
                // Only pause operations, don't disconnect
                // 화면 전환 시에도 연결을 유지하기 위해 타이머만 중지
                _timerStatus?.Stop();
            }
            catch (Exception ex)
            {
                AddLog($"Close Error: {ex.Message}");
            }
        }

        public void Release()
        {
            try
            {
                _timerStatus?.Stop();
                _timerStatus?.Dispose();
                _keyenceManager?.Dispose();
                _lightingController?.Dispose();
            }
            catch (Exception ex)
            {
                AddLog($"Release Error: {ex.Message}");
            }
        }

        public void OnTick()
        {
            // Tasks to perform periodically
        }

        public void Get()
        {
            // Get data
        }

        public void Set()
        {
            // Set data
        }

        // ==================== Light Control Methods ====================

        private void InitializeLightingSystem()
        {
            try
            {
                // Initialize TCP/IP based lighting controller
                _lightingSetting = new TcpLightingSetting();
                _lightingController = new TcpLightingController(_lightingSetting);

                // Initialize TrackBar for light brightness control (0-100%)
                trackBar_Light.Minimum = 0;
                trackBar_Light.Maximum = 100;
                trackBar_Light.Value = 0;
                txt_Light_Value.Text = "0";
            }
            catch (Exception ex)
            {
                AddLog($"Light System Initialization Error: {ex.Message}");
            }
        }

        private async void BtnLightConnect_Click(object sender, EventArgs e)
        {
            if (_isLightOperationInProgress) return;

            try
            {
                _isLightOperationInProgress = true;
                btnLightConnect.Enabled = false;
                btnLightDisconnect.Enabled = false;
                LightprogressBar.Visible = true;

                string ipAddress = txtLightIpAddress.Text.Trim();
                int port = int.Parse(txtLightPort.Text.Trim());

                // TCP/IP 연결 설정
                var settings = new TcpLightingSetting
                {
                    IpAddress = ipAddress,
                    Port = port,
                    ReadTimeout = 1000,
                    RetryCount = 3,
                    AutoReconnect = true,
                    DebugMode = false
                };

                _lightingSetting = settings;
                _lightingController = new TcpLightingController(_lightingSetting);

                // TCP/IP 연결 시도
                bool connected = await Task.Run(() => _lightingController.Open());

                if (connected)
                {
                    _isLightConnected = true;
                    lblLightConnectionStatus.Text = "Light Connection Status: Connected";
                    lblLightConnectionStatus.ForeColor = Color.Green;
                    btnLightConnect.Enabled = false;
                    btnLightDisconnect.Enabled = true;

                    AddLog($"Light TCP/IP Connection successful! ({ipAddress}:{port})");
                }
                else
                {
                    lblLightConnectionStatus.Text = $"Light Connection Status: Connection Failed";
                    lblLightConnectionStatus.ForeColor = Color.Red;
                    btnLightConnect.Enabled = true;
                    AddLog($"Light Connection Failed: {_lightingController.StatusMessage}");
                }
            }
            catch (Exception ex)
            {
                lblLightConnectionStatus.Text = $"Light Connection Status: Error - {ex.Message}";
                lblLightConnectionStatus.ForeColor = Color.Red;
                btnLightConnect.Enabled = true;
                AddLog($"Light Connection Error: {ex.Message}");
            }
            finally
            {
                _isLightOperationInProgress = false;
                LightprogressBar.Visible = false;
            }
        }

        private void BtnLightDisconnect_Click(object sender, EventArgs e)
        {
            try
            {
                _lightingController?.Close();
                _isLightConnected = false;

                lblLightConnectionStatus.Text = "Light Connection Status: Disconnected";
                lblLightConnectionStatus.ForeColor = Color.Gray;
                btnLightConnect.Enabled = true;
                btnLightDisconnect.Enabled = false;

                AddLog("Light Disconnected");
            }
            catch (Exception ex)
            {
                AddLog($"Light Disconnection Error: {ex.Message}");
            }
        }

        private void BtnAllOn_Click(object sender, EventArgs e)
        {
            if (!_isLightConnected)
            {
                AddLog("Error: Light is not connected.");
                return;
            }

            try
            {
                // Set brightness to maximum (100%)
                _isLightOperationInProgress = true;
                trackBar_Light.Value = 100;
                txt_Light_Value.Text = "100";
                _isLightOperationInProgress = false;
                SetLightBrightness(100);
                AddLog("Light turned ON (100%)");
            }
            catch (Exception ex)
            {
                AddLog($"Light On Error: {ex.Message}");
            }
        }

        private void BtnAllOff_Click(object sender, EventArgs e)
        {
            if (!_isLightConnected)
            {
                AddLog("Error: Light is not connected.");
                return;
            }

            try
            {
                // Set brightness to minimum (0%)
                _isLightOperationInProgress = true;
                trackBar_Light.Value = 0;
                txt_Light_Value.Text = "0";
                _isLightOperationInProgress = false;
                SetLightBrightness(0);
                AddLog("Light turned OFF (0%)");
            }
            catch (Exception ex)
            {
                AddLog($"Light Off Error: {ex.Message}");
            }
        }

        private void TrackBar_Light_ValueChanged(object sender, EventArgs e)
        {
            if (!_isLightOperationInProgress)
            {
                txt_Light_Value.Text = trackBar_Light.Value.ToString();
                SetLightBrightness(trackBar_Light.Value);
            }
        }

        private void TxtLightValue_TextChanged(object sender, EventArgs e)
        {
            if (!_isLightOperationInProgress)
            {
                if (int.TryParse(txt_Light_Value.Text, out int value))
                {
                    if (value >= 0 && value <= 100)
                    {
                        _isLightOperationInProgress = true;
                        trackBar_Light.Value = value;
                        SetLightBrightness(value);
                        _isLightOperationInProgress = false;
                    }
                }
            }
        }

        private void SetLightBrightness(int brightness)
        {
            if (!_isLightConnected || _lightingController == null)
            {
                return;
            }

            try
            {
                // Channel 1 is typically used for white light brightness (0-100%)
                bool success = _lightingController.SetChannelBrightness(1, brightness);

                if (!success)
                {
                    AddLog($"Failed to set light brightness: {_lightingController.StatusMessage}");
                }
            }
            catch (Exception ex)
            {
                AddLog($"Light Brightness Control Error: {ex.Message}");
            }
        }
    }

    public class CommandInfo
    {
        public string Command { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string Example { get; set; }

        public CommandInfo(string command, string name, string description, string example = "")
        {
            Command = command;
            Name = name;
            Description = description;
            Example = example;
        }
    }
}

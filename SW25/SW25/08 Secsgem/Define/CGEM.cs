using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SW25
{
    public static class GEM
    {
        /// <summary>
        /// 0 = red, 1 = cyan
        /// </summary>
        public static Color[] clrA_RC = new Color[2] { Color.Red, Color.Cyan };
        /// <summary>
        /// 0 = red, 1 = blue
        /// </summary>
        public static Color[] clrA_RB = new Color[2] { Color.Red, Color.Blue };
        /// <summary>
        /// 0 = white, 1 = red, 2 = cyan
        /// </summary>
        public static Color[] clrA_WRC = new Color[3] { Color.Gainsboro, Color.Red, Color.Cyan };
        /// <summary>
        /// 0 = white, 1 = red, 2 = yellow, 3 = cyan
        /// </summary>
        public static Color[] clrA_RYC = new Color[6] { Color.White, Color.Red, Color.Red, Color.Red, Color.Yellow, Color.Cyan };
        /// <summary>
        /// 0 = white, 1 = red, 2 = yellow, 3 = cyan
        /// </summary>
        public static Color[] clrA_RYB = new Color[6] { Color.White, Color.Red, Color.Red, Color.Red, Color.DarkOrange, Color.Blue };

        /// <summary>
        /// 0 = Yellow, 1 = Green, 2 = Cyan, 3 = Cyan, 4 = Red
        /// </summary>
        public static Color[] clrA_YGCRA = new Color[5] { Color.Yellow, Color.Green, Color.Cyan, Color.Gainsboro, Color.Red };
        public static Color[] clrA_YGCRB = new Color[6] { Color.Gainsboro, Color.Yellow, Color.Yellow, Color.Cyan, Color.Red, Color.Green };

        //
        public static String[] strA_Comm = new String[3] { "NotCommunication", "NotCommunicating", "Communicating" };
        //
        public static String[] strA_Cont = new String[6] { "Unknown", "Offline", "HostOffline", "AttempToOnline", "Local", "Remote" };
        //
        public static String[] strA_Conn = new String[2] { "Disconnected", "Connected" };
        //
        public static String[] strA_PSA = new String[5] { "Idle", "Processing", "Ready", "Init", "Down" };
        public static String[] strA_PSB = new String[6] { "Unknown", "Idle", "Ready", "Init", "Down", "Processing" };



        /// <summary>
        /// bool Exist Form
        /// </summary>
        public static bool bExistForm = false;


        #region status
        /// <summary>
        /// Control State    1 = Offline, 2 = Local, 3 = Remote
        /// </summary>
        public static int iCS = 0;
        /// <summary>
        /// Previous Control State    1 = Offline, 2 = Local, 3 = Remote
        /// </summary>
        public static int iPCS = 0;

        /// <summary>
        /// Equipment State    0 = Unknown, 1 = Idle, 2 = Ready, 3 = Run, 4 = Down
        /// </summary>
        public static int iES = 0;
        /// <summary>
        /// Previous Equipment State    0 = Unknown, 1 = Idle, 2 = Ready, 3 = Run, 4 = Down
        /// </summary>
        public static int iPES = 0;

        /// <summary>
        /// Communication Sataus    1 = Disabled, 2 = Not Communicating, 3 = Communicating
        /// </summary>
        public static int iComm = 0;

        /// <summary>
        /// PPID
        /// </summary>
        public static string sPPID = string.Empty;
        /// <summary>
        /// Changed PPID
        /// </summary>
        public static string sCPPID = string.Empty;

        /// <summary>
        /// ALID
        /// </summary>
        public static int iALID = 0;

        /// <summary>
        /// Tool ID
        /// </summary>
        public static string sTID = string.Empty;

        /// <summary>
        /// LOT ID
        /// </summary>
        public static string sLOTID = string.Empty;

        /// <summary>
        /// Load/Unload Tool ID    false = Unload, true = Load
        /// </summary>
        public static bool bLTID = false;

        /// <summary>
        /// Reading/Manual Key in LOT ID    false = not, true = done
        /// </summary>
        public static bool bRMLOT = false;

        /// <summary>
        /// Reading LOT ID    false = not, true = done
        /// </summary>
        public static bool bRLOT = false;

        /// <summary>
        /// Manual Key in LOT ID    false = not, true = done
        /// </summary>
        public static bool bMLOT = false;

        /// <summary>
        /// Open/End LOT    false = End, true = Open
        /// </summary>
        public static bool bOLOT = false;

        public static int iMGZ_MAX = 25;
        #endregion status




        #region String - define
        /// <summary>
        /// find string - ALID
        /// </summary>
        public static readonly string sALID = "ALID";
        /// <summary>
        /// find string - CEID
        /// </summary>
        public static readonly string sCEID = "CEID";
        /// <summary>
        /// find string - DATAID
        /// </summary>
        public static readonly string sDATAID = "DATAID";
        /// <summary>
        /// find string - RPTID
        /// </summary>
        public static readonly string sRPTID = "RPTID";
        /// <summary>
        /// find string - SVID
        /// </summary>
        public static readonly string sSVID = "SVID";
        /// <summary>
        /// find string - TRACEID
        /// </summary>
        public static readonly string sTRACEID = "TRACEID";
        /// <summary>
        /// find string - RCMD
        /// </summary>
        public static readonly string sRCMD = "RCMD";
        /// <summary>
        /// find string - RCMD_ACK
        /// </summary>
        public static readonly string sRCMD_ACK = "RCMD_ACK";
        /// <summary>
        /// find string - RCP
        /// </summary>
        public static readonly string sRCP = "RCP";
        /// <summary>
        /// find string - A
        /// </summary>
        public static readonly string sA = "A";
        /// <summary>
        /// find string - F4
        /// </summary>
        public static readonly string sF4 = "F4";
        /// <summary>
        /// find string - L
        /// </summary>
        public static readonly string sL = "L";
        /// <summary>
        /// find string - Object
        /// </summary>
        public static readonly string sObject = "OBJECT";
        /// <summary>
        /// find string - U1
        /// </summary>
        public static readonly string sU1 = "U1";
        /// <summary>
        /// find string - U2
        /// </summary>
        public static readonly string sU2 = "U2";
        /// <summary>
        /// find string - U4
        /// </summary>
        public static readonly string sU4 = "U4";
        /// <summary>
        /// find string - SECOND
        /// </summary>
        public static readonly string sSECOND = "SECOND";
        /// <summary>
        /// find string - 0
        /// </summary>
        public static readonly string s0 = "0";
        /// <summary>
        /// find string - 1
        /// </summary>
        public static readonly string s1 = "1";
        /// <summary>
        /// find string - 255
        /// </summary>
        public static readonly string s255 = "255";
        /// <summary>
        /// find string - 9999
        /// </summary>
        public static readonly string s9999 = "9999";

        /// <summary>
        /// define string - wnd name - target name
        /// </summary>
        public const string sWND = "SECSGEM";

        #endregion String - define

        /// <summary>
        /// 레시피 교체 플레그
        /// </summary>
        public static bool isChangeRecipe = false;
        /// <summary>
        /// 설비 STOP 플레그
        /// </summary>
        public static bool isCmdStop = false;
        /// <summary>
        /// 설비 START 플레그 (실제 사용 안함.  테스트만진행)
        /// </summary>
        public static bool isCmdStart = false;

        // 미사용, LotManager.IsRecipeChangeable() 으로 대체되었다
        ///// <summary>
        ///// 설비(시퀀스)에서 PP-SELECT 가능상태여부 체크 false 일경우 전송불가 True일경우 전송가능
        ///// </summary>
        //public static bool isEqCheckChangeRecipe = false;

        public static HostMagazineInfo hostMagazineInfo = new HostMagazineInfo();

        /// <summary>
        /// 교체 레시피 명
        /// </summary>
        public static string sChangeRecipeId = "";
        /// <summary>
        /// RCMD 'PP-SELECT' Message 번호
        /// </summary>
        public static int iRcmdMsgId = 0;

    }

    #region HSMS
    public static class Constants
    {
        /// <summary>
        /// HSMS - Internal port
        /// </summary>
        public const int iHSMS_InternalPort = 8080;
        /// <summary>
        /// HSMS - Max log count
        /// </summary>
        public const int iHSMS_MaxLog = 100;
        /// <summary>
        /// HSMS - HSMS
        /// </summary>
        public static readonly string sHSMS_HSMS = "HSMS";
        /// <summary>
        /// HSMS - GEM
        /// </summary>
        public static readonly string sHSMS_GEM = "GEM";
        /// <summary>
        /// HSMS - HSMS port
        /// </summary>
        public static readonly string sHSMS_Port = "Port";
        /// <summary>
        /// HSMS - Device ID
        /// </summary>
        public static readonly string sHSMS_DeviceID = "DeviceID";
        /// <summary>
        /// HSMS - T3
        /// </summary>
        public static readonly string sHSMS_T3 = "T3";
        /// <summary>
        /// HSMS - T5
        /// </summary>
        public static readonly string sHSMS_T5 = "T5";
        /// <summary>
        /// HSMS - T6
        /// </summary>
        public static readonly string sHSMS_T6 = "T6";
        /// <summary>
        /// HSMS - T7
        /// </summary>
        public static readonly string sHSMS_T7 = "T7";
        /// <summary>
        /// HSMS - T8
        /// </summary>
        public static readonly string sHSMS_T8 = "T8";
        /// <summary>
        /// HSMS - HSMS link test
        /// </summary>
        public static readonly string sHSMS_LinkTest = "LinkTest";
        /// <summary>
        /// HSMS - HSMS passive
        /// </summary>
        public static readonly string sHSMS_Passive = "Passive";
        /// <summary>
        /// HSMS - HSMS establish timeout
        /// </summary>
        public static readonly string sHSMS_EstTimeout = "Est timeout";
        /// <summary>
        /// HSMS - Default control
        /// </summary>
        public static readonly string sHSMS_DefaultControl = "DefaultControlState";
        /// <summary>
        /// HSMS - Communication request timeout
        /// </summary>
        public static readonly string sHSMS_RequestTimeout = "CommunicationRequestTimeout";
        /// <summary>
        /// HSMS - MDLN
        /// </summary>
        public static readonly string sHSMS_MDLN = "MDLN";
        /// <summary>
        /// HSMS - Softrev
        /// </summary>
        public static readonly string sHSMS_Softrev = "Softrev";
    }
    #endregion HSMS

    #region FilePath
    public static class FilePath
    {
        public static readonly string ConfigurationPath = Paths.START + "GEM.ini";
        /// <summary>
        /// host
        /// </summary>
        public static readonly string sPath_Host = Paths.BASE + "Device\\HOST";
        /// <summary>
        /// using
        /// </summary>
        public static readonly string sPath_Using = Paths.BASE + "Device\\" + "RMS\\";
        //public static readonly string sPath_Using = Application.StartupPath + "\\Device\\GEM";
        /// <summary>
        /// test
        /// </summary>
        public static readonly string sTest_Recipe = "TestRecipe";
    }

    #endregion FilePath

    #region FTP
    public static class FTP
    {
        public const string sFTP = "FTP";
        public const string IP = "IP";
        public const string ID = "ID";
        public const string PW = "PW";
        public const string PORTNO = "PORTNO";
        public const string FTP_PATH = "FTP_PATH";
        public const string LOCAL_PATH = "LOCAL_PATH";
        public const string LOCAL_BACKUP_PATH = "LOCAL_BACKUP_PATH";
        public const string STORAGEDATE = "BACKUP_STORAGE_DATE";
        public const string SPOOLINGDAY = "SPOOLINGDAY";
        public const string UPLOADINTERVAL = "UPLOADINTERVAL";
    }

    #endregion FTP

    #region Configuration
    public static class Config
    {
        public const string sConfig = "Configuration";
        public const string RMSPath = "RMSPath";
        public const string UseMillimeter = "UseMillimeter";
        public const string UseRecipeFolder = "UseRecipeFolder";
        public const string UseMatVerification = "UseMatVerification";
    }
    #endregion

    #region cp name
    public static class CPNAME
    {
        /// <summary>
        /// cp name - ppid
        /// </summary>
        public const string sCPN_PPID = "PPID";
        /// <summary>
        /// cp name - lot id
        /// </summary>
        public const string sCPN_LOT_ID = "LOT_ID";
        public const string sCPN_LOTID = "LOTID";
        /// <summary>
        /// cp name - strip id
        /// </summary>
        public const string sCPN_SID = "STRIPID";
        /// <summary>
        /// cp name - mat id
        /// </summary>
        public const string sCPN_MATID = "MAT_ID";
        /// <summary>
        /// cp name - tool id
        /// </summary>
        public const string sCPN_TID = "TOOL_ID";
        /// <summary>
        /// cp name - table loc
        /// </summary>
        public const string sCPN_TLoc = "TABLE_LOC";
        /// <summary>
        /// cp name - result
        /// </summary>
        public const string sCPN_Result = "RESULT";
        /// <summary>
        /// cp name - Qty
        /// </summary>
        public const string sCPN_Qty = "QTY";
        /// <summary>
        /// cp name - CarrierList
        /// </summary>
        public const string sCPN_CL = "CARRIER_LIST";
        /// <summary>
        /// cp name - carrier id
        /// </summary>
        public const string sCPN_CID = "CARRIER_ID";
        /// <summary>
        /// cp name - mgz id
        /// </summary>
        public const string sCPN_MGZID = "MGZ_ID";
        /// <summary>
        /// cp name - port no
        /// </summary>
        public const string sCPN_PN = "PORT_NO";
        /// <summary>
        /// cp name - Recipe Name
        /// </summary>
        public const string sCPN_RecipeName = "RECIPE_NAME";
        /// <summary>
        /// cp name - Magazine Count
        /// </summary>
        public const string sCPN_MgzCount = "MGZ_CNT";
        /// <summary>
        /// cp name - Unit Count
        /// </summary>
        public const string sCPN_UnitCount = "UNIT_CNT";

        // 2021-06-03 lhs Start : 변수명 변경 
        ///// <summary>
        ///// cp name - PCB 두께 평균 값을 Host에서 내려 받은 값
        ///// </summary>
        //public const string sCPN_DF_PCB_AVG = "REF_THK_AVG";  
        ///// <summary>
        ///// cp name - PCB 두께 MaX 값을 Host에서 내려 받은 값
        ///// </summary>
        //public const string sCPN_DF_PCB_MAX = "REF_THK_MAX";

        /// <summary>
        /// cp name - 평균값 : Eq에서 Host로 Upload한 값을 다시 받는 변수 (PCB or AF)
        /// </summary>
        public const string sCPN_REF_THK_AVG = "REF_THK_AVG";
        /// <summary>
        /// cp name - 최대값 : Eq에서 Host로 Upload한 값을 다시 받는 변수 (PCB or AF)
        /// </summary>
        public const string sCPN_REF_THK_MAX = "REF_THK_MAX";
        // 2021-06-03 lhs End
        /// <summary>
        /// cp name - 평균값 : Eq에서 Host로 Upload한 값을 다시 받는 변수 (PCB)
        /// </summary>
        public const string sCPN_REF_PCB_THK_AVG = "REF_PCB_THK_AVG";
        /// <summary>
        /// cp name - 최대값 : Eq에서 Host로 Upload한 값을 다시 받는 변수 (PCB)
        /// </summary>
        public const string sCPN_REF_PCB_THK_MAX = "REF_PCB_THK_MAX";
        /// <summary>
        /// cp name - 평균값 : Eq에서 Host로 Upload한 값을 다시 받는 변수 (MOLD/EMC)
        /// </summary>
        public const string sCPN_REF_TOP_THK_AVG = "REF_TOP_THK_AVG";
        /// <summary>
        /// cp name - 최대값 : Eq에서 Host로 Upload한 값을 다시 받는 변수 (MOLD/EMC)
        /// </summary>
        public const string sCPN_REF_TOP_THK_MAX = "REF_TOP_THK_MAX";
        /// <summary>
        /// cp name - 평균값 : Eq에서 Host로 Upload한 값을 다시 받는 변수 (BOTTOM)
        /// </summary>
        public const string sCPN_REF_BTM_THK_AVG = "REF_BTM_THK_AVG";
        /// <summary>
        /// cp name - 최대값 : Eq에서 Host로 Upload한 값을 다시 받는 변수 (BOTTOM)
        /// </summary>
        public const string sCPN_REF_BTM_THK_MAX = "REF_BTM_THK_MAX";
        /// <summary>
        /// STRIP_STATUS
        /// </summary>
        public const string sCPN_STRIPSTATUS = "STRIPSTATUS";
        /// <summary>
        /// STRIP_STATUS
        /// </summary>
        public const string sCPN_STATUS = "STATUS";
        /// <summary>
        /// TARGET두께
        /// </summary>
        public const string sCPN_TARGET = "TARGET";
        /// <summary>
        /// 두께 Point1
        /// </summary>
        public const string sCPN_POINT1 = "POINT1";
        /// <summary>
        /// 두께 Point2
        /// </summary>
        public const string sCPN_POINT2 = "POINT2";
        /// <summary>
        /// 두께 Point3
        /// </summary>
        public const string sCPN_POINT3 = "POINT3";
        /// <summary>
        /// 두께 Point4
        /// </summary>
        public const string sCPN_POINT4 = "POINT4";
        /// <summary>
        /// 두께 Point5
        /// </summary>
        public const string sCPN_POINT5 = "POINT5";
        /// <summary>
        /// 두께 Point6
        /// </summary>
        public const string sCPN_POINT6 = "POINT6";
        /// <summary>
        /// 두께 Point6
        /// </summary>
        public const string sCPN_ALLOWED = "ALLOWED";
        /// <summary>
        /// 두께 Point6
        /// </summary>
        public const string sCPN_REASON = "REASON";


    }
    #endregion cp name

    #region RCMD value
    public static class RCMD
    {
        ///// <summary>
        ///// RCMD - start
        ///// </summary>
        public const string sRCMD_START = "START";
        ///// <summary>
        ///// RCMD - stop
        ///// </summary>
        public const string sRCMD_STOP = "STOP";
        ///// <summary>
        ///// RCMD - pause
        ///// </summary>
        //public const string sRCMD_Pause = "PAUSE";
        ///// <summary>
        ///// RCMD - local
        ///// </summary>
        //public const string sRCMD_Local = "LOCAL";
        ///// <summary>
        ///// RCMD - remote
        ///// </summary>
        //public const string sRCMD_Remote = "REMOTE";
        ///// <summary>
        ///// RCMD - resume
        ///// </summary>
        //public const string sRCMD_Resume = "RESUME";
        ///// <summary>
        ///// RCMD - pp select
        ///// </summary>
        public const string sRCMD_PP_SELECT = "PP-SELECT";
        ///// <summary>
        ///// RCMD - MAT_VERIFICATION
        ///// </summary>
        public const string sRCMD_MAT_VERIFICATION = "MAT_VERIFICATION";
        ///// <summary>
        ///// RCMD - TOOL_VERIFICATION
        ///// </summary>
        public const string sRCMD_TOOL_VERIFICATION = "TOOL_VERIFICATION";
        ///// <summary>
        ///// RCMD - LOT_VERIFICATION
        ///// </summary>
        public const string sRCMD_LOT_VERIFICATION = "LOT_VERIFICATION";
        ///// <summary>
        ///// RCMD - CARRIER_VERIFICATION
        ///// </summary>
        public const string sRCMD_CARRIER_VERIFICATION = "CARRIER_VERIFICATION";
        ///// <summary>
        ///// RCMD - MAGAZINE_VERIFICATION
        ///// </summary>
        public const string sRCMD_MGZ_VERIFICATION = "MAGAZINE_VERIFICATION";
        ///// <summary>
        ///// RCMD - MAGAZINE_VERIFICATION
        ///// </summary>
        public const string sRCMD_MGZ_START = "MAGAZINE_START";
        ///// <summary>
        ///// RCMD - STRIP-VALIDATION
        ///// </summary>
        public const string sRCMD_STRIP_VERIFICATION = "STRIP-VALIDATION";
        ///// RCMD - CARRIER_INFO
        ///// </summary>
        public const string sRCMD_CARRIER_INFO = "CARRIER_INFO";
        ///// RCMD - WIP_LOAD
        ///// </summary>
        public const string sRCMD_WIP_LOAD = "WIP-LOAD";
        ///// RCMD - WIP_REJECT
        ///// </summary>
        public const string sRCMD_WIP_REJECT = "WIP-REJECT";
        ///// RCMD - START_ALLOWED
        ///// </summary>
        public const string sRCMD_START_ALLOWED = "START_ALLOWED";
    }
    #endregion RCMD value

    #region ATTRI
    public static class ATTRI
    {
        public const string LOTOPER = "LotOperation";
        public const string LOTID = "Lot_No";
        public const string DCC = "Dcc";
        public const string SM = "SM";
        public const string OPCODE = "Operation_Code";
        public const string STRIP_QTY = "Strip_Qty";

        public const string QAUNTITY_OF_STRIP = "QuantityOfStrips";
        public const string STRIP_ID_LIST = "StripIdList";

    }
    #endregion ATTRI

    public static class ITEMFORMAT
    {
        public const int U1 = 51;
        public const int A = 20;
    }

    static class ITEM_FORMAT
    {
        public const int LIST = 0;
        public const int BINARY = 10;
        public const int BOOLEAN = 11;
        public const int ASCII = 20;

        public const int I8 = 30;
        public const int I1 = 31;
        public const int I2 = 32;
        public const int I4 = 34;

        public const int F8 = 40;
        public const int F4 = 44;

        public const int U8 = 50;
        public const int U1 = 51;
        public const int U2 = 52;
        public const int U4 = 54;

        public const int OBJ = 60;

    }

    static class ITEM_TYPE
    {
        public const int SVID = 1001;
        public const int CEID = 1002;
        public const int ECID = 1003;
        public const int ALARMOCCUR = 1004;
        public const int ALARMRESET = 1005;

        public const int MGZVerifyReq = 999400;
        public const int CarrierVerifyReq = 999200;

        public const int CarrierStart = 999202;
        public const int GrindFinished = 999307;

        public const int CarrierEnded = 999203;
        public const int CarrierUnloaded = 999204;
        public const int MGZEnded = 999403;

        public const int LotStarted = 999102;
        public const int LotEnded = 999103;
    }

}

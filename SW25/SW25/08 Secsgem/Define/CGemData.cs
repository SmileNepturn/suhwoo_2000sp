using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static SW25.CLotManager;

namespace SW25
{
    public class GemStatus
    {
        #region status
        /// <summary>
        /// Connection State    0 = Disconnected, 1 = Connected
        /// </summary>
        public int iConnectionState;

        /// <summary>
        /// Communication Sataus    1 = Disabled, 2 = Not Communicating, 3 = Communicating
        /// </summary>
        public int iCommunicationStatus;
        # endregion status
    }
    public class GemEqStatus
    {
        /// <summary>
        /// Control State    1 = Offline, 2 = Local, 3 = Remote
        /// </summary>
        public int iControlState;// { get; set; }
        /// <summary>
        /// Previous Control State    1 = Offline, 2 = Local, 3 = Remote
        /// </summary>
        public int iPreControlState;//
        /// Equipment State    0 = Unknown, 1 = Idle, 2 = Ready, 3 = Run, 4 = Down
        /// </summary>
        public int iEqState;// { get; set; }
        /// <summary>
        /// Previous Equipment State    0 = Unknown, 1 = Idle, 2 = Ready, 3 = Run, 4 = Down
        /// </summary>
        public int iPreEqState;// { get; set; }
        public int iReportProcState;
        public int iProcessState;//{ get; set; }
        public int iPreProcessState;// { get; set; }



    }

    public class AlarmStatus
    {
        /// <summary>
        /// ALID
        /// </summary>
        public int iALID { get; set; }
    }
    public class ProcessProgram
    {
        /// <summary>
        /// PPID
        /// </summary>
        public string sPPID { get; set; }
        /// <summary>
        /// Changed PPID
        /// </summary>
        public string sPrePPID { get; set; }
    }

    public class GemData
    {
        public GemData()
        {

            m_pReadCarrierList = new ManagerCarrier();
            m_pValidCarrierList = new ManagerCarrier();
            m_pStartCarrierList = new ManagerCarrier();
            m_pEndedCarrierList = new ManagerCarrier();
            m_pRejectCarrierList = new ManagerCarrier();
            
            m_pMgzGoodCarrierList = new ManagerCarrier();
            m_pMgzNGCarrierList = new ManagerCarrier();

            m_pHostLot = new ManagerCarrier();

            m_pLotInfoList = new ManagerLot();

            m_unloadedStripList = new List<SECSGEM_STRIP_DATA>();
        }
        /// <summary>
        /// 읽은 carrier list / Carrier Verify Request한 CarrierID
        /// </summary>
        public ManagerCarrier m_pReadCarrierList;
        /// <summary>
        /// Host로부터 수신받은 carrier list (Lot Verification)
        /// </summary>
        public ManagerCarrier m_pHostLot;
        /// <summary>
        /// 작업하는 carrier list / Carrier Started보고한 Carrier
        /// </summary>
        public ManagerCarrier m_pStartCarrierList;
        /// <summary>
        /// 진행중인 Lot List / Lot Start할때 추가 
        /// </summary>
        public ManagerLot m_pLotInfoList;
        /// <summary>
        /// validate carrier list / Carrier Verification을 받은 Carrier , m_pHostLot에 없으면 추가도 해주기
        /// </summary>
        public ManagerCarrier m_pValidCarrierList;
        /// <summary>
        /// 작업한 carrier list / Carrier Ended할때 추가
        /// </summary>
        public ManagerCarrier m_pEndedCarrierList;
        /// <summary>
        /// reject한 carrier list
        /// </summary>
        public ManagerCarrier m_pRejectCarrierList;

        /// <summary>
        /// process complete list - mgz. ok
        /// </summary>
        public ManagerCarrier m_pMgzGoodCarrierList;
        /// <summary>
        /// process complete list - mgz. ng, reject
        /// </summary>
        public ManagerCarrier m_pMgzNGCarrierList;
        /// <summary>
        /// OK Magazine에 Unloaded된 Strip list
        /// </summary>
        public List<SECSGEM_STRIP_DATA> m_unloadedStripList;
        /// <summary>
        /// 읽은 carrier list - 임시 저장 (용도확인 필요)
        /// </summary>
        public string m_sReadLot_T = string.Empty;
        /// <summary>
        /// string    Current Carrier ID
        /// </summary>
        public string m_sCCarID = string.Empty;
        /// <summary>
        /// string    변경된 LOT ID
        /// </summary>
        public string m_sNewLotID = string.Empty;
        /// <summary>
        /// string    이전 LOT ID
        /// </summary>
        public string m_sOldLotID = string.Empty;
        /// <summary>
        /// string    Current Host LOT ID
        /// </summary>
        //public string m_sCHLOTID = string.Empty;
        ///// <summary>
        ///// string    Current Host Carrier ID
        ///// </summary>
        //public string m_sCHCID = string.Empty;
        /// <summary>
        /// string    Loading PPID
        /// </summary>
        public string m_sPPID = string.Empty;
        /// <summary>
        /// string    Request Tool ID 1
        /// </summary>
        public string m_sRTID1 = string.Empty;
        /// <summary>
        /// string    Request Tool ID 2
        /// </summary>
        public string m_sRTID2 = string.Empty;
        /// <summary>
        /// string    Request Material ID 1
        /// </summary>
        public string m_sRMID1 = string.Empty;
        /// <summary>
        /// string    Request Material ID 2
        /// </summary>
        public string m_sRMID2 = string.Empty;
        /// <summary>
        /// string    Request MGZ ID 1
        /// </summary>
        public string m_sRMGZID1 = string.Empty;
        /// <summary>
        /// string    Request MGZ ID 2
        /// </summary>
        public string m_sRMGZID2 = string.Empty;
        /// <summary>
        /// string    Request MGZ ID 3 (Unloader)
        /// </summary>
        public string m_sRMGZID3 = string.Empty;
        //////

        //#region Current ID 저장 변수
        ///// <summary>
        ///// string    Current Tool ID 1
        ///// </summary>
        //public string m_sCurrTID1 = string.Empty;
        ///// <summary>
        ///// string    Current Tool ID 2
        ///// </summary>
        //public string m_sCurrTID2 = string.Empty;
        ///// <summary>
        ///// string    Current Material ID 1
        ///// </summary>
        //public string m_sCurrMID1 = string.Empty;
        ///// <summary>
        ///// string    Current Material ID 2
        ///// </summary>
        //public string m_sCurrMID2 = string.Empty;
        ///// <summary>
        ///// string    Current MGZ ID 1
        ///// </summary>
        //public string m_sCurrMGZID1 = string.Empty;
        ///// <summary>
        ///// string    Current MGZ ID 2
        ///// </summary>
        //public string m_sCurrMGZID2 = string.Empty;
        //#endregion



        // Left 스트립측정맵    0 = 측정안함, 1 = 측정함
        // "10001000..."
        //public string m_sCarrierMap_L = string.Empty;
        //// Right 스트립측정맵    0 = 측정안함, 1 = 측정함
        //// "10001000..."
        //public string m_sCarrierMap_R = string.Empty;

        /// <summary>
        /// device list
        /// </summary>
        public List<string> mDevice_List = new List<string>();

    }

    public class EvtDataObject
    {
        //   public EEqEvent EqEventCode = EEqEvent.UnitEvent;
        public GemEnum.eEventId EventName = GemEnum.eEventId.Unknown;
        public object AdditionalInfo = null;
    }
    public class HostCommand
    {
        public List<string> aSubStrip = new List<string>();
        public List<byte> aCPAck = new List<byte>();
        public List<string> aCPName = new List<string>();

        public bool bResult = false;
        public byte nLocation = 0x00;
        public byte nHcack = 0x00;
        public string strRcmd = string.Empty;
        public string strMatId = string.Empty;
        public string strLotId = string.Empty;
        public string strPPID = string.Empty;
        public string strQTY = string.Empty;
        public string strErrorMessage = string.Empty;
        public string strTableLoc = string.Empty;
        public string strCarrierId = string.Empty;
        public string strToolId = string.Empty;
        public string strMgzId = string.Empty;
        public string strPortNo = string.Empty;
        public short i = 0;
        public uint nQty = 0;

        // 2021-06-03 lhs Start : 변수명 변경
        //// 2020 01 30 skpark DF값을 받을 변수 선언 ----------------- start
        //string strDF_PCB_MAX = "", strDF_PCB_AVG = "";                   
        //// -------------------------------------------------------- end
        public string strREF_THK_MAX = "";   // Eq에서 Host로 Upload한 값을 다시 받는 변수 (PCB or AF)
        public string strREF_THK_AVG = "";   // Eq에서 Host로 Upload한 값을 다시 받는 변수 (PCB or AF)
        public string strREF_PCB_THK_AVG = "";
        public string strREF_PCB_THK_MAX = "";
        public string strREF_TOP_THK_AVG = "";
        public string strREF_TOP_THK_MAX = "";
        public string strREF_BTM_THK_AVG = "";
        public string strREF_BTM_THK_MAX = "";
    }

    public class FTPSetting
    {
        public string strIP = "";                 // FTP서버 IP
        public string strID = "";                 // Login ID
        public string strPassWord = "";           // Login Password
        public int iPortNo = 0;                   // FTP서버 Port번호
        public string strFTP_Path = "";           // Upload경로
        public string strLocal_Path = "";         // Upload할 파일 경로
        public string strLocal_Backup_Path = "";  // Upload이후 파일이 백업될 경로
        public int iBackupStorageDate = 0;        // 백업파일 저장 기간
        public int iSpoolingDay = 0;              // 해당기간에 해당 하는 파일만 업로드
        public int iUploadInterval = 30;          // 업로드 시간간격 (초단위)

    }

    public class SLTFileInfo
    {
        public string Lot_No = "";               // 수신받은Lot_No
        public string DCC = "";                  // S14F2 DCC정보
        public string Operation_Code = "";       // S14F2 Operation_Code
        public string Strip_ID = "";             // StripID
        public string Strip_GUID = "";           // 프로그램내 관리되는 ID
        public string Strip_In_DateTime = "";    // Table에 안착한 시간
        public string Strip_Out_DateTime = "";   // Table에서 제거된 시간
        public string Wheel_ID = "";             // 가공할때 사용한 WheelID(BarcodeReadingID) WheelID/속성 ","로 구분
        public string Chuck_Table = "";          // 1이 left, 2는 Right, 최종작업한 테이블 번호)
        public string Position = "";             // 1로 고정
        public string First_Measure_Result = ""; // Grinding전 측정정보
        public string Final_Measure_Result = ""; // Grinding후 측정정보
    }

    public class SecsGemConfig
    {
        public string RMSPath = string.Empty;
        public bool UseMillimeter = false;             // 측정결과 mm사용여부 true : mm 사용  false : μm사용
        public bool UseRecipeFolder = false;           // 특정 Gem폴더 사용여부 true : 사용함(GEM폴더 사용) false : 사용안함(Device폴더 전체)
        public bool UseMatVerification = false;        // Dresser, Wheel Verify 사용 여부 true : 사용함 false : 사용안함
        public int nDefaultCtlStatus = 0;              // DefaultControlState 값에 따라 Remote, Local, Offline으로 시작함 
    }
    ///// <summary>
    ///// S2F31 DateTime
    ///// </summary>
    public struct SystemTime
    {
        public short wYear;
        public short wMonth;
        public short wDayOfWeek;
        public short wDay;
        public short wHour;
        public short wMinute;
        public short wSecond;
    }
    ///// <summary>
    ///// RCMD - pp select
    ///// </summary>
    public class HostMagazineInfo
    {
        public string sMagazineId = string.Empty;
        public string sLotId = string.Empty;
        public string sRecipeName = string.Empty;
        public int iPortNo = 0;
        public int iMagazineCount = 0;
        public int iUnitCount = 0;
        public bool bResult = false;
    }
}

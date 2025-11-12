using EZGemPlusCS;
using SwUtil;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;                   // for Debug
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static SW25.CLotManager;
using static SW25.GemEnum;

namespace SW25
{
    /// <summary>
    /// GemEnum => CEID, SVID 정의
    /// CSecsGem => Lib 와 Interface 
    ///          => Sequence 에서 호출
    /// View 필요 => Option 에서 설정 시 Auto Mode 호출 버튼 생성
    ///             : Tab 화면으로 구성 - Terminal 모드, 연결 상태, Host Interface 상태 , 개발자 Test 모드
    /// </summary>    

    public class CSecsGem : SingleTone<CSecsGem>
    {
        public CEZGemPlusLib mgem = new CEZGemPlusLib();
        public ECIDValue ECV = new ECIDValue();
        public GemData gemData = new GemData();
        public GemStatus gemStatus = new GemStatus();
        public GemEqStatus gemEqStatus = new GemEqStatus();
        public ManagerCarrier lotManager = new ManagerCarrier();
        public FTPSetting FTPSetting = new FTPSetting();
        public List<int> alarmList = new List<int>();
        public FormGEM formGEM;
        //public static FrmLotSummary frmLotSummary = new FrmLotSummary();
        string sMsgdata;// 로그 기록용 변수
        public SecsGemConfig gemConfig = new SecsGemConfig();

        private Thread _thread = null;
        public bool IsLoop = true;                  // Thread Loop flag
        private bool loginStatus = false;

        public int m_nLotOpenCount = 0;
        private static int nError_set_Flag;
        /// <summary>
        /// int Alarm Occur
        /// </summary>
        public int m_iAO = 0;

        /// <summary>
        /// int Alarm Reset
        /// </summary>
        public int m_iAR = 0;

        public string RecipePath = string.Empty;

        //public tDev tRcp;
        //public tDev tSRcp;

        private Dictionary<int, string> _lastSvidValues = new Dictionary<int, string>();
        // mck : [수정] SendMessage 사용
        #region SendMessage
        public Sender sender;
        public Receiver receiver;
        public BlockingCollection<DATA_SEND> queue;

        public class Receiver
        {
            private readonly BlockingCollection<DATA_SEND> _queue;
            private readonly CSecsGem _parent;

            public Receiver(BlockingCollection<DATA_SEND> queue, CSecsGem _cSecsGem)
            {
                _queue = queue;
                _parent = _cSecsGem;
            }

            public void ReceiveData()
            {
                foreach (var data in _queue.GetConsumingEnumerable())
                {
                    if (data.nType == ITEM_TYPE.SVID)
                    {
                        if (data.nFormat == ITEM_FORMAT.OBJ)
                        {
                            if (data.nID == (int)eSVID.Carrier_List_Read    || data.nID == (int)eSVID.Carrier_List_Validate
                             || data.nID == (int)eSVID.Carrier_List_Started || data.nID == (int)eSVID.Carrier_List_Complete
                             || data.nID == (int)eSVID.Carrier_List_Reject  || data.nID == (int)eSVID.Total_Carrier_List
                             || data.nID == (int)eSVID.Proceed_Carrier_List || data.nID == (int)eSVID.Current_Lot_List)
                            {
                                if (string.IsNullOrEmpty(data.strValue)) data.strValue = "";

                                if (data.strValue.Length < 1)
                                {
                                    _parent.mgem.CloseMsg(data.nID);
                                    _parent.mgem.OpenListItem(data.nID);
                                    _parent.mgem.CloseListItem(data.nID);
                                }
                                else
                                {
                                    _parent.mgem.CloseMsg(data.nID);
                                    _parent.mgem.OpenListItem(data.nID);
                                    string[] strCarrierList = data.strValue.Split(',');
                                    for (int j = 0; j < strCarrierList.Length; j++)
                                    {
                                        string strTemp = strCarrierList[j];
                                        _parent.mgem.AddAsciiItem(data.nID, strTemp, strTemp.Length);
                                    }
                                    _parent.mgem.CloseListItem(data.nID);
                                }
                            }
                            else if (data.nID == (int)eSVID.Carrier_Sg1_Work_Point          || data.nID == (int)eBSVID.Carrier_Sg1_Work_Point
                                  || data.nID == (int)eSVID.Carrier_Sg2_Work_Point          || data.nID == (int)eBSVID.Carrier_Sg2_Work_Point
                                  || data.nID == (int)eSVID.Left_Carrier_PCB_EMC_Work_Point || data.nID == (int)eBSVID.Left_Carrier_PCB_EMC_Work_Point
                                  || data.nID == (int)eSVID.Right_Carrier_PCB_EMC_Work_Point|| data.nID == (int)eBSVID.Right_Carrier_PCB_EMC_Work_Point)
                            {
                                _parent.SetCarrierWorkPoint(data.nID, data.pBeforeList, data.pAfterList);
                            }
                            else if (data.nID == (int)eSVID.Carrier_Sg1_Raw_Point       || data.nID == (int)eBSVID.Carrier_Sg1_Raw_Point
                                  || data.nID == (int)eSVID.Carrier_Sg2_Raw_Point       || data.nID == (int)eBSVID.Carrier_Sg2_Raw_Point
                                  || data.nID == (int)eSVID.Left_Carrier_EMC_Raw_Point  || data.nID == (int)eBSVID.Left_Carrier_EMC_Raw_Point
                                  || data.nID == (int)eSVID.Right_Carrier_EMC_Raw_Point || data.nID == (int)eBSVID.Right_Carrier_EMC_Raw_Point)
                            {
                                _parent.SetCarrierRawPoint(data.nID, data.pBeforeList, data.pAfterList);
                            }
                            else if (data.nID == (int)eBSVID.Carrier_Summary_Data)
                            {
                                _parent.SetCarrierSummaryData(data.nID, data.pstrList);
                            }
                            else if (data.nID == (int)eSVID.WHEEL_L_THICKNESS   || data.nID == (int)eBSVID.Wheel_Sg1_Thickness
                                  || data.nID == (int)eSVID.WHEEL_R_THICKNESS   || data.nID == (int)eBSVID.Wheel_Sg2_Thickness
                                  || data.nID == (int)eSVID.DRESS_L_THICKNESS   || data.nID == (int)eBSVID.Dress_Sg1_Thickness
                                  || data.nID == (int)eSVID.DRESS_R_THICKNESS   || data.nID == (int)eBSVID.Dress_Sg2_Thickness)
                            {
                                _parent.SetThicknessData(data.nID, data.pBeforeList, data.pAfterList);
                            }
                        }
                        else
                        {
                            _parent.mgem.SetSVIDValue(data.nID, data.strValue);
                        }
                    }
                    else if (data.nType == ITEM_TYPE.CEID)
                    {
                        _parent.mgem.SendEventReport(data.nID);
                    }
                    else if (data.nType == ITEM_TYPE.ALARMOCCUR)
                    {
                        _parent.SendAlarmSetReport(data.strValue);
                    }
                    else if (data.nType == ITEM_TYPE.ALARMRESET)
                    {
                        _parent.SendAlarmResetReport(data.strValue);
                    }
                }
            }
        }

        public class Sender
        {
            private readonly BlockingCollection<DATA_SEND> _queue;
            private readonly object _lock = new object();
            private bool _isCompleted = false;

            public Sender(BlockingCollection<DATA_SEND> queue)
            {
                _queue = queue;
            }

            public void SendData(DATA_SEND data)
            {
                lock (_lock)
                {
                    if (_isCompleted)
                        return;

                    try
                    {
                        _queue.Add(data);
                    }
                    catch (InvalidOperationException)
                    {
                        Console.WriteLine("❌ 이미 종료됨");
                    }
                }
            }

            public void Complete()
            {
                lock (_lock)
                {
                    if (!_isCompleted)
                    {
                        _queue.CompleteAdding();
                        _isCompleted = true;
                    }

                }
            }

        }

        [Serializable]
        public class DATA_SEND
        {
            public int nType = 0;
            public int nID = 0;
            public int nFormat = 0;
            public string strValue = "";
            public int nValue = 0;

            public List<string> pstrList = new List<string>();
            public List<int> pIntList = new List<int>();

            public List<string> pBeforeList = new List<string>();
            public List<string> pAfterList = new List<string>();
        }

        public void StopSender()
        {
            sender.Complete();
        }

        public void SendAlarmSet(string strALID)
        {
            DATA_SEND pData = new DATA_SEND();

            pData.nType = ITEM_TYPE.ALARMOCCUR;
            pData.strValue = strALID;

            sender.SendData(pData);
        }

        public void SendAlarmReset(string strALID)
        {
            DATA_SEND pData = new DATA_SEND();

            pData.nType = ITEM_TYPE.ALARMRESET;
            pData.strValue = strALID;

            sender.SendData(pData);
        }

        public void SetSVID(int iSVID, string sVal)
        {
            DATA_SEND pData = new DATA_SEND();

            pData.nType = ITEM_TYPE.SVID;

            if (iSVID == (int)eSVID.Carrier_List_Read     || iSVID == (int)eSVID.Carrier_List_Validate || iSVID == (int)eSVID.Carrier_List_Started
             || iSVID == (int)eSVID.Carrier_List_Complete || iSVID == (int)eSVID.Carrier_List_Reject   || iSVID == (int)eSVID.Total_Carrier_List
             || iSVID == (int)eSVID.Proceed_Carrier_List  || iSVID == (int)eSVID.Current_Lot_List)
                pData.nFormat = ITEM_FORMAT.OBJ;
            else
                pData.nFormat = 0;

            pData.nID = iSVID;
            pData.strValue = sVal;

            sender.SendData(pData);
        }

        public void SendCEID(int iCEID)
        {
            DATA_SEND pData = new DATA_SEND();

            pData.nType = ITEM_TYPE.CEID;
            pData.nID = iCEID;

            sender.SendData(pData);
        }

        public void CarrierWorkPoint(int nID, List<string> pBefore, List<string> pAfter)
        {
            DATA_SEND pData = new DATA_SEND();

            pData.nType = ITEM_TYPE.SVID;
            pData.nFormat = ITEM_FORMAT.OBJ;
            pData.nID = nID;

            for (int i = 0; i < pBefore.Count; i++)
            {
                pData.pBeforeList.Add(pBefore[i]);
            }

            for (int j = 0; j < pAfter.Count; j++)
            {
                pData.pAfterList.Add(pAfter[j]);
            }

            sender.SendData(pData);
        }

        public void CarrierRawPoint(int nID, List<string> pBefore, List<string> pAfter)
        {
            DATA_SEND pData = new DATA_SEND();

            pData.nType = ITEM_TYPE.SVID;
            pData.nFormat = ITEM_FORMAT.OBJ;
            pData.nID = nID;

            for (int i = 0; i < pBefore.Count; i++)
            {
                pData.pBeforeList.Add(pBefore[i]);
            }

            for (int j = 0; j < pAfter.Count; j++)
            {
                pData.pAfterList.Add(pAfter[j]);
            }

            sender.SendData(pData);
        }

        public void UnlaoderMgzStripSummary(int nID, List<string> pParamValue)
        {
            DATA_SEND pData = new DATA_SEND();

            pData.nType = ITEM_TYPE.SVID;
            pData.nFormat = ITEM_FORMAT.OBJ;
            pData.nID = nID;

            for (int i = 0; i < pParamValue.Count; i++)
            {
                pData.pstrList.Add(pParamValue[i]);
            }

            sender.SendData(pData);
        }

        public void ThicknessData(int nID, List<string> pBefore, List<string> pAfter)
        {
            DATA_SEND pData = new DATA_SEND();

            pData.nType = ITEM_TYPE.SVID;
            pData.nFormat = ITEM_FORMAT.OBJ;
            pData.nID = nID;

            for (int i = 0; i < pBefore.Count; i++)
            {
                pData.pBeforeList.Add(pBefore[i]);
            }

            for (int j = 0; j < pAfter.Count; j++)
            {
                pData.pAfterList.Add(pAfter[j]);
            }

            sender.SendData(pData);
        }

        public void SetCarrierWorkPoint(int nSVID, List<string> pBefore, List<string> pAfter)
        {
            string strMin = "", strMax = "", strAvr = "";

            mgem.CloseMsg(nSVID);
            mgem.OpenListItem(nSVID);
            {
                mgem.OpenListItem(nSVID);
                {
                    for (int i = 0; i < pBefore.Count; i++)
                    {
                        if      (i == 0)
                            strMin = pBefore[i];
                        else if (i == 1)
                            strMax = pBefore[i];
                        else if (i == 2)
                            strAvr = pBefore[i];

                        if (float.TryParse(pBefore[i], out float value))
                            mgem.AddF4Item(nSVID, value);
                        else
                        {
                            mgem.AddF4Item(nSVID, 0f);
                            //LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "CarrierWorkPoint Before 값이 없음");
                        }
                    }
                }
                mgem.CloseListItem(nSVID);
                mgem.OpenListItem(nSVID);
                {
                    for (int i = 0; i < pAfter.Count; i++)
                    {
                        if      (i == 0)
                            strMin = pAfter[i];
                        else if (i == 1)
                            strMax = pAfter[i];
                        else if (i == 2)
                            strAvr = pAfter[i];

                        if (float.TryParse(pAfter[i], out float value))
                            mgem.AddF4Item(nSVID, value);
                        else
                        {
                            mgem.AddF4Item(nSVID, 0f);
                            //LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "CarrierWorkPoint After 값이 없음");
                        }
                    }
                }
                mgem.CloseListItem(nSVID);
            }
            mgem.CloseListItem(nSVID);
        }

        public void SetCarrierRawPoint(int nSVID, List<string> pBefore, List<string> pAfter)
        {
            mgem.CloseMsg(nSVID);
            mgem.OpenListItem(nSVID);
            {
                mgem.OpenListItem(nSVID);
                {
                    for (int i = 0; i < pBefore.Count; i++)
                    {
                        if (float.TryParse(pBefore[i], out float value))// before 
                            mgem.AddF4Item(nSVID, value);
                        else
                        {
                            mgem.AddF4Item(nSVID, 0f);
                            //LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "CarrierRawPoint Before 값이 없음");
                        }
                    }
                }
                mgem.CloseListItem(nSVID);
                mgem.OpenListItem(nSVID);
                {
                    for (int i = 0; i < pAfter.Count; i++)
                    {
                        if (float.TryParse(pAfter[i], out float value))// after 
                            mgem.AddF4Item(nSVID, value);
                        else
                        {
                            mgem.AddF4Item(nSVID, 0f);
                            //LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "CarrierRawPoint After 값이 없음");
                        }
                    }
                }
                mgem.CloseListItem(nSVID);
            }
            mgem.CloseListItem(nSVID);
        }

        public void SetCarrierSummaryData(int nSVID, List<string> pParmaValue)
        {
            mgem.CloseMsg(nSVID);
            mgem.OpenListItem(nSVID);
            for (int i = 0; i < pParmaValue.Count; i++)
            {
                mgem.OpenListItem(nSVID);
                string[] strList = pParmaValue[i].Split(',');
                for (int j = 0; j < strList.Length; j++)
                {
                    string strTemp = strList[j];
                    mgem.AddAsciiItem(nSVID, strTemp, strTemp.Length);
                }
                mgem.CloseListItem(nSVID);
            }
            mgem.CloseListItem(nSVID);
        }

        public void SetThicknessData(int nSVID, List<string> pBefore, List<string> pAfter)
        {
            mgem.CloseMsg(nSVID);
            mgem.OpenListItem(nSVID);
            {
                mgem.OpenListItem(nSVID);
                {
                    for (int i = 0; i < pBefore.Count; i++)
                    {
                        if (float.TryParse(pBefore[i], out float value))// before 
                            mgem.AddF4Item(nSVID, value);
                        else
                        {
                            mgem.AddF4Item(nSVID, 0f);
                            //LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "ThicknessData Before 값이 없음");
                        }
                    }
                }
                mgem.CloseListItem(nSVID);
                mgem.OpenListItem(nSVID);
                {
                    for (int i = 0; i < pAfter.Count; i++)
                    {
                        if (float.TryParse(pAfter[i], out float value))// after 
                            mgem.AddF4Item(nSVID, value);
                        else
                        {
                            mgem.AddF4Item(nSVID, 0f);
                            //LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "ThicknessData After 값이 없음");
                        }
                    }
                }
                mgem.CloseListItem(nSVID);
            }
            mgem.CloseListItem(nSVID);
        }
        #endregion

        private CSecsGem()
        {
            try
            {
                Initialization_GEM();
                //Start_GEM();
                //_StartThread();
                formGEM = new FormGEM(this);
                //formGEM.Show();
            }
            catch (Exception ex)
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, ex.ToString());
            }
        }
        /// <summary>
        /// Secs/Gem 초기화
        /// </summary>
        public void Initialization_GEM()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "GEM_Initial_Load()");
            //내부 이벤트를 받아옴
            mgem.OnEZGemEvent += new ON_EZGEM_EVENT(OnEventReceived);

            //Host로 부터 받은 메세지를 전달
            mgem.OnEZGemMsg += new ON_EZGEM_MSG(OnMsgReceived);

            Load_Configuration();
            LastLoad();
            _StartThread();
            Data.SecsGem_Data.qTerminal_Msg = new Queue<string>();
            Data.SecsGem_Data.qEvtQueue = new Queue<object>();

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "GEM_Initial_Load() Data.Opt.bSecsUse = true End  !!");

            //tRcp = new tDev();
            //tSRcp = new tDev();

            queue = new BlockingCollection<DATA_SEND>();
            sender = new Sender(queue);
            receiver = new Receiver(queue, this);

            Thread receiverThread = new Thread(receiver.ReceiveData);
            receiverThread.Start();
        }
        public void Stop()
        {
            Stop_GEM();
            _StopThread();
        }
        public bool _StartThread()
        {
            if (_thread != null)
                return false;

            _thread = new Thread(new ThreadStart(TimerFunction));
            _thread.Start();

            return true;
        }
        public bool _StopThread()
        {
            if (_thread != null)
            {
                _thread.Abort();
                _thread = null;
            }
            else
                return false;

            return true;
        }
        #region Initialization
        #region ALID
        /// <summary>
        /// Alarm Config불러오기 및 Alarm Initialization
        /// </summary>
        public void Add_ALID()
        {
            //string sP = GV.PATH_START + "ALARM.txt";

            //// cboALID.Items.Clear();

            //using (FileStream fs = new FileStream(sP, FileMode.Open, FileAccess.Read, FileShare.Read))
            //{
            //    using (StreamReader sr = new StreamReader(fs))
            //    {
            //        while (sr.Peek() > -1)
            //        {
            //            string input = sr.ReadLine();
            //            char[] Separators = new char[] { '\t' };
            //            string[] SplitNum = input.Split(Separators, StringSplitOptions.RemoveEmptyEntries);

            //            mgem.AddALID(int.Parse(SplitNum[0]), SplitNum[2], SplitNum[1]);    // ALID, ptr, strALCD
            //            alarmList.Add(int.Parse(SplitNum[0]));                                                // cboALID.Items.Add(int.Parse(SplitNum[0]));
            //        }

            //        //if (cboALID.Items.Count > -1)
            //        //{ cboALID.SelectedIndex = 0; }

            //        sr.Close();
            //    }
            //    fs.Close();
            //}

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Add_ALID()");

            string strPath = Paths.BASE;
            string _path = strPath + "Error\\" + "err.csv";

            int nNum = 0;
            string strName = "";

            if (!File.Exists(_path))
            {
                return;
            }

            using (StreamReader reader = new StreamReader(_path))
            {
                string all = reader.ReadToEnd();
                string[] arrAll = all.Replace("\r", "").Split("\n".ToCharArray());

                foreach (string val in arrAll)
                {
                    string[] arrVal = val.ToString().Split(',');
                    if (arrVal[0].Contains("#"))
                    {
                        // 주석 문구
                        continue;
                    }
                    else if (arrVal.Length > 2)
                    {
                        EErr err;
                        if (Enum.TryParse(arrVal[0], out err))
                        {
                            //0,    1,   2
                            //Code,Name,Note

                            nNum = (int)err;
                            strName = arrVal[1];

                            if (nNum > 0)
                            {
                                mgem.AddALID(nNum, strName, "6");       // ALID, ptr, strALCD
                                alarmList.Add(nNum);                    // cboALID.Items.Add(int.Parse(SplitNum[0]));
                            }
                        }
                    }
                }
            }
        }
        #endregion ALID

        #region CEID
        /// <summary>
        /// CEID Initialization
        /// </summary>MO
        public void Add_CEID()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Add_CEID()");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Control_State_Change),     string.Format("{0} {1}", GemEnum.eCEID.Control_State_Change.ToString(),     Convert.ToInt32(GemEnum.eCEID.Control_State_Change)),     "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Process_State_Change),     string.Format("{0} {1}", GemEnum.eCEID.Process_State_Change.ToString(),     Convert.ToInt32(GemEnum.eCEID.Process_State_Change)),     "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Remote_Paused),            string.Format("{0} {1}", GemEnum.eCEID.Remote_Paused.ToString(),            Convert.ToInt32(GemEnum.eCEID.Remote_Paused)),            "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Remote_Resume),            string.Format("{0} {1}", GemEnum.eCEID.Remote_Resume.ToString(),            Convert.ToInt32(GemEnum.eCEID.Remote_Resume)),            "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Machine_Start),            string.Format("{0} {1}", GemEnum.eCEID.Machine_Start.ToString(),            Convert.ToInt32(GemEnum.eCEID.Machine_Start)),            "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Recipe_Created),           string.Format("{0} {1}", GemEnum.eCEID.Recipe_Created.ToString(),           Convert.ToInt32(GemEnum.eCEID.Recipe_Created)),           "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Recipe_Loaded),            string.Format("{0} {1}", GemEnum.eCEID.Recipe_Loaded.ToString(),            Convert.ToInt32(GemEnum.eCEID.Recipe_Loaded)),            "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Recipe_Parameter_Changed), string.Format("{0} {1}", GemEnum.eCEID.Recipe_Parameter_Changed.ToString(), Convert.ToInt32(GemEnum.eCEID.Recipe_Parameter_Changed)), "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Recipe_Deleted),           string.Format("{0} {1}", GemEnum.eCEID.Recipe_Deleted.ToString(),           Convert.ToInt32(GemEnum.eCEID.Recipe_Deleted)),           "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Lot_Verify_Request),       string.Format("{0} {1}", GemEnum.eCEID.Lot_Verify_Request.ToString(),       Convert.ToInt32(GemEnum.eCEID.Lot_Verify_Request)),       "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Lot_Verified),             string.Format("{0} {1}", GemEnum.eCEID.Lot_Verified.ToString(),             Convert.ToInt32(GemEnum.eCEID.Lot_Verified)),             "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Lot_Started),              string.Format("{0} {1}", GemEnum.eCEID.Lot_Started.ToString(),              Convert.ToInt32(GemEnum.eCEID.Lot_Started)),              "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Lot_Ended),                string.Format("{0} {1}", GemEnum.eCEID.Lot_Ended.ToString(),                Convert.ToInt32(GemEnum.eCEID.Lot_Ended)),                "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Lot_Changed),              string.Format("{0} {1}", GemEnum.eCEID.Lot_Changed.ToString(),              Convert.ToInt32(GemEnum.eCEID.Lot_Changed)),              "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Carrier_Verify_Request),   string.Format("{0} {1}", GemEnum.eCEID.Carrier_Verify_Request.ToString(),   Convert.ToInt32(GemEnum.eCEID.Carrier_Verify_Request)),   "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Carrier_Verified),         string.Format("{0} {1}", GemEnum.eCEID.Carrier_Verified.ToString(),         Convert.ToInt32(GemEnum.eCEID.Carrier_Verified)),         "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Carrier_Started),          string.Format("{0} {1}", GemEnum.eCEID.Carrier_Started.ToString(),          Convert.ToInt32(GemEnum.eCEID.Carrier_Started)),          "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Carrier_Ended),            string.Format("{0} {1}", GemEnum.eCEID.Carrier_Ended.ToString(),            Convert.ToInt32(GemEnum.eCEID.Carrier_Ended)),            "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Carrier_Unloaded),         string.Format("{0} {1}", GemEnum.eCEID.Carrier_Unloaded.ToString(),         Convert.ToInt32(GemEnum.eCEID.Carrier_Unloaded)),         "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Carrier_Summary_Uploaded), string.Format("{0} {1}", GemEnum.eCEID.Carrier_Summary_Uploaded.ToString(), Convert.ToInt32(GemEnum.eCEID.Carrier_Summary_Uploaded)), "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Carrier_Grind_Finished),   string.Format("{0} {1}", GemEnum.eCEID.Carrier_Grind_Finished.ToString(),   Convert.ToInt32(GemEnum.eCEID.Carrier_Grind_Finished)),   "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Magazine_Verify_Request),  string.Format("{0} {1}", GemEnum.eCEID.Magazine_Verify_Request.ToString(),  Convert.ToInt32(GemEnum.eCEID.Magazine_Verify_Request)),  "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Magazine_Verified),        string.Format("{0} {1}", GemEnum.eCEID.Magazine_Verified.ToString(),        Convert.ToInt32(GemEnum.eCEID.Magazine_Verified)),        "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Magazine_Started),         string.Format("{0} {1}", GemEnum.eCEID.Magazine_Started.ToString(),         Convert.ToInt32(GemEnum.eCEID.Magazine_Started)),         "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Magazine_Ended),           string.Format("{0} {1}", GemEnum.eCEID.Magazine_Ended.ToString(),           Convert.ToInt32(GemEnum.eCEID.Magazine_Ended)),           "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Material_Verify_Request),  string.Format("{0} {1}", GemEnum.eCEID.Material_Verify_Request.ToString(),  Convert.ToInt32(GemEnum.eCEID.Material_Verify_Request)),  "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Material_Verified),        string.Format("{0} {1}", GemEnum.eCEID.Material_Verified.ToString(),        Convert.ToInt32(GemEnum.eCEID.Material_Verified)),        "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Material_Changed),         string.Format("{0} {1}", GemEnum.eCEID.Material_Changed.ToString(),         Convert.ToInt32(GemEnum.eCEID.Material_Changed)),         "");

            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Tool_Verify_Request),      string.Format("{0} {1}", GemEnum.eCEID.Tool_Verify_Request.ToString(),      Convert.ToInt32(GemEnum.eCEID.Tool_Verify_Request)),      "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Tool_Verified),            string.Format("{0} {1}", GemEnum.eCEID.Tool_Verified.ToString(),            Convert.ToInt32(GemEnum.eCEID.Tool_Verified)),            "");
            mgem.AddCEID(Convert.ToInt32(GemEnum.eCEID.Tool_Changed),             string.Format("{0} {1}", GemEnum.eCEID.Tool_Changed.ToString(),             Convert.ToInt32(GemEnum.eCEID.Tool_Changed)),             "");
        }
        #endregion CEID

        #region ECID
        /// <summary>
        /// ECID Initialization
        /// </summary>
        public void Add_ECID()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Add_ECID()");
            mgem.AddECID(   Convert.ToInt32(GemEnum.eECID.T3_Timeout), GemEnum.eECID.T3_Timeout.ToString(), GEM.sSECOND, GEM.sU1);
            mgem.SetECRange(Convert.ToInt32(GemEnum.eECID.T3_Timeout), GEM.s1, GEM.s255);
            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T3_Timeout), ECV.m_nT3.ToString());

            mgem.AddECID(   Convert.ToInt32(GemEnum.eECID.T5_Timeout), GemEnum.eECID.T5_Timeout.ToString(), GEM.sSECOND, GEM.sU1);
            mgem.SetECRange(Convert.ToInt32(GemEnum.eECID.T5_Timeout), GEM.s1, GEM.s255);
            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T5_Timeout), ECV.m_nT5.ToString());

            mgem.AddECID(   Convert.ToInt32(GemEnum.eECID.T6_Timeout), GemEnum.eECID.T6_Timeout.ToString(), GEM.sSECOND, GEM.sU1);
            mgem.SetECRange(Convert.ToInt32(GemEnum.eECID.T6_Timeout), GEM.s1, GEM.s255);
            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T6_Timeout), ECV.m_nT6.ToString());

            mgem.AddECID(   Convert.ToInt32(GemEnum.eECID.T7_Timeout), GemEnum.eECID.T7_Timeout.ToString(), GEM.sSECOND, GEM.sU1);
            mgem.SetECRange(Convert.ToInt32(GemEnum.eECID.T7_Timeout), GEM.s1, GEM.s255);
            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T7_Timeout), ECV.m_nT7.ToString());

            mgem.AddECID(   Convert.ToInt32(GemEnum.eECID.T8_Timeout), GemEnum.eECID.T8_Timeout.ToString(), GEM.sSECOND, GEM.sU1);
            mgem.SetECRange(Convert.ToInt32(GemEnum.eECID.T8_Timeout), GEM.s1, GEM.s255);
            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T8_Timeout), ECV.m_nT8.ToString());

            mgem.AddECID(   Convert.ToInt32(GemEnum.eECID.Communication_Establish_Timeout), GemEnum.eECID.Communication_Establish_Timeout.ToString(), GEM.sSECOND, GEM.sU2);
            mgem.SetECRange(Convert.ToInt32(GemEnum.eECID.Communication_Establish_Timeout), GEM.s0, GEM.s9999);
            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.Communication_Establish_Timeout), ECV.m_nCommReqeustTimeout.ToString());

        }
        #endregion ECID

        #region SVID
        /// <summary>
        /// SVID Initialization
        /// </summary>
        public void Add_SVID()
        {
            // SVID를 gem dll에 등록한다.
            // ID , ID's Name , ID's Format( A , U1 , U2 , U4 , I1 , I2 , I4 , F4 , B , BOOL ..) , UNIT
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Add_SVID()");

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Clock),                   GemEnum.eSVID.Clock.ToString(),                    GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.EQ_ID),                   GemEnum.eSVID.EQ_ID.ToString(),                    GEM.sU1.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Previous_Control_State),  GemEnum.eSVID.Previous_Control_State.ToString(),   GEM.sU1.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_Control_State),   GemEnum.eSVID.Current_Control_State.ToString(),    GEM.sU1.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Previous_Process_Status), GemEnum.eSVID.Previous_Process_Status.ToString(),  GEM.sU1.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_Process_Status),  GemEnum.eSVID.Current_Process_Status.ToString(),   GEM.sU1.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_PPID),            GemEnum.eSVID.Current_PPID.ToString(),             GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.PPID),                    GemEnum.eSVID.PPID.ToString(),                     GEM.sA.ToString(),      string.Empty);


            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_Lot_List),        GemEnum.eSVID.Current_Lot_List.ToString(),         GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_Lot_ID),          GemEnum.eSVID.Current_Lot_ID.ToString(),           GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Lot_ID),                  GemEnum.eSVID.Lot_ID.ToString(),                   GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Lot_Started_Time),        GemEnum.eSVID.Lot_Started_Time.ToString(),         GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Lot_Ended_Time),          GemEnum.eSVID.Lot_Ended_Time.ToString(),           GEM.sA.ToString(),      string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Total_Carrier_List),      GemEnum.eSVID.Total_Carrier_List.ToString(),       GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Proceed_Carrier_List),    GemEnum.eSVID.Proceed_Carrier_List.ToString(),     GEM.sObject.ToString(), string.Empty);

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Total_Carrier_List));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Total_Carrier_List));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Total_Carrier_List));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Proceed_Carrier_List));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Proceed_Carrier_List));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Proceed_Carrier_List));

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Total_Unit_Count),        GemEnum.eSVID.Total_Unit_Count.ToString(),         GEM.sU4.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Proceed_Unit_Count),      GemEnum.eSVID.Proceed_Unit_Count.ToString(),       GEM.sU4.ToString(),     string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read),       GemEnum.eSVID.Carrier_List_Read.ToString(),        GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate),   GemEnum.eSVID.Carrier_List_Validate.ToString(),    GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started),    GemEnum.eSVID.Carrier_List_Started.ToString(),     GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete),   GemEnum.eSVID.Carrier_List_Complete.ToString(),    GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject),     GemEnum.eSVID.Carrier_List_Reject.ToString(),      GEM.sObject.ToString(), string.Empty);

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Current_Lot_List));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Current_Lot_List));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Current_Lot_List));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject));

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Grind_Mode),              GemEnum.eSVID.Grind_Mode.ToString(),               GEM.sU4.ToString(),     string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_ID),              GemEnum.eSVID.Carrier_ID.ToString(),               GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_Started_Time),    GemEnum.eSVID.Carrier_Started_Time.ToString(),     GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_Ended_Time),      GemEnum.eSVID.Carrier_Ended_Time.ToString(),       GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_Map),             GemEnum.eSVID.Carrier_Map.ToString(),              GEM.sA.ToString(),      string.Empty);

            #region Measure Point
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Work_Point),  GemEnum.eSVID.Carrier_Sg1_Work_Point.ToString(),   GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Raw_Point),   GemEnum.eSVID.Carrier_Sg1_Raw_Point.ToString(),    GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Work_Point),  GemEnum.eSVID.Carrier_Sg2_Work_Point.ToString(),   GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Raw_Point),   GemEnum.eSVID.Carrier_Sg2_Raw_Point.ToString(),    GEM.sObject.ToString(), string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Carrier_Current_Read_ID), GemEnum.eSVID.Carrier_Current_Read_ID.ToString(),  GEM.sA.ToString(),      string.Empty);
            #endregion

            #region Spindle & Dress Count Data
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Left_Max_Spindle_Load),          GemEnum.eSVID.Left_Max_Spindle_Load.ToString(),         GEM.sA.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Right_Max_Spindle_Load),         GemEnum.eSVID.Right_Max_Spindle_Load.ToString(),        GEM.sA.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Left_Dress_After_Strip_count),   GemEnum.eSVID.Left_Dress_After_Strip_count.ToString(),  GEM.sA.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Right_Dress_After_Strip_count),  GemEnum.eSVID.Right_Dress_After_Strip_count.ToString(), GEM.sA.ToString(), string.Empty);
            #endregion

            #region 
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Left_Carrier_PCB_EMC_Work_Point),    GemEnum.eSVID.Left_Carrier_PCB_EMC_Work_Point.ToString(),   GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Left_Carrier_EMC_Raw_Point),         GemEnum.eSVID.Left_Carrier_EMC_Raw_Point.ToString(),        GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Right_Carrier_PCB_EMC_Work_Point),   GemEnum.eSVID.Right_Carrier_PCB_EMC_Work_Point.ToString(),  GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Right_Carrier_EMC_Raw_Point),        GemEnum.eSVID.Right_Carrier_EMC_Raw_Point.ToString(),       GEM.sObject.ToString(), string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Left_Carrier_Work_Point_TTV),        GemEnum.eSVID.Left_Carrier_Work_Point_TTV.ToString(),       GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Right_Carrier_Work_Point_TTV),       GemEnum.eSVID.Right_Carrier_Work_Point_TTV.ToString(),      GEM.sA.ToString(),      string.Empty);
            #endregion

            #region Wheel & Dress 두께 20200731
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.WHEEL_L_THICKNESS),       GemEnum.eSVID.WHEEL_L_THICKNESS.ToString(),        GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.WHEEL_R_THICKNESS),       GemEnum.eSVID.WHEEL_R_THICKNESS.ToString(),        GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.DRESS_L_THICKNESS),       GemEnum.eSVID.DRESS_L_THICKNESS.ToString(),        GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.DRESS_R_THICKNESS),       GemEnum.eSVID.DRESS_R_THICKNESS.ToString(),        GEM.sObject.ToString(), string.Empty);
            #endregion

            #region Measure Point
            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Work_Point));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Work_Point));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Work_Point));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Raw_Point));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Raw_Point));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Raw_Point));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Work_Point));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Work_Point));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Work_Point));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Raw_Point));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Raw_Point));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Raw_Point));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Left_Carrier_PCB_EMC_Work_Point));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Left_Carrier_PCB_EMC_Work_Point));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Left_Carrier_PCB_EMC_Work_Point));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Left_Carrier_EMC_Raw_Point));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Left_Carrier_EMC_Raw_Point));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Left_Carrier_EMC_Raw_Point));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Right_Carrier_PCB_EMC_Work_Point));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Right_Carrier_PCB_EMC_Work_Point));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Right_Carrier_PCB_EMC_Work_Point));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Right_Carrier_EMC_Raw_Point));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Right_Carrier_EMC_Raw_Point));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Right_Carrier_EMC_Raw_Point));
            #endregion

            #region Wheel & Dress 두께 20200731
            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.WHEEL_L_THICKNESS));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.WHEEL_L_THICKNESS));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.WHEEL_L_THICKNESS));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.WHEEL_R_THICKNESS));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.WHEEL_R_THICKNESS));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.WHEEL_R_THICKNESS));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.DRESS_L_THICKNESS));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.DRESS_L_THICKNESS));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.DRESS_L_THICKNESS));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.DRESS_R_THICKNESS));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.DRESS_R_THICKNESS));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.DRESS_R_THICKNESS));
            #endregion

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Magazine_ID),             GemEnum.eSVID.Magazine_ID.ToString(),              GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.MGZ_Slot_Number),         GemEnum.eSVID.MGZ_Slot_Number.ToString(),          GEM.sU1.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.MGZ_Carrier_List),        GemEnum.eSVID.MGZ_Carrier_List.ToString(),         GEM.sObject.ToString(), string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.MGZ_Port_Number),         GemEnum.eSVID.MGZ_Port_Number.ToString(),          GEM.sU1.ToString(),     string.Empty);

            // 2021.07.23 lhs Start : SCK+용 SVID 추가
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Top_Thickness_Average),   GemEnum.eSVID.Top_Thickness_Average.ToString(),    GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Top_Thickness_Max),       GemEnum.eSVID.Top_Thickness_Max.ToString(),        GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Bottom_Thickness_Average),GemEnum.eSVID.Bottom_Thickness_Average.ToString(), GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Bottom_Thickness_Max),    GemEnum.eSVID.Bottom_Thickness_Max.ToString(),     GEM.sA.ToString(),      string.Empty);
            // 2021.07.23 lhs End : SCK+용 SVID 추가

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.MGZ_Carrier_List));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.MGZ_Carrier_List));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.MGZ_Carrier_List));

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_MATL1_ID), GemEnum.eSVID.Current_Loaded_MATL1_ID.ToString(),  GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_MATL2_ID), GemEnum.eSVID.Current_Loaded_MATL2_ID.ToString(),  GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.MATL1_ID),                GemEnum.eSVID.MATL1_ID.ToString(),                 GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.MATL2_ID),                GemEnum.eSVID.MATL2_ID.ToString(),                 GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.MATL_Loc),                GemEnum.eSVID.MATL_Loc.ToString(),                 GEM.sU1.ToString(),     string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_Tool_1_ID),GemEnum.eSVID.Current_Loaded_Tool_1_ID.ToString(), GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_Tool_2_ID),GemEnum.eSVID.Current_Loaded_Tool_2_ID.ToString(), GEM.sA.ToString(),      string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg1_ID),            GemEnum.eSVID.Wheel_Sg1_ID.ToString(),             GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg2_ID),            GemEnum.eSVID.Wheel_Sg2_ID.ToString(),             GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Tool_Sg1_ID),             GemEnum.eSVID.Tool_Sg1_ID.ToString(),              GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Tool_Sg2_ID),             GemEnum.eSVID.Tool_Sg2_ID.ToString(),              GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Tool_L_Serial_Num),       GemEnum.eSVID.Tool_L_Serial_Num.ToString(),        GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Tool_R_Serial_Num),       GemEnum.eSVID.Tool_R_Serial_Num.ToString(),        GEM.sA.ToString(),      string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Tool_Loc),                GemEnum.eSVID.Tool_Loc.ToString(),                 GEM.sU1.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Table_Location),          GemEnum.eSVID.Table_Location.ToString(),           GEM.sU1.ToString(),     string.Empty);

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.DI_Water_Temp),           GemEnum.eSVID.DI_Water_Temp.ToString(),            GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Sg1_Vaccum_Level_Max),    GemEnum.eSVID.Sg1_Vaccum_Level_Max.ToString(),     GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.Sg2_Vaccum_Level_Max),    GemEnum.eSVID.Sg2_Vaccum_Level_Max.ToString(),     GEM.sA.ToString(),      string.Empty);

            mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Process_Status), GemEnum.eProcStatus.Idle.ToString());

            //2019 10 24 skpark
            // 프로그램 시작시 화면의 정의된 Tool Id , Material Id , PPID(deviceId) 를 svid에 세팅해야 함.
            // 아래 내용을 저장해야 함. string.Empty 대신에 값을 넣어 줘야 함.
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_MATL1_ID), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[0]);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_MATL2_ID), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[1]);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_Tool_1_ID), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Name[0]);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_Tool_2_ID), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Name[1]);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg1_ID), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Name[0]);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg2_ID), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Name[1]);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_L_Serial_Num), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Serial_Num[0]);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_R_Serial_Num), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Serial_Num[1]);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PPID), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Recipe_Name);
            //mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_PPID), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Recipe_Name);
            // 2020 02 05 LCY

            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.DF_Data_PCB_Avg),         GemEnum.eSVID.DF_Data_PCB_Avg.ToString(),          GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.DF_Data_PCB_Max),         GemEnum.eSVID.DF_Data_PCB_Max.ToString(),          GEM.sA.ToString(),      string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.PCB_TopBtm_Use_Mode),     GemEnum.eSVID.PCB_TopBtm_Use_Mode.ToString(),      GEM.sU1.ToString(),     string.Empty);
            mgem.AddSVID(Convert.ToInt32(GemEnum.eSVID.PCB_ORIENT_VALUE),        GemEnum.eSVID.PCB_ORIENT_VALUE.ToString(),         GEM.sU1.ToString(),     string.Empty);
        }
        #endregion SVID

        /// <summary>
        /// Config파일 Load (ECID)
        /// </summary>
        public void Load_Configuration()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Load_Configuration()");
            string sVal = string.Empty;

            IniFile ini = new IniFile();
            ini.Load(FilePath.ConfigurationPath);

            sVal = ini[Constants.sHSMS_HSMS][Constants.sHSMS_Port].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nPort = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_HSMS][Constants.sHSMS_DeviceID].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nDeviceID = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_HSMS][Constants.sHSMS_T3].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nT3 = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_HSMS][Constants.sHSMS_T5].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nT5 = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_HSMS][Constants.sHSMS_T6].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nT6 = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_HSMS][Constants.sHSMS_T7].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nT7 = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_HSMS][Constants.sHSMS_T8].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nT8 = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_HSMS][Constants.sHSMS_Passive].ToString();
            if (sVal == "1")
            { ECV.m_bPassive = true; }
            else
            { ECV.m_bPassive = false; }

            sVal = ini[Constants.sHSMS_GEM][Constants.sHSMS_LinkTest].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nLinkTestInterval = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_GEM][Constants.sHSMS_RequestTimeout].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_nCommReqeustTimeout = uint.Parse(sVal); }

            sVal = ini[Constants.sHSMS_GEM][Constants.sHSMS_MDLN].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_szModelName = sVal; }

            sVal = ini[Constants.sHSMS_GEM][Constants.sHSMS_Softrev].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { ECV.m_szSoftRev = sVal; }

            sVal = ini[Constants.sHSMS_GEM][Constants.sHSMS_DefaultControl].ToString();
            if (!string.IsNullOrEmpty(sVal))
            {
                if (sVal == "Remote" || sVal == "REMOTE")
                    gemConfig.nDefaultCtlStatus = Convert.ToInt32(GemEnum.eControlStatus.Remote);
                else if (sVal == "Local" || sVal == "LOCAL")
                    gemConfig.nDefaultCtlStatus = Convert.ToInt32(GemEnum.eControlStatus.Local);
                else
                    gemConfig.nDefaultCtlStatus = Convert.ToInt32(GemEnum.eControlStatus.Offline);
            }

            sVal = ini[FTP.sFTP][FTP.IP].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.strIP = sVal; }

            sVal = ini[FTP.sFTP][FTP.ID].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.strID = sVal; }

            sVal = ini[FTP.sFTP][FTP.PW].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.strPassWord = sVal; }

            sVal = ini[FTP.sFTP][FTP.PORTNO].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.iPortNo = int.Parse(sVal); }

            sVal = ini[FTP.sFTP][FTP.FTP_PATH].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.strFTP_Path = sVal; }

            sVal = ini[FTP.sFTP][FTP.LOCAL_PATH].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.strLocal_Path = sVal; }

            sVal = ini[FTP.sFTP][FTP.LOCAL_BACKUP_PATH].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.strLocal_Backup_Path = sVal; }

            sVal = ini[FTP.sFTP][FTP.STORAGEDATE].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.iBackupStorageDate = int.Parse(sVal); }

            sVal = ini[FTP.sFTP][FTP.SPOOLINGDAY].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.iSpoolingDay = int.Parse(sVal); }

            sVal = ini[FTP.sFTP][FTP.UPLOADINTERVAL].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { FTPSetting.iUploadInterval = int.Parse(sVal); }

            sVal = ini[Config.sConfig][Config.RMSPath].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { gemConfig.RMSPath = sVal; }

            sVal = ini[Config.sConfig][Config.UseMillimeter].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { gemConfig.UseMillimeter = bool.Parse(sVal); }

            sVal = ini[Config.sConfig][Config.UseRecipeFolder].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { gemConfig.UseRecipeFolder = bool.Parse(sVal); }

            sVal = ini[Config.sConfig][Config.UseMatVerification].ToString();
            if (!string.IsNullOrEmpty(sVal))
            { gemConfig.UseMatVerification = bool.Parse(sVal); }


        }
        /// <summary>
        /// ECID Initilization
        /// </summary>
        public void Set_EqConstants()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Set_EqConstants()");

            mgem.Port = (short)ECV.m_nPort;
            mgem.DeviceID = (short)ECV.m_nDeviceID;
            mgem.PassiveMode = (ECV.m_bPassive == true) ? (short)1 : (short)0;
            mgem.LinkTestInterval = (short)ECV.m_nLinkTestInterval;
            mgem.T3 = (short)ECV.m_nT3;
            mgem.T5 = (short)ECV.m_nT5;
            mgem.T6 = (short)ECV.m_nT6;
            mgem.T7 = (short)ECV.m_nT7;
            mgem.T8 = (short)ECV.m_nT8;
            mgem.CommRequest = (short)ECV.m_nCommReqeustTimeout;
        }
        /// <summary>
        /// ezGem Initilization
        /// </summary>
        public void Start_GEM()
        {
            //    if (nLoad_flag == 0) nLoad_flag = 1;
            //    else { return; }
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Start_GEM()");

            mgem.DeviceID = 0;    //default = 0
            mgem.PassiveMode = 1;    //default = 1    active mode
            mgem.T3 = 30;   //wait interval time for response
            mgem.T5 = 30;   //wait interval time for reconnected
            mgem.T6 = 30;   //wait interval time for control message
            mgem.T7 = 30;   //wait interval time for between connected, selected
            mgem.T8 = 30;   //multi message accepted time
            mgem.Port = 5000; //default = 5000
            mgem.RetryCount = 0;    //default = 0
            mgem.LinkTestInterval = 0;   //default = 30    sec
            mgem.CommRequest = 2;    //interval time between selected    S1F13w
            mgem.SetIP(string.Format("127.0.0.1"));        //default = 127.0.0.1
            mgem.SetLogFile(string.Format("{0}{1}\\GEM.log", @"D:\Log\SG2000SP\", "SECSGEM"));     //default 
            mgem.SetFormatFile(string.Format("FORMAT.SML"));       //
            mgem.SetFormatCheck(true);
            mgem.WriteUserLog(string.Format("{0} C# 전용 EZGEM DLL 버전 구동 시작", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss fff")));

            string PATH_DEVICE = Paths.RECIPE;

            if (gemConfig.UseRecipeFolder)
            {
                RecipePath = PATH_DEVICE + gemConfig.RMSPath;
            }
            else
            {
                RecipePath = PATH_DEVICE;
            }

            //Get_Show();
            //Set_GEM();
            //Set_Show();

            Add_ALID();
            Add_CEID();
            Add_ECID();
            Add_SVID();

            Load_Configuration();
            Get_DeviceFileList();
            Set_EqConstants();

            mgem.SeparateLog(string.Format("{0}{1}\\S6F1.log", @"D:\Log_SG2X\", "SECSGEM"), 6, 1);

            mgem.SetFormatCode(GEM.sALID, GEM.sU4);
            mgem.SetFormatCode(GEM.sCEID, GEM.sU4);
            mgem.SetFormatCode(GEM.sDATAID, GEM.sU4);
            mgem.SetFormatCode(GEM.sRPTID, GEM.sU4);
            mgem.SetFormatCode(GEM.sSVID, GEM.sU4);
            mgem.SetFormatCode(GEM.sTRACEID, GEM.sU4);

            mgem.SetModelName(ECV.m_szModelName);
            mgem.SetSoftRev(ECV.m_szSoftRev);

            //mgem.DisableAutoReply(1, 13);
            mgem.DisableAutoReply(2, 31);
            mgem.DisableAutoReply(2, 41);   // Host Commucation Send
            mgem.DisableAutoReply(2, 49);   // Host Commucation Send

            mgem.DisableAutoReply(7, 1);    // PPI (Process Program Load Inquire)
            mgem.DisableAutoReply(7, 3);    // PPS (Process Program Send)
            mgem.DisableAutoReply(7, 5);    // PPR (Process Program Request)
            mgem.DisableAutoReply(7, 17);   // DPS (Delete Process Program Send)
            mgem.DisableAutoReply(7, 19);   // RER (Current EPPD Request)
            mgem.DisableAutoReply(7, 23);   // FPS (Formatted Process Program Send)
            mgem.DisableAutoReply(7, 25);   // FPA (Formatted Process Program Request)
            mgem.DisableAutoReply(10, 2);   // TRA (Terminal Request Acknowledge)
            mgem.DisableAutoReply(14, 2);   // GetAttrData

            gemStatus.iConnectionState = Convert.ToInt32(GemEnum.eConnection.Disconnected);
            gemEqStatus.iControlState = Convert.ToInt32(GemEnum.eControlStatus.Offline);

            if (mgem.Start() == 0)
            {

                if      (gemConfig.nDefaultCtlStatus == Convert.ToInt32(GemEnum.eControlStatus.Remote))
                    mgem.GoOnlineRemote();
                else if (gemConfig.nDefaultCtlStatus == Convert.ToInt32(GemEnum.eControlStatus.Local))
                    mgem.GoOnlineLocal();
                else if (gemConfig.nDefaultCtlStatus == Convert.ToInt32(GemEnum.eControlStatus.Offline))
                    OnOffline(true);
                // if(mgem.m_bStarted)
                // gemStatus.iConnectionState = Convert.ToInt32(GemEnum.eConnection.Connected);
                //  gemEqStatus.iControlState = Convert.ToInt32(GemEnum.eControlStatus.Remote);



                if (mgem.PassiveMode == 1)
                { LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Passive mode"); }
                else
                { LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Active mode"); }

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Port = {0}", ECV.m_nPort));
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Device ID = {0}", ECV.m_nDeviceID));
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "EZGEM Started");

                //  btnConn_Start.Enabled = (m_iConn == Convert.ToInt32(GemEnum.eConn.Connected)) ? false : true;
                //  btnConn_Stop.Enabled = (m_iConn == Convert.ToInt32(GemEnum.eConn.Disconnected)) ? false : true;
            }

            // formGEM = new FormGEM(this);
            //  formGEM.Show();
        }
        /// <summary>
        /// ezGem Stop 
        /// </summary>
        public void Stop_GEM()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Stop_GEM()");
            //if (nLoad_flag == 1) nLoad_flag = 0;
            //else
            //{
            //    Log_wt("Already GEM Stopped");
            //    return;
            //}

            if (mgem.Stop() == 0)
                // { Log_wt("EZGEM Stopped"); }

            OnOffline(false);
            OnDisconnected();

            //// 2021-06-23, jhLee, SPIL-FJ VOC, GEM 종료시 Off-Line 보고 요청
            //gemEqStatus.iControlState = Convert.ToInt32(eControlStatus.Offline);
            //mgem.SetSVIDValue(Convert.ToInt32(eSVID.Current_Control_State), gemEqStatus.iControlState.ToString());
            //mgem.SendEventReport(Convert.ToInt32(eCEID.Control_State_Change));
            ////// end of Offile event

            //gemStatus.iConnectionState = Convert.ToInt32(eConnection.Disconnected);
            //Data.SecsGem_Data.nConnect_Flag = gemStatus.iConnectionState;

            //mgem.GoOffline();

            //Get_Show();
            //Save_Config();

            //LastSave();
            Save_Configuration();
        }

        #endregion Initialization

        #region Function
        public uint TransShort(string sVal)
        {
            int m = 0;
            uint nRet = 0;

            try
            { m = Int32.Parse(sVal); }
            catch
            { m = 0; }

            nRet = (uint)m;

            return nRet;
        }
        private void _check_RecipeName(ref string sRecipeName)
        {
            if (string.IsNullOrWhiteSpace(sRecipeName))
            { return; }

            string PATH_DEVICE = Paths.RECIPE;

            string[] sSeparators = new string[] { "\\" };
            string[] sSplitPath = sRecipeName.Split(sSeparators, StringSplitOptions.RemoveEmptyEntries);
            int iLen = sSplitPath.Length;
            if (iLen >= 2)
            {
                sRecipeName = sSplitPath[iLen - 2] + "\\" + sSplitPath[iLen - 1].Replace(".rcp", "");
            }
            else
            {
                string sName = Data.DevCur.Replace(PATH_DEVICE, "");
                sRecipeName = sName.Replace(".rcp", "");
            }
        }
        /// <summary>
        /// Secs/Gem 초기화시 이전정보 불러오기
        /// </summary>
        public void LastLoad()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "LastLoad()");

            int j = 0;
            int k = 0;
            int u = 0;      // 각 Unit별
            string sSec = "";
            string sVal = "";
            string PATH_CONFIG = Paths.CONFIG;
            string sPath = PATH_CONFIG + "LastSecGem.cfg";

            int UNIT_MAX = 3;

            if (!File.Exists(sPath))
            { return; }

            //CIni mIni = new CIni(sPath);
            IniFile mIni = new IniFile();
            mIni.Load(sPath);
            sSec = "SecGem";
            int i = 0;

            for (i = 0; i < Data.Strip_Max_Cnt; i++)
            {
                for (u = 0; u < UNIT_MAX; u++)
                {
                    // Data.Gem_Strip_Data[i, u] = new SECSGEM_STRIP_DATA();

                    //if(!((i == 0) || (i == 4) || (i == 7) || (i == 10) || (i == 11) || (i == 14) || (i == 20))) continue;
                    if ((i == 1) || (i == 3) || (i == 4) || (i == 5) || (i == 6) || (i == 7) || (i == 10) ||
                        (i == 11) || (i == 12) || (i == 13) || (i == 16) || (i == 17) || (i == 23)) continue;// 20200430 LCY : 사용하는 배열만 저장
                    Data.Gem_Strip_Data[i, u].sSaBUN = "";
                    Data.Gem_Strip_Data[i, u].sCurr_Recipe_Name = ""; ;
                    // _check_RecipeName(ref Data.Gem_Strip_Data[i, u].sCurr_Recipe_Name); //200824 jhc : 잘못 저장된 Recipe Name에 대한 대비
                    Data.Gem_Strip_Data[i, u].sNew_Recipe_Name = ""; ;
                    // _check_RecipeName(ref Data.Gem_Strip_Data[i, u].sNew_Recipe_Name); //200824 jhc : 잘못 저장된 Recipe Name에 대한 대비

                    for (j = 0; j < 5; j++)
                    {
                        Data.Gem_Strip_Data[i, u].sCurr_Wheel_Name[j] = "";
                        Data.Gem_Strip_Data[i, u].sNew_Wheel_Name[j] = "";
                        Data.Gem_Strip_Data[i, u].sCurr_Dress_Name[j] = "";
                        Data.Gem_Strip_Data[i, u].sNew_Dress_Name[j] = "";
                        Data.Gem_Strip_Data[i, u].sCurr_Tool_Name[j] = "";
                        Data.Gem_Strip_Data[i, u].sNew_Tool_Name[j] = "";
                        Data.Gem_Strip_Data[i, u].sCurr_Tool_Serial_Num[j] = "";
                        Data.Gem_Strip_Data[i, u].sNew_Tool_Serial_Num[j] = "";
                    }

                    Data.Gem_Strip_Data[i, u].sLot_Name = "";
                    Data.Gem_Strip_Data[i, u].sLD_MZ_ID = "";
                    Data.Gem_Strip_Data[i, u].sLD_New_MZ_ID = "";
                    Data.Gem_Strip_Data[i, u].sInRail_Strip_ID = "";
                    Data.Gem_Strip_Data[i, u].sInRail_Verified_Strip_ID = "";
                    Data.Gem_Strip_Data[i, u].sULD_MZ_ID = "";
                    Data.Gem_Strip_Data[i, u].nULD_MZ_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nULD_MZ_Strip_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nLot_Strip_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nUnit_LEFT_Work_Start_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nUnit_LEFT_Work_End_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nUnit_RIGHT_Work_Start_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nUnit_RIGHT_Work_End_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nStrip_Insp_Result = 0;
                    Data.Gem_Strip_Data[i, u].nULD_MZ_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nULD_MZ_Port = 0;
                    Data.Gem_Strip_Data[i, u].nULD_MZ_Strip_Cnt = 0;
                    Data.Gem_Strip_Data[i, u].nWork_Continue_Verified = 0;
                    Data.Gem_Strip_Data[i, u].nDF_User_Mode = 0;
                    Data.Gem_Strip_Data[i, u].nDF_User_New_Mode = 0;

                    for (j = 0; j < 7; j++)
                    {
                        for (k = 0; k < 100/*GV.STRIP_MEASURE_POINT_MAX*//*20*/; k++) //200712 jhc : 18 포인트 측정 (ASE-KR VOC)
                        {
                            Data.Gem_Strip_Data[i, u].fMeasure_Data[j, k] = 0;
                            Data.Gem_Strip_Data[i, u].fMeasure_EMC_Data[j, k] = 0;
                        }
                        Data.Gem_Strip_Data[i, u].fMeasure_Min_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_Max_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_Avr_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_Ttv_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_Min_EMC_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_Max_EMC_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_Avr_EMC_Data[j] = 0;
                    }
                    #region //200731 Wheel,Dress 두께 측정값 요청 (SPIL-CH VOC)
                    for (j = 0; j < 2; j++)
                    {
                        for (k = 0; k < 4; k++)
                        {
                            Data.Gem_Strip_Data[i, u].fMeasure_Wheel_Left_Thick[j, k] = 0;
                            Data.Gem_Strip_Data[i, u].fMeasure_Wheel_Right_Thick[j, k] = 0;
                            Data.Gem_Strip_Data[i, u].fMeasure_Dress_Left_Thick[j, k] = 0;
                            Data.Gem_Strip_Data[i, u].fMeasure_Dress_Right_Thick[j, k] = 0;
                        }
                    }
                    #endregion
                    for (j = 0; j < 7; j++)
                    {
                        for (k = 0; k < 100/*GV.STRIP_MEASURE_POINT_MAX*//*20*/; k++) //200712 jhc : 18 포인트 측정 (ASE-KR VOC)
                        {
                            Data.Gem_Strip_Data[i, u].fMeasure_New_Data[j, k] = 0;
                            Data.Gem_Strip_Data[i, u].fMeasure_New_EMC_Data[j, k] = 0;
                        }
                        Data.Gem_Strip_Data[i, u].fMeasure_New_Min_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_New_Max_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_New_Avr_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_New_Min_EMC_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_New_Max_EMC_Data[j] = 0;
                        Data.Gem_Strip_Data[i, u].fMeasure_New_Avr_EMC_Data[j] = 0;
                    }
                }
                // 2020-11-09, jhLee, SPIL VOC 대응용, 현재 처리중인 LOT open 수량
                m_nLotOpenCount = 0;
                if (m_nLotOpenCount < 0) m_nLotOpenCount = 0;
            }
        }
        /// <summary>
        /// Secs/Gem 종료시 마지막 정보 저장하기
        /// </summary>
        public void LastSave()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "LastSave()");

            int j = 0;
            int k = 0;
            int u = 0;
            string sSec = "";
            string sVal = "";
            string PATH_CONFIG = Paths.CONFIG;
            string sPath = PATH_CONFIG + "LastSecGem.cfg";
            //CIni mIni = new CIni(sPath);
            IniFile mIni = new IniFile();
            sSec = "SecGem";
            int UNIT_MAX = 3;

            for (int i = 0; i < Data.Strip_Max_Cnt; i++)
            {
                //if(!((i == 0) || (i == 4) || (i == 7) || (i == 10) || (i == 11) || (i == 14) || (i == 20))) continue;
                if ((i == 1) || (i == 3) || (i == 4) || (i == 5) || (i == 6) || (i == 7) || (i == 10) ||
                    (i == 11) || (i == 12) || (i == 13) || (i == 16) || (i == 17) || (i == 23)) continue;   // 20200430 LCY : 사용하는 배열만 저장

                for (u = 0; u < UNIT_MAX; u++)
                {
                    mIni[sSec][$"SaBun_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sSaBUN;
                    _check_RecipeName(ref Data.Gem_Strip_Data[i, u].sCurr_Recipe_Name); //200824 jhc : 잘못 저장된 Recipe Name에 대한 대비
                    mIni[sSec][$"Curr_Recipe_Name_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sCurr_Recipe_Name;
                    _check_RecipeName(ref Data.Gem_Strip_Data[i, u].sNew_Recipe_Name); //200824 jhc : 잘못 저장된 Recipe Name에 대한 대비
                    mIni[sSec][$"New_Recipe_Name_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sNew_Recipe_Name;
                    for (j = 0; j < 5; j++)
                    {
                        mIni[sSec][$"Curr_Wheel_Name_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].sCurr_Wheel_Name[j];
                        mIni[sSec][$"New_Wheel_Name_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].sNew_Wheel_Name[j];
                        mIni[sSec][$"sCurr_Dress_Name_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].sCurr_Dress_Name[j];
                        mIni[sSec][$"sNEW_Dress_Name_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].sNew_Dress_Name[j];
                        mIni[sSec][$"sCurr_Tool_Name_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].sCurr_Tool_Name[j];
                        mIni[sSec][$"sNEW_Tool_Name_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].sNew_Tool_Name[j];
                    }

                    mIni[sSec][$"sLot_Name_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sLot_Name;
                    mIni[sSec][$"sLD_MGZ_ID_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sLD_MZ_ID;
                    mIni[sSec][$"sLD_MGZ_ID_New_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sLD_New_MZ_ID;
                    mIni[sSec][$"sInRail_Strip_ID_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sInRail_Strip_ID;
                    mIni[sSec][$"sInRail_Verified_Strip_ID_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sInRail_Verified_Strip_ID;
                    mIni[sSec][$"sULD_MGZ_ID_{i}_{u}"] = Data.Gem_Strip_Data[i, u].sULD_MZ_ID;
                    mIni[sSec][$"nLD_MGZ_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nLD_MZ_Cnt;
                    mIni[sSec][$"nLD_MGZ_Strip_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nLD_MZ_Strip_Cnt;
                    mIni[sSec][$"nLot_Strip_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nLot_Strip_Cnt;
                    mIni[sSec][$"nUnit_LEFT_Work_Start_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nUnit_LEFT_Work_Start_Cnt;
                    mIni[sSec][$"nUnit_LEFT_Work_End_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nUnit_LEFT_Work_End_Cnt;
                    mIni[sSec][$"nUnit_RIGHT_Work_Start_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nUnit_RIGHT_Work_Start_Cnt;
                    mIni[sSec][$"nUnit_RIGHT_Work_End_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nUnit_RIGHT_Work_End_Cnt;
                    mIni[sSec][$"nStrip_Insp_Result_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nStrip_Insp_Result;
                    mIni[sSec][$"nULD_MGZ_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nULD_MZ_Cnt;
                    mIni[sSec][$"nULD_MGZ_Port_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nULD_MZ_Port;
                    mIni[sSec][$"nULD_MGZ_Strip_Cnt_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nULD_MZ_Strip_Cnt;
                    mIni[sSec][$"nDF_User_Mode_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nDF_User_Mode;
                    mIni[sSec][$"nDF_User_New_Mode_{i}_{u}"] = Data.Gem_Strip_Data[i, u].nDF_User_New_Mode;

                    for (j = 0; j < 5; j++)
                    {
                        for (k = 0; k < 100/*GV.STRIP_MEASURE_POINT_MAX*//*20*/; k++) //200712 jhc : 18 포인트 측정 (ASE-KR VOC)
                        {
                            mIni[sSec][$"fMeasure_Data_{i}_{u}_{j}_{k}"] = Data.Gem_Strip_Data[i, u].fMeasure_Data[j, k];
                            mIni[sSec][$"fMeasure_EMC_Data_{i}_{u}_{j}_{k}"] = Data.Gem_Strip_Data[i, u].fMeasure_EMC_Data[j, k];
                        }
                        mIni[sSec][$"fMeasure_Min_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_Min_Data[j];
                        mIni[sSec][$"fMeasure_Max_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_Max_Data[j];
                        mIni[sSec][$"fMeasure_Avr_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_Avr_Data[j];
                        mIni[sSec][$"fMeasure_Ttv_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_Ttv_Data[j];
                        mIni[sSec][$"fMeasure_Min_EMC_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_Min_EMC_Data[j];
                        mIni[sSec][$"fMeasure_Max_EMC_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_Max_EMC_Data[j];
                        mIni[sSec][$"fMeasure_Avr_EMC_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_Avr_EMC_Data[j];
                    }

                    #region //200731 Wheel,Dress 두께 측정값 요청 (SPIL-CH VOC)
                    for (j = 0; j < 2; j++)
                    {
                        for (k = 0; k < 4; k++)
                        {
                            mIni[sSec][$"fMeasure_Wheel_Left_Thick_{i}_{u}_{j}_{k}"] = Data.Gem_Strip_Data[i, u].fMeasure_Wheel_Left_Thick[j, k];
                            mIni[sSec][$"fMeasure_Wheel_Right_Thick_{i}_{u}_{j}_{k}"] = Data.Gem_Strip_Data[i, u].fMeasure_Wheel_Right_Thick[j, k];
                            mIni[sSec][$"fMeasure_Dress_Left_Thick_{i}_{u}_{j}_{k}"] = Data.Gem_Strip_Data[i, u].fMeasure_Dress_Left_Thick[j, k];
                            mIni[sSec][$"fMeasure_Dress_Right_Thick_{i}_{u}_{j}_{k}"] = Data.Gem_Strip_Data[i, u].fMeasure_Dress_Right_Thick[j, k];
                        }
                    }
                    #endregion
                    for (j = 0; j < 5; j++)
                    {
                        for (k = 0; k < 100/*GV.STRIP_MEASURE_POINT_MAX*//*20*/; k++) //200712 jhc : 18 포인트 측정 (ASE-KR VOC)
                        {
                            mIni[sSec][$"fMeasure_New_Data_{i}_{u}_{j}_{k}"] = Data.Gem_Strip_Data[i, u].fMeasure_New_Data[j, k];
                            mIni[sSec][$"fMeasure_New_EMC_Data_{i}_{u}_{j}_{k}"] = Data.Gem_Strip_Data[i, u].fMeasure_New_EMC_Data[j, k];
                        }
                        mIni[sSec][$"fMeasure_New_Min_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_New_Min_Data[j];
                        mIni[sSec][$"fMeasure_New_Max_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_New_Max_Data[j];
                        mIni[sSec][$"fMeasure_New_Avr_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_New_Avr_Data[j];
                        mIni[sSec][$"fMeasure_New_Min_EMC_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_New_Min_EMC_Data[j];
                        mIni[sSec][$"fMeasure_New_Max__EMData_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_New_Max_EMC_Data[j];
                        mIni[sSec][$"fMeasure_New_Avr_EMC_Data_{i}_{u}_{j}"] = Data.Gem_Strip_Data[i, u].fMeasure_New_Avr_EMC_Data[j];
                    }
                }
            }
            // 2020-11-09, jhLee, SPIL VOC 대응용, 현재 처리중인 LOT open 수량
            mIni[sSec]["nLotOpenCount"] = m_nLotOpenCount;
            mIni.Save(sPath);
        }
        /// <summary>
        /// ECID정보가 변경되었을시 해당 정보 config 저장
        /// </summary>
        public void Save_Configuration()
        {
            string sSec = string.Empty;
            string sKey = string.Empty;
            string sVal = string.Empty;
            string sPath = string.Empty;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Save_Configuration()");
            string PATH_START = Paths.START;
            sPath = PATH_START + "GEM.INI";
            IniFile ini = new IniFile();
            ini.Load(sPath);

            sSec = Constants.sHSMS_HSMS;
            sKey = Constants.sHSMS_Port; sVal = string.Empty; sVal = ECV.m_nPort.ToString(); ini[Constants.sHSMS_HSMS][Constants.sHSMS_Port] = sVal;  //SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Constants.sHSMS_DeviceID; sVal = string.Empty; sVal = ECV.m_nDeviceID.ToString(); ini[Constants.sHSMS_HSMS][Constants.sHSMS_DeviceID] = sVal; //SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Constants.sHSMS_T3; sVal = string.Empty; sVal = ECV.m_nT3.ToString(); ini[Constants.sHSMS_HSMS][Constants.sHSMS_T3] = sVal;// SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Constants.sHSMS_T5; sVal = string.Empty; sVal = ECV.m_nT5.ToString(); ini[Constants.sHSMS_HSMS][Constants.sHSMS_T5] = sVal;// SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Constants.sHSMS_T6; sVal = string.Empty; sVal = ECV.m_nT6.ToString(); ini[Constants.sHSMS_HSMS][Constants.sHSMS_T6] = sVal;//SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Constants.sHSMS_T7; sVal = string.Empty; sVal = ECV.m_nT7.ToString(); ini[Constants.sHSMS_HSMS][Constants.sHSMS_T7] = sVal;//SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Constants.sHSMS_T8; sVal = string.Empty; sVal = ECV.m_nT8.ToString(); ini[Constants.sHSMS_HSMS][Constants.sHSMS_T8] = sVal;// SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Constants.sHSMS_Passive; sVal = string.Empty; sVal = (ECV.m_bPassive == true) ? "1" : "0"; ini[Constants.sHSMS_HSMS][Constants.sHSMS_Passive] = sVal;//SetIniValue(sSec, sKey, sVal, sPath);

            sSec = Constants.sHSMS_GEM;
            sKey = Constants.sHSMS_LinkTest; sVal = string.Empty; sVal = ECV.m_nLinkTestInterval.ToString(); ini[Constants.sHSMS_GEM][Constants.sHSMS_LinkTest] = sVal;//SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Constants.sHSMS_RequestTimeout; sVal = string.Empty; sVal = ECV.m_nCommReqeustTimeout.ToString(); ini[Constants.sHSMS_GEM][Constants.sHSMS_RequestTimeout] = sVal;//SetIniValue(sSec, sKey, sVal, sPath);

            sSec = Config.sConfig;
            sKey = Config.UseMillimeter; sVal = string.Empty; sVal = gemConfig.UseMillimeter.ToString(); ini[sSec][sKey] = sVal;//SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Config.UseRecipeFolder; sVal = string.Empty; sVal = gemConfig.UseRecipeFolder.ToString(); ini[sSec][sKey] = sVal;//SetIniValue(sSec, sKey, sVal, sPath);
            sKey = Config.UseMatVerification; sVal = string.Empty; sVal = gemConfig.UseMatVerification.ToString(); ini[sSec][sKey] = sVal;//SetIniValue(sSec, sKey, sVal, sPath);

            ini.Save(sPath);
        }
        #endregion Function

        #region GEM - function
        public bool Try_StringToInt(string sStr, ref int iRet)
        {
            bool bRet = false;
            int j = 0;

            if (int.TryParse(sStr, out j))
            {
                iRet = j;
                bRet = true;
            }
            else
            {
                bRet = false;
            }

            return bRet;
        }

        public bool isExistRecipe(string strPPID)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("isExistRecipe(%s)", strPPID));
            string spath = string.Empty;
            DirectoryInfo d;
            FileInfo[] fs;

            spath = string.Format("{0}{1}.rcp", RecipePath, strPPID);

            if (File.Exists(spath)) return true;
            else return false;
        }

        public void AddStripFromHost(List<string> pStrip, string strLotId)
        {
            //m_pHostLot.DeleteAll(); //S2F41을 통해서 Host에서 전송한 Strip ID List를 잠시 가지고 있는 전역 변수.
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "AddStripFromHost()");
            //작업을 시작할 리스트를 초기화 후 저장

            // multilot시 삭제필요
            //gemData.m_pStartCarrierList.ClearCarrier();
            //gemData.m_pHostLot.ClearCarrier();
            //if (gemData.m_pStartCarrierList.Count < 1)
            //{
            for (int i = 0; i < pStrip.Count; i++)
            {
                //gemData.m_pHostLot.AddCarrier(strLotId, pStrip[i]);

                if (!gemData.m_pHostLot.IsExsitCarrier(pStrip[i]))              //첫번째 CarrierID의 LotID의 값을 적용할 수 없는 구조 수정
                    gemData.m_pHostLot.AddCarrier(strLotId, pStrip[i]);
                else
                    gemData.m_pHostLot.UpdateLotId(strLotId, pStrip[i]);

                gemData.m_pHostLot.SetStripStatus(pStrip[i], Convert.ToInt32(GemEnum.eCarrierStatus.Idle));
            }
            //}
            //// 전체 리스트를 저장.
            //gemData.m_pHostLot.ClearCarrier();
            //if (gemData.m_pHostLot.Count < 1)
            //{
            //    for (int i = 0; i < pStrip.Count; i++)
            //    {
            //        gemData.m_pHostLot.AddCarrier(pStrip[i]);
            //    }
            //}

            // 호스트가 전달해준 작업해야 할 전체 list 
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Total_Carrier_List));
        }

        public List<string> Get_DeviceFileList()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Get_DeviceFileList()");
            List<string> PPIDList = new List<string>();
            DirectoryInfo d;
            FileInfo[] Files;

            gemData.mDevice_List.Clear();

            d = new DirectoryInfo(RecipePath);

            if (d.Exists == false)
            {
                d.Create();
            }

            if (gemConfig.UseRecipeFolder)
            {
                Files = d.GetFiles("*.rcp"); //Getting Text files
                foreach (FileInfo file in Files)
                {

                    string filename = file.Name.Replace(".rcp", "");
                    //filename = string.Format("{0}\\{1}", di.Name, filename);
                    PPIDList.Add(filename);
                    gemData.mDevice_List.Add(filename);
                }
            }
            else
            {
                //* Device폴더 전체 사용할 경우 *//
                string strRecipePolder = /*FilePath.sPath_Using*/RecipePath;
                DirectoryInfo f = new DirectoryInfo(strRecipePolder);
                DirectoryInfo[] dir = f.GetDirectories();

                foreach (DirectoryInfo di in dir)
                {
                    //string strFullPath = strRecipePolder + "\\" + di.Name + "\\";
                    string strFullPath = string.Format("{0}{1}", strRecipePolder, di.Name);

                    DirectoryInfo e = new DirectoryInfo(strFullPath);
                    Files = e.GetFiles("*.rcp"); //Getting Text files
                    foreach (FileInfo file in Files)
                    {
                        string filename = file.Name.Replace(".rcp", "");
                        filename = string.Format("{0}\\{1}", di.Name, filename);
                        PPIDList.Add(filename);
                        gemData.mDevice_List.Add(filename);
                    }
                }
            }
            return PPIDList;
        }

        /// <summary>
        /// List형식의 SVID 생성
        /// </summary>
        public void Make_SVID(int iSVID)
        {
            // 2020 07 16 object를 직접 만들지 않고 string을 wndproc으로 전달하여 object를 생성.
            int iCnt = 0;
            string stmp = string.Empty;
            string strListCarrier = string.Empty;
            try
            {
                if (iSVID == (int)GemEnum.eSVID.Carrier_List_Read)
                {
                    iCnt = gemData.m_pReadCarrierList.Count;
                    for (int i = 0; i < iCnt; i++)
                    {
                        stmp = gemData.m_pReadCarrierList.GetCarrierID(i);
                        if (i == 0) strListCarrier = stmp;
                        else strListCarrier = strListCarrier + "," + stmp;
                    }
                    SetSVIDValue(iSVID, GemEnum.eSVID.Carrier_List_Read.ToString(), strListCarrier);
                }
                else if (iSVID == (int)GemEnum.eSVID.Carrier_List_Validate)
                {
                    iCnt = gemData.m_pValidCarrierList.Count;
                    for (int i = 0; i < iCnt; i++)
                    {
                        stmp = gemData.m_pValidCarrierList.GetCarrierID(i);
                        if (i == 0) strListCarrier = stmp;
                        else strListCarrier = strListCarrier + "," + stmp;
                    }
                    SetSVIDValue(iSVID, GemEnum.eSVID.Carrier_List_Validate.ToString(), strListCarrier);
                }
                else if (iSVID == (int)GemEnum.eSVID.Carrier_List_Started)
                {
                    iCnt = gemData.m_pStartCarrierList.Count;
                    for (int i = 0; i < iCnt; i++)
                    {
                        stmp = gemData.m_pStartCarrierList.GetCarrierID(i);
                        if (i == 0) strListCarrier = stmp;
                        else strListCarrier = strListCarrier + "," + stmp;
                    }
                    SetSVIDValue(iSVID, GemEnum.eSVID.Carrier_List_Started.ToString(), strListCarrier);
                }
                else if (iSVID == (int)GemEnum.eSVID.Carrier_List_Complete)
                {
                    iCnt = gemData.m_pEndedCarrierList.Count;
                    for (int i = 0; i < iCnt; i++)
                    {
                        stmp = gemData.m_pEndedCarrierList.GetCarrierID(i);
                        if (i == 0) strListCarrier = stmp;
                        else strListCarrier = strListCarrier + "," + stmp;
                    }
                    SetSVIDValue(iSVID, GemEnum.eSVID.Carrier_List_Complete.ToString(), strListCarrier);
                }
                else if (iSVID == (int)GemEnum.eSVID.Carrier_List_Reject)
                {
                    iCnt = gemData.m_pRejectCarrierList.Count;
                    for (int i = 0; i < iCnt; i++)
                    {
                        stmp = gemData.m_pRejectCarrierList.GetCarrierID(i);
                        if (i == 0) strListCarrier = stmp;
                        else strListCarrier = strListCarrier + "," + stmp;
                    }
                    SetSVIDValue(iSVID, GemEnum.eSVID.Carrier_List_Reject.ToString(), strListCarrier);
                }
                else if (iSVID == (int)GemEnum.eSVID.Total_Carrier_List)
                {
                    iCnt = gemData.m_pHostLot.Count;
                    for (int i = 0; i < iCnt; i++)
                    {
                        stmp = gemData.m_pHostLot.GetCarrierID(i);
                        if (i == 0) strListCarrier = stmp;
                        else strListCarrier = strListCarrier + "," + stmp;
                    }
                    SetSVIDValue(iSVID, GemEnum.eSVID.Total_Carrier_List.ToString(), strListCarrier);
                }
                else if (iSVID == (int)GemEnum.eSVID.Proceed_Carrier_List)
                {
                    iCnt = gemData.m_pEndedCarrierList.Count;
                    for (int i = 0; i < iCnt; i++)
                    {
                        stmp = gemData.m_pEndedCarrierList.GetCarrierID(i);
                        if (i == 0) strListCarrier = stmp;
                        else strListCarrier = strListCarrier + "," + stmp;
                    }
                    SetSVIDValue(iSVID, GemEnum.eSVID.Proceed_Carrier_List.ToString(), strListCarrier);
                }
                else if (iSVID == (int)GemEnum.eSVID.Current_Lot_List)
                {
                    iCnt = gemData.m_pLotInfoList.GetLotIdList().Count;
                    for (int i = 0; i < iCnt; i++)
                    {
                        stmp = gemData.m_pLotInfoList.GetLotInfoID(i);
                        if (i == 0) strListCarrier = stmp;
                        else strListCarrier = strListCarrier + "," + stmp;
                    }
                    SetSVIDValue(iSVID, GemEnum.eSVID.Current_Lot_List.ToString(), strListCarrier);
                }
                //-------------------------------------------------
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("SendMakeSVID(" + iSVID.ToString() + " , " + strListCarrier));
            }
            catch (System.IndexOutOfRangeException e)  // CS0168
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Make_SVID Error : " + e.Message));
                return;// e.Message;
            }
        }
        /// <summary>
        /// List형식이외의 SVID생성
        /// </summary>
        public void SetSVIDValue(int iSVID, string sSVID, string sVal)
        {
            if (string.IsNullOrEmpty(sVal)) sVal = "";

            if (_lastSvidValues.TryGetValue(iSVID, out string lastVal) && lastVal == sVal)
            {
                return; // 변경 없음 → 갱신 안 함
            }
            // 새로운 값 저장
            _lastSvidValues[iSVID] = sVal;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("SVID={0}[{1}] : {2}", iSVID, sSVID, sVal));
            //----------------------------------------------------------------------------------------------------------------------
            // SendData 사용시 수정할 자리
            // mck : [수정] SendMessage 사용
            SetSVID(iSVID, sVal);
        }
        public bool _checkGemUseMode()
        {

            //if ((Data.Opt.bSecsUse && CLicense.isSGEM))
            {
                return true;
            }
            //return false;
        }
        #endregion GEM - function


        #region Timer
        public void TimerFunction()
        {
            int nTimer = 0;

            int nFDCTimer = 0;
            int nFDCIntervalSec = 3;         //FDC 주기(1초, 2초, 3초)

            while (IsLoop)                  // Thread Loop flag
            {
                if (nTimer >= 60)
                {
                    nTimer = 0;
                    //_Wheel_Dress_Data_Set();
                    // SetSPC();
                }
                else
                {
                    nTimer++;
                    TimerSet();

                    if (gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Remote)
                        || gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Local))
                    {
                        nFDCTimer++;
                        if (nFDCTimer >= nFDCIntervalSec)
                        {
                            //if (Data.CurCompany == ECompany.Hynix)
                            //    SetFDData();               // mck : [추가] Hynix FDC 추가
                            nFDCTimer = 0;
                        }
                    }
                }
                Thread.Sleep(1000);   // 60000;
            }
            Debug.WriteLine("! CSecsGem _Wheel_Dress_Data_Set Thread end !");
        }
        private void TimerSet()
        {
            string stime = string.Empty;
            DateTime dtnow = DateTime.Now;

            stime = dtnow.ToString("yyyyMMddHHmmss00");    //SECSGEM Spec

            mgem.SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Clock), stime);
        }
        #endregion

        #region Send Message
        /// <summary>
        /// ezGem Driver를 통해 이벤트 보고(Eq->Host)
        /// </summary>
        public void SendEventReport(GemEnum.eCEID sMsg)
        {
            int iCEID = 0;

            if (Try_StringToInt(Convert.ToInt32(sMsg).ToString(), ref iCEID))
            {
                if (_checkGemUseMode())
                {
                    SendCEID(iCEID); // mck : [수정] SendMessage 사용
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("SendEventReport({0} : {1})", Convert.ToInt32(sMsg), sMsg));
                    AddEvtQueue(eEventId.EqLog, string.Format("[HOST<-EQ] S6F11 CEID {0} : {1}", Convert.ToInt32(sMsg), sMsg));
                }
                else
                {
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("SecsUse==false SendEventReport({0})", sMsg));
                }
            }
            else
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Unknown CEID={0}", sMsg));
            }
        }

        /// <summary>
        /// ezGem Driver를 통해 알람 이벤트 보고(Eq->Host)
        /// </summary>
        public void SendAlarmSetReport(string sMsg)
        {
            int iALID = 0;
            short nALCD = 0;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("SendAlarmSetReport({0})", sMsg));

            if (Try_StringToInt(sMsg, ref iALID))
            {
                if (_checkGemUseMode())
                {
                    nALCD = Convert.ToInt16(mgem.GetAlarmCode(iALID));
                    nALCD += 128;
                    mgem.SendAlarmReport(iALID, nALCD);

                    AddEvtQueue(eEventId.EqLog, string.Format("[HOST<-EQ] S5F1 AlarmSet {0} {1}", nALCD, sMsg));
                }
                else
                {
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"SecsUse==false SendAlarmSetReport({sMsg})");
                }
            }
            else
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Unknown AL_O={0}", sMsg));
            }
        }
        /// <summary>
        /// ezGem Driver를 통해 알람 이벤트 보고(Eq->Host)
        /// </summary>
        public void SendAlarmResetReport(string sMsg)
        {
            int iALID = 0;
            short nALCD = 0;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("On_AlarmReset({0})", sMsg));

            if (Try_StringToInt(sMsg, ref iALID))
            {
                if (_checkGemUseMode())
                {
                    mgem.SendAlarmReport(iALID, nALCD);

                    int alcd = mgem.GetAlarmCode(Convert.ToInt32(sMsg));
                    // mgem.SendAlarmReport(Convert.ToInt32(sMsg), 0); // 해제시 alcd값을 0으로 보고해야함.
                    // HOST로 알람이 해제됨을 전달. alcd = 0으로 세팅시 AddAlarm에서 정의된 ALCD값을 보냄.
                    // S5F1w
                    AddEvtQueue(eEventId.EqLog, string.Format("[HOST<-EQ] S5F1 AlarmReset {0} {1}", nALCD, sMsg));
                }
                else
                {
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"SecsUse==false SendAlarmSetReport({sMsg})");
                }
            }
            else
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Unknown AL_R={0}", sMsg));
            }
        }
        #endregion Send Message

        #region Event Handler
        /// <summary>
        /// ezGem을 통한 모든 이벤트
        /// </summary>
        private void OnEventReceived(IntPtr lpParam, short nEventId, int lParam)
        {
            switch (nEventId)
            {
                case 1:
                    {//tcp connect
                        OnConnected();
                        break;
                    }
                case 2:
                    {//tcp disconnect
                        OnDisconnected();
                        break;
                    }
                case 401:
                    {//message in
                        OnMsgIn(lParam);
                        break;
                    }
                case 402:
                    {//message out
                        OnMsgOut(lParam);
                        break;
                    }
                case 1001:
                    {//S1F15
                        OnOffline(false);
                        break;
                    }
                case 1002:
                    {//S1F17
                        OnOnlineLocal();
                        break;
                    }
                case 1003:
                    {//S1F17
                        OnOnlineRemote();
                        break;
                    }
                case 1010:
                    {//
                        OnCommunicating();
                        break;
                    }
                case 1015:
                    {//S2F15w
                        OnS2F15EqConstantSend(lParam);
                        break;
                    }
                case 1030:
                    {//S2F41w
                        OnRemoteCommand(lParam);
                        break;
                    }
                case 1050:
                    {//S10F3, S10F5
                        OnTerminalMsg(lParam);
                        break;
                    }
                default:
                    {//
                        break;
                    }
            }
        }
        /// <summary>
        /// DisableAutoReply로 설정한 메시지가 들어오는 곳
        /// </summary>
        private void OnMsgReceived(IntPtr lpParam, int lMID)
        {
            short nStream = 0, nFunction = 0, nWbit = 0;
            int nLength = 0;

            mgem.GetMsgInfo(lMID, ref nStream, ref nFunction, ref nWbit, ref nLength);

            if (gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Offline)
             || gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.HostOffline))
            {
                mgem.AbortMsg(lMID);
                return;
            }

            switch (nStream)
            {
                case 2:
                    if      (nFunction == 31) { OnS2F31_DateTimeSetRequest(lMID); }
                    else if (nFunction == 41) { OnS2F4xHostCommandSend(lMID); }
                    else if (nFunction == 49) { OnS2F4xHostCommandSend(lMID, eHostCommandType.Enhanced); }
                    break;
                case 7:
                    if      (nFunction ==  1) { OnS7F1_ProcessProgramLoadInquire(lMID); }
                    else if (nFunction ==  3) { OnS7F3_ProcessProgramSend(lMID); }
                    else if (nFunction ==  5) { OnS7F5_ProcessProgramInquire(lMID); }
                    else if (nFunction == 17) { OnS7F17_DeleteProcessProgramSend(lMID); }
                    else if (nFunction == 19) { OnS7F19_CurrentEPPDRequest(lMID); }
                    else if (nFunction == 23) { OnS7F23_FormattedProcessProgramSend(lMID); }
                    else if (nFunction == 25) { OnS7F25_FormattedProcessProgramRequest(lMID); }
                    break;
                case 10:
                    if (nFunction == 2) { mgem.CloseMsg(lMID); }
                    break;
                case 14:
                    if (nFunction == 2) { OnS14F2_GetAttrData(lMID); }
                    break;
            }
        }
        #endregion Event Handler


        #region function Event - OnEventReceived
        /// <summary>
        /// EventID 401 Message In (Host에서 수신받는 모든 메시지)
        /// </summary>
        public void OnMsgIn(int lParam)
        {
            int nS = 0;    //Stream
            int nF = 0;    //Function

            nS = (int)(lParam / 1000);
            nF = lParam % 1000;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("[HOST->EQ] S{0}, F{1}", nS, nF));
            AddEvtQueue(eEventId.EqLog, string.Format("[HOST->EQ] S{0}, F{1}", nS, nF));
        }
        /// <summary>
        /// EventID 402 Message Out (Host로 전송하는 모든 메시지)
        /// </summary>
        public void OnMsgOut(int lParam)
        {
            int nS = 0;    //Stream
            int nF = 0;    //Function

            nS = (int)(lParam / 1000);
            nF = lParam % 1000;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("[HOST<-EQ] S{0}, F{1}", nS, nF));
            if (nS != 6) AddEvtQueue(eEventId.EqLog, string.Format("[HOST<-EQ] S{0}, F{1}", nS, nF));
        }
        /// <summary>
        /// EventID 1 Tcp Connect 되었을 시
        /// </summary>
        public void OnConnected()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnConnected()");
            gemStatus.iConnectionState = Convert.ToInt32(GemEnum.eConnection.Connected);
            Data.SecsGem_Data.nConnect_Flag = gemStatus.iConnectionState;

            AddEvtQueue(eEventId.Connection, GemEnum.eConnection.Connected.ToString());
        }
        /// <summary>
        /// EventID 2 Tcp Disconnect 되었을 시
        /// </summary>
        public void OnDisconnected()
        {
            int preState = gemEqStatus.iControlState;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnDisconnected()");

            gemStatus.iConnectionState = Convert.ToInt32(GemEnum.eConnection.Disconnected);
            gemStatus.iCommunicationStatus = Convert.ToInt32(GemEnum.eCommunication.NotCommunicating);
            gemEqStatus.iControlState = Convert.ToInt32(GemEnum.eControlStatus.Offline);
            Data.SecsGem_Data.nConnect_Flag = gemStatus.iConnectionState;

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Previous_Control_State), eSVID.Previous_Control_State.ToString(), preState.ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Control_State), eSVID.Current_Control_State.ToString(), gemEqStatus.iControlState.ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Communication_Status), eSVID.Communication_Status.ToString(), gemStatus.iCommunicationStatus.ToString());

            AddEvtQueue(eEventId.EqControlState, GemEnum.eControlStatus.Offline.ToString());
            AddEvtQueue(eEventId.Communication, GemEnum.eCommunication.NotCommunicating.ToString());
            AddEvtQueue(eEventId.Connection, GemEnum.eConnection.Disconnected.ToString());
        }
        /// <summary>
        /// EventID 1001 Offline 되었을 시
        /// </summary>
        public void OnOffline(bool bEQOffline)
        {
            int preState = gemEqStatus.iControlState;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnOffline()");

            if (bEQOffline)
                gemEqStatus.iControlState = Convert.ToInt32(GemEnum.eControlStatus.Offline);
            else
                gemEqStatus.iControlState = Convert.ToInt32(GemEnum.eControlStatus.HostOffline);

            Data.SecsGem_Data.nRemote_Flag = gemEqStatus.iControlState;

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Previous_Control_State), eSVID.Previous_Control_State.ToString(), preState.ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Control_State),  eSVID.Current_Control_State.ToString(),  gemEqStatus.iControlState.ToString());
            SendEventReport(GemEnum.eCEID.Control_State_Change);

            AddEvtQueue(eEventId.EqControlState, GemEnum.eControlStatus.Offline.ToString());

            //mgem.GoOffline();
            if (bEQOffline)
                Task.Delay(1000).ContinueWith(_ => mgem.GoOffline(), TaskScheduler.FromCurrentSynchronizationContext());
        }
        /// <summary>
        /// EventID 1002 Online Local 되었을 시
        /// </summary>
        public void OnOnlineLocal()
        {
            int preState = gemEqStatus.iControlState;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnOnlineLocal()");
            gemEqStatus.iControlState = Convert.ToInt32(GemEnum.eControlStatus.Local);
            Data.SecsGem_Data.nRemote_Flag = gemEqStatus.iControlState;
            mgem.GoOnlineLocal();

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Previous_Control_State), eSVID.Previous_Control_State.ToString(), preState.ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Control_State),  eSVID.Current_Control_State.ToString(),  gemEqStatus.iControlState.ToString());
            SendEventReport(GemEnum.eCEID.Control_State_Change);

            AddEvtQueue(eEventId.EqControlState, GemEnum.eControlStatus.Local.ToString());
        }

        /// <summary>
        /// EventID 1003 Online Remote 되었을 시
        /// </summary>
        public void OnOnlineRemote()
        {
            int preState = gemEqStatus.iControlState;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnOnlineRemote()");
            gemEqStatus.iControlState = Convert.ToInt32(GemEnum.eControlStatus.Remote);
            Data.SecsGem_Data.nRemote_Flag = gemEqStatus.iControlState;

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Previous_Control_State), eSVID.Previous_Control_State.ToString(), preState.ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Control_State),  eSVID.Current_Control_State.ToString(),  gemEqStatus.iControlState.ToString());
            SendEventReport(GemEnum.eCEID.Control_State_Change);

            Initial_PPID_SVID_SET();
            Clear_CarrierList();
            AddEvtQueue(eEventId.EqControlState, GemEnum.eControlStatus.Remote.ToString());
        }
        /// <summary>
        /// EventID 1003 Online Remote 되었을 시 Recipe 초기화
        /// </summary>
        private void Initial_PPID_SVID_SET()
        {// 20200701 SECSGEM 초기화 이후 Recipe Load Event 송부

            //200824 jhc : GV.PATH_DEVICE 잘못 설정될 경우에 대한 대비
            string[] sSeparators = new string[] { "\\" };
            string[] sSplitPath = Data.DevCur.Split(sSeparators, StringSplitOptions.RemoveEmptyEntries);
            int iLen = sSplitPath.Length;

            string PATH_DEVICE = Paths.RECIPE;

            if (iLen >= 2)
            {
                if (gemConfig.UseRecipeFolder)
                {
                    Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Recipe_Name = sSplitPath[iLen - 1].Replace(".rcp", "");
                }
                else
                {
                    Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Recipe_Name = sSplitPath[iLen - 2] + "\\" + sSplitPath[iLen - 1].Replace(".rcp", "");
                }
            }
            else
            {
                string sName = Data.DevCur.Replace(PATH_DEVICE, "");
                Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Recipe_Name = sName.Replace(".rcp", "");
            }

            gemData.m_sPPID = PATH_DEVICE /*+ $"{Data.DevGr}\\{Data.Dev.sName}.rcp"*/;

            //LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Initial_PPID_SVID_SET() Start {0} {1}", Data.DevCur, Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Recipe_Name));

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_PPID),   eSVID.Current_PPID.ToString(),  Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Recipe_Name);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PPID),           eSVID.PPID.ToString(),          Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Recipe_Name);

            SendEventReport(GemEnum.eCEID.Recipe_Loaded);

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Initial_PPID_SVID_SET() End {0} {1}", Data.DevCur, Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Recipe_Name));
        }
        /// <summary>
        /// EventID 1010 Communicating 상태가 되었을 시
        /// </summary>
        public void OnCommunicating()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnCommunicating()");
            gemStatus.iCommunicationStatus = Convert.ToInt32(GemEnum.eCommunication.Communicating);
            Data.SecsGem_Data.nComm_Flag = gemStatus.iCommunicationStatus;

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Communication_Status), eSVID.Communication_Status.ToString(), gemStatus.iCommunicationStatus.ToString());

            AddEvtQueue(eEventId.Communication, GemEnum.eCommunication.Communicating.ToString());
        }
        /// <summary>
        /// EventID 1030 Host로 S2F41 Command수신시 (사용안함)
        /// </summary>
        public void OnRemoteCommand(int lMID)
        {//S2F41 사용
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnRemoteCommand()");
        }
        /// <summary>
        /// EventID 1015 S2F15 EqConstant 수신시
        /// </summary>
        public void OnS2F15EqConstantSend(int lMID)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS2F15EqConstantSend()");
            int nECIDCount = 0;
            int iECID = 0;
            string sVal = string.Empty;

            nECIDCount = 0;

            IniFile ini = new IniFile();
            ini.Load(FilePath.ConfigurationPath);

            while (nECIDCount > -1)
            {
                //host에서 전송한 ECID, ECID Value를 가져옴
                nECIDCount = mgem.GetHostSetECID(lMID, ref iECID, ref sVal);

                if (nECIDCount < 0)
                { break; }

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("ECID = {0}, Value = {1}", iECID, sVal));
                mgem.SetECValue(iECID, sVal);

                switch (iECID)
                {
                    case (int)GemEnum.eECID.T3_Timeout:
                        {
                            ECV.m_nT3 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T3] = ECV.m_nT3;
                            break;
                        }
                    case (int)GemEnum.eECID.T5_Timeout:
                        {
                            ECV.m_nT5 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T5] = ECV.m_nT5;
                            break;
                        }
                    case (int)GemEnum.eECID.T6_Timeout:
                        {
                            ECV.m_nT6 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T6] = ECV.m_nT6;
                            break;
                        }
                    case (int)GemEnum.eECID.T7_Timeout:
                        {
                            ECV.m_nT7 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T7] = ECV.m_nT7;
                            break;
                        }
                    case (int)GemEnum.eECID.T8_Timeout:
                        {
                            ECV.m_nT8 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T8] = ECV.m_nT8;
                            break;
                        }
                    case (int)GemEnum.eECID.Link_Test_Interval:
                        {
                            ECV.m_nLinkTestInterval = TransShort(sVal);
                            ini[Constants.sHSMS_GEM][Constants.sHSMS_LinkTest] = ECV.m_nLinkTestInterval;
                            break;
                        }
                    case (int)GemEnum.eECID.Communication_Establish_Timeout:
                        {
                            ECV.m_nCommReqeustTimeout = TransShort(sVal);
                            ini[Constants.sHSMS_GEM][Constants.sHSMS_RequestTimeout] = ECV.m_nCommReqeustTimeout;
                            break;
                        }
                }
            }
            mgem.ReplyHostSetECID(lMID, 0);
            ini.Save(FilePath.ConfigurationPath);

            formGEM.RefreshECID();
        }

        /// <summary>
        /// EventID 1050 S10F3, S10F5 터미널메시지 수신시
        /// </summary>
        public void OnTerminalMsg(int lMID)
        {//S10F3, S10F5를 받은 경우 장비화면이나 팝업화면에 표시
            int nTID = 0;
            int iCount = 0;
            int iCnt = 0;
            string sMsg = string.Empty;
            string sTMsg = string.Empty;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnTerminalMsg()");

            while (iCount > -1)
            {
                iCount = mgem.GetTerminalMsg(lMID, ref nTID, ref sMsg);

                if (iCount < 0) { break; }
                if (iCnt == 0) { sTMsg = sMsg; }
                else { sTMsg = string.Format("{0}\r\n{1}", sTMsg, sMsg); }

                iCnt++;
            }

            sTMsg = string.Format("{0}-{1}", nTID.ToString(), sTMsg);

            ShowTerminalmessage(sTMsg);

            sTMsg = string.Empty;
            sMsg = string.Empty;

        }
        private void ShowTerminalmessage(string sTMsg)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "ShowTerminalmessage()");

            if (Data.SecsGem_Data.qTerminal_Msg != null)
            {
                AddEvtQueue(eEventId.TerminalMessage, sTMsg);
                Data.SecsGem_Data.qTerminal_Msg.Enqueue(sTMsg);

                if (formGEM.Visible == false)
                {
                    formGEM.Display();
                }
                else
                {
                    formGEM.Visible = true;
                    formGEM.ShowIcon = true;
                    // notifyIcon.Visible = false;
                }
                formGEM.BringToFront();

            }
        }
        #endregion function Event - OnEventReceived

        #region function Event - OnMsgReceived

        #region S2F17
        public void SendS2F17_DateTimeRequest()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "SendS2F17_DateTimeRequest()");

            int lMsgId = mgem.CreateMsg(2, 17, 1);
            mgem.SendMsg(lMsgId);
        }
        #endregion

        #region S2F31
        [DllImport("kernel32.dll")]
        public static extern bool GetSystemTime(ref SystemTime systemTime);
        [DllImport("kernel32.dll")]
        public static extern bool SetSystemTime(ref SystemTime systemTime);
        [DllImport("kernel32.dll")]
        public static extern bool GetLocalTime(ref SystemTime systemTime);
        [DllImport("kernel32.dll")]
        public static extern bool SetLocalTime(ref SystemTime systemTime);

        public static bool SetNewTime(short year, short month, short day, short hour, short minutes, short second)
        {
            SystemTime st = new SystemTime();
            GetSystemTime(ref st);
            st.wYear = year;
            st.wMonth = month;
            st.wDay = day;
            st.wHour = hour;
            st.wMinute = minutes;
            st.wSecond = second;

            return SetLocalTime(ref st);
        }
        public void OnS2F31_DateTimeSetRequest(int lMsgId)
        {
            string time = string.Empty;
            byte Ack02 = 0;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS2F31_DateTimeSetRequest()");

            mgem.GetAsciiItem(lMsgId, ref time);

            if (SetNewTime(short.Parse(time.Substring(0, 4)),
               short.Parse(time.Substring(4, 2)),
               short.Parse(time.Substring(6, 2)),
               short.Parse(time.Substring(8, 2)),
               short.Parse(time.Substring(10, 2)),
               short.Parse(time.Substring(12, 2))))
            {
                Ack02 = 0;
            }
            else
            {
                Ack02 = 1;
            }
            OnS2F32_DateTimeSetAck(lMsgId, Ack02);

        }
        private void OnS2F32_DateTimeSetAck(int lMsgId, byte nHcack)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS2F32_DateTimeSetAck()");

            int rMsgId = mgem.CreateReplyMsg(lMsgId);
            mgem.AddBinaryItem(rMsgId, nHcack);
            mgem.SendMsg(rMsgId);
        }
        #endregion

        #region S2F41 or S2F49 메세지
        /// <summary>
        /// 각각의 strRcmd과 받은 aCPName의 리스트가 맞다면 true 아니면 false
        /// </summary>
        /// <param name="strRcmd"></param>
        /// <param name="aCPName"></param>
        /// <returns></returns>
        public bool CheckRequiredCPName(string strRcmd, List<string> aCPName)
        {
            if (strRcmd == RCMD.sRCMD_START)
            {
                if (aCPName.Count == 0)
                    return true;
            }
            else if (strRcmd == RCMD.sRCMD_STOP)
            {
                if (aCPName.Count == 0)
                    return true;
            }
            else if (strRcmd == RCMD.sRCMD_TOOL_VERIFICATION)
            {
                HashSet<string> required = new HashSet<string> { CPNAME.sCPN_TID, CPNAME.sCPN_TLoc, CPNAME.sCPN_Result };

                if (aCPName.Count == 3)
                {
                    bool hasAll = !required.Except(aCPName).Any();
                    return hasAll;
                }
            }
            else if (strRcmd == RCMD.sRCMD_MGZ_VERIFICATION)
            {
                HashSet<string> required = new HashSet<string> { CPNAME.sCPN_MGZID, CPNAME.sCPN_LOT_ID, CPNAME.sCPN_PN, CPNAME.sCPN_Result };

                if (aCPName.Count == 4)
                {
                    bool hasAll = !required.Except(aCPName).Any();
                    return hasAll;
                }
            }
            else if (strRcmd == RCMD.sRCMD_MAT_VERIFICATION)
            {
                HashSet<string> required = new HashSet<string> { CPNAME.sCPN_MATID, CPNAME.sCPN_TLoc, CPNAME.sCPN_Result };

                if (aCPName.Count == 3)
                {
                    bool hasAll = !required.Except(aCPName).Any();
                    return hasAll;
                }
            }
            else if (strRcmd == RCMD.sRCMD_CARRIER_VERIFICATION)
            {
                HashSet<string> required = new HashSet<string> { CPNAME.sCPN_CID, CPNAME.sCPN_LOT_ID, CPNAME.sCPN_Result,
                                                                 CPNAME.sCPN_REF_THK_AVG,     CPNAME.sCPN_REF_THK_MAX };
                //,
                //CPNAME.sCPN_REF_PCB_THK_AVG, CPNAME.sCPN_REF_PCB_THK_MAX,
                //CPNAME.sCPN_REF_TOP_THK_AVG, CPNAME.sCPN_REF_TOP_THK_MAX,
                //CPNAME.sCPN_REF_BTM_THK_AVG, CPNAME.sCPN_REF_BTM_THK_MAX};

                if (aCPName.Count == 5)
                {
                    bool hasAll = !required.Except(aCPName).Any();
                    return hasAll;
                }
            }
            else if (strRcmd == RCMD.sRCMD_LOT_VERIFICATION)
            {
                HashSet<string> required = new HashSet<string> { CPNAME.sCPN_LOT_ID, CPNAME.sCPN_PPID, CPNAME.sCPN_Qty,
                                                                 CPNAME.sCPN_CL,     CPNAME.sCPN_Result};

                if (aCPName.Count == 5)
                {
                    bool hasAll = !required.Except(aCPName).Any();
                    return hasAll;
                }
            }

            return false;
        }

        public void OnS2F4xHostCommandSend(int lMsgId, eHostCommandType hostcmd = eHostCommandType.Normal)
        {
            // OnRemoteCommand
            List<string> aSubStrip = new List<string>();
            List<byte> aCPAck = new List<byte>();
            List<string> aCPName = new List<string>();
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format($@"On{(hostcmd == eHostCommandType.Normal ? "S2F41" : "S2F49")}HostCommandSend()"));

            // result가 안내려오는 사이트는 체크안하기위해 true로 초기화
            bool bResult = true;
            byte nLocation = 0x00;
            byte nHcack = 0x00;
            string strRcmd = string.Empty;
            string strCPName = string.Empty;
            string strCPValue = string.Empty;
            string strMatId = string.Empty;
            string strLotId = string.Empty;
            string strPPID = string.Empty;
            string strQTY = string.Empty;
            string strErrorMessage = string.Empty;
            string strTableLoc = string.Empty;
            string strCarrierId = string.Empty;
            string strToolId = string.Empty;
            string strMgzId = string.Empty;
            string strPortNo = string.Empty;
            string strReason = string.Empty;
            byte nPortNo = 0x00;
            byte nMgzCount = 0x00;
            byte nUnitCount = 0x00;
            int i = 0;
            uint nQty = 0;

            // 2021-06-03 lhs Start : 변수명 변경
            //// 2020 01 30 skpark DF값을 받을 변수 선언 ----------------- start
            //string strDF_PCB_MAX = "", strDF_PCB_AVG = "";                   
            //// -------------------------------------------------------- end
            string strREF_THK_MAX = string.Empty;   // Eq에서 Host로 Upload한 값을 다시 받는 변수 (PCB or AF)
            string strREF_THK_AVG = string.Empty;   // Eq에서 Host로 Upload한 값을 다시 받는 변수 (PCB or AF)
            string strREF_PCB_THK_AVG = string.Empty;
            string strREF_PCB_THK_MAX = string.Empty;
            string strREF_TOP_THK_AVG = string.Empty;
            string strREF_TOP_THK_MAX = string.Empty;
            string strREF_BTM_THK_AVG = string.Empty;
            string strREF_BTM_THK_MAX = string.Empty;
            // 2021-06-03 lhs End

            string strSTRIPSTATUS = string.Empty;
            string strTARGET = string.Empty;
            string strPoint = string.Empty;

            mgem.GetListItemOpen(lMsgId);
                /* 20240220 JHL 추가 시작
                 * eHostCommandType Flag추가 Normal : Host Command(F41), Enhanced : Enhanced Remote Commnad(F49)
                 * F41, F49 동일 함수에서 처리 로직
                 * F49는 DATAID, OBJSPEC 아이템 추가
                 * 당장 사용처는 없어 보이기 때문에 Stack에서 제거만 해줌
                 */
                uint nDataId = 0;
                string strSpec = "";
                switch (hostcmd)
                {
                    default:
                    case eHostCommandType.Normal: break;
                    case eHostCommandType.Enhanced:
                        {
                            mgem.GetU4Item(lMsgId, ref nDataId);
                            mgem.GetAsciiItem(lMsgId, ref strSpec);
                            break;
                        }
                }
                /* 20240220 JHL 추가 끝*/

                mgem.GetAsciiItem(lMsgId, ref strRcmd);
                int nCntOfCP = mgem.GetListItemOpen(lMsgId);
                for (i = 0; i < nCntOfCP; i++)
                {
                    mgem.GetListItemOpen(lMsgId);
                        mgem.GetAsciiItem(lMsgId, ref strCPName);

                        aCPName.Add(strCPName);

                        if (strCPName == CPNAME.sCPN_MATID)                { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strMatId     = strCPValue; }   // A
                        else if (strCPName == CPNAME.sCPN_TID)             { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strToolId    = strCPValue; }   // A
                        else if (strCPName == CPNAME.sCPN_LOT_ID)          { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strLotId     = strCPValue; }   // A
                        else if (strCPName == CPNAME.sCPN_LOTID)           { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strLotId     = strCPValue; }   // A
                        else if (strCPName == CPNAME.sCPN_TLoc)            { mgem.GetU1Item(lMsgId,    ref nLocation);   strTableLoc  = nLocation.ToString(); }   // U1
                        else if (strCPName == CPNAME.sCPN_CID)             { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strCarrierId = strCPValue; }
                        else if (strCPName == CPNAME.sCPN_SID)             { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strCarrierId = strCPValue; }   // A
                        else if (strCPName == CPNAME.sCPN_Qty)             { mgem.GetU4Item(lMsgId,    ref nQty);        strQTY       = nQty.ToString(); }
                        else if (strCPName == CPNAME.sCPN_PPID)            { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strPPID      = strCPValue; }
                        else if (strCPName == CPNAME.sCPN_RecipeName)      { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strPPID      = strCPValue; }
                        else if (strCPName == CPNAME.sCPN_MGZID)           { mgem.GetAsciiItem(lMsgId, ref strCPValue);  strMgzId     = strCPValue; }
                        else if (strCPName == CPNAME.sCPN_PN)              { mgem.GetU1Item(lMsgId,    ref nPortNo);     strPortNo    = nPortNo.ToString(); }
                        else if (strCPName == CPNAME.sCPN_MgzCount)        { mgem.GetU1Item(lMsgId,    ref nMgzCount); }
                        else if (strCPName == CPNAME.sCPN_UnitCount)       { mgem.GetU1Item(lMsgId,    ref nUnitCount); }

                        // 2021-06-03 lhs Start : 변수명 변경
                        //// 2020 01 30 skpark DF받아서 변수로 값을 세팅하는 부분.  ------------ start
                        //else if (strCPName == GEM.sCPN_DF_PCB_MAX)  {   mgem.GetAsciiItem(lMsgId, ref strDF_PCB_MAX);                                       }
                        //else if (strCPName == GEM.sCPN_DF_PCB_AVG)  {   mgem.GetAsciiItem(lMsgId, ref strDF_PCB_AVG);                                       }
                        ////-----------------------------------------------------------------end 
                        else if (strCPName == CPNAME.sCPN_REF_THK_MAX)     { mgem.GetAsciiItem(lMsgId, ref strREF_THK_MAX); }
                        else if (strCPName == CPNAME.sCPN_REF_THK_AVG)     { mgem.GetAsciiItem(lMsgId, ref strREF_THK_AVG); }
                        else if (strCPName == CPNAME.sCPN_REF_PCB_THK_AVG) { mgem.GetAsciiItem(lMsgId, ref strREF_PCB_THK_AVG); }
                        else if (strCPName == CPNAME.sCPN_REF_PCB_THK_MAX) { mgem.GetAsciiItem(lMsgId, ref strREF_PCB_THK_MAX); }
                        else if (strCPName == CPNAME.sCPN_REF_TOP_THK_AVG) { mgem.GetAsciiItem(lMsgId, ref strREF_TOP_THK_AVG); }
                        else if (strCPName == CPNAME.sCPN_REF_TOP_THK_MAX) { mgem.GetAsciiItem(lMsgId, ref strREF_TOP_THK_MAX); }
                        else if (strCPName == CPNAME.sCPN_REF_BTM_THK_AVG) { mgem.GetAsciiItem(lMsgId, ref strREF_BTM_THK_AVG); }
                        else if (strCPName == CPNAME.sCPN_REF_BTM_THK_MAX) { mgem.GetAsciiItem(lMsgId, ref strREF_BTM_THK_MAX); }
                        else if (strCPName == CPNAME.sCPN_STRIPSTATUS)     { mgem.GetAsciiItem(lMsgId, ref strSTRIPSTATUS); }
                        else if (strCPName == CPNAME.sCPN_TARGET)          { mgem.GetAsciiItem(lMsgId, ref strTARGET); }
                        else if (strCPName == CPNAME.sCPN_POINT1)          { mgem.GetAsciiItem(lMsgId, ref strPoint); }
                        else if (strCPName == CPNAME.sCPN_POINT2)          { mgem.GetAsciiItem(lMsgId, ref strPoint); }
                        else if (strCPName == CPNAME.sCPN_POINT3)          { mgem.GetAsciiItem(lMsgId, ref strPoint); }
                        else if (strCPName == CPNAME.sCPN_POINT4)          { mgem.GetAsciiItem(lMsgId, ref strPoint); }
                        else if (strCPName == CPNAME.sCPN_POINT5)          { mgem.GetAsciiItem(lMsgId, ref strPoint); }
                        else if (strCPName == CPNAME.sCPN_POINT6)          { mgem.GetAsciiItem(lMsgId, ref strPoint); }
                        else if (strCPName == CPNAME.sCPN_STATUS)          { mgem.GetBoolItem(lMsgId,  ref bResult); }
                        else if (strCPName == CPNAME.sCPN_ALLOWED)         { mgem.GetBoolItem(lMsgId,  ref bResult); }
                        else if (strCPName == CPNAME.sCPN_REASON)          { mgem.GetAsciiItem(lMsgId, ref strReason); }
                        // 2021-06-03 lhs End
                        else if (strCPName == CPNAME.sCPN_Result)
                        {
                            mgem.GetListItemOpen(lMsgId);                  // <L
                                mgem.GetBoolItem(lMsgId, ref bResult);        //      <BOOL
                                mgem.GetAsciiItem(lMsgId, ref strCPValue);     //      <A
                                strErrorMessage = strCPValue;
                            mgem.GetListItemClose(lMsgId);                 // >
                        }
                        else if (strCPName == CPNAME.sCPN_CL)  // Carrier List
                        {
                            int nCntOfSubSt = mgem.GetListItemOpen(lMsgId);   // <L
                                for (int j = 0; j < nCntOfSubSt; j++)
                                {
                                    string strSubst = "";
                                    mgem.GetAsciiItem(lMsgId, ref strSubst);        //      <A
                                    aSubStrip.Add(strSubst);
                                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, strSubst);
                                }
                            mgem.GetListItemClose(lMsgId);                      // >
                        }
                        else //------------- 존재하지 않는 CPNAME ----------
                        {
                            nHcack = 3;
                            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("------ 존재하지 않는 CPNAME -----{0}", strCPName));
                        }
                    mgem.GetListItemClose(lMsgId);
                }
                mgem.GetListItemClose(lMsgId);
            mgem.GetListItemClose(lMsgId);


            if ((strRcmd != RCMD.sRCMD_LOT_VERIFICATION) && (strRcmd != RCMD.sRCMD_CARRIER_VERIFICATION) &&
                (strRcmd != RCMD.sRCMD_MAT_VERIFICATION) && (strRcmd != RCMD.sRCMD_PP_SELECT)            &&
                (strRcmd != RCMD.sRCMD_TOOL_VERIFICATION)&& (strRcmd != RCMD.sRCMD_MGZ_VERIFICATION)     &&
                (strRcmd != RCMD.sRCMD_MGZ_START)        && (strRcmd != RCMD.sRCMD_START)                && 
                (strRcmd != RCMD.sRCMD_STOP)             && (strRcmd != RCMD.sRCMD_STRIP_VERIFICATION)   &&
                (strRcmd != RCMD.sRCMD_CARRIER_INFO)     && (strRcmd != RCMD.sRCMD_WIP_LOAD)             && 
                (strRcmd != RCMD.sRCMD_WIP_REJECT)       && (strRcmd != RCMD.sRCMD_START_ALLOWED))
            { nHcack = 1; }

            if (nHcack == 0)
            {
                if (CheckRequiredCPName(strRcmd, aCPName))
                    nHcack = 0;
                else
                    nHcack = 10; //0x10
            }

            if (nHcack != 0)
            {
                //존재하지 않는 RCMD인 경우, NACK를 보내고 함수를 종료한다. // 2019 05 10
                //S2F41의 NAC 응답을 먼저 보냄.  
                //-------------------------------------------------------------------------------
                //-------------------------------------------------------------------------------
#if true
                int sMsgId = mgem.CreateReplyMsg(lMsgId);

                mgem.OpenListItem(sMsgId);
                    mgem.AddBinaryItem(sMsgId, nHcack);
                    mgem.OpenListItem(sMsgId);
                    mgem.CloseListItem(sMsgId);
                mgem.CloseListItem(sMsgId);
                mgem.SendMsg(sMsgId);
#else
                byte nCPACK = 0x00;
                string strParm = "";
                ////////////////////////////////////////////////////////////////////////////////
                int rMsgId = mgem.CreateReplyMsg(lMsgId);
                mgem.OpenListItem(rMsgId);
                {
                    mgem.AddBinaryItem(rMsgId, nHcack);
                    mgem.OpenListItem(rMsgId);
                    {
                        if (nHcack == 0x03)
                        {
                            for (int z = 0; z < nCntOfCP; z++)
                            {
                                mgem.OpenListItem(rMsgId);
                                {
                                    strParm = aCPName[z];

                                    switch (strRcmd)
                                    {
                                        case RCMD.sRCMD_STOP:
                                            break;
                                        case RCMD.sRCMD_START:
                                            break;
                                        case RCMD.sRCMD_LOT_VERIFICATION:
                                            if (strParm == CPNAME.sCPN_Result || strParm == CPNAME.sCPN_PPID || strParm == CPNAME.sCPN_CL
                                                || strParm == CPNAME.sCPN_Qty || strParm == CPNAME.sCPN_LOTID)
                                                nCPACK = 0x00;
                                            else
                                                nCPACK = 0x01;

                                            break;
                                        case RCMD.sRCMD_CARRIER_VERIFICATION:
                                            if (strParm == CPNAME.sCPN_CID || strParm == CPNAME.sCPN_LOT_ID || strParm == CPNAME.sCPN_Result
                                                || strParm == CPNAME.sCPN_REF_THK_AVG || strParm == CPNAME.sCPN_REF_THK_MAX
                                                || strParm == CPNAME.sCPN_REF_PCB_THK_AVG || strParm == CPNAME.sCPN_REF_PCB_THK_MAX
                                                || strParm == CPNAME.sCPN_REF_TOP_THK_AVG || strParm == CPNAME.sCPN_REF_TOP_THK_MAX
                                                || strParm == CPNAME.sCPN_REF_BTM_THK_AVG || strParm == CPNAME.sCPN_REF_BTM_THK_MAX)
                                                nCPACK = 0x00;
                                            else
                                                nCPACK = 0x01;

                                            break;
                                        case RCMD.sRCMD_MAT_VERIFICATION:
                                            if (strParm == CPNAME.sCPN_MATID || strParm == CPNAME.sCPN_TLoc || strParm == CPNAME.sCPN_Result)
                                                nCPACK = 0x00;
                                            else
                                                nCPACK = 0x01;

                                            break;
                                        case RCMD.sRCMD_MGZ_VERIFICATION:
                                            if (strParm == CPNAME.sCPN_MGZID || strParm == CPNAME.sCPN_LOT_ID || strParm == CPNAME.sCPN_PN || strParm == CPNAME.sCPN_Result)
                                                nCPACK = 0x00;
                                            else
                                                nCPACK = 0x01;

                                            break;
                                        case RCMD.sRCMD_TOOL_VERIFICATION:
                                            if (strParm == CPNAME.sCPN_TID || strParm == CPNAME.sCPN_TLoc || strParm == CPNAME.sCPN_Result)
                                                nCPACK = 0x00;
                                            else
                                                nCPACK = 0x01;

                                            break;
                                        case RCMD.sRCMD_PP_SELECT:
                                            if (strParm == CPNAME.sCPN_PPID)
                                                nCPACK = 0x00;
                                            else
                                                nCPACK = 0x01;

                                            break;
                                        case RCMD.sRCMD_STRIP_VERIFICATION:
                                            break;
                                        case RCMD.sRCMD_WIP_LOAD:
                                        case RCMD.sRCMD_CARRIER_INFO:
                                            break;
                                        case RCMD.sRCMD_WIP_REJECT:
                                            break;
                                        case RCMD.sRCMD_MGZ_START:
                                            break;
                                        case RCMD.sRCMD_START_ALLOWED:
                                            break;

                                    }
                                    mgem.AddAsciiItem(rMsgId, strParm, strParm.Length);
                                    mgem.AddBinaryItem(rMsgId, nCPACK);
                                }
                                mgem.CloseListItem(rMsgId);
                            }
                        }
                    }
                    mgem.CloseListItem(rMsgId);
                }
                mgem.CloseListItem(rMsgId);
                mgem.SendMsg(rMsgId);
                /////////////////////////////////////////////////////////////////////////////////////////////////
#endif
                // Nack 일경우 MAT 와 Tool 은 Clear 을 진행 한다.
                RCMD_Fail_Data_Clear(strTableLoc, strRcmd);
                return;
            }

            // Local일 경우 Command 수행안함. Huawei WIP_LOAD / WIP_REJECT예외
            if (gemEqStatus.iControlState.Equals((int)GemEnum.eControlStatus.Local))
            {
                if (strRcmd.Equals(RCMD.sRCMD_WIP_LOAD) == false || strRcmd.Equals(RCMD.sRCMD_WIP_REJECT) == false)
                {
                    nHcack = (byte)GemEnum.HCACK.Cmd_NotAccepted;
                    S2F4xHostCommandAck(lMsgId, nHcack);
                }
            }

            HostMagazineInfo hostMagazine = new HostMagazineInfo();
            if (strRcmd == RCMD.sRCMD_MGZ_VERIFICATION)
            {
                hostMagazine = new HostMagazineInfo
                {
                    sMagazineId     = strMgzId,
                    sLotId          = strLotId,
                    sRecipeName     = strPPID,
                    iPortNo         = nPortNo,
                    iMagazineCount  = nMgzCount,
                    iUnitCount      = nUnitCount,
                    bResult         = bResult,

                };
            }

            // nHcack 
            // 0 - OK, 1 - cmd Does Not Exist, 2- Can't Permomence now, 3- Para is Invalid, 4- Permon late, 5- already run reject;
            switch (strRcmd)
            {
                case RCMD.sRCMD_STOP:
                    RCMD_STOP(lMsgId, nHcack);
                    break;
                case RCMD.sRCMD_START:
                    RCMD_START(lMsgId, nHcack);
                    break;
                case RCMD.sRCMD_LOT_VERIFICATION:
                    RCMD_LOT_VERIFICATION(lMsgId, nHcack, bResult, strPPID, aSubStrip, nQty, strLotId);
                    break;
                case RCMD.sRCMD_CARRIER_VERIFICATION:
                    RCMD_CARRIER_VERIFICATION(lMsgId, nHcack, bResult, strCarrierId, strLotId,
                        strREF_THK_MAX, strREF_THK_AVG, strREF_PCB_THK_MAX, strREF_PCB_THK_AVG, strREF_TOP_THK_MAX, strREF_TOP_THK_AVG, strREF_BTM_THK_MAX, strREF_BTM_THK_AVG);
                    break;
                case RCMD.sRCMD_MAT_VERIFICATION:
                    RCMD_MAT_VERIFICATION(lMsgId, nHcack, bResult, strTableLoc, strMatId, strErrorMessage);
                    break;
                case RCMD.sRCMD_MGZ_VERIFICATION:
                    RCMD_MAGAZINE_VERIFICATION(lMsgId, nHcack, bResult, strPortNo, strMgzId, strLotId, strErrorMessage, hostMagazine);
                    break;
                case RCMD.sRCMD_TOOL_VERIFICATION:
                    RCMD_TOOL_VERIFICATION(lMsgId, nHcack, bResult, strTableLoc, strToolId, strErrorMessage);
                    break;
                case RCMD.sRCMD_PP_SELECT:
                    RCMD_PP_SELECT(lMsgId, nHcack, strPPID);
                    break;
                case RCMD.sRCMD_STRIP_VERIFICATION:
                    RCMD_STRIP_VERIFICATION(lMsgId, nHcack, strCarrierId, strSTRIPSTATUS, strTARGET, strLotId);
                    break;
            }
        }
        public void S2F4xHostCommandAck(int lMsgId, byte nHcack, eHostCommandType hostcmd = eHostCommandType.Normal)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format($@"On{(hostcmd == eHostCommandType.Normal ? "S2F42" : "S2F50")}HostCommandAck()"));

            int rMsgId = mgem.CreateReplyMsg(lMsgId);
            mgem.OpenListItem(rMsgId);
                mgem.AddBinaryItem(rMsgId, nHcack);
                mgem.OpenListItem(rMsgId);
                mgem.CloseListItem(rMsgId);
            mgem.CloseListItem(rMsgId);
            mgem.SendMsg(rMsgId);
        }
        public void RCMD_STOP(int lMsgId, byte nHcack)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "RCMD_STOP()");

            if (Data.State != EState.AUTO)
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Auto Run 상태가 아닌데 Stop 명령 내려옴. CSQ_Main.It.m_iStat {0}", Data.State));
                nHcack = 5;
            }
            else
            {
                //LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Auto Run 상태 Stop 명령 내려옴. CSQ_Main.It.m_iStat {0}", CVAR.EqStatus));
                //임시배주영 CSQ_Main.It.m_bBtStop = true;
                //CVAR.mKeyGui.bStop_flag = false;
                GEM.isCmdStop = true;
                nHcack = 0;
            }
            //임시배주영 CSQ_Main.It.m_nRCMDRecv = -1;   // HOST로부터 START외의 값을 수신받았다.

            S2F4xHostCommandAck(lMsgId, nHcack);
        }
        public void RCMD_START(int lMsgId, byte nHcack)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "RCMD_START()");

            if (Data.State == EState.ERROR)
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Error 일때 Start 명령 내려옴. CSQ_Main.It.m_iStat {0}", Data.State));
                nHcack = 2;
            }
            else if (Data.State == EState.MANUAL)
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Manual 구동 일때 Start 명령 내려옴. CSQ_Main.It.m_iStat {0}", Data.State));
                nHcack = 2;
            }
            else if ((Data.State == EState.INITIAL) || (Data.State == EState.ToSTOP))
            {// 여기가 Start 성공 하는 곳
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Idle or Stop 일때 Start 명령 내려옴. CSQ_Main.It.m_iStat {0}", Data.State));


                // CE 인증용은 AUTO Key 상태여야 전환이 가능하다
                //if (CLicense.SafetyLevel == ESafetyLevel.CE)
                //{
                //    // AUTO mode로 Key가 선택되어있지 않다면
                //    if (!HwMngr.Io.Get(EIo.X_SYS_AutoModeCheck))
                //    {
                //        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"CE Safety,  Key 위치가 AUTO mode가 아닐때 Start 명령 내려옴.");
                //        nHcack = 2;
                //    }
                //    else
                //    {
                //        CVAR.mKeyGui.bAuto_key = true;              // 정상적으로 AUTO 진행
                //        nHcack = 0;
                //    }
                //}
                //else
                {
                    //임시배주영 CSQ_Main.It.m_bBtStart = true;
                    //CVAR.mKeyGui.bAuto_key = true;

                    // 2020-10-19, jhLee : SPIL CS, 설비 AUTO 전환시 RCMD 이용
                    //임시배주영 CSQ_Main.It.m_nRCMDRecv = 1;   // HOST로부터 START 리모트명령을 수신받았다.
                    nHcack = 0;
                }
            }
            else
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Idle or Stop 아닐때 Start 명령 내려옴. CSQ_Main.It.m_iStat {0}", Data.State));
                nHcack = 2;
            }

            S2F4xHostCommandAck(lMsgId, nHcack);
        }
        public void RCMD_PP_SELECT(int lMsgId, byte nHcack, string strPPID)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "RCMD_PP_SELECT()");

            if (isExistRecipe(strPPID) == true)
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format(" {0} Recipe 내려옴.", strPPID));
                //현재 설비 상태 체크
                nHcack = _check_RecipeChangeStatus();

                if (nHcack == 0x00)
                {
                    nHcack = (byte)ACKC7.Accepted;
                }
            }
            else
            {// 레시피가 존재하지 않음
                nHcack = (byte)ACKC7.PPID_not_found;
            }

            if (nHcack != 0)
                S2F4xHostCommandAck(lMsgId, nHcack);

            if ((nHcack == 0))
            {
                // 레시피 변경 알려줘야함
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("레시피 변경 지령이 들어온 상황"));

                GEM.sChangeRecipeId = Path.Combine(RecipePath, strPPID);
                GEM.isChangeRecipe = true;
                GEM.iRcmdMsgId = lMsgId;

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("[PP-SELECT]  GEM.isChangeRecipe = {0} GEM.sChangeRecipeId = {1}", GEM.isChangeRecipe, GEM.sChangeRecipeId));
            }
        }
        public void RCMD_TOOL_VERIFICATION(int lMsgId, byte nHcack, bool bResult, string strTableLoc, string strToolId, string strErrorMessage)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "RCMD_TOOL_VERIFICATION()");

            if (bResult == true)
            {
                if (strTableLoc == "1")
                {
                    if (strToolId != Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sNew_Tool_Name[0])
                    {
                        nHcack = 3;
                        // Verify Nack 발생 시 초기화 진행 20200430 LCY
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"nHcack = 3; 다운로드 Tool ID {strToolId} != sNew_Tool_Name[0] {Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sNew_Tool_Name[0]}");
                        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Name[0] = "";

                        Data.SecsGem_Data.nChk_WhlChangeState = EToolChangeState.FAIL;
                    }
                    else
                    {
                        nHcack = 0;
                        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Name[0] = strToolId;// 현재 내려 받은 Tool ID
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("1 > {0} Lot ID  내려옴.", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name));

                        Data.SecsGem_Data.nChk_WhlChangeState = EToolChangeState.PASS;
                    }
                }
                else if (strTableLoc == "2")
                {
                    if (strToolId != Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sNew_Tool_Name[1])
                    {
                        nHcack = 3;
                        // Verify Nack 발생 시 초기화 진행 20200430 LCY
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("nHcack = 3; 다운로드 Tool ID {0} != sNew_Tool_Name[1]  {1}", strToolId, Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sNew_Tool_Name[1]));
                        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Name[1] = "";

                        Data.SecsGem_Data.nChk_WhlChangeState = EToolChangeState.FAIL;
                    }
                    else
                    {
                        nHcack = 0;
                        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Tool_Name[1] = strToolId;// 현재 내려 받은 Tool ID
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("2 >  {0} Lot ID  내려옴.", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name));

                        Data.SecsGem_Data.nChk_WhlChangeState = EToolChangeState.PASS;
                    }
                }
                else
                {
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("nHcack = 3; 다운로드 strTableLoc {0} ", strTableLoc));
                    nHcack = 3;

                    Data.SecsGem_Data.nChk_WhlChangeState = EToolChangeState.FAIL;
                }
            }
            else
            {
                Data.SecsGem_Data.qTerminal_Msg.Enqueue(strErrorMessage);
                //sgfrmMsg.Display();

                //sgfrmMsg.AddString(strErrorMessage);
                //sgfrmMsg.Show();
                nHcack = 0;
            }

            S2F4xHostCommandAck(lMsgId, nHcack);

            if ((nHcack == 0) && (bResult == true))
            {
                // Tool, Wheel Verifaction 진행 
                // 장비 GUI 에서 변경 요청 -> Host 에서 응답 -> 장비에서 회신
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("장비 GUI 에서 변경 요청 -> Host 에서 응답 -> 장비에서 회신"));

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Sg1_ID), eSVID.Tool_Sg1_ID.ToString(), "");
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Sg2_ID), eSVID.Tool_Sg2_ID.ToString(), "");

                if (strTableLoc == "1")
                {
                    Data.LotInfo.sCurr_LToolId = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[0];
                    Data.LotInfo.sLToolId = Data.LotInfo.sCurr_LToolId;
                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg1_ID), eSVID.Wheel_Sg1_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Wheel_Name[0]);
                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Sg1_ID),  eSVID.Tool_Sg1_ID.ToString(),  Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[0]);
                }
                else if (strTableLoc == "2")
                {
                    Data.LotInfo.sCurr_RToolId = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[1];
                    Data.LotInfo.sRToolId = Data.LotInfo.sCurr_RToolId;
                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg2_ID), eSVID.Wheel_Sg2_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Wheel_Name[1]);
                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Sg2_ID),  eSVID.Tool_Sg2_ID.ToString(),  Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[1]);
                }
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_Tool_1_ID), eSVID.Current_Loaded_Tool_1_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[0]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_Tool_2_ID), eSVID.Current_Loaded_Tool_2_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[1]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg1_ID),             eSVID.Wheel_Sg1_ID.ToString(),             Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[0]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg2_ID),             eSVID.Wheel_Sg2_ID.ToString(),             Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[1]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Loc),                 eSVID.Tool_Loc.ToString(),                 strTableLoc);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Table_Location),           eSVID.Table_Location.ToString(),           strTableLoc);

                SendEventReport(GemEnum.eCEID.Tool_Verified);
                SendEventReport(GemEnum.eCEID.Tool_Changed);
            }
        }
        public void RCMD_MAGAZINE_VERIFICATION(int lMsgId, byte nHcack, bool bResult, string strPortNo, string strMgzId, string strlotId, string strErrorMessage, HostMagazineInfo hostMagazine)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"RCMD_MAGAZINE_VERIFICATION(RESULT:{bResult}, PORTNO:{hostMagazine.iPortNo}, MGZID:{hostMagazine.sMagazineId}, LOTID:{hostMagazine.sLotId})");
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"hostMagazine  sMagazineId = {hostMagazine.sMagazineId}, sLotId = {hostMagazine.sLotId}, sRecipeName = {hostMagazine.sRecipeName}," +
                $"iPortNo = {hostMagazine.iPortNo}, iMagazineCount = {hostMagazine.iMagazineCount}, iUnitCount = {hostMagazine.iUnitCount}, bResult = {hostMagazine.bResult})");
            if (bResult == true)
            {
                if (hostMagazine.iPortNo.Equals((int)GemEnum.eMGZPort.LOADER))   // Loader Port
                {
                    if (hostMagazine.sMagazineId != Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].sLD_MZ_ID)
                    {
                        nHcack = (int)GemEnum.HCACK.MagazineId_Mismatch;
                        Data.SecsGem_Data.nLdMGZ_Check = (int)GemEnum.eMgzVerifyCheck.MgzIdMismatch;
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"보고된 Magazine ID와 일치하지 않음 sLD_MZ_ID:{Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].sLD_MZ_ID} / MGZ_ID:{hostMagazine.sMagazineId}");
                    }
                    else { Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].sLD_New_MZ_ID = hostMagazine.sMagazineId; }

                }
                else if (hostMagazine.iPortNo.Equals((int)GemEnum.eMGZPort.GOOD))  // Unloader Good Port
                {
                    if (hostMagazine.sMagazineId != Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_MZ_ID)
                    {
                        nHcack = (int)GemEnum.HCACK.MagazineId_Mismatch;
                        Data.SecsGem_Data.nMGZ_Check = (int)GemEnum.eMgzVerifyCheck.MgzIdMismatch;
                    }
                    else { Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sLD_New_MZ_ID = hostMagazine.sMagazineId; }
                }
                else if (hostMagazine.iPortNo.Equals(((int)GemEnum.eMGZPort.NG).ToString()))  // Unloader NG Port
                {
                    nHcack = (int)GemEnum.HCACK.Reject;
                }
            }
            else
            {
                if (hostMagazine.iPortNo.Equals((int)GemEnum.eMGZPort.LOADER))
                {
                    Data.SecsGem_Data.nLdMGZ_Check = (int)GemEnum.eMgzVerifyCheck.ValidationFail; ;// Loader 시퀸스 에러
                }
                else if (hostMagazine.iPortNo.Equals(((int)GemEnum.eMGZPort.GOOD).ToString()))  // Unloader Good Port
                {
                    Data.SecsGem_Data.nMGZ_Check = (int)GemEnum.eMgzVerifyCheck.ValidationFail;// Unloader 시퀸스 에러
                }
                nHcack = (int)GemEnum.HCACK.At_least_One_parameter_is_invalid;
            }

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"S2F42 MAGAZINE_VERIFICATION {nHcack}");
            S2F4xHostCommandAck(lMsgId, nHcack);

            if ((nHcack == 0) && (bResult == true))
            {
                // MGZ Verifaction 진행 
                // 장비 변경 요청 -> Host 에서 응답 -> 장비에서 회신                
                if (hostMagazine.iPortNo.Equals((int)GemEnum.eMGZPort.LOADER))
                {// Loader Mgz Verifyed 

                    Data.SecsGem_Data.sH_LotName = hostMagazine.sLotId;
                    Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK/*1*/, 0].sLD_New_MZ_ID = hostMagazine.sMagazineId;
                    Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK/*1*/, 0].sLot_Name     = hostMagazine.sLotId;

                    Data.LotInfo.sGMgzId = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ/*4*/, 0].sLD_New_MZ_ID;

                    SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.LD_Magazine_ID),  eBSVID.LD_Magazine_ID.ToString(),  Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK/*1*/, 0].sLD_New_MZ_ID);
                    SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), hostMagazine.iPortNo.ToString());

                    GEM.hostMagazineInfo = hostMagazine;
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("장비 변경 요청 -> Host 에서 응답 -> 장비에서 회신 , strPortNo -> 3(Loader)"));

                    Data.SecsGem_Data.nLdMGZ_Check = (int)GemEnum.eMgzVerifyCheck.Complete; // 2 - 시퀸스 계속 진행

                    SendEventReport(GemEnum.eCEID.Magazine_Verified);
                    SendEventReport(GemEnum.eCEID.Magazine_Started);
                }
                else
                {// Unloader Mgz Verifyed
                    if (hostMagazine.iPortNo.Equals((int)GemEnum.eMGZPort.GOOD))
                    {
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("장비 변경 요청 -> Host 에서 응답 -> 장비에서 회신 , strPortNo -> 1"));
                        Data.LotInfo.sGMgzId = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sULD_New_MZ_ID;

                        Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sLD_New_MZ_ID = hostMagazine.sMagazineId;
                        Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sLot_Name     = hostMagazine.sLotId;

                        SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID), eSVID.Magazine_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sULD_New_MZ_ID);

                        gemData.m_pMgzGoodCarrierList.SetMgzID(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sULD_New_MZ_ID);
                        gemData.m_pMgzGoodCarrierList.SetLotID(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sLot_Name);
                    }
                    else if (hostMagazine.iPortNo.Equals((int)GemEnum.eMGZPort.NG))
                    {
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("장비 변경 요청 -> Host 에서 응답 -> 장비에서 회신, strPortNo = 2"));

                        Data.LotInfo.sNMgzId = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sULD_New_MZ_ID;

                        SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID), eSVID.Magazine_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sULD_New_MZ_ID);

                        gemData.m_pMgzNGCarrierList.ClearCarrier();                                 // 2019 11 27 skpark
                        gemData.m_pMgzNGCarrierList.SetMgzID(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sULD_New_MZ_ID);  // unload mgz id 
                        gemData.m_pMgzNGCarrierList.SetLotID(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT/*23*/, 0].sLot_Name);
                    }

                    Data.SecsGem_Data.nMGZ_Check = (int)GemEnum.eMgzVerifyCheck.Complete; // 2 - 시퀸스 계속 진행

                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Port_Number), eSVID.MGZ_Port_Number.ToString(), hostMagazine.iPortNo.ToString());

                    SendEventReport(GemEnum.eCEID.Magazine_Verified);
                    SendEventReport(GemEnum.eCEID.Magazine_Started);
                }
            }
        }
        public void RCMD_MAT_VERIFICATION(int lMsgId, byte nHcack, bool bResult, string strTableLoc, string strMatId, string strErrorMessage)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "RCMD_MAT_VERIFICATION()");

            if (bResult == true)
            {
                if (strTableLoc == "1")
                {
                    if (strMatId != Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sNew_Dress_Name[0])
                    {
                        nHcack = 3;
                        // Verify Nack 발생 시 초기화 진행 20200430 LCY
                        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[0] = "";
                        Data.SecsGem_Data.nChk_DrsChangeState = EToolChangeState.FAIL;
                    }
                    else
                    {
                        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[0] = strMatId;// 현재 내려 받은 Dress ID
                        Data.SecsGem_Data.nChk_DrsChangeState = EToolChangeState.PASS;
                    }
                }
                else if (strTableLoc == "2")
                {
                    if (strMatId != Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sNew_Dress_Name[1])
                    {
                        nHcack = 3;
                        // Verify Nack 발생 시 초기화 진행 20200430 LCY
                        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[1] = "";
                        Data.SecsGem_Data.nChk_DrsChangeState = EToolChangeState.FAIL;
                    }
                    else
                    {
                        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[1] = strMatId;// 현재 내려 받은 Dress ID
                        Data.SecsGem_Data.nChk_DrsChangeState = EToolChangeState.PASS;
                    }
                }

            }
            else
            {
                Data.SecsGem_Data.qTerminal_Msg.Enqueue(strErrorMessage);
                //sgfrmMsg.Display();
                nHcack = 0;
            }

            S2F4xHostCommandAck(lMsgId, nHcack);

            if ((nHcack == 0) && (bResult == true))
            {
                // Dress Verifaction 진행 
                // 장비 GUI 에서 변경 요청 -> Host 에서 응답 -> 장비에서 회신
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("장비 GUI 에서 변경 요청 -> Host 에서 응답 -> 장비에서 회신"));
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL1_ID), eSVID.MATL1_ID.ToString(), "");
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL2_ID), eSVID.MATL2_ID.ToString(), "");

                if (strTableLoc == "1")
                {
                    Data.LotInfo.sCurr_LDrsId = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[0];
                    //Data.LotInfo.sCurr_LDrsId = strMatId;
                    Data.LotInfo.sLDrsId = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[0];
                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL1_ID), eSVID.MATL1_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[0]);
                }
                else if (strTableLoc == "2")
                {
                    Data.LotInfo.sCurr_RDrsId = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[1];
                    //Data.LotInfo.sCurr_RDrsId = strMatId;
                    Data.LotInfo.sRDrsId = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[1];
                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL2_ID), eSVID.MATL2_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[1]);
                }
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_MATL1_ID), eSVID.Current_Loaded_MATL1_ID.ToString(),  Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[0]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Loaded_MATL2_ID), eSVID.Current_Loaded_MATL2_ID.ToString(),  Data.Gem_Strip_Data[(int)EDataShift.EQ_READY/*0*/, 0].sCurr_Dress_Name[1]);

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL_Loc),                eSVID.MATL_Loc.ToString(),                 strTableLoc);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Table_Location),          eSVID.Table_Location.ToString(),           strTableLoc);

                SendEventReport(GemEnum.eCEID.Material_Verified);
                SendEventReport(GemEnum.eCEID.Material_Changed);
            }
        }
        public void RCMD_CARRIER_VERIFICATION(int lMsgId, byte nHcack, bool bResult, string strCarrierId, string strLotId,
            string strREF_THK_MAX, string strREF_THK_AVG, string strREF_PCB_THK_MAX, string strREF_PCB_THK_AVG,
            string strREF_TOP_THK_MAX, string strREF_TOP_THK_AVG, string strREF_BTM_THK_MAX, string strREF_BTM_THK_AVG)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "CARRIER_VERIFICATION()");

            bool CarrierIdvalid = false;
            int unitNo = -1;
            int UNIT_MAX = 3;

            for (int i = 0; i < UNIT_MAX; i++)
            {
                if (Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, i].sInRail_Strip_ID == strCarrierId)
                {
                    CarrierIdvalid = true;
                    unitNo = i;
                }
            }

            if (bResult != true)
            {
                if (CarrierIdvalid != true)
                {
                    Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.StripVerifyError; // -3 - 시퀸스 에러 진행
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("읽지 않은 Carrier ID 의 Carrier Validation이 내려옴."));
                    nHcack = 3;
                }
                else
                {
                    Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.StripVerifyError; // -3 - 시퀸스 에러 진행
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("else 읽지 않은 Carrier ID 의 Carrier Validation이 내려옴."));
                    nHcack = 3;
                }
            }
            else
            {
                if (gemData.m_pHostLot.Count > 0)
                {
                    // if (LotManager.GetStrip("lotid", strCarrierId) == null)
                    if (gemData.m_pHostLot.IsExsitCarrier(strCarrierId) != true)
                    {
                        Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.StripVerifyError; // -3 - 시퀸스 에러 진행
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("LOT List에 존재 하지 않는 Carrier ID 의 Carrier Validation이 내려옴."));
                        nHcack = 5;
                    }
                    else if (gemData.m_pReadCarrierList.IsExsitCarrier(strCarrierId) == true)
                    {
                        // 2020 01 30 skpark 
                        // to do --> strDF_PCB_MIN, strDF_TOP_MIN , strDF_BOTTOM_MIN등 받은 값을 검증하여
                        // 가능한 경우 작업 진행. 가능하지 않은 경우 Alarm 처리.
                        if (CarrierIdvalid != true)
                        {
                            Data.SecsGem_Data.qTerminal_Msg.Enqueue(string.Format("Strip ID Not Same Up -> {0}, Down ->  {1}", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID, strCarrierId));
                            //sgfrmMsg.Display();
                            nHcack = 3;
                        }
                        else
                        {
                            Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID = strCarrierId;// 현재 내려 받은 Carrid ID
                                                                                                                          // 2020.09.11 JSKim St
                                                                                                                          //Data.Gem_Strip_Data[4,0].fMeasure_New_Max_Data[0]  = double.Parse(strDF_PCB_MAX);  
                                                                                                                          //Data.Gem_Strip_Data[4,0].fMeasure_New_Avr_Data[0]  = double.Parse(strDF_PCB_AVG);

                            if (string.IsNullOrWhiteSpace(strREF_PCB_THK_AVG) || string.IsNullOrWhiteSpace(strREF_PCB_THK_MAX))
                            {
                                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].fMeasure_Max_Data[(int)EPoint.DF] = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].fMeasure_New_Max_Data[(int)EPoint.DF] = double.Parse(strREF_THK_MAX);  // lhs 확인 필요
                                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].fMeasure_Avr_Data[(int)EPoint.DF] = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].fMeasure_New_Avr_Data[(int)EPoint.DF] = double.Parse(strREF_THK_AVG);
                            }

                            // 2020.09.11 JSKim Ed
                            Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkStripVerify; // 3 -  시퀸스 진행

                            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("FrmGEM  Data.SecsGem_Data.nStrip_Check = 3, Data.Gem_Strip_Data[4,0].sInRail_Verified_Strip_ID = {0}, Measure Min = {1}, Max = {2}, Avg = {3}, Max/Avr = {4}",
                                                                 Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Verified_Strip_ID,
                                                                 Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].fMeasure_Min_Data[(int)EPoint.DF],
                                                                 Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].fMeasure_Max_Data[(int)EPoint.DF],
                                                                 Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].fMeasure_Avr_Data[(int)EPoint.DF],
                                                                 Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].nDF_User_New_Mode));

                            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("{0}", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Verified_Strip_ID + "Carrier ID  내려옴."));
                            nHcack = 0;
                            //20191023
                            ////Pick 승인
                            //CSq_OnP.It.m_bPickOK = true;
                        }
                    }
                    else
                    {// only 1st Strip 
                        Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Verified_Strip_ID = strCarrierId;
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format(" 00 Data.Gem_Strip_Data[4,0].sInRail_Verified_Strip_ID {0}", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Verified_Strip_ID));
                    }
                }
                else
                {
                    if (gemData.m_sCCarID != strCarrierId)
                    {
                        nHcack = 3;
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "m_sCCarID != 읽지 않은 Carrier ID 의 Carrier Validation이 내려옴.");
                    }
                }
            }


            S2F4xHostCommandAck(lMsgId, nHcack);

            if ((bResult == true) && (nHcack == 0))
            {
                // 1. Strip ID 보고 완료
                // 2. Lot ID - Varification 완료
                // 3. Strip Varication 완료 후  투입 시작

                // 3- 1) Strip Varification 완료 보고
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("3- 1) Strip Varification 완료 보고 "));
                gemData.m_pValidCarrierList.AddCarrier(strLotId, Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Verified_Strip_ID);
                gemData.m_pHostLot.SetStripStatus(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Verified_Strip_ID, Convert.ToInt32(GemEnum.eCarrierStatus.Validate));
                Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));


                gemData.m_pReadCarrierList.UpdateLotId(strLotId, strCarrierId);

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID), eSVID.Carrier_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Verified_Strip_ID);
                SendEventReport(GemEnum.eCEID.Carrier_Verified);

                // 3- 2) JSCK SECSGEM 사용시 Strip Varification 진행 후 Pick 승인 완료 하여 작업 시작
                Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkStripVerify; // 3 -  시퀸스 계속 진행
                                                                                               //CSq_OnP.It.m_bPickOK = true; 20200910 삭제 LCY
                                                                                               //sgfrmMsg.ShowGrid(Data.m_pHostLOT);
                AddEvtQueue(eEventId.LotManager, gemData.m_pHostLot);
            }
        }
        /// <summary>
        /// Lot Verification / Standard A 에서만 사용 (2000X)
        /// </summary>
        public void RCMD_LOT_VERIFICATION(int lMsgId, byte nHcack, bool bResult, string strPPID, List<string> aSubStrip, uint nQty, string strLotId)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "LOT_VERIFICATION()");

            if (Data.SecsGem_Data.nStrip_Check != (int)GemEnum.eStripVerifyCheck.VerifyStart)
            {
                Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.NoReqLotVerify; //  -1 시퀸스 에러 발생

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Carrier ID Verifaction 하지 않아는데 sRCMD_LV 내려옴."));
                nHcack = 2;
            }
            else if (Data.SecsGem_Data.nStrip_Check == (int)GemEnum.eStripVerifyCheck.VerifyStart)
            {
                if (bResult != true)
                {
                    Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.LotVerifyError; //  -2 시퀸스 에러 발생

                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Strip Verificatrion 요청 하지 않았으나 Data 내려옴 {0}", Data.SecsGem_Data.nStrip_Check));
                    nHcack = 2;
                }
                else
                {
                    Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkLotVerify; //  2  Lot Varification
                    if (aSubStrip.Count < 1)// Strip Count 0 이라서 에러
                    {
                        Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.LotVerifyError; //  -2  시퀸스 에러 발생

                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Strip Count {0} 이라서 에러 ", aSubStrip.Count));
                        nHcack = 3;

                    }
                    else if (nQty < 1)// Strip Count 0 이라서 에러
                    {
                        Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.LotVerifyError; //  -2  시퀸스 에러 발생

                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Strip Count nQty {0} 이라서 에러 ", nQty));
                        nHcack = 3;
                    }
                    else if (strLotId == string.Empty)// Strip Lot ID 가 없어어 에러
                    {
                        Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.LotVerifyError; //  -2  시퀸스 에러 발생

                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Strip Lot ID 가  {0} 이라서 에러 ", strLotId));
                        nHcack = 3;
                    }
                    else //if (m_pHostLOT.Count > 0) 이건 뭐지??
                    {
                        Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name = Data.LotInfo.sLotName = strLotId;//20200513 현재 내려 받은 Lot ID
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name + " 현재 내려 받은 Carrid ID"));
                        nHcack = 0;
                        //20190925
                        //정상적인 LOT OPEN
                        //LOT 정보 획득
                        //LOT name
                        //LOT Qty
                        //Device name
                        Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkLotVerify; //  2  Lot Varification 완료 Strip Varifaction 시퀸스 계속 진행
                        SecLotOpen(strLotId, nQty, strPPID);
                    }
                }
            }

            S2F4xHostCommandAck(lMsgId, nHcack);

            if ((bResult == true) && (nHcack == 0))
            {
                // 장비에서 Start -> Strip 보고 -> Lot 정보 내려 주는 곳
                // 2. Lot ID - Varification 완료
                //Data.m_pHostLOT.DeleteAll();
                AddStripFromHost(aSubStrip, Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name);//

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),         eSVID.Lot_ID.ToString(),         Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Lot_ID), eSVID.Current_Lot_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name);
                // m_sCLOTID = Gem_Strip_Data[4].sLot_Name;
                Data.LotInfo.sLotName = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name;

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("2. Data.Gem_Strip_Data[4,0].sLot_Name {0}", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name));
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("3. m_sReadLot_T {0}", gemData.m_sReadLot_T));

                gemData.m_sReadLot_T = ""; // 임시변수 초기화


                //gemData.m_pReadCarrierList.SetLotID(strLotId);
                // gemData.m_pStartCarrierList.SetLotID(strLotId);
                //gemData.m_pValidCarrierList.SetLotID(strLotId);
                //lotManager.SetLotID(strLotId);
                //gemData.m_pRejectCarrierList.SetLotID(strLotId);

                SendEventReport(GemEnum.eCEID.Lot_Verified);

                gemData.m_pHostLot.SetStripStatus(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Strip_ID, (int)GemEnum.eCarrierStatus.Read);
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("2. Lot ID - Varification 완료 Data.Gem_Strip_Data[4,0].sLot_Name {0}", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sLot_Name));

                AddEvtQueue(eEventId.LotManager, gemData.m_pHostLot);
            }
        }
        public void RCMD_STRIP_VERIFICATION(int lMsgId, byte nHcack, string strCarrierId, string strSTRIPSTATUS, string strTarget, string strLotId)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("STRIP_VERIFICATION(CarrierID:{0},Status:{1},Lotid:{2})", strCarrierId, strSTRIPSTATUS, strLotId));

            // STRIPSTATUS가 ACCEPT인지 Gem_Strip_Data[4]의 StripId와 동일한지만 체크
            if (strSTRIPSTATUS.Equals("ACCEPT") == false)
            {
                if (Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ /*4*/, 0].sInRail_Strip_ID != strCarrierId)
                {
                    Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.StripVerifyError; // -3 - 시퀸스 에러 진행
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("읽지 않은 Carrier ID 의 Carrier Validation이 내려옴."));
                    nHcack = 3;
                }
                else
                {
                    Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.StripVerifyError; //-3 시퀸스 에러 진행
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("else 읽지 않은 Carrier ID 의 Carrier Validation이 내려옴."));
                    nHcack = 3;
                }
            }
            else
            {
                if (Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID != strCarrierId)
                {
                    Data.SecsGem_Data.qTerminal_Msg.Enqueue(string.Format("Strip ID Not Same Up -> {0}, Down ->  {1}", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID, strCarrierId));
                    //sgfrmMsg.Display();
                    nHcack = 3;
                }
                else
                {
                    Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID = strCarrierId;// 현재 내려 받은 Carrid ID
                                                                                                                  // 2020.09.11 JSKim St
                                                                                                                  //Data.Gem_Strip_Data[4,0].fMeasure_New_Max_Data[0]  = double.Parse(strDF_PCB_MAX);  
                                                                                                                  //Data.Gem_Strip_Data[4,0].fMeasure_New_Avr_Data[0]  = double.Parse(strDF_PCB_AVG);

                    Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name = strLotId;
                    if (string.IsNullOrWhiteSpace(strTarget) == false)
                    {
                        // 마이크로미터일때 mm로 바꿔서 내려주기
                        //if (!Target.Contains(".")) { Target = Target * 0.001; }
                        Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_Max_Data[(int)EPoint.DF] = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_New_Max_Data[(int)EPoint.DF] = _checkUnitConvert(strTarget);  //double.TryParse(Target);  // lhs 확인 필요
                        Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_Avr_Data[(int)EPoint.DF] = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_New_Avr_Data[(int)EPoint.DF] = _checkUnitConvert(strTarget);
                    }
                    // 2020.09.11 JSKim Ed
                    Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkStripVerify; // 3 -  시퀸스 진행
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("FrmGEM  Data.SecsGem_Data.nStrip_Check = 3, Data.Gem_Strip_Data[4,0].sInRail_Verified_Strip_ID = {0}, Measure Min = {1}, Max = {2}, Avg = {3}, Max/Avr = {4}",
                                                             Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID,
                                                             Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_Min_Data[(int)EPoint.DF],
                                                             Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_Max_Data[(int)EPoint.DF],
                                                             Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_Avr_Data[(int)EPoint.DF],
                                                             Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].nDF_User_New_Mode));
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("{0}", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID + "Carrier ID  내려옴."));
                    nHcack = 0;
                    //20191023
                    ////Pick 승인
                    //CSq_OnP.It.m_bPickOK = true;
                }
            }


            S2F4xHostCommandAck(lMsgId, nHcack);

            if ((strSTRIPSTATUS.Equals("ACCEPT")) && (nHcack == 0))
            {
                // 1. Strip ID 보고 완료
                // 2. Lot ID - Varification 완료
                // 3. Strip Varication 완료 후  투입 시작

                // 3- 1) Strip Varification 완료 보고
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("3- 1) Strip Varification 완료 보고 "));
                gemData.m_pReadCarrierList.UpdateLotId(strLotId, strCarrierId);
                gemData.m_pValidCarrierList.AddCarrier(strLotId, Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID);
                if (!gemData.m_pHostLot.IsExsitCarrier(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID))
                {
                    gemData.m_pHostLot.AddCarrier(strLotId, strCarrierId);
                }
                else
                {
                    gemData.m_pHostLot.UpdateLotId(strLotId, strCarrierId);
                }
                gemData.m_pHostLot.SetStripStatus(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID, Convert.ToInt32(GemEnum.eCarrierStatus.Validate));
                Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID), eSVID.Carrier_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID);
                SendEventReport(GemEnum.eCEID.Carrier_Verified);

                // 3- 2) JSCK SECSGEM 사용시 Strip Varification 진행 후 Pick 승인 완료 하여 작업 시작
                Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkStripVerify; // 3 -  시퀸스 계속 진행
                                                                                               //CSq_OnP.It.m_bPickOK = true; 20200910 삭제 LCY
                                                                                               //sgfrmMsg.ShowGrid(Data.m_pHostLOT);
                AddEvtQueue(eEventId.LotManager, gemData.m_pHostLot);
                AddEvtQueue(eEventId.EqLog, string.Format("S2F41 CarrierID:{0} LotID:{1} Target:{2}", strCarrierId, strLotId, strTarget));
            }
            AddEvtQueue(eEventId.EqLog, string.Format("S2F41 StripVerified : {0}", nHcack));
        }
        /// <summary>
        /// Verify 실패시에 RCM NAC 발생 후 GUI 및 내부 변수 초기화 진행
        /// </summary>
        /// <param name="strval"></param>
        private void RCMD_Fail_Data_Clear(string sLoc, string strval)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("RCMD_Fail_Data_Clear(sLoc {0} , strval {1}) ", sLoc, strval));
            if      (strval == RCMD.sRCMD_LOT_VERIFICATION) { }
            else if (strval == RCMD.sRCMD_CARRIER_VERIFICATION) { }
            else if (strval == RCMD.sRCMD_MAT_VERIFICATION)
            {
                if (sLoc == "1") Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Dress_Name[0] = "";
                else Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Dress_Name[1] = "";
            }
            else if (strval == RCMD.sRCMD_PP_SELECT) { }
            else if (strval == RCMD.sRCMD_TOOL_VERIFICATION)
            {
                if (sLoc == "1") Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[0] = "";
                else Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[1] = "";
            }
            else if (strval != RCMD.sRCMD_MGZ_VERIFICATION) { }
        }
        /// <summary>
        /// Local Mode 에서는 자체에서 값을 설정
        /// 
        /// </summary>       
        /// 
        public void Local_OnS2F41_Set(string strval, string sSub_data, string sSub_data2)
        {
            List<string> aSubSt = new List<string>();

            //string strQTY       = string.Empty;
            //uint strQTY = sSub_data;
            string strPPID = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sCurr_Recipe_Name;
            string strCarrierId = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID;
            string strToolId = string.Empty;
            string strMgzId = string.Empty;
            string strPortNo = string.Empty;
            string strLotId = string.Empty;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Local_OnS2F41_Set : {0} , {1}) ", strval, sSub_data));

            if (strval == RCMD.sRCMD_LOT_VERIFICATION)
            {
            }
            else if (strval == RCMD.sRCMD_CARRIER_VERIFICATION || strval == RCMD.sRCMD_CARRIER_INFO)
            {
                //LotInfo pInfo = LotManager.GetStateLot(ELotState.Open);

                string strLotID = "";
                uint nQTY = 0;

                //if (pInfo != null)
                //{
                //    strLotID = pInfo.Name;
                //    nQTY = (uint)pInfo.StrTotal;
                //}
                //else
                //{
                //    LotInfo ppInfo = LotManager.GetStateLot(ELotState.Wait);

                //    if (ppInfo != null)
                //    {
                //        strLotID = ppInfo.Name;
                //        nQTY = (uint)ppInfo.StrTotal;
                //    }
                //}
                //uint nQTY = Convert.ToUInt32(sSub_data);

                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name = Data.LotInfo.sLotName = strLotID;
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name + " Local Carrid ID 설정 함"));
                SecLotOpen(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name, nQTY, strPPID);// Strip 매수와 Lot ID 는 어찌 설정

                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID = strCarrierId;// 읽은 2D Carrid ID
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_New_Min_Data[(int)EPoint.DF] = Data.Gem_Strip_Data[(int)EDataShift.INR_DF_MEAS, 0].fMeasure_Min_Data[(int)EPoint.DF];
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_New_Max_Data[(int)EPoint.DF] = Data.Gem_Strip_Data[(int)EDataShift.INR_DF_MEAS, 0].fMeasure_Max_Data[(int)EPoint.DF];
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].fMeasure_New_Avr_Data[(int)EPoint.DF] = Data.Gem_Strip_Data[(int)EDataShift.INR_DF_MEAS, 0].fMeasure_Avr_Data[(int)EPoint.DF];
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].nDF_User_New_Mode = Data.Gem_Strip_Data[(int)EDataShift.INR_DF_MEAS, 0].nDF_User_Mode;

                if (!gemData.m_pHostLot.IsExsitCarrier(strCarrierId))
                    gemData.m_pHostLot.AddCarrier(strLotID, strCarrierId);
                else
                    gemData.m_pHostLot.UpdateLotId(strLotID, strCarrierId);

                AddEvtQueue(eEventId.LotManager, gemData.m_pHostLot);
                Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkStripVerify; // 3 -  시퀸스 계속 진행                
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("{0} Local Carrier ID  설정 함.", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Verified_Strip_ID));
            }
            else if (strval == RCMD.sRCMD_MAT_VERIFICATION)
            {
                string strTableLoc = sSub_data;
                string sMatId = sSub_data2;

                if (strTableLoc == ((int)GemEnum.eTableLoc.N1).ToString())
                {
                    Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Dress_Name[0] = sMatId;
                }
                else
                {
                    Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Dress_Name[1] = sMatId;
                }

                /*
                if (strTableLoc == "1")
                {
                    Data.LotInfo.sCurr_LDrsId  = Data.Gem_Strip_Data[0,0].sCurr_Dress_Name[0];  // 현재 설정 된  Dress ID
                    Data.LotInfo.sLDrsId       = Data.Gem_Strip_Data[0,0].sCurr_Dress_Name[0];  // 현재 설정 된  Dress ID
                    Set_SVID(Convert.ToInt32(GemEnum.eSVID.MATL1_ID), Data.Gem_Strip_Data[0,0].sCurr_Dress_Name[0]);
                }
                else if (strTableLoc == "2")
                {
                    Data.LotInfo.sCurr_RDrsId  = Data.Gem_Strip_Data[0,0].sCurr_Dress_Name[1];
                    Data.LotInfo.sRDrsId       = Data.Gem_Strip_Data[0,0].sCurr_Dress_Name[1];
                    Set_SVID(Convert.ToInt32(GemEnum.eSVID.MATL2_ID), Data.Gem_Strip_Data[0,0].sCurr_Dress_Name[1]);
                }*/
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL_Loc),       eSVID.MATL_Loc.ToString(),       strTableLoc);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Table_Location), eSVID.Table_Location.ToString(), strTableLoc);

                SendEventReport(GemEnum.eCEID.Material_Verified);
                SendEventReport(GemEnum.eCEID.Material_Changed);
            }
            else if (strval == RCMD.sRCMD_TOOL_VERIFICATION)
            {
                string strTableLoc = sSub_data;
                string sToolId = sSub_data2;

                if (strTableLoc == ((int)GemEnum.eTableLoc.N1).ToString())
                {
                    Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[0] = sToolId;// 현재 내려 받은 Tool ID    
                }
                else
                {
                    Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[1] = sToolId;// 현재 내려 받은 Tool ID    
                }
                SendEventReport(GemEnum.eCEID.Tool_Verified);
                SendEventReport(GemEnum.eCEID.Tool_Changed);
            }
            else if (strval == RCMD.sRCMD_PP_SELECT)
            {

            }
            else if (strval != RCMD.sRCMD_MGZ_VERIFICATION)
            {
                strPortNo = sSub_data;
                if (strPortNo == "3")
                {
                    Data.LotInfo.sGMgzId = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sULD_New_MZ_ID;
                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID), eSVID.Magazine_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sULD_New_MZ_ID);
                }
                else
                {// Unloader Mgz Verifyed
                    if (strPortNo == "1") { Data.LotInfo.sGMgzId = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_New_MZ_ID; }
                    else if (strPortNo == "2") { Data.LotInfo.sNMgzId = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_New_MZ_ID; }
                    SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID), eSVID.Magazine_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_New_MZ_ID);

                    gemData.m_pMgzNGCarrierList.ClearCarrier();
                    gemData.m_pMgzNGCarrierList.SetMgzID(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_New_MZ_ID);
                    gemData.m_pMgzNGCarrierList.SetLotID(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sLot_Name);
                }
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Port_Number), eSVID.MGZ_Port_Number.ToString(), strPortNo);
                SendEventReport(GemEnum.eCEID.Magazine_Verified);
                SendEventReport(GemEnum.eCEID.Magazine_Started);
            }
        }
        #endregion S2F41 or S2F49 메세지


        #region S7계열 Recipe관련 Command
        public void OnS7F1_ProcessProgramLoadInquire(int lMID)
        {
            int rMID = mgem.CreateReplyMsg(lMID);
            //List<string> listRecipe = new List<string>();

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS7F1_ProcessProgramLoadInquire()");
            //20190625 josh
            //실제 장비의 recipe list를 넣어주어야 함
            Get_DeviceFileList();
            byte nPPGNT = 0;
            mgem.AddBinaryItem(rMID, nPPGNT);
            mgem.SendMsg(rMID);
        }

        public void OnS7F3_ProcessProgramSend(int lMID)
        {
            string sPPID = string.Empty;
            string sFile = string.Empty;
            byte nAck7 = 0x00;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS7F3_ProcessProgramSend()");
            mgem.GetListItemOpen(lMID);
            mgem.GetAsciiItem(lMID, ref sPPID);
            sPPID = sPPID.Trim();

            nAck7 = _check_RecipeChangeStatus();

            if (nAck7 == 0x00) // 조건 추가 필요
            {
                sFile = string.Format("{0}{1}.rcp", RecipePath, sPPID);

                mgem.GetFileBinaryItem(lMID, sFile);
            }

            mgem.GetListItemClose(lMID);


            int rMID = mgem.CreateReplyMsg(lMID);

            mgem.AddBinaryItem(rMID, nAck7);
            mgem.SendMsg(rMID);
        }

        public void OnS7F5_ProcessProgramInquire(int lMID)
        {
            string sPPID = string.Empty;
            string sFile = string.Empty;
            int rMID = 0;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS7F5_ProcessProgramInquire()");

            mgem.GetAsciiItem(lMID, ref sPPID);

            sFile = string.Format("{0}{1}.rcp", RecipePath, sPPID);

            rMID = mgem.CreateReplyMsg(lMID);

            byte nAck7 = _check_RecipeChangeStatus();

            if (File.Exists(sFile) && nAck7 == 0x00)
            {
                mgem.OpenListItem(rMID);
                    mgem.AddAsciiItem(rMID, sPPID, sPPID.Length);
                    mgem.AddFileBinaryItem(rMID, sFile);
                mgem.CloseListItem(rMID);
                mgem.SendMsg(rMID);
            }
            else
            {
                mgem.OpenListItem(rMID);
                mgem.CloseListItem(rMID);
                mgem.SendMsg(rMID);
            }
        }

        public void OnS7F17_DeleteProcessProgramSend(int lMID)
        {//20190724 josh    needs
            List<string> listDeleteRecipe = new List<string>();
            byte nAck7 = 0x00;
            int nCnt = mgem.GetListItemOpen(lMID);
            string sFile = RecipePath;
            DirectoryInfo d;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS7F17_DeleteProcessProgramSend()");

            for (int i = 0; i < nCnt; i++)
            {
                string sR = string.Empty;

                mgem.GetAsciiItem(lMID, ref sR);
                listDeleteRecipe.Add(sR);
            }

            mgem.GetListItemClose(lMID);

            nAck7 = _check_RecipeChangeStatus();
            if (nAck7 == 0x00)
            {
                if (nCnt == 0)
                {//전체 삭제
                 //만약 작업 중이거나 레시피를 삭제할 수 없는 경우 0x01
                 //삭제할 수 있는 경우 0x01
                    try
                    {
                        if (gemConfig.UseRecipeFolder)
                        {
                            d = new DirectoryInfo(RecipePath);


                            FileInfo[] file = d.GetFiles();
                            for (int i = 0; i < file.Length; i++)
                            {
                                string sf = string.Format("{0}{1}", sFile, file[i]);
                                File.Delete(sf);
                            }
                            nAck7 = 0x00;
                        }
                        else
                        { // Device폴더 전체 삭제 예방
                            nAck7 = 0x01;
                        }
                    }
                    catch (Exception ex)
                    {
                        nAck7 = 0x01;
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("S7F17 Delete Fail : {0}", ex.ToString()));
                    }
                }
                else
                {
                    //삭제할 수 없는 조건인 경우 삭제하지 않고 0x01
                    //nCnt 개수만큼 파일이 존재하는 지 확인 후 존재하면 0x00 보고 후 삭제
                    bool bExistDR = true;

                    for (int i = 0; i < nCnt; i++)
                    {
                        string sf = string.Format("{0}{1}.rcp", sFile, listDeleteRecipe[i]);

                        if (!File.Exists(sf))
                        {
                            bExistDR = false;
                            nAck7 = 0x01;
                            break;
                        }
                    }

                    if (bExistDR)
                    {
                        for (int i = 0; i < nCnt; i++)
                        {
                            string sf = string.Format("{0}{1}.rcp", sFile, listDeleteRecipe[i]);
                            File.Delete(sf);
                        }
                    }
                }
            }

            int rMID = mgem.CreateReplyMsg(lMID);

            mgem.AddBinaryItem(rMID, nAck7);
            mgem.SendMsg(rMID);
        }

        public void OnS7F19_CurrentEPPDRequest(int lMID)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS7F19_CurrentEPPDRequest()");
            int rMsgId = mgem.CreateReplyMsg(lMID); // S7F19의 응답인 S7F20을 생성.
            mgem.OpenListItem(rMsgId);
            //DirectoryInfo d = new DirectoryInfo( m_strExePath );//Assuming Test is your Folder
            string strRecipeFolder = RecipePath;
            DirectoryInfo f = new DirectoryInfo(strRecipeFolder);
            DirectoryInfo[] dir = f.GetDirectories();

            //foreach (DirectoryInfo di in dir)
            //{
            //    //string strFullPath = strRecipePolder + "\\" + di.Name + "\\";
            //    string strFullPath = string.Format("{0}\\{1}", strRecipePolder, di.Name);
            if (gemConfig.UseRecipeFolder)
            {
                DirectoryInfo d = new DirectoryInfo(strRecipeFolder);
                FileInfo[] Files = d.GetFiles("*.rcp"); //Getting Text files
                foreach (FileInfo file in Files)
                {

                    string filename = file.Name.Replace(".rcp", "");
                    // filename = string.Format("{0}\\{1}", di.Name, filename);
                    mgem.AddAsciiItem(rMsgId, filename, filename.Length);
                }
            }
            else
            {
                foreach (DirectoryInfo di in dir)
                {
                    //string strFullPath = strRecipePolder + "\\" + di.Name + "\\";
                    string strFullPath = string.Format("{0}\\{1}", strRecipeFolder, di.Name);

                    DirectoryInfo d = new DirectoryInfo(strFullPath);
                    FileInfo[] Files = d.GetFiles("*.rcp"); //Getting Text files
                    foreach (FileInfo file in Files)
                    {

                        string filename = file.Name.Replace(".rcp", "");
                        filename = string.Format("{0}\\{1}", di.Name, filename);
                        mgem.AddAsciiItem(rMsgId, filename, filename.Length);
                    }
                }
            }
            mgem.CloseListItem(rMsgId);
            mgem.SendMsg(rMsgId);
        }

        public void OnS7F23_FormattedProcessProgramSend(int lMID)
        {
            string sPPID = string.Empty;
            string sMDLN = string.Empty;
            string sSOFTREV = string.Empty;

            string sCCOD = string.Empty;
            string sPPARM = string.Empty;

            List<string> listPPARM = new List<string>();

            string sFile = string.Empty;
            byte nAck7 = 0x00;

            //CDev.It.InitDev(out tRcp);

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS7F23_FormattedProcessProgramSend()");

            nAck7 = _check_RecipeChangeStatus();

            if (nAck7 == 0x00)
            {
                mgem.GetListItemOpen(lMID);
                {
                    mgem.GetAsciiItem(lMID, ref sPPID); sPPID = sPPID.Trim();
                    mgem.GetAsciiItem(lMID, ref sMDLN); sMDLN = sMDLN.Trim();
                    mgem.GetAsciiItem(lMID, ref sSOFTREV); sSOFTREV = sPPID.Trim();
                    int nCnt = mgem.GetListItemOpen(lMID);
                    {
                        for (int i = 0; i < nCnt; i++)
                        {
                            mgem.GetListItemOpen(lMID);
                            {
                                mgem.GetAsciiItem(lMID, ref sCCOD); sCCOD = sCCOD.Trim();
                                listPPARM.Clear();
                                int nCCnt = mgem.GetListItemOpen(lMID);
                                for (int j = 0; j < nCCnt; j++)
                                {
                                    mgem.GetAsciiItem(lMID, ref sPPARM); sPPARM = sPPARM.Trim();
                                    listPPARM.Add(sPPARM);
                                }
                                mgem.GetListItemClose(lMID);
                            }

                            //SaveHostDataToRecipeFile(sCCOD, listPPARM, ref tRcp);
                            mgem.GetListItemClose(lMID);
                        }
                    }
                    mgem.GetListItemClose(lMID);
                }
                mgem.GetListItemClose(lMID);
            }

            sFile = string.Format("{0}{1}.rcp", RecipePath, sPPID);


            if (File.Exists(sFile))
                File.Delete(sFile);

            //CDev.It.Save_GEM(sFile, ref tRcp);

            int rMID = mgem.CreateReplyMsg(lMID);
            mgem.AddBinaryItem(rMID, nAck7);
            mgem.SendMsg(rMID);
        }

        public void OnS7F25_FormattedProcessProgramRequest(int lMID)
        {
            string sPPID = string.Empty;
            string sFile = string.Empty;
            string sMDLN = string.Empty;
            string sSOFTREV = string.Empty;
            string sCCODE = string.Empty;
            string sPPARM = string.Empty;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS7F25_FormattedProcessProgramRequest()");

            mgem.GetAsciiItem(lMID, ref sPPID);

            sFile = string.Format("{0}{1}.rcp", RecipePath, sPPID);

            int rMID = mgem.CreateReplyMsg(lMID);

            byte nAck7 = _check_RecipeChangeStatus();

            //if (File.Exists(sFile) && nAck7 == 0x00)
            {
                //    //CDev.It.ReadStructFromFile(sFile, ref tSRcp);

                //    mgem.OpenListItem(rMID);
                //    {
                //        mgem.AddAsciiItem(rMID, sPPID, sPPID.Length);
                //        mgem.AddAsciiItem(rMID, sMDLN, sMDLN.Length);
                //        mgem.AddAsciiItem(rMID, sSOFTREV, sSOFTREV.Length);
                //        mgem.OpenListItem(rMID);
                //        {
                //            #region CCODE 1 : [Information]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "1";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sPPARM = "1-0-1" + "=" + tSRcp.sName;
                //                    mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1 : [Information]

                //            #region CCODE 2 : [Common Strip Information]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 16; i++)
                //                    {
                //                        if (i == 0) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.dShSide.ToString();
                //                        else if (i == 1) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.dLnSide.ToString();
                //                        else if (i == 2) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.bDual.ToString();
                //                        else if (i == 3) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.bGrindMode.ToString();
                //                        else if (i == 4) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dDrsPrid.ToString();
                //                        else if (i == 5) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dDrsPrid.ToString();
                //                        else if (i == 6) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].iShrtDrsPrd.ToString();
                //                        else if (i == 7) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].iShrtDrsPrd.ToString();
                //                        else if (i == 8) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.bDynamicSkip.ToString();
                //                        else if (i == 9) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.iPcbThickSelect.ToString();
                //                        else if (i == 10) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.eTopMoldSide.ToString();
                //                        else if (i == 11) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.eRcpMode.ToString();
                //                        else if (i == 12) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.nMaterialType.ToString();
                //                        else if (i == 13) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.eRedoMode.ToString();
                //                        else if (i == 14) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.dPcbRange.ToString();
                //                        else if (i == 15) sPPARM = "2-0-" + (i + 1) + "=" + tSRcp.dPcbMeanRange.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2 : [Common Strip Information]

                //            #region CCODE 3 : [PCB Measure]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "3";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sPPARM = "3-0-1" + "=" + tSRcp.dfAlignOffset.ToString();
                //                    mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 3 : [PCB Measure]

                //            #region CCODE 4 : [Wheel File]

                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "4";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "4-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].sWhl.ToString();
                //                        else if (i == 1) sPPARM = "4-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].sWhl.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 4 : [Wheel File]

                //            #region CCODE 5 : [Common Contact Parameter]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "5";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 10; i++)
                //                    {
                //                        if (i == 0) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.iCol.ToString();
                //                        else if (i == 1) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.iRow.ToString();
                //                        else if (i == 2) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.dChipW.ToString();
                //                        else if (i == 3) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.dChipH.ToString();
                //                        else if (i == 4) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.UnitWOffset.ToString();
                //                        else if (i == 5) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.UnitHOffset.ToString();
                //                        else if (i == 6) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.dChipWGap.ToString();
                //                        else if (i == 7) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.dChipHGap.ToString();
                //                        else if (i == 8) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.iWinCnt.ToString();
                //                        else if (i == 9) sPPARM = "5-0-" + (i + 1) + "=" + tSRcp.iUnitCnt.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }

                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 5 : [Common Contact Parameter]

                //            #region CCODE 6 : [Common Contact Window - Start Position 1]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "6";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "6-0-" + (i + 1) + "=" + tSRcp.aWinSt[0].X.ToString();
                //                        else if (i == 1) sPPARM = "6-0-" + (i + 1) + "=" + tSRcp.aWinSt[0].Y.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);

                //            #endregion CCODE 6 : [Common Contact Window - Start Position 1]

                //            #region CCODE 7 : [Common Contact Window - Start Position 2]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "7";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "7-0-" + (i + 1) + "=" + tSRcp.aWinSt[1].X.ToString();
                //                        else if (i == 1) sPPARM = "7-0-" + (i + 1) + "=" + tSRcp.aWinSt[1].Y.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 7 : [Common Contact Window - Start Position 2]

                //            #region CCODE 8 : [Common Contact Window - Start Position 3]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "8";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "8-0-" + (i + 1) + "=" + tSRcp.aWinSt[2].X.ToString();
                //                        else if (i == 1) sPPARM = "8-0-" + (i + 1) + "=" + tSRcp.aWinSt[2].Y.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 8 : [Common Contact Window - Start Position 3]

                //            #region CCODE 9 : [Common Contact Window - Start Position 4]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "9";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "9-0-" + (i + 1) + "=" + tSRcp.aWinSt[3].X.ToString();
                //                        else if (i == 1) sPPARM = "9-0-" + (i + 1) + "=" + tSRcp.aWinSt[3].Y.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 9 : [Common Contact Window - Start Position 4]

                //            #region CCODE 10 : [Common Contact Window - Start Position 5]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "10";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "10-0-" + (i + 1) + "=" + tSRcp.aWinSt[4].X.ToString();
                //                        else if (i == 1) sPPARM = "10-0-" + (i + 1) + "=" + tSRcp.aWinSt[4].Y.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 10 : [Common Contact Window - Start Position 5]

                //            #region CCODE 11 : [Spindle Load Factor]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "11";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "11-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dSpdAuto.ToString();
                //                        else if (i == 1) sPPARM = "11-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dSpdError.ToString();
                //                        else if (i == 2) sPPARM = "11-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dSpdAuto.ToString();
                //                        else if (i == 3) sPPARM = "11-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dSpdError.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 11 : [Spindle Load Factor]

                //            #region CCODE 12 : [ETC - Magazine]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "12";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "12-0-" + (i + 1) + "=" + tSRcp.iMgzCnt.ToString();
                //                        else if (i == 1) sPPARM = "12-0-" + (i + 1) + "=" + tSRcp.dMgzPitch.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 12 : [ETC - Magazine]

                //            #region CCODE 13 : [ETC - Dry Part]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "13";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 7; i++)
                //                    {
                //                        if (i == 0) sPPARM = "13-0-" + (i + 1) + "=" + tSRcp.bDryTop.ToString();
                //                        else if (i == 1) sPPARM = "13-0-" + (i + 1) + "=" + tSRcp.iDryRPM.ToString();
                //                        else if (i == 2) sPPARM = "13-0-" + (i + 1) + "=" + tSRcp.eDryDir.ToString();
                //                        else if (i == 3) sPPARM = "13-0-" + (i + 1) + "=" + tSRcp.iDryCnt.ToString();
                //                        else if (i == 4) sPPARM = "13-0-" + (i + 1) + "=" + tSRcp.iOffpCleanStrip.ToString();
                //                        else if (i == 5) sPPARM = "13-0-" + (i + 1) + "=" + tSRcp.wtrVel.ToString();
                //                        else if (i == 6) sPPARM = "13-0-" + (i + 1) + "=" + tSRcp.wtrCnt.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 13 : [ETC - Dry Part]

                //            #region CCODE 14 : [ETC - Picker Vacuum Delay]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "14";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "14-0-" + (i + 1) + "=" + tSRcp.iPickDelayOn.ToString();
                //                        else if (i == 1) sPPARM = "14-0-" + (i + 1) + "=" + tSRcp.iPlaceDelayOn.ToString();
                //                        else if (i == 2) sPPARM = "14-0-" + (i + 1) + "=" + tSRcp.iPickDelayOff.ToString();
                //                        else if (i == 3) sPPARM = "14-0-" + (i + 1) + "=" + tSRcp.iPlaceDelayOff.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 14 : [ETC - Picker Vacuum Delay]

                //            #region CCODE 15 : [ETC - Picker Vacuum Delay]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "15";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "15-0-" + (i + 1) + "=" + tSRcp.iOnpWCleanCnt.ToString();
                //                        else if (i == 1) sPPARM = "15-0-" + (i + 1) + "=" + tSRcp.iOnpACleanCnt.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 15 : [ETC - Picker Vacuum Delay]

                //            #region CCODE 16 : [ETC - UnLoaderPicker Clean Count]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "16";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "16-0-" + (i + 1) + "=" + tSRcp.iOfpWCleanCnt.ToString();
                //                        else if (i == 1) sPPARM = "16-0-" + (i + 1) + "=" + tSRcp.iOfpACleanCnt.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 16 : [ETC - UnLoaderPicker Clean Count]

                //            #region CCODE 17 : [ETC - BCR Part]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "17";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 7; i++)
                //                    {
                //                        if (i == 0) sPPARM = "17-0-" + (i + 1) + "=" + tSRcp.bBcrSkip.ToString();
                //                        else if (i == 1) sPPARM = "17-0-" + (i + 1) + "=" + tSRcp.bOriSkip.ToString();
                //                        else if (i == 2) sPPARM = "17-0-" + (i + 1) + "=" + tSRcp.bOcrSkip.ToString();
                //                        else if (i == 3) sPPARM = "17-0-" + (i + 1) + "=" + tSRcp.bBcrKeyInSkip.ToString();
                //                        else if (i == 4) sPPARM = "17-0-" + (i + 1) + "=" + tSRcp.bVerifySkip.ToString();
                //                        else if (i == 5) sPPARM = "17-0-" + (i + 1) + "=" + tSRcp.bMgzBcrSkip.ToString();
                //                        else if (i == 6) sPPARM = "17-0-" + (i + 1) + "=" + tSRcp.bMgzVerifySkip.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 17 : [ETC - BCR Part]

                //            #region CCODE 18 : [ETC - Wheel RFID]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "18";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sPPARM = "18-0-1" + "=" + tSRcp.bWhlRfidVeiifySkip.ToString();
                //                    mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 18 : [ETC - Wheel RFID]

                //            #region CCODE 19 : [ETC - IPG]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "19";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "19-0-" + (i + 1) + "=" + tSRcp.dIpgTablePos[0].ToString();
                //                        else if (i == 1) sPPARM = "19-0-" + (i + 1) + "=" + tSRcp.dIpgStripPos[0].ToString();
                //                        else if (i == 2) sPPARM = "19-0-" + (i + 1) + "=" + tSRcp.dIpgTablePos[1].ToString();
                //                        else if (i == 3) sPPARM = "19-0-" + (i + 1) + "=" + tSRcp.dIpgStripPos[1].ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 19 : [ETC - IPG]

                //            #region CCODE 20 : [Set Position - On Loader]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "20";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 7; i++)
                //                    {
                //                        if (i == 0) sPPARM = "20-0-" + (i + 1) + "=" + tSRcp.dOnL_X_Algn.ToString();
                //                        else if (i == 1) sPPARM = "20-0-" + (i + 1) + "=" + tSRcp.dOnL_Y_Wait.ToString();
                //                        else if (i == 2) sPPARM = "20-0-" + (i + 1) + "=" + tSRcp.LElvPX_Push.ToString();
                //                        else if (i == 3) sPPARM = "20-0-" + (i + 1) + "=" + tSRcp.dOnL_Y_MgzBcr.ToString();
                //                        else if (i == 4) sPPARM = "20-0-" + (i + 1) + "=" + tSRcp.dOnL_Z_Entry_Dn.ToString();
                //                        else if (i == 5) sPPARM = "20-0-" + (i + 1) + "=" + tSRcp.dOnL_Z_Entry_Up.ToString();
                //                        else if (i == 6) sPPARM = "20-0-" + (i + 1) + "=" + tSRcp.dOnL_Z_MgzBcr.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 20 : [Set Position - On Loader]

                //            #region CCODE 21 : [Set Position - In Rail]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "21";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 14; i++)
                //                    {
                //                        if (i == 0) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.dInr_X_Pick.ToString();
                //                        else if (i == 1) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.dInr_X_Bcr.ToString();
                //                        else if (i == 2) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.dInr_X_Ori.ToString();
                //                        else if (i == 3) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.dInr_X_Vision.ToString();
                //                        else if (i == 4) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.dInr_X_Align.ToString();
                //                        else if (i == 5) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.inrX_DfPos[0].ToString();
                //                        else if (i == 6) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.inrX_DfPos[1].ToString();
                //                        else if (i == 7) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.inrX_DfPos[2].ToString();
                //                        else if (i == 8) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.inrX_DfPos[3].ToString();
                //                        else if (i == 9) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.inrX_DfPos[4].ToString();
                //                        else if (i == 10) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.dInr_Y_Align.ToString();
                //                        else if (i == 11) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.RailY_InputGap.ToString();
                //                        else if (i == 12) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.RailY_ReleaseGap.ToString();
                //                        else if (i == 13) sPPARM = "21-0-" + (i + 1) + "=" + tSRcp.RailZ_Vacuum.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 21 : [Set Position - In Rail]

                //            #region CCODE 22 : [Set Position - On Loader Picker]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "22";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 26; i++)
                //                    {
                //                        if (i == 0) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnP_Z_Pick.ToString();
                //                        else if (i == 1) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnP_Z_Place.ToString();
                //                        else if (i == 2) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnP_Z_Slow.ToString();
                //                        else if (i == 3) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_X_Clean.ToString();
                //                        else if (i == 4) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Z_Clean.ToString();
                //                        else if (i == 5) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_X_Bcr.ToString();
                //                        else if (i == 6) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_X_Ori.ToString();
                //                        else if (i == 7) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Z_Bcr.ToString();
                //                        else if (i == 8) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Z_Ori.ToString();
                //                        else if (i == 9) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Y_Bcr.ToString();
                //                        else if (i == 10) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Y_Ori.ToString();
                //                        else if (i == 11) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_X_BcrSecon.ToString();
                //                        else if (i == 12) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Y_BcrSecon.ToString();
                //                        else if (i == 13) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_X_Bcr_TbL.ToString();
                //                        else if (i == 14) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_X_Ori_TbL.ToString();
                //                        else if (i == 15) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_X_Bcr_TbR.ToString();
                //                        else if (i == 16) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_X_Ori_TbR.ToString();
                //                        else if (i == 17) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Z_Bcr_TbL.ToString();
                //                        else if (i == 18) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Z_Ori_TbL.ToString();
                //                        else if (i == 19) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Z_Bcr_TbR.ToString();
                //                        else if (i == 20) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Z_Ori_TbR.ToString();
                //                        else if (i == 21) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Y_Bcr_TbL.ToString();
                //                        else if (i == 22) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Y_Ori_TbL.ToString();
                //                        else if (i == 23) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Y_Bcr_TbR.ToString();
                //                        else if (i == 24) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Y_Ori_TbR.ToString();
                //                        else if (i == 25) sPPARM = "22-0-" + (i + 1) + "=" + tSRcp.dOnp_Y_RailPitch.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 22 : [Set Position - On Loader Picker]

                //            #region CCODE 23 : [Set Position - Grind Left]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "23";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "23-0-" + (i + 1) + "=" + tSRcp.aGrd_Y_Start[0].ToString();
                //                        else if (i == 1) sPPARM = "23-0-" + (i + 1) + "=" + tSRcp.aGrd_Y_End[0].ToString();
                //                        else if (i == 2) sPPARM = "23-0-" + (i + 1) + "=" + tSRcp.aGrd_Y_Ori[0].ToString();
                //                        else if (i == 3) sPPARM = "23-0-" + (i + 1) + "=" + tSRcp.StagX_Offset[0].ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 23 : [Set Position - Grind Left]

                //            #region CCODE 24 : [Set Position - Grind Right]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "24";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "24-0-" + (i + 1) + "=" + tSRcp.aGrd_Y_Start[1].ToString();
                //                        else if (i == 1) sPPARM = "24-0-" + (i + 1) + "=" + tSRcp.aGrd_Y_End[1].ToString();
                //                        else if (i == 2) sPPARM = "24-0-" + (i + 1) + "=" + tSRcp.aGrd_Y_Ori[1].ToString();
                //                        else if (i == 3) sPPARM = "24-0-" + (i + 1) + "=" + tSRcp.StagX_Offset[1].ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 24 : [Set Position - Grind Right]

                //            #region CCODE 25 : [Set Position - Off Loader Picker]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "25";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 12; i++)
                //                    {
                //                        if (i == 0) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dOffP_X_ClnStart.ToString();
                //                        else if (i == 1) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dOffP_X_ClnEnd.ToString();
                //                        else if (i == 2) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dOffP_Z_Pick.ToString();
                //                        else if (i == 3) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dOffP_Z_Place.ToString();
                //                        else if (i == 4) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dOffP_Z_Slow.ToString();
                //                        else if (i == 5) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dOffP_Z_PlaceDn.ToString();
                //                        else if (i == 6) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.UPnpZ_CleanStrip.ToString();
                //                        else if (i == 7) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dUpnp_X_VisionFront.ToString();
                //                        else if (i == 8) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dUpnp_X_VisionRear.ToString();
                //                        else if (i == 9) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dUpnp_X_VisionExist.ToString();
                //                        else if (i == 10) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dUpnp_Z_Picture.ToString();
                //                        else if (i == 11) sPPARM = "25-0-" + (i + 1) + "=" + tSRcp.dUpnp_Z_Exist.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 25 : [Set Position - Off Loader Picker]

                //            #region CCODE 26 : [Set Position - Dry]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "26";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 3; i++)
                //                    {
                //                        if (i == 0) sPPARM = "26-0-" + (i + 1) + "=" + tSRcp.dDry_R_Check1.ToString();
                //                        else if (i == 1) sPPARM = "26-0-" + (i + 1) + "=" + tSRcp.dDry_R_Check2.ToString();
                //                        else if (i == 2) sPPARM = "26-0-" + (i + 1) + "=" + tSRcp.dDry_Z_Vision_Check.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 26 : [Set Position - Dry]

                //            #region CCODE 27 : [Set Position - Off Loader]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "27";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 8; i++)
                //                    {
                //                        if (i == 0) sPPARM = "27-0-" + (i + 1) + "=" + tSRcp.dOffL_Y_Wait.ToString();
                //                        else if (i == 1) sPPARM = "27-0-" + (i + 1) + "=" + tSRcp.dOffL_X_Algn.ToString();
                //                        else if (i == 2) sPPARM = "27-0-" + (i + 1) + "=" + tSRcp.dOffL_Y_MgzBcr.ToString();
                //                        else if (i == 3) sPPARM = "27-0-" + (i + 1) + "=" + tSRcp.dOffL_Z_TRcv_Dn.ToString();
                //                        else if (i == 4) sPPARM = "27-0-" + (i + 1) + "=" + tSRcp.dOffL_Z_TRcv_Up.ToString();
                //                        else if (i == 5) sPPARM = "27-0-" + (i + 1) + "=" + tSRcp.dOffL_Z_BRcv_Dn.ToString();
                //                        else if (i == 6) sPPARM = "27-0-" + (i + 1) + "=" + tSRcp.dOffL_Z_BRcv_Up.ToString();
                //                        else if (i == 7) sPPARM = "27-0-" + (i + 1) + "=" + tSRcp.dOffL_Z_MgzBcr.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 26 : [Set Position - Off Loader]


                //            //if (CLicense.laserType != ELaserType.None && CLicense.laserUsage == ELaserUsage.IPG)
                //            {
                //                #region CCODE 31 ~ 35 : [NCG Contact Window - Start Position #n]
                //                for (int i = 0; i < 5; i++)
                //                {
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        sCCODE = "31" + i;
                //                        mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                        mgem.OpenListItem(rMID);
                //                        {
                //                            sPPARM = "31" + i + "-0-" + (i + 1) + "=" + tSRcp.aSegWinSt[i].X.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "31" + i + "-0-" + (i + 1) + "=" + tSRcp.aSegWinSt[i].Y.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                        mgem.CloseListItem(rMID);
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                #endregion CCODE 31 ~ 35 : [NCG Contact Window - Start Position #n]
                //            }

                //            #region CCODE 1000 : [Left Data - Strip]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "1000";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 7; i++)
                //                    {
                //                        if (i == 0) sPPARM = "1000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dTotalTh.ToString();
                //                        else if (i == 1) sPPARM = "1000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dPcbTh.ToString();
                //                        else if (i == 2) sPPARM = "1000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dMoldTh.ToString();
                //                        else if (i == 3) sPPARM = "1000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dGrdTargetOffset.ToString();
                //                        else if (i == 4) sPPARM = "1000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dWheelLossUpdateLimit.ToString();
                //                        else if (i == 5) sPPARM = "1000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].bUse_Zaxis_Offset_AfGrd_1stStep.ToString();
                //                        else if (i == 6) sPPARM = "1000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dZ_AfGrd_1stStep_Offset.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1000 : [Left Data - Strip]

                //            #region CCODE 1001 : [Left Data - Step]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "1001";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "1001-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].eGrdMod.ToString();
                //                        else if (i == 1) sPPARM = "1001-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].eStartMode.ToString();
                //                        else if (i == 2) sPPARM = "1001-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].eStepValueType.ToString();
                //                        else if (i == 3) sPPARM = "1001-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].nSparkOutCnt.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1001 : [Left Data - Step]

                //            #region CCODE 1002 : [Left Data - Measure Limit]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "1002";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 7; i++)
                //                    {
                //                        if (i == 0) sPPARM = "1002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dBfLimit.ToString();
                //                        else if (i == 1) sPPARM = "1002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dBfLimitLower.ToString();
                //                        else if (i == 2) sPPARM = "1002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dAfLimit.ToString();
                //                        else if (i == 3) sPPARM = "1002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dTTV.ToString();
                //                        else if (i == 4) sPPARM = "1002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dOneLimit.ToString();
                //                        else if (i == 5) sPPARM = "1002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dOneOver.ToString();
                //                        else if (i == 6) sPPARM = "1002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dStepTTVLmit.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1002 : [Left Data - Measure Limit]

                //            #region CCODE 1003 : [Left Data - Top Cleaner]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "1003";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 6; i++)
                //                    {
                //                        if (i == 0) sPPARM = "1003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dTpBubSpd.ToString();
                //                        else if (i == 1) sPPARM = "1003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].iTpBubCnt.ToString();
                //                        else if (i == 2) sPPARM = "1003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dTpAirSpd.ToString();
                //                        else if (i == 3) sPPARM = "1003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].iTpAirCnt.ToString();
                //                        else if (i == 4) sPPARM = "1003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dTpSpnSpd.ToString();
                //                        else if (i == 5) sPPARM = "1003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].iTpSpnCnt.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1003 : [Left Data - Top Cleaner]

                //            #region CCODE 1004 : [Left Data - Measure RNR]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "1004";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "1004-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dPrbOffset.ToString();
                //                        else if (i == 1) sPPARM = "1004-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dIpgOffset.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1004 : [Left Data - Measure RNR]

                //            #region CCODE 1005 : [Left Data - Measure Strip One Point]
                //            mgem.OpenListItem(rMID);
                //            {
                //                //sCCODE = "1005-0-" + (i + 1);
                //                sCCODE = "1005";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "1005-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].bOnePointXPosFix.ToString();
                //                        else if (i == 1) sPPARM = "1005-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].iOnePointWin.ToString();
                //                        else if (i == 2) sPPARM = "1005-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].iOnePointCol.ToString();
                //                        else if (i == 3) sPPARM = "1005-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].iOnePointRow.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1005 : [Left Data - Measure Strip One Point]

                //            #region CCODE 1101 ~ 1112 : [Left Data - Step #n]
                //            for (int i = 0; i < GV.GRIND_STEP; i++)
                //            {
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sCCODE = (1101 + i).ToString();
                //                    mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        for (int j = 0; j < 25; j++)
                //                        {
                //                            if (j == 0) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].use.ToString();
                //                            else if (j == 1) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].air.ToString();
                //                            else if (j == 2) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].target.ToString();
                //                            else if (j == 3) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].cycle.ToString();
                //                            else if (j == 4) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].pitch.ToString();
                //                            else if (j == 5) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].table.ToString();
                //                            else if (j == 6) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].zdownSpeed.ToString();
                //                            else if (j == 7) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].spindle.ToString();
                //                            else if (j == 8) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].startDir.ToString();
                //                            else if (j == 9) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].endDir.ToString();
                //                            else if (j == 10) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].modeXY.ToString();
                //                            else if (j == 11) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].inDepth.ToString();
                //                            else if (j == 12) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].stepMeasureMode.ToString();
                //                            else if (j == 13) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].grdTarget.ToString();
                //                            else if (j == 14) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].reShift.ToString();
                //                            else if (j == 15) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].reCount.ToString();
                //                            else if (j == 16) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].ipg_use.ToString();
                //                            else if (j == 17) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].ipg_zcontact.ToString();
                //                            else if (j == 18) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].ipg_zlimit.ToString();
                //                            else if (j == 19) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].ipg_start.ToString();
                //                            else if (j == 20) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].ipg_end.ToString();
                //                            else if (j == 21) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].ipg_daqcount.ToString();
                //                            else if (j == 22) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].ipg_daqrange.ToString();
                //                            else if (j == 23) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].bACreepFeed.ToString();
                //                            else if (j == 24) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].nextStepAdjust.ToString();
                //                            else if (j == 25) sPPARM = (1101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.L].aSteps[i].NCGParaNum.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                mgem.CloseListItem(rMID);

                //            }
                //            #endregion CCODE 1101 ~ 1112 : [Left Data - Step #n]

                //            #region CCODE 1200 : [Left Data - Before Contact Position List]
                //            int r = tSRcp.aData[(int)EWay.L].aPosBf.GetLength(0);
                //            int c = tSRcp.aData[(int)EWay.L].aPosBf.GetLength(1);
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "1200";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < c; i++)
                //                    {
                //                        for (int j = 0; j < r; j++)
                //                        {
                //                            sPPARM = "1200" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.L].aPosBf[j, i].bUse.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1200" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.L].aPosBf[j, i].bStep.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1200" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.L].aPosBf[j, i].dX.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1200" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.L].aPosBf[j, i].dY.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1200 : [Left Data - Before Contact Position List]

                //            #region CCODE 1201 : [Left Data - After Contact Position List]
                //            r = tSRcp.aData[(int)EWay.L].aPosAf.GetLength(0);
                //            c = tSRcp.aData[(int)EWay.L].aPosAf.GetLength(1);
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "1201";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < c; i++)
                //                    {
                //                        for (int j = 0; j < r; j++)
                //                        {
                //                            sPPARM = "1201" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.L].aPosAf[j, i].bUse.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1201" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.L].aPosAf[j, i].bStep.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1201" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.L].aPosAf[j, i].dX.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1201" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.L].aPosAf[j, i].dY.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 1201 : [Left Data - After Contact Position List]

                //            //if (CLicense.laserType != ELaserType.None && CLicense.laserUsage == ELaserUsage.IPG)
                //            {
                //                #region CCODE 1210 : [Left Data - NCG Contact Segment Parameter]
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sCCODE = "1210";
                //                    mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        for (int i = 0; i < 2; i++)
                //                        {
                //                            if (i == 0) sPPARM = "1210-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dChipTopGap.ToString();
                //                            else if (i == 1) sPPARM = "1210-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dChipMeaDist.ToString();

                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                mgem.CloseListItem(rMID);
                //                #endregion CCODE 1210 : [Left Data - NCG Contact Segment Parameter]

                //                #region CCODE 1211 : [Left Data - NCG Offset Parameter]
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sCCODE = "1211";
                //                    mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        for (int i = 0; i < 6; i++)
                //                        {
                //                            if (i == 0) sPPARM = "1211-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dNCGTblOffset.ToString();
                //                            else if (i == 1) sPPARM = "1211-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.L].dNCGStrOffset.ToString();
                //                            else if (i == 2) sPPARM = "1211-0-" + (i + 1) + "=" + tSRcp.iSegRow.ToString();
                //                            else if (i == 3) sPPARM = "1211-0-" + (i + 1) + "=" + tSRcp.dSegH.ToString();
                //                            else if (i == 4) sPPARM = "1211-0-" + (i + 1) + "=" + tSRcp.dSegHGap.ToString();
                //                            else if (i == 5) sPPARM = "1211-0-" + (i + 1) + "=" + tSRcp.iSegWinCnt.ToString();

                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                mgem.CloseListItem(rMID);
                //                #endregion CCODE 1211 : [Left Data - NCG Offset Parameter]

                //                #region CCODE 1212 : [Left Data - NCG Contact Segment List]
                //                int rr = tSRcp.aData[(int)EWay.L].aNCGSeg.GetLength(0);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sCCODE = "1212";
                //                    mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        for (int i = 0; i < rr; i++)
                //                        {
                //                            sPPARM = "1212" + "-" + i + "-" + "0" + "=" + tSRcp.aData[(int)EWay.L].aNCGSeg[i, 0].bUse.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1212" + "-" + i + "-" + "0" + "=" + tSRcp.aData[(int)EWay.L].aNCGSeg[i, 0].bStep.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1212" + "-" + i + "-" + "0" + "=" + tSRcp.aData[(int)EWay.L].aNCGSeg[i, 0].dX.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "1212" + "-" + i + "-" + "0" + "=" + tSRcp.aData[(int)EWay.L].aNCGSeg[i, 0].dY.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                mgem.CloseListItem(rMID);
                //                #endregion CCODE 1212 : [Left Data - NCG Contact Segment List]
                //            }

                //            #region CCODE 2000 : [Right Data - Strip]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2000";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 7; i++)
                //                    {
                //                        if (i == 0) sPPARM = "2000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dTotalTh.ToString();
                //                        else if (i == 1) sPPARM = "2000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dPcbTh.ToString();
                //                        else if (i == 2) sPPARM = "2000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dMoldTh.ToString();
                //                        else if (i == 3) sPPARM = "2000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dGrdTargetOffset.ToString();
                //                        else if (i == 4) sPPARM = "2000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dWheelLossUpdateLimit.ToString();
                //                        else if (i == 5) sPPARM = "2000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].bUse_Zaxis_Offset_AfGrd_1stStep.ToString();
                //                        else if (i == 6) sPPARM = "2000-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dZ_AfGrd_1stStep_Offset.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2000 : [Right Data - Strip]

                //            #region CCODE 2001 : [Right Data - Step]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2001";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "2001-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].eGrdMod.ToString();
                //                        else if (i == 1) sPPARM = "2001-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].eStartMode.ToString();
                //                        else if (i == 2) sPPARM = "2001-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].eStepValueType.ToString();
                //                        else if (i == 3) sPPARM = "2001-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].nSparkOutCnt.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2001 : [Right Data - Step]

                //            #region CCODE 2002 : [Right Data - Measure Limit]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2002";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 7; i++)
                //                    {
                //                        if (i == 0) sPPARM = "2002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dBfLimit.ToString();
                //                        else if (i == 1) sPPARM = "2002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dBfLimitLower.ToString();
                //                        else if (i == 2) sPPARM = "2002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dAfLimit.ToString();
                //                        else if (i == 3) sPPARM = "2002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dTTV.ToString();
                //                        else if (i == 4) sPPARM = "2002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dOneLimit.ToString();
                //                        else if (i == 5) sPPARM = "2002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dOneOver.ToString();
                //                        else if (i == 6) sPPARM = "2002-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dStepTTVLmit.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2002 : [Right Data - Measure Limit]

                //            #region CCODE 2003 : [Right Data - Top Cleaner]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2003";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 6; i++)
                //                    {
                //                        if (i == 0) sPPARM = "2003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dTpBubSpd.ToString();
                //                        else if (i == 1) sPPARM = "2003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].iTpBubCnt.ToString();
                //                        else if (i == 2) sPPARM = "2003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dTpAirSpd.ToString();
                //                        else if (i == 3) sPPARM = "2003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].iTpAirCnt.ToString();
                //                        else if (i == 4) sPPARM = "2003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dTpSpnSpd.ToString();
                //                        else if (i == 5) sPPARM = "2003-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].iTpSpnCnt.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2003 : [Right Data - Top Cleaner]

                //            #region CCODE 2004 : [Right Data - Measure RNR]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2004";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 2; i++)
                //                    {
                //                        if (i == 0) sPPARM = "2004-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dPrbOffset.ToString();
                //                        else if (i == 1) sPPARM = "2004-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dIpgOffset.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2004 : [Right Data - Measure RNR]

                //            #region CCODE 2005 : [Right Data - Measure Strip One Point]
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2005";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < 4; i++)
                //                    {
                //                        if (i == 0) sPPARM = "2005-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].bOnePointXPosFix.ToString();
                //                        else if (i == 1) sPPARM = "2005-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].iOnePointWin.ToString();
                //                        else if (i == 2) sPPARM = "2005-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].iOnePointCol.ToString();
                //                        else if (i == 3) sPPARM = "2005-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].iOnePointRow.ToString();

                //                        mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2005 : [Right Data - Measure Strip One Point]

                //            #region CCODE 2101 ~ 2112 : [Right Data - Step #n]
                //            for (int i = 0; i < GV.GRIND_STEP; i++)
                //            {
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sCCODE = (2101 + i).ToString();
                //                    mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        for (int j = 0; j < 25; j++)
                //                        {
                //                            if (j == 0) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].use.ToString();
                //                            else if (j == 1) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].air.ToString();
                //                            else if (j == 2) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].target.ToString();
                //                            else if (j == 3) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].cycle.ToString();
                //                            else if (j == 4) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].pitch.ToString();
                //                            else if (j == 5) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].table.ToString();
                //                            else if (j == 6) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].zdownSpeed.ToString();
                //                            else if (j == 7) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].spindle.ToString();
                //                            else if (j == 8) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].startDir.ToString();
                //                            else if (j == 9) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].endDir.ToString();
                //                            else if (j == 10) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].modeXY.ToString();
                //                            else if (j == 11) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].inDepth.ToString();
                //                            else if (j == 12) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].stepMeasureMode.ToString();
                //                            else if (j == 13) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].grdTarget.ToString();
                //                            else if (j == 14) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].reShift.ToString();
                //                            else if (j == 15) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].reCount.ToString();
                //                            else if (j == 16) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].ipg_use.ToString();
                //                            else if (j == 17) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].ipg_zcontact.ToString();
                //                            else if (j == 18) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].ipg_zlimit.ToString();
                //                            else if (j == 19) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].ipg_start.ToString();
                //                            else if (j == 20) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].ipg_end.ToString();
                //                            else if (j == 21) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].ipg_daqcount.ToString();
                //                            else if (j == 22) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].ipg_daqrange.ToString();
                //                            else if (j == 23) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].bACreepFeed.ToString();
                //                            else if (j == 24) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].nextStepAdjust.ToString();
                //                            else if (j == 25) sPPARM = (2101 + i) + "-0-" + (j + 1) + "=" + tSRcp.aData[(int)EWay.R].aSteps[i].NCGParaNum.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            #endregion CCODE 2101 ~ 2112 : [Right Data - Step #n]

                //            #region CCODE 2200 : [Left Data - Before Contact Position List]
                //            r = tSRcp.aData[(int)EWay.R].aPosBf.GetLength(0);
                //            c = tSRcp.aData[(int)EWay.R].aPosBf.GetLength(1);
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2200";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < c; i++)
                //                    {
                //                        for (int j = 0; j < r; j++)
                //                        {
                //                            sPPARM = "2200" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.R].aPosBf[j, i].bUse.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2200" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.R].aPosBf[j, i].bStep.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2200" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.R].aPosBf[j, i].dX.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2200" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.R].aPosBf[j, i].dY.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2200 : [Right Data - Before Contact Position List]

                //            #region CCODE 2201 : [Right Data - After Contact Position List]
                //            r = tSRcp.aData[(int)EWay.R].aPosAf.GetLength(0);
                //            c = tSRcp.aData[(int)EWay.R].aPosAf.GetLength(1);
                //            mgem.OpenListItem(rMID);
                //            {
                //                sCCODE = "2201";
                //                mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    for (int i = 0; i < c; i++)
                //                    {
                //                        for (int j = 0; j < r; j++)
                //                        {
                //                            sPPARM = "2201" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.R].aPosAf[j, i].bUse.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2201" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.R].aPosAf[j, i].bStep.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2201" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.R].aPosAf[j, i].dX.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2201" + "-" + j + "-" + i + "=" + tSRcp.aData[(int)EWay.R].aPosAf[j, i].dY.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                }
                //                mgem.CloseListItem(rMID);
                //            }
                //            mgem.CloseListItem(rMID);
                //            #endregion CCODE 2201 : [Right Data - After Contact Position List]

                //            //if (CLicense.laserType != ELaserType.None && CLicense.laserUsage == ELaserUsage.IPG)
                //            {
                //                #region CCODE 2210 : [Right Data - NCG Contact Segment Parameter]
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sCCODE = "2210";
                //                    mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        for (int i = 0; i < 2; i++)
                //                        {
                //                            if (i == 0) sPPARM = "2210-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dChipTopGap.ToString();
                //                            else if (i == 1) sPPARM = "2210-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dChipMeaDist.ToString();

                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                mgem.CloseListItem(rMID);
                //                #endregion CCODE 2210 : [Right Data - NCG Contact Segment Parameter]

                //                #region CCODE 2211 : [Right Data - NCG Offset Parameter]
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sCCODE = "2211";
                //                    mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        for (int i = 0; i < 2; i++)
                //                        {
                //                            if (i == 0) sPPARM = "2211-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dNCGTblOffset.ToString();
                //                            else if (i == 1) sPPARM = "2211-0-" + (i + 1) + "=" + tSRcp.aData[(int)EWay.R].dNCGStrOffset.ToString();

                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                mgem.CloseListItem(rMID);
                //                #endregion CCODE 2211 : [Right Data - NCG Offset Parameter]

                //                #region CCODE 2212 : [Right Data - NCG Contact Segment List]
                //                int rr = tSRcp.aData[(int)EWay.R].aNCGSeg.GetLength(0);
                //                mgem.OpenListItem(rMID);
                //                {
                //                    sCCODE = "2212";
                //                    mgem.AddAsciiItem(rMID, sCCODE, sCCODE.Length);
                //                    mgem.OpenListItem(rMID);
                //                    {
                //                        for (int i = 0; i < rr; i++)
                //                        {
                //                            sPPARM = "2212" + "-" + i + "-" + "0" + "=" + tSRcp.aData[(int)EWay.R].aNCGSeg[i, 0].bUse.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2212" + "-" + i + "-" + "0" + "=" + tSRcp.aData[(int)EWay.R].aNCGSeg[i, 0].bStep.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2212" + "-" + i + "-" + "0" + "=" + tSRcp.aData[(int)EWay.R].aNCGSeg[i, 0].dX.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                            sPPARM = "2212" + "-" + i + "-" + "0" + "=" + tSRcp.aData[(int)EWay.R].aNCGSeg[i, 0].dY.ToString();
                //                            mgem.AddAsciiItem(rMID, sPPARM, sPPARM.Length);
                //                        }
                //                    }
                //                    mgem.CloseListItem(rMID);
                //                }
                //                mgem.CloseListItem(rMID);
                //                #endregion CCODE 2212 : [Right Data - NCG Contact Segment List]
                //            }

                //        }
                //        mgem.CloseListItem(rMID);
                //    }
                //    mgem.CloseListItem(rMID);
                //    mgem.SendMsg(rMID);
            }
            //else
            {
                mgem.OpenListItem(rMID);
                {
                    mgem.AddAsciiItem(rMID, sPPID, sPPID.Length);
                    mgem.AddAsciiItem(rMID, sMDLN, sMDLN.Length);
                    mgem.AddAsciiItem(rMID, sSOFTREV, sSOFTREV.Length);
                    mgem.OpenListItem(rMID);
                    mgem.CloseListItem(rMID);
                }
                mgem.CloseListItem(rMID);
                mgem.SendMsg(rMID);
            }
        }

        /// <summary>
        /// Host받은 Recipe 파라미터를 구조체에 복사
        /// </summary>
        /// <returns></returns>
        //public void SaveHostDataToRecipeFile(String strCCODE, List<string> listParam, ref tDev tRcp)
        //{
        //    if (strCCODE == "")
        //        return;

        //    if (listParam.Count < 1)
        //        return;

        //    if (strCCODE == "1200" || strCCODE == "1201" || strCCODE == "2200" || strCCODE == "2201")
        //    {
        //        int iC = tRcp.iCol;
        //        int iR = tRcp.iRow;

        //        int iMul = (CLicense.PkgType == EPkgType.Strip) ? tRcp.iWinCnt : GV.UNIT_MAX;
        //        int iCnt = iR * iMul;

        //        if (strCCODE == "1200")
        //            tRcp.aData[(int)EWay.L].aPosBf = new tCont[iCnt, iC];
        //        else if (strCCODE == "1201")
        //            tRcp.aData[(int)EWay.L].aPosAf = new tCont[iCnt, iC];
        //        else if (strCCODE == "2200")
        //            tRcp.aData[(int)EWay.R].aPosBf = new tCont[iCnt, iC];
        //        else if (strCCODE == "2201")
        //            tRcp.aData[(int)EWay.R].aPosAf = new tCont[iCnt, iC];
        //    }

        //    if (CLicense.laserType != ELaserType.None && CLicense.laserUsage == ELaserUsage.IPG)
        //    {
        //        int iSegR = tRcp.iSegRow;
        //        int iSegMul = (CLicense.PkgType == EPkgType.Strip) ? tRcp.iSegWinCnt : GV.UNIT_MAX;
        //        int iSegCnt = iSegR * iSegMul;

        //        if (strCCODE == "1212" || strCCODE == "2212")
        //        {
        //            if (strCCODE == "1212")
        //                tRcp.aData[(int)EWay.L].aNCGSeg = new tCont[iSegCnt, 0];
        //            else if (strCCODE == "2212")
        //                tRcp.aData[(int)EWay.R].aNCGSeg = new tCont[iSegCnt, 0];
        //        }
        //    }


        //    for (int i = 0; i < listParam.Count; i++)
        //    {
        //        string[] mlistParam = listParam[i].Split('=');

        //        if (mlistParam.Length != 2)
        //            return;

        //        string[] mPosition = mlistParam[0].Split('-');

        //        if (mPosition.Length != 3)
        //            return;

        //        #region CCODE 1 : [Information]
        //        if (strCCODE == "1") // [Information]
        //        {
        //            if (mPosition[0] == "1" && mPosition[2] == "1") tRcp.sName = mlistParam[1];
        //        }
        //        #endregion CCODE 1 : [Information]

        //        #region CCODE 2 : [Common Strip Information]
        //        else if (strCCODE == "2") // [Common Strip Information]
        //        {
        //            if (mPosition[0] == "2" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dShSide);
        //            else if (mPosition[0] == "2" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dLnSide);
        //            else if (mPosition[0] == "2" && mPosition[2] == "3") Enum.TryParse(mlistParam[1], out tRcp.bDual);
        //            else if (mPosition[0] == "2" && mPosition[2] == "4") Enum.TryParse(mlistParam[1], out tRcp.bGrindMode);
        //            else if (mPosition[0] == "2" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dDrsPrid);
        //            else if (mPosition[0] == "2" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dDrsPrid);
        //            else if (mPosition[0] == "2" && mPosition[2] == "7") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].iShrtDrsPrd);
        //            else if (mPosition[0] == "2" && mPosition[2] == "8") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].iShrtDrsPrd);
        //            else if (mPosition[0] == "2" && mPosition[2] == "9") bool.TryParse(mlistParam[1], out tRcp.bDynamicSkip);
        //            else if (mPosition[0] == "2" && mPosition[2] == "10") int.TryParse(mlistParam[1], out tRcp.iPcbThickSelect);
        //            else if (mPosition[0] == "2" && mPosition[2] == "11") Enum.TryParse(mlistParam[1], out tRcp.eTopMoldSide);
        //            else if (mPosition[0] == "2" && mPosition[2] == "12") Enum.TryParse(mlistParam[1], out tRcp.eRcpMode);
        //            else if (mPosition[0] == "2" && mPosition[2] == "13") int.TryParse(mlistParam[1], out tRcp.nMaterialType);
        //            else if (mPosition[0] == "2" && mPosition[2] == "14") Enum.TryParse(mlistParam[1], out tRcp.eRedoMode);
        //            else if (mPosition[0] == "2" && mPosition[2] == "15") double.TryParse(mlistParam[1], out tRcp.dPcbRange);
        //            else if (mPosition[0] == "2" && mPosition[2] == "16") double.TryParse(mlistParam[1], out tRcp.dPcbMeanRange);
        //        }
        //        #endregion CCODE 2 : [Common Strip Information]

        //        #region CCODE 3 : [PCB Measure]
        //        else if (strCCODE == "3")
        //        {
        //            if (mPosition[0] == "3" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dfAlignOffset);
        //        }
        //        #endregion CCODE 3 : [PCB Measure]

        //        #region CCODE 4 : [Wheel File]
        //        else if (strCCODE == "4")
        //        {
        //            if (mPosition[0] == "4" && mPosition[2] == "1") tRcp.aData[(int)EWay.L].sWhl = mlistParam[1];
        //            else if (mPosition[0] == "4" && mPosition[2] == "2") tRcp.aData[(int)EWay.R].sWhl = mlistParam[1];
        //        }
        //        #endregion CCODE 4 : [Wheel File]

        //        #region CCODE 5 : [Common Contact Parameter]
        //        else if (strCCODE == "5")
        //        {
        //            if (mPosition[0] == "5" && mPosition[2] == "1") int.TryParse(mlistParam[1], out tRcp.iCol);
        //            else if (mPosition[0] == "5" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.iRow);
        //            else if (mPosition[0] == "5" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.dChipW);
        //            else if (mPosition[0] == "5" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.dChipH);
        //            else if (mPosition[0] == "5" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.UnitWOffset);
        //            else if (mPosition[0] == "5" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.UnitHOffset);
        //            else if (mPosition[0] == "5" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.dChipWGap);
        //            else if (mPosition[0] == "5" && mPosition[2] == "8") double.TryParse(mlistParam[1], out tRcp.dChipHGap);
        //            else if (mPosition[0] == "5" && mPosition[2] == "9") int.TryParse(mlistParam[1], out tRcp.iWinCnt);
        //            else if (mPosition[0] == "5" && mPosition[2] == "10") int.TryParse(mlistParam[1], out tRcp.iUnitCnt);
        //        }
        //        #endregion CCODE 5 : [Common Contact Parameter]

        //        #region CCODE 6 ~ 10 : [Common Contact Window - Start Position #n]
        //        else if (strCCODE == "6" || strCCODE == "7" || strCCODE == "8" || strCCODE == "9" || strCCODE == "10")
        //        {
        //            float fTemp = 0;
        //            if (mPosition[2] == "1")
        //            {
        //                float.TryParse(mlistParam[1], out fTemp);
        //                if (mPosition[0] == "6") tRcp.aWinSt[0].X = fTemp;
        //                else if (mPosition[0] == "7") tRcp.aWinSt[1].X = fTemp;
        //                else if (mPosition[0] == "8") tRcp.aWinSt[2].X = fTemp;
        //                else if (mPosition[0] == "9") tRcp.aWinSt[3].X = fTemp;
        //                else if (mPosition[0] == "10") tRcp.aWinSt[4].X = fTemp;
        //            }
        //            else if (mPosition[2] == "2")
        //            {
        //                float.TryParse(mlistParam[1], out fTemp);
        //                if (mPosition[0] == "6") tRcp.aWinSt[0].Y = fTemp;
        //                else if (mPosition[0] == "7") tRcp.aWinSt[1].Y = fTemp;
        //                else if (mPosition[0] == "8") tRcp.aWinSt[2].Y = fTemp;
        //                else if (mPosition[0] == "9") tRcp.aWinSt[3].Y = fTemp;
        //                else if (mPosition[0] == "10") tRcp.aWinSt[4].Y = fTemp;
        //            }
        //        }
        //        #endregion CCODE 6 ~ 10 : [Common Contact Window - Start Position #n]

        //        #region CCODE 11 : [Spindle Load Factor]
        //        else if (strCCODE == "11")
        //        {
        //            if (mPosition[0] == "11" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dSpdAuto);
        //            else if (mPosition[0] == "11" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dSpdError);
        //            else if (mPosition[0] == "11" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dSpdAuto);
        //            else if (mPosition[0] == "11" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dSpdError);
        //        }
        //        #endregion CCODE 11 : [Spindle Load Factor]

        //        #region CCODE 12 : [ETC - Magazine]
        //        else if (strCCODE == "12")
        //        {
        //            if (mPosition[0] == "12" && mPosition[2] == "1") int.TryParse(mlistParam[1], out tRcp.iMgzCnt);
        //            else if (mPosition[0] == "12" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dMgzPitch);
        //        }
        //        #endregion CCODE 12 : [ETC - Magazine]

        //        #region CCODE 13 : [ETC - Dry Part]
        //        else if (strCCODE == "13")
        //        {
        //            if (mPosition[0] == "13" && mPosition[2] == "1") bool.TryParse(mlistParam[1], out tRcp.bDryTop);
        //            else if (mPosition[0] == "13" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.iDryRPM);
        //            else if (mPosition[0] == "13" && mPosition[2] == "3") Enum.TryParse(mlistParam[1], out tRcp.eDryDir);
        //            else if (mPosition[0] == "13" && mPosition[2] == "4") int.TryParse(mlistParam[1], out tRcp.iDryCnt);
        //            else if (mPosition[0] == "13" && mPosition[2] == "5") int.TryParse(mlistParam[1], out tRcp.iOffpCleanStrip);
        //            else if (mPosition[0] == "13" && mPosition[2] == "6") int.TryParse(mlistParam[1], out tRcp.wtrVel);
        //            else if (mPosition[0] == "13" && mPosition[2] == "7") int.TryParse(mlistParam[1], out tRcp.wtrCnt);
        //        }
        //        #endregion CCODE 13 : [ETC - Dry Part]

        //        #region CCODE 14 : [ETC - Picker Vacuum Delay]
        //        else if (strCCODE == "14")
        //        {
        //            if (mPosition[0] == "14" && mPosition[2] == "1") int.TryParse(mlistParam[1], out tRcp.iPickDelayOn);
        //            else if (mPosition[0] == "14" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.iPlaceDelayOn);
        //            else if (mPosition[0] == "14" && mPosition[2] == "3") int.TryParse(mlistParam[1], out tRcp.iPickDelayOff);
        //            else if (mPosition[0] == "14" && mPosition[2] == "4") int.TryParse(mlistParam[1], out tRcp.iPlaceDelayOff);
        //        }
        //        #endregion CCODE 14 : [ETC - Picker Vacuum Delay]

        //        #region CCODE 15 : [ETC - LoaderPicker Clean Count]
        //        else if (strCCODE == "15")
        //        {
        //            if (mPosition[0] == "15" && mPosition[2] == "1") int.TryParse(mlistParam[1], out tRcp.iOnpWCleanCnt);
        //            else if (mPosition[0] == "15" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.iOnpACleanCnt);
        //        }
        //        #endregion CCODE 15 : [ETC - LoaderPicker Clean Count]

        //        #region CCODE 16 : [ETC - UnLoaderPicker Clean Count]
        //        else if (strCCODE == "16")
        //        {
        //            if (mPosition[0] == "16" && mPosition[2] == "1") int.TryParse(mlistParam[1], out tRcp.iOfpWCleanCnt);
        //            else if (mPosition[0] == "16" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.iOfpACleanCnt);
        //        }
        //        #endregion CCODE 16 : [ETC - UnLoaderPicker Clean Count]

        //        #region CCODE 17 : [ETC - BCR Part]
        //        else if (strCCODE == "17")
        //        {
        //            if (mPosition[0] == "17" && mPosition[2] == "1") bool.TryParse(mlistParam[1], out tRcp.bBcrSkip);
        //            else if (mPosition[0] == "17" && mPosition[2] == "2") bool.TryParse(mlistParam[1], out tRcp.bOriSkip);
        //            else if (mPosition[0] == "17" && mPosition[2] == "3") bool.TryParse(mlistParam[1], out tRcp.bOcrSkip);
        //            else if (mPosition[0] == "17" && mPosition[2] == "4") bool.TryParse(mlistParam[1], out tRcp.bBcrKeyInSkip);
        //            else if (mPosition[0] == "17" && mPosition[2] == "5") bool.TryParse(mlistParam[1], out tRcp.bVerifySkip);
        //            else if (mPosition[0] == "17" && mPosition[2] == "6") bool.TryParse(mlistParam[1], out tRcp.bMgzBcrSkip);
        //            else if (mPosition[0] == "17" && mPosition[2] == "7") bool.TryParse(mlistParam[1], out tRcp.bMgzVerifySkip);
        //        }
        //        #endregion CCODE 17 : [ETC - BCR Part]

        //        #region CCODE 18 : [ETC - Wheel RFID]
        //        else if (strCCODE == "18")
        //        {
        //            if (mPosition[0] == "18" && mPosition[2] == "1") bool.TryParse(mlistParam[1], out tRcp.bWhlRfidVeiifySkip);
        //        }
        //        #endregion CCODE 18 : [ETC - Wheel RFID]

        //        #region CCODE 19 : [ETC - IPG]
        //        else if (strCCODE == "19")
        //        {
        //            if (mPosition[0] == "19" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dIpgTablePos[0]);
        //            else if (mPosition[0] == "19" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dIpgStripPos[0]);
        //            else if (mPosition[0] == "19" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.dIpgTablePos[1]);
        //            else if (mPosition[0] == "19" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.dIpgStripPos[1]);
        //        }
        //        #endregion CCODE 19 : [ETC - IPG]

        //        #region CCODE 20 : [Set Position - On Loader]
        //        else if (strCCODE == "20")
        //        {
        //            if (mPosition[0] == "20" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dOnL_X_Algn);
        //            else if (mPosition[0] == "20" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dOnL_Y_Wait);
        //            else if (mPosition[0] == "20" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.LElvPX_Push);
        //            else if (mPosition[0] == "20" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.dOnL_Y_MgzBcr);
        //            else if (mPosition[0] == "20" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.dOnL_Z_Entry_Dn);
        //            else if (mPosition[0] == "20" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.dOnL_Z_Entry_Up);
        //            else if (mPosition[0] == "20" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.dOnL_Z_MgzBcr);
        //        }
        //        #endregion CCODE 20 : [Set Position - On Loader]

        //        #region CCODE 21 : [Set Position - In Rail]
        //        else if (strCCODE == "21")
        //        {
        //            if (mPosition[0] == "21" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dInr_X_Pick);
        //            else if (mPosition[0] == "21" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dInr_X_Bcr);
        //            else if (mPosition[0] == "21" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.dInr_X_Ori);
        //            else if (mPosition[0] == "21" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.dInr_X_Vision);
        //            else if (mPosition[0] == "21" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.dInr_X_Align);
        //            else if (mPosition[0] == "21" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.inrX_DfPos[0]);
        //            else if (mPosition[0] == "21" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.inrX_DfPos[1]);
        //            else if (mPosition[0] == "21" && mPosition[2] == "8") double.TryParse(mlistParam[1], out tRcp.inrX_DfPos[2]);
        //            else if (mPosition[0] == "21" && mPosition[2] == "9") double.TryParse(mlistParam[1], out tRcp.inrX_DfPos[3]);
        //            else if (mPosition[0] == "21" && mPosition[2] == "10") double.TryParse(mlistParam[1], out tRcp.inrX_DfPos[4]);
        //            else if (mPosition[0] == "21" && mPosition[2] == "11") double.TryParse(mlistParam[1], out tRcp.dInr_Y_Align);
        //            else if (mPosition[0] == "21" && mPosition[2] == "12") double.TryParse(mlistParam[1], out tRcp.RailY_InputGap);
        //            else if (mPosition[0] == "21" && mPosition[2] == "13") double.TryParse(mlistParam[1], out tRcp.RailY_ReleaseGap);
        //            else if (mPosition[0] == "21" && mPosition[2] == "14") double.TryParse(mlistParam[1], out tRcp.RailZ_Vacuum);
        //        }
        //        #endregion CCODE 21 : [Set Position - In Rail]

        //        #region CCODE 22 : [Set Position - On Loader Picker]
        //        else if (strCCODE == "22")
        //        {
        //            if (mPosition[0] == "22" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dOnP_Z_Pick);
        //            else if (mPosition[0] == "22" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dOnP_Z_Place);
        //            else if (mPosition[0] == "22" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.dOnP_Z_Slow);
        //            else if (mPosition[0] == "22" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.dOnp_X_Clean);
        //            else if (mPosition[0] == "22" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.dOnp_Z_Clean);
        //            else if (mPosition[0] == "22" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.dOnp_X_Bcr);
        //            else if (mPosition[0] == "22" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.dOnp_X_Ori);
        //            else if (mPosition[0] == "22" && mPosition[2] == "8") double.TryParse(mlistParam[1], out tRcp.dOnp_Z_Bcr);
        //            else if (mPosition[0] == "22" && mPosition[2] == "9") double.TryParse(mlistParam[1], out tRcp.dOnp_Z_Ori);
        //            else if (mPosition[0] == "22" && mPosition[2] == "10") double.TryParse(mlistParam[1], out tRcp.dOnp_Y_Bcr);
        //            else if (mPosition[0] == "22" && mPosition[2] == "11") double.TryParse(mlistParam[1], out tRcp.dOnp_Y_Ori);
        //            else if (mPosition[0] == "22" && mPosition[2] == "12") double.TryParse(mlistParam[1], out tRcp.dOnp_X_BcrSecon);
        //            else if (mPosition[0] == "22" && mPosition[2] == "13") double.TryParse(mlistParam[1], out tRcp.dOnp_Y_BcrSecon);
        //            else if (mPosition[0] == "22" && mPosition[2] == "14") double.TryParse(mlistParam[1], out tRcp.dOnp_X_Bcr_TbL);
        //            else if (mPosition[0] == "22" && mPosition[2] == "15") double.TryParse(mlistParam[1], out tRcp.dOnp_X_Ori_TbL);
        //            else if (mPosition[0] == "22" && mPosition[2] == "16") double.TryParse(mlistParam[1], out tRcp.dOnp_X_Bcr_TbR);
        //            else if (mPosition[0] == "22" && mPosition[2] == "17") double.TryParse(mlistParam[1], out tRcp.dOnp_X_Ori_TbR);
        //            else if (mPosition[0] == "22" && mPosition[2] == "18") double.TryParse(mlistParam[1], out tRcp.dOnp_Z_Bcr_TbL);
        //            else if (mPosition[0] == "22" && mPosition[2] == "19") double.TryParse(mlistParam[1], out tRcp.dOnp_Z_Ori_TbL);
        //            else if (mPosition[0] == "22" && mPosition[2] == "20") double.TryParse(mlistParam[1], out tRcp.dOnp_Z_Bcr_TbR);
        //            else if (mPosition[0] == "22" && mPosition[2] == "21") double.TryParse(mlistParam[1], out tRcp.dOnp_Z_Ori_TbR);
        //            else if (mPosition[0] == "22" && mPosition[2] == "22") double.TryParse(mlistParam[1], out tRcp.dOnp_Y_Bcr_TbL);
        //            else if (mPosition[0] == "22" && mPosition[2] == "23") double.TryParse(mlistParam[1], out tRcp.dOnp_Y_Ori_TbL);
        //            else if (mPosition[0] == "22" && mPosition[2] == "24") double.TryParse(mlistParam[1], out tRcp.dOnp_Y_Bcr_TbR);
        //            else if (mPosition[0] == "22" && mPosition[2] == "25") double.TryParse(mlistParam[1], out tRcp.dOnp_Y_Ori_TbR);
        //            else if (mPosition[0] == "22" && mPosition[2] == "26") double.TryParse(mlistParam[1], out tRcp.dOnp_Y_RailPitch);
        //        }
        //        #endregion CCODE 22 : [Set Position - On Loader Picker]

        //        #region CCODE 23 : [Set Position - Grind Left]
        //        else if (strCCODE == "23")
        //        {
        //            if (mPosition[0] == "23" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aGrd_Y_Start[0]);
        //            else if (mPosition[0] == "23" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aGrd_Y_End[0]);
        //            else if (mPosition[0] == "23" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aGrd_Y_Ori[0]);
        //            else if (mPosition[0] == "23" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.StagX_Offset[0]);
        //        }
        //        #endregion CCODE 23 : [Set Position - Grind Left]

        //        #region CCODE 24 : [Set Position - Grind Right]
        //        else if (strCCODE == "24")
        //        {
        //            if (mPosition[0] == "24" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aGrd_Y_Start[1]);
        //            else if (mPosition[0] == "24" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aGrd_Y_End[1]);
        //            else if (mPosition[0] == "24" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aGrd_Y_Ori[1]);
        //            else if (mPosition[0] == "24" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.StagX_Offset[1]);
        //        }
        //        #endregion CCODE 24 : [Set Position - Grind Right]

        //        #region CCODE 25 : [Set Position - Off Loader Picker]
        //        else if (strCCODE == "25")
        //        {
        //            if (mPosition[0] == "25" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dOffP_X_ClnStart);
        //            else if (mPosition[0] == "25" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dOffP_X_ClnEnd);
        //            else if (mPosition[0] == "25" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.dOffP_Z_Pick);
        //            else if (mPosition[0] == "25" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.dOffP_Z_Place);
        //            else if (mPosition[0] == "25" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.dOffP_Z_Slow);
        //            else if (mPosition[0] == "25" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.dOffP_Z_PlaceDn);
        //            else if (mPosition[0] == "25" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.UPnpZ_CleanStrip);
        //            else if (mPosition[0] == "25" && mPosition[2] == "8") double.TryParse(mlistParam[1], out tRcp.dUpnp_X_VisionFront);
        //            else if (mPosition[0] == "25" && mPosition[2] == "9") double.TryParse(mlistParam[1], out tRcp.dUpnp_X_VisionRear);
        //            else if (mPosition[0] == "25" && mPosition[2] == "10") double.TryParse(mlistParam[1], out tRcp.dUpnp_X_VisionExist);
        //            else if (mPosition[0] == "25" && mPosition[2] == "11") double.TryParse(mlistParam[1], out tRcp.dUpnp_Z_Picture);
        //            else if (mPosition[0] == "25" && mPosition[2] == "12") double.TryParse(mlistParam[1], out tRcp.dUpnp_Z_Exist);
        //        }
        //        #endregion CCODE 25 : [Set Position - Off Loader Picker]

        //        #region CCODE 26 : [Set Position - Dry]
        //        else if (strCCODE == "26")
        //        {
        //            if (mPosition[0] == "26" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dDry_R_Check1);
        //            else if (mPosition[0] == "26" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dDry_R_Check2);
        //            else if (mPosition[0] == "26" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.dDry_Z_Vision_Check);
        //        }
        //        #endregion CCODE 26 : [Set Position - Dry]

        //        #region CCODE 27 : [Set Position - Off Loader]
        //        else if (strCCODE == "27")
        //        {
        //            if (mPosition[0] == "27" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.dOffL_Y_Wait);
        //            else if (mPosition[0] == "27" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.dOffL_X_Algn);
        //            else if (mPosition[0] == "27" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.dOffL_Y_MgzBcr);
        //            else if (mPosition[0] == "27" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.dOffL_Z_TRcv_Dn);
        //            else if (mPosition[0] == "27" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.dOffL_Z_TRcv_Up);
        //            else if (mPosition[0] == "27" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.dOffL_Z_BRcv_Dn);
        //            else if (mPosition[0] == "27" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.dOffL_Z_BRcv_Up);
        //            else if (mPosition[0] == "27" && mPosition[2] == "8") double.TryParse(mlistParam[1], out tRcp.dOffL_Z_MgzBcr);
        //        }
        //        #endregion CCODE 27 : [Set Position - Off Loader]

        //        if (CLicense.laserType != ELaserType.None && CLicense.laserUsage == ELaserUsage.IPG)
        //        {
        //            #region CCODE 31 ~ 35 : [NCG Contact Window - Start Position #n]
        //            if (strCCODE == "31" || strCCODE == "32" || strCCODE == "33" || strCCODE == "34" || strCCODE == "35")
        //            {
        //                float fTemp = 0;
        //                if (mPosition[2] == "1")
        //                {
        //                    float.TryParse(mlistParam[1], out fTemp);
        //                    if (mPosition[0] == "31") tRcp.aSegWinSt[0].X = fTemp;
        //                    else if (mPosition[0] == "32") tRcp.aSegWinSt[1].X = fTemp;
        //                    else if (mPosition[0] == "33") tRcp.aSegWinSt[2].X = fTemp;
        //                    else if (mPosition[0] == "34") tRcp.aSegWinSt[3].X = fTemp;
        //                    else if (mPosition[0] == "35") tRcp.aSegWinSt[4].X = fTemp;
        //                }
        //                else if (mPosition[2] == "2")
        //                {
        //                    float.TryParse(mlistParam[1], out fTemp);
        //                    if (mPosition[0] == "31") tRcp.aSegWinSt[0].Y = fTemp;
        //                    else if (mPosition[0] == "32") tRcp.aSegWinSt[1].Y = fTemp;
        //                    else if (mPosition[0] == "33") tRcp.aSegWinSt[2].Y = fTemp;
        //                    else if (mPosition[0] == "34") tRcp.aSegWinSt[3].Y = fTemp;
        //                    else if (mPosition[0] == "35") tRcp.aSegWinSt[4].Y = fTemp;
        //                }
        //            }
        //            #endregion CCODE 31 ~ 35 : [NCG Contact Window - Start Position #n]
        //        }

        //        #region CCODE 1000 : [Left Data - Strip]
        //        else if (strCCODE == "1000")
        //        {
        //            if (mPosition[0] == "1000" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dTotalTh);
        //            else if (mPosition[0] == "1000" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dPcbTh);
        //            else if (mPosition[0] == "1000" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dMoldTh);
        //            else if (mPosition[0] == "1000" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dGrdTargetOffset);
        //            else if (mPosition[0] == "1000" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dWheelLossUpdateLimit);
        //            else if (mPosition[0] == "1000" && mPosition[2] == "6") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].bUse_Zaxis_Offset_AfGrd_1stStep);
        //            else if (mPosition[0] == "1000" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dZ_AfGrd_1stStep_Offset);
        //        }
        //        #endregion CCODE 1000 : [Left Data - Strip]

        //        #region CCODE 1001 : [Left Data - Step]
        //        else if (strCCODE == "1001")
        //        {
        //            if (mPosition[0] == "1001" && mPosition[2] == "1") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].eGrdMod);
        //            else if (mPosition[0] == "1001" && mPosition[2] == "2") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].eStartMode);
        //            else if (mPosition[0] == "1001" && mPosition[2] == "3") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].eStepValueType);
        //            else if (mPosition[0] == "1001" && mPosition[2] == "4") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].nSparkOutCnt);
        //        }
        //        #endregion CCODE 1001 : [Left Data - Step]

        //        #region CCODE 1002 : [Left Data - Measure Limit]
        //        else if (strCCODE == "1002")
        //        {
        //            if (mPosition[0] == "1002" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dBfLimit);
        //            else if (mPosition[0] == "1002" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dBfLimitLower);
        //            else if (mPosition[0] == "1002" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dAfLimit);
        //            else if (mPosition[0] == "1002" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dTTV);
        //            else if (mPosition[0] == "1002" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dOneLimit);
        //            else if (mPosition[0] == "1002" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dOneOver);
        //            else if (mPosition[0] == "1002" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dStepTTVLmit);
        //        }
        //        #endregion CCODE 1002 : [Left Data - Measure Limit]

        //        #region CCODE 1003 : [Left Data - Top Cleaner]
        //        else if (strCCODE == "1003")
        //        {
        //            if (mPosition[0] == "1003" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dTpBubSpd);
        //            else if (mPosition[0] == "1003" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].iTpBubCnt);
        //            else if (mPosition[0] == "1003" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dTpAirSpd);
        //            else if (mPosition[0] == "1003" && mPosition[2] == "4") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].iTpAirCnt);
        //            else if (mPosition[0] == "1003" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dTpSpnSpd);
        //            else if (mPosition[0] == "1003" && mPosition[2] == "6") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].iTpSpnCnt);
        //        }
        //        #endregion CCODE 1003 : [Left Data - Top Cleaner]

        //        #region CCODE 1004 : [Left Data - Measure RNR]
        //        else if (strCCODE == "1004")
        //        {
        //            if (mPosition[0] == "1004" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dPrbOffset);
        //            else if (mPosition[0] == "1004" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dIpgOffset);
        //        }
        //        #endregion CCODE 1004 : [Left Data - Measure RNR]

        //        #region CCODE 1005 : [Left Data - Measure Strip One Point]
        //        else if (strCCODE == "1005")
        //        {
        //            if (mPosition[0] == "1005" && mPosition[2] == "1") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].bOnePointXPosFix);
        //            else if (mPosition[0] == "1005" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].iOnePointWin);
        //            else if (mPosition[0] == "1005" && mPosition[2] == "3") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].iOnePointCol);
        //            else if (mPosition[0] == "1005" && mPosition[2] == "4") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].iOnePointRow);
        //        }
        //        #endregion CCODE 1005 : [Left Data - Measure Strip One Point]

        //        #region CCODE 1101 ~ 1112 : [Left Data - Step #n]
        //        else if (strCCODE == "1101" || strCCODE == "1102" || strCCODE == "1103" || strCCODE == "1104" || strCCODE == "1105" ||
        //                strCCODE == "1106" || strCCODE == "1107" || strCCODE == "1108" || strCCODE == "1109" || strCCODE == "1110" ||
        //                strCCODE == "1111" || strCCODE == "1112")
        //        {
        //            int j = 0;
        //            if (mPosition[0] == "1101") j = 0;
        //            else if (mPosition[0] == "1102") j = 1;
        //            else if (mPosition[0] == "1103") j = 2;
        //            else if (mPosition[0] == "1104") j = 3;
        //            else if (mPosition[0] == "1105") j = 4;
        //            else if (mPosition[0] == "1106") j = 5;
        //            else if (mPosition[0] == "1107") j = 6;
        //            else if (mPosition[0] == "1108") j = 7;
        //            else if (mPosition[0] == "1109") j = 8;
        //            else if (mPosition[0] == "1110") j = 9;
        //            else if (mPosition[0] == "1111") j = 10;
        //            else if (mPosition[0] == "1112") j = 11;

        //            if (mPosition[2] == "1") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].use);
        //            else if (mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].air);
        //            else if (mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].target);
        //            else if (mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].cycle);
        //            else if (mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].pitch);
        //            else if (mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].table);
        //            else if (mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].zdownSpeed);
        //            else if (mPosition[2] == "8") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].spindle);
        //            else if (mPosition[2] == "9") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].startDir);
        //            else if (mPosition[2] == "10") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].endDir);
        //            else if (mPosition[2] == "11") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].modeXY);
        //            else if (mPosition[2] == "12") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].inDepth);
        //            else if (mPosition[2] == "13") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].stepMeasureMode);
        //            else if (mPosition[2] == "14") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].grdTarget);
        //            else if (mPosition[2] == "15") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].reShift);
        //            else if (mPosition[2] == "16") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].reCount);
        //            else if (mPosition[2] == "17") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].ipg_use);
        //            else if (mPosition[2] == "18") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].ipg_zcontact);
        //            else if (mPosition[2] == "19") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].ipg_zlimit);
        //            else if (mPosition[2] == "20") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].ipg_start);
        //            else if (mPosition[2] == "21") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].ipg_end);
        //            else if (mPosition[2] == "22") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].ipg_daqcount);
        //            else if (mPosition[2] == "23") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].ipg_daqrange);
        //            else if (mPosition[2] == "24") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].bACreepFeed);
        //            else if (mPosition[2] == "25") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aSteps[j].nextStepAdjust);
        //        }
        //        #endregion CCODE 1101 ~ 1112 : [Left Data - Step #n]

        //        #region CCODE 1200 : [Left Data - Before Contact Position List]
        //        else if (strCCODE == "1200")
        //        {
        //            int nNum1 = 0;
        //            int nNum2 = 0;
        //            int.TryParse(mPosition[1], out nNum1);
        //            int.TryParse(mPosition[2], out nNum2);

        //            if (i % 4 == 0) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aPosBf[nNum1, nNum2].bUse);
        //            else if (i % 4 == 1) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aPosBf[nNum1, nNum2].bStep);
        //            else if (i % 4 == 2) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aPosBf[nNum1, nNum2].dX);
        //            else if (i % 4 == 3) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aPosBf[nNum1, nNum2].dY);
        //        }
        //        #endregion CCODE 1200 : [Left Data - Before Contact Position List]

        //        #region CCODE 1201 : [Left Data - After Contact Position List]
        //        else if (strCCODE == "1201")
        //        {
        //            int nNum1 = 0;
        //            int nNum2 = 0;
        //            int.TryParse(mPosition[1], out nNum1);
        //            int.TryParse(mPosition[2], out nNum2);

        //            if (i % 4 == 0) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aPosAf[nNum1, nNum2].bUse);
        //            else if (i % 4 == 1) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aPosAf[nNum1, nNum2].bStep);
        //            else if (i % 4 == 2) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aPosAf[nNum1, nNum2].dX);
        //            else if (i % 4 == 3) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aPosAf[nNum1, nNum2].dY);
        //        }
        //        #endregion CCODE 1201 : [Left Data - After Contact Position List]

        //        if (CLicense.laserType != ELaserType.None && CLicense.laserUsage == ELaserUsage.IPG)
        //        {
        //            #region CCODE 1210 : [Left Data - NCG Contact Segment Parameter]
        //            if (strCCODE == "1210")
        //            {
        //                if (mPosition[0] == "1210" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dChipTopGap);
        //                else if (mPosition[0] == "1210" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dChipMeaDist);
        //            }
        //            #endregion CCODE 1210 : [Left Data - NCG Contact Segment Parameter]

        //            #region CCODE 1211 : [Left Data - NCG Offset Parameter]
        //            else if (strCCODE == "1211")
        //            {
        //                if (mPosition[0] == "1211" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dNCGTblOffset);
        //                else if (mPosition[0] == "1211" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].dNCGStrOffset);
        //                else if (mPosition[0] == "1211" && mPosition[2] == "3") int.TryParse(mlistParam[1], out tRcp.iSegRow);
        //                else if (mPosition[0] == "1211" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.dSegH);
        //                else if (mPosition[0] == "1211" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.dSegHGap);
        //                else if (mPosition[0] == "1211" && mPosition[2] == "6") int.TryParse(mlistParam[1], out tRcp.iSegWinCnt);

        //            }
        //            #endregion CCODE 1211 : [Left Data - NCG Offset Parameter]

        //            #region CCODE 1212 : [Left Data - NCG Contact Segment List]
        //            else if (strCCODE == "1212")
        //            {
        //                int nNum1 = 0;
        //                int nNum2 = 0;
        //                int.TryParse(mPosition[1], out nNum1);
        //                int.TryParse(mPosition[2], out nNum2);

        //                if (i % 4 == 0) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aNCGSeg[nNum1, nNum2].bUse);
        //                else if (i % 4 == 1) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aNCGSeg[nNum1, nNum2].bStep);
        //                else if (i % 4 == 2) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aNCGSeg[nNum1, nNum2].dX);
        //                else if (i % 4 == 3) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.L].aNCGSeg[nNum1, nNum2].dY);
        //            }
        //            #endregion CCODE 1212 : [Left Data - NCG Contact Segment List]
        //        }

        //        #region CCODE 2000 : [Right Data - Strip]
        //        else if (strCCODE == "2000")
        //        {
        //            if (mPosition[0] == "2000" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dTotalTh);
        //            else if (mPosition[0] == "2000" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dPcbTh);
        //            else if (mPosition[0] == "2000" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dMoldTh);
        //            else if (mPosition[0] == "2000" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dGrdTargetOffset);
        //            else if (mPosition[0] == "2000" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dWheelLossUpdateLimit);
        //            else if (mPosition[0] == "2000" && mPosition[2] == "6") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].bUse_Zaxis_Offset_AfGrd_1stStep);
        //            else if (mPosition[0] == "2000" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dZ_AfGrd_1stStep_Offset);
        //        }
        //        #endregion CCODE 2000 : [Right Data - Strip]

        //        #region CCODE 2001 : [Right Data - Step]
        //        else if (strCCODE == "2001")
        //        {
        //            if (mPosition[0] == "2001" && mPosition[2] == "1") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].eGrdMod);
        //            else if (mPosition[0] == "2001" && mPosition[2] == "2") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].eStartMode);
        //            else if (mPosition[0] == "2001" && mPosition[2] == "3") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].eStepValueType);
        //            else if (mPosition[0] == "2001" && mPosition[2] == "4") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].nSparkOutCnt);
        //        }
        //        #endregion CCODE 2001 : [Right Data - Step]

        //        #region CCODE 2002 : [Right Data - Measure Limit]
        //        else if (strCCODE == "2002")
        //        {
        //            if (mPosition[0] == "2002" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dBfLimit);
        //            else if (mPosition[0] == "2002" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dBfLimitLower);
        //            else if (mPosition[0] == "2002" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dAfLimit);
        //            else if (mPosition[0] == "2002" && mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dTTV);
        //            else if (mPosition[0] == "2002" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dOneLimit);
        //            else if (mPosition[0] == "2002" && mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dOneOver);
        //            else if (mPosition[0] == "2002" && mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dStepTTVLmit);
        //        }
        //        #endregion CCODE 2002 : [Right Data - Measure Limit]

        //        #region CCODE 2003 : [Right Data - Top Cleaner]
        //        else if (strCCODE == "2003")
        //        {
        //            if (mPosition[0] == "2003" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dTpBubSpd);
        //            else if (mPosition[0] == "2003" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].iTpBubCnt);
        //            else if (mPosition[0] == "2003" && mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dTpAirSpd);
        //            else if (mPosition[0] == "2003" && mPosition[2] == "4") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].iTpAirCnt);
        //            else if (mPosition[0] == "2003" && mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dTpSpnSpd);
        //            else if (mPosition[0] == "2003" && mPosition[2] == "6") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].iTpSpnCnt);
        //        }
        //        #endregion CCODE 2003 : [Right Data - Top Cleaner]

        //        #region CCODE 2004 : [Right Data - Measure RNR]
        //        else if (strCCODE == "2004")
        //        {
        //            if (mPosition[0] == "2004" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dPrbOffset);
        //            else if (mPosition[0] == "2004" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dIpgOffset);
        //        }
        //        #endregion CCODE 2004 : [Right Data - Measure RNR]

        //        #region CCODE 2005 : [Right Data - Measure Strip One Point]
        //        else if (strCCODE == "2005")
        //        {
        //            if (mPosition[0] == "2005" && mPosition[2] == "1") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].bOnePointXPosFix);
        //            else if (mPosition[0] == "2005" && mPosition[2] == "2") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].iOnePointWin);
        //            else if (mPosition[0] == "2005" && mPosition[2] == "3") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].iOnePointCol);
        //            else if (mPosition[0] == "2005" && mPosition[2] == "4") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].iOnePointRow);
        //        }
        //        #endregion CCODE 2005 : [Right Data - Measure Strip One Point]

        //        #region CCODE 2101 ~ 2112 : [Right Data - Step #n]
        //        else if (strCCODE == "2101" || strCCODE == "2102" || strCCODE == "2103" || strCCODE == "2104" || strCCODE == "2105" ||
        //                strCCODE == "2106" || strCCODE == "2107" || strCCODE == "2108" || strCCODE == "2109" || strCCODE == "2110" ||
        //                strCCODE == "2111" || strCCODE == "2112")
        //        {
        //            int j = 0;
        //            if (mPosition[0] == "2101") j = 0;
        //            else if (mPosition[0] == "2102") j = 1;
        //            else if (mPosition[0] == "2103") j = 2;
        //            else if (mPosition[0] == "2104") j = 3;
        //            else if (mPosition[0] == "2105") j = 4;
        //            else if (mPosition[0] == "2106") j = 5;
        //            else if (mPosition[0] == "2107") j = 6;
        //            else if (mPosition[0] == "2108") j = 7;
        //            else if (mPosition[0] == "2109") j = 8;
        //            else if (mPosition[0] == "2110") j = 9;
        //            else if (mPosition[0] == "2111") j = 10;
        //            else if (mPosition[0] == "2112") j = 11;

        //            if (mPosition[2] == "1") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].use);
        //            else if (mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].air);
        //            else if (mPosition[2] == "3") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].target);
        //            else if (mPosition[2] == "4") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].cycle);
        //            else if (mPosition[2] == "5") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].pitch);
        //            else if (mPosition[2] == "6") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].table);
        //            else if (mPosition[2] == "7") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].zdownSpeed);
        //            else if (mPosition[2] == "8") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].spindle);
        //            else if (mPosition[2] == "9") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].startDir);
        //            else if (mPosition[2] == "10") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].endDir);
        //            else if (mPosition[2] == "11") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].modeXY);
        //            else if (mPosition[2] == "12") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].inDepth);
        //            else if (mPosition[2] == "13") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].stepMeasureMode);
        //            else if (mPosition[2] == "14") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].grdTarget);
        //            else if (mPosition[2] == "15") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].reShift);
        //            else if (mPosition[2] == "16") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].reCount);
        //            else if (mPosition[2] == "17") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].ipg_use);
        //            else if (mPosition[2] == "18") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].ipg_zcontact);
        //            else if (mPosition[2] == "19") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].ipg_zlimit);
        //            else if (mPosition[2] == "20") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].ipg_start);
        //            else if (mPosition[2] == "21") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].ipg_end);
        //            else if (mPosition[2] == "22") int.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].ipg_daqcount);
        //            else if (mPosition[2] == "23") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].ipg_daqrange);
        //            else if (mPosition[2] == "24") bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].bACreepFeed);
        //            else if (mPosition[2] == "25") Enum.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aSteps[j].nextStepAdjust);
        //        }
        //        #endregion CCODE 2101 ~ 2112 : [Right Data - Step #n]

        //        #region CCODE 2200 : [Right Data - Before Contact Position List]
        //        else if (strCCODE == "2200")
        //        {
        //            int nNum1 = 0;
        //            int nNum2 = 0;
        //            int.TryParse(mPosition[1], out nNum1);
        //            int.TryParse(mPosition[2], out nNum2);

        //            if (i % 4 == 0) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aPosBf[nNum1, nNum2].bUse);
        //            else if (i % 4 == 1) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aPosBf[nNum1, nNum2].bStep);
        //            else if (i % 4 == 2) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aPosBf[nNum1, nNum2].dX);
        //            else if (i % 4 == 3) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aPosBf[nNum1, nNum2].dY);
        //        }
        //        #endregion CCODE 2200 : [Right Data - Before Contact Position List]

        //        #region CCODE 2201 : [Right Data - After Contact Position List]
        //        else if (strCCODE == "2201")
        //        {
        //            int nNum1 = 0;
        //            int nNum2 = 0;
        //            int.TryParse(mPosition[1], out nNum1);
        //            int.TryParse(mPosition[2], out nNum2);

        //            if (i % 4 == 0) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aPosAf[nNum1, nNum2].bUse);
        //            else if (i % 4 == 1) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aPosAf[nNum1, nNum2].bStep);
        //            else if (i % 4 == 2) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aPosAf[nNum1, nNum2].dX);
        //            else if (i % 4 == 3) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aPosAf[nNum1, nNum2].dY);
        //        }
        //        #endregion CCODE 2201 : [Right Data - After Contact Position List]

        //        if (CLicense.laserType != ELaserType.None && CLicense.laserUsage == ELaserUsage.IPG)
        //        {
        //            #region CCODE 2210 : [Right Data - NCG Contact Segment Parameter]
        //            if (strCCODE == "2210")
        //            {
        //                if (mPosition[0] == "2210" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dChipTopGap);
        //                else if (mPosition[0] == "2210" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dChipMeaDist);
        //            }
        //            #endregion CCODE 2210 : [Right Data - NCG Contact Segment Parameter]

        //            #region CCODE 2211 : [Right Data - NCG Offset Parameter]
        //            else if (strCCODE == "2211")
        //            {
        //                if (mPosition[0] == "2211" && mPosition[2] == "1") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dNCGTblOffset);
        //                else if (mPosition[0] == "2211" && mPosition[2] == "2") double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].dNCGStrOffset);
        //            }
        //            #endregion CCODE 2211 : [Right Data - NCG Offset Parameter]

        //            #region CCODE 2212 : [Right Data - NCG Contact Segment List]
        //            else if (strCCODE == "2212")
        //            {
        //                int nNum1 = 0;
        //                int nNum2 = 0;
        //                int.TryParse(mPosition[1], out nNum1);
        //                int.TryParse(mPosition[2], out nNum2);

        //                if (i % 4 == 0) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aNCGSeg[nNum1, nNum2].bUse);
        //                else if (i % 4 == 1) bool.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aNCGSeg[nNum1, nNum2].bStep);
        //                else if (i % 4 == 2) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aNCGSeg[nNum1, nNum2].dX);
        //                else if (i % 4 == 3) double.TryParse(mlistParam[1], out tRcp.aData[(int)EWay.R].aNCGSeg[nNum1, nNum2].dY);
        //            }
        //            #endregion CCODE 2212 : [Right Data - NCG Contact Segment List]
        //        }

        //    }
        //}
        public byte _check_RecipeChangeStatus()
        {

            if (Data.State != EState.MANUAL && Data.State != EState.INITIAL && Data.State != EState.ToSTOP)
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("_check_RecipeChangeStatus : [{0}] Current EqStatus : [{1}] Recipe변경을 할수 없는 설비 상태 ", (byte)GemEnum.ACKC7.EqProcStatus_Processing, Data.State));
                return (byte)GemEnum.ACKC7.EqProcStatus_Processing;
            }
            //else if (LotManager.IsExistOpenLot() == true)
            //{
            //    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("_check_RecipeChangeStatus : [{0}] Lot이 Open되어 있는 상태", (byte)GemEnum.ACKC7.LotOpened));
            //    return (byte)GemEnum.ACKC7.LotOpened;
            //}
            //else if (Data.bCheckMainView == false)
            //{
            //    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("_check_RecipeChangeStatus : [{0}] 메인화면이외 화면", (byte)GemEnum.ACKC7.Eq_in_Operation));
            //    return (byte)GemEnum.ACKC7.Eq_in_Operation;
            //}
            //else
            return (byte)GemEnum.ACKC7.Accepted;


        }
        public byte _Check_PPSELECT_RecipeCheck(string recipeName)
        {
            byte Ack7 = 0;

            // Device 그룹이 같은지 확인, 다를경우 위험할수있다고 판단
            if (gemConfig.UseRecipeFolder == false)
            {
                string[] sSeparators = new string[] { "\\" };
                string[] sSplitPath = recipeName.Split(sSeparators, StringSplitOptions.RemoveEmptyEntries);
                string[] sName = Data.DevCur.Split(sSeparators, StringSplitOptions.RemoveEmptyEntries);

                if (sSplitPath[sSplitPath.Length - 2] != sName[sName.Length - 2])
                {
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("_Check_PPSELECT_RecipeCheck : [{0}] 현재 Recipe와 Group이 다름. 확인 필요", (byte)GemEnum.ACKC7.Mismatch_GroupName));
                    Ack7 = (byte)GemEnum.ACKC7.Mismatch_GroupName;
                }
            }

            return Ack7;
        }
        #endregion S7계열 Recipe관련 Command

        #region S10F1
        public void SendS10F1_TerminalRequest(string strMsg)
        {
            byte nTID = 0x00;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "SendS10F1_TerminalRequest()");

            int lMsgId = mgem.CreateMsg(10, 1, 1);
            mgem.OpenListItem(lMsgId);
                mgem.AddBinaryItem(lMsgId, nTID);
                mgem.AddAsciiItem(lMsgId, strMsg, strMsg.Length);
            mgem.CloseListItem(lMsgId);
            mgem.SendMsg(lMsgId);
        }
        #endregion

        #region S14계열
        public void OnS14F1_GetAttrRequest(string stripId)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS14F1_GetAttrRequest()");

            int IMsgId = mgem.CreateMsg(14, 1, 1);
            mgem.AddListItem(IMsgId, 5);
            {
                mgem.AddAsciiItem(IMsgId, "", 0);
                mgem.AddAsciiItem(IMsgId, ATTRI.LOTOPER, ATTRI.LOTOPER.Length);
                mgem.AddListItem(IMsgId, 1);
                {
                    mgem.AddAsciiItem(IMsgId, stripId, stripId.Length);
                }
                mgem.AddListItem(IMsgId, 0);
                mgem.AddListItem(IMsgId, 3);
                {
                    mgem.AddAsciiItem(IMsgId, ATTRI.LOTID, ATTRI.LOTID.Length);
                    mgem.AddAsciiItem(IMsgId, ATTRI.DCC, ATTRI.DCC.Length);
                    mgem.AddAsciiItem(IMsgId, ATTRI.OPCODE, ATTRI.OPCODE.Length);
                }
            }

            mgem.SendMsg(IMsgId);
        }
        public void OnS14F2_GetAttrData(int lMsgId)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnS14F2_GetAttrData()");

            byte nOBJACK = 0, nCntOfQtyOfStrip = 0;
            string strOBJID = "", strStripQty = "", strLOTID = "", strDCC = "", strSM = "", strOPCODE = "", strPCBID = "", strQtyOfStrip = "", strATTRID = "", strATTRIValue = "";
            List<string> pListStripId = new List<string>();

            int nCntOfItem = 0;
            int nCntOfError = 0, k = 0;
            byte nError = 0;
            string strError = "";
            mgem.GetListItemOpen(lMsgId);
            {
                nCntOfItem = mgem.GetListItemOpen(lMsgId);
                if (nCntOfItem != 0)
                {
                    mgem.GetListItemOpen(lMsgId);
                    {
                        mgem.GetAsciiItem(lMsgId, ref strOBJID); // obj id = pcbid

                        int nCntOfAttri = mgem.GetListItemOpen(lMsgId);
                        for (int i = 0; i < nCntOfAttri; i++)
                        {
                            mgem.GetListItemOpen(lMsgId);
                            {
                                mgem.GetAsciiItem(lMsgId, ref strATTRID);
                                if (strATTRID == ATTRI.LOTID)
                                {
                                    mgem.GetAsciiItem(lMsgId, ref strATTRIValue);
                                    strLOTID = strATTRIValue;
                                }
                                else if (strATTRID == ATTRI.DCC)
                                {
                                    mgem.GetAsciiItem(lMsgId, ref strATTRIValue);
                                    strDCC = strATTRIValue;
                                }
                                else if (strATTRID == ATTRI.SM)
                                {
                                    mgem.GetAsciiItem(lMsgId, ref strATTRIValue);
                                    strSM = strATTRIValue;
                                }
                                else if (strATTRID == ATTRI.OPCODE)
                                {
                                    mgem.GetAsciiItem(lMsgId, ref strATTRIValue);
                                    strOPCODE = strATTRIValue;
                                }
                                else if (strATTRID == ATTRI.STRIP_QTY)
                                {
                                    mgem.GetAsciiItem(lMsgId, ref strATTRIValue);
                                    strStripQty = strATTRIValue;
                                }
                                else if (strATTRID == ATTRI.QAUNTITY_OF_STRIP)          // Lot's strip list
                                {
                                    int nFormat = mgem.GetNextItemFormat(lMsgId);
                                    if (nFormat == ITEMFORMAT.U1)
                                    {
                                        mgem.GetU1Item(lMsgId, ref nCntOfQtyOfStrip);
                                        strQtyOfStrip = nCntOfQtyOfStrip.ToString();
                                    }
                                    else if (nFormat == ITEMFORMAT.A)
                                    {
                                        mgem.GetAsciiItem(lMsgId, ref strATTRIValue);
                                        strQtyOfStrip = strATTRIValue;
                                    }
                                }
                                else if (strATTRID == ATTRI.STRIP_ID_LIST)              // Lot's strip list
                                {
                                    int nCntOfStripId = 0;
                                    nCntOfStripId = mgem.GetListItemOpen(lMsgId);
                                    for (int j = 0; j < nCntOfStripId; j++)
                                    {
                                        mgem.GetAsciiItem(lMsgId, ref strATTRIValue);
                                        pListStripId.Add(strATTRIValue);
                                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("strATTRIValue={0}", strATTRIValue));
                                    }
                                    mgem.GetListItemClose(lMsgId);
                                }
                            }
                            mgem.GetListItemClose(lMsgId);
                        }
                        mgem.GetListItemClose(lMsgId);
                    }
                    mgem.GetListItemClose(lMsgId);
                }
                mgem.GetListItemClose(lMsgId);
                //------------------------------------------------------ object end --------------
                //------------------------------------------------------ object ack error list ---
                mgem.GetListItemOpen(lMsgId);
                {
                    mgem.GetU1Item(lMsgId, ref nOBJACK);
                    nCntOfError = mgem.GetListItemOpen(lMsgId);
                    {
                        for (k = 0; k < nCntOfError; k++)
                        {
                            mgem.GetListItemOpen(lMsgId);
                            {
                                mgem.GetU1Item(lMsgId, ref nError);
                                mgem.GetAsciiItem(lMsgId, ref strError);
                                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("S14F2 ERROR:{0}", strError));
                            }
                            mgem.GetListItemClose(lMsgId);
                        }
                    }
                    mgem.GetListItemClose(lMsgId);
                }
                mgem.GetListItemClose(lMsgId);
                //------------------ nOBJACK == 0이면 OK ----------------------------
            }
            mgem.GetListItemClose(lMsgId);
            mgem.CloseMsg(lMsgId);
            //=========================================================================
            if (nOBJACK == 0)
            {
                //-- HOST COMMAND , PCBID , COUUNT , LOTID- 3인 경우
                //-- HOST COMMAND , PCBID - 1인 경우

                //if Lot No인 경우 
                //m_nStripReadingSequence = STRIPSEQ.S14F1_LOT 인 경우 처리
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name = strLOTID;
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].Dcc = strDCC;
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].Operation_Code = strOPCODE;
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"Data.Gem_Strip_Data[4] StripId:{strOBJID}, sLot_Name : {strLOTID}, Dcc : {strDCC}, OPCode : {strOPCODE}");
                //if Strip List 인 경우
                //m_nStripReadingSequence = STRIPSEQ.S14F1_STRIPLIST

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("=====OBJACK:{0}=======", nOBJACK));


                AddEvtQueue(eEventId.EqLog, $"OnGetAttrData(STL Info Ack) - CarrierId:{strOBJID} LotName:{strLOTID}/ Dcc:{strDCC}/ OPCode:{strOPCODE} ");
                AddEvtQueue(eEventId.EqLog, string.Format("CarrierVerifyReq : {0}", strOBJID));

                OnCarrierVerifyRequest(strOBJID);

            }
            else
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "MES정보에 해당 PCB 가 등록되지 않았음");
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("=====OBJACK:{0}=======", nOBJACK));
            }

        }
        #endregion

        #endregion function Event - OnMsgReceived

        public void changeSecsgemUseMode(bool bSecsUse)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"changeSecsgemUseMode() {bSecsUse}");

            if (bSecsUse) // Secsgem 사용
            {
                if (gemEqStatus.iControlState != Convert.ToInt32(GemEnum.eControlStatus.Remote))
                {
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"changeSecsgemUseMode()  BEFORE: {(GemEnum.eControlStatus)gemEqStatus.iControlState} -> AFTER: {GemEnum.eControlStatus.Remote}");
                    LastLoad();

                    Set_ProcStateChange(Data.State);
                    mgem.GoOnlineRemote();
                }
            }
            else // Secsgem 미사용
            {
                if (gemEqStatus.iControlState != Convert.ToInt32(GemEnum.eControlStatus.Offline))
                {
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"changeSecsgemUseMode()  BEFORE: {(GemEnum.eControlStatus)gemEqStatus.iControlState} -> AFTER: {GemEnum.eControlStatus.Offline}");
                    OnOffline(true);
                }
            }
        }

        #region CEID Event - function

        #region EqStatus Event

        /// <summary>
        /// CEID 999002    Prcess State Change
        /// </summary>
        /// <param name="iStat"></param>
        public void Set_ProcStateChange(EState iStat)
        {
            string PATH_DEVICE = Paths.RECIPE;

            int tempStatus = 0;
            //if (CLicense.isSGEM != true) return;
            if (gemEqStatus.iProcessState == (int)iStat) { return; }

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_ProcStateChange({0})", iStat));

            gemEqStatus.iProcessState = (int)iStat;

            if (iStat == EState.AUTO || iStat == EState.MANUAL)
            {
                //2022.07.01 SVID PPID와 실제 Recipe가 다름. 설비가 시작할때마다 변경.
                string sPPID = PATH_DEVICE /*+ $"{Data.DevGr}\\{Data.Dev.sName}.rcp"*/;
                sPPID = SetRecipeName(sPPID);

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_PPID), eSVID.Current_PPID.ToString(), sPPID);

                tempStatus = (int)GemEnum.eProcStatus.Run;
            }
            else if (iStat == EState.ERROR)
            {
                tempStatus = (int)GemEnum.eProcStatus.Down;
            }
            else
            {
                tempStatus = (int)GemEnum.eProcStatus.Idle;
            }

            if (tempStatus != gemEqStatus.iReportProcState)
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"Equipment_State_Change()  Current Status:{gemEqStatus.iReportProcState}/ After Change :{tempStatus}");
                gemEqStatus.iPreProcessState = gemEqStatus.iReportProcState;
                gemEqStatus.iReportProcState = tempStatus;
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Previous_Process_Status), eSVID.Previous_Process_Status.ToString(), gemEqStatus.iPreProcessState.ToString());
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Process_Status),  eSVID.Current_Process_Status.ToString(),  gemEqStatus.iReportProcState.ToString());
                SendEventReport(GemEnum.eCEID.Process_State_Change);
            }


        }

        /// <summary>
        /// CEID 999011    Machine Start
        /// HOST에게 설비가 START 되었음을 전송한다.
        /// </summary>
        public void Set_MachineStart(int nStats, bool bForce = false)
        {
            //if (CLicense.isSGEM != true) return; //191031 ksg :

            // 2020-10-19, jhLee, SPIL社 전용, HOST에게 RCMD를 요청하기 위해 설비 시작전에 999011 (START)를 미리 전송한다.
            if (!bForce)        // RCMD START 지원하지 않는다면 이전 루틴 수행
            {
                if (gemEqStatus.iProcessState == nStats) { return; }
                gemEqStatus.iProcessState = nStats;
            }

            // 2021.03.09 SungTae Start : Local Mode 관련 조건 추가 및 수정
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_MachineStart({0}), LotOpenCount:{1}, On-line Mode:{2}", nStats, m_nLotOpenCount));

            if (m_nLotOpenCount > 0 && Data.SecsGem_Data.nRemote_Flag == Convert.ToInt32(GemEnum.eControlStatus.Remote))
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_MachineStart({0}), LotOpenCount:{1}, On-line Mode:{2}", nStats, m_nLotOpenCount, GemEnum.eControlStatus.Remote.ToString()));
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),     eSVID.Lot_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID), eSVID.Carrier_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID);
            }
            else
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_MachineStart({0}), LotOpenCount:{1}, On-line Mode:{2}", nStats, m_nLotOpenCount, GemEnum.eControlStatus.Local.ToString()));
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),     eSVID.Lot_ID.ToString(),     Data.LotInfo.sLotName);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID), eSVID.Carrier_ID.ToString(), string.Empty);
            }
            // 2021.03.09 SungTae End
            SendEventReport(GemEnum.eCEID.Machine_Start);   // 999011
        }

        /// <summary>
        /// CEID 999012    Machine Restart
        /// 2020-11-09, jhLee, HOST에게 설비가 LOT 진행중에 RESTART가 되었음을 전송한다. for SPIL
        /// </summary>
        public void Set_MachineReStart(int nStats, bool bForce = false)
        {
            //if (CLicense.isSGEM != true) return; //191031 ksg :

            // SPIL社 전용, HOST에게 RCMD를 요청하기 위해 설비 시작전에 999012 (RESTART)를 미리 전송한다.
            if (!bForce)        // RCMD START 지원하지 않는다면 이전 루틴 수행
            {
                if (gemEqStatus.iProcessState == nStats) { return; }
                gemEqStatus.iProcessState = nStats;
            }

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_MachineReStart({0}), LotOpenCount:{1}", nStats, m_nLotOpenCount));
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),     eSVID.Lot_ID.ToString(),        Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID), eSVID.Carrier_ID.ToString(),    Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID);
            SendEventReport(GemEnum.eCEID.Machine_ReStart);      // 999012
        }

        /// <summary>
        /// S5F1 Alarm Occur
        /// </summary>
        /// <param name="iALID"></param>
        /// 
        public void Set_AlarmOccur(int iALID)
        {
            //if (CLicense.isSGEM != true) return; //191031 ksg :

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_AlarmOccur({0})", iALID));

            if (nError_set_Flag == 1) return;
            nError_set_Flag = 1;

            m_iAO = iALID;
            // SendData 사용시 수정할 자리
            SendAlarmSet(m_iAO.ToString());
        }

        /// <summary>
        /// S5F1 Alarm Reset
        /// </summary>
        /// <param name="iALID"></param>
        public void Set_AlarmReset(int iALID)
        {
            //if (CLicense.isSGEM != true) return; //191031 ksg :

            if (nError_set_Flag == 0) return;
            nError_set_Flag = 0;
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_AlarmReset({0})", iALID));

            m_iAR = iALID;
            // SendData 사용시 수정할 자리
            SendAlarmReset(m_iAO.ToString());
            if (m_iAO == m_iAR)
            {
                m_iAO = 0;
                m_iAR = 0;
            }
        }
        #endregion EqStatus Event

        #region Recipe Event CEID
        /// SVID - 999021(Current Recipe Folder List),999022(신규 Recipe)
        /// CEID : S6F11 - 999021(Create),999022(Load),999023(Change), 999024(Delete)
        public void Equipment_Constants_Change(Dictionary<int, string> ECVs)
        {
            //if (CLicense.isSGEM != true) return; //191125 ksg :

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Equipment_Constants_Change()");
            SaveEqConstants(ECVs);
        }
        public void SaveEqConstants(Dictionary<int, string> ECVs)
        {
            IniFile ini = new IniFile();
            ini.Load(FilePath.ConfigurationPath);

            foreach (KeyValuePair<int, string> items in ECVs)
            {
                int iECID = items.Key;
                string sVal = items.Value;
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("ECID = {0}, Value = {1}", iECID, sVal));
                mgem.SetECValue(iECID, sVal);

                switch (iECID)
                {
                    case (int)GemEnum.eECID.Device_ID:
                        {
                            ECV.m_nDeviceID = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_DeviceID] = ECV.m_nDeviceID;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.Device_ID), ECV.m_nDeviceID.ToString());
                            break;
                        }
                    case (int)GemEnum.eECID.TCP_Port:
                        {
                            ECV.m_nPort = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_Port] = ECV.m_nPort;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.TCP_Port), ECV.m_nPort.ToString());
                            break;
                        }
                    case (int)GemEnum.eECID.T3_Timeout:
                        {
                            ECV.m_nT3 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T3] = ECV.m_nT3;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T3_Timeout), ECV.m_nT3.ToString());
                            break;
                        }
                    case (int)GemEnum.eECID.T5_Timeout:
                        {
                            ECV.m_nT5 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T5] = ECV.m_nT5;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T5_Timeout), ECV.m_nT5.ToString());
                            break;
                        }
                    case (int)GemEnum.eECID.T6_Timeout:
                        {
                            ECV.m_nT6 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T6] = ECV.m_nT6;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T6_Timeout), ECV.m_nT6.ToString());
                            break;
                        }
                    case (int)GemEnum.eECID.T7_Timeout:
                        {
                            ECV.m_nT7 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T7] = ECV.m_nT7;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T7_Timeout), ECV.m_nT7.ToString());
                            break;
                        }
                    case (int)GemEnum.eECID.T8_Timeout:
                        {
                            ECV.m_nT8 = TransShort(sVal);
                            ini[Constants.sHSMS_HSMS][Constants.sHSMS_T8] = ECV.m_nT8;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.T8_Timeout), ECV.m_nT8.ToString());
                            break;
                        }
                    case (int)GemEnum.eECID.Link_Test_Interval:
                        {
                            ECV.m_nLinkTestInterval = TransShort(sVal);
                            ini[Constants.sHSMS_GEM][Constants.sHSMS_LinkTest] = ECV.m_nLinkTestInterval;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.Link_Test_Interval), ECV.m_nLinkTestInterval.ToString());
                            break;
                        }
                    case (int)GemEnum.eECID.Communication_Establish_Timeout:
                        {
                            ECV.m_nCommReqeustTimeout = TransShort(sVal);
                            ini[Constants.sHSMS_GEM][Constants.sHSMS_RequestTimeout] = ECV.m_nCommReqeustTimeout;
                            mgem.SetECValue(Convert.ToInt32(GemEnum.eECID.Communication_Establish_Timeout), ECV.m_nCommReqeustTimeout.ToString());
                            break;
                        }
                }
            }
        }

        /// 
        /// <summary>
        /// CEID 999021    Recipe Created
        /// </summary>
        /// <param name="sPPID"></param>
        public void Set_PPIDCreated(string sPPID)
        {
            //if (CLicense.isSGEM != true) return; //191125 ksg :

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_PPIDCreated({0})", sPPID));
            Get_DeviceFileList();

            sPPID = SetRecipeName(sPPID);

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PPID), eSVID.PPID.ToString(), sPPID);
            SendEventReport(GemEnum.eCEID.Recipe_Created);
        }

        /// <summary>
        /// CEID 999022    Recipe Loaded
        /// </summary>
        /// <param name="sPPID"></param>
        public void Set_PPIDLoaded(string sPPID)
        {
            //if (CLicense.isSGEM != true) return; //191031 ksg :
            // if (gemData.m_sPPID == sPPID) { return; }// 기존 Recipe 와 동일 하면 Return

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"Set_PPIDLoaded(PPID : {sPPID})");

            gemData.m_sPPID = sPPID;

            sPPID = SetRecipeName(sPPID);

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_PPID), eSVID.Current_PPID.ToString(), sPPID);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PPID),         eSVID.PPID.ToString(),         sPPID);
            SendEventReport(GemEnum.eCEID.Recipe_Loaded);

            SetWheelRecipeName();
        }

        public void Set_PPIDSelectedFail(string sPPID)
        {
            //if (CLicense.isSGEM != true) return; //191031 ksg :

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_PPIDSelectedFail (PPID : {0})", sPPID));
        }

        /// <summary>
        /// CEID 999023    Recipe Parameter Changed
        /// </summary>
        /// <param name="sPPID"></param>
        public void Set_PPIDParameterChanged(string sPPID)
        {
            //if (CLicense.isSGEM != true) return;//191031 ksg :

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_PPIDParameterChanged(PPID: {0})", sPPID));

            sPPID = SetRecipeName(sPPID);

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PPID), eSVID.PPID.ToString(), sPPID);
            SendEventReport(GemEnum.eCEID.Recipe_Parameter_Changed);
        }

        /// <summary>
        /// CEID 999024    Recipe Deleted
        /// </summary>
        /// <param name="sPPID"></param>
        public void Set_PPIDDeleted(string sPPID)
        {
            //if(Data.SecsUse == eSecsGem.NotUse) return; //191031 ksg :
            //if (CLicense.isSGEM != true) return; //191031 ksg :

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Set_PPIDDeleted(PPID: {0})", sPPID));
            Get_DeviceFileList();

            sPPID = SetRecipeName(sPPID);

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PPID), eSVID.PPID.ToString(), sPPID);
            SendEventReport(GemEnum.eCEID.Recipe_Deleted);
        }
        /// <summary>
        /// 파일경로 재설정 & 확장자명 제거
        /// </summary>
        public string SetRecipeName(string sPath)
        {
            string sPPID = string.Empty;

            string t = @"\";
            string filename = sPath.Replace(".rcp", "");
            string[] path = filename.Split(new string[] { t }, StringSplitOptions.None);

            if (gemConfig.UseRecipeFolder)
            {
                sPPID = path[path.Length - 1];
            }
            else
            {
                sPPID = Path.Combine(path[path.Length - 2], path[path.Length - 1]);
            }

            return sPPID;
        }
        public void SetWheelRecipeName()
        {
            //if (CLicense.isSGEM != true) return;

            Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Wheel_Name[0] = ""/*WhlManager.Info[0].Rfid*/;
            Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Wheel_Name[1] = ""/*WhlManager.Info[1].Rfid*/;
            Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Dress_Name[0] = ""/*WhlManager.Info[0].DrsMesh*/;
            Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Dress_Name[1] = ""/*WhlManager.Info[1].DrsMesh*/;
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg1_ID), eSVID.Wheel_Sg1_ID.ToString(), ""/*WhlManager.Info[0].Rfid*/);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg2_ID), eSVID.Wheel_Sg2_ID.ToString(), ""/*WhlManager.Info[1].Rfid*/);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL1_ID),     eSVID.MATL1_ID.ToString(),     ""/*WhlManager.Info[0].DrsMesh*/);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL2_ID),     eSVID.MATL2_ID.ToString(),     ""/*WhlManager.Info[1].DrsMesh*/);
        }
        #endregion


        #region Carrier Verify Event 1

        /// <summary>
        /// CEID 999200    Carrier Verify Request S14사용시 보고됨
        /// </summary>
        /// <param name="sCarrierId"></param>
        public void OnCarrierVerifyRequest(string sCarrierId, int nUnit = 0)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnCarrierVerifyRequest(CarrierId :{0})", sCarrierId));

            string sSideIdx = "0";     // "0" = Top, "1" = Btm, "2" = TopD, "3" = BtmS
            string sDF_P_Min = "";
            string sDF_P_Max = "";
            string sDF_P_Avg = "";

            //if (Data.Dev.bDual == eDual.Single) { SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Grind_Mode), eSVID.Grind_Mode.ToString(), "1"); } // 0, 1이 반대로 되어 있군 !!!
            //else { SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Grind_Mode), eSVID.Grind_Mode.ToString(), "0"); }

            //if (Data.Dev.eTopMoldSide == eTopSide.Top) // Top Side 일때 DF 측정값 입력
            {// Strip_Data[4] = Strip ID 읽음
                sDF_P_Min = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].fMeasure_Min_Data[0].ToString();
                sDF_P_Max = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].fMeasure_Max_Data[0].ToString();
                sDF_P_Avg = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].fMeasure_Avr_Data[0].ToString();
            }

            //if (Data.Dev.eTopMoldSide == eTopSide.Top) { sSideIdx = "0"; }
            //else if (Data.Dev.eTopMoldSide == eTopSide.Btm) { sSideIdx = "1"; }
            //else if (Data.Dev.eTopMoldSide == eTopSide.TopD) { sSideIdx = "2"; }
            //else if (Data.Dev.eTopMoldSide == eTopSide.BtmS) { sSideIdx = "3"; }
            // else if (Data.Dev.eTopMoldSide == eTopSide.TopD) { sSideIdx = "2"; }

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.DF_Data_PCB_Max),     eSVID.DF_Data_PCB_Max.ToString(),     sDF_P_Max);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.DF_Data_PCB_Avg),     eSVID.DF_Data_PCB_Avg.ToString(),     sDF_P_Avg);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PCB_TopBtm_Use_Mode), eSVID.PCB_TopBtm_Use_Mode.ToString(), sSideIdx);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PCB_ORIENT_VALUE),    eSVID.PCB_ORIENT_VALUE.ToString(),    sSideIdx);
            // 2021.06.03 lhs End

            AddEvtQueue(eEventId.EqLog, string.Format("PCB Max:{0}, AVG:{1}, CarrierId:{2}", sDF_P_Max, sDF_P_Avg, sCarrierId));
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("PCB Max:{0}, AVG:{1}, CarrierId:{2}", sDF_P_Max, sDF_P_Avg, sCarrierId));
            Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].sInRail_Strip_ID = sCarrierId;
            Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.VerifyStart; // 1 시퀸스 초기화        
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Data.SecsGem_Data.nStrip_Check = 1;// 시퀸스 초기화"));

            if (!_checkGemUseMode())
            {
                Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkStripVerify; // 3 -  시퀸스 계속 진행
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Data.SecsGem_Data.nStrip_Check = 3;// 시퀸스 계속 진행"));
                return;
            }

            string sLotId = string.Empty;
            gemData.m_sCCarID = sCarrierId;

            gemData.m_pReadCarrierList.AddCarrier("", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].sInRail_Strip_ID);

            if (!gemData.m_pHostLot.IsExsitCarrier(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].sInRail_Strip_ID))
            {
                gemData.m_pHostLot.AddCarrier("", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].sInRail_Strip_ID);
            }

            gemData.m_pHostLot.SetStripStatus(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].sInRail_Strip_ID, Convert.ToInt32(GemEnum.eCarrierStatus.Read));
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID),              eSVID.Carrier_ID.ToString(),              Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].sInRail_Strip_ID);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_Current_Read_ID), eSVID.Carrier_Current_Read_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, nUnit].sInRail_Strip_ID);
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));
            SendEventReport(GemEnum.eCEID.Carrier_Verify_Request);

            AddEvtQueue(eEventId.LotManager, gemData.m_pHostLot);

            if (Data.SecsGem_Data.nRemote_Flag == Convert.ToInt32(GemEnum.eControlStatus.Local))
            {// Local Mode 진행에 따른 처리 20200718
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Data.SecsGem_Data.nRemote_Flag = GemEnum.eCont.Local"));
                Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.OkStripVerify; // 3 -  시퀸스 계속 진행

                Local_OnS2F41_Set(RCMD.sRCMD_CARRIER_VERIFICATION, Data.LotInfo.iTotalStrip.ToString(), "");
            }

        }

        public void OnGetAttrRequest(string strCarrierId)
        {
            Data.SecsGem_Data.nStrip_Check = (int)GemEnum.eStripVerifyCheck.VerifyStart; // 1 시퀸스 초기화        
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Data.SecsGem_Data.nStrip_Check = 1;// 시퀸스 초기화"));
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnGetAttrRequest : {0}) ", strCarrierId));
            OnS14F1_GetAttrRequest(strCarrierId);
            AddEvtQueue(eEventId.EqLog, string.Format("OnGetAttrRequest(STL Info Req) : {0}", strCarrierId));
        }
        #endregion

        #region Carrier Started Event
        /// <summary>
        /// CEID 999202    Carrier Started
        /// </summary>
        /// <param name="sCarrierId"></param>
        public void OnCarrierStarted(string sCarrierId)
        {
            if (!_checkGemUseMode()) return; //191031 ksg :

            string sLotId = Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name;

            sMsgdata = string.Format("OnCarrierStarted({0} Data.Gem_Strip_Data[4,0].sInRail_Verified_Strip_ID {1}", sCarrierId, Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID);
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);


            gemData.m_pHostLot.SetStripStatus(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID, Convert.ToInt32(GemEnum.eCarrierStatus.Start));
            gemData.m_pStartCarrierList.AddCarrier(sLotId, Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID);
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started));

            mgem.WriteUserLog(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID);

            string strTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name = sLotId; // Data.LotInfo.sLotName;// 강제로 설정 20200513

            gemData.m_pHostLot.SetStartTime(Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID);

            if (gemData.m_pLotInfoList.IsExsitLot(sLotId) == false) // lot started send report
            {
                gemData.m_pLotInfoList.AddLotInfo(sLotId, strTime);

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_Started_Time), eSVID.Lot_Started_Time.ToString(), DateTime.Now.ToString("yyyyMMddHHmmss"));
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_Ended_Time),   eSVID.Lot_Ended_Time.ToString(),   "");
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Lot_ID),   eSVID.Current_Lot_ID.ToString(),   sLotId);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),           eSVID.Lot_ID.ToString(),           sLotId);

                m_nLotOpenCount++;      // Lot Open이 진행되어 처리중인가 ? START/RESTART 구분용, 진행중인 LOT 수량 0이면 아직 없음
                if (m_nLotOpenCount <= 0)
                {
                    m_nLotOpenCount = 1;        // LOT Open이 보고되었다면 최소한 1개 이상이 현재 진행중이다.
                }
                Make_SVID(Convert.ToInt32(GemEnum.eSVID.Current_Lot_List));
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnCarrierStarted() LOT Start:{0}, nLotOpenCount:{1}", Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name, m_nLotOpenCount));

                SendEventReport(GemEnum.eCEID.Lot_Started);
            }

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),     eSVID.Lot_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLot_Name);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID), eSVID.Carrier_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID);

            AddEvtQueue(eEventId.LotManager, gemData.m_pHostLot);

            SendEventReport(GemEnum.eCEID.Carrier_Started);

        }
        #endregion

        public bool LotOpenCheck(string sLotId)
        {
            string strTime = DateTime.Now.ToString("yyyyMMddHHmmss");

            if (gemData.m_pLotInfoList.IsExsitLot(sLotId) == false) // lot started send report
            {
                gemData.m_pLotInfoList.AddLotInfo(sLotId, strTime);

                SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Lot_Started_Time), eBSVID.Lot_Started_Time.ToString(), DateTime.Now.ToString("yyyyMMddHHmmss"));
                SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Lot_Ended_Time),   eBSVID.Lot_Ended_Time.ToString(),   "");
                SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Current_Lot_ID),   eBSVID.Current_Lot_ID.ToString(),   sLotId);
                SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Lot_ID),           eBSVID.Lot_ID.ToString(),           sLotId);

                m_nLotOpenCount++;      // Lot Open이 진행되어 처리중인가 ? START/RESTART 구분용, 진행중인 LOT 수량 0이면 아직 없음
                if (m_nLotOpenCount <= 0)
                {
                    m_nLotOpenCount = 1;        // LOT Open이 보고되었다면 최소한 1개 이상이 현재 진행중이다.
                }
                Make_SVID(Convert.ToInt32(GemEnum.eBSVID.Current_Lot_List));

                return true;
            }

            return false;
        }

        #region Strip Data Shift 함수 
        /// <summary>
        ///  Strip Data Shift 함수 
        // 5 : Picker Data
        // 6 : Left Table Data
        // 7 : Left Table Before Data
        // 10: Left Table After Data
        // 11: Right Table Before Data
        // 14: Right Table After Data
        // 20: Dry Data
        public void Strip_Data_Shift(int nSrc_num, int nDest_Num, int unitNum = -1)
        {
            int UNIT_MAX = 3;
            // 음수로 지정한 경우 모든 데이터를 이동시킨다.
            if (unitNum < 0)
            {
                // Unit 배열의 크기만큼 반복한다.
                for (int i = 0; i < UNIT_MAX; i++)
                {
                    if      (nSrc_num == (int)EDataShift.INR_BCR_READ/*4*/) { Data.Gem_Strip_Data[nSrc_num, i].nTable_Work_Location = 0; } // Picker 가 Rail 에서 Strip Pick'up 시 초기화
                    else if (nSrc_num == (int)EDataShift.GRL_AF_MEAS/*10*/) { Data.Gem_Strip_Data[nSrc_num, i].nTable_Work_Location = 1; } // Left Table Vacuum On 후 "1" Set                                
                    else if (nSrc_num == (int)EDataShift.GRR_AF_MEAS/*16*/)   // Right Table Vacuum On 후 "+2" 
                    {
                        //if (Data.Dev.bDual == eDual.Dual)
                        {//step mode
                            Data.Gem_Strip_Data[nSrc_num, i].nTable_Work_Location += 2;

                            if (Data.Gem_Strip_Data[nSrc_num, i].nTable_Work_Location > 2)
                            {
                                Data.Gem_Strip_Data[nSrc_num, i].nTable_Work_Location = 3;
                            }
                        }// normal                 
                        //else
                        {
                            Data.Gem_Strip_Data[nSrc_num, i].nTable_Work_Location = 2;
                        }
                    }

                    Data.Gem_Strip_Data[nDest_Num, i] = Data.Gem_Strip_Data[nSrc_num, i].clone();

                    //sMsgdata = string.Format("Strip_Data_Shift nSrc_num -> {0},nDest_Num -> {1} Data.JSCK_Gem_Data[{2}].nTable_Work_Location : {3},Src-{4}, Dest-{5}, MgzID:{6}",
                    sMsgdata = $"[Data Shift] Src({nSrc_num}/{(EDataShift)nSrc_num}) -> Dest({nDest_Num}/{(EDataShift)nDest_Num}), UnitNo:{unitNum} Table_Work_Location : {Data.Gem_Strip_Data[nDest_Num, i].nTable_Work_Location}, " +
                        $"Src : {Data.Gem_Strip_Data[nSrc_num, i].sInRail_Verified_Strip_ID}/{Data.Gem_Strip_Data[nSrc_num, i].sInRail_Strip_ID}, " +
                        $"Dest : {Data.Gem_Strip_Data[nDest_Num, i].sInRail_Verified_Strip_ID}/{Data.Gem_Strip_Data[nDest_Num, i].sInRail_Strip_ID}";
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);
                }
            }
            else
            {
                // 0~ 2 지정한 경우, 지정한 Unit 만 이동시킨다.
                //
                /// 2020.04.24 Work Table Count 설정
                /// Left Table 에서 작업 (1),Right Table 에서 작업 (2), L/ R 작업  (3)
                if      (nSrc_num == (int)EDataShift.INR_BCR_READ/*4*/) { Data.Gem_Strip_Data[nSrc_num, 0].nTable_Work_Location = 0; } // Picker 가 Rail 에서 Strip Pick'up 시 초기화
                else if (nSrc_num == (int)EDataShift.GRL_AF_MEAS/*10*/) { Data.Gem_Strip_Data[nSrc_num, 0].nTable_Work_Location = 1; } // Left Table Vacuum On 후 "1" Set                                
                else if (nSrc_num == (int)EDataShift.GRR_AF_MEAS/*16*/)   // Right Table Vacuum On 후 "+2" 
                {
                    //if (Data.Dev.bDual == eDual.Dual)
                    {//step mode
                        Data.Gem_Strip_Data[nSrc_num, unitNum].nTable_Work_Location += 2;

                        if (Data.Gem_Strip_Data[nSrc_num, unitNum].nTable_Work_Location > 2)
                        {
                            Data.Gem_Strip_Data[nSrc_num, unitNum].nTable_Work_Location = 3;
                        }
                    }// normal                 
                    //else
                    {
                        Data.Gem_Strip_Data[nSrc_num, unitNum].nTable_Work_Location = 2;
                    }
                }

                Data.Gem_Strip_Data[nDest_Num, unitNum] = Data.Gem_Strip_Data[nSrc_num, unitNum].clone();

                //sMsgdata = string.Format("Strip_Data_Shift nSrc_num -> {0},nDest_Num -> {1} Data.JSCK_Gem_Data[{2}].nTable_Work_Location : {3},Src-{4}, Dest-{5}, MgzID:{6}",
                sMsgdata = $"[Data Shift] Src({nSrc_num}/{(EDataShift)nSrc_num}) -> Dest({nDest_Num}/{(EDataShift)nDest_Num}), UnitNo:{unitNum} Table_Work_Location : {Data.Gem_Strip_Data[nDest_Num, unitNum].nTable_Work_Location}, " +
                         $"Src : {Data.Gem_Strip_Data[nSrc_num, unitNum].sInRail_Verified_Strip_ID}/{Data.Gem_Strip_Data[nSrc_num, unitNum].sInRail_Strip_ID}, " +
                         $"Dest : {Data.Gem_Strip_Data[nDest_Num, unitNum].sInRail_Verified_Strip_ID}/{Data.Gem_Strip_Data[nDest_Num, unitNum].sInRail_Strip_ID}";
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);
            }
        }
        #endregion

        #region CarrierGrindFinished Event
        /// <summary>
        /// CEID 999307    OnCarrier_Grind_Finish
        /// nTableLoc = 1(Left), 2(Right)
        /// 2020년 10월 31일
        public void OnCarrierGrindFinished(int nTableLoc, int unitNo = 0)
        {
            if (!_checkGemUseMode()) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnCarrierGrindFinished() TableLoc:{0}", nTableLoc));

            string sET = string.Empty;

            /* Left Table 일경우 Event 번호 10, Right Table 일경우 Event 번호 16 */
            int nEvent_nm = (int)EDataShift.GRL_AF_MEAS; /*10*/
            if (nTableLoc == 1) nEvent_nm = (int)EDataShift.GRL_AF_MEAS; /*10*/ // Left 에서 Grind 완료 시
            else nEvent_nm = (int)EDataShift.GRR_AF_MEAS; /*16*/ // Normal , Dual 일 경우 nTableLoc =  2 또는 3

            string sDF_P_Min = "";
            string sDF_P_Max = "";
            string sDF_P_Avg = "";
            // 2021-06-03 lhs Start : GemEnum.eSVID.PCB_TOPBTM_USE_MODE에 Top, Btm, TopD가 아닌 Max, Avg 값으로 잘못 넣고 있어서 수정함.
            //string sDF_P_Using_Mode = ""; 
            string sSideIdx = "0";     // "0" = Top, "1" = Btm, "2" = TopD
                                       // 2021-06-03 lhs End

            Data.Gem_Strip_Data[(int)EDataShift.GRL_BF_MEAS, 0].sSaBUN = "";

            // 2021-06-03 lhs Start
            //if (Data.Dev.eTopMoldSide == eTopSide.Top) { sSideIdx = "0"; }
            //else if (Data.Dev.eTopMoldSide == eTopSide.Btm) { sSideIdx = "1"; }
            //else if (Data.Dev.eTopMoldSide == eTopSide.TopD) { sSideIdx = "2"; }
            //else if (Data.Dev.eTopMoldSide == eTopSide.BtmS) { sSideIdx = "3"; }
            // else if (Data.Dev.eTopMoldSide == eTopSide.TopD) { sSideIdx = "2"; }
            // 2021-06-03 lhs End

            string strLotId = Data.Gem_Strip_Data[nEvent_nm, unitNo].sLot_Name;
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID), eSVID.Lot_ID.ToString(), strLotId);

            #region Table Grind Finish Data Set
            sDF_P_Min = (_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_New_Min_Data[(int)EPoint.DF])).ToString();
            sDF_P_Max = (_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_New_Max_Data[(int)EPoint.DF])).ToString();
            sDF_P_Avg = (_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_New_Avr_Data[(int)EPoint.DF])).ToString();

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.DF_Data_PCB_Max),     eSVID.DF_Data_PCB_Max.ToString(),     sDF_P_Max);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.DF_Data_PCB_Avg),     eSVID.DF_Data_PCB_Avg.ToString(),     sDF_P_Avg);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PCB_TopBtm_Use_Mode), eSVID.PCB_TopBtm_Use_Mode.ToString(), sSideIdx);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PCB_ORIENT_VALUE),    eSVID.PCB_ORIENT_VALUE.ToString(),    sSideIdx);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Sg1_Grinding_Mode),   eSVID.Sg1_Grinding_Mode.ToString(),   ""/*Data.Dev.aData[0].eGrdMod.ToString()*/);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Sg2_Grinding_Mode),   eSVID.Sg2_Grinding_Mode.ToString(),   ""/*Data.Dev.aData[1].eGrdMod.ToString()*/);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Grinding_Reference),  eSVID.Grinding_Reference.ToString(),  ""/*Data.Dev.eRcpMode.ToString()*/);

            mgem.WriteUserLog(string.Format("Data.Gem_Strip_Data[{0}].sInRail_Verified_Strip_ID={1}", nEvent_nm, Data.Gem_Strip_Data[nEvent_nm, unitNo].sInRail_Strip_ID));
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID),          eSVID.Carrier_ID.ToString(),          Data.Gem_Strip_Data[nEvent_nm, unitNo].sInRail_Strip_ID);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Table_Location),      eSVID.Table_Location.ToString(),      nTableLoc.ToString());

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg1_ID),        eSVID.Wheel_Sg1_ID.ToString(),        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[0]);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg2_ID),        eSVID.Wheel_Sg2_ID.ToString(),        Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Name[1]);
            #endregion Table Grind Finish Data Set

            GrindingDataSet(nTableLoc, nEvent_nm);

            SendEventReport(GemEnum.eCEID.Carrier_Grind_Finished);
        }

        private void GrindingDataSet(int nTableLoc, int nEvent_nm, int unitNo = 0)
        {
            float ftemp = 0;
            int i = 0;
            int nCk_Point = 0;

            List<string> pBWorkList = new List<string>();
            List<string> pAWorkList = new List<string>();

            List<string> pBRawList = new List<string>();
            List<string> pARawList = new List<string>();

            if (nTableLoc == 1)
            {
                #region Left Table Measure Left Min,Max Avr Data
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Stage1 OnCarrierGrindFinished 0 ------- {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Min_Data[(int)EPoint.L_Before],
                                                                 Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Max_Data[(int)EPoint.L_Before],
                                                                 Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Avr_Data[(int)EPoint.L_Before]));
                AddEvtQueue(eEventId.EqLog, string.Format("Stage1 OnCarrierGrindFinished 0 ------- {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Min_Data[(int)EPoint.L_Before],
                                                                 Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Max_Data[(int)EPoint.L_Before],
                                                                 Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Avr_Data[(int)EPoint.L_Before]));

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Stage1 OnCarrierGrindFinished 1 ------- {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Min_Data[(int)EPoint.L_After],
                                                                 Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Max_Data[(int)EPoint.L_After],
                                                                 Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Avr_Data[(int)EPoint.L_After]));
                AddEvtQueue(eEventId.EqLog, string.Format("Stage1 OnCarrierGrindFinished 1 ------- {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Min_Data[(int)EPoint.L_After],
                                                                 Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Max_Data[(int)EPoint.L_After],
                                                                 Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Avr_Data[(int)EPoint.L_After]));

                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Min_Data[(int)EPoint.L_Before]).ToString());
                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Max_Data[(int)EPoint.L_Before]).ToString());
                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Avr_Data[(int)EPoint.L_Before]).ToString());

                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Min_Data[(int)EPoint.L_After]).ToString());
                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Max_Data[(int)EPoint.L_After]).ToString());
                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Avr_Data[(int)EPoint.L_After]).ToString());

                CarrierWorkPoint(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Work_Point), pBWorkList, pAWorkList);

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Left_Carrier_Work_Point_TTV), eSVID.Left_Carrier_Work_Point_TTV.ToString(), _checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Ttv_Data[(int)EPoint.L_After]).ToString());
                #endregion Left Table Measure Left Min,Max Avr Data

                #region Measure Left Raw Data
                nCk_Point = Data.Gem_Strip_Data[nEvent_nm, 0].nMeasure_Count[(int)EPoint.L_Before];    //Left Befor Measure 측정 갯수 확인 필요            
                if (nCk_Point == 0) // nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                {
                    ftemp = 0;
                    pBRawList.Add(ftemp.ToString());
                }
                else
                {
                    for (i = 0; i < nCk_Point; i++) // Measure 측정 갯수 확인 필요
                    {
                        sMsgdata = string.Format("left befor ={0},{1}", i, float.Parse((_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Data[(int)EPoint.L_Before, i])).ToString()));
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                        pBRawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Data[(int)EPoint.L_Before, i]).ToString());
                    }
                }

                nCk_Point = Data.Gem_Strip_Data[nEvent_nm, 0].nMeasure_Count[(int)EPoint.L_After]; // Left After Measure 측정 갯수 확인 필요            
                if (nCk_Point == 0) // nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                {
                    ftemp = 0;
                    pARawList.Add(ftemp.ToString());
                }
                else
                {
                    for (i = 0; i < nCk_Point; i++)
                    {
                        sMsgdata = string.Format("left after ={0},{1}", i, float.Parse((_checkUnitConvert((Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.L_After, i]))).ToString()));
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                        pARawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, unitNo].fMeasure_Data[(int)EPoint.L_After, i]).ToString());
                    }
                }

                CarrierRawPoint(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Raw_Point), pBRawList, pARawList);
                #endregion Measure Left Raw Data
            }
            else
            {
                #region Right Table Measure Right Min,Max, Avr Data
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Right OnCarrierGrindFinished 0 ++++++++++ {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.R_Before],
                                                             Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_Data[(int)EPoint.R_Before],
                                                             Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_Data[(int)EPoint.R_Before]));
                AddEvtQueue(eEventId.EqLog, string.Format("Right OnCarrierGrindFinished 0 ++++++++++ {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.R_Before],
                                                             Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_Data[(int)EPoint.R_Before],
                                                             Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_Data[(int)EPoint.R_Before]));

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Right OnCarrierGrindFinished 1 ++++++++++ {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.R_After],
                                                             Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_Data[(int)EPoint.R_After],
                                                             Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_Data[(int)EPoint.R_After]));
                AddEvtQueue(eEventId.EqLog, string.Format("Right OnCarrierGrindFinished 1 ++++++++++ {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.R_After],
                                                             Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_Data[(int)EPoint.R_After],
                                                             Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_Data[(int)EPoint.R_After]));

                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.R_Before]).ToString());
                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_Data[(int)EPoint.R_Before]).ToString());
                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_Data[(int)EPoint.R_Before]).ToString());

                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.R_After]).ToString());
                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_Data[(int)EPoint.R_After]).ToString());
                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_Data[(int)EPoint.R_After]).ToString());

                CarrierWorkPoint(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Work_Point), pBWorkList, pAWorkList);

                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Right_Carrier_Work_Point_TTV), eSVID.Right_Carrier_Work_Point_TTV.ToString(), _checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Ttv_Data[(int)EPoint.R_After]).ToString());
                #endregion  Right Table Measure Right Min,Max, Avr Data

                #region Measure Right Raw Data
                nCk_Point = Data.Gem_Strip_Data[nEvent_nm, 0].nMeasure_Count[(int)EPoint.R_Before];    // Right Befor Measure 측정 갯수 확인 필요                            

                if (nCk_Point == 0) // nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                {
                    ftemp = 0;
                    pBRawList.Add(ftemp.ToString());
                }
                else
                {
                    for (i = 0; i < nCk_Point; i++) // Measure 측정 갯수 확인 필요
                    {
                        sMsgdata = string.Format("Right befor ={0},{1}", i, float.Parse((_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.R_Before, i])).ToString()));
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                        pBRawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.R_Before, i]).ToString());
                    }
                }

                nCk_Point = Data.Gem_Strip_Data[nEvent_nm, 0].nMeasure_Count[(int)EPoint.R_After]; // Right After Measure 측정 갯수 확인 필요            
                if (nCk_Point == 0) // nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                {
                    ftemp = 0;
                    pARawList.Add(ftemp.ToString());
                }
                else
                {
                    for (i = 0; i < nCk_Point; i++)
                    {
                        sMsgdata = string.Format("Right After ={0},{1}", i, float.Parse((_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.R_After, i])).ToString()));
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                        pARawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.R_After, i]).ToString());
                    }
                }

                CarrierRawPoint(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Raw_Point), pBRawList, pARawList);
                #endregion Measure Right Raw Data
            }

            #region PCB/EMC Grind Finish Data Set
            pBWorkList.Clear();
            pAWorkList.Clear();
            pBRawList.Clear();
            pARawList.Clear();

            if (nTableLoc == 1)
            {
                #region Left Table PCB/EMC Min, Max, Avr Data
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"Stage{nTableLoc} OnCarrierGrindFinished PCB ------- {Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]}, " +
                                                                                                $"{Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]}, " +
                                                                                                $"{Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]}");
                AddEvtQueue(eEventId.EqLog, $"Stage{nTableLoc} OnCarrierGrindFinished PCB ------- {Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]}, " +
                                                                                                $"{Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]}, " +
                                                                                                $"{Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]}");

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"Stage{nTableLoc} OnCarrierGrindFinished EMC ------- {Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_EMC_Data[(int)EPoint.L_After]}, " +
                                                                                                $"{Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_EMC_Data[(int)EPoint.L_After]}, " +
                                                                                                $"{Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_EMC_Data[(int)EPoint.L_After]}");
                AddEvtQueue(eEventId.EqLog, $"Stage{nTableLoc} OnCarrierGrindFinished EMC ------- {Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_EMC_Data[(int)EPoint.L_After]}, " +
                                                                                                $"{Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_EMC_Data[(int)EPoint.L_After]}, " +
                                                                                                $"{Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_EMC_Data[(int)EPoint.L_After]}");

                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]).ToString());
                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_Data[(int)EPoint.DF]).ToString());
                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_Data[(int)EPoint.DF]).ToString());

                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_EMC_Data[(int)EPoint.L_After]).ToString());
                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_EMC_Data[(int)EPoint.L_After]).ToString());
                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_EMC_Data[(int)EPoint.L_After]).ToString());

                CarrierWorkPoint(Convert.ToInt32(GemEnum.eSVID.Left_Carrier_PCB_EMC_Work_Point), pBWorkList, pAWorkList);
                #endregion Left Table PCB/EMC Min, Max, Avr Data

                #region Left PCB/EMC Row Point
                nCk_Point = Data.Gem_Strip_Data[nEvent_nm, 0].nMeasure_Count[(int)EPoint.L_Before];//Left Befor Measure 측정 갯수 확인 필요            
                if (nCk_Point == 0)// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                {
                    ftemp = 0;
                    pBRawList.Add(ftemp.ToString());
                }
                else
                {
                    for (i = 0; i < nCk_Point; i++)// Measure 측정 갯수 확인 필요
                    {
                        sMsgdata = $"Stage{nTableLoc} PCB Measure = {i},{float.Parse((_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.L_Before, i])).ToString())}";
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                        pBRawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.L_Before, i]).ToString());
                    }
                }

                nCk_Point = Data.Gem_Strip_Data[nEvent_nm, 0].nMeasure_Count[(int)EPoint.L_After];// Left After Measure 측정 갯수 확인 필요            
                if (nCk_Point == 0)// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                {
                    ftemp = 0;
                    pARawList.Add(ftemp.ToString());
                }
                else
                {
                    for (i = 0; i < nCk_Point; i++)
                    {
                        sMsgdata = string.Format($"Stage{nTableLoc} EMC Measure ={0},{1}", i, float.Parse((_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_EMC_Data[(int)EPoint.L_After, i])).ToString()));
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                        pARawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_EMC_Data[(int)EPoint.L_After, i]).ToString());
                    }
                }

                CarrierRawPoint(Convert.ToInt32(GemEnum.eSVID.Left_Carrier_EMC_Raw_Point), pBRawList, pARawList);
                #endregion Left PCB/EMC Row Point
            }
            else
            {
                #region Right Table PCB/EMC Min, Max, Avr Data
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format($"Stage{nTableLoc} OnCarrierGrindFinished PCB ------- {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF],
                                                                 Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF],
                                                                 Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]));
                AddEvtQueue(eEventId.EqLog, string.Format($"Stage{nTableLoc} OnCarrierGrindFinished PCB ------- {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF],
                                                                 Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF],
                                                                 Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]));

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format($"Stage{nTableLoc} OnCarrierGrindFinished EMC ------- {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_EMC_Data[(int)EPoint.R_After],
                                                                 Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_EMC_Data[(int)EPoint.R_After],
                                                                 Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_EMC_Data[(int)EPoint.R_After]));
                AddEvtQueue(eEventId.EqLog, string.Format($"Stage{nTableLoc} OnCarrierGrindFinished EMC ------- {0}, {1}, {2}", Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_EMC_Data[(int)EPoint.R_After],
                                                                 Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_EMC_Data[(int)EPoint.R_After],
                                                                 Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_EMC_Data[(int)EPoint.R_After]));

                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_Data[(int)EPoint.DF]).ToString());
                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_Data[(int)EPoint.DF]).ToString());
                pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_Data[(int)EPoint.DF]).ToString());

                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Min_EMC_Data[(int)EPoint.R_After]).ToString());
                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Max_EMC_Data[(int)EPoint.R_After]).ToString());
                pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Avr_EMC_Data[(int)EPoint.R_After]).ToString());

                CarrierWorkPoint(Convert.ToInt32(GemEnum.eSVID.Right_Carrier_PCB_EMC_Work_Point), pBWorkList, pAWorkList);
                #endregion Right Table PCB/EMC Min, Max, Avr Data

                #region Right PCB/EMC Row Point
                nCk_Point = Data.Gem_Strip_Data[nEvent_nm, 0].nMeasure_Count[(int)EPoint.R_Before];//Left Befor Measure 측정 갯수 확인 필요            
                if (nCk_Point == 0)// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                {
                    ftemp = 0;
                    pBRawList.Add(ftemp.ToString());
                }
                else
                {
                    for (i = 0; i < nCk_Point; i++)// Measure 측정 갯수 확인 필요
                    {
                        sMsgdata = string.Format($"Stage{nTableLoc} PCB Measure ={0},{1}", i, float.Parse((_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.R_Before, i])).ToString()));
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                        pBRawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_Data[(int)EPoint.R_Before, i]).ToString());
                    }
                }

                nCk_Point = Data.Gem_Strip_Data[nEvent_nm, 0].nMeasure_Count[(int)EPoint.R_After];// Left After Measure 측정 갯수 확인 필요            
                if (nCk_Point == 0)// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                {
                    ftemp = 0;
                    pARawList.Add(ftemp.ToString());
                }
                else
                {
                    for (i = 0; i < nCk_Point; i++)
                    {
                        sMsgdata = string.Format($"Stage{nTableLoc} EMC Measure ={0},{1}", i, float.Parse((_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_EMC_Data[(int)EPoint.R_After, i])).ToString()));
                        LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                        pARawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[nEvent_nm, 0].fMeasure_EMC_Data[(int)EPoint.R_After, i]).ToString());
                    }
                }

                CarrierRawPoint(Convert.ToInt32(GemEnum.eSVID.Right_Carrier_EMC_Raw_Point), pBRawList, pARawList);
                #endregion Right PCB/EMC Row Point
            }

            #endregion PCB/EMC Grind Finish Data Set
        }

        public void WheelDresserDataSet(int nTableLoc, int nEvent_nm, int unitNo = 0)
        {
            Data.Gem_Strip_Data[nEvent_nm, unitNo].fWheel_Left_Total_Thick    = /*WhlManager.Info[0].TipMax +*/ 0.0005;
            Data.Gem_Strip_Data[nEvent_nm, unitNo].fDresser_Left_Total_Thick  = /*Data.DrsAf[0] +*/ 0.0005;
            Data.Gem_Strip_Data[nEvent_nm, unitNo].fWheel_Right_Total_Thick   = /*WhlManager.Info[1].TipMax +*/ 0.0005;
            Data.Gem_Strip_Data[nEvent_nm, unitNo].fDresser_Right_Total_Thick = /*Data.DrsAf[1] +*/ 0.0005;
        }
        /// <summary>
        /// // 2020.11.23 SECS/GEM 1.0.18 SVID 추가
        /// </summary> SVID 999226 ~ 999229
        /// <param name="nTableLoc"></param>
        /// <param name="sLoad"></param>
        /// <param name="scount"></param>
        public void OnCarrierGrindEnd_Dataset(int nTableLoc, double sLoad)//, string scount)
        {
            if (nTableLoc == 3) //201216 jhc : Debugging by cy01.lim 
            {
                #region Left Data Set
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Left_Max_Spindle_Load), eSVID.Left_Max_Spindle_Load.ToString(), sLoad.ToString());// SVID 999226
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"OnCarrierGrindEnd_Dataset TableLoc:{nTableLoc}, LoadMax :{sLoad}");
                #endregion
            }
            else
            {
                #region Right Data Set
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Right_Max_Spindle_Load), GemEnum.eSVID.Right_Max_Spindle_Load.ToString(), sLoad.ToString()); // SVID 999227
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"OnCarrierGrindEnd_Dataset TableLoc:{nTableLoc}, LoadMax :{sLoad}");
                #endregion
            }
        }

        #endregion
        /// <summary>
        /// // 2020.11.23 SECS/GEM 1.0.18 SVID 추가
        /// </summary> SVID 999226 ~ 999229
        /// <param name="nTableLoc"></param>
        /// <param name="sLoad"></param>
        /// <param name="scount"></param>
        private void StdA_OnCarrierGrindEnd_Dataset(int nTableLoc, string sLoad, string scount)
        {
            if (nTableLoc == 3) //201216 jhc : Debugging by cy01.lim 
            {
                #region Left Data Set
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Left_Max_Spindle_Load),        eSVID.Left_Max_Spindle_Load.ToString(),        sLoad);// SVID 999226
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Left_Dress_After_Strip_count), eSVID.Left_Dress_After_Strip_count.ToString(), scount);// SVID 999228

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnCarrierGrindEnd_Dataset Left {0}, {1}, {2}", nTableLoc, sLoad, scount));
                #endregion
            }
            else
            {
                #region Right Data Set
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Right_Max_Spindle_Load),       eSVID.Right_Max_Spindle_Load.ToString(),       sLoad); // SVID 999227
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Right_Dress_After_Strip_count),eSVID.Right_Dress_After_Strip_count.ToString(),scount);// SVID 999229 

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnCarrierGrindEnd_Dataset Right {0}, {1}, {2}", nTableLoc, sLoad, scount));
                #endregion
            }
        }
        #region Carrier Ended
        /// <summary>
        /// CEID 999203    Carrier Ended
        /// </summary>
        /// <param name="sLotId"></param>
        /// <param name="sCarrierId"></param>
        /// <param name="nSlotNo"></param>
        /// <param name="nTableLoc"></param>
        /// <param name="nGoodNg"></param>
        public void OnCarrierEnded(string sLotId, string sCarrierId, uint nSlotNo, int nTableLoc, uint nGoodNg, int nUnit = 0)
        {
            if (!_checkGemUseMode()) return; //191031 ksg :

            string sCarrierMap = "1111111111111";
            string sCarrierStartTime = string.Empty;
            string endedTime = string.Empty;
            float ftemp = 0;
            nTableLoc = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].nTable_Work_Location;

            List<string> pBWorkList = new List<string>();
            List<string> pAWorkList = new List<string>();

            List<string> pBRawList = new List<string>();
            List<string> pARawList = new List<string>();

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"OnCarrierEnded LOTID:{sLotId} CARRIERID:{sCarrierId} SLOTNO:{nSlotNo} TableLoc:{nTableLoc} GoodNg:{nGoodNg}");

            mgem.WriteUserLog(string.Format("sCarrierID={0}", sCarrierId));
            string sDF_P_Min = (_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_New_Min_Data[0])).ToString();
            string sDF_P_Max = (_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_New_Max_Data[0])).ToString();
            string sDF_P_Avg = (_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_New_Avr_Data[0])).ToString();

            string sSideIdx = "0";
            //if (Data.Dev.eTopMoldSide == eTopSide.Top) { sSideIdx = "0"; }
            //else if (Data.Dev.eTopMoldSide == eTopSide.Btm) { sSideIdx = "1"; }
            //else if (Data.Dev.eTopMoldSide == eTopSide.TopD) { sSideIdx = "2"; }
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.DF_Data_PCB_Max),     eSVID.DF_Data_PCB_Max.ToString(),     sDF_P_Max);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.DF_Data_PCB_Avg),     eSVID.DF_Data_PCB_Avg.ToString(),     sDF_P_Avg);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PCB_TopBtm_Use_Mode), eSVID.PCB_TopBtm_Use_Mode.ToString(), sSideIdx);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.PCB_ORIENT_VALUE),    eSVID.PCB_ORIENT_VALUE.ToString(),    sSideIdx);
            // 2021-06-03 lhs End

            mgem.WriteUserLog(string.Format("Data.Gem_Strip_Data[OFL_STRIP_OUT].sInRail_Verified_Strip_ID={0}", Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sInRail_Strip_ID));

            Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].nULD_MZ_Strip_Slot_Num = (int)nSlotNo;
            Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sLot_Name = sLotId;

            if (nGoodNg == (int)GemEnum.eMGZPort.GOOD)
            {
                SetSVIDValue((int)GemEnum.eSVID.Magazine_ID,     eSVID.Magazine_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sULD_New_MZ_ID);
                SetSVIDValue((int)GemEnum.eSVID.MGZ_Slot_Number, eSVID.MGZ_Slot_Number.ToString(), Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].nULD_MZ_Strip_Slot_Num.ToString());
                SetSVIDValue((int)GemEnum.eSVID.MGZ_Port_Number, eSVID.MGZ_Port_Number.ToString(), nGoodNg.ToString());

                gemData.m_pMgzGoodCarrierList.AddCarrier(sLotId, Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sInRail_Strip_ID);
                gemData.m_pEndedCarrierList.AddCarrier(sLotId, Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sInRail_Strip_ID);

                gemData.m_pHostLot.SetStripStatus(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sInRail_Strip_ID, Convert.ToInt32(GemEnum.eCarrierStatus.End));
                sMsgdata = string.Format("OnCarrierEnded() nGoodNg == (int)GemEnum.eMGZPort.GOOD");
            }
            else if (nGoodNg == (int)GemEnum.eMGZPort.NG)
            {
                SetSVIDValue((int)GemEnum.eSVID.Magazine_ID,     eSVID.Magazine_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sULD_New_MZ_ID);
                SetSVIDValue((int)GemEnum.eSVID.MGZ_Slot_Number, eSVID.MGZ_Slot_Number.ToString(), Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].nULD_MZ_Strip_Slot_Num.ToString());
                SetSVIDValue((int)GemEnum.eSVID.MGZ_Port_Number, eSVID.MGZ_Port_Number.ToString(), nGoodNg.ToString());

                gemData.m_pMgzNGCarrierList.AddCarrier(sLotId, Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sInRail_Strip_ID);
                gemData.m_pRejectCarrierList.AddCarrier(sLotId, Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sInRail_Strip_ID);
                gemData.m_pHostLot.SetStripStatus(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sInRail_Strip_ID, Convert.ToInt32(GemEnum.eCarrierStatus.Reject));
                sMsgdata = string.Format("OnCarrierEnded() nGoodNg == (int)GemEnum.eMGZPort.NG");
            }
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject));
            //---------------------
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),         eSVID.Lot_ID.ToString(),        Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sLot_Name);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID),     eSVID.Carrier_ID.ToString(),    Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sInRail_Strip_ID);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_Map),    eSVID.Carrier_Map.ToString(),   sCarrierMap);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Table_Location), eSVID.Table_Location.ToString(),nTableLoc.ToString());

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg1_ID),   eSVID.Wheel_Sg1_ID.ToString(),  Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sCurr_Tool_Name[0]);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Wheel_Sg2_ID),   eSVID.Wheel_Sg2_ID.ToString(),  Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].sCurr_Tool_Name[1]);

            sCarrierStartTime = gemData.m_pHostLot.GetStartTime(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sInRail_Strip_ID);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_Started_Time),   eSVID.Carrier_Started_Time.ToString(), sCarrierStartTime);

            sMsgdata = string.Format("Strip start time's strip id={0}", Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sInRail_Strip_ID);
            mgem.WriteUserLog(sMsgdata);
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);
            sMsgdata = string.Format("Strip start time ={0}", sCarrierStartTime);
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

            endedTime = DateTime.Now.ToString("yyyyMMddHHmmss");
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_Ended_Time), eSVID.Carrier_Ended_Time.ToString(), endedTime);

            #region Measure Left Min,Max Avr Data
            if (nTableLoc == 2)
            {// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Min_Data[(int)EPoint.L_Before] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.L_Before] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.L_Before] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Min_Data[(int)EPoint.L_After] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.L_After] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.L_After] = 0;
            }

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("0 ------- {0}, {1}, {2}", Data.Gem_Strip_Data[23, 0].fMeasure_Min_Data[(int)EPoint.L_Before],
                                                                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.L_Before],
                                                                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.L_Before]));

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("1 ------- {0}, {1}, {2}", Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Min_Data[(int)EPoint.L_After],
                                                                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Max_Data[(int)EPoint.L_After],
                                                                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Avr_Data[(int)EPoint.L_After]));

            pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Min_Data[(int)EPoint.L_Before]).ToString());
            pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Max_Data[(int)EPoint.L_Before]).ToString());
            pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Avr_Data[(int)EPoint.L_Before]).ToString());

            pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Min_Data[(int)EPoint.L_After]).ToString());
            pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Max_Data[(int)EPoint.L_After]).ToString());
            pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, nUnit].fMeasure_Avr_Data[(int)EPoint.L_After]).ToString());

            CarrierWorkPoint(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Work_Point), pBWorkList, pAWorkList);
            #endregion

            #region Measure Left Raw Data
            int i = 0;
            int nCk_Point = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].nMeasure_Count[(int)EPoint.L_Before];//Left Befor Measure 측정 갯수 확인 필요            
            if ((nCk_Point == 0) || (nTableLoc == 2))// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
            {
                ftemp = 0;
                pBRawList.Add(ftemp.ToString());
            }
            else
            {
                for (i = 0; i < nCk_Point; i++)// Measure 측정 갯수 확인 필요
                {
                    double fValue = _checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Data[(int)EPoint.L_Before, i]);
                    sMsgdata = $"left before = {i},{fValue}";
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                    pBRawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Data[(int)EPoint.L_Before, i]).ToString());
                }
            }

            nCk_Point = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].nMeasure_Count[(int)EPoint.L_After];// Left After Measure 측정 갯수 확인 필요            
            if ((nCk_Point == 0) || (nTableLoc == 2))// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
            {
                ftemp = 0;
                pARawList.Add(ftemp.ToString());
            }
            else
            {
                for (i = 0; i < nCk_Point; i++)
                {
                    double fValue = _checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Data[(int)EPoint.L_After, i]);
                    sMsgdata = $"left after = {i},{fValue}";
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                    pARawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Data[(int)EPoint.L_After, i]).ToString());
                }
            }

            CarrierRawPoint(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg1_Raw_Point), pBRawList, pARawList);
            #endregion

            pBWorkList.Clear();
            pAWorkList.Clear();
            pBRawList.Clear();
            pARawList.Clear();

            #region Measure Right Min,Max, Avr Data
            Data.Gem_Strip_Data[(int)EDataShift.GRL_BF_MEAS, 0].sSaBUN = "";
            if (nTableLoc == 1)
            {// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Min_Data[(int)EPoint.R_Before] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.R_Before] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.R_Before] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Min_Data[(int)EPoint.R_After] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.R_After] =
                Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.R_After] = 0;
            }

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("0 ++++++++++ {0}, {1}, {2}", Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Min_Data[(int)EPoint.R_Before],
                                                             Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.R_Before],
                                                             Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.R_Before]));

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("1 ++++++++++ {0}, {1}, {2}", Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Min_Data[(int)EPoint.R_After],
                                                             Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.R_After],
                                                             Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.R_After]));

            pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Min_Data[(int)EPoint.R_Before]).ToString());
            pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.R_Before]).ToString());
            pBWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.R_Before]).ToString());

            pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Min_Data[(int)EPoint.R_After]).ToString());
            pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Max_Data[(int)EPoint.R_After]).ToString());
            pAWorkList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Avr_Data[(int)EPoint.R_After]).ToString());

            CarrierWorkPoint(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Work_Point), pBWorkList, pAWorkList);
            #endregion

            #region Measure Right Raw Data
            nCk_Point = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].nMeasure_Count[(int)EPoint.R_Before];// Right Befor Measure 측정 갯수 확인 필요                            

            if ((nCk_Point == 0) || (nTableLoc == 1))// nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
            {
                ftemp = 0;
                pBRawList.Add(ftemp.ToString());
            }
            else
            {
                for (i = 0; i < nCk_Point; i++)// Measure 측정 갯수 확인 필요
                {
                    double fValue = _checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Data[(int)EPoint.R_Before, i]);
                    sMsgdata = $"Right before = {i},{fValue}";
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                    pBRawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Data[(int)EPoint.R_Before, i]).ToString());
                }
            }

            nCk_Point = Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].nMeasure_Count[(int)EPoint.R_After];// Right After Measure 측정 갯수 확인 필요            
            if ((nCk_Point == 0) || (nTableLoc == 1))   // nTableLoc = (1:Left, 2, Right , 3: L/R) Right 에서 작업을 했는지?
            {
                ftemp = 0;
                pARawList.Add(ftemp.ToString());
            }
            else
            {
                for (i = 0; i < nCk_Point; i++)
                {
                    double fValue = _checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Data[(int)EPoint.R_After, i]);
                    sMsgdata = $"Right After = {i},{fValue}";
                    LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

                    pARawList.Add(_checkUnitConvert(Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].fMeasure_Data[(int)EPoint.R_After, i]).ToString());
                }
            }

            CarrierRawPoint(Convert.ToInt32(GemEnum.eSVID.Carrier_Sg2_Raw_Point), pBRawList, pARawList);
            #endregion

            #region Magazine Data
            if (nGoodNg == (int)GemEnum.eMGZPort.GOOD)
            {
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID), eSVID.Magazine_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_New_MZ_ID);
            }
            else if (nGoodNg == (int)GemEnum.eMGZPort.NG)
            {
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID), eSVID.Magazine_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_New_MZ_ID);
            }

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Port_Number), eSVID.MGZ_Port_Number.ToString(), nGoodNg.ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Slot_Number), eSVID.MGZ_Slot_Number.ToString(), nSlotNo.ToString());
            #endregion

            SendEventReport(GemEnum.eCEID.Carrier_Summary_Uploaded);
            SendEventReport(GemEnum.eCEID.Carrier_Ended);

            // 만약, lot의 마지막 carrier인 경우 lot end를 보고 후 Current Lotid를 공백으로 처리.
            //sgfrmMsg.ShowGrid(Data.m_pHostLOT);
            AddEvtQueue(eEventId.LotManager, gemData.m_pHostLot);

        }
        #endregion

        #region Carrier Unloaded
        /// <summary>
        /// CEID 999204    Carrier Unloaded
        /// </summary>
        /// <param name="Gem_Strip_Data[20].sLot_Name"></param>
        /// <param name="sCarrierId"></param>
        /// <param name="nSlotNo"></param>
        /// <param name="nTableLoc"></param>
        /// <param name="nGoodNg"></param>
        public void OnCarrierUnloaded(string sLotId, string sCarrierId, int unitNo = 0)
        {
            //if (!Data.Opt.bSecsUse) return; //191031 ksg :

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnCarrierUnloaded({0},{1})", sLotId, sCarrierId));

            Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sLot_Name = sLotId;
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),     eSVID.Lot_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sLot_Name);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Carrier_ID), eSVID.Carrier_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sInRail_Strip_ID);
            SendEventReport(GemEnum.eCEID.Carrier_Unloaded);

            //if (LotManager.GetState(sLotId) == ELotState.End)
            //{
            //    OnLotEnded(sLotId, LotManager.GetLotInfo(sLotId).StrInCount.ToString(), LotManager.GetLotInfo(sLotId).StrOutCount.ToString());
            //}
        }
        #endregion

        #region Lot Ended
        /// <summary>
        /// CEID 999103    LOT Ended
        /// </summary>
        /// <param name="sLotId"></param>
        /// <param name="sTUCnt"></param>
        /// <param name="sPUCnt"></param>
        public void OnLotEnded(string sLotId, string sTUCnt, string sPUCnt)
        {
            if (!_checkGemUseMode()) return; //191031 ksg :

            int nIdx = -1;                          // 2021.08.31 SungTae : [추가] Multi-LOT 관련
            string sStripId = string.Empty;

            // 2021.08.27 SungTae Start : [수정] 
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"[SEND](H<-E) S6F11 CEID = {Convert.ToInt32(GemEnum.eCEID.Lot_Ended)}({GemEnum.eCEID.Lot_Ended.ToString()})  " +
                $"LOT = {sLotId} (In : {sTUCnt}, Out : {sPUCnt}) MgzID={Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].sULD_MZ_ID} / " +
                $"{Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].sULD_New_MZ_ID}, Port={Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].nULD_MZ_Port}");
            // 2021.08.27 SungTae Start End

            int nTotalCount = 0;
            nTotalCount = gemData.m_pHostLot.GetCarrierCount(sLotId).Count;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnLotEnded(Total_Carrier_List = {0})", nTotalCount));

            int nProcCount = gemData.m_pEndedCarrierList.GetCarrierCount(sLotId).Count;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnLotEnded(Proceed_Carrier_List = {0})", nProcCount));

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Total_Unit_Count),   eSVID.Total_Unit_Count.ToString(),   nTotalCount.ToString());    //HOST에서 보내 온 랏의 전체 스트립갯수
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Proceed_Unit_Count), eSVID.Proceed_Unit_Count.ToString(), nProcCount.ToString());   //작업 완료(GOOD)한 랏의 스트립갯수
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_Started_Time),   eSVID.Lot_Started_Time.ToString(),   gemData.m_pLotInfoList.GetLotInfoTime(sLotId));

            gemData.m_pLotInfoList.RemoveLotInfo(sLotId);

            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Current_Lot_List));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Proceed_Carrier_List));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Total_Carrier_List));

            string sTime = string.Empty;
            DateTime now = DateTime.Now;
            sTime = now.ToString("yyyyMMddHHmmss");

            // 2020-11-13, jhLee, SPIL에서 CEID 999103 (LOT End) 전송시 SVID 999401인 Magazine ID의 값이 공백(널)로 보고되는 문제 수정
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID),     eSVID.Magazine_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].sULD_New_MZ_ID);              // SVID 999401
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Port_Number), eSVID.MGZ_Port_Number.ToString(), Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].nULD_MZ_Port.ToString());  // SVID 999404
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_Ended_Time),  eSVID.Lot_Ended_Time.ToString(),  sTime);
            SendEventReport(GemEnum.eCEID.Lot_Ended);

            // 2021-06-23, jhLee, SPIC VOC, LOT end 보고 후 현재 LOT ID는 이전 LOT ID로 치환시키고 공백으로 Reset 한다.
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Lot_ID),          eSVID.Lot_ID.ToString(),          Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].sLot_Name);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Current_Lot_ID),  eSVID.Current_Lot_ID.ToString(),  "");

            //임시 gemData.m_pHostLot.ClearCarrier();
            gemData.m_pHostLot.RemoveCarrier(sLotId);

            // 2021.08.25 SungTae Start : [수정] Multi-LOT 관련
            gemData.m_pReadCarrierList.RemoveCarrier(sLotId);
            gemData.m_pValidCarrierList.RemoveCarrier(sLotId);
            gemData.m_pStartCarrierList.RemoveCarrier(sLotId);
            gemData.m_pEndedCarrierList.RemoveCarrier(sLotId);
            gemData.m_pRejectCarrierList.RemoveCarrier(sLotId);

            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject));

            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Proceed_Carrier_List));
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Total_Carrier_List));

            // MakeZeroList();
            m_nLotOpenCount = gemData.m_pLotInfoList.GetLotIdList().Count;
            // 만약, lot의 마지막 carrier인 경우 lot end를 보고 후 Current Lotid를 공백으로 처리.
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Lot End / Current Lot Count, m_pHostLot.LotCount:{0}", m_nLotOpenCount));
            //sgfrmMsg.ShowGrid(Data.m_pHostLOT); //Lot End 시에 지우지 않고 신규 Lot 입력시에 초기화 함
            AddEvtQueue(eEventId.LotManager, gemData.m_pHostLot);
        }
        #endregion

        #region Carrier Scraped
        public void OnCarrierScraped()
        {

        }
        #endregion Carrier Scraped

        #region Magazine Event
        /// <summary>
        /// CEID 999400   Loader MGZ Verify Request
        /// </summary>
        /// <param name="sMgzId"></param>
        /// <param name="nMgzPort"></param>
        public void OnLoaderMgzVerifyRequest(string sMgzId, uint nMgzPort)
        {
            Data.SecsGem_Data.nLdMGZ_Check = (int)GemEnum.eMgzVerifyCheck.initialized; // 1 - Loader MGZ 시퀸스 초기화        

            //if (!Data.Opt.bSecsUse)
            //{
            //    Data.SecsGem_Data.nLdMGZ_Check = (int)GemEnum.eMgzVerifyCheck.Complete; // 2 - Loader MGZ 시퀸스 계속 진행
            //    return;
            //}

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("LoaderMgzVerifyRequest({0},{1})", sMgzId, nMgzPort));

            Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLD_New_MZ_ID = sMgzId;
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID),     eSVID.Magazine_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sLD_New_MZ_ID);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Port_Number), eSVID.MGZ_Port_Number.ToString(), nMgzPort.ToString());
            SendEventReport(GemEnum.eCEID.Magazine_Verify_Request);

            gemData.m_sRMGZID3 = sMgzId;

            if (Data.SecsGem_Data.nRemote_Flag == Convert.ToInt32(GemEnum.eControlStatus.Local))
            {// 20200718 Local Mode 사용
                Data.SecsGem_Data.nMGZ_Check = (int)GemEnum.eMgzVerifyCheck.Complete; // 2 - Loader MGZ 시퀸스 계속 진행
                Local_OnS2F41_Set(RCMD.sRCMD_MGZ_VERIFICATION, nMgzPort.ToString(), sMgzId);
            }
        }

        /// <summary>
        /// CEID 999400  Unloader MGZ Verify Request
        /// </summary>
        /// <param name="sMgzId"></param>
        /// <param name="nMgzPort"></param>
        public void OnUnLoaderMgzVerifyRequest(string sMgzId, uint nMgzPort)
        {
            Data.SecsGem_Data.nMGZ_Check = (int)GemEnum.eMgzVerifyCheck.initialized; // 1 - Unloader MGZ 시퀸스 초기화

            //if (!Data.Opt.bSecsUse) //191031 ksg :
            //{
            //    Data.SecsGem_Data.nMGZ_Check = (int)GemEnum.eMgzVerifyCheck.Complete; // 2 - UnLoader MGZ 시퀸스 계속 진행
            //    return; //191031 ksg :
            //}

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnUnLoaderMgzVerifyRequest({0},{1})", sMgzId, nMgzPort));

            Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sULD_New_MZ_ID = sMgzId;
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID),     eSVID.Magazine_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sULD_New_MZ_ID);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Port_Number), eSVID.MGZ_Port_Number.ToString(), nMgzPort.ToString());

            SendEventReport(GemEnum.eCEID.Magazine_Verify_Request);
            if (nMgzPort.ToString() == "1")
            { gemData.m_sRMGZID1 = sMgzId; }
            else if (nMgzPort.ToString() == "2")
            { gemData.m_sRMGZID2 = sMgzId; }
            else if (nMgzPort.ToString() == "3")
            { gemData.m_sRMGZID3 = sMgzId; }

            if (Data.SecsGem_Data.nRemote_Flag == Convert.ToInt32(GemEnum.eControlStatus.Local))
            {// 20200718 Local Mode 사용
                Data.SecsGem_Data.nMGZ_Check = (int)GemEnum.eMgzVerifyCheck.Complete; // 2 - UnLoader MGZ 시퀸스 계속 진행
                Local_OnS2F41_Set(RCMD.sRCMD_MGZ_VERIFICATION, nMgzPort.ToString(), sMgzId);
            }

        }

        // Magazine Ended 체크용 함수 (magazine안에 Unit이 있는지 없는지 체크)
        public bool IsUnitExistUnloaderMgz()
        {
            if (gemData.m_unloadedStripList.Count > 0) return true;
            else return false;
        }
        /// <summary>
        /// CEID 999403    MGZ Ended
        /// </summary>
        /// <param name="sMgzId"></param>
        /// <param name="nMGZPort"></param>
        public void OnMagazineEnd(uint nMGZPort)
        {
            //if (!Data.Opt.bSecsUse) return; //191031 ksg :
            // bool bTrue = true; // Mgz carrier list에 CarrierId, LotId , slot no를 넣을지 체크.
            string sMGZPort = nMGZPort.ToString();
            string sMGZId = string.Empty;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnMagazineEnd({0}) MgzID:{1}/{2}", nMGZPort, Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_MZ_ID, Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_New_MZ_ID));

            if (nMGZPort == Convert.ToInt32(GemEnum.eMGZPort.GOOD)) { sMGZId = gemData.m_pMgzGoodCarrierList.m_strMgzId; }
            else if (nMGZPort == Convert.ToInt32(GemEnum.eMGZPort.NG)) { sMGZId = gemData.m_pMgzNGCarrierList.m_strMgzId; }

            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Magazine_ID),     eSVID.Magazine_ID.ToString(),     Data.Gem_Strip_Data[(int)EDataShift.OFL_STRIP_OUT, 0].sULD_New_MZ_ID);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Port_Number), eSVID.MGZ_Port_Number.ToString(), sMGZPort);
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MGZ_Slot_Number), eSVID.MGZ_Slot_Number.ToString(), (0).ToString());

            // 2020-11-13, jhLee, LOT End시 Magazine ID가 누락되는 문제, Magazine End시 LotEnd로 데이터를 이동시켜준다.
            // Magazine Port를 새로이 만들어서 대입해준다.
            if (nMGZPort == Convert.ToInt32(GemEnum.eMGZPort.GOOD))
            {
                SendEventReport(GemEnum.eCEID.Magazine_Ended);
                Strip_Data_Shift((int)EDataShift.OFL_STRIP_OUT, (int)EDataShift.LOT_END);                 // Unloader Magazine -> Lot End로 데이터 이동
                Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].nULD_MZ_Port = (int)nMGZPort;    // 어느 Port로 지정되었는지 지정

                gemData.m_pMgzGoodCarrierList.ClearCarrier();
                sMsgdata = string.Format("OnMagazineEnd() nMGZPort == Convert.ToInt32(GemEnum.eMGZPort.GOOD), MgzID=" + Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].sULD_MZ_ID + " / " + Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].sULD_New_MZ_ID);
            }
            else if (nMGZPort == Convert.ToInt32(GemEnum.eMGZPort.NG))
            {
                SendEventReport(GemEnum.eCEID.Magazine_Ended);
                Strip_Data_Shift((int)EDataShift.OFL_STRIP_OUT, (int)EDataShift.LOT_END);  // Unloader Magazine -> Lot End로 데이터 이동
                Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].nULD_MZ_Port = (int)nMGZPort;    // 어느 Port로 지정되었는지 지정

                gemData.m_pMgzNGCarrierList.ClearCarrier();
                sMsgdata = string.Format("OnMagazineEnd() nMGZPort == Convert.ToInt32(GemEnum.eMGZPort.NG), MgzID=" + Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].sULD_MZ_ID + " / " + Data.Gem_Strip_Data[(int)EDataShift.LOT_END, 0].sULD_New_MZ_ID);
            }
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, sMsgdata);

        }

        public int UDMgzUnitCountCheck()
        {
            return gemData.m_unloadedStripList.Count;
        }
        /// <summary>
        /// Unloader OK Magazine내 Strip 공정정보 보고
        /// </summary>
        public void UnlaoderMgzStripSummaryReport()
        {

            // return;  // jhLee, 일단 Return 처리

            // Unloader Magazine StripList SV 추가
            // 변수 선언 Unloader Mgz StripList
            // SV에 넣어주고 stripList날리기
            mgem.CloseMsg(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data));
            mgem.OpenListItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data));
            for (int i = 0; i < gemData.m_unloadedStripList.Count; i++)
            {
                mgem.OpenListItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data));
                {
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), gemData.m_unloadedStripList[i].sInRail_Strip_ID, gemData.m_unloadedStripList[i].sInRail_Strip_ID.Length);
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), gemData.m_unloadedStripList[i].sLot_Name, gemData.m_unloadedStripList[i].sLot_Name.Length);
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), gemData.m_unloadedStripList[i].nTable_Work_Location.ToString(), gemData.m_unloadedStripList[i].nTable_Work_Location.ToString().Length);
                    string sg1BeforeData = string.Format("{0}/{1}/{2}", float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Min_Data[1]).ToString()),
                        float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Max_Data[1]).ToString()),
                        float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Avr_Data[1]).ToString()));
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), sg1BeforeData, sg1BeforeData.Length);

                    string sg2BeforeData = string.Format("{0}/{1}/{2}", float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Min_Data[5]).ToString()),
                        float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Max_Data[5]).ToString()),
                        float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Avr_Data[5]).ToString()));
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), sg2BeforeData, sg2BeforeData.Length);

                    string sg1AfterData = string.Format("{0}/{1}/{2}", float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Min_Data[4]).ToString()),
                        float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Max_Data[4]).ToString()),
                        float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Avr_Data[4]).ToString()));
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), sg1AfterData, sg1AfterData.Length);

                    string sg2AfterData = string.Format("{0}/{1}/{2}", float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Min_Data[6]).ToString()),
                        float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Max_Data[6]).ToString()),
                        float.Parse(_checkUnitConvert(gemData.m_unloadedStripList[i].fMeasure_Avr_Data[6]).ToString()));
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), sg2AfterData, sg2AfterData.Length);


                    //string sg1WheelData = $"{WhlManager.Info[0].Rfid}/{gemData.m_unloadedStripList[i].fWheel_Left_Total_Thick}";
                    //mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), sg1WheelData, sg1WheelData.Length);

                    //string sg2WheelData = $"{WhlManager.Info[1].Rfid}/{gemData.m_unloadedStripList[i].fWheel_Right_Total_Thick}";
                    //mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), sg2WheelData, sg2WheelData.Length);

                    string sg1DresserData = $"{gemData.m_unloadedStripList[i].fDresser_Left_Total_Thick}";
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), sg1DresserData, sg1DresserData.Length);

                    string sg2DresserData = $"{gemData.m_unloadedStripList[i].fDresser_Right_Total_Thick}";
                    mgem.AddAsciiItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data), sg2DresserData, sg2DresserData.Length);
                }
                mgem.CloseListItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data));
            }
            mgem.CloseListItem(Convert.ToInt32(GemEnum.eBSVID.Carrier_Summary_Data));

            gemData.m_unloadedStripList.Clear();
        }
        /// <summary>
        /// CEID 181    Loader Full MGZ Load Request
        /// </summary>
        public void OnLD_Normal_MGZ_LoadRequest()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnLD_Normal_MGZ_LoadRequest()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.LOADER).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Normal).ToString());

            //SendEventReport(GemEnum.eBCEID.Loader_Normal_MGZ_Load_Request);
        }
        // <summary>
        /// CEID 182    Loader Full MGZ Load Complete
        /// </summary>
        public void OnLD_Normal_MGZ_LoadComplete()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnLD_Normal_MGZ_LoadComplete()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.LOADER).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Normal).ToString());

            //SendEventReport(GemEnum.eBCEID.Loader_Normal_MGZ_Load_Complete);
        }
        // <summary>
        /// CEID 183    Loader Empty MGZ Placed
        /// </summary>
        public void OnLD_Empty_MGZ_Place()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnLD_Empty_MGZ_Place()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.LOADER).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Empty).ToString());

            //SendEventReport(GemEnum.eBCEID.Loader_Empty_MGZ_Place);
        }
        // <summary>
        /// CEID 184    Loader Empty MGZ Unload Request
        /// </summary>
        public void OnLD_Empty_MGZ_UnloadRequest()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnLD_Empty_MGZ_UnloadRequest()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.LOADER).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Empty).ToString());

            //SendEventReport(GemEnum.eBCEID.Loader_Empty_MGZ_Unload_Request);
        }
        // <summary>
        /// CEID 185    Loader Empty MGZ Unload Complete
        /// </summary>
        public void OnLD_Empty_MGZ_UnloadComplete()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnLD_Empty_MGZ_UnloadComplete()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.LOADER).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Empty).ToString());

            //SendEventReport(GemEnum.eBCEID.Loader_Empty_MGZ_Unload_Complete);
        }

        /// <summary>
        /// CEID 191    Unloader Empty MGZ Load Request
        /// </summary>
        public void OnUD_Empty_MGZ_LoadRequest()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnUD_Empty_MGZ_LoadRequest()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.GOOD).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Empty).ToString());

            //SendEventReport(GemEnum.eBCEID.Unloader_Empty_MGZ_Load_Request);
        }
        /// <summary>
        /// CEID 192    Unloader Empty MGZ Load Compete
        /// </summary>
        public void OnUD_Empty_MGZ_LoadComplete()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnUD_Empty_MGZ_LoadComplete()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.GOOD).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Empty).ToString());

            //SendEventReport(GemEnum.eBCEID.Unloader_Empty_MGZ_Load_Complete);
        }
        /// <summary>
        /// CEID 193    Unloader Full MGZ Placed
        /// </summary>
        public void OnUD_Normal_MGZ_Place()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnUD_Normal_MGZ_Place()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.GOOD).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Normal).ToString());

            //SendEventReport(GemEnum.eBCEID.Unloader_Normal_MGZ_Place);
        }
        /// <summary>
        /// CEID 194    Unloader Full MGZ Unload Request
        /// </summary>
        public void OnUD_Normal_MGZ_UnloadRequest()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnUD_Normal_MGZ_UnloadRequest()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.GOOD).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Normal).ToString());

            //SendEventReport(GemEnum.eBCEID.Unloader_Normal_MGZ_Unload_Request);
        }
        /// <summary>
        /// CEID 195    Unloader Full MGZ Unload Complete
        /// </summary>
        public void OnUD_Normal_MGZ_UnloadComplete()
        {
            //if (CLicense.isSGEM != true) return;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnUD_Normal_MGZ_UnloadComplete()");
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.MGZ_Port_Number), eBSVID.MGZ_Port_Number.ToString(), ((int)eMGZPort.GOOD).ToString());
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.Demand_Type), eBSVID.Demand_Type.ToString(), ((int)eDemandType.Normal).ToString());

            //SendEventReport(GemEnum.eBCEID.Unloader_Normal_MGZ_Unload_Complete);
        }
        #endregion Magazine Event

        #region  Mat(Wheel)/Tool(Dresser) Event
        /// <summary>
        /// CEID 999601    Material Verify Request (Dresser)
        /// </summary>
        /// <param name="sMatId"></param> 신규 Dress ID
        /// <param name="nLoc"></param> 신규 등록 하고자 하는 Dress 번호(왼 - 1, 오 - 2)
        /// 
        private string sToolLoc;
        public void OnMatVerifyRequest(string sMatId, uint nLoc)
        {
            sToolLoc = "0";

            //if (!Data.Opt.bSecsUse) return; //191031 ksg :   

            sToolLoc = nLoc.ToString();
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnMatVerifyRequest({0},{1})", sMatId, nLoc));

            Data.SecsGem_Data.nChk_DrsChangeState = EToolChangeState.NONE;

            if (nLoc == (int)GemEnum.eTableLoc.N1)
            {
                Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Dress_Name[0] = sMatId;
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL1_ID), eSVID.MATL1_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Dress_Name[0]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL2_ID), eSVID.MATL2_ID.ToString(), "");
            }
            else if (nLoc == (int)GemEnum.eTableLoc.N2)
            {
                Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Dress_Name[1] = sMatId;
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL1_ID), eSVID.MATL1_ID.ToString(), "");
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL2_ID), eSVID.MATL2_ID.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Dress_Name[1]);
            }
            SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.MATL_Loc), eSVID.MATL_Loc.ToString(), sToolLoc);

            SendEventReport(GemEnum.eCEID.Material_Verify_Request);

            if (Data.SecsGem_Data.nRemote_Flag == Convert.ToInt32(GemEnum.eControlStatus.Local)
                || gemConfig.UseMatVerification == false)
            {// 20200718 Local Mode 사용

                Local_OnS2F41_Set(RCMD.sRCMD_MAT_VERIFICATION, sToolLoc, sMatId);
            }
        }
        /// <summary>
        /// CEID 999701    Tool Verify Request (Wheel)
        /// </summary>
        /// <param name="sToolId"></param>
        /// <param name="nLoc"></param>
        public void OnToolVerifyRequest(string sToolId, uint nLoc)
        {
            string sToolLoc = "";

            //if (!Data.Opt.bSecsUse) return; //191031 ksg :

            Data.SecsGem_Data.nChk_WhlChangeState = EToolChangeState.NONE;

            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("OnToolVerifyRequest({0},{1},{2},{3})", sToolId, Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[0], Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[1], nLoc));
            sToolLoc = nLoc.ToString();
            Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Tool_Name[0] = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Tool_Name[1] = sToolId; // [0]=Left, [1]=Right

            if (nLoc == (int)GemEnum.eTableLoc.N1)
            {
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Sg1_ID),       eSVID.Tool_Sg1_ID.ToString(),       Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Tool_Name[0]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Sg2_ID),       eSVID.Tool_Sg2_ID.ToString(),       "");
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_L_Serial_Num), eSVID.Tool_L_Serial_Num.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[0]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Loc),          eSVID.Tool_Loc.ToString(),          sToolLoc);
            }
            else if (nLoc == (int)GemEnum.eTableLoc.N2)
            {
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Sg1_ID),       eSVID.Tool_Sg1_ID.ToString(),       "");
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Sg2_ID),       eSVID.Tool_Sg2_ID.ToString(),       Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Tool_Name[1]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_R_Serial_Num), eSVID.Tool_R_Serial_Num.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[1]);
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_Loc),          eSVID.Tool_Loc.ToString(),          sToolLoc);
                //Data.LotInfo.sRTool_Serial_Num = Data.Gem_Strip_Data[0,0].sCurr_Tool_Serial_Num[1];
            }

            SendEventReport(GemEnum.eCEID.Tool_Verify_Request);

            if (Data.SecsGem_Data.nRemote_Flag == Convert.ToInt32(GemEnum.eControlStatus.Local)
                || gemConfig.UseMatVerification == false)
            {// 20200718 Local Mode 사용
                Local_OnS2F41_Set(RCMD.sRCMD_TOOL_VERIFICATION, sToolLoc, sToolId);
            }
        }

        public void ToolSerial_Number_Set(string sSerial_Num, uint nLoc)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("00_OnToolSerial_Number_Set({0},{1})", nLoc, sSerial_Num));

            if (nLoc == (int)GemEnum.eTableLoc.N1)
            {
                Data.LotInfo.sLTool_Serial_Num = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[0] = sSerial_Num;
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_L_Serial_Num), eSVID.Tool_L_Serial_Num.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[0]);
            }
            else
            {
                Data.LotInfo.sRTool_Serial_Num = Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[1] = sSerial_Num;
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_R_Serial_Num), eSVID.Tool_R_Serial_Num.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[1]);
            }
        }

        public void ToolSerial_Number_Set(uint nLoc)
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("01_OnToolSerial_Number_Set({0}, {1},{2})", nLoc, Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[0], Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[1]));

            if (nLoc == (int)GemEnum.eTableLoc.N1)
            {
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_L_Serial_Num), eSVID.Tool_L_Serial_Num.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[0]);
            }
            else
            {
                SetSVIDValue(Convert.ToInt32(GemEnum.eSVID.Tool_R_Serial_Num), eSVID.Tool_R_Serial_Num.ToString(), Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sCurr_Tool_Serial_Num[1]);
            }
        }
        #endregion Mat(Wheel)/Tool(Dresser) Event

        #region Wheel Dresser 두께 SVID Set
        #region Wheel 두께 Data SecsGEM 에 값 Save
        public void Wheel_Dress_Data_Set()
        {
            // Measure Wheel Before Data
            Measure_Wheel_Dress_Data_Set(0, 0, 0);// Left/Right ,0-Wheel(1-Dress), 0-Before Data(1-After)
                                                  // Measure Wheel After Data
            Measure_Wheel_Dress_Data_Set(0, 0, 1);// Left/Right ,0-Wheel(1-Dress), 0-Before Data(1-After)
                                                  // Measure Wheel Before Data
            Measure_Wheel_Dress_Data_Set(1, 0, 0);// Left/Right ,0-Wheel(1-Dress), 0-Before Data(1-After)
                                                  // Measure Wheel After Data
            Measure_Wheel_Dress_Data_Set(1, 0, 1);// Left/Right ,0-Wheel(1-Dress), 0-Before Data(1-After)
                                                  // Measure Dress Before Data
            Measure_Wheel_Dress_Data_Set(0, 1, 0);// Left/Right ,0-Wheel(1-Dress), 0-Before Data(1-After)
                                                  // Measure Dress After Data
            Measure_Wheel_Dress_Data_Set(0, 1, 1);// Left/Right ,0-Wheel(1-Dress), 0-Before Data(1-After)
                                                  // Measure Dress Before Data
            Measure_Wheel_Dress_Data_Set(1, 1, 0);// Left/Right ,0-Wheel(1-Dress), 0-Before Data(1-After)
                                                  // Measure Dress After Data
            Measure_Wheel_Dress_Data_Set(1, 1, 1);// Left/Right ,0-Wheel(1-Dress), 0-Before Data(1-After)

        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="nWay"></param>
        /// <param name="nSel"></param> 0 - Wheel, 1 - Dress
        /// <param name="nWhen"></param> 0- Before, 1 - After
        /// <param name="fData"></param>
        public void Measure_Wheel_Dress_Data_Set(int nWay, int nSel, int nWhen)
        {
            if (nWay == 0/*(int)EWay.L*/)// Left : 0
            {
                if (nSel == 0)
                {// Wheel Before (0), After (1)
                    Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Left_Thick[nWhen, 0] = /*WhlManager.Info[0].TipRaw[0] +*/ 0.0005;// Left Wheel Data                    
                    Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Left_Thick[nWhen, 1] = /*WhlManager.Info[0].TipRaw[1] +*/ 0.0005;// Left Wheel Data
                    Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Left_Thick[nWhen, 2] = /*WhlManager.Info[0].TipRaw[2] +*/ 0.0005;// Left Wheel Data

                    if (nWhen == 0)
                        Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Left_Thick[nWhen, 3] = /*WhlManager.Info[0].TipMax_Old +*/ 0.0005; // Left Wheel Max Data
                    else
                        Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Left_Thick[nWhen, 3] = /*WhlManager.Info[0].TipMax +*/ 0.0005;// Left Wheel Max Data

                    Wheel_Left_Thickness_Data_Set();
                }
                else
                {// Dress
                    // 0 ~ 2 는 Empty , Dress 는 한번 측정 하니까
                    if (nWhen == 0)
                        Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Dress_Left_Thick[nWhen, 3] = /*Data.DrsBf[0] +*/ 0.0005;// Left Dress Max Data
                    else
                        Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Dress_Left_Thick[nWhen, 3] = /*Data.DrsAf[0] +*/ 0.0005;// Left Dress Max Data

                    Dress_Left_Thickness_Data_Set();
                }
            }
            else //Right
            {
                if (nSel == 0)
                {// Wheel
                    Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Right_Thick[nWhen, 0] = /*WhlManager.Info[1].TipRaw[0] +*/ 0.0005;// Right Wheel Data
                    Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Right_Thick[nWhen, 1] = /*WhlManager.Info[1].TipRaw[1] +*/ 0.0005;// Right Wheel Data
                    Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Right_Thick[nWhen, 2] = /*WhlManager.Info[1].TipRaw[2] +*/ 0.0005;// Right Wheel Data

                    if (nWhen == 0)
                        Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Right_Thick[nWhen, 3] = /*WhlManager.Info[1].TipMax_Old +*/ 0.0005;// Right Wheel Max Data
                    else
                        Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Right_Thick[nWhen, 3] = /*WhlManager.Info[1].TipMax +*/ 0.0005;// Right Wheel Max Data

                    Wheel_Right_Thickness_Data_Set();
                }
                else
                {// Dress
                    // 0 ~ 2 는 Empty , Dress 는 한번 측정 하니까
                    if (nWhen == 0)
                        Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Dress_Right_Thick[nWhen, 3] = /*Data.DrsBf[1] +*/ 0.0005;// Right Dress Max Data
                    else
                        Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Dress_Right_Thick[nWhen, 3] = /*Data.DrsAf[1] +*/ 0.0005;// Right Dress Max Data

                    Dress_Right_Thickness_Data_Set();
                }
            }
        }
        #endregion

        #region //-- Wheel Left 두께 함수 20200731
        private void Wheel_Left_Thickness_Data_Set()
        {
            int i = 0;

            List<string> pBThickList = new List<string>();
            List<string> pAThickList = new List<string>();

            for (i = 0; i < 4; i++)// Measure 측정 갯수 확인 필요
            {
                pBThickList.Add(Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Left_Thick[0, i].ToString("0.000"));
            }

            for (i = 0; i < 4; i++)// Measure 측정 갯수 확인 필요
            {
                pAThickList.Add(Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Left_Thick[1, i].ToString("0.000"));
            }

            ThicknessData(Convert.ToInt32(GemEnum.eSVID.WHEEL_L_THICKNESS), pBThickList, pAThickList);
        }
        #endregion

        #region//-- Wheel Right 두께 함수 20200731
        public void Wheel_Right_Thickness_Data_Set()
        {
            int i = 0;

            List<string> pBThickList = new List<string>();
            List<string> pAThickList = new List<string>();

            for (i = 0; i < 4; i++)// Measure 측정 갯수 확인 필요
            {
                pBThickList.Add(Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Right_Thick[0, i].ToString("0.000"));
            }

            for (i = 0; i < 4; i++)// Measure 측정 갯수 확인 필요
            {
                pAThickList.Add(Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Wheel_Right_Thick[1, i].ToString("0.000"));
            }

            ThicknessData(Convert.ToInt32(GemEnum.eSVID.WHEEL_R_THICKNESS), pBThickList, pAThickList);
        }
        #endregion//--

        #region//-- Dress Left 두께  함수 20200731
        private void Dress_Left_Thickness_Data_Set()
        {
            int i = 0;

            List<string> pBThickList = new List<string>();
            List<string> pAThickList = new List<string>();

            for (i = 0; i < 4; i++)// Measure 측정 갯수 확인 필요
            {
                pBThickList.Add(Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Dress_Left_Thick[0, i].ToString("0.000"));
            }

            for (i = 0; i < 4; i++)// Measure 측정 갯수 확인 필요
            {
                pAThickList.Add(Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Dress_Left_Thick[1, i].ToString("0.000"));
            }

            ThicknessData(Convert.ToInt32(GemEnum.eSVID.DRESS_L_THICKNESS), pBThickList, pAThickList);
        }
        #endregion//--

        #region//-- Dress Right 두께  함수 20200731
        private void Dress_Right_Thickness_Data_Set()
        {
            int i = 0;

            List<string> pBThickList = new List<string>();
            List<string> pAThickList = new List<string>();

            for (i = 0; i < 4; i++)// Measure 측정 갯수 확인 필요
            {
                pBThickList.Add(Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Dress_Right_Thick[0, i].ToString("0.000"));
            }

            for (i = 0; i < 4; i++)// Measure 측정 갯수 확인 필요
            {
                pAThickList.Add(Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].fMeasure_Dress_Right_Thick[1, i].ToString("0.000"));
            }

            ThicknessData(Convert.ToInt32(GemEnum.eSVID.DRESS_R_THICKNESS), pBThickList, pAThickList);
        }
        #endregion//--
        #endregion Wheel Dresser 두께 SVID Set

        #region ETC (LogIn / LogOut)
        /// <summary>
        /// CEID 281    Operator login
        /// </summary>
        public void OnLogIn(string OperId)
        {
            //if (CLicense.isSGEM != true) return;

            if (loginStatus == false)
            {
                loginStatus = true;
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"OnLogIn : {OperId}");
                SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.OperatorId), eBSVID.OperatorId.ToString(), OperId);

                //SendEventReport(GemEnum.eBCEID.Operator_LogIn);
            }
        }
        #endregion ETC (LogIn / LogOut)
        /// <summary>
        /// CEID 282    Operator logout
        /// </summary>
        public void OnLogOut()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, $"OnLogOut");
            loginStatus = false;
            //SendEventReport(GemEnum.eBCEID.Operator_LogOut);
            // OperId 초기화
            SetSVIDValue(Convert.ToInt32(GemEnum.eBSVID.OperatorId), eBSVID.OperatorId.ToString(), "");
        }

        #endregion  CEID Event - function

        /// <summary>
        /// 신규Lot투입시 변수 초기화
        /// </summary>
        public void SecLotOpen(string LotName, uint TotalNum, string devName)
        {
            Data.LotInfo.sLotName = LotName;
            //Data.LotInfo.sToolId     = txt_LToolId.Text       ;  //190410 ksg : ASE secs/gem 용
            //Data.LotInfo.iTotalMgz = cmb_Cnt.SelectedIndex + 1;
            //if (txt_StripCount.Text == "") txt_StripCount.Text = "1";

            // 2021.03.09 SungTae : Local Mode 관련 조건 추가
            if (Data.SecsGem_Data.nRemote_Flag != Convert.ToInt32(GemEnum.eControlStatus.Local))
            {
                Data.LotInfo.iTotalStrip = Convert.ToInt32(TotalNum); //koo : Qorvo Lot Rework
            }

            Data.LotInfo.bLotOpen = true;
            Data.LotInfo.bLotEnd = false;
            //Data.LotInfo.iTInCnt = 1;
            //Data.LotInfo.iTOutCnt = 0;

            //Data.LotInfo.i18PMeasuredCount = 0; //200712 jhc : 18 포인트 측정 (ASE-KR VOC)
            //Data.bWhlDrsLimitAlarmSkip = false; //200730 jhc : Wheel/Dresser Limit Alaram 보류용 (ASE-Kr VOC) - Lot 초기화 시 Wheel/Dresser Limit Alarm 보류 해제

            //Data.bLotEndShow = false;
            //Data.bLotEndMsgShow = false;  //190521 ksg :

            // 201113 jym : SECS/GEM 사용시 여기서 시작시간을 지워버려서 문제가 발생
            //              섹잼 사용시에는 시작시간은 이미 저장 되었기에 여기서 초기화를 다시하면 안됨
            //Data.SpcInfo.sStartTime = "";
            //Data.SpcInfo.sEndTime = "";
            //Data.SpcInfo.sIdleTime = "";
            //Data.SpcInfo.sJamTime = "";
            //Data.SpcInfo.sRunTime = "";
            //Data.SpcInfo.sTotalTime = "";
            //Data.swLotTotal.Reset();
            //Data.bLotTotalReset = true;
            //Data.swLotIdle.Reset();
            //Data.bLotIdleReset = true;
            //Data.swLotJam.Reset();
            //Data.bLotJamReset = true;

            //lotinfo 데이터 입력
            //Data.SpcInfo.sLotName = Data.LotInfo.sLotName;
            //Data.SpcInfo.sDevice = devName;
            //Data.SpcInfo.sWhlSerial_L = Data.Whls[0].sWhlName;
            //Data.SpcInfo.sWhlSerial_R = Data.Whls[1].sWhlName;
            //CSq_OfL.It.m_GetQcWorkEnd = false; //190408 ksg : Qc
            ////CTcpIp.It.bResultGood = false; //190408 ksg : Qc
            ////CTcpIp.It.bResultFail = false; //190408 ksg : Qc
            //CQcVisionCom.rcvQCReadyQueryGOOD = CQcVisionCom.rcvQCReadyQueryNG = false;
            //if (!CSQ_Main.It.bSetUpStripStatus)//210714 pjh : Auto Load Stop 인터락 추가. Auto load stop 및 Set up strip 진행 시에는 초기화 시키지 않음.
            //{ CSQ_Main.It.m_bPause = false; }//190506 ksg :

            //Data.bSecLotOpen = true;
        }

        public void MakeZeroList()
        {
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("Lot End 시에 각 LIST SVID의 Carrier List를 초기화 함."));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Validate));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Started));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Complete));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Carrier_List_Reject));

            mgem.CloseMsg(      Convert.ToInt32(GemEnum.eSVID.Current_Lot_List));
            mgem.OpenListItem(  Convert.ToInt32(GemEnum.eSVID.Current_Lot_List));
            mgem.CloseListItem( Convert.ToInt32(GemEnum.eSVID.Current_Lot_List));
        }

        #region TEST용
        #region Recipe 변경 부분
        /// <summary>
        /// Test용 Device 생성시
        /// </summary>
        public void Device_Add()
        {
            string sPPID = string.Empty;
            string sPath = string.Empty;
            //tDev tRcp;
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Device_Add()");

            //using (frmTxt mForm = new frmTxt("생성할 디바이스의 이름을 지정해 주세요."))
            //{
            //    if (mForm.ShowDialog() == DialogResult.OK)
            //    {
            //        if (mForm.Val == string.Empty)
            //        {
            //            CMsg.Show(eMsg.Error, "에러", "생성할 디바이스 이름이 지정되지 않았습니다. 생성할 디바이스 이름을 지정해 주세요.");
            //            return;
            //        }
            //        sPPID = mForm.Val;
            //        if (!Directory.Exists(GV.PATH_DEVICE + "GEM"))
            //        {
            //            Directory.CreateDirectory(GV.PATH_DEVICE + "GEM");
            //        }
            //        sPath = string.Format("{0}GEM\\{1}.dev", GV.PATH_DEVICE, sPPID);

            //        if (File.Exists(sPath))
            //        {
            //            CMsg.Show(eMsg.Error, "에러", "같은 이름의 디바이스가 있습니다.");
            //            return;
            //        }

            //        CDev.It.InitDev(out tRcp);
            //        tRcp.sName = sPPID;
            //        CDev.It.Save(sPath, ref tRcp);

            //        if (sPPID != string.Empty)
            //        { Set_PPIDCreated(sPPID); }
            //    }
            //}
        }
        /// <summary>
        /// Test용 Device 삭제시
        /// </summary>
        public void Device_Del()
        {
            //string sPPID = string.Empty;
            //string sPath = string.Empty;
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "Device_Del()");

            //using (frmTxt mForm = new frmTxt("삭제할 디바이스의 이름을 지정해 주세요."))
            //{
            //    if (mForm.ShowDialog() == DialogResult.OK)
            //    {
            //        if (mForm.Val == string.Empty)
            //        {
            //            CMsg.Show(eMsg.Error, "에러", "삭제할 디바이스 이름이 지정되지 않았습니다. 삭제할 디바이스 이름을 지정해 주세요.");
            //            return;
            //        }

            //        sPPID = mForm.Val;
            //        sPath = string.Format("{0}GEM\\{1}.dev", GV.PATH_DEVICE, sPPID);

            //        if (!File.Exists(sPath))
            //        {
            //            CMsg.Show(eMsg.Error, "에러", "같은 이름의 디바이스가 없습니다.");
            //            return;
            //        }

            //        if (CMsg.Show(eMsg.Warning, "주의", sPPID + " 디바이스 파일을 삭제하시겠습니까?") == DialogResult.Cancel) { return; }

            //        FileSystem.DeleteFile(sPath);

            //        if (sPPID != string.Empty)
            //        { Set_PPIDDeleted(sPPID); }
            //    }
            //}
        }
        #endregion  Recipe 변경 부분

        /// <summary>
        /// TEST용 관리용 CarrierList 전체 클리어
        /// </summary>
        public void Clear_CarrierList()
        {
            gemData.m_pHostLot.ClearCarrier();
            gemData.m_pLotInfoList.ClearLotInfo();
            gemData.m_pValidCarrierList.ClearCarrier();
            gemData.m_pStartCarrierList.ClearCarrier();
            gemData.m_pMgzGoodCarrierList.ClearCarrier();
            gemData.m_pMgzNGCarrierList.ClearCarrier();
            gemData.m_pEndedCarrierList.ClearCarrier();
            gemData.m_pReadCarrierList.ClearCarrier();
            gemData.m_pRejectCarrierList.ClearCarrier();
            gemData.m_unloadedStripList.Clear();
            gemData.m_sReadLot_T = string.Empty;
        }

        /// <summary>
        /// TEST용 Lot Verified 메뉴얼 요청시 사용
        /// </summary>
        public void LOT_Verified()
        {
            Make_SVID(Convert.ToInt32(GemEnum.eSVID.Carrier_List_Read));
            //------------------------------------------------------------------------------------------------------
            SendEventReport(GemEnum.eCEID.Lot_Verified);
            LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "LOT_Verified()");
        }
        #endregion

        public void AddEvtQueue(GemEnum.eEventId code, object obj)
        {
            if (Data.SecsGem_Data.qEvtQueue == null) return;

            lock (Data.SecsGem_Data.qEvtQueue)
            {
                EvtDataObject oEvt = new EvtDataObject();
                // oEvt.EqID = this.EqID;
                // oEvt.EqEventCode = code;
                oEvt.EventName = code;
                oEvt.AdditionalInfo = obj;
                Data.SecsGem_Data.qEvtQueue.Enqueue(oEvt);
            }
        }

        public void OnCreate_SLTFile(SLTFileInfo fileInfo)
        {
            string textFile = "";
            try
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, "OnCreate_SLTFile()");

                if (!Directory.Exists(FTPSetting.strLocal_Path))
                {
                    Directory.CreateDirectory(FTPSetting.strLocal_Path);
                }

                StringBuilder sb = new StringBuilder();

                sb.AppendLine("Strip Information Summary Report");
                sb.AppendLine("");
                sb.AppendLine("");
                sb.AppendLine(string.Format("Lot_No:{0}", fileInfo.Lot_No));
                sb.AppendLine(string.Format("Dcc:{0}", fileInfo.DCC));
                sb.AppendLine(string.Format("Operation_Code:{0}", fileInfo.Operation_Code));
                sb.AppendLine(string.Format("Strip_ID:{0}", fileInfo.Strip_ID));
                sb.AppendLine(string.Format("Strip_GUID:{0}", fileInfo.Strip_GUID));
                sb.AppendLine(string.Format("Strip_In_DateTime:{0}", fileInfo.Strip_In_DateTime));
                sb.AppendLine(string.Format("Strip_Out_DateTime:{0}", fileInfo.Strip_Out_DateTime));
                sb.AppendLine(string.Format("Wheel_ID:{0}", fileInfo.Wheel_ID));
                sb.AppendLine(string.Format("Chuck_Table:{0}", fileInfo.Chuck_Table));
                sb.AppendLine(string.Format("Position:{0}", fileInfo.Position));
                sb.AppendLine(string.Format("First_Measure_Result:{0}", fileInfo.First_Measure_Result));
                sb.AppendLine(string.Format("Final_Measure_Result:{0}", fileInfo.Final_Measure_Result));

                textFile = FTPSetting.strLocal_Path + string.Format("\\{0}_{1}.pgd", fileInfo.Strip_ID, DateTime.Now.ToString("yyyyMMddHHmmss"));

                StreamWriter textWrite = File.CreateText(textFile); //생성
                textWrite.WriteLine(sb); //쓰기
                textWrite.Dispose();

                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("SLT FILE CREATE SUSSESS : {0}", textFile));

                //if (CVAR.fTPUploader.ConnectionState != 0)
                {
                    string msg = string.Format("SLT연결 설정파일 확인필요! SLT서버 연결안됨!");
                    ShowTerminalmessage(msg);
                }
            }
            catch (Exception ex)
            {
                LogManager.Instance.Log(ELogType.SECSGEM, ELogLevel.INFO, string.Format("SLT FILE CREATE FAIL : {0}", textFile));
            }

        }

        public double _checkUnitConvert(string unit)
        {
            double cunit = 0;
            double.TryParse(unit, out cunit);

            if (gemConfig.UseMillimeter)
            {
                cunit = cunit * 0.001;
            }

            return cunit;
        }

        public double _checkUnitConvert(double unit)
        {
            double cunit = unit;

            if (gemConfig.UseMillimeter)
            {
                cunit = unit * 1000;
            }
            return cunit;
        }
    }


}

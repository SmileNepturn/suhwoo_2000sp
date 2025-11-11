using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using static SW25.CLotManager;
using static SW25.GemEnum;


namespace SW25
{
    public partial class FormGEM : Form
    {
        public CSecsGem cSecsGem;
        public FormGEM(CSecsGem _cSecsGem)
        {
            InitializeComponent();
            cSecsGem = _cSecsGem;
            pnl_SLTConfig.Visible = false;

            this.Shown += (s, e) =>
            {
                init();  // 폼이 사용자에게 보인 직후 실행}

                BeginInvoke(new Action(() => this.ActiveControl = null));

                ApplyGemTheme();
            };

            if (Data.IsVirtual == false)
            {
                tabControl.TabPages.Remove(tab_Tester);
            }

        }
        private void FormGEM_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            this.Visible = false;
            this.Hide();

        }
        public void init()
        {
            Update_Timer.Start();
            foreach (int alid in cSecsGem.alarmList)
            {
                cboALID.Items.Add(alid);
            }

            InitConfigurationUI();
        }
        /// <summary>
        /// Form 안의 모든 버튼에 Flat 스타일과 색상 적용
        /// </summary>
        private void ApplyFlatStyleToButtons(Control parent)
        {
            foreach (Control ctrl in parent.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;

                    // 기본 색상
                    btn.BackColor = Color.FromArgb(224, 224, 224);
                    btn.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

                    // Hover 색상
                    btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(100, 181, 246);
                }

                // 패널, 그룹박스 안에 있는 버튼도 처리
                if (ctrl.HasChildren)
                    ApplyFlatStyleToButtons(ctrl);
            }
        }

        /// <summary>
        /// Configuration설정 UI에 표시
        /// </summary>
        public void InitConfigurationUI()
        {
            txtHSMS_Port.Text = cSecsGem.ECV.m_nPort.ToString();
            txtHSMS_DID.Text = cSecsGem.ECV.m_nDeviceID.ToString();
            txtHSMS_LT.Text = cSecsGem.ECV.m_nLinkTestInterval.ToString();
            txtHSMS_CRT.Text = cSecsGem.ECV.m_nCommReqeustTimeout.ToString();
            txtHSMS_T3.Text = cSecsGem.ECV.m_nT3.ToString();
            txtHSMS_T5.Text = cSecsGem.ECV.m_nT5.ToString();
            txtHSMS_T6.Text = cSecsGem.ECV.m_nT6.ToString();
            txtHSMS_T7.Text = cSecsGem.ECV.m_nT7.ToString();
            txtHSMS_T8.Text = cSecsGem.ECV.m_nT8.ToString();

            //if (CLicense.isCreateSLTFile)
            //{
            //    txtFTP_IP.Text = cSecsGem.FTPSetting.strIP;
            //    txtFTP_ID.Text = cSecsGem.FTPSetting.strID;
            //    txtFTP_Password.Text = cSecsGem.FTPSetting.strPassWord;
            //    txtFTP_PortNo.Text = cSecsGem.FTPSetting.iPortNo.ToString();
            //    txtFTP_FTP_Path.Text = cSecsGem.FTPSetting.strFTP_Path;
            //    txtFTP_Local_Path.Text = cSecsGem.FTPSetting.strLocal_Path;
            //    txtFTP_Backup_Path.Text = cSecsGem.FTPSetting.strLocal_Backup_Path;
            //    txtFTP_StorageDate.Text = cSecsGem.FTPSetting.iBackupStorageDate.ToString();
            //    txtFTP_SpoolingDate.Text = cSecsGem.FTPSetting.iSpoolingDay.ToString();
            //    txtFTP_UploadInterval.Text = cSecsGem.FTPSetting.iUploadInterval.ToString();
            //}
        }
        /// <summary>
        /// Queue Dequeue
        /// </summary>
        public EvtDataObject GetEvtQueue()
        {
            EvtDataObject obj = null;
            lock (Data.SecsGem_Data.qEvtQueue)
            {
                if (Data.SecsGem_Data.qEvtQueue.Count > 0)
                {
                    obj = (EvtDataObject)Data.SecsGem_Data.qEvtQueue.Dequeue();
                }
            }

            return obj;
        }
        /// <summary>
        /// Main View에서 화면 호출
        /// </summary>
        public void Display()
        {
            //            if (this == null) return;
            if (grv_Terminal.InvokeRequired)
            {
                Invoke((MethodInvoker)delegate ()
                {
                    //Console.WriteLine("---- a0");
                    Display();
                });

            }
            else
            {
                //Console.WriteLine("---- a1");
                Button_Display();                   // 화면에 폼을 표시해주기 전에 버튼의 속성들을 설정해 준다.
                Show();

                BeginInvoke(new Action(() => this.ActiveControl = null));

            }
        }
        /// <summary>
        /// S2F15W 받은 ECID UI 표시
        /// </summary>
        public void RefreshECID()
        {
            if (this.InvokeRequired)
            {
                this.Invoke((MethodInvoker)(() =>
                {
                    txtHSMS_Port.Text = cSecsGem.ECV.m_nPort.ToString();
                    txtHSMS_DID.Text = cSecsGem.ECV.m_nDeviceID.ToString();
                    txtHSMS_LT.Text = cSecsGem.ECV.m_nLinkTestInterval.ToString();
                    txtHSMS_CRT.Text = cSecsGem.ECV.m_nCommReqeustTimeout.ToString();
                    txtHSMS_T3.Text = cSecsGem.ECV.m_nT3.ToString();
                    txtHSMS_T5.Text = cSecsGem.ECV.m_nT5.ToString();
                    txtHSMS_T6.Text = cSecsGem.ECV.m_nT6.ToString();
                    txtHSMS_T7.Text = cSecsGem.ECV.m_nT7.ToString();
                    txtHSMS_T8.Text = cSecsGem.ECV.m_nT8.ToString();
                }));
            }
            else
            {
                txtHSMS_Port.Text = cSecsGem.ECV.m_nPort.ToString();
                txtHSMS_DID.Text = cSecsGem.ECV.m_nDeviceID.ToString();
                txtHSMS_LT.Text = cSecsGem.ECV.m_nLinkTestInterval.ToString();
                txtHSMS_CRT.Text = cSecsGem.ECV.m_nCommReqeustTimeout.ToString();
                txtHSMS_T3.Text = cSecsGem.ECV.m_nT3.ToString();
                txtHSMS_T5.Text = cSecsGem.ECV.m_nT5.ToString();
                txtHSMS_T6.Text = cSecsGem.ECV.m_nT6.ToString();
                txtHSMS_T7.Text = cSecsGem.ECV.m_nT7.ToString();
                txtHSMS_T8.Text = cSecsGem.ECV.m_nT8.ToString();
            }
        }
        /// <summary>
        /// Main View에서 화면 호출
        /// </summary>
        public void Display_Hide()
        {
            if (grv_Terminal.InvokeRequired)
            {
                Invoke((MethodInvoker)delegate ()
                {
                    //Console.WriteLine("---- a2");
                    Display_Hide();
                });
            }
            else
            {
                //Console.WriteLine("---- a3");
                Hide();
            }
        }
        private void Update_Timer_Tick(object sender, EventArgs e)
        {

            //int nmsg_Cnt = Data.SecsGem_Data.qTerminal_Msg.Count;
            //for (int i = 0; i < nmsg_Cnt; i++)
            //{
            //    AddString(Data.SecsGem_Data.qTerminal_Msg.Dequeue());
            //}
            //nmsg_Cnt = Data.SecsGem_Data.qTerminal_Log.Count;
            //for (int i = 0; i < nmsg_Cnt; i++)
            //{
            //    Log_Display(Data.SecsGem_Data.qTerminal_Log.Dequeue());

            //}

            /*
            EvtDataObject obj = GetEvtQueue();
            Event(obj);

            Button_Display();

            if (Data.Lev == ELv.Master)
            {
                pnl_Licence.Visible = true;
                btn_Save.Visible = true;
            }
            else
            {
                pnl_Licence.Visible = false;
                btn_Save.Visible = false;
            }


            lblLic_SecsgemUse.Text = CLicense.isSGEM.ToString();
            lblLic_UseSLTFile.Text = CLicense.isCreateSLTFile.ToString();
            lblLic_StandVer.Text = ((SecsGemVer)CLicense.secsGemVer).ToString();
            lblOp_UseMillimeter.Text = cSecsGem.gemConfig.UseMillimeter.ToString();
            lblOp_useRecipeFolder.Text = cSecsGem.gemConfig.UseRecipeFolder.ToString();
            lblOp_useMatVerify.Text = cSecsGem.gemConfig.UseMatVerification.ToString();
            */
            //ShowGrid(Data.m_pHostLOT);

            var sw = Stopwatch.StartNew();
            const int TIME_BUDGET_MS = 10;
            const int MAX_ITEMS = 64;

            EvtDataObject obj;
            int processed = 0;
            while (processed < MAX_ITEMS && sw.ElapsedMilliseconds < TIME_BUDGET_MS && (obj = GetEvtQueue()) != null)
            {
                Event(obj);
                processed++;
            }

            // UI 갱신: 값이 바뀔 때에만 반영
            bool isMaster = (Data.Level == ELevel.MASTER);
            if (pnl_Licence.Visible != isMaster) pnl_Licence.Visible = isMaster;
            if (btn_Save.Visible != isMaster) btn_Save.Visible = isMaster;

            string s1 = ""/*CLicense.isSGEM.ToString()*/;
            if (!string.Equals(lblLic_SecsgemUse.Text, s1)) lblLic_SecsgemUse.Text = s1;

            string s2 = ""/*CLicense.isCreateSLTFile.ToString()*/;
            if (!string.Equals(lblLic_UseSLTFile.Text, s2)) lblLic_UseSLTFile.Text = s2;

            string s3 = ""/*((SecsGemVer)CLicense.secsGemVer).ToString()*/;
            if (!string.Equals(lblLic_StandVer.Text, s3)) lblLic_StandVer.Text = s3;

            string s4 = cSecsGem.gemConfig.UseMillimeter.ToString();
            if (!string.Equals(lblOp_UseMillimeter.Text, s4)) lblOp_UseMillimeter.Text = s4;

            string s5 = cSecsGem.gemConfig.UseRecipeFolder.ToString();
            if (!string.Equals(lblOp_useRecipeFolder.Text, s5)) lblOp_useRecipeFolder.Text = s5;

            string s6 = cSecsGem.gemConfig.UseMatVerification.ToString();
            if (!string.Equals(lblOp_useMatVerify.Text, s6)) lblOp_useMatVerify.Text = s6;
        }
        /// <summary>
        /// Queue의 Event별 화면처리
        /// </summary>
        private void Event(EvtDataObject obj)
        {
            if (obj != null)
            {
                switch (obj.EventName)
                {
                    case eEventId.TerminalMessage:
                        { //TerminalMessage추가
                            AddString((string)obj.AdditionalInfo);
                        }
                        break;
                    //case eEventId.HostLog:
                    //    { // Log창 추가
                    //        HostLog_Display((string)obj.AdditionalInfo);
                    //    }
                    //    break;
                    case eEventId.EqLog:
                        {
                            EqLog_Display((string)obj.AdditionalInfo);
                        }
                        break;
                    case eEventId.Communication:
                        {
                            if (obj.AdditionalInfo.Equals("Communicating"))
                            {
                                lblComm_Status.Text = GemEnum.eCommunication.Communicating.ToString();
                                lblComm_Status.BackColor = GEM.clrA_WRC[Convert.ToInt32(GemEnum.eCommunication.Communicating)];
                            }
                            else
                            {
                                lblComm_Status.Text = GemEnum.eCommunication.NotCommunicating.ToString();
                                lblComm_Status.BackColor = GEM.clrA_WRC[Convert.ToInt32(GemEnum.eCommunication.NotCommunicating)];
                            }

                        }
                        break;
                    case eEventId.Connection:
                        { // SecsGem 연결 상태
                            lbl_Connection.Text = (string)obj.AdditionalInfo;
                            //lblConn_Status.Text = (string)obj.AdditionalInfo;

                            
                            SetStatusLabel(lblConn_Status, (string)obj.AdditionalInfo);

                            if (obj.AdditionalInfo.Equals("Disconnected"))
                            {
                                lblConn_Status.BackColor = GEM.clrA_RC[Convert.ToInt32(GemEnum.eConnection.Disconnected)];
                                lbl_Connection.ForeColor = GEM.clrA_RB[Convert.ToInt32(GemEnum.eConnection.Disconnected)];
                                UpdateButtonState("Stop");
                                Globals.nGem_ConnStatus = 2;
                            }
                            else
                            {
                                lblConn_Status.BackColor = GEM.clrA_RC[Convert.ToInt32(GemEnum.eConnection.Connected)];
                                lbl_Connection.ForeColor = GEM.clrA_RB[Convert.ToInt32(GemEnum.eConnection.Connected)];
                                UpdateButtonState("Start");
                                Globals.nGem_ConnStatus = 1;
                            }
                        }
                        break;
                    case eEventId.EqControlState:
                        { // Host Connection Status Offline / Local / Remote
                            lbl_ControlStatus.Text = (string)obj.AdditionalInfo;
                            lblCont_Status.Text = (string)obj.AdditionalInfo;
                            if (obj.AdditionalInfo.Equals("Remote"))
                            {
                                GoRemote();
                                Globals.nGem_ControlStatus = 1;
                            }
                            else if (obj.AdditionalInfo.Equals("Local"))
                            {
                                GoLocal();
                                Globals.nGem_ControlStatus = 2;
                            }
                            else
                            {
                                GoOffline();
                                Globals.nGem_ControlStatus = 3;
                            }
                        }
                        break;
                    case eEventId.LotManager:
                        { // Carrier List 처리
                            ShowGrid((ManagerCarrier)obj.AdditionalInfo);
                        }
                        break;

                        //case "Event":
                        //    {// CarrierList처리
                        //       
                        //    }
                        //    break;
                }
            }

        }
        /// <summary>
        /// Lot화면 GrideView 그리기
        /// </summary>
        public void ShowGrid(ManagerCarrier pMLOT)
        {
            int iCnt = 0;
            if (dgv_CarrierList.InvokeRequired)
            {

                Invoke((MethodInvoker)delegate ()
                {
                    ShowGrid(pMLOT);
                });
            }
            else
            {
                if (pMLOT == null) return;
                // 2021.03.04 SungTae : Lot 수량이 0으로 Grid를 그릴 때 Hang-up 발생하여 조건 추가(LOCAL MODE일 경우)
                if ((int)pMLOT.Count < 0) return;
                if ((int)pMLOT.Count == 0)
                {
                    dgv_CarrierList.Rows.Clear();
                    return;
                }

                string[] stitle = new string[4];
                iCnt = (int)pMLOT.Count;

                dgv_CarrierList.RowCount = iCnt;

                //iCnt = 10;

                for (int i = 0; i < iCnt; i++)
                {

                    int iNumber = i;
                    int iStatus = 0;
                    string[] sdata = new string[4];
                    sdata[0] = (iNumber + 1).ToString();
                    sdata[1] = pMLOT.GetLotID(i);
                    sdata[2] = pMLOT.GetCarrierID(i);
                    iStatus = pMLOT.GetCarrierStatus(i);

                    if (iStatus == (int)GemEnum.eCarrierStatus.Idle)
                    {
                        sdata[3] = "Not read";
                        dgv_CarrierList[3, iNumber].Style.BackColor = Color.Gray;
                    }
                    else if (iStatus == (int)GemEnum.eCarrierStatus.Read)
                    {
                        sdata[3] = "Read";
                        dgv_CarrierList[3, iNumber].Style.BackColor = Color.Yellow;
                    }
                    else if (iStatus == (int)GemEnum.eCarrierStatus.Validate)
                    {
                        sdata[3] = "Validation";
                        dgv_CarrierList[3, iNumber].Style.BackColor = Color.Blue;
                    }
                    else if (iStatus == (int)GemEnum.eCarrierStatus.Start)
                    {
                        sdata[3] = "Start";
                        dgv_CarrierList[3, iNumber].Style.BackColor = Color.Green;
                    }
                    else if (iStatus == (int)GemEnum.eCarrierStatus.End)
                    {
                        sdata[3] = "End";
                        dgv_CarrierList[3, iNumber].Style.BackColor = Color.Aqua;
                    }
                    else if (iStatus == (int)GemEnum.eCarrierStatus.Reject)
                    {
                        sdata[3] = "Reject";
                        dgv_CarrierList[3, iNumber].Style.BackColor = Color.Red;
                    }
                    else
                    {
                        //----------------------------------------
                        // 존재하지 않거나 맞지 않는 Status
                    }

                    //    string[] item = new string[] {
                    //sdata[0], sdata[1], sdata[2] };

                    //    dgv_CarrierList.Rows.Insert(0, item);
                    //    dgv_CarrierList.AutoResizeColumns();

                    dgv_CarrierList[0, iNumber].Value = sdata[0];
                    dgv_CarrierList[1, iNumber].Value = sdata[1];
                    dgv_CarrierList[2, iNumber].Value = sdata[2];
                    dgv_CarrierList[3, iNumber].Value = sdata[3];
                }
            }
            List_Title(iCnt);
        }
        private void List_Title(int nCount)
        {
            dgv_CarrierList.RowCount = nCount;

            dgv_CarrierList.ColumnCount = 4;
            dgv_CarrierList.Columns[0].Name = "No";
            dgv_CarrierList.Columns[0].Width = 50;
            dgv_CarrierList.Columns[1].Name = "Lot ID";
            dgv_CarrierList.Columns[2].Name = "Carrier ID";
            dgv_CarrierList.Columns[3].Name = "Status";

        }
        private void Button_Display()
        {

        }
        private void DeleteLine(int a_line)
        {
            int start_index = txtMessage.GetFirstCharIndexFromLine(a_line);
            int count = txtMessage.Lines[a_line].Length;

            // Eat new line chars
            if (a_line < txtMessage.Lines.Length - 1)
            {
                count += txtMessage.GetFirstCharIndexFromLine(a_line + 1)
                        - ((start_index + count - 1) + 1);
            }

            txtMessage.Text = txtMessage.Text.Remove(start_index, count);
        }
        public void AddString(string sTMsg)
        {

            int nLineCnt = 0;
            string stime = string.Empty;
            DateTime dtNow = DateTime.Now;

            string sMsg = string.Empty;
            string sTID = string.Empty;

            string[] parts = sTMsg.Split('-');

            if (parts.Length >= 2)
            {
                sTID = parts[0];
                sMsg = parts[1];
            }

            stime = dtNow.ToString("[yyyy-MM-dd HH:mm:ss fff]");
            //lstLog.Items.Add(string.Format("{0}    {1}", stime, slog));
            sMsg = string.Format("{0} {1} \n", stime, sMsg);

            //txtMessage.AppendText(sMsg);
            //txtMessage.ScrollToCaret();

            //nLineCnt = txtMessage.Lines.Length;
            //if (nLineCnt > 100)
            //{
            //    int cnt = nLineCnt - 101;
            //    for (int i = 0; i < cnt; i++)
            //    {
            //        DeleteLine(0);
            //    }
            //}

            if (grv_Terminal.Rows.Count > 100)
            {
                grv_Terminal.Rows.RemoveAt(grv_Terminal.Rows.Count - 1);
            }

            txtMessage.Text = sMsg;

            string[] item = new string[] {
                DateTime.Now.ToString("yyyy/MM/dd HH:mm:ss"),
                sTID,
                sMsg };

            grv_Terminal.Rows.Insert(0, item);
            grv_Terminal.AutoResizeColumns();

        }
        //public void HostLog_Display(string sMsg)
        //{
        //    int nLineCnt = 0;
        //    string stime = string.Empty;
        //    DateTime dtNow = DateTime.Now;

        //    stime = dtNow.ToString("[yyyy-MM-dd HH:mm:ss fff]");
        //    //lstLog.Items.Add(string.Format("{0}    {1}", stime, slog));
        //    sMsg = string.Format("{0} {1} \n", stime, sMsg);

        //    listLog.AppendText(sMsg);
        //    listLog.ScrollToCaret();

        //    nLineCnt = listLog.Lines.Length;
        //    if (nLineCnt > 100)
        //    {
        //        int cnt = nLineCnt - 101;
        //        for (int i = 0; i < cnt; i++)
        //        {
        //            HostLog_DeleteLine(0);
        //        }
        //    }
        //}
        //private void HostLog_DeleteLine(int a_line)
        //{
        //    int start_index = listLog.GetFirstCharIndexFromLine(a_line);
        //    int count = listLog.Lines[a_line].Length;

        //    // Eat new line chars
        //    if (a_line < listLog.Lines.Length - 1)
        //    {
        //        count += listLog.GetFirstCharIndexFromLine(a_line + 1) -
        //            ((start_index + count - 1) + 1);
        //    }

        //    listLog.Text = listLog.Text.Remove(start_index, count);
        //}
        public void EqLog_Display(string sMsg)
        {
            int nLineCnt = 0;
            string stime = string.Empty;
            DateTime dtNow = DateTime.Now;

            stime = dtNow.ToString("[yyyy-MM-dd HH:mm:ss fff]");
            //lstLog.Items.Add(string.Format("{0}    {1}", stime, slog));
            sMsg = string.Format("{0} {1} \n", stime, sMsg);

            listEqLog.AppendText(sMsg);
            listEqLog.ScrollToCaret();

            nLineCnt = listEqLog.Lines.Length;
            if (nLineCnt > 100)
            {
                int cnt = nLineCnt - 101;
                for (int i = 0; i < cnt; i++)
                {
                    EqLog_DeleteLine(0);
                }
            }
        }
        private void EqLog_DeleteLine(int a_line)
        {
            int start_index = listEqLog.GetFirstCharIndexFromLine(a_line);
            int count = listEqLog.Lines[a_line].Length;

            // Eat new line chars
            if (a_line < listEqLog.Lines.Length - 1)
            {
                count += listEqLog.GetFirstCharIndexFromLine(a_line + 1) -
                    ((start_index + count - 1) + 1);
            }

            listEqLog.Text = listEqLog.Text.Remove(start_index, count);
        }

        private void GoOffline()
        {
            lblCont_Status.Text = GemEnum.eControlStatus.Offline.ToString();
            lblCont_Status.BackColor = GEM.clrA_RYC[Convert.ToInt32(GemEnum.eControlStatus.Offline)];
            lbl_ControlStatus.Text = GemEnum.eControlStatus.Offline.ToString();
            lbl_ControlStatus.ForeColor = GEM.clrA_RYB[Convert.ToInt32(GemEnum.eControlStatus.Offline)];

            //btnCont_Offline.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Offline)) ? false : true;
            //btnCont_Local.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Local)) ? false : true;
            //btnCont_Remote.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Remote)) ? false : true;
            UpdateButtonState("Offline");
        }
        private void GoLocal()
        {
            lblCont_Status.Text = GemEnum.eControlStatus.Local.ToString();
            lblCont_Status.BackColor = GEM.clrA_RYC[Convert.ToInt32(GemEnum.eControlStatus.Local)];
            lbl_ControlStatus.Text = GemEnum.eControlStatus.Local.ToString();
            lbl_ControlStatus.ForeColor = GEM.clrA_RYB[Convert.ToInt32(GemEnum.eControlStatus.Local)];

            //btnCont_Offline.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Offline)) ? false : true;
            //btnCont_Local.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Local)) ? false : true;
            //btnCont_Remote.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Remote)) ? false : true;
            UpdateButtonState("Local");
        }
        private void GoRemote()
        {
            lblCont_Status.Text = GemEnum.eControlStatus.Remote.ToString();
            lblCont_Status.BackColor = GEM.clrA_RYC[Convert.ToInt32(GemEnum.eControlStatus.Remote)];
            lbl_ControlStatus.Text = GemEnum.eControlStatus.Remote.ToString();
            lbl_ControlStatus.ForeColor = GEM.clrA_RYB[Convert.ToInt32(GemEnum.eControlStatus.Remote)];

            //btnCont_Offline.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Offline)) ? false : true;
            //btnCont_Local.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Local)) ? false : true;
            //btnCont_Remote.Enabled = (cSecsGem.gemEqStatus.iControlState == Convert.ToInt32(GemEnum.eControlStatus.Remote)) ? false : true;
            UpdateButtonState("Remote");
        }

        #region GEM - button event

        #region UI Style
        // 폼 전체
        private void ApplyGemTheme()
        {
            //Form 전체 밝게
            this.BackColor = Color.FromArgb(240, 240, 240);
            this.ForeColor = Color.Black;

            panel6.BackColor = Color.FromArgb(230, 230, 230);
            pnl_Licence.BackColor = Color.FromArgb(230, 230, 230);
            pnl_SLTConfig.BackColor = Color.FromArgb(230, 230, 230);

            foreach (var lbl in new[] { label33, label34, label35 })
            {
                lbl.BackColor = Color.FromArgb(60, 63, 65);
                lbl.ForeColor = Color.White;
            }

            StyleGrid(dgv_CarrierList);
            StyleGrid(grv_Terminal);

            txtMessage.BackColor = Color.White;
            txtMessage.ForeColor = Color.Black;

            listEqLog.BackColor = Color.FromArgb(30, 30, 30);
            listEqLog.ForeColor = Color.LightGray;

            foreach (Control ctrl in this.Controls)
            {
                if (ctrl is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.FlatAppearance.BorderSize = 0;
                    btn.BackColor = Color.LightGray;
                    btn.ForeColor = Color.Black;
                }
            }
        }
        // DataGridView 스타일 공통 함수
        private void StyleGrid(DataGridView grid)
        {
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.EnableHeadersVisualStyles = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            grid.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Regular);

            // 일반 색상
            grid.BackgroundColor = Color.White;
            grid.GridColor = Color.FromArgb(200, 200, 200);

            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(235, 235, 235);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.Black;

            grid.DefaultCellStyle.BackColor = Color.White;
            grid.DefaultCellStyle.ForeColor = Color.Black;

            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);

            // 선택 색상 무효화
            grid.DefaultCellStyle.SelectionBackColor = grid.DefaultCellStyle.BackColor;
            grid.DefaultCellStyle.SelectionForeColor = grid.DefaultCellStyle.ForeColor;

            grid.AlternatingRowsDefaultCellStyle.SelectionBackColor = grid.AlternatingRowsDefaultCellStyle.BackColor;
            grid.AlternatingRowsDefaultCellStyle.SelectionForeColor = grid.AlternatingRowsDefaultCellStyle.ForeColor;
        }


        // 상태 라벨 스타일
        private void SetStatusLabel(Label lbl, string state)
        {
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl.TextAlign = ContentAlignment.MiddleCenter;

            switch (state)
            {
                case "Disconnected":
                    lbl.Text = "● Disconnected";
                    lbl.ForeColor = Color.White;
                    lbl.BackColor = Color.FromArgb(211, 47, 47); // 빨강
                    break;

                case "Connected":
                    lbl.Text = "● Connected";
                    lbl.ForeColor = Color.Black;
                    lbl.BackColor = Color.FromArgb(129, 199, 132); // 밝은 초록
                    break;

                case "Not Communication":
                    lbl.Text = "● Not Communication";
                    lbl.ForeColor = Color.Black;
                    lbl.BackColor = Color.FromArgb(255, 213, 79); // 노랑
                    break;

                case "Communicating":
                    lbl.Text = "● Communicating";
                    lbl.ForeColor = Color.Black;
                    lbl.BackColor = Color.FromArgb(128, 222, 234); // 밝은 하늘색
                    break;

                case "Offline":
                    lbl.Text = "● Offline";
                    lbl.ForeColor = Color.White;
                    lbl.BackColor = Color.FromArgb(244, 67, 54); // 진한 빨강
                    break;

                case "Local":
                    lbl.Text = "● Local";
                    lbl.ForeColor = Color.Black;
                    lbl.BackColor = Color.Gold;
                    break;

                case "Remote":
                    lbl.Text = "● Remote";
                    lbl.ForeColor = Color.Black;
                    lbl.BackColor = Color.LightSkyBlue;
                    break;

                default:
                    lbl.Text = "● " + state;
                    lbl.ForeColor = Color.Black;
                    lbl.BackColor = Color.Gray;
                    break;
            }
        }

        // 상태별 버튼 스타일
        private void UpdateButtonState(string strControlStatus)
        {
            void StyleButton(Button btn, bool enabled, Color back, string text, bool bold = false)
            {
                btn.Enabled = enabled;
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Text = text;
                btn.BackColor = back;

                // 밝은 배경이면 검정 글자, 어두우면 흰 글자
                float brightness = back.GetBrightness();
                btn.ForeColor = (brightness > 0.6f) ? Color.Black : Color.White;

                btn.Font = new Font(btn.Font.FontFamily, btn.Font.Size, bold ? FontStyle.Bold : FontStyle.Regular);
            }

            switch (strControlStatus)
            {
                case "Stop":
                    StyleButton(btnConn_Start, true, Color.LightGreen, "● Start", true);
                    StyleButton(btnConn_Stop, false, Color.LightGray, "● Stop");
                    break;

                case "Start":
                    StyleButton(btnConn_Start, false, Color.LightGray, "● Start");
                    StyleButton(btnConn_Stop, true, Color.IndianRed, "● Stop", true);
                    break;

                case "Remote":
                    StyleButton(btnCont_Remote, false, Color.LightGray, "● Remote");
                    StyleButton(btnCont_Offline, true, Color.IndianRed, "● Offline", true);
                    StyleButton(btnCont_Local, true, Color.Gold, "● Local", true);
                    break;

                case "Local":
                    StyleButton(btnCont_Remote, true, Color.LightGreen, "● Remote", true);
                    StyleButton(btnCont_Offline, true, Color.IndianRed, "● Offline", true);
                    StyleButton(btnCont_Local, false, Color.LightGray, "● Local");
                    break;

                case "Offline":
                    StyleButton(btnCont_Remote, true, Color.LightGreen, "● Remote", true);
                    StyleButton(btnCont_Offline, false, Color.LightGray, "● Offline");
                    StyleButton(btnCont_Local, true, Color.Gold, "● Local", true);
                    break;
            }

            this.BeginInvoke(new Action(() => this.ActiveControl = null));
        }
        #endregion UI Style

        private void btnConn_Start_Click(object sender, EventArgs e)
        {
            cSecsGem.Start_GEM();
            //btnConn_Start.Enabled = false;
            //btnConn_Stop.Enabled = true;
            UpdateButtonState("Start");
        }

        private void btnConn_Stop_Click(object sender, EventArgs e)
        {
            cSecsGem.Stop_GEM();
            //btnConn_Start.Enabled = true;
            //btnConn_Stop.Enabled = false;
            UpdateButtonState("Stop");
        }

        private void btnCont_Offline_Click(object sender, EventArgs e)
        {
            //cSecsGem.mgem.GoOffline();
            cSecsGem.OnOffline(true);
            // GoOffline();
        }
        private void btnCont_Local_Click(object sender, EventArgs e)
        {
            // cSecsGem.OnOnlineLocal();
            cSecsGem.mgem.GoOnlineLocal();
            // GoLocal();
        }
        private void btnCont_Remote_Click(object sender, EventArgs e)
        {
            cSecsGem.mgem.GoOnlineRemote();
            // GoRemote();
        }
        private void btnHSMS_Save_Click(object sender, EventArgs e)
        {
            //Get_Show();
            ECIDValue ecValue = new ECIDValue
            {
                m_nPort = Convert.ToUInt32(txtHSMS_Port.Text),
                m_nDeviceID = Convert.ToUInt32(txtHSMS_DID.Text),
                m_nLinkTestInterval = Convert.ToUInt32(txtHSMS_LT.Text),
                m_nCommReqeustTimeout = Convert.ToUInt32(txtHSMS_CRT.Text),
                m_nT3 = Convert.ToUInt32(txtHSMS_T3.Text),
                m_nT5 = Convert.ToUInt32(txtHSMS_T5.Text),
                m_nT6 = Convert.ToUInt32(txtHSMS_T6.Text),
                m_nT7 = Convert.ToUInt32(txtHSMS_T7.Text),
                m_nT8 = Convert.ToUInt32(txtHSMS_T8.Text)
            };


            cSecsGem.ECV.m_nPort = Convert.ToUInt32(txtHSMS_Port.Text);
            cSecsGem.ECV.m_nDeviceID = Convert.ToUInt32(txtHSMS_DID.Text);
            cSecsGem.ECV.m_nLinkTestInterval = Convert.ToUInt32(txtHSMS_LT.Text);
            cSecsGem.ECV.m_nCommReqeustTimeout = Convert.ToUInt32(txtHSMS_CRT.Text);
            cSecsGem.ECV.m_nT3 = Convert.ToUInt32(txtHSMS_T3.Text);
            cSecsGem.ECV.m_nT5 = Convert.ToUInt32(txtHSMS_T5.Text);
            cSecsGem.ECV.m_nT6 = Convert.ToUInt32(txtHSMS_T6.Text);
            cSecsGem.ECV.m_nT7 = Convert.ToUInt32(txtHSMS_T7.Text);
            cSecsGem.ECV.m_nT8 = Convert.ToUInt32(txtHSMS_T8.Text);
            cSecsGem.Save_Configuration();
            //  InitECM();

        }
        private void radES_CheckedChanged(object sender, EventArgs e)
        {//sample - process state change
            RadioButton radtmp = (RadioButton)sender;

            if (cSecsGem.gemEqStatus.iProcessState != Convert.ToInt32(radtmp.Tag.ToString()))
            {
                cSecsGem.Set_ProcStateChange((EState)Convert.ToInt32(radtmp.Tag.ToString()));
            }
        }


        private void btnAlarm_Set_Click(object sender, EventArgs e)
        {//sample - alarm occur
            int iALID = 0;

            iALID = Convert.ToInt32(cboALID.SelectedItem.ToString());

            //cSecsGem.Set_AlarmOccur(iALID);
            cSecsGem.SendAlarmSet(iALID.ToString());
        }

        private void btnAlarm_Reset_Click(object sender, EventArgs e)
        {//sample - alarm reset
            int iALID = 0;

            iALID = Convert.ToInt32(cboALID.SelectedItem.ToString());

            //cSecsGem.Set_AlarmReset(iALID);
            cSecsGem.SendAlarmReset(iALID.ToString());
        }



        private void btnDevice_Search_Click(object sender, EventArgs e)
        {//sample - device file search
            cboDevice.Items.Clear();

            List<string> ppidList = cSecsGem.Get_DeviceFileList();
            foreach (string id in ppidList)
            {
                cboDevice.Items.Add(id);
            }
        }

        private void btnDevice_Change_Click(object sender, EventArgs e)
        {//sample - recipe loaded
            string sPPID = string.Empty;

            if (cboDevice.SelectedIndex == -1)
            { return; }

            sPPID = cboDevice.SelectedItem.ToString();

            if (sPPID != string.Empty)
            { cSecsGem.Set_PPIDLoaded(sPPID); }
        }

        private void btnDevice_Add_Click(object sender, EventArgs e)
        {
            cSecsGem.Device_Add();
        }

        private void btnDevice_Delete_Click(object sender, EventArgs e)
        {
            cSecsGem.Device_Del();
        }

        private void btnDevice_Edit_Click(object sender, EventArgs e)
        {
            string sPPID = string.Empty;

            if (cboDevice.SelectedIndex == -1)
            { return; }

            sPPID = cboDevice.SelectedItem.ToString();

            if (sPPID != string.Empty)
            { cSecsGem.Set_PPIDParameterChanged(sPPID); }
        }



        private void btnStrip_CarrierVerifyRequest_Click(object sender, EventArgs e)
        {//sample - Carrier Verify Request
            string sCarrierID = string.Empty;
            int unitNo = 0;
            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }

            sCarrierID = txtStrip_CarrierID.Text;
            unitNo = Convert.ToInt32(txtStrip_UnitNo.Text);
            Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, unitNo].sInRail_Strip_ID = sCarrierID;

            cSecsGem.OnCarrierVerifyRequest(sCarrierID);
        }

        private void btnStrip_ClearCarrierList_Click(object sender, EventArgs e)
        {
            cSecsGem.Clear_CarrierList();
        }

        private void btnStrip_LOTVerified_Click(object sender, EventArgs e)
        {
            cSecsGem.LOT_Verified();
        }

        private void btnStrip_CarrierCreate_Click(object sender, EventArgs e)
        {//sample - Strip Create
            string sLotId = string.Empty;
            string sCarrierID = string.Empty;
            string sSlotNo = string.Empty;
            uint nVal = 0;

            //if (txtStrip_LOTID.Text == string.Empty)
            //{ return; }

            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }

            //if (txtStrip_SlotNo.Text == string.Empty)
            //{ return; }

            sLotId = txtStrip_LOTID.Text;
            sCarrierID = txtStrip_StripID.Text;
            sSlotNo = txtStrip_SlotNo.Text;
            // uint.TryParse(sSlotNo, out nVal);

            //if (nVal != 0)
            {
                cSecsGem.gemData.m_pReadCarrierList.AddCarrier(sCarrierID);
            }
        }

        private void btnStrip_CarrierStarted_Click(object sender, EventArgs e)
        {//sample - Carrier Started
            string sCarrierId = string.Empty;

            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }

            sCarrierId = txtStrip_CarrierID.Text;
            Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sInRail_Strip_ID = sCarrierId;

            cSecsGem.OnCarrierStarted(sCarrierId);
        }

        private void btnStrip_GetStripID_Click(object sender, EventArgs e)
        {//sample - Get Strip ID
            string sLotId = string.Empty;
            string sCarrierId = string.Empty;

            if (txtStrip_LOTID.Text == string.Empty)
            { return; }

            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }

            sLotId = txtStrip_LOTID.Text;
            sCarrierId = txtStrip_CarrierID.Text;
        }

        private void btnStrip_CarrierEnd1_Click(object sender, EventArgs e)
        {//sample - Carrier End 1
            string sCarrierId = string.Empty;
            string sLotId = string.Empty;
            string sSlotNo = string.Empty;
            string sGoodNg = string.Empty;
            string sunitNo = string.Empty;
            uint nSlotNo = 0;
            uint nGoodNg = 0;
            int iTableLoc = 1;
            uint nunitNo = 0;

            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }

            if (txtStrip_LOTID.Text == string.Empty)
            { return; }

            if (txtStrip_SlotNo.Text == string.Empty)
            { return; }

            if (txtStrip_GoodNg.Text == string.Empty)
            { return; }

            if (txtStrip_UnitNo.Text == string.Empty)
            { return; }

            sCarrierId = txtStrip_CarrierID.Text;
            sLotId  = txtStrip_LOTID.Text;
            sSlotNo = txtStrip_SlotNo.Text;
            sGoodNg = txtStrip_GoodNg.Text;
            sunitNo = txtStrip_UnitNo.Text;
            uint.TryParse(sSlotNo, out nSlotNo);
            uint.TryParse(sGoodNg, out nGoodNg);
            uint.TryParse(sunitNo, out nunitNo);

            cSecsGem.Strip_Data_Shift((int)EDataShift.INR_BCR_READ, (int)EDataShift.OFL_STRIP_OUT);

            if (nSlotNo != 0)
            { cSecsGem.OnCarrierEnded(sLotId, sCarrierId, nSlotNo, iTableLoc, nGoodNg, (int)nunitNo); }
        }

        private void btnStrip_CarrierEnd2_Click(object sender, EventArgs e)
        {//sample - Carrier End 2
            string sCarrierId = string.Empty;
            string sLotId = string.Empty;
            string sSlotNo = string.Empty;
            string sGoodNg = string.Empty;
            string sunitNo = string.Empty;
            uint nSlotNo = 0;
            uint nGoodNg = 0;
            int iTableLoc = 2;
            uint nunitNo = 0;

            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }

            if (txtStrip_LOTID.Text == string.Empty)
            { return; }

            if (txtStrip_SlotNo.Text == string.Empty)
            { return; }

            if (txtStrip_GoodNg.Text == string.Empty)
            { return; }
            if (txtStrip_UnitNo.Text == string.Empty)
            { return; }

            sCarrierId = txtStrip_CarrierID.Text;
            sLotId = txtStrip_LOTID.Text;
            sSlotNo = txtStrip_SlotNo.Text;
            sGoodNg = txtStrip_GoodNg.Text;
            sunitNo = txtStrip_UnitNo.Text;
            uint.TryParse(sSlotNo, out nSlotNo);
            uint.TryParse(sGoodNg, out nGoodNg);
            uint.TryParse(sunitNo, out nunitNo);

            cSecsGem.Strip_Data_Shift((int)EDataShift.INR_BCR_READ, (int)EDataShift.OFL_STRIP_OUT);

            if (nSlotNo != 0)
            { cSecsGem.OnCarrierEnded(sLotId, sCarrierId, nSlotNo, iTableLoc, nGoodNg, (int)nunitNo); }
        }

        private void btnStrip_LOTEnded_Click(object sender, EventArgs e)
        {//sample - LOT Ended
            string sLotId = string.Empty;
            string sTotalUnit = string.Empty;
            string sProceed = string.Empty;
            //uint nTotalUnit = 0;
            //uint nProceed = 0;

            if (txtStrip_LOTID.Text == string.Empty)
            { return; }

            //if (txtStrip_SlotNo.Text == string.Empty)
            //{ return; }

            //if (txtStrip_GoodNg.Text == string.Empty)
            //{ return; }

            sLotId = txtStrip_LOTID.Text;
            //sTotalUnit = txtStrip_SlotNo.Text;
            //sProceed = txtStrip_GoodNg.Text;
            //uint.TryParse(sTotalUnit, out nTotalUnit);
            //uint.TryParse(sProceed, out nProceed);

            cSecsGem.OnLotEnded(sLotId, sTotalUnit, sProceed);
        }
        private void btnStrip_CarrierUnloaded1_Click(object sender, EventArgs e)
        {
            string sCarrierId = string.Empty;
            string sLotId = string.Empty;

            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }

            if (txtStrip_LOTID.Text == string.Empty)
            { return; }

            sCarrierId = txtStrip_CarrierID.Text;
            sLotId = txtStrip_LOTID.Text;

            cSecsGem.OnCarrierUnloaded(sLotId, sCarrierId);
        }
        private void btnStrip_CarrierUnloaded2_Click(object sender, EventArgs e)
        {
            string sCarrierId = string.Empty;
            string sLotId = string.Empty;

            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }

            if (txtStrip_LOTID.Text == string.Empty)
            { return; }

            sCarrierId = txtStrip_CarrierID.Text;
            sLotId = txtStrip_LOTID.Text;

            cSecsGem.OnCarrierUnloaded(sLotId, sCarrierId);
        }

        private void btnStrip_CarrierGrindFinish1_Click(object sender, EventArgs e)
        {
            if (txtStrip_UnitNo.Text == string.Empty)
            { return; }
            int unitNo = Convert.ToInt32(txtStrip_UnitNo.Text);

            cSecsGem.Strip_Data_Shift((int)EDataShift.INR_BCR_READ, (int)EDataShift.GRL_AF_MEAS);
            cSecsGem.OnCarrierGrindFinished(1, unitNo);
        }

        private void btnStrip_CarrierGrindFinish2_Click(object sender, EventArgs e)
        {
            if (txtStrip_UnitNo.Text == string.Empty)
            { return; }
            int unitNo = Convert.ToInt32(txtStrip_UnitNo.Text);

            cSecsGem.Strip_Data_Shift((int)EDataShift.INR_BCR_READ, (int)EDataShift.GRR_AF_MEAS);
            cSecsGem.OnCarrierGrindFinished(2, unitNo);
        }

        private void btnV_ToolVerifyRequest_Click(object sender, EventArgs e)
        {//sample - Tool Verify Request
            string sToolId = string.Empty;
            string sToolLoc = string.Empty;
            uint nToolLoc = 0;

            if (txtV_ToolID.Text == string.Empty)
            { return; }

            if (txtV_ToolLoc.Text == string.Empty)
            { return; }

            sToolId = txtV_ToolID.Text;
            sToolLoc = txtV_ToolLoc.Text;
            if (sToolLoc == "1")
            {
                Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Tool_Name[0] = txtV_ToolID.Text;
            }
            else
            {
                Data.Gem_Strip_Data[(int)EDataShift.EQ_READY, 0].sNew_Tool_Name[1] = txtV_ToolID.Text;
            }
            uint.TryParse(sToolLoc, out nToolLoc);
            string sSerial_Num = nToolLoc + "Serial_Num";

            cSecsGem.ToolSerial_Number_Set(sSerial_Num, nToolLoc);
            cSecsGem.OnToolVerifyRequest(sToolId, nToolLoc);
        }

        private void btnV_MatVerifyRequest_Click(object sender, EventArgs e)
        {//sample - Mat Verify Request
            string sMatId = string.Empty;
            string sMatLoc = string.Empty;
            uint nMatLoc = 0;

            if (txtV_MatID.Text == string.Empty)
            { return; }

            if (txtV_MatLoc.Text == string.Empty)
            { return; }

            sMatId = txtV_MatID.Text;
            sMatLoc = txtV_MatLoc.Text;
            if (sMatLoc == "1")
            {
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sNew_Dress_Name[0] = txtV_MatID.Text;
            }
            else
            {
                Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sNew_Dress_Name[1] = txtV_MatID.Text;
            }
            uint.TryParse(sMatLoc, out nMatLoc);

            cSecsGem.OnMatVerifyRequest(sMatId, nMatLoc);
        }

        private void btnV_MGZVerifyRequest_Click(object sender, EventArgs e)
        {//sample - MGZ Verify Request
            string sMGZId = string.Empty;
            string sMGZPort = string.Empty;
            uint nMGZPort = 0;

            if (txtV_MGZID.Text == string.Empty)
            { return; }

            if (txtV_MGZPort.Text == string.Empty)
            { return; }

            sMGZId = txtV_MGZID.Text;
            sMGZPort = txtV_MGZPort.Text;
            Data.Gem_Strip_Data[(int)EDataShift.INR_BCR_READ, 0].sULD_New_MZ_ID = txtV_MGZID.Text;
            Data.Gem_Strip_Data[(int)EDataShift.ONL_MGZ_PICK, 0].sLD_MZ_ID = txtV_MGZID.Text;
            uint.TryParse(sMGZPort, out nMGZPort);

            cSecsGem.OnUnLoaderMgzVerifyRequest(sMGZId, nMGZPort);
        }

        private void btnV_MGZEnded_Click(object sender, EventArgs e)
        {//sample - MGZ Ended
            string sMGZId = string.Empty;
            string sMGZPort = string.Empty;
            uint nMGZPort = 0;

            if (txtV_MGZID.Text == string.Empty)
            { return; }

            if (txtV_MGZPort.Text == string.Empty)
            { return; }

            sMGZId = txtV_MGZID.Text;
            sMGZPort = txtV_MGZPort.Text;
            uint.TryParse(sMGZPort, out nMGZPort);

            //OnMagazineEnd(sMGZId, nMGZPort);
            cSecsGem.OnMagazineEnd(nMGZPort);
        }

        private void btnEtc_S14F1AttrReq_Click(object sender, EventArgs e)
        {
            cSecsGem.OnS14F1_GetAttrRequest(txtEtc_CarrierID.Text);
        }

        private void btn_Save_Click(object sender, EventArgs e)
        {
            Dictionary<int, string> ECVs = new Dictionary<int, string>();

            ECVs.Add(Convert.ToInt32(GemEnum.eECID.TCP_Port), txtHSMS_Port.Text);
            ECVs.Add(Convert.ToInt32(GemEnum.eECID.Device_ID), txtHSMS_DID.Text);
            ECVs.Add(Convert.ToInt32(GemEnum.eECID.Link_Test_Interval), txtHSMS_LT.Text);
            ECVs.Add(Convert.ToInt32(GemEnum.eECID.Communication_Establish_Timeout), txtHSMS_CRT.Text);
            ECVs.Add(Convert.ToInt32(GemEnum.eECID.T3_Timeout), txtHSMS_T3.Text);
            ECVs.Add(Convert.ToInt32(GemEnum.eECID.T5_Timeout), txtHSMS_T5.Text);
            ECVs.Add(Convert.ToInt32(GemEnum.eECID.T6_Timeout), txtHSMS_T6.Text);
            ECVs.Add(Convert.ToInt32(GemEnum.eECID.T7_Timeout), txtHSMS_T7.Text);
            ECVs.Add(Convert.ToInt32(GemEnum.eECID.T8_Timeout), txtHSMS_T8.Text);

            cSecsGem.Equipment_Constants_Change(ECVs);
            cSecsGem.Save_Configuration();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //FTPUploader fTPUploader = new FTPUploader();
            //fTPUploader.Initialize(cSecsGem.FTPSetting, TimeSpan.FromSeconds(10));
            //fTPUploader.Start();

            //SLTFileInfo t = new SLTFileInfo
            //{
            //    Lot_No = "LLTLG08M01-A1A013",
            //    DCC = "",
            //    Operation_Code = "",
            //    Strip_ID = "LTLGV0801_ZGP901606200_0104",
            //    Strip_GUID = "{ 7F8CBA1E - B261 - 4B1B - 828B - A69A5EE50788}",
            //    Strip_In_DateTime = "20200528173012",
            //    Strip_Out_DateTime = "20200528190632",
            //    Wheel_ID = "7117422940001 / 2000VSP3,912245146 - 0001 / 4000VK8HS,011832283 - 001 / 5000VK8HS",
            //    Chuck_Table = "3",
            //    Position = "1",
            //    First_Measure_Result = "0,0,0,0,0,0",
            //    Final_Measure_Result = "0,0,0,0,0,0",

            //};
            //cSecsGem.OnCreate_SLTFile(t);
        }
        #endregion GEM - button event

        private void btnStrip_ShiftStripData_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtStrip_Src.Text) && !string.IsNullOrEmpty(txtStrip_Dest.Text))
            {
                cSecsGem.Strip_Data_Shift(Convert.ToInt32(txtStrip_Src.Text), Convert.ToInt32(txtStrip_Dest.Text));
            }
        }

        private void btnEtc_SLTFileCreate_Click(object sender, EventArgs e)
        {
            SLTFileInfo fileInfo = new SLTFileInfo
            {
                Strip_ID = txtEtc_CarrierID.Text,
            };
            cSecsGem.OnCreate_SLTFile(fileInfo);
        }

        private void btnEqStatus_Start_Click(object sender, EventArgs e)
        {
            cSecsGem.Set_MachineStart(/*Convert.ToInt32(EQStatus.Run_Status)*/1, true);
        }

        private void btnEqStatus_Stop_Click(object sender, EventArgs e)
        {
            cSecsGem.Set_MachineReStart(/*Convert.ToInt32(EQStatus.Stop_Status)*/7, true);
        }

        private void grv_Terminal_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

            txtMessage.Text = grv_Terminal.Rows[e.RowIndex].Cells[2].Value.ToString();

        }

        private void button5_Click(object sender, EventArgs e)
        {
            //int tmp = Convert.ToInt32(cboALID.Text);
            //for(int i = tmp ; i < 10008; i++)
            //{
            //    if (CVAR.cMariadb != null)
            //    {
            //        EErr err = (EErr)tmp + i - 10000;
            //        CVAR.cMariadb.InsertErrorData(err);
            //    }
            //}

        }

        private void button6_Click(object sender, EventArgs e)
        {
            //int tmp = Convert.ToInt32(cboALID.Text);
            //for (int i = tmp; i < 10008; i++)
            //{
            //    if (CVAR.cMariadb != null)
            //    {
            //        EErr err = (EErr)tmp + i - 10000;
            //        CVAR.cMariadb.UpdateErrorData(err);
            //    }
            //}
        }


        private void btnA_LdLoadReq_Click(object sender, EventArgs e)
        {
            cSecsGem.OnLD_Normal_MGZ_LoadRequest();
        }

        private void btnA_LdLoadComp_Click(object sender, EventArgs e)
        {
            cSecsGem.OnLD_Normal_MGZ_LoadComplete();
        }

        private void btnA_LdUnloadReq_Click(object sender, EventArgs e)
        {
            cSecsGem.OnLD_Empty_MGZ_UnloadRequest();
        }

        private void btnA_UdLoadReq_Click(object sender, EventArgs e)
        {
            cSecsGem.OnUD_Empty_MGZ_LoadRequest();
        }

        private void btnA_UdLoadComp_Click(object sender, EventArgs e)
        {
            cSecsGem.OnUD_Empty_MGZ_LoadComplete();
        }

        private void btnA_UdUnloadReq_Click(object sender, EventArgs e)
        {
            cSecsGem.OnUD_Normal_MGZ_UnloadRequest();
        }

        private void btnEtc_LogIn_Click(object sender, EventArgs e)
        {
            cSecsGem.OnLogIn(txtEtc_OperatorId.Text);
        }

        private void btnEtc_LogOut_Click(object sender, EventArgs e)
        {
            cSecsGem.OnLogOut();
        }

        private void btnStrip_InsertStrip_Click(object sender, EventArgs e)
        {
            if (txtStrip_Src.Text == string.Empty)
            { return; }
            if (txtStrip_UnitNo.Text == string.Empty)
            { return; }
            if (txtStrip_LOTID.Text == string.Empty)
            { return; }
            if (txtStrip_CarrierID.Text == string.Empty)
            { return; }
            if (txtStrip_SlotNo.Text == string.Empty)
            { return; }
            if (txtStrip_BFMin.Text == string.Empty)
            { return; }
            if (txtStrip_BFMin.Text == string.Empty)
            { return; }
            if (txtStrip_BFMax.Text == string.Empty)
            { return; }
            if (txtStrip_AFMin.Text == string.Empty)
            { return; }
            if (txtStrip_AFMax.Text == string.Empty)
            { return; }
            if (txtStrip_AFAvg.Text == string.Empty)
            { return; }

            int dataUnit = Convert.ToInt32(txtStrip_Src.Text);
            int unitNo = Convert.ToInt32(txtStrip_UnitNo.Text);
            Data.Gem_Strip_Data[dataUnit, unitNo].sLot_Name = txtStrip_LOTID.Text;
            Data.Gem_Strip_Data[dataUnit, unitNo].sInRail_Strip_ID = txtStrip_CarrierID.Text;
            Data.Gem_Strip_Data[dataUnit, unitNo].nTable_Work_Location = Convert.ToInt32(txtStrip_SlotNo.Text);
            Data.Gem_Strip_Data[dataUnit, unitNo].fMeasure_Min_Data[1] = Convert.ToDouble(txtStrip_BFMin.Text);
            Data.Gem_Strip_Data[dataUnit, unitNo].fMeasure_Max_Data[1] = Convert.ToDouble(txtStrip_BFMax.Text);
            Data.Gem_Strip_Data[dataUnit, unitNo].fMeasure_Avr_Data[1] = Convert.ToDouble(txtStrip_BFAvg.Text);
            Data.Gem_Strip_Data[dataUnit, unitNo].fMeasure_Min_Data[4] = Convert.ToDouble(txtStrip_AFMin.Text);
            Data.Gem_Strip_Data[dataUnit, unitNo].fMeasure_Max_Data[4] = Convert.ToDouble(txtStrip_AFMax.Text);
            Data.Gem_Strip_Data[dataUnit, unitNo].fMeasure_Avr_Data[4] = Convert.ToDouble(txtStrip_AFAvg.Text);
        }

        private void btnEtc_StartAllowed_Click(object sender, EventArgs e)
        {
            //cSecsGem.StartAllowedRequest();
        }

        private void btnE_DatetimeReq_Click(object sender, EventArgs e)
        {
            cSecsGem.SendS2F17_DateTimeRequest();
        }

        private void btnMsg_S10F1TerminalReq_Click(object sender, EventArgs e)
        {
            if (txtM_MSG.Text == string.Empty)
            { return; }

            cSecsGem.SendS10F1_TerminalRequest(txtM_MSG.Text);
        }

        private void dgv_CarrierList_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex >= 0)
            {
                var cell = dgv_CarrierList[e.ColumnIndex, e.RowIndex];

                // 선택 효과 제거 → Status 색상 유지
                e.CellStyle.SelectionBackColor = cell.Style.BackColor.IsEmpty ? cell.InheritedStyle.BackColor : cell.Style.BackColor;
                e.CellStyle.SelectionForeColor = cell.Style.ForeColor.IsEmpty ? cell.InheritedStyle.ForeColor : cell.Style.ForeColor;
            }
        }
    }
}

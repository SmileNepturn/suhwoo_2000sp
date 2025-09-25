using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public class CLotManager
    {
        #region ManagerLot
        //=========================================================

        public class ManagerCarrier
        {
            public string m_strLotId = "";
            public string m_strMgzId = "";
            public string m_strLotTime;

            List<Carrier> m_pCarrierList = new List<Carrier>();
            

            public int Count
            {
                get { return m_pCarrierList.Count; }
            }


            public void SetLotID(string strLotId)
            {
                m_strLotId = strLotId;
            }

            public void SetMgzID(string strMgzId)
            {
                m_strMgzId = strMgzId;
            }

            public bool ClearCarrier()
            {
                if (m_pCarrierList.Count > 0)
                {
                    m_pCarrierList.Clear();
                    m_strLotId = "";
                    m_strMgzId = "";
                    return true;
                }
                else
                    return false;
            }
            /// <summary>
            /// 작업이 완료된 Lot정보(Carrier) 삭제
            /// </summary>
            /// <param lotid="작업이완료된LotId"></param> 
            /// <returns></returns>
            public bool RemoveCarrier(string lotid)
            {
                var toRemove = new HashSet<Carrier>();
                foreach (Carrier tmp in m_pCarrierList)
                {
                    if (tmp.strLotId == lotid)
                        toRemove.Add(tmp);
                }
                m_pCarrierList.RemoveAll(toRemove.Contains);
               
                return true;
            }

            public string GetCarrierID(int i)
            {
                if (m_pCarrierList.Count > 0) // Carrier가 Add된 경우.
                {
                    if (i < m_pCarrierList.Count && i > -1)
                    {
                        try
                        {
                            return m_pCarrierList[i].strCarrierId;
                        }
                        catch (System.IndexOutOfRangeException e)  // CS0168
                        {
                            return e.Message;
                        }
                    }
                    else
                        return "";
                }
                else
                {
                    return "";   // 리스트의 값이 0인 경우 배열에 접근하지 않는다
                                 // 2020 05 13 skpark 예외처리( ""으로 Add한 경우 해당 리스트에 Carrier 가 Add되지 않음 )
                }
            }
            public string GetLotID(int i)
            {
                if (m_pCarrierList.Count > 0) // Carrier가 Add된 경우.
                {
                    if (i < m_pCarrierList.Count && i > -1)
                    {
                        try
                        {
                            return m_pCarrierList[i].strLotId;
                        }
                        catch (System.IndexOutOfRangeException e)  // CS0168
                        {
                            return e.Message;
                        }
                    }
                    else
                        return "";
                }
                else
                {
                    return "";   // 리스트의 값이 0인 경우 배열에 접근하지 않는다
                                 // 2020 05 13 skpark 예외처리( ""으로 Add한 경우 해당 리스트에 Carrier 가 Add되지 않음 )
                }
            }
            
            public int GetCarrierStatus(int i)
            {
                if (i <= m_pCarrierList.Count && i > -1)
                {
                    return m_pCarrierList[i].nCarrierStatus;
                }
                else
                    return -1;
            }

            public bool AddCarrier(string strCarrier)
            {
                // strCarrier = strCarrier.Replace(" " , "" ); //공백제거   20200131 LCY          
                if (IsExsitCarrier(strCarrier) == false && strCarrier != "")
                {
                    Carrier pCar = new Carrier();
                    pCar.nCarrierStatus = (int)GemEnum.eCarrierStatus.Idle;
                    pCar.strCarrierId = strCarrier;
                    m_pCarrierList.Add(pCar);

                    return true;
                }
                return false;
            }
            /// <summary>
            /// CarrierList에 Carrier추가
            /// </summary>
            /// <param strLotId="LotId"></param> 
            /// <param strCarrier="CarrierId"></param> 
            /// <returns></returns>
            public bool AddCarrier(string strLotId, string strCarrier)
            {
                if (IsExsitCarrier(strCarrier) == false && strCarrier != "")
                {
                    Carrier pCar = new Carrier();
                    pCar.nCarrierStatus = (int)GemEnum.eCarrierStatus.Idle;
                    pCar.strCarrierId = strCarrier;
                    pCar.strLotId = strLotId;
                    m_pCarrierList.Add(pCar);

                    return true;
                }
                return false;
            }

            public bool AddCarrier(List<string> pCarrierList)
            {
                for (int i = 0; i < pCarrierList.Count; i++)
                {
                    if (IsExsitCarrier(pCarrierList[i]) == false)
                    {
                        Carrier pCar = new Carrier();
                        pCar.nCarrierStatus = (int)GemEnum.eCarrierStatus.Idle;
                        pCar.strCarrierId = pCarrierList[i];
                        m_pCarrierList.Add(pCar);

                        return true;
                    }
                }
                return false;
            }

            public bool AddCarrier(ManagerCarrier pManager)
            {
                for (int i = 0; i < pManager.m_pCarrierList.Count; i++)
                {
                    if (IsExsitCarrier(pManager.m_pCarrierList[i].strCarrierId) == false)
                    {
                        Carrier pCar = new Carrier();
                        pCar.strCarrierId = pManager.m_pCarrierList[i].strCarrierId;
                        pCar.nCarrierStatus = pManager.m_pCarrierList[i].nCarrierStatus;
                        m_pCarrierList.Add(pCar);

                        return true;
                    }
                }
                return false;
            }

            public Carrier GetCarrier(string strCarrier)
            {
                for (int i = 0; i < m_pCarrierList.Count; i++)
                {
                    if (m_pCarrierList[i].strCarrierId == strCarrier)
                    {
                        return m_pCarrierList[i];
                    }
                }
                return null;
            }

            public bool IsExsitCarrier(string strCarrier)
            {
                for (int i = 0; i < m_pCarrierList.Count; i++)
                {
                    if (m_pCarrierList[i].strCarrierId == strCarrier)
                    {
                        return true;
                    }
                }
                return false;
            }

            public bool SetStartTime(string strCarrier)
            {

                string strTime = "";
                DateTime now = DateTime.Now;
                strTime = now.ToString("yyyyMMddHHmmss");

                for (int i = 0; i < m_pCarrierList.Count; i++)
                {
                    if (m_pCarrierList[i].strCarrierId == strCarrier)
                    {
                        m_pCarrierList[i].strCarrierStartTime = strTime;
                        return true;
                    }
                }
                return false;
            }

            public string GetStartTime(string strCarrier)
            {
                for (int i = 0; i < m_pCarrierList.Count; i++)
                {
                    if (m_pCarrierList[i].strCarrierId == strCarrier)
                    {
                        return m_pCarrierList[i].strCarrierStartTime;
                    }
                }
                return "";
            }

            public void UpdateLotId(string sLotId, string sCarrier)
            {
                for (int i = 0; i < m_pCarrierList.Count; i++)
                {
                    if (m_pCarrierList[i].strCarrierId == sCarrier)
                    {
                        m_pCarrierList[i].strLotId = sLotId;
                    }
                }
            }

            public bool SetStripStatus(string strCarrier, int nStatus)
            {
                for (int i = 0; i < m_pCarrierList.Count; i++)
                {
                    if (m_pCarrierList[i].strCarrierId == strCarrier)
                    {
                        m_pCarrierList[i].nCarrierStatus = nStatus;
                        return true;
                    }
                }
                return false;
            }

            public string GetCarrierList()
            {
                string strReturn = "";
                List<string> pList = new List<string>();

                for (int i = 0; i < m_pCarrierList.Count; i++)
                {
                    pList.Add(m_pCarrierList[i].strCarrierId);
                }
                strReturn = string.Join("|", pList);
                pList.Clear();

                return strReturn;

            }
            
            public List<Carrier> GetCarrierCount(string strlotid)
            {
                var toList = new List<Carrier>();
                foreach (Carrier tmp in m_pCarrierList)
                {
                    if (tmp.strLotId == strlotid)
                        toList.Add(tmp);
                }

                return toList;
            }


        }

        public class ManagerLot 
        {
            List<LotInfo> m_pLotInfoList = new List<LotInfo>();

            public string GetLotInfoID(int i)
            {
                if (m_pLotInfoList.Count > 0) // Carrier가 Add된 경우.
                {
                    if (i < m_pLotInfoList.Count && i > -1)
                    {
                        try
                        {
                            return m_pLotInfoList[i].strLotId;
                        }
                        catch (System.IndexOutOfRangeException e)  // CS0168
                        {
                            return e.Message;
                        }
                    }
                    else
                        return "";
                }
                else
                {
                    return "";   // 리스트의 값이 0인 경우 배열에 접근하지 않는다
                                 // 2020 05 13 skpark 예외처리( ""으로 Add한 경우 해당 리스트에 Carrier 가 Add되지 않음 )
                }
            }

            public bool AddLotInfo(string strLotId, string strTime)
            {
                if (IsExsitLot(strLotId) == false  && strLotId != "")
                {
                    LotInfo pLot = new LotInfo();
                    pLot.strLotId = strLotId;
                    pLot.m_strLotTime = strTime;
                    m_pLotInfoList.Add(pLot);

                    return true;
                }

                return false;
            }

            public string GetLotInfoTime(string strLotId)
            {
                for (int i = 0; i < m_pLotInfoList.Count; i++)
                {
                    if (m_pLotInfoList[i].strLotId == strLotId)
                    {
                        return m_pLotInfoList[i].m_strLotTime;
                    }
                }
                return "";
            }

            public bool RemoveLotInfo(string lotid)
            {
                var toRemove = new HashSet<LotInfo>();
                foreach (LotInfo tmp in m_pLotInfoList)
                {
                    if (tmp.strLotId == lotid)
                        toRemove.Add(tmp);
                }
                m_pLotInfoList.RemoveAll(toRemove.Contains);

                return true;
            }

            public bool ClearLotInfo()
            {

                m_pLotInfoList.Clear();

                return true;
            }

            public List<string> GetLotIdList()
            {
                var lotIdList = new List<string>();

                foreach (LotInfo tmp in m_pLotInfoList)
                {
                    lotIdList.Add(tmp.strLotId);
                }
                return lotIdList;
            }

            public bool IsExsitLot(string strLotId)
            {
                for (int i = 0; i < m_pLotInfoList.Count; i++)
                {
                    if (m_pLotInfoList[i].strLotId == strLotId)
                    {
                        return true;
                    }
                }
                return false;
            }

        }


        public class Carrier /* Carrier */
        {
            public string strLotId = "";
            public string strCarrierId = "";
            public string strCarrierStartTime = "";
            public int nCarrierStatus = (int)GemEnum.eCarrierStatus.Idle; // CarrierStatus.IDLE

        }

        public class LotInfo
        {
            public string strLotId = "";
            public string m_strLotTime = "";
        }

        public class Parm
        {
            public short nCountOfParam = 0;
            List<string> arrCcode = new List<string>();
            List<string> arrParm = new List<string>();

            public void AddParam(string strCode, string strParm)
            {
                nCountOfParam++;
                arrCcode.Add(strCode);
                arrParm.Add(strParm);
            }

            public void Clear()
            {
                for (int i = 0; i < nCountOfParam; i++)
                {
                    arrCcode.RemoveAt(0);
                    arrParm.RemoveAt(0);
                }
                nCountOfParam = 0;

            }
            public short GetParamCount()
            {
                return nCountOfParam;
            }

            public string GetCcode(int nNo)
            {
                if (nNo < nCountOfParam) return arrCcode[nNo];
                else return "";
            }
            public string GetParm(int nNo)
            {
                if (nNo < nCountOfParam) return arrParm[nNo];
                else return "";
            }



        }
        #endregion ManagerLOT
    }
}

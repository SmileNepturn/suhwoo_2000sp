
using SW25.Files;
using System;
using System.Collections.Generic;

namespace SW25
{

    public enum EStripEvent
    {

    }

    // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -


    // Event 항목 구성 요소
    public class CEventItem
    {
        public int Count            = 0;                // 반복된 횟수
        public bool StartFlag       = false;            // Event가 시작 되엇나 ?
        public bool EndFlag        = false;            // Event가 종료 되었는가 ?

        public DateTime dtStart     = DateTime.Now;     // Event 발생 시각
        public DateTime dtEnd       = DateTime.Now;     // Event 종료 시각
        public TimeSpan tsElapse    = TimeSpan.Zero;    // 발생 시작 부터 종료까지의 발생 시각

        public void Rreset()        // 모든 내용을 초기화 한다.
        {
            Count = 0;                      // 반복된 횟수
            StartFlag = false;              // Event가 시작 되엇나 ?
            EndFlag = false;               // Event가 종료 되었는가 ?

            dtStart = DateTime.Now;         // Event 발생 시각
            dtEnd = DateTime.Now;           // Event 종료 시각
            tsElapse = TimeSpan.Zero;       // 발생 시작 부터 종료까지의 발생 시각
        }


        // Event 시작을 지정한다.
        public void SetStart()
        {
            StartFlag = true;               // Event가 시작되었다.
            dtStart = DateTime.Now;         // Event 발생  시각을 혀내 시간으로 갱신
        }

        // Event 종료를 지정한다.
        public void SetEnd()
        {
            Count++;                        // Event 종료 반복 횟수 증가
            EndFlag = true;                 // Event가 종료되었다.
            dtEnd = DateTime.Now;           // Event 종료  시각을 혀내 시간으로 갱신
            tsElapse = dtEnd - dtStart;     // Event 시작 부터 종료가지 경과 시간을 계산한다.
        }

    }

    // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

    // 각 Module별로 가지고 있는 Strip 관련 데이터 클래스
    public class CStripItem
    {
        public bool Exist = false;              // 존재여부
        public string Barcode = string.Empty;   // BCR을 통해 읽어들인 바코드
        public string LOTName = string.Empty;   // LOT 이름
        public string InnerID = string.Empty;   // 내부적으로 사용되는 ID, 생성시 시각으로 초기화
        public int CurrPos = -1;                // 현재 위치한 Module index

        public CEventItem[] arrEvents;
        
        // 생성자
        public CStripItem()
        {
            arrEvents = new CEventItem[20];     // Event 배열
            for (int i = 0; i < arrEvents.Length; i++)
            {
                arrEvents[i] = new CEventItem();            // 실제 인스턴스를 생성한다.
            }

            MakeInnerID();
        }

        // 가지고 있는 내용을 모두 초기화 한다.
        public void Clear()
        {
            Exist = false;              // 존재여부
            Barcode = string.Empty;     // BCR을 통해 읽어들인 바코드
            LOTName = string.Empty;     // LOT 이름
            InnerID = string.Empty;     // 내부적으로 사용되는 ID, 생성시 시각으로 초기화
            CurrPos = -1;               // 현재 위치한 Module index

            for (int i = 0; i < arrEvents.Length; i++)
            {
                arrEvents[i].Rreset();      // 내용을 모두 초기화 한다.
            }
        }


        // Inner ID를 생성한다.
        public void MakeInnerID()
        {
            InnerID = DateTime.Now.ToString("yyyyMMddHHmmssfff");
        }


        // 지정 Event의 시작을 지정해 준다.
        public void SetEventStart(int nEvent)
        {
            // 지정 Event Index가 정상적일 때만 기능 수행
            if (nEvent >= 0 && nEvent < arrEvents.Length)
            {
                arrEvents[nEvent].SetStart();               // 지정 Event 시작 지정
            }
        }

        // 지정 Event의 종료를 지정해 준다.
        public void SetEventEnd(int nEvent)
        {
            // 지정 Event Index가 정상적일 때만 기능 수행
            if (nEvent >= 0 && nEvent < arrEvents.Length)
            {
                arrEvents[nEvent].SetEnd();               // 지정 Event 종료 지정
            }
        }


        // 지정 Event의 시작이 지정되었는지 조회한다.
        public bool IsEventStart(int nEvent)
        {
            // 지정 Event Index가 정상적일 때만 기능 수행
            if (nEvent >= 0 && nEvent < arrEvents.Length)
            {
                return arrEvents[nEvent].StartFlag;               // 지정 Event 시작이 지정되었는가 ?
            }

            return false;
        }

        // 지정 Event의 종료가 지정되었는가 ?
        public bool IsEventEnd(int nEvent)
        {
            if (nEvent >= 0 && nEvent < arrEvents.Length)
            {
                return arrEvents[nEvent].EndFlag;               // 지정 Event 종료가 지정되었는가 ?
            }

            return false;
        }


        // 지정 Event의 내용을 조회한다.
        public CEventItem GetEventItem(int nEvent)
        {
            if (nEvent >= 0 && nEvent < arrEvents.Length)
            {
                return arrEvents[nEvent];               // 지정 Event 종료가 지정되었는가 ?
            }

            return new CEventItem();                    // 비정상 종료를 방지하기위해 새로운 인스턴스를 선언하여 리턴한다.
        }
    }

    // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

    // 각 Modul마다 가지고 있는 Strip의 기본 정보 
    public class CStripData
    {
        public bool Exist = false;                      // Strip이 존재하는가 ?
        public string InnerID = string.Empty;           // 내부사용 ID, YYYYMMDDHHNNSSFFF
        public CStripData pStripData;                   // Strip Data의 포인터, 실체는 StripMgr에서 가지고 있다.


        // 내용을 초기화 한다.
        public void Clear()
        {
            Exist = false;
            InnerID = string.Empty;
            pStripData = null;
        }

        // 데이터 내용을 Deep copy한다.
        public void CopyFrom(CStripData pSrc)
        {
            Exist       = pSrc.Exist;
            InnerID     = pSrc.InnerID;
            pStripData  = pSrc.pStripData;
        }
    }

    // - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - - -

    /// <summary>
    /// Strip의 데이터를 관리하는 데이터 관리자.
    /// </summary>
    public static class StripMgr
    {
        // 설비내 사용중인 Strip 정보 관리용
        public static Dictionary<string, CStripItem> dicStripData = new Dictionary<string, CStripItem>();           // Strip Data의 실물을 보관한다.
        public static CStripData[] arrModule;

       // 장비의 Module Count를 지정하여 초기화를 수행한다.
        public static void Initial(int nModCount = 8)
        {
            arrModule = new CStripData[nModCount];          // 지정한 Module수 만큼 할당한다.
            for (int i = 0; i < arrModule.Length; i++)
            {
                arrModule[i] = new CStripData();            // 인스턴스 할당
            }

        }


        // Data를 이동 시킨다.
        public static void DataMove(int nSrc, int nDest)
        {
            if (nSrc == nDest) return;      // 아무 동작도  하지 않는다.
            if (nSrc < 0 || nDest < 0 || nSrc >= arrModule.Length || nDest >= arrModule.Length) return; // index 범위 오류

            // Data 이동 
            arrModule[nDest].CopyFrom(arrModule[nSrc]);         // Deep Copy를 수행한다.
            arrModule[nSrc].Clear();                            // 원본의 내용은 Clear 한다.
        }


        /// <summary>
        /// 지정 Module의 Strip 정보를 조회한다.
        /// </summary>
        public static CStripData GetStripData(int nIdx)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                return arrModule[nIdx];                     // 지정 Data 를 회신한다.
            }

            return new CStripData();                        // 비어있는 데이터를 회신한다.
        }


        /// <summary>
        /// 지정 Module에 Strip이 존재하는가 ?
        /// </summary>
        public static bool IsStripExist(int nIdx)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                return arrModule[nIdx].Exist;                // 지정 module에 데이터가 존재하는가 ?
            }

            return false;                        // 기본값 회신
        }


        /// <summary>
        /// 지정 Module의 StripID를 조회한다.
        /// </summary>
        public static string GetInnerID(int nIdx)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                return arrModule[nIdx].InnerID;                // 지정 module에 존재하는 Strip의 Inneer ID
            }

            return string.Empty;                        // 기본값 회신
        }


        /// <summary>
        /// 지정 Module의 Barcode를 조회한다.
        /// </summary>
        public static string GetBarcode(int nIdx)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                if (arrModule[nIdx].InnerID != string.Empty)
                {
                    // 정상적으로 등록되어있는 Strip 정보라면
                    if (dicStripData.ContainsKey(arrModule[nIdx].InnerID) )
                    {
                        return dicStripData[arrModule[nIdx].InnerID].Barcode;
                    }
                }
            }

            return string.Empty;                        // 기본값 회신
        }


        /// <summary>
        /// 지정 Module의 Strip 정보를 조회한다.
        /// </summary>
        public static CStripItem GetStripItem(int nIdx)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                if (arrModule[nIdx].InnerID != string.Empty)
                {
                    // 정상적으로 등록되어있는 Strip 정보라면
                    if (dicStripData.ContainsKey(arrModule[nIdx].InnerID))
                    {
                        return dicStripData[arrModule[nIdx].InnerID];
                    }
                }
            }

            return new CStripItem();                        // 기본값 회신
        }


        /// <summary>
        /// 새로운 Strip 정보를 지정 Modul에서 생성한다.
        /// </summary>
        public static CStripItem CreateStripItem(int nIdx)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                CStripItem newItem = new CStripItem();          // 새로운 Strip Item 생성
                newItem.CurrPos = nIdx;

                arrModule[nIdx].InnerID = newItem.InnerID;      // 생성된 Strip의 Inner ID 지정
                arrModule[nIdx].Exist = true;                   // 제품이 존재한다고 지정

                // 정상적으로 등록되어있는 Strip 정보라면
                if (!dicStripData.ContainsKey( newItem.InnerID ))
                {
                    dicStripData.Add(newItem.InnerID, newItem);

                    return newItem;
                }
                else
                {
                    // 이미 기존에 조내하는 데이터라면,
                    return dicStripData[newItem.InnerID];           // 기존 데이터를 회신
                }
            }

            return new CStripItem();                        // 기본값 회신
        }



        /// <summary>
        /// 지정 Strip을 삭제하낟.
        /// </summary>
        public static bool DeleteStipItem(string sID)
        {
            // 정상적으로 등록되어있는 Strip 정보라면
            if (dicStripData.ContainsKey(sID))
            {
                dicStripData.Remove(sID);
                return true;        // 삭제 성공
            }

            return false;
        }


        /// <summary>
        /// 지정 Module에 존재하는 Strip Item을 삭제한다.
        /// </summary>
        public static bool Delete(int nIdx)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                if (!string.IsNullOrEmpty(arrModule[nIdx].InnerID))
                {
                    DeleteStipItem(arrModule[nIdx].InnerID);      // 지정된 Module의 Strip 정보를 삭제한다.
                }

                arrModule[nIdx].InnerID = string.Empty;         // InnerID 초기화
                arrModule[nIdx].Exist = false;                  // 제품이 존재한다고 지정
                return true;       // 삭제성공
            }

            return false;   // Module Index 오류
        }



        // 미구현

        // 현재 데이터르 파일로 기록한다.
        public static void Save()
        {
            // 데이터 정보를 파일로 저장한다.
        }


        // 파일에서 데이터를 가져온다.
        public static void Load()
        {
            // 데이터 정보를 파일에서 가져온다.
        }


    }
}

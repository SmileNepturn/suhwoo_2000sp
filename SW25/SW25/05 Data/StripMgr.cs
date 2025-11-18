
using SW25.Files;
using System;
using System.Collections.Generic;

namespace SW25
{

    public enum EStripEvent
    {
        InConv_Loading      = 0,        // IN Conveyor에서 제품이 Loading 됨
        InConv_Barcode,                 // In Conveyor에서 Barcode 읽기
        InConv_Unloading,               // In Conveyor에서 InRail로 제품 이송

        InRail_Loading,                 // In Rail로 제품을 받아들임
        InRail_Align,                   // In Rail에서 정위치 정렬 작업 수행
        InRail_Barcode,                 // In Rail에서 Barcode 읽기

        Picker1_Pickup,                 // Picker 1으로 제품을 집어올림
        Picker1_PlaceStage1,            // Picker 1에서 Stage 1로 제품을 내려놓음
        Picker1_PlaceStage2,            // Picker 1에서 Stage 2로 제품을 내려놓음
        Picker1_PickupStage1,           // Picker 1로 Stage 1에서 제품을 집어올림 : 현재 미사용
        Picker1_PickupStage2,           // Picker 1로 Stage 2에서 제품을 집어올림 : 현재 미사용

        Stage1_BeforeProbe,            // Stage1에서 Probe 측정 수행
        Stage1_BeforeLaser,            // Stage1에서 Laser 측정 수행
        Stage1_Grinding,                // Stage1에서 제품 Grinding 수행
        Stage1_VisionCheck,             // Stage1에서 Vision Check 수행
        Stage1_AfterProbe,              // Stage1에서 Grinding 후 Probe 측정 수행
        Stage1_AfterLaser,              // Stage1에서 Grinding 후 Laser 측정 수행
        Stage1_TopClean,                // Stage1에서 Top Clean 수행

        Picker2_PickupStage1,           // Picker 2로 Stage1에세 제품을 집어올림
        Picker2_PlaceStage1,            // Picker 2로 Stage1에 제품을 내려놓음
        Picker2_PlaceStage2,            // Picker 2로 Stage2에 제품을 내려놓음

        Stage2_BeforeProbe,            // Stage1에서 Probe 측정 수행
        Stage2_BeforeLaser,            // Stage1에서 Laser 측정 수행
        Stage2_Grinding,                // Stage1에서 제품 Grinding 수행
        Stage2_AfterProbe,              // Stage1에서 Grinding 후 Probe 측정 수행
        Stage2_AfterLaser,              // Stage1에서 Grinding 후 Laser 측정 수행
        Stage2_TopClean,                // Stage1에서 Top Clean 수행

        Picker2_PickupStage2,           // Picker 2로 Stage2에서 제품을 집어올림
        Picker2_SpongeClean,            // Picker 2로 Sponge Clean 수행
        Picker2_BottomClean,            // Picker 2로 제품 바닥 Clean 수행
        Picker2_BeforeCheck,            // Picker 2로 Dryer로 내려놓기 전에 제품 유무 체크
        Picker2_PlaceDryer,             // Picker 2로 Dryer로 제품을 내려놓음
        Picker2_AfterCheck,             // Picker 2로 Dryer로 제품을 내려놓은 뒤 안착 여부를 체크

        Dryer_RunDry,                   // Dryer 건조작업 수행
        Dryer_SendOut,                  // Dryer 에서 Out Conveyor 쪽으로 제품을 내보낸다.

        OutConv_Loading,                // Dryer에서 Out Conveyor로 제품을 이송 함
        OutConv_Unloading,              // Out Conveyor에서 다음 설비로 제품을 내보낸다.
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
            arrEvents = new CEventItem[Enum.GetValues(typeof(EStripEvent)).Length];     // Event 배열 할당
            for (int i = 0; i < arrEvents.Length; i++)
            {
                arrEvents[i] = new CEventItem();            // 실제 인스턴스를 생성한다.
            }

            MakeInnerID();
        }


        //// 
        //public bool IsValid()
        //{

        //}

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

        // 지정 Event의 소요 시간을 조회한다. (초 단위로 조회)
        public double GetEventElapse(int nEvent)
        {
            // 지정 Event Index가 정상적일 때만 기능 수행
            if (nEvent >= 0 && nEvent < arrEvents.Length)
            {
                // 시작과 종료 Event가 지정되어야 정상저인 값 사용 가능
                if (arrEvents[nEvent].StartFlag && arrEvents[nEvent].EndFlag)
                {
                    return arrEvents[nEvent].tsElapse.TotalSeconds;         // 종료시각 - 시작시각 
                }
            }

            return 0;
        }

        // 지정 Event의 소요 시간을 조회한다. (밀리초 단위로 조회)
        public double GetEventElapseMS(int nEvent)
        {
            // 지정 Event Index가 정상적일 때만 기능 수행
            if (nEvent >= 0 && nEvent < arrEvents.Length)
            {
                if (arrEvents[nEvent].StartFlag && arrEvents[nEvent].EndFlag)
                {
                    return arrEvents[nEvent].tsElapse.TotalMilliseconds;         // 종료시각 - 시작시각 
                }
            }

            return 0;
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
        public static void Initialize(int nModCount = 8)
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
        /// 지정 Strip의 Barcode를 지정한다.
        /// </summary>
        public static bool SetBarcode(string sID, string sBarcode)
        {
            // 정상적으로 등록되어있는 Strip 정보라면
            if ( dicStripData.ContainsKey(sID) )
            {
                dicStripData[sID].Barcode = sBarcode;       // 지정 Inner ID를 가지는 Strip의 바코드 값을 지정한다.
                return true;
            }

            return false;               // 지정ㅇ InnerID를 찾을 수 없다.
        }


        /// <summary>
        /// 지정 Module의 Strip에 Barcode를 지정한다.
        /// </summary>
        public static bool SetBarcode(int nIdx, string sBarcode)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                if (arrModule[nIdx].InnerID != string.Empty)
                {
                    // 정상적으로 등록되어있는 Strip 정보라면
                    if (dicStripData.ContainsKey(arrModule[nIdx].InnerID))
                    {
                        dicStripData[arrModule[nIdx].InnerID].Barcode = sBarcode;       // 지정 Inner ID를 가지는 Strip의 바코드 값을 지정한다.
                        return true;
                    }
                }
            }

            return false;               // 지정ㅇ InnerID를 찾을 수 없다.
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

            return null;    // new CStripItem();                        // 기본값 회신
        }


        /// <summary>
        /// 지정 Module의 Strip Event의 시작을 지정한다.
        /// </summary>
        public static bool SetEventStart(int nIdx, int nEvent)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                if (arrModule[nIdx].InnerID != string.Empty)
                {
                    // 정상적으로 등록되어있는 Strip 정보라면
                    if (dicStripData.ContainsKey(arrModule[nIdx].InnerID))
                    {
                        dicStripData[arrModule[nIdx].InnerID].SetEventStart(nEvent);        // 지정 Event 시작
                        return true;
                    }
                }
            }

            return false;
        }



        /// <summary>
        /// 지정 Module의 Strip Event의 종료를 지정한다.
        /// </summary>
        public static bool SetEventEnd(int nIdx, int nEvent)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                if (arrModule[nIdx].InnerID != string.Empty)
                {
                    // 정상적으로 등록되어있는 Strip 정보라면
                    if (dicStripData.ContainsKey(arrModule[nIdx].InnerID))
                    {
                        dicStripData[arrModule[nIdx].InnerID].SetEventEnd(nEvent);        // 지정 Event 종료
                        return true;
                    }
                }
            }

            return false;
        }


        /// <summary>
        /// 지정 Module의 Strip Event가 종료되었는지를 조회한다.
        /// </summary>
        public static bool IsEventEnd(int nIdx, int nEvent)
        {
            if (nIdx >= 0 && nIdx < arrModule.Length)
            {
                if (arrModule[nIdx].InnerID != string.Empty)
                {
                    // 정상적으로 등록되어있는 Strip 정보라면
                    if (dicStripData.ContainsKey(arrModule[nIdx].InnerID))
                    {
                        return dicStripData[arrModule[nIdx].InnerID].IsEventEnd(nEvent);        // 지정 Event 종료여부 회신
                    }
                }
            }

            return false;
        }



        /// <summary>
        /// 새로운 Strip 정보를 지정 Module에서 생성한다.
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
                    // 이미 기존에  존재하는 데이터라면,
                    return dicStripData[newItem.InnerID];           // 기존 데이터를 회신
                }
            }

            return new CStripItem();                        // 기본값 회신
        }



        /// <summary>
        /// 지정 Strip을 삭제한다.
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

                arrModule[nIdx].Clear();                            // 내용 초기화

                //arrModule[nIdx].InnerID = string.Empty;         // InnerID 초기화
                //arrModule[nIdx].Exist = false;                  // 제품이 존재한지 않는다고 지정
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

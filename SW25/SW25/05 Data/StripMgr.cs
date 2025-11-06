
using SW25.Files;
using System;
using System.Collections.Generic;

namespace SW25
{

    public enum EStripEvent
    {

    }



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


    // 각 Module별로 가지고 있는 Strip 관련  
    public class CStripInfo
    {

    }


    // Strip 정보 
    public class CStripData
    {
        public ulong nInnerID = 0;              // 내부사용 ID, YYYYMMDDHHNNSS




        public CStripData()
        {


        }
    }


    /// <summary>
    /// Strip의 데이터를 관리하는 데이터 관리자.
    /// </summary>
    public static class StripMgr
    {
        public static Dictionary<ulong, CStripData> dicStripData = new Dictionary<ulong, CStripData>();           // Strip Data를 보관한다.





    }
}

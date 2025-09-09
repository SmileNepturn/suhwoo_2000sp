using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Probe
{
    public interface IProbe : IDisposable
    {
        /// <summary>
        /// 장치 연결 
        /// </summary>
        /// <param name="port"></param>
        /// <param name="baud"></param>
        /// <returns></returns>
        bool Open();
        bool Open(string port, int baud);
        /// <summary>
        /// 장치 연결 종료
        /// </summary>
        void Close();
        /// <summary>
        /// 장치 연결상태
        /// </summary>
        bool IsOpen { get; }
        /// <summary>
        /// 데이터 획득 여부
        /// </summary>
        bool IsRecv { get; }
        /// <summary>
        /// 데이터 raw값 (순수한 리딩 값)
        /// </summary>
        string Raw { get; }
        /// <summary>
        /// 읽어들인 메세지에서 높이값 추출 [mm]
        /// </summary>
        double Value { get; }
        /// <summary>
        /// 비동기 측정
        /// </summary>
        /// <param name="timeoutMs"></param>
        /// <returns></returns>
        Task<string> MeasureAsync(int timeoutMs);  // 비동기 측정
        /// <summary>
        /// 측정 시작 (완료는 이벤트로 처리되어 IsRecv 변수 상태고 보고 Value 읽어야함)
        /// </summary>
        void Measure();
        /// <summary>
        /// 메세지 전달
        /// </summary>
        /// <param name="msg"></param>
        void Write(string msg);
        /// <summary>
        /// 현재 버퍼 데이터 읽기
        /// </summary>
        /// <returns></returns>
        string Read();
    }
}

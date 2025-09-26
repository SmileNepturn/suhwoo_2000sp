using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Lighting
{
    public interface ILighting : IDisposable
    {
        /// <summary>
        /// 장치 연결
        /// </summary>
        /// <returns></returns>
        bool Open();

        /// <summary>
        /// 장치 연결
        /// </summary>
        /// <param name="port">COM 포트</param>
        /// <param name="baud">보드레이트</param>
        /// <returns></returns>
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
        /// 마지막 응답 메시지
        /// </summary>
        string LastResponse { get; }

        /// <summary>
        /// 연결 상태 메시지
        /// </summary>
        string StatusMessage { get; }

        /// <summary>
        /// 특정 채널 밝기 설정 (0~99)
        /// </summary>
        /// <param name="channel">채널 번호 (1~4)</param>
        /// <param name="brightness">밝기 값 (0~99)</param>
        /// <returns>성공 여부</returns>
        bool SetChannelBrightness(int channel, int brightness);

        /// <summary>
        /// 특정 채널 밝기 설정 (비동기)
        /// </summary>
        /// <param name="channel">채널 번호 (1~4)</param>
        /// <param name="brightness">밝기 값 (0~99)</param>
        /// <param name="timeoutMs">타임아웃 (ms)</param>
        /// <returns>응답 메시지</returns>
        Task<string> SetChannelBrightnessAsync(int channel, int brightness, int timeoutMs = 3000);

        /// <summary>
        /// 모든 채널 밝기 설정
        /// </summary>
        /// <param name="brightness">밝기 값 (0~99)</param>
        /// <returns>성공 여부</returns>
        bool SetAllChannelsBrightness(int brightness);

        /// <summary>
        /// 현재 채널별 밝기 값 조회
        /// </summary>
        /// <param name="channel">채널 번호 (1~4)</param>
        /// <returns>밝기 값 (0~99, 실패시 -1)</returns>
        int GetChannelBrightness(int channel);

        /// <summary>
        /// 진단 명령 전송
        /// </summary>
        /// <returns>진단 결과</returns>
        string SendDiagnostic();

        /// <summary>
        /// 원시 명령 전송
        /// </summary>
        /// <param name="command">전송할 명령</param>
        /// <returns>응답 메시지</returns>
        string SendCommand(string command);
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Lighting
{
    public class LightingSetting
    {
        /// <summary>
        /// COM 포트 이름 (예: "COM1")
        /// </summary>
        public string Port { get; set; } = "COM1";

        /// <summary>
        /// 보드레이트 (기본값: 19200)
        /// </summary>
        public int BaudRate { get; set; } = 19200;

        /// <summary>
        /// 연결 타임아웃 (ms)
        /// </summary>
        public int ConnectionTimeout { get; set; } = 5000;

        /// <summary>
        /// 읽기 타임아웃 (ms)
        /// </summary>
        public int ReadTimeout { get; set; } = 1000;

        /// <summary>
        /// 쓰기 타임아웃 (ms)
        /// </summary>
        public int WriteTimeout { get; set; } = 1000;

        /// <summary>
        /// 재시도 횟수
        /// </summary>
        public int RetryCount { get; set; } = 3;

        /// <summary>
        /// 재시도 간격 (ms)
        /// </summary>
        public int RetryInterval { get; set; } = 100;

        /// <summary>
        /// 자동 재연결 여부
        /// </summary>
        public bool AutoReconnect { get; set; } = true;

        /// <summary>
        /// 디버그 모드 활성화
        /// </summary>
        public bool DebugMode { get; set; } = false;

        /// <summary>
        /// 채널별 초기 밝기 값 (0~99)
        /// </summary>
        public Dictionary<int, int> InitialBrightness { get; set; } = new Dictionary<int, int>
        {
            { 1, 0 },
            { 2, 0 },
            { 3, 0 },
            { 4, 0 }
        };

        public LightingSetting()
        {
        }

        public LightingSetting(string port, int baudRate = 19200)
        {
            Port = port;
            BaudRate = baudRate;
        }

        /// <summary>
        /// 설정 유효성 검사
        /// </summary>
        /// <returns>유효하면 true</returns>
        public bool IsValid()
        {
            if (string.IsNullOrEmpty(Port))
                return false;

            if (BaudRate <= 0)
                return false;

            if (ConnectionTimeout <= 0 || ReadTimeout <= 0 || WriteTimeout <= 0)
                return false;

            if (RetryCount < 0 || RetryInterval < 0)
                return false;

            // 채널별 밝기 값 검증
            foreach (var brightness in InitialBrightness.Values)
            {
                if (brightness < 0 || brightness > 99)
                    return false;
            }

            return true;
        }

        /// <summary>
        /// 설정을 기본값으로 재설정
        /// </summary>
        public void ResetToDefault()
        {
            Port = "COM1";
            BaudRate = 19200;
            ConnectionTimeout = 5000;
            ReadTimeout = 1000;
            WriteTimeout = 1000;
            RetryCount = 3;
            RetryInterval = 100;
            AutoReconnect = true;
            DebugMode = false;
            InitialBrightness = new Dictionary<int, int>
            {
                { 1, 0 },
                { 2, 0 },
                { 3, 0 },
                { 4, 0 }
            };
        }
    }
}
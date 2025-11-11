using System;
using System.IO.Ports;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SW25.GUI
{
    /// <summary>
    /// 간단한 조명 컨트롤러 (임시 구현)
    /// PWM 컨트롤러와 RS-232 통신을 위한 기본 기능 제공
    /// </summary>
    public class SimpleLightingController : IDisposable
    {
        private SerialPort _serial;
        private readonly object _lock = new object();
        private SimpleLightingSetting _setting;

        public bool IsOpen => _serial?.IsOpen ?? false;
        public string StatusMessage { get; private set; } = "초기화됨";

        public SimpleLightingController(SimpleLightingSetting setting)
        {
            _setting = setting ?? throw new ArgumentNullException(nameof(setting));
        }

        public bool Open()
        {
            return Open(_setting.Port, _setting.BaudRate);
        }

        public bool Open(string port, int baud)
        {
            try
            {
                if (IsOpen)
                {
                    StatusMessage = "이미 연결됨";
                    return true;
                }

                _serial = new SerialPort(port, baud, Parity.None, 8, StopBits.One)
                {
                    ReadTimeout = _setting.ReadTimeout,
                    WriteTimeout = _setting.ReadTimeout,
                    NewLine = "\r",
                    Encoding = Encoding.ASCII
                };

                _serial.Open();

                if (_serial.IsOpen)
                {
                    StatusMessage = $"연결 성공: {port} @ {baud}";
                    return true;
                }
                else
                {
                    StatusMessage = "연결 실패";
                    return false;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"연결 오류: {ex.Message}";
                return false;
            }
        }

        public void Close()
        {
            try
            {
                if (_serial != null && _serial.IsOpen)
                {
                    // 모든 채널 끄기
                    for (int i = 1; i <= 4; i++)
                    {
                        SetChannelBrightness(i, 0);
                    }

                    _serial.Close();
                    StatusMessage = "연결 종료됨";
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"종료 오류: {ex.Message}";
            }
        }

        public bool SetChannelBrightness(int channel, int brightness)
        {
            if (!ValidateChannelAndBrightness(channel, brightness))
                return false;

            lock (_lock)
            {
                try
                {
                    string command = BuildChannelCommand(channel, brightness);
                    string response = SendCommandInternal(command);

                    return ParseResponse(response, channel, brightness);
                }
                catch (Exception ex)
                {
                    StatusMessage = $"채널 {channel} 설정 실패: {ex.Message}";
                    return false;
                }
            }
        }

        private bool ValidateChannelAndBrightness(int channel, int brightness)
        {
            if (channel < 1 || channel > 4)
            {
                StatusMessage = "잘못된 채널 번호 (1~4)";
                return false;
            }

            if (brightness < 0 || brightness > 99)
            {
                StatusMessage = "잘못된 밝기 값 (0~99)";
                return false;
            }

            if (!IsOpen)
            {
                StatusMessage = "장치가 연결되지 않음";
                return false;
            }

            return true;
        }

        private string BuildChannelCommand(int channel, int brightness)
        {
            // 프로토콜: L + CH + 100's + 10's + 1's + CR
            // 예: L1050\r (채널 1을 50% 밝기로 설정)
            return $"L{channel}{brightness:D3}\r";
        }

        private string SendCommandInternal(string command, int timeoutMs = -1)
        {
            if (!IsOpen)
                throw new InvalidOperationException("장치가 연결되지 않음");

            int timeout = timeoutMs > 0 ? timeoutMs : _setting.ReadTimeout;

            try
            {
                // 버퍼 비우기
                _serial.DiscardInBuffer();
                _serial.DiscardOutBuffer();

                // 명령 전송
                _serial.Write(command);

                if (_setting.DebugMode)
                {
                    StatusMessage = $"전송: {command.Replace("\r", "\\r")}";
                }

                // 응답 대기
                var sw = System.Diagnostics.Stopwatch.StartNew();
                StringBuilder response = new StringBuilder();

                while (sw.ElapsedMilliseconds < timeout)
                {
                    if (_serial.BytesToRead > 0)
                    {
                        char c = (char)_serial.ReadByte();
                        response.Append(c);

                        // CR(0x0D)을 받으면 응답 완료
                        if (c == '\r')
                        {
                            string result = response.ToString();

                            if (_setting.DebugMode)
                            {
                                StatusMessage = $"수신: {result.Replace("\r", "\\r")}";
                            }

                            return result;
                        }
                    }
                    Thread.Sleep(10); // CPU 부하 방지
                }

                throw new TimeoutException($"응답 타임아웃 ({timeout}ms)");
            }
            catch (Exception ex)
            {
                throw new Exception($"통신 오류: {ex.Message}");
            }
        }

        private bool ParseResponse(string response, int expectedChannel, int expectedBrightness)
        {
            if (string.IsNullOrEmpty(response) || response.Length < 5)
                return false;

            try
            {
                // 응답 형식: STX + CH + 100's + 10's + 1's + CR
                // 예: L1050\r
                char stx = response[0];
                int channel = int.Parse(response[1].ToString());
                int brightness = int.Parse(response.Substring(2, 3));

                // STX 상태 확인
                switch (stx)
                {
                    case 'L':
                        StatusMessage = $"채널 {channel}: {brightness}% 설정 완료";
                        return channel == expectedChannel;

                    case 'M':
                        StatusMessage = $"로컬 모드 상태 (채널 {channel}: {brightness}%)";
                        return false;

                    case 'E':
                        int errorCode = int.Parse(response.Substring(1, 1));
                        StatusMessage = GetErrorMessage(errorCode);
                        return false;

                    default:
                        StatusMessage = $"알 수 없는 응답: {response}";
                        return false;
                }
            }
            catch (Exception ex)
            {
                StatusMessage = $"응답 파싱 오류: {ex.Message}";
                return false;
            }
        }

        private string GetErrorMessage(int errorCode)
        {
            switch (errorCode)
            {
                case 1:
                    return "오류 1: 잘못된 채널 번호";
                case 2:
                    return "오류 2: 데이터 범위 초과 (0~99)";
                case 3:
                    return "오류 3: 잘못된 명령어";
                default:
                    return $"알 수 없는 오류 코드: {errorCode}";
            }
        }

        public void Dispose()
        {
            Close();
            _serial?.Dispose();
        }
    }
}
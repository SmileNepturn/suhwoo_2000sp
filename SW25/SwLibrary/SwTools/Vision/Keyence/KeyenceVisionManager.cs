using System;
using System.Threading.Tasks;

namespace SwTools.Vision.Keyence
{
    public class KeyenceVisionManager : IDisposable
    {
        private KeyenceEthernetClient _client;
        private KeyenceConnectionSettings _settings;
        private bool _isInitialized = false;

        public bool IsConnected => _client?.IsConnected ?? false;
        public string StatusMessage { get; private set; } = "초기화되지 않음";

        public KeyenceVisionManager(KeyenceConnectionSettings settings)
        {
            _settings = settings ?? throw new ArgumentNullException(nameof(settings));
            Initialize();
        }

        public KeyenceVisionManager(string ipAddress, int port = 8501, int timeout = 5000)
        {
            _settings = new KeyenceConnectionSettings
            {
                IpAddress = ipAddress,
                Port = port,
                Timeout = timeout
            };
            Initialize();
        }

        private void Initialize()
        {
            try
            {
                _client = new KeyenceEthernetClient(_settings.IpAddress, _settings.Port, _settings.Timeout);
                _isInitialized = true;
                StatusMessage = "초기화 완료";
            }
            catch (Exception ex)
            {
                StatusMessage = $"초기화 실패: {ex.Message}";
                _isInitialized = false;
            }
        }

        public async Task<bool> ConnectAsync()
        {
            if (!_isInitialized)
            {
                StatusMessage = "초기화되지 않음";
                return false;
            }

            try
            {
                bool connected = await _client.ConnectAsync();
                StatusMessage = connected ? "연결됨" : "연결 실패";
                return connected;
            }
            catch (Exception ex)
            {
                StatusMessage = $"연결 오류: {ex.Message}";
                return false;
            }
        }

        public async Task<bool> ConnectWithRetryAsync()
        {
            for (int attempt = 1; attempt <= _settings.RetryCount; attempt++)
            {
                try
                {
                    bool connected = await ConnectAsync();
                    if (connected)
                    {
                        StatusMessage = $"연결됨 (시도 {attempt})";
                        return true;
                    }

                    if (attempt < _settings.RetryCount)
                    {
                        StatusMessage = $"연결 재시도 중... ({attempt}/{_settings.RetryCount})";
                        await Task.Delay(_settings.RetryDelay);
                    }
                }
                catch (Exception ex)
                {
                    StatusMessage = $"연결 시도 {attempt} 실패: {ex.Message}";
                    if (attempt < _settings.RetryCount)
                    {
                        await Task.Delay(_settings.RetryDelay);
                    }
                }
            }

            StatusMessage = $"모든 연결 시도 실패 ({_settings.RetryCount}회)";
            return false;
        }

        public void Disconnect()
        {
            try
            {
                _client?.Disconnect();
                StatusMessage = "연결 해제됨";
            }
            catch (Exception ex)
            {
                StatusMessage = $"연결 해제 오류: {ex.Message}";
            }
        }

        public async Task<bool> TriggerInspectionAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return false;
            }

            try
            {
                var response = await _client.TriggerAsync();
                StatusMessage = response.IsSuccess ? "검사 트리거 성공" : $"검사 트리거 실패: {response.ErrorMessage}";
                return response.IsSuccess;
            }
            catch (Exception ex)
            {
                StatusMessage = $"검사 트리거 오류: {ex.Message}";
                return false;
            }
        }

        public async Task<string> GetInspectionResultAsync(string resultRegister = "DM200")
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return null;
            }

            try
            {
                string result = await _client.ReadDataAsync(resultRegister);
                StatusMessage = "검사 결과 읽기 성공";
                return result;
            }
            catch (Exception ex)
            {
                StatusMessage = $"검사 결과 읽기 오류: {ex.Message}";
                return null;
            }
        }

        public async Task<bool> ChangeSceneAsync(int sceneNumber)
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return false;
            }

            try
            {
                var response = await _client.ChangeSceneAsync(sceneNumber);
                StatusMessage = response.IsSuccess ? $"씬 {sceneNumber}로 변경 성공" : $"씬 변경 실패: {response.ErrorMessage}";
                return response.IsSuccess;
            }
            catch (Exception ex)
            {
                StatusMessage = $"씬 변경 오류: {ex.Message}";
                return false;
            }
        }

        public async Task<bool> SetControllerModeAsync(ControllerMode mode)
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return false;
            }

            try
            {
                string modeCommand;
                switch (mode)
                {
                    case ControllerMode.Run:
                        modeCommand = KeyenceCommands.RUN_MODE;
                        break;
                    case ControllerMode.Program:
                        modeCommand = KeyenceCommands.PROG_MODE;
                        break;
                    case ControllerMode.Stop:
                        modeCommand = KeyenceCommands.STOP_MODE;
                        break;
                    default:
                        throw new ArgumentException("Invalid controller mode");
                }

                bool success = await _client.SetControllerModeAsync(modeCommand);
                StatusMessage = success ? $"컨트롤러 모드 {mode}로 변경 성공" : "컨트롤러 모드 변경 실패";
                return success;
            }
            catch (Exception ex)
            {
                StatusMessage = $"컨트롤러 모드 변경 오류: {ex.Message}";
                return false;
            }
        }

        public async Task<string> GetControllerStatusAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return null;
            }

            try
            {
                string status = await _client.GetControllerStatusAsync();
                StatusMessage = "컨트롤러 상태 읽기 성공";
                return status;
            }
            catch (Exception ex)
            {
                StatusMessage = $"컨트롤러 상태 읽기 오류: {ex.Message}";
                return null;
            }
        }

        public async Task<bool> ExecuteAutoCalibrationAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return false;
            }

            try
            {
                var response = await _client.ExecuteAutoCalibrationAsync();
                StatusMessage = response.IsSuccess ? "자동 캘리브레이션 시작됨" : $"자동 캘리브레이션 실패: {response.ErrorMessage}";
                return response.IsSuccess;
            }
            catch (Exception ex)
            {
                StatusMessage = $"자동 캘리브레이션 오류: {ex.Message}";
                return false;
            }
        }

        public async Task<bool> ResetErrorAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return false;
            }

            try
            {
                var response = await _client.ResetErrorAsync();
                StatusMessage = response.IsSuccess ? "에러 리셋 성공" : $"에러 리셋 실패: {response.ErrorMessage}";
                return response.IsSuccess;
            }
            catch (Exception ex)
            {
                StatusMessage = $"에러 리셋 오류: {ex.Message}";
                return false;
            }
        }

        public async Task<bool> WriteDeviceValueAsync(string deviceName, object value)
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return false;
            }

            try
            {
                bool success = await _client.WriteDataAsync(deviceName, value);
                StatusMessage = success ? $"{deviceName}에 {value} 쓰기 성공" : $"{deviceName} 쓰기 실패";
                return success;
            }
            catch (Exception ex)
            {
                StatusMessage = $"{deviceName} 쓰기 오류: {ex.Message}";
                return false;
            }
        }

        public async Task<string> ReadDeviceValueAsync(string deviceName)
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return null;
            }

            try
            {
                string value = await _client.ReadDataAsync(deviceName);
                StatusMessage = $"{deviceName} 읽기 성공";
                return value;
            }
            catch (Exception ex)
            {
                StatusMessage = $"{deviceName} 읽기 오류: {ex.Message}";
                return null;
            }
        }

        public async Task<KeyenceResponse> SendRawCommandAsync(string command)
        {
            if (!IsConnected)
            {
                StatusMessage = "연결되지 않음";
                return new KeyenceResponse { IsError = true, ErrorMessage = "연결되지 않음" };
            }

            try
            {
                var response = await _client.SendCommandAsync(command);
                StatusMessage = response.IsSuccess ? $"명령 '{command}' 실행 성공" : $"명령 '{command}' 실행 실패: {response.ErrorMessage}";
                return response;
            }
            catch (Exception ex)
            {
                StatusMessage = $"명령 '{command}' 실행 오류: {ex.Message}";
                return new KeyenceResponse { IsError = true, ErrorMessage = ex.Message };
            }
        }

        public void Dispose()
        {
            try
            {
                _client?.Dispose();
                StatusMessage = "리소스 해제됨";
            }
            catch (Exception ex)
            {
                StatusMessage = $"리소스 해제 오류: {ex.Message}";
            }
        }
    }

    public enum ControllerMode
    {
        Run,
        Program,
        Stop
    }
}
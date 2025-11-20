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
        public string StatusMessage { get; private set; } = "Not initialized";

        /// <summary>
        /// 내부 KeyenceEthernetClient 접근 (리스너 제어용)
        /// </summary>
        public KeyenceEthernetClient Client => _client;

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
                StatusMessage = "Initialization complete";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Initialization failed: {ex.Message}";
                _isInitialized = false;
            }
        }

        public async Task<bool> ConnectAsync()
        {
            if (!_isInitialized)
            {
                StatusMessage = "Not initialized";
                return false;
            }

            try
            {
                bool connected = await _client.ConnectAsync();
                StatusMessage = connected ? "Connected" : "Connection failed";
                return connected;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Connection error: {ex.Message}";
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
                        StatusMessage = $"Connected (Attempt {attempt})";
                        return true;
                    }

                    if (attempt < _settings.RetryCount)
                    {
                        StatusMessage = $"Retrying connection... ({attempt}/{_settings.RetryCount})";
                        await Task.Delay(_settings.RetryDelay);
                    }
                }
                catch (Exception ex)
                {
                    StatusMessage = $"Connection attempt {attempt} failed: {ex.Message}";
                    if (attempt < _settings.RetryCount)
                    {
                        await Task.Delay(_settings.RetryDelay);
                    }
                }
            }

            StatusMessage = $"All connection attempts failed ({_settings.RetryCount} times)";
            return false;
        }

        public void Disconnect()
        {
            try
            {
                _client?.Disconnect();
                StatusMessage = "Disconnected";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Disconnection error: {ex.Message}";
            }
        }

        /// <summary>
        /// 검사 트리거 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> TriggerInspectionAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.TriggerAsync();
                StatusMessage = "Inspection trigger sent";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Inspection trigger error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> GetInspectionResultAsync(string resultRegister = "DM200")
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.ReadDataAsync(resultRegister);
                StatusMessage = "Inspection result read command sent";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Inspection result read error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> ChangeSceneAsync(int sceneNumber)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.ChangeSceneAsync(sceneNumber);
                StatusMessage = $"Change to Scene {sceneNumber} command sent";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Change scene error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> SetControllerModeAsync(ControllerMode mode)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                string modeCommand;
                switch (mode)
                {
                    case ControllerMode.Run:
                        modeCommand = KeyenceCommands.SWITCH_RUN_MODE;
                        break;
                    case ControllerMode.Program:
                        modeCommand = KeyenceCommands.SWITCH_SETUP_MODE;
                        break;
                    case ControllerMode.Stop:
                        modeCommand = KeyenceCommands.RESET;
                        break;
                    default:
                        throw new ArgumentException("Invalid controller mode");
                }

                await _client.SetControllerModeAsync(modeCommand);
                StatusMessage = $"Controller mode change command sent for {mode}";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Controller mode change error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> GetControllerStatusAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.GetControllerStatusAsync();
                StatusMessage = "Controller status read command sent";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Controller status read error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> ExecuteAutoCalibrationAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.ExecuteAutoCalibrationAsync();
                StatusMessage = "Auto calibration command sent";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Auto calibration error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> ResetErrorAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.ResetErrorAsync();
                StatusMessage = "Error reset command sent";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error reset error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> WriteDeviceValueAsync(string deviceName, object value)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.WriteDataAsync(deviceName, value);
                StatusMessage = $"Write command sent for {deviceName}";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Write to {deviceName} error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> ReadDeviceValueAsync(string deviceName)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.ReadDataAsync(deviceName);
                StatusMessage = $"Read command sent for {deviceName}";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Read {deviceName} error: {ex.Message}";
                return false;
            }
        }

        /// <summary>
        /// 명령만 전송 (응답은 DataReceived 이벤트로 수신)
        /// </summary>
        public async Task<bool> SendRawCommandAsync(string command)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                await _client.SendCommandAsync(command);
                StatusMessage = $"Command '{command}' sent";
                return true;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Command '{command}' execution error: {ex.Message}";
                return false;
            }
        }

        public void Dispose()
        {
            try
            {
                _client?.Dispose();
                StatusMessage = "Resources released";
            }
            catch (Exception ex)
            {
                StatusMessage = $"Resource release error: {ex.Message}";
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
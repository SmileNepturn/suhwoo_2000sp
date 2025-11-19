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

        public async Task<bool> TriggerInspectionAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                var response = await _client.TriggerAsync();
                StatusMessage = response.IsSuccess ? "Inspection trigger successful" : $"Inspection trigger failed: {response.ErrorMessage}";
                return response.IsSuccess;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Inspection trigger error: {ex.Message}";
                return false;
            }
        }

        public async Task<string> GetInspectionResultAsync(string resultRegister = "DM200")
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return null;
            }

            try
            {
                string result = await _client.ReadDataAsync(resultRegister);
                StatusMessage = "Inspection result read successful";
                return result;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Inspection result read error: {ex.Message}";
                return null;
            }
        }

        public async Task<bool> ChangeSceneAsync(int sceneNumber)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                var response = await _client.ChangeSceneAsync(sceneNumber);
                StatusMessage = response.IsSuccess ? $"Changed to Scene {sceneNumber} successfully" : $"Change scene failed: {response.ErrorMessage}";
                return response.IsSuccess;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Change scene error: {ex.Message}";
                return false;
            }
        }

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
                        // Use SWITCH_RUN_MODE instead of RUN_MODE
                        modeCommand = KeyenceCommands.SWITCH_RUN_MODE;
                        break;
                    case ControllerMode.Program:
                        // Use SWITCH_SETUP_MODE for program/setup mode
                        modeCommand = KeyenceCommands.SWITCH_SETUP_MODE;
                        break;
                    case ControllerMode.Stop:
                        // Use RESET for stop mode
                        modeCommand = KeyenceCommands.RESET;
                        break;
                    default:
                        throw new ArgumentException("Invalid controller mode");
                }

                bool success = await _client.SetControllerModeAsync(modeCommand);
                StatusMessage = success ? $"Controller mode successfully changed to {mode}" : "Controller mode change failed";
                return success;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Controller mode change error: {ex.Message}";
                return false;
            }
        }

        public async Task<string> GetControllerStatusAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return null;
            }

            try
            {
                string status = await _client.GetControllerStatusAsync();
                StatusMessage = "Controller status read successful";
                return status;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Controller status read error: {ex.Message}";
                return null;
            }
        }

        public async Task<bool> ExecuteAutoCalibrationAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                var response = await _client.ExecuteAutoCalibrationAsync();
                StatusMessage = response.IsSuccess ? "Automatic calibration started" : $"Automatic calibration failed: {response.ErrorMessage}";
                return response.IsSuccess;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Automatic calibration error: {ex.Message}";
                return false;
            }
        }

        public async Task<bool> ResetErrorAsync()
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                var response = await _client.ResetErrorAsync();
                StatusMessage = response.IsSuccess ? "Error reset successful" : $"Error reset failed: {response.ErrorMessage}";
                return response.IsSuccess;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Error reset error: {ex.Message}";
                return false;
            }
        }

        public async Task<bool> WriteDeviceValueAsync(string deviceName, object value)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return false;
            }

            try
            {
                bool success = await _client.WriteDataAsync(deviceName, value);
                StatusMessage = success ? $"Successfully wrote {value} to {deviceName}" : $"Write to {deviceName} failed";
                return success;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Write to {deviceName} error: {ex.Message}";
                return false;
            }
        }

        public async Task<string> ReadDeviceValueAsync(string deviceName)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return null;
            }

            try
            {
                string value = await _client.ReadDataAsync(deviceName);
                StatusMessage = $"Read {deviceName} successful";
                return value;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Read {deviceName} error: {ex.Message}";
                return null;
            }
        }

        public async Task<KeyenceResponse> SendRawCommandAsync(string command)
        {
            if (!IsConnected)
            {
                StatusMessage = "Not connected";
                return new KeyenceResponse { IsError = true, ErrorMessage = "Not connected" };
            }

            try
            {
                var response = await _client.SendCommandAsync(command);
                StatusMessage = response.IsSuccess ? $"Command '{command}' execution successful" : $"Command '{command}' execution failed: {response.ErrorMessage}";
                return response;
            }
            catch (Exception ex)
            {
                StatusMessage = $"Command '{command}' execution error: {ex.Message}";
                return new KeyenceResponse { IsError = true, ErrorMessage = ex.Message };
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
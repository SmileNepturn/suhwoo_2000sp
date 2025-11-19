using System;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SwTools.Vision.Keyence
{
    public class KeyenceResponse
    {
        public bool IsSuccess { get; set; }
        public bool IsError { get; set; }
        public int ErrorCode { get; set; }
        public string ErrorMessage { get; set; }
        public string[] Data { get; set; }
        public string RawResponse { get; set; }
    }

    public class KeyenceEthernetClient : IDisposable
    {
        private TcpClient tcpClient;
        private NetworkStream stream;
        private bool isConnected = false;
        private readonly string ipAddress;
        private readonly int port;
        private readonly int timeout;

        public KeyenceEthernetClient(string ipAddress, int port = 8501, int timeout = 5000)
        {
            this.ipAddress = ipAddress;
            this.port = port;
            this.timeout = timeout;
        }

        public bool IsConnected => isConnected && tcpClient?.Connected == true;

        public async Task<bool> ConnectAsync()
        {
            try
            {
                tcpClient = new TcpClient();
                tcpClient.ReceiveTimeout = timeout;
                tcpClient.SendTimeout = timeout;

                // Use CancellationToken with ConnectAsync to enforce timeout
                using (var cts = new CancellationTokenSource(timeout))
                {
                    var connectTask = tcpClient.ConnectAsync(ipAddress, port);
                    await Task.WhenAny(connectTask, Task.Delay(timeout, cts.Token));

                    if (!connectTask.IsCompleted)
                    {
                        tcpClient?.Dispose();
                        Console.WriteLine($"Connection timeout: Could not connect to {ipAddress}:{port} within {timeout}ms");
                        isConnected = false;
                        return false;
                    }

                    // Ensure any exception from connectTask is propagated
                    await connectTask;
                }

                stream = tcpClient.GetStream();
                isConnected = true;

                return true;
            }
            catch (OperationCanceledException)
            {
                Console.WriteLine($"Connection timeout: Could not connect to {ipAddress}:{port} within {timeout}ms");
                isConnected = false;
                tcpClient?.Dispose();
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Connection failed: {ex.Message}");
                isConnected = false;
                tcpClient?.Dispose();
                return false;
            }
        }

        public void Disconnect()
        {
            try
            {
                stream?.Close();
                tcpClient?.Close();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Disconnect error: {ex.Message}");
            }
            finally
            {
                isConnected = false;
            }
        }

        public async Task<KeyenceResponse> SendCommandAsync(string command)
        {
            if (!IsConnected)
                throw new InvalidOperationException("Not connected to Keyence controller");

            try
            {
                byte[] data = Encoding.ASCII.GetBytes(command + "\r\n");
                await stream.WriteAsync(data, 0, data.Length);

                byte[] buffer = new byte[1024];
                int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length);

                string response = Encoding.ASCII.GetString(buffer, 0, bytesRead);
                return ParseResponse(response.Trim());
            }
            catch (Exception ex)
            {
                throw new Exception($"Command execution failed: {ex.Message}");
            }
        }

        private KeyenceResponse ParseResponse(string response)
        {
            var result = new KeyenceResponse { RawResponse = response };

            if (response.StartsWith("ER,"))
            {
                string[] parts = response.Split(',');
                if (parts.Length >= 2 && int.TryParse(parts[1], out int errorCode))
                {
                    result.IsError = true;
                    result.ErrorCode = errorCode;
                    result.ErrorMessage = GetErrorMessage(errorCode);
                }
            }
            else if (response.Contains(","))
            {
                result.Data = response.Split(',');
                result.IsSuccess = true;
            }
            else
            {
                result.Data = new[] { response };
                result.IsSuccess = !string.IsNullOrEmpty(response);
            }

            return result;
        }

        private string GetErrorMessage(int errorCode)
        {
            switch (errorCode)
            {
                case 02:
                    return "Command error (The received command is invalid)";
                case 03:
                    return "Command action disabled (The received command cannot work)";
                case 22:
                    return "Parameter error (The value of parameter data or the number of data pieces is outside the range)";
                case 80:
                    return "Password error (The specified password does not match)";
                case 81:
                    return "Command acceptance disabled (The command was received while the device cannot accept it)";
                case 91:
                    return "Timeout error";
                default:
                    return $"Unknown error code: {errorCode}";
            }
        }

        /// <summary>
        /// Read Data - NOTE: RD command is not part of standard Keyence XG-X TCP/IP commands.
        /// This may be for legacy/custom protocol. Use ReadVariableAsync() for standard variable reading.
        /// </summary>
        [Obsolete("RD is not a standard XG-X TCP/IP command. Use ReadVariableAsync() instead.")]
        public async Task<string> ReadDataAsync(string deviceName)
        {
            string command = $"RD {deviceName}";
            var response = await SendCommandAsync(command);
            return response.IsSuccess ? response.Data[0] : throw new Exception(response.ErrorMessage);
        }

        /// <summary>
        /// Write Data - NOTE: WR command is not part of standard Keyence XG-X TCP/IP commands.
        /// This may be for legacy/custom protocol. Use WriteVariableAsync() for standard variable writing.
        /// </summary>
        [Obsolete("WR is not a standard XG-X TCP/IP command. Use WriteVariableAsync() instead.")]
        public async Task<bool> WriteDataAsync(string deviceName, object value)
        {
            string command = $"WR {deviceName} {value}";
            var response = await SendCommandAsync(command);
            return response.IsSuccess;
        }

        public async Task<string[]> ReadMultipleDataAsync(string[] deviceNames)
        {
            string[] results = new string[deviceNames.Length];

            for (int i = 0; i < deviceNames.Length; i++)
            {
                results[i] = await ReadDataAsync(deviceNames[i]);
            }

            return results;
        }

        public async Task<bool> WriteMultipleDataAsync(string[] deviceNames, object[] values)
        {
            if (deviceNames.Length != values.Length)
                throw new ArgumentException("Device names and values arrays must have same length");

            bool allSuccess = true;

            for (int i = 0; i < deviceNames.Length; i++)
            {
                bool success = await WriteDataAsync(deviceNames[i], values[i]);
                allSuccess &= success;
            }

            return allSuccess;
        }

        public async Task<string> GetControllerStatusAsync()
        {
            var response = await SendCommandAsync(KeyenceCommands.READ_RUN_SETUP_MODE);
            return response.IsSuccess ? response.Data[0] : throw new Exception(response.ErrorMessage);
        }

        public async Task<bool> SetControllerModeAsync(string mode)
        {
            // Deprecated: Use SwitchToRunModeAsync() or SwitchToSetupModeAsync() instead
            string command = mode.ToUpper() == "RUN" ? KeyenceCommands.SWITCH_RUN_MODE : KeyenceCommands.SWITCH_SETUP_MODE;
            var response = await SendCommandAsync(command);
            return response.IsSuccess;
        }

        public async Task<KeyenceResponse> ExecuteAutoCalibrationAsync()
        {
            // Execute Auto Calibration (자동 캘리브레이션 실행)
            return await SendCommandAsync(KeyenceCommands.EXECUTE_AUTO_CALIBRATION);
        }

        public async Task<KeyenceResponse> CancelAutoCalibrationAsync()
        {
            // Cancel Auto Calibration (자동 캘리브레이션 취소)
            return await SendCommandAsync(KeyenceCommands.CANCEL_AUTO_CALIBRATION);
        }

        public async Task<KeyenceResponse> CheckAutoCalibrationResultAsync()
        {
            // Check Auto Calibration Result (자동 캘리브레이션 결과 확인)
            return await SendCommandAsync(KeyenceCommands.CHECK_AUTO_CALIBRATION_RESULT);
        }

        public async Task<KeyenceResponse> TriggerAsync()
        {
            // Trigger 1 (트리거 1 실행)
            return await SendCommandAsync(KeyenceCommands.TRIGGER_1);
        }

        public async Task<KeyenceResponse> ResetErrorAsync()
        {
            // Clear Error (에러 클리어)
            return await SendCommandAsync(KeyenceCommands.CLEAR_ERROR);
        }

        public async Task<KeyenceResponse> GetErrorAsync()
        {
            // Note: There is no direct "GET_ERROR" command in Keyence.
            // Use READ_RUN_SETUP_MODE to check status instead
            return await SendCommandAsync(KeyenceCommands.READ_RUN_SETUP_MODE);
        }

        public async Task<KeyenceResponse> ChangeSceneAsync(int sceneNumber)
        {
            // Change Scene by switching program (프로그램 전환을 통한 씬 변경)
            // Format: PW,<SD Card No>,<Program No>
            return await SendCommandAsync($"{KeyenceCommands.SWITCH_PROGRAM_NO},1,{sceneNumber:D3}");
        }

        public async Task<KeyenceResponse> ChangeBankAsync(int bankNumber)
        {
            // Change Bank by switching recipe (레시피 전환을 통한 뱅크 변경)
            // Format: RPW,<Recipe No>
            return await SendCommandAsync($"{KeyenceCommands.CHANGE_RECIPE_NO},{bankNumber}");
        }

        public async Task<KeyenceResponse> SwitchToRunModeAsync()
        {
            // Switch to Run Mode (런 모드로 전환)
            return await SendCommandAsync(KeyenceCommands.SWITCH_RUN_MODE);
        }

        public async Task<KeyenceResponse> SwitchToSetupModeAsync()
        {
            // Switch to Setup Mode (셋업 모드로 전환)
            return await SendCommandAsync(KeyenceCommands.SWITCH_SETUP_MODE);
        }

        public async Task<KeyenceResponse> ResetControllerAsync()
        {
            // Reset Controller (컨트롤러 리셋)
            return await SendCommandAsync(KeyenceCommands.RESET);
        }

        public async Task<KeyenceResponse> RestartControllerAsync()
        {
            // Restart Controller (컨트롤러 재시작)
            return await SendCommandAsync(KeyenceCommands.RESTART);
        }

        public async Task<KeyenceResponse> SaveSettingsAsync()
        {
            // Save Settings (설정 저장)
            return await SendCommandAsync(KeyenceCommands.SETTING_SAVE);
        }

        public async Task<KeyenceResponse> SwitchProgramAsync(int sdCardNo, int programNo)
        {
            // Switch Program (프로그램 전환)
            return await SendCommandAsync($"{KeyenceCommands.SWITCH_PROGRAM_NO},{sdCardNo},{programNo:D3}");
        }

        public async Task<KeyenceResponse> ReadProgramNoAsync()
        {
            // Read Current Program Number (현재 프로그램 번호 읽기)
            return await SendCommandAsync(KeyenceCommands.PROGRAM_NO_READOUT);
        }

        public async Task<KeyenceResponse> ReadVariableAsync(string variableName)
        {
            // Read Variable (변수 읽기)
            return await SendCommandAsync($"{KeyenceCommands.READ_FROM_VARIABLE},{variableName}");
        }

        public async Task<KeyenceResponse> WriteVariableAsync(string variableName, double value)
        {
            // Write Variable (변수 쓰기)
            return await SendCommandAsync($"{KeyenceCommands.WRITE_TO_VARIABLE},{variableName},{value}");
        }

        public async Task<KeyenceResponse> ReadIntegerVariableAsync(string variableName)
        {
            // Read Integer Variable (정수 변수 읽기)
            return await SendCommandAsync($"{KeyenceCommands.INTEGER_READ_FROM_VARIABLE},{variableName}");
        }

        public async Task<KeyenceResponse> WriteIntegerVariableAsync(string variableName, int value)
        {
            // Write Integer Variable (정수 변수 쓰기)
            return await SendCommandAsync($"{KeyenceCommands.INTEGER_WRITE_TO_VARIABLE},{variableName},{value}");
        }

        public async Task<KeyenceResponse> EnableTriggerInputAsync(bool enable)
        {
            // Enable/Disable Trigger Input (트리거 입력 활성화/비활성화)
            int value = enable ? 1 : 0;
            return await SendCommandAsync($"{KeyenceCommands.ENABLE_DISABLE_TRIGGER_INPUT},{value}");
        }

        public async Task<KeyenceResponse> ReadTriggerAcceptanceAsync()
        {
            // Read Trigger Acceptance Status (트리거 수신 상태 읽기)
            return await SendCommandAsync(KeyenceCommands.READ_TRIGGER_ACCEPTANCE);
        }

        public void Dispose()
        {
            Disconnect();
            stream?.Dispose();
            tcpClient?.Dispose();
        }
    }

    public class KeyenceConnectionSettings
    {
        public string IpAddress { get; set; }
        public int Port { get; set; } = 8501;
        public int Timeout { get; set; } = 5000;
        public int RetryCount { get; set; } = 1;
        public int RetryDelay { get; set; } = 1000;
    }
}
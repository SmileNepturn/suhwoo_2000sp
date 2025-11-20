using System;
using System.IO;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Collections.Concurrent;

namespace SwTools.Vision.Keyence
{
    /// <summary>
    /// 키엔스로부터 수신한 데이터를 나타내는 이벤트 인자
    /// </summary>
    public class KeyenceDataReceivedEventArgs : EventArgs
    {
        public string RawData { get; set; }
        public DateTime ReceivedTime { get; set; }
        public string[] ParsedData { get; set; }
    }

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

        // 백그라운드 리스너 관련
        private Task listeningTask;
        private CancellationTokenSource listeningCts;
        private bool isListening = false;

        /// <summary>
        /// 키엔스로부터 데이터가 수신되었을 때 발생하는 이벤트
        /// </summary>
        public event EventHandler<KeyenceDataReceivedEventArgs> DataReceived;

        public KeyenceEthernetClient(string ipAddress, int port = 8501, int timeout = 5000)
        {
            this.ipAddress = ipAddress;
            this.port = port;
            this.timeout = timeout;
        }

        public bool IsConnected => isConnected && tcpClient?.Connected == true;
        public bool IsListening => isListening;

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

        public async Task StopListeningAsync()
        {
            if (isListening)
            {
                isListening = false;
                listeningCts?.Cancel();

                try
                {
                    if (listeningTask != null)
                        await listeningTask;
                }
                catch (OperationCanceledException)
                {
                    // Expected when cancellation is requested
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error stopping listener: {ex.Message}");
                }
            }
        }

        public void Disconnect()
        {
            try
            {
                // 먼저 리스너 중지
                StopListeningAsync().Wait();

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

        /// <summary>
        /// 명령을 전송만 함. 응답은 DataReceived 이벤트로 수신
        /// 리스닝이 반드시 시작되어 있어야 함
        /// </summary>
        public async Task SendCommandAsync(string command)
        {
            if (!IsConnected)
                throw new InvalidOperationException("Not connected to Keyence controller");

            if (!IsListening)
                throw new InvalidOperationException("Listener is not started. Call StartListeningAsync() first.");

            try
            {
                byte[] data = Encoding.ASCII.GetBytes(command + "\r\n");
                await stream.WriteAsync(data, 0, data.Length);
                Console.WriteLine($"Command sent: {command}");
            }
            catch (Exception ex)
            {
                throw new Exception($"Command send failed: {ex.Message}");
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
                    return "Parameter error (The number of parameters is invalid)";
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
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        [Obsolete("RD is not a standard XG-X TCP/IP command. Use ReadVariableAsync() instead.")]
        public async Task ReadDataAsync(string deviceName)
        {
            string command = $"RD {deviceName}";
            await SendCommandAsync(command);
        }

        /// <summary>
        /// Write Data - NOTE: WR command is not part of standard Keyence XG-X TCP/IP commands.
        /// This may be for legacy/custom protocol. Use WriteVariableAsync() for standard variable writing.
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        [Obsolete("WR is not a standard XG-X TCP/IP command. Use WriteVariableAsync() instead.")]
        public async Task WriteDataAsync(string deviceName, object value)
        {
            string command = $"WR {deviceName} {value}";
            await SendCommandAsync(command);
        }

        public async Task ReadMultipleDataAsync(string[] deviceNames)
        {
            for (int i = 0; i < deviceNames.Length; i++)
            {
                await ReadDataAsync(deviceNames[i]);
            }
        }

        public async Task WriteMultipleDataAsync(string[] deviceNames, object[] values)
        {
            if (deviceNames.Length != values.Length)
                throw new ArgumentException("Device names and values arrays must have same length");

            for (int i = 0; i < deviceNames.Length; i++)
            {
                await WriteDataAsync(deviceNames[i], values[i]);
            }
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task GetControllerStatusAsync()
        {
            await SendCommandAsync(KeyenceCommands.READ_RUN_SETUP_MODE);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task SetControllerModeAsync(string mode)
        {
            // Deprecated: Use SwitchToRunModeAsync() or SwitchToSetupModeAsync() instead
            string command = mode.ToUpper() == "RUN" ? KeyenceCommands.SWITCH_RUN_MODE : KeyenceCommands.SWITCH_SETUP_MODE;
            await SendCommandAsync(command);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ExecuteAutoCalibrationAsync()
        {
            // Execute Auto Calibration (자동 캘리브레이션 실행)
            await SendCommandAsync(KeyenceCommands.EXECUTE_AUTO_CALIBRATION);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task CancelAutoCalibrationAsync()
        {
            // Cancel Auto Calibration (자동 캘리브레이션 취소)
            await SendCommandAsync(KeyenceCommands.CANCEL_AUTO_CALIBRATION);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task CheckAutoCalibrationResultAsync()
        {
            // Check Auto Calibration Result (자동 캘리브레이션 결과 확인)
            await SendCommandAsync(KeyenceCommands.CHECK_AUTO_CALIBRATION_RESULT);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task TriggerAsync()
        {
            // Trigger 1 (트리거 1 실행)
            await SendCommandAsync(KeyenceCommands.TRIGGER_1);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ResetErrorAsync()
        {
            // Clear Error (에러 클리어)
            await SendCommandAsync(KeyenceCommands.CLEAR_ERROR);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task GetErrorAsync()
        {
            // Note: There is no direct "GET_ERROR" command in Keyence.
            // Use READ_RUN_SETUP_MODE to check status instead
            await SendCommandAsync(KeyenceCommands.READ_RUN_SETUP_MODE);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ChangeSceneAsync(int sceneNumber)
        {
            // Change Scene by switching program (프로그램 전환을 통한 씬 변경)
            // Format: PW,<SD Card No>,<Program No>
            await SendCommandAsync($"{KeyenceCommands.SWITCH_PROGRAM_NO},1,{sceneNumber:D3}");
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ChangeBankAsync(int bankNumber)
        {
            // Change Bank by switching recipe (레시피 전환을 통한 뱅크 변경)
            // Format: RPW,<Recipe No>
            await SendCommandAsync($"{KeyenceCommands.CHANGE_RECIPE_NO},{bankNumber}");
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task SwitchToRunModeAsync()
        {
            // Switch to Run Mode (런 모드로 전환)
            await SendCommandAsync(KeyenceCommands.SWITCH_RUN_MODE);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task SwitchToSetupModeAsync()
        {
            // Switch to Setup Mode (셋업 모드로 전환)
            await SendCommandAsync(KeyenceCommands.SWITCH_SETUP_MODE);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ResetControllerAsync()
        {
            // Reset Controller (컨트롤러 리셋)
            await SendCommandAsync(KeyenceCommands.RESET);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task RestartControllerAsync()
        {
            // Restart Controller (컨트롤러 재시작)
            await SendCommandAsync(KeyenceCommands.RESTART);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task SaveSettingsAsync()
        {
            // Save Settings (설정 저장)
            await SendCommandAsync(KeyenceCommands.SETTING_SAVE);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task SwitchProgramAsync(int sdCardNo, int programNo)
        {
            // Switch Program (프로그램 전환)
            await SendCommandAsync($"{KeyenceCommands.SWITCH_PROGRAM_NO},{sdCardNo},{programNo:D3}");
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ReadProgramNoAsync()
        {
            // Read Current Program Number (현재 프로그램 번호 읽기)
            await SendCommandAsync(KeyenceCommands.PROGRAM_NO_READOUT);
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ReadVariableAsync(string variableName)
        {
            // Read Variable (변수 읽기)
            await SendCommandAsync($"{KeyenceCommands.READ_FROM_VARIABLE},{variableName}");
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task WriteVariableAsync(string variableName, double value)
        {
            // Write Variable (변수 쓰기)
            await SendCommandAsync($"{KeyenceCommands.WRITE_TO_VARIABLE},{variableName},{value}");
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ReadIntegerVariableAsync(string variableName)
        {
            // Read Integer Variable (정수 변수 읽기)
            await SendCommandAsync($"{KeyenceCommands.INTEGER_READ_FROM_VARIABLE},{variableName}");
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task WriteIntegerVariableAsync(string variableName, int value)
        {
            // Write Integer Variable (정수 변수 쓰기)
            await SendCommandAsync($"{KeyenceCommands.INTEGER_WRITE_TO_VARIABLE},{variableName},{value}");
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task EnableTriggerInputAsync(bool enable)
        {
            // Enable/Disable Trigger Input (트리거 입력 활성화/비활성화)
            int value = enable ? 1 : 0;
            await SendCommandAsync($"{KeyenceCommands.ENABLE_DISABLE_TRIGGER_INPUT},{value}");
        }

        /// <summary>
        /// 응답은 DataReceived 이벤트로 수신됨
        /// </summary>
        public async Task ReadTriggerAcceptanceAsync()
        {
            // Read Trigger Acceptance Status (트리거 수신 상태 읽기)
            await SendCommandAsync(KeyenceCommands.READ_TRIGGER_ACCEPTANCE);
        }

        /// <summary>
        /// 백그라운드에서 키엔스로부터의 데이터를 계속 대기
        /// </summary>
        public async Task StartListeningAsync()
        {
            if (isListening)
            {
                Console.WriteLine("Already listening");
                return;
            }

            if (!IsConnected)
                throw new InvalidOperationException("Not connected to Keyence controller");

            isListening = true;
            listeningCts = new CancellationTokenSource();

            listeningTask = ListenerWorkerAsync(listeningCts.Token);
            await Task.CompletedTask;
        }

        /// <summary>
        /// 백그라운드 리스너 워커 - 계속해서 키엔스로부터 데이터를 읽음
        /// </summary>
        private async Task ListenerWorkerAsync(CancellationToken cancellationToken)
        {
            byte[] buffer = new byte[1024];

            try
            {
                while (!cancellationToken.IsCancellationRequested && isListening)
                {
                    try
                    {
                        int bytesRead = await stream.ReadAsync(buffer, 0, buffer.Length, cancellationToken);

                        if (bytesRead == 0)
                        {
                            // 연결 끊김
                            Console.WriteLine("Connection closed by server");
                            isConnected = false;
                            isListening = false;
                            break;
                        }

                        string rawData = Encoding.ASCII.GetString(buffer, 0, bytesRead).Trim();

                        // 데이터 수신 이벤트 발생
                        OnDataReceived(new KeyenceDataReceivedEventArgs
                        {
                            RawData = rawData,
                            ReceivedTime = DateTime.Now,
                            ParsedData = rawData.Split(',')
                        });
                    }
                    catch (OperationCanceledException)
                    {
                        // 취소 요청 받음
                        break;
                    }
                    catch (IOException ex)
                    {
                        Console.WriteLine($"Connection error in listener: {ex.Message}");
                        isConnected = false;
                        isListening = false;
                        break;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Unexpected error in listener: {ex.Message}");
                isListening = false;
            }
        }

        /// <summary>
        /// DataReceived 이벤트 발생
        /// </summary>
        protected virtual void OnDataReceived(KeyenceDataReceivedEventArgs e)
        {
            DataReceived?.Invoke(this, e);
        }

        public void Dispose()
        {
            StopListeningAsync().Wait();
            Disconnect();
            stream?.Dispose();
            tcpClient?.Dispose();
            listeningCts?.Dispose();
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
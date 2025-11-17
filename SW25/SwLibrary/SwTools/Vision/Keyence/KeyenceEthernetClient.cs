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
                case 03:
                    return "Auto calibration is being executed or the auto calibration file is not being exited";
                case 22:
                    return "The number of command parameters or the range is invalid";
                default:
                    return $"Unknown error code: {errorCode}";
            }
        }

        public async Task<string> ReadDataAsync(string deviceName)
        {
            string command = $"RD {deviceName}";
            var response = await SendCommandAsync(command);
            return response.IsSuccess ? response.Data[0] : throw new Exception(response.ErrorMessage);
        }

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
            var response = await SendCommandAsync("RS");
            return response.IsSuccess ? response.Data[0] : throw new Exception(response.ErrorMessage);
        }

        public async Task<bool> SetControllerModeAsync(string mode)
        {
            string command = $"MS {mode}";
            var response = await SendCommandAsync(command);
            return response.IsSuccess;
        }

        public async Task<KeyenceResponse> ExecuteAutoCalibrationAsync()
        {
            return await SendCommandAsync(KeyenceCommands.AUTO_CALIBRATION_EXECUTE);
        }

        public async Task<KeyenceResponse> CancelAutoCalibrationAsync()
        {
            return await SendCommandAsync(KeyenceCommands.AUTO_CALIBRATION_CANCEL);
        }

        public async Task<KeyenceResponse> CheckAutoCalibrationResultAsync()
        {
            return await SendCommandAsync(KeyenceCommands.AUTO_CALIBRATION_RESULT);
        }

        public async Task<KeyenceResponse> TriggerAsync()
        {
            return await SendCommandAsync(KeyenceCommands.TRIGGER);
        }

        public async Task<KeyenceResponse> ResetErrorAsync()
        {
            return await SendCommandAsync(KeyenceCommands.ERROR_RESET);
        }

        public async Task<KeyenceResponse> GetErrorAsync()
        {
            return await SendCommandAsync(KeyenceCommands.GET_ERROR);
        }

        public async Task<KeyenceResponse> ChangeSceneAsync(int sceneNumber)
        {
            return await SendCommandAsync($"{KeyenceCommands.CHANGE_SCENE} {sceneNumber}");
        }

        public async Task<KeyenceResponse> ChangeBankAsync(int bankNumber)
        {
            return await SendCommandAsync($"{KeyenceCommands.BANK_CHANGE} {bankNumber}");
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
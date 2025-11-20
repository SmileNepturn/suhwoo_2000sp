using System;
using System.Threading.Tasks;

namespace SwTools.Vision.Keyence
{
    public class KeyenceVisionExample
    {
        private KeyenceVisionManager _visionManager;

        public KeyenceVisionExample(string ipAddress, int port = 8501)
        {
            var settings = new KeyenceConnectionSettings
            {
                IpAddress = ipAddress,
                Port = port,
                Timeout = 5000,
                RetryCount = 3,
                RetryDelay = 1000
            };

            _visionManager = new KeyenceVisionManager(settings);
        }

        public async Task<bool> RunBasicInspectionExample()
        {
            try
            {
                Console.WriteLine("Connecting to Keyence Vision System...");
                bool connected = await _visionManager.ConnectWithRetryAsync();

                if (!connected)
                {
                    Console.WriteLine($"Connection failed: {_visionManager.StatusMessage}");
                    return false;
                }

                Console.WriteLine($"Connection successful: {_visionManager.StatusMessage}");

                await _visionManager.SetControllerModeAsync(ControllerMode.Run);
                Console.WriteLine($"Mode set: {_visionManager.StatusMessage}");

                Console.WriteLine("Executing inspection trigger...");
                bool triggerSuccess = await _visionManager.TriggerInspectionAsync();

                if (!triggerSuccess)
                {
                    Console.WriteLine($"Trigger failed: {_visionManager.StatusMessage}");
                    return false;
                }

                await Task.Delay(2000);

                await _visionManager.GetInspectionResultAsync("DM200");
                Console.WriteLine("Inspection result read command sent - check DataReceived event for response");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception occurred: {ex.Message}");
                return false;
            }
            finally
            {
                _visionManager.Disconnect();
                Console.WriteLine($"Connection terminated: {_visionManager.StatusMessage}");
            }
        }

        public async Task<bool> RunAdvancedInspectionExample()
        {
            try
            {
                bool connected = await _visionManager.ConnectWithRetryAsync();
                if (!connected) return false;

                await _visionManager.ChangeSceneAsync(1);
                Console.WriteLine($"Scene changed: {_visionManager.StatusMessage}");

                await _visionManager.WriteDeviceValueAsync("DM100", 1);
                Console.WriteLine($"Inspection ready signal sent: {_visionManager.StatusMessage}");

                await Task.Delay(500);

                bool calibrationResult = await _visionManager.ExecuteAutoCalibrationAsync();
                if (calibrationResult)
                {
                    Console.WriteLine("Automatic calibration started");
                    await Task.Delay(3000);
                }

                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine($"Starting inspection {i + 1} time...");

                    bool triggerResult = await _visionManager.TriggerInspectionAsync();
                    if (!triggerResult)
                    {
                        Console.WriteLine($"Trigger failed: {_visionManager.StatusMessage}");
                        continue;
                    }

                    await Task.Delay(1500);

                    string[] resultRegisters = { "DM200", "DM201", "DM202" };
                    foreach (string register in resultRegisters)
                    {
                        await _visionManager.ReadDeviceValueAsync(register);
                        Console.WriteLine($"{register}: read command sent");
                    }

                    await Task.Delay(1000);
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Advanced inspection exception: {ex.Message}");
                return false;
            }
            finally
            {
                _visionManager.Disconnect();
            }
        }

        public async Task<bool> MonitorInspectionResults(int inspectionCount = 10)
        {
            try
            {
                bool connected = await _visionManager.ConnectWithRetryAsync();
                if (!connected) return false;

                Console.WriteLine($"Starting monitoring for {inspectionCount} inspections...");

                int okCount = 0;
                int ngCount = 0;

                for (int i = 0; i < inspectionCount; i++)
                {
                    await _visionManager.TriggerInspectionAsync();
                    await Task.Delay(2000);

                    await _visionManager.GetInspectionResultAsync();
                    Console.WriteLine($"Inspection {i + 1}: read command sent - check DataReceived for result");

                    await Task.Delay(500);
                }

                Console.WriteLine($"\nInspection complete - OK: {okCount}, NG: {ngCount}");
                Console.WriteLine($"Yield: {(double)okCount / inspectionCount * 100:F1}%");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Monitoring exception: {ex.Message}");
                return false;
            }
            finally
            {
                _visionManager.Disconnect();
            }
        }

        public void Dispose()
        {
            _visionManager?.Dispose();
        }
    }

    public static class KeyenceVisionHelper
    {
        public static async Task<bool> QuickConnectionTest(string ipAddress, int port = 8501)
        {
            using (var manager = new KeyenceVisionManager(ipAddress, port))
            {
                bool connected = await manager.ConnectAsync();
                Console.WriteLine($"Connection test result: {manager.StatusMessage}");

                if (connected)
                {
                    await manager.GetControllerStatusAsync();
                    Console.WriteLine($"Controller status request sent");
                    manager.Disconnect();
                }

                return connected;
            }
        }

        public static async Task<string> QuickInspection(string ipAddress, int port = 8501, int sceneNumber = 1)
        {
            using (var manager = new KeyenceVisionManager(ipAddress, port))
            {
                bool connected = await manager.ConnectWithRetryAsync();
                if (!connected) return null;

                await manager.ChangeSceneAsync(sceneNumber);
                await manager.TriggerInspectionAsync();
                await Task.Delay(2000);

                await manager.GetInspectionResultAsync();
                manager.Disconnect();

                return "Command sent - check DataReceived for result";
            }
        }

        public static async Task<bool> QuickCalibration(string ipAddress, int port = 8501)
        {
            using (var manager = new KeyenceVisionManager(ipAddress, port))
            {
                bool connected = await manager.ConnectAsync();
                if (!connected) return false;

                bool calibrationResult = await manager.ExecuteAutoCalibrationAsync();
                manager.Disconnect();

                return calibrationResult;
            }
        }
    }
}
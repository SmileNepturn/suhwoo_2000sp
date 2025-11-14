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
                Console.WriteLine("키엔스 비전 시스템 연결 중...");
                bool connected = await _visionManager.ConnectWithRetryAsync();

                if (!connected)
                {
                    Console.WriteLine($"연결 실패: {_visionManager.StatusMessage}");
                    return false;
                }

                Console.WriteLine($"연결 성공: {_visionManager.StatusMessage}");

                await _visionManager.SetControllerModeAsync(ControllerMode.Run);
                Console.WriteLine($"모드 설정: {_visionManager.StatusMessage}");

                Console.WriteLine("검사 트리거 실행...");
                bool triggerSuccess = await _visionManager.TriggerInspectionAsync();

                if (!triggerSuccess)
                {
                    Console.WriteLine($"트리거 실패: {_visionManager.StatusMessage}");
                    return false;
                }

                await Task.Delay(2000);

                string result = await _visionManager.GetInspectionResultAsync("DM200");
                if (result != null)
                {
                    Console.WriteLine($"검사 결과: {result}");
                    Console.WriteLine($"판정: {(result == "0" ? "OK" : "NG")}");
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"예외 발생: {ex.Message}");
                return false;
            }
            finally
            {
                _visionManager.Disconnect();
                Console.WriteLine($"연결 종료: {_visionManager.StatusMessage}");
            }
        }

        public async Task<bool> RunAdvancedInspectionExample()
        {
            try
            {
                bool connected = await _visionManager.ConnectWithRetryAsync();
                if (!connected) return false;

                await _visionManager.ChangeSceneAsync(1);
                Console.WriteLine($"씬 변경: {_visionManager.StatusMessage}");

                await _visionManager.WriteDeviceValueAsync("DM100", 1);
                Console.WriteLine($"검사 준비 신호 전송: {_visionManager.StatusMessage}");

                await Task.Delay(500);

                bool calibrationResult = await _visionManager.ExecuteAutoCalibrationAsync();
                if (calibrationResult)
                {
                    Console.WriteLine("자동 캘리브레이션 시작됨");
                    await Task.Delay(3000);
                }

                for (int i = 0; i < 5; i++)
                {
                    Console.WriteLine($"검사 {i + 1}회 시작...");

                    bool triggerResult = await _visionManager.TriggerInspectionAsync();
                    if (!triggerResult)
                    {
                        Console.WriteLine($"트리거 실패: {_visionManager.StatusMessage}");
                        continue;
                    }

                    await Task.Delay(1500);

                    string[] resultRegisters = { "DM200", "DM201", "DM202" };
                    foreach (string register in resultRegisters)
                    {
                        string value = await _visionManager.ReadDeviceValueAsync(register);
                        Console.WriteLine($"{register}: {value}");
                    }

                    await Task.Delay(1000);
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"고급 검사 예외: {ex.Message}");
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

                Console.WriteLine($"{inspectionCount}회 검사 모니터링 시작...");

                int okCount = 0;
                int ngCount = 0;

                for (int i = 0; i < inspectionCount; i++)
                {
                    await _visionManager.TriggerInspectionAsync();
                    await Task.Delay(2000);

                    string result = await _visionManager.GetInspectionResultAsync();
                    if (result == "0")
                    {
                        okCount++;
                        Console.WriteLine($"검사 {i + 1}: OK");
                    }
                    else
                    {
                        ngCount++;
                        Console.WriteLine($"검사 {i + 1}: NG (결과: {result})");
                    }

                    await Task.Delay(500);
                }

                Console.WriteLine($"\n검사 완료 - OK: {okCount}, NG: {ngCount}");
                Console.WriteLine($"수율: {(double)okCount / inspectionCount * 100:F1}%");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"모니터링 예외: {ex.Message}");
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
                Console.WriteLine($"연결 테스트 결과: {manager.StatusMessage}");

                if (connected)
                {
                    string status = await manager.GetControllerStatusAsync();
                    Console.WriteLine($"컨트롤러 상태: {status}");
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

                string result = await manager.GetInspectionResultAsync();
                manager.Disconnect();

                return result;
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
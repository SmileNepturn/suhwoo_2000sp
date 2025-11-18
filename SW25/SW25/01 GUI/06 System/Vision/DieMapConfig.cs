using System;
using System.IO;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace SW25.GUI
{
    /// <summary>
    /// Die Map 시스템 설정 관리 클래스
    /// - 현재 디바이스명 저장/로드
    /// - JSON 파일 기반 영속성
    /// </summary>
    public static class DieMapConfig
    {
        private const string CONFIG_FILE = "diemap_config.json";

        /// <summary>
        /// 저장된 현재 디바이스명을 조회합니다.
        /// 설정 파일이 없으면 기본값 "Device_Default" 반환
        /// </summary>
        /// <returns>현재 디바이스명</returns>
        public static string GetCurrentDeviceName()
        {
            try
            {
                string configPath = GetConfigPath();

                if (File.Exists(configPath))
                {
                    string json = File.ReadAllText(configPath);
                    var config = JsonConvert.DeserializeObject<DieMapConfigData>(json);

                    if (config != null && !string.IsNullOrEmpty(config.CurrentDeviceName))
                    {
                        return config.CurrentDeviceName;
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DieMapConfig] 설정 로드 오류: {ex.Message}");
            }

            return "Device_Default";
        }

        /// <summary>
        /// 현재 디바이스명을 저장합니다.
        /// </summary>
        /// <param name="deviceName">저장할 디바이스명</param>
        public static void SetCurrentDeviceName(string deviceName)
        {
            try
            {
                string configPath = GetConfigPath();
                var config = new DieMapConfigData
                {
                    CurrentDeviceName = deviceName,
                    SavedTime = DateTime.Now
                };

                string json = JsonConvert.SerializeObject(config, Formatting.Indented);
                File.WriteAllText(configPath, json);

                System.Diagnostics.Debug.WriteLine($"[DieMapConfig] 설정 저장: {deviceName}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DieMapConfig] 설정 저장 오류: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 설정 파일의 전체 경로를 반환합니다.
        /// 애플리케이션 시작 디렉토리에 저장됨
        /// </summary>
        /// <returns>설정 파일 전체 경로</returns>
        private static string GetConfigPath()
        {
            string appBaseDir = AppDomain.CurrentDomain.BaseDirectory;
            return Path.Combine(appBaseDir, CONFIG_FILE);
        }

        /// <summary>
        /// 설정 파일이 존재하는지 확인합니다.
        /// </summary>
        /// <returns>존재 여부</returns>
        public static bool ConfigExists()
        {
            return File.Exists(GetConfigPath());
        }

        /// <summary>
        /// 설정 파일을 삭제합니다. (초기화 목적)
        /// </summary>
        public static void DeleteConfig()
        {
            try
            {
                string configPath = GetConfigPath();
                if (File.Exists(configPath))
                {
                    File.Delete(configPath);
                    System.Diagnostics.Debug.WriteLine("[DieMapConfig] 설정 파일 삭제 완료");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[DieMapConfig] 설정 파일 삭제 오류: {ex.Message}");
                throw;
            }
        }

        /// <summary>
        /// 설정 데이터 구조
        /// </summary>
        private class DieMapConfigData
        {
            [JsonProperty("currentDeviceName")]
            public string CurrentDeviceName { get; set; }

            [JsonProperty("savedTime")]
            public DateTime SavedTime { get; set; }
        }
    }
}

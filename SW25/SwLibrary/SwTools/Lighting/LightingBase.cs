using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Lighting
{
    public class LightingBase
    {
        protected string PATH;
        protected readonly Dictionary<int, ILighting> _lightingMap = new Dictionary<int, ILighting>();
        protected readonly Dictionary<int, LightingSetting> _settingMap = new Dictionary<int, LightingSetting>();

        public LightingBase(string configPath = @"Config\Lighting.json")
        {
            PATH = Path.GetFullPath(configPath);

            // 디렉토리가 없으면 생성
            var directory = Path.GetDirectoryName(PATH);
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }
        }

        /// <summary>
        /// 지정된 번호의 조명 설정을 가져옵니다
        /// </summary>
        /// <param name="num">조명 번호</param>
        /// <returns>조명 설정</returns>
        public LightingSetting GetSetting(int num)
        {
            if (!_settingMap.ContainsKey(num))
            {
                _settingMap[num] = new LightingSetting();
            }
            return _settingMap[num];
        }

        /// <summary>
        /// 지정된 번호의 조명 컨트롤러를 가져옵니다
        /// </summary>
        /// <param name="num">조명 번호</param>
        /// <returns>조명 컨트롤러</returns>
        public ILighting GetLighting(int num)
        {
            if (!_lightingMap.ContainsKey(num))
            {
                var setting = GetSetting(num);
                _lightingMap[num] = new LightingController(setting);
            }
            return _lightingMap[num];
        }

        /// <summary>
        /// 조명 설정을 업데이트합니다
        /// </summary>
        /// <param name="num">조명 번호</param>
        /// <param name="setting">새로운 설정</param>
        public void UpdateSetting(int num, LightingSetting setting)
        {
            _settingMap[num] = setting;

            // 기존 컨트롤러가 있다면 제거
            if (_lightingMap.ContainsKey(num))
            {
                _lightingMap[num].Dispose();
                _lightingMap.Remove(num);
            }
        }

        /// <summary>
        /// 모든 조명 설정을 파일로 저장합니다
        /// </summary>
        public void Save()
        {
            try
            {
                var json = new JsonFileSerializer<Dictionary<int, LightingSetting>>();
                json.Save(PATH, _settingMap);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"조명 설정 저장 실패: {ex.Message}");
            }
        }

        /// <summary>
        /// 파일에서 조명 설정을 로드합니다
        /// </summary>
        public void Load()
        {
            try
            {
                if (!File.Exists(PATH))
                {
                    // 기본 설정으로 초기화
                    InitializeDefaultSettings();
                    Save();
                    return;
                }

                var json = new JsonFileSerializer<Dictionary<int, LightingSetting>>();
                var loaded = json.Load(PATH);

                if (loaded != null && loaded.Count > 0)
                {
                    _settingMap.Clear();
                    foreach (var kvp in loaded)
                    {
                        _settingMap[kvp.Key] = kvp.Value;
                    }
                }
                else
                {
                    InitializeDefaultSettings();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"조명 설정 로드 실패: {ex.Message}");
                InitializeDefaultSettings();
            }
        }

        /// <summary>
        /// 기본 설정으로 초기화합니다
        /// </summary>
        public void InitializeDefaultSettings()
        {
            _settingMap.Clear();

            // 기본 조명 설정 (Vision용 1개)
            _settingMap[1] = new LightingSetting
            {
                Port = "COM1",
                BaudRate = 19200,
                ConnectionTimeout = 5000,
                ReadTimeout = 1000,
                WriteTimeout = 1000,
                RetryCount = 3,
                RetryInterval = 100,
                AutoReconnect = true,
                DebugMode = false,
                InitialBrightness = new Dictionary<int, int>
                {
                    { 1, 0 },
                    { 2, 0 },
                    { 3, 0 },
                    { 4, 0 }
                }
            };
        }

        /// <summary>
        /// 모든 조명 연결을 닫습니다
        /// </summary>
        public void CloseAll()
        {
            foreach (var lighting in _lightingMap.Values)
            {
                try
                {
                    lighting.Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"조명 연결 종료 오류: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 모든 조명을 해제합니다
        /// </summary>
        public void DisposeAll()
        {
            foreach (var lighting in _lightingMap.Values)
            {
                try
                {
                    lighting.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"조명 해제 오류: {ex.Message}");
                }
            }
            _lightingMap.Clear();
        }

        /// <summary>
        /// 지정된 조명이 연결되어 있는지 확인합니다
        /// </summary>
        /// <param name="num">조명 번호</param>
        /// <returns>연결 상태</returns>
        public bool IsConnected(int num)
        {
            if (!_lightingMap.ContainsKey(num))
                return false;

            return _lightingMap[num].IsOpen;
        }

        /// <summary>
        /// 조명 연결을 시도합니다
        /// </summary>
        /// <param name="num">조명 번호</param>
        /// <returns>연결 성공 여부</returns>
        public bool Connect(int num)
        {
            try
            {
                var lighting = GetLighting(num);
                return lighting.Open();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"조명 {num} 연결 실패: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 조명 연결을 해제합니다
        /// </summary>
        /// <param name="num">조명 번호</param>
        public void Disconnect(int num)
        {
            if (_lightingMap.ContainsKey(num))
            {
                try
                {
                    _lightingMap[num].Close();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"조명 {num} 연결 해제 실패: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 등록된 모든 조명 번호를 가져옵니다
        /// </summary>
        /// <returns>조명 번호 목록</returns>
        public List<int> GetAllLightingNumbers()
        {
            return _settingMap.Keys.ToList();
        }
    }
}
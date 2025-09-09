using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Spindle
{
    public class SplInitSetting
    {
        /// <summary>
        /// 프로그램 상에서 사용하는 축 ID
        /// </summary>
        public int SwID;
        /// <summary>
        /// 제어기에서 사용하는 축 ID (드리어버에서 설정한 ID)
        /// </summary>
        public int HwID;
        /// <summary>
        /// 제어기에서 사용하는 슬레이브 ID
        /// </summary>
        public int SlaveID;
        /// <summary>
        /// 이름
        /// </summary>
        public string Name;
        /// <summary>
        /// 사용유무
        /// </summary>
        public bool Use;
        /// <summary>
        /// 현재 스핀들의 최대 정격전류 [A]
        /// </summary>
        public double MaxCurrent;
    }

    public class SplRuntimeSetting
    {
        /// <summary>
        /// 최대 적용 속도 [rpm]
        /// </summary>
        public double MaxVel;
        /// <summary>
        /// 최소 적용 속도 [rpm]
        /// </summary>
        public double MinVel;
    }

    public class SplSetting
    {
        public SplInitSetting Init { get; set; } = new SplInitSetting();
        public SplRuntimeSetting Runtime { get; set; } = new SplRuntimeSetting();
    }

    public class SplBase
    {
        protected string PATH;
        protected readonly Dictionary<int, ISpl> _axisMap = new Dictionary<int, ISpl>();
        protected readonly Dictionary<int, SplSetting> _settingMap = new Dictionary<int, SplSetting>();

        public ISpl GetSpl(int num)
        {
            return _axisMap[num];
        }

        public SplRuntimeSetting GetRunSetting(int num)
        {
            return _settingMap[num].Runtime;
        }

        public SplInitSetting GetInitSetting(int num)
        {
            return _settingMap[num].Init;
        }

        public void Save()
        {
            var json = new JsonFileSerializer<Dictionary<int, SplSetting>>();
            json.Save(PATH, _settingMap);
        }

        public void Load()
        {
            if (!File.Exists(PATH))
            {
                Save();
                return;
            }

            var json = new JsonFileSerializer<Dictionary<int, SplSetting>>();
            var loaded = json.Load(PATH);
            if (loaded != null && loaded.Count > 0)
            {
                _settingMap.CopyFromDeep(loaded);
            }
        }
    }
}

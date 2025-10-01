using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Probe
{
    public class ProbeSetting
    {
        public string Port;
        public int BaudRate;

        /// <summary>
        /// 두번째 프로브
        /// </summary>
        public string Port2;
        public int BaudRate2;
    }

    public class ProbeBase
    {
        protected string PATH;
        protected readonly Dictionary<int, IProbe> _probeMap = new Dictionary<int, IProbe>();
        protected readonly Dictionary<int, ProbeSetting> _settingMap = new Dictionary<int, ProbeSetting>();

        public ProbeSetting GetSetting(int num)
        {
            return _settingMap[num];
        }

        public IProbe GetProbe(int num)
        {
            return _probeMap[num];
        }

        public void Save()
        {
            var json = new JsonFileSerializer<Dictionary<int, ProbeSetting>>();
            json.Save(PATH, _settingMap);
        }

        public void Load()
        {
            if (!File.Exists(PATH))
            {
                Save();
                return;
            }

            var json = new JsonFileSerializer<Dictionary<int, ProbeSetting>>();
            var loaded = json.Load(PATH);
            if (loaded != null && loaded.Count > 0)
            {
                _settingMap.CopyFromDeep(loaded);
            }
        }
    }
}

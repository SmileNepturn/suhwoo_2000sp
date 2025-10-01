using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Laser
{
    public class LaserSetting
    {
        public int Index;
        public int HeadCount = 3;

        public string Ip;
        public int Port;

        /// <summary>
        /// 레이저 2번째
        /// </summary>
        public string Ip2; 
        public int Port2;

        public int Timeout;
    }

    public class LaserBase : IDisposable
    {
        protected string _path;
        protected Dictionary<int, ILaser> _laserMap = new Dictionary<int, ILaser>();
        protected Dictionary<int, LaserSetting> _settingMap = new Dictionary<int, LaserSetting>();
        public int Count { get; protected set; }

        public void Dispose()
        {
            foreach (ILaser laser in _laserMap.Values)
            {
                laser.Close();
            }
        }

        public void Save()
        {
            var json = new JsonFileSerializer<Dictionary<int, LaserSetting>>();
            json.Save(_path, _settingMap);
        }

        public void Load()
            {
            if (!File.Exists(_path))
            {
                Save();
                return;
            }

            var json = new JsonFileSerializer<Dictionary<int, LaserSetting>>();
            var loaded = json.Load(_path);
            if (loaded != null && loaded.Count > 0)
            {
                _settingMap.CopyFromDeep(loaded);
            }
        }

        public ILaser GetLaser(int ctrl)
        {
            return _laserMap[ctrl];
        }

        public LaserSetting GetSetting(int ctrl)
        {
            return _settingMap[ctrl];
        }
    }
}

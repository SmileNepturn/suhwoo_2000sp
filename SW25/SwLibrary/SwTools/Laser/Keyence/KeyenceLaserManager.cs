using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using SwTools.Laser.Keyence;

namespace SwTools.Laser
{
    public class KeyenceManager : LaserBase, ILaserManager
    {
        public KeyenceManager(int ctrlCount, string path)
        {
            _path = path;
            Count = ctrlCount;

            for (int i = 0; i < Count; i++)
            {
                _settingMap[i] = new LaserSetting
                {
                    Index = i,
                };
            }

            Load();

            for (int i = 0; i < Count; i++)
            {
                _laserMap[i] = new KeyenceLaser(i, _settingMap[i]);
            }
        }

        public async Task<string> GetDataAsync(int ctrl)
        {
            if (!_laserMap.ContainsKey(ctrl))
            {
                return $"ERROR : Invalid controller number.";
            }

            return await _laserMap[ctrl].GetStorageDataAsync();
        }

        /// <summary>
        /// 비동기로 스토리지 데이트 획득 후 획득된 데이터 결과
        /// </summary>
        /// <param name="ctrl"></param>
        /// <returns>[헤더번호, 데이터]</returns>
        public TLaserDataSingle[,] GetAsyncData(int ctrl)
        {
            if (!_laserMap.ContainsKey(ctrl)) return null;
            return _laserMap[ctrl].AsyncData;
        }
    }
}

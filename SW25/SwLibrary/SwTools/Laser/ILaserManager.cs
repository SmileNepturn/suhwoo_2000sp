using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Laser
{
    public interface ILaserManager
    {
        ILaser GetLaser(int ctrl);
        LaserSetting GetSetting(int ctrl);
        Task<string> GetDataAsync(int ctrl);
        TLaserDataSingle[,] GetAsyncData(int ctrl);
    }
}

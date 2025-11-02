using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.Laser
{
    public struct TLaserDataSingle
    {
        public double Value;
        public bool IsValid;
    }

    public interface ILaser
    {
        int ID { get; }

        bool IsOpen{ get; }

        bool IsStoraging { get; }

        TLaserDataSingle[,] AsyncData{ get; }

        string Open(int retry);

        string Close();

        string Read(out double[] vals);

        string Reset(int outNo = 0);

        /// <summary>
        /// 스토리지에 데이터 획득 시작
        /// </summary>
        /// <returns></returns>
        string Start();

        /// <summary>
        /// 스토리지에 데이터 획득 종료
        /// </summary>
        /// <returns></returns>
        string Stop();

        /// <summary>
        /// 스토리지 비우기
        /// </summary>
        /// <returns></returns>
        string Clear();

        string LoadProgram(int prog);

        Task<string> GetStorageDataAsync();

        void GetStorageData();
    }
}

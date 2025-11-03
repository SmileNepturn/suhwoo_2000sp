using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using SwTools.Laser;

namespace SwTools.Laser.Keyence
{
    public class VrLaser : ILaser
    {
        public int ID { get; private set; }
        public bool IsOpen{ get; private set; }

        public bool IsStoraging { get; private set; }

        private TLaserDataSingle[,] _asyncData;
        /// <summary>
        /// 스토리지 데이터 [헤드번호, 데이터갯수]
        /// </summary>
        public TLaserDataSingle[,] AsyncData => _asyncData;

        private LaserSetting _setting;

        public VrLaser(int id, LaserSetting setting)
        {
            _setting = setting;
            ID = (id < 0) ? 0 : id;
        }

        public string Open(int retry = 1)
        {
            IsOpen = true;

            return Define.SUCCESS;
        }

        public string Close()
        {
            
            _SetLog("Communication close success.");
            return Define.SUCCESS;
        }

        /// <summary>
        /// 현재값을 읽어옴.
        /// </summary>
        /// <param name="vals">설정된 헤드 갯수만큼 배열 생성</param>
        /// <returns></returns>
        public string Read(out double[] vals)
        {
            vals = new double[_setting.HeadCount];  // 헤드 갯수만큼 배열 할당
            

            _SetLog($"Get measurement data success.");
            return Define.SUCCESS;
        }

        /// <summary>
        /// OUT 신호의 데이터를 초기화
        /// </summary>
        /// <param name="outNo">0이면 전체, 1~8</param>
        /// <returns></returns>
        public string Reset(int outNo = 0)
        {
            
            return Define.SUCCESS;
        }

        public string Start()
        {
            

            return Define.SUCCESS;
        }

        public string Stop()
        {
            

            return Define.SUCCESS;
        }

        public string Clear()
        {
           

            _SetLog($"Storage clear.");
            return Define.SUCCESS;
        }

        public string LoadProgram(int prog)
        {
            

            _SetLog($"Load program success.  Number : {prog}");
            return Define.SUCCESS;
        }

        private string _GetStorageDataAsync()
        {
            return Define.SUCCESS;
        }

        public Task<string> GetStorageDataAsync()
        {
            return Task.Run(() => _GetStorageDataAsync());
        }

        public void GetStorageData()
        {
            _asyncData = new TLaserDataSingle[_setting.HeadCount, 20000];
            for (int i = 0; i < _setting.HeadCount; i++)
            {                
                for (int j = 0; j < 1000; j++)
                {
                    Random random = new Random();
                    int val = random.Next(3000, 3100);
                    TLaserDataSingle data = new TLaserDataSingle
                    {
                        IsValid = true,
                        Value = val / 1000.0
                    };
                    _asyncData[i, j] = data;
                }

                for (int k = 1000; k < 20000; k++)
                {
                    Random random = new Random();
                    int val = random.Next(10000, 10200);
                    TLaserDataSingle data = new TLaserDataSingle
                    {
                        IsValid = true,
                        Value = val / 1000.0
                    };
                    _asyncData[i, k] = data;
                }
            }      
        }

        private void _SetLog(string msg)
        {
            
        }
    }
}

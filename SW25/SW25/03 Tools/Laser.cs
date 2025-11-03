using SwTools.Laser;
using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public static class Laser
    {
        private static ILaserManager _manager;
        public static ILaserManager Manager => _manager;

        public static void Initialize()
        {
            if (Data.IsVirtual)
            {
                _manager = new VrLaserManager(Globals.STAGE_COUNT, Paths.TOOLS_LASER);
                for (int i = 0; i < Globals.STAGE_COUNT; i++)
                {
                    _GetVirtualData(i);
                }
            }
            else
            { 
                _manager = new KeyenceManager(Globals.STAGE_COUNT, Paths.TOOLS_LASER); 
            }

            // 등록된 laser 수 만큼 장치를 열어준다.
            for (int i = 0; i < Globals.STAGE_COUNT; i++)
            {
                _manager.GetLaser(i).Open(3);
            }
        }

        // 열려진 장치를 닫는다.
        public static void Close()
        {
            // 등록된 laser 수 만큼 장치를 열어준다.
            for (int i = 0; i < Globals.STAGE_COUNT; i++)
            {
                _manager.GetLaser(i).Close();
            }
        }

        private static void _GetVirtualData(int nIdx)
        {
            Data.Grind[nIdx].MeaKey = new List<string> { "BEFORE", "MEASURE1", "MEASURE2", "MEASURE3", "MEASURE4", "AFTER" };

            for (int a = 0; a < 6; a++)
            {
                _manager.GetLaser(nIdx).GetStorageData();

                Data.Grind[nIdx].InitLsrData(Data.Grind[nIdx].MeaKey[a], 20000);
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        Data.Grind[nIdx].LsrRaw[Data.Grind[nIdx].MeaKey[a]][i].Datas[j] = new TLaserPoint
                        {
                            Index = j,
                            Value = _manager.GetLaser(nIdx).AsyncData[i, j].Value,
                            IsValid = true,
                            Area = -1,
                        };
                    }

                    for (int k = 1000; k < 20000; k++)
                    {
                        if (a == 0)
                        {
                            Data.Grind[nIdx].LsrRaw[Data.Grind[nIdx].MeaKey[a]][i].Datas[k] = new TLaserPoint
                            {
                                Index = k,
                                Value = _manager.GetLaser(nIdx).AsyncData[i, k].Value,
                                IsValid = true,
                                Area = 1,
                            };
                        }
                        else
                        {
                            Data.Grind[nIdx].LsrRaw[Data.Grind[nIdx].MeaKey[a]][i].Datas[k] = new TLaserPoint
                            {
                                Index = k,
                                Value = Data.Grind[nIdx].LsrRaw[Data.Grind[nIdx].MeaKey[0]][i].Datas[k].Value - (a * 0.01),
                                IsValid = true,
                                Area = 1,
                            };
                        }

                        Data.Grind[nIdx].LsrRaw[Data.Grind[nIdx].MeaKey[a]][i].UiStrip.Add(Data.Grind[nIdx].LsrRaw[Data.Grind[nIdx].MeaKey[a]][i].Datas[k].Value);
                    }
                }
            }
        }
    }
}

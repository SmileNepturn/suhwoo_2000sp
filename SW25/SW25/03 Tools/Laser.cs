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
                _manager = new VrLaserManager(Globals.GRIND_COUNT, Paths.TOOLS_LASER);
                _GetVirtualData();
            }
            else
            { _manager = new KeyenceManager(Globals.GRIND_COUNT, Paths.TOOLS_LASER); }

            _manager.GetLaser(0).Open();
        }

        private static void _GetVirtualData()
        {
            Data.Grind[0].MeaKey = new List<string> { "BEFORE", "MEASURE1", "MEASURE2", "MEASURE3", "MEASURE4", "AFTER" };
            for (int a = 0; a < 6; a++)
            {
                _manager.GetLaser(0).GetStorageData();

                Data.Grind[0].InitLaserData(Data.Grind[0].MeaKey[a], 20000);
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        Data.Grind[0].LsrData[Data.Grind[0].MeaKey[a]][i].Datas[j] = new TLaserPoint
                        {
                            Index = j,
                            Value = _manager.GetLaser(0).AsyncData[i, j].Value,
                            IsValid = true,
                            Area = -1,
                        };
                        Data.Grind[0].LsrData[Data.Grind[0].MeaKey[a]][i].UiTable.Add(Data.Grind[0].LsrData[Data.Grind[0].MeaKey[a]][i].Datas[j].Value);
                    }

                    for (int k = 1000; k < 20000; k++)
                    {
                        if (a == 0)
                        {
                            Data.Grind[0].LsrData[Data.Grind[0].MeaKey[a]][i].Datas[k] = new TLaserPoint
                            {
                                Index = k,
                                Value = _manager.GetLaser(0).AsyncData[i, k].Value,
                                IsValid = true,
                                Area = 1,
                            };
                        }
                        else
                        {
                            Data.Grind[0].LsrData[Data.Grind[0].MeaKey[a]][i].Datas[k] = new TLaserPoint
                            {
                                Index = k,
                                Value = Data.Grind[0].LsrData[Data.Grind[0].MeaKey[0]][i].Datas[k].Value - (a * 0.01),
                                IsValid = true,
                                Area = 1,
                            };
                        }

                        Data.Grind[0].LsrData[Data.Grind[0].MeaKey[a]][i].UiStrip.Add(Data.Grind[0].LsrData[Data.Grind[0].MeaKey[a]][i].Datas[k].Value);
                    }
                }
            }
        }
    }
}

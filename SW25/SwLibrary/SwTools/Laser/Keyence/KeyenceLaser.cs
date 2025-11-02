using System;
using System.Collections.Generic;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using SwTools.Laser;

namespace SwTools.Laser.Keyence
{
    public sealed class PinnedObject : IDisposable
    {
        private GCHandle _Handle;

        public IntPtr Pointer
        {
            get { return _Handle.AddrOfPinnedObject(); }
        }

        public PinnedObject(object target)
        {
            _Handle = GCHandle.Alloc(target, GCHandleType.Pinned);
        }

        public void Dispose()
        {
            _Handle.Free();
            _Handle = new GCHandle();
        }
    }

    public class KeyenceLaser : ILaser
    {
        // >B 230503 : Laser for IPG
        private const int MaxRequestDataLengthEx = 40960000;
        // Maximum number of acquired data per time
        private const int MaxMeasurementDataCountPerTimeEx = 400000; // LaserManager.MAX_LASER_DATA_NUM_EX 값과 일치시킴 (샘플링 주기 200 us 설정 시 80 초 분량)

        private int _unit = 0;

        private Thread _thread;

        public int ID { get; private set; }
        public bool IsOpen{ get; private set; }

        public bool IsStoraging { get; private set; }

        private TLaserDataSingle[,] _asyncData;
        /// <summary>
        /// 스토리지 데이터 [헤드번호, 데이터갯수]
        /// </summary>
        public TLaserDataSingle[,] AsyncData => _asyncData;

        private LaserSetting _setting;

        public KeyenceLaser(int id, LaserSetting setting)
        {
            _setting = setting;
            ID = (id < 0) ? 0 : id;

            _thread = new Thread(() => GetStorageDataAsync());
        }

        public string Open(int retry = 3)
        {
            CL3IF_ETHERNET_SETTING setting = new CL3IF_ETHERNET_SETTING
            {
                portNo = (ushort)_setting.Port,
                reserved = new byte[2],
            };
            setting.reserved[0] = 0x00;
            setting.reserved[1] = 0x00;

            if (!_IsValidIP(_setting.Ip, out setting.ipAddress))
            {
                IsOpen = false;
                return $"ERROR : Invalid connection info.  IP Address : {_setting.Ip}";
            }

            int ret = 0;
            for (int i = 0; i < retry; i++)
            {
                ret = NativeMethods.CL3IF_OpenEthernetCommunication(ID, ref setting, (uint)_setting.Timeout);
                if (ret == NativeMethods.CL3IF_RC_OK)
                {
                    IsOpen = true;
                    _GetUnit();
                    _SetLog("Communication success.");
                    _SetLog($">> IP : {_setting.Ip}");
                    _SetLog($">> Port : {_setting.Port}");
                    return Define.SUCCESS;
                }
            }

            IsOpen = false;
            return _SetError($"Comunication fail.  Code : {ret}");
        }

        public string Close()
        {
            if (_thread != null)
            {
                _thread.Join();
                _thread.Abort();
                _thread = null;
            }

            if (IsOpen)
            {
                int ret = NativeMethods.CL3IF_CloseCommunication(ID);
                if (ret != NativeMethods.CL3IF_RC_OK)
                {
                    return _SetError($"Communication close fail.  Code : {ret}");
                }
            }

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
            byte[] buffer = new byte[MaxRequestDataLengthEx]; // 4MB
            using (PinnedObject pin = new PinnedObject(buffer))
            {
                
                CL3IF_MEASUREMENT_DATA meaData = new CL3IF_MEASUREMENT_DATA();
                meaData.outMeasurementData = new CL3IF_OUTMEASUREMENT_DATA[_setting.HeadCount];
                meaData.addInfo = (CL3IF_ADD_INFO)Marshal.PtrToStructure(pin.Pointer, typeof(CL3IF_ADD_INFO));

                int ret = NativeMethods.CL3IF_GetMeasurementData(ID, pin.Pointer);
                if (ret != NativeMethods.CL3IF_RC_OK)
                {
                    return _SetError($"Get measurement data fail. Code : {ret}");
                }

                int readPosition = Marshal.SizeOf(typeof(CL3IF_ADD_INFO));
                for (int i = 0; i < _setting.HeadCount; i++)
                {
                    meaData.outMeasurementData[i] = (CL3IF_OUTMEASUREMENT_DATA)Marshal.PtrToStructure(pin.Pointer + readPosition, typeof(CL3IF_OUTMEASUREMENT_DATA));
                    readPosition += Marshal.SizeOf(typeof(CL3IF_OUTMEASUREMENT_DATA));
                    vals[i] = _ToDouble(meaData.outMeasurementData[i].measurementValue);
                    _SetLog($"OUT {i} value : {vals[i]}");
                }

                // [SAMPLE]
                // 10187333               : meaData.addInfo.triggerCount
                // 0                      : meaData.addInfo.pulseCount
                // -7056                  : meaData.outMeasurementData[i].measurementValue
                // CL3IF_VALUE_INFO_VALID : meaData.outMeasurementData[i].valueInfo)
                // 2                      : meaData.outMeasurementData[i].judgeResult
            }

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
            if (outNo < 0 || outNo > 8)
            {
                return _SetError($"Invalid OUT number.  OUT : {outNo}");
            }

            CL3IF_OUTNO eOut;
            switch (outNo)
            {
                default:
                case 0:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_ALL;
                    break;
                case 1:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_01;
                    break;
                case 2:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_02;
                    break;
                case 3:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_03;
                    break;
                case 4:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_04;
                    break;
                case 5:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_05;
                    break;
                case 6:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_06;
                    break;
                case 7:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_07;
                    break;
                case 8:
                    eOut = CL3IF_OUTNO.CL3IF_OUTNO_08;
                    break;
            }

            int ret = NativeMethods.CL3IF_ResetMulti(ID, eOut);
            if (ret != NativeMethods.CL3IF_RC_OK)
            {
                return _SetError($"Reset OUT signal fail.  Code :{ret}");
            }

            _SetLog($"Reset success.  OUT : {outNo}");
            return Define.SUCCESS;
        }

        public string Start()
        {
            int ret = NativeMethods.CL3IF_StartStorage(ID);
            if (ret != NativeMethods.CL3IF_RC_OK)
            {
                IsStoraging = false;
                return _SetError($"Start storage fail.  Code : {ret}");
            }
            else
            {
                IsStoraging = true;
                _SetLog($"Storage start.");
            }

            return Define.SUCCESS;
        }

        public string Stop()
        {
            if (_thread != null)
            {
                _thread.Abort();
            }

            int ret = NativeMethods.CL3IF_StopStorage(ID);
            if (ret != NativeMethods.CL3IF_RC_OK)
            {
                return _SetError($"Stop storage fail.  Code : {ret}");
            }
            else
            {
                IsStoraging = false;
                _SetLog($"Storage stop.");
            }

            return Define.SUCCESS;
        }

        public string Clear()
        {
            int ret = NativeMethods.CL3IF_ClearStorageData(ID);
            if (ret != NativeMethods.CL3IF_RC_OK)
            {
                return _SetError($"Clear storage fail.  Code : {ret}");
            }

            _SetLog($"Storage clear.");
            return Define.SUCCESS;
        }

        public string LoadProgram(int prog)
        {
            string err = Define.SUCCESS;
           
            if (prog >= byte.MinValue && prog <= byte.MaxValue)
            {
                byte progByte = (byte)prog;
                int ret = NativeMethods.CL3IF_SwitchProgram(ID, progByte);
                if (ret != NativeMethods.CL3IF_RC_OK)
                {
                    return _SetError($"ERROR : Switch program fail.  Code : {ret}");
                }
            }
            else
            {
                return _SetError($"Invalid program number.  Number : {prog}");
            }

            _SetLog($"Load program success.  Number : {prog}");
            return err;
        }

        /// <summary>
        /// 샘플링 주기 설정
        /// </summary>
        /// <param name="prog"></param>
        /// <param name="period">0.0001/0.0002/0.0005/0.001(기본값)</param>
        /// <returns></returns>
        public string SetSamplingPeriod(int prog, double period)
        {
            if (prog >= byte.MinValue && prog <= byte.MaxValue)
            {
                return _SetError($"Invalid program number.  Number : {prog}");
            }

            byte progByte = (byte)prog;
            CL3IF_SAMPLINGCYCLE sampling;
            switch (period)
            {
                case 0.0001: { sampling = CL3IF_SAMPLINGCYCLE.CL3IF_SAMPLINGCYCLE_100USEC; } break;
                case 0.0002: { sampling = CL3IF_SAMPLINGCYCLE.CL3IF_SAMPLINGCYCLE_200USEC; } break;
                case 0.0005: { sampling = CL3IF_SAMPLINGCYCLE.CL3IF_SAMPLINGCYCLE_500USEC; } break;
                case 0.001: { sampling = CL3IF_SAMPLINGCYCLE.CL3IF_SAMPLINGCYCLE_1000USEC; } break;
                default: { sampling = CL3IF_SAMPLINGCYCLE.CL3IF_SAMPLINGCYCLE_1000USEC; } break;
            }

            int ret = NativeMethods.CL3IF_SetSamplingCycle(ID, progByte, sampling);
            if (ret != NativeMethods.CL3IF_RC_OK)
            {
                return _SetError($"Set sampling cycle fail. Code : {ret}");
            }

            _SetLog($"Set sampling period success.  Number : {prog}  Period : {period}");
            return Define.SUCCESS;
        }

        public string GetDataSingle(int outNo, uint begin, uint count, out int getCount, out TLaserDataSingle[] datas)
        {
            getCount = 0;
            datas = new TLaserDataSingle[1];

            if (outNo < 0 || outNo > 7)
            {
                return _SetError($"Invalid OUT number.  OUT No : {outNo}");
            }

            if (count <= 0)
            {
                return _SetError($"Request data count is invalid value.  Count : {count}");
            }
            else if (count > MaxMeasurementDataCountPerTimeEx)
            {
                return _SetError($"Request data count is too large.  Count : {count}/{MaxMeasurementDataCountPerTimeEx}");
            }

            IsStoraging = true;

            byte[] buffer = new byte[MaxRequestDataLengthEx]; // 4MB
            uint nextIndex = 0;
            uint obtainedDataCount = 0;
            CL3IF_OUTNO outTarget = 0;
            using (PinnedObject pin = new PinnedObject(buffer))
            {
                int ret = NativeMethods.CL3IF_GetStorageData(ID, begin, count, out nextIndex, out obtainedDataCount, out outTarget, pin.Pointer);
                if (ret != NativeMethods.CL3IF_RC_OK)
                {
                    return _SetError($"Get storage data fail.  Code : {ret}");
                }

                _SetLog("Get storage data success.");
                _SetLog($">> Next index : {nextIndex}");
                _SetLog($">> Obtained data count : {obtainedDataCount}");
                _SetLog($">> OUT Target : {outTarget}");

                List<int> outTargetList = _ConvertOutTargetList(outTarget);
                if (outTargetList.Count != _setting.HeadCount) // Keyence Output 설정 => 0: OUT01, 1: OUT02, 2: OUT03, 3: OUT04
                {
                    return _SetError($"Target list count invalid. OUTPUT count : {outTargetList.Count}");
                }

                datas = new TLaserDataSingle[obtainedDataCount];
                getCount = (int)obtainedDataCount;

                int readPosition = 0;
                for (int i = 0; i < obtainedDataCount; i++)
                {
                    CL3IF_MEASUREMENT_DATA meaData = new CL3IF_MEASUREMENT_DATA();
                    meaData.outMeasurementData = new CL3IF_OUTMEASUREMENT_DATA[outTargetList.Count];
                    meaData.addInfo = (CL3IF_ADD_INFO)Marshal.PtrToStructure(pin.Pointer + readPosition, typeof(CL3IF_ADD_INFO));
                    readPosition += Marshal.SizeOf(typeof(CL3IF_ADD_INFO));

                    // [SAMPLE]
                    // 10187333               : meaData.addInfo.triggerCount
                    // 0                      : meaData.addInfo.pulseCount
                    // -7056                  : meaData.outMeasurementData[i].measurementValue
                    // CL3IF_VALUE_INFO_VALID : meaData.outMeasurementData[i].valueInfo)
                    // 2                      : meaData.outMeasurementData[i].judgeResult

                    for (int j = 0; j < outTargetList.Count; j++)
                    {
                        meaData.outMeasurementData[j] = (CL3IF_OUTMEASUREMENT_DATA)Marshal.PtrToStructure(pin.Pointer + readPosition, typeof(CL3IF_OUTMEASUREMENT_DATA));
                        readPosition += Marshal.SizeOf(typeof(CL3IF_OUTMEASUREMENT_DATA));

                        if (j == outNo)
                        {
                            datas[i].Value = _ToDouble(meaData.outMeasurementData[j].measurementValue);
                            // High, Low 판정 => Invalid 취급
                            datas[i].IsValid = ((CL3IF_VALUE_INFO)meaData.outMeasurementData[j].valueInfo == CL3IF_VALUE_INFO.CL3IF_VALUE_INFO_VALID) &&
                                               ((CL3IF_JUDGE_RESULT)meaData.outMeasurementData[j].judgeResult == CL3IF_JUDGE_RESULT.CL3IF_JUDGE_RESULT_GO);
                        }
                    }
                }

            }

            IsStoraging = false;
            _SetLog($"Get storage data success.  Begin index : {begin}  Count : {getCount}");
            return Define.SUCCESS;
        }

        public string GetData(uint begin, uint count, out int getCount, out TLaserDataSingle[,] datas)
        {
            getCount = 0;
            datas = new TLaserDataSingle[_setting.HeadCount, 1];

            if (count <= 0)
            {
                return _SetError($"Request data count is invalid value.  Count : {count}");
            }
            else if (count > MaxMeasurementDataCountPerTimeEx)
            {
                return _SetError($"Request data count is too large.  Count : {count}/{MaxMeasurementDataCountPerTimeEx}");
            }

            IsStoraging = true;

            byte[] buffer = new byte[MaxRequestDataLengthEx]; // 4MB
            uint nextIndex = 0;
            uint obtainedDataCount = 0;
            CL3IF_OUTNO outTarget = CL3IF_OUTNO.CL3IF_OUTNO_ALL;
            datas = new TLaserDataSingle[_setting.HeadCount, count];

            uint remainCnt = count;
            uint startIndex = begin;

            List<int> outTargetList = _ConvertOutTargetList(outTarget);
            if (outTargetList.Count != _setting.HeadCount) // Keyence Output 설정 => 0: OUT01, 1: OUT02, 2: OUT03, 3: OUT04
            {
                return _SetError($"Target list count invalid. OUTPUT count : {outTargetList.Count}");
            }

            // 데이터 개수가 많으면 한번에 읽어오는 양이 정해져있음 약 5000개
            // 반복적으로 수행하며, 남은양이 없을때까지 데이터 취득
            while (remainCnt > 0)
            {
                using (PinnedObject pin = new PinnedObject(buffer))
                {
                    int ret = NativeMethods.CL3IF_GetStorageData(ID, startIndex, count, out nextIndex, out obtainedDataCount, out outTarget, pin.Pointer);
                    if (ret != NativeMethods.CL3IF_RC_OK)
                    {
                        return _SetError($"Get storage data fail.  Code : {ret}");
                    }

                    getCount += (int)obtainedDataCount;
                    remainCnt -= obtainedDataCount;

                    _SetLog("Get storage data success.");
                    _SetLog($">> Next index:{nextIndex}");
                    _SetLog($">> Obtained data count:{obtainedDataCount}");
                    _SetLog($">> OUT Target:{outTarget}");
                    _SetLog($">> Remain count:{remainCnt}");

                    int readPosition = 0;
                    for (int i = 0; i < obtainedDataCount; i++)
                    {
                        CL3IF_MEASUREMENT_DATA meaData = new CL3IF_MEASUREMENT_DATA
                        {
                            outMeasurementData = new CL3IF_OUTMEASUREMENT_DATA[_setting.HeadCount],
                            addInfo = (CL3IF_ADD_INFO)Marshal.PtrToStructure(pin.Pointer + readPosition, typeof(CL3IF_ADD_INFO))
                        };
                        readPosition += Marshal.SizeOf(typeof(CL3IF_ADD_INFO));

                        // [SAMPLE]
                        // 10187333               : meaData.addInfo.triggerCount
                        // 0                      : meaData.addInfo.pulseCount
                        // -7056                  : meaData.outMeasurementData[i].measurementValue
                        // CL3IF_VALUE_INFO_VALID : meaData.outMeasurementData[i].valueInfo)
                        // 2                      : meaData.outMeasurementData[i].judgeResult

                        for (int j = 0; j < _setting.HeadCount; j++)
                        {
                            meaData.outMeasurementData[j] = (CL3IF_OUTMEASUREMENT_DATA)Marshal.PtrToStructure(pin.Pointer + readPosition, typeof(CL3IF_OUTMEASUREMENT_DATA));
                            readPosition += Marshal.SizeOf(typeof(CL3IF_OUTMEASUREMENT_DATA));

                            datas[j, startIndex + i].Value = _ToDouble(meaData.outMeasurementData[j].measurementValue);
                            // High, Low 판정 => Invalid 취급
                            datas[j, startIndex + i].IsValid = ((CL3IF_VALUE_INFO)meaData.outMeasurementData[j].valueInfo == CL3IF_VALUE_INFO.CL3IF_VALUE_INFO_VALID) &&
                                                        ((CL3IF_JUDGE_RESULT)meaData.outMeasurementData[j].judgeResult == CL3IF_JUDGE_RESULT.CL3IF_JUDGE_RESULT_GO);
                        }
                    }

                    startIndex = nextIndex;
                }
            }

            IsStoraging = false;
            _SetLog($"Get storage data success.  Begin index : {begin}  Count : {getCount}");
            return Define.SUCCESS;
        }

        private string _GetStorageDataAsync()
        {
            _SetLog("Get storage data async.");
            uint begin = 0;
            uint end = 0;
            int count = 0;
            int ret = NativeMethods.CL3IF_GetStorageIndex(ID, CL3IF_SELECTED_INDEX.CL3IF_SELECTED_INDEX_OLDEST, out begin);
            if (ret != NativeMethods.CL3IF_RC_OK)
            {
                return _SetError($"Get storage index fail(OLDEST).  Code : {ret}");
            }
            ret = NativeMethods.CL3IF_GetStorageIndex(ID, CL3IF_SELECTED_INDEX.CL3IF_SELECTED_INDEX_NEWEST, out end);
            if (ret != NativeMethods.CL3IF_RC_OK)
            {
                return _SetError($"Get storage index fail(NEWEST).  Code : {ret}");
            }
            count = (int)(end - begin);
            _SetLog($">>> Begin index : {begin}");
            _SetLog($">>> End index : {end}");
            _SetLog($">>> Count : {count}");

            _asyncData = new TLaserDataSingle[_setting.HeadCount, count];

            int getCount = 0;

            return GetData(begin, (uint)count, out getCount, out _asyncData);
        }

        public Task<string> GetStorageDataAsync()
        {
            return Task.Run(() => _GetStorageDataAsync());
        }

        public void GetStorageData()
        {
            IsStoraging = true;
            if (_thread.IsAlive)
            {
                _thread.Abort();
                _thread = null;
            }
            _thread = new Thread(() => GetStorageDataAsync());
            _thread.Start();
        }

        private void _SetLog(string msg)
        {
            
        }

        private string _SetError(string err)
        {
            IsStoraging = false;
            _SetLog($"ERROR : {err}");
            return err;
        }

        private bool _IsValidIP(string ip, out byte[] addrs)
        {
            addrs = new byte[4];
            if (string.IsNullOrEmpty(ip)) return false;

            IPAddress addr;
            if (!IPAddress.TryParse(ip, out addr))
            {
                return false;
            }
            else
            {
                addrs = addr.GetAddressBytes();
                return true;
            }
        }

        private List<int> _ConvertOutTargetList(CL3IF_OUTNO outNo)
        {
            byte mask = 1;
            List<int> outList = new List<int>();
            for (int i = 0; i < _setting.HeadCount; i++)
            {
                if (((ushort)outNo & mask) != 0)
                {
                    outList.Add(i + 1);
                }
                mask = (byte)(mask << 1);
            }
            return outList;
        }

        private void _GetUnit()
        {
            CL3IF_DISPLAYUNIT unit;
            NativeMethods.CL3IF_GetDisplayUnit(ID, 0, 0, out unit);

            switch (unit)
            {
                default:
                    _unit = 10000;
                    break;
                case CL3IF_DISPLAYUNIT.CL3IF_DISPLAYUNIT_0_01MM:
                case CL3IF_DISPLAYUNIT.CL3IF_DISPLAYUNIT_0_001MM:
                case CL3IF_DISPLAYUNIT.CL3IF_DISPLAYUNIT_0_0001MM:
                case CL3IF_DISPLAYUNIT.CL3IF_DISPLAYUNIT_0_00001MM:
                    _unit = 100 * (int)Math.Pow(10, (int)unit);
                    break;
            }
        }

        private double _ToDouble(int val)
        {
            int round = _unit.ToString().Length - 1;
            return Math.Round((double)val / _unit, round);
        }
    }
}

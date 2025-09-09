using SwUtil;
using SwUtil.Files;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace SwTools.IO.WMX3
{
    public class VrIoManager : IoBase, IIoManager
    {
        private VrIo _io;
        public VrIoManager(string path, string pathAnl = "")
        {
            PATH = path;
            PATH_ANALOG = pathAnl;
            _Load();
            if (PATH_ANALOG != "")
            { LoadAnalog(); }

            _io = new VrIo();
        }
        public string Open()
        {
            return Define.SUCCESS;
        }

        public string Close()
        {
            return Define.SUCCESS;
        }

        public bool Get(int swAddr)
        {
            var map = _ioMap[swAddr];
            if (map == null) return false;

            byte[] array = swAddr < 10000 ? _io.Input : _io.Output;
            if (map.Addr >= array.Length) return false;

            bool value = (array[map.Addr] & (1 << map.Bit)) != 0;
            return map.Reverse ? !value : value;
        }

        public bool Get(int hwByte, int bit, bool isIn = true)
        {
            byte[] array = isIn ? _io.Input : _io.Output;
            if (array.Length < hwByte) return false;

            bool value = (array[hwByte] & (1 << bit)) != 0;
            return value;
        }

        public byte[] GetBytes(int hwByte, int size, bool isIn = true)
        {
            byte[] ret = new byte[size];

            byte[] array = isIn ? _io.Input : _io.Output;
            int available = array.Length - hwByte;
            int length = Math.Min(size, available);

            if (length > 0)
                Array.Copy(array, hwByte, ret, 0, length);

            return ret;
        }

        public double GetAnalog(int swAddr, int unit)
        {
            if (!_anMap.ContainsKey(swAddr))
            { return 0; }

            AnSetting setting = _anMap[swAddr];
            byte[] ret = new byte[setting.Size];

            var map = _anMap[swAddr];
            if (map == null) return 0;

            byte[] array = _io.Input;
            int available = array.Length - map.Addr;
            int length = Math.Min(setting.Size, available);

            if (length > 0)
                Array.Copy(array, setting.Addr, ret, 0, length);

            int val = BitConverter.ToInt16(ret, 0);
            if (val <= setting.OffAnalog) return setting.OffDigital;
            if (val >= setting.OnAnalog) return setting.OnDigital;

            return setting.OffDigital + ((val - setting.OffAnalog) / (setting.OnAnalog - setting.OffAnalog)) * (setting.OnDigital - setting.OffDigital);
        }

        /// <summary>
        /// 현재 값에서 반대로 신호
        /// </summary>
        /// <param name="swAddr"></param>
        public void Set(int swAddr)
        {
            var map = _ioMap[swAddr];
            if (map == null) return;

            byte[] array = swAddr < 10000 ? _io.Input : _io.Output;
            if (map.Addr >= array.Length) return;

            if (swAddr < 10000)
            {
                _io._input[map.Addr] ^= (byte)(1 << map.Bit); // XOR
            }
            else
            {
                _io.Output[map.Addr] ^= (byte)(1 << map.Bit); // XOR
            }
        }

        public void Set(int swAddr, bool value)
        {
            var map = _ioMap[swAddr];
            if (map == null) return;

            byte[] array = swAddr < 10000 ? _io.Input : _io.Output;
            if (map.Addr >= array.Length) return;

            // Reverse 적용
            bool actual = map.Reverse ? !value : value;

            byte mask = (byte)(1 << map.Bit);

            if (swAddr < 10000)
            {
                if (actual)
                    _io._input[map.Addr] |= mask;   // 비트 On
                else
                    _io._input[map.Addr] &= (byte)~mask; // 비트 Off
            }
            else
            {
                if (actual)
                    _io.Output[map.Addr] |= mask;   // 비트 On
                else
                    _io.Output[map.Addr] &= (byte)~mask; // 비트 Off
            }
        }

        public void Set(int hwByte, int bit, bool isIn)
        {
            byte mask = (byte)(1 << bit);

            bool value = !Get(hwByte, bit, isIn);

            if (isIn)
            {
                if (value)
                    _io._input[hwByte] |= mask;   // 비트 On
                else
                    _io._input[hwByte] &= (byte)~mask; // 비트 Off
            }
            else
            {
                if (value)
                    _io.Output[hwByte] |= mask;   // 비트 On
                else
                    _io.Output[hwByte] &= (byte)~mask; // 비트 Off
            }
        }

        public void Set(int hwByte, int bit, bool value, bool isIn)
        {
            byte mask = (byte)(1 << bit);

            if (isIn)
            {
                if (value)
                    _io._input[hwByte] |= mask;   // 비트 On
                else
                    _io._input[hwByte] &= (byte)~mask; // 비트 Off
            }
            else
            {
                if (value)
                    _io.Output[hwByte] |= mask;   // 비트 On
                else
                    _io.Output[hwByte] &= (byte)~mask; // 비트 Off
            }
        }

        public async Task PulseOut(int swAddr, int durationMs)
        {
            Set(swAddr, true);
            await Task.Delay(durationMs);
            Set(swAddr, false);
        }
    }
}

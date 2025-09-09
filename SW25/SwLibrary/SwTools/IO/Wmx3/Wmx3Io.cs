using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SwTools.IO.WMX3
{
    public class Wmx3Io : Wmx3Controller, IDisposable
    {
        private readonly int MAX_BYTE_COUNT = Define.MAX_IO_BIT / 8;
        private Thread _thread;
        private bool _isLoop = true;

        private byte[] _input;
        public byte[] Input => _input;
        public byte[] Output => _getOut;
        private byte[] _getOut;

        public Wmx3Io()
        {
            _input = new byte[MAX_BYTE_COUNT];
            _getOut = new byte[MAX_BYTE_COUNT];

            _thread = new Thread(new ThreadStart(_Loop));
            _thread.Start();
        }

        private void _Loop()
        {
            while (_isLoop)
            {
                if (!IsOpen) { continue; }

                // input 데이터 획득
                _io.GetInBytesEx(0, MAX_BYTE_COUNT, ref _input);
                // output 데이터 전달
                //_io.SetOutBytesEx(0, MAX_BYTE_COUNT, Output);
                // output 데이터 획득
                _io.GetOutBytesEx(0, MAX_BYTE_COUNT, ref _getOut);

                Thread.Sleep(1);
            }
        }

        public void Dispose()
        {
            _isLoop = false;
            if (_thread != null && _thread.IsAlive)
            {
                _thread.Abort(); // 또는 플래그 사용해 루프 종료 유도
            }
            _thread = null;
        }

        public void SetOut(int addr, int bit, bool act)
        {
            _io.SetOutBitEx(addr, bit, Convert.ToByte(act));
        }
    }
}

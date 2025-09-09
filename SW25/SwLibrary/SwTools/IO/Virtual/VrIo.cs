using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SwTools.IO.WMX3
{
    public class VrIo : IDisposable
    {
        private readonly int MAX_BYTE_COUNT = Define.MAX_IO_BIT / 8;
        private Thread _thread;
        private bool _isLoop = true;

        public byte[] _input;
        public byte[] Input => _input;
        public byte [] Output { get; set; }

        public VrIo()
        {
            _input = new byte[MAX_BYTE_COUNT];
            Output = new byte[MAX_BYTE_COUNT];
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
    }
}

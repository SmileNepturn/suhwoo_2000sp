using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SwTools.Probe
{
    public class VrProbe : IProbe
    {
        private readonly object _lock = new object();
        private bool _isMeasure = false;

        private bool _isOpen;
        public bool IsOpen => _isOpen;

        public bool IsRecv { get; private set; }

        public string Raw { get; private set; }

        public double Value { get; private set; }

        public VrProbe()
        {

        }

        public bool Open()
        {
            _isOpen = true;
            return _isOpen;
        }

        public bool Open(string port, int baud)
        {
            _isOpen = true;
            return _isOpen;
        }

        public void Close()
        {
            _isOpen = false;
        }

        public void Dispose()
        {
            Close();
        }

        public async Task<string> MeasureAsync(int timeoutMs = 5000)
        {
            return await Task.Run(() =>
            {
                lock (_lock)
                {
                    try
                    {
                        return "";
                    }
                    catch (Exception ex)
                    {
                        return $"ERROR : {ex.Message}";
                    }
                }
            });
        }

        public void Measure()
        {
            Value = 0;
            _isMeasure = false;
            IsRecv = true;
        }

        public void Write(string msg)
        {
            if (IsOpen)
            {
                IsRecv = false;
                _isMeasure = false;
            }
        }

        public string Read()
        {
            return "";
        }

    }
}

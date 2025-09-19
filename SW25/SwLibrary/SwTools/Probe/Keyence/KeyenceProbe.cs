using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SwTools.Probe.Keyence
{
    public class KeyenceProbe : IProbe
    {
        private SerialPort _serial;
        private readonly object _lock = new object();
        private bool _isMeasure = false;
        private ProbeSetting _setting;

        public bool IsOpen => _serial?.IsOpen ?? false;

        public bool IsRecv { get; private set; }

        public string Raw { get; private set; }

        public double Value { get; private set; }

        public KeyenceProbe(ProbeSetting setting)
        {
            _setting = setting;
        }

        public bool Open()
        {
            _serial = new SerialPort(_setting.Port, _setting.BaudRate, Parity.None, 8, StopBits.One)
            {
                ReadTimeout = 1000,
                NewLine = "\r\n",
                Encoding = Encoding.ASCII
            };
            _serial.DataReceived += _port_DataReceived;
            _serial.Open();
            return _serial.IsOpen;
        }

        public bool Open(string port, int baud)
        {
            _serial = new SerialPort(port, baud, Parity.None, 8, StopBits.One)
            {
                ReadTimeout = 1000,
                NewLine = "\r\n",
                Encoding = Encoding.ASCII
            };
            _serial.DataReceived += _port_DataReceived;
            _serial.Open();
            return _serial.IsOpen;
        }

        private void _port_DataReceived(object sender, SerialDataReceivedEventArgs e)
        {
            Raw = _serial.ReadExisting();
            if (_isMeasure)
            {
                double data = 999.999;
                Value = data;
                string[] temp = Raw.Split(',');
                if (temp.Length > 3 && double.TryParse(temp[3], out data))
                {
                    Value = Math.Round(data, 3);
                }

                _isMeasure = false;
                IsRecv = true;
            }
        }

        public void Close()
        {
            _serial?.Close();
        }

        public void Dispose()
        {
            Close();
            _serial?.Dispose();
        }

        public async Task<string> MeasureAsync(int timeoutMs = 5000)
        {
            return await Task.Run(() =>
            {
                lock (_lock)
                {
                    try
                    {
                        Write("SR,00,000");

                        var sw = System.Diagnostics.Stopwatch.StartNew();
                        while (sw.ElapsedMilliseconds < timeoutMs)
                        {
                            if (_serial.BytesToRead > 0)
                            {
                                string response = _serial.ReadLine();
                                return response;
                            }
                            Thread.Sleep(10); // CPU 부하 방지
                        }
                        return "ERROR : timeout";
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
            Write("SR,00,000");
            _isMeasure = true;
            IsRecv = false;
        }

        public void Write(string msg)
        {
            if (IsOpen)
            {
                _serial.DiscardOutBuffer();
                _serial.WriteLine(msg);
                IsRecv = false;
                _isMeasure = false;
            }
        }

        public string Read()
        {
            return _serial?.ReadExisting();
        }

    }
}

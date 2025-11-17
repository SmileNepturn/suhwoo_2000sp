using Modbus.Device;
using System;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace SW25
{
    class Power_Meter //예시
    {
        private TcpClient _client;
        private ModbusIpMaster _master;
        private string _ip;
        private int _port;
        private byte _slaveId;

        public event Action<double, double, double> OnDataReceived;

        public Power_Meter(string ip, int port = 502, byte slaveId = 1)
        {
            _ip = ip;
            _port = port;
            _slaveId = slaveId;
        }

        public void Start()
        {
            Task.Run(() =>
            {
                Connect();

                while (true)
                {
                    try
                    {
                        // Raw 읽기 (주소는 예시)
                        ushort vRaw = _master.ReadInputRegisters(_slaveId, 0, 1)[0];
                        ushort cRaw = _master.ReadInputRegisters(_slaveId, 1, 1)[0];
                        ushort pRaw = _master.ReadInputRegisters(_slaveId, 2, 1)[0];

                        // 스케일링 (예시)
                        double voltage = vRaw / 10.0;
                        double current = cRaw / 1000.0;
                        double power = pRaw * 1.0;

                        OnDataReceived?.Invoke(voltage, current, power);
                    }
                    catch
                    {
                        // 통신 오류 발생 시 재시도 가능
                    }

                    Thread.Sleep(1000);
                }
            });
        }

        private void Connect()
        {
            _client = new TcpClient();
            _client.Connect(_ip, _port);
            _master = ModbusIpMaster.CreateIp(_client);
        }
    }
}

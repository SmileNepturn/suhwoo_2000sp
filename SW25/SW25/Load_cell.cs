using System;
using System.IO.Ports;
using System.Threading.Tasks;
using Modbus.Device;

namespace SW25
{
    class Load_cell
    {
        private SerialPort _port;
        private IModbusSerialMaster _master;
        private byte _slaveId;

        public event Action<int> OnNetDisplayChanged;
        public event Action<int, int> OnRelaySetpointChanged; // (index, value)

        public Load_cell(string comPort, int baudrate, byte slaveId = 1)
        {
            _slaveId = slaveId;

            _port = new SerialPort 
            {
                PortName = comPort,
                BaudRate = baudrate,
                DataBits = 8,
                Parity = Parity.None,
                StopBits = StopBits.One
            };
        }

        public void Start()
        {
            _port.Open();
            _master = ModbusSerialMaster.CreateRtu(_port);

            Task.Run(() =>
            {
                while (true)
                {
                    try
                    {
                        int netValue = ReadInt32_Input(30); // 30030~30031  
                        OnNetDisplayChanged?.Invoke(netValue);

                        // Setpoints는 읽기만 원할 경우 유지
                        int sp1 = ReadInt32_Holding(1);
                        int sp2 = ReadInt32_Holding(3);
                        int sp3 = ReadInt32_Holding(5);

                        OnRelaySetpointChanged?.Invoke(1, sp1);
                        OnRelaySetpointChanged?.Invoke(2, sp2);
                        OnRelaySetpointChanged?.Invoke(3, sp3);
                    }
                    catch
                    {
                        // 통신오류 무시하고 계속 시도
                    }

                    Task.Delay(200).Wait();
                }
            });
        }

        // ----------------------------------------------------
        // INT32 읽기 (Input Register – FC04)
        // Device Address = ModbusAddress - 30000
        // ----------------------------------------------------
        private int ReadInt32_Input(ushort deviceAddr)
        {
            ushort[] raw = _master.ReadInputRegisters(_slaveId, deviceAddr, 2);
            return ConvertInt32(raw);
        }

        // ----------------------------------------------------
        // INT32 읽기 (Holding Register – FC03)
        // Device Address = ModbusAddress - 40000
        // ----------------------------------------------------
        private int ReadInt32_Holding(ushort deviceAddr)
        {
            ushort[] raw = _master.ReadHoldingRegisters(_slaveId, deviceAddr, 2);
            return ConvertInt32(raw);
        }

        // ----------------------------------------------------
        // INT32 쓰기 (Relay Setpoint)
        // ----------------------------------------------------
        public void WriteRelaySetpoint(int index, int value)
        {
            ushort devAddr = 0;

            if (index == 1) devAddr = 1;  // 40002–40003
            if (index == 2) devAddr = 3;  // 40004–40005
            if (index == 3) devAddr = 5;  // 40006–40007

            ushort high = (ushort)((value >> 16) & 0xFFFF);
            ushort low = (ushort)(value & 0xFFFF);

            _master.WriteMultipleRegisters(_slaveId, devAddr, new ushort[] { high, low });
        }

        // ----------------------------------------------------
        // 2 × 16bit → INT32 변환
        // ----------------------------------------------------
        private int ConvertInt32(ushort[] raw)
        {
            uint combined = ((uint)raw[0] << 16) | raw[1];
            return unchecked((int)combined); // signed
        }
    }
}

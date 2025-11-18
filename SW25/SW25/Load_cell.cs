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

        public event Action<int> OnNetDisplayChanged;       // 실시간 부하값
        public event Action<int, int> OnSetpointRead;       // (index, value)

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

        // --------------------------
        // 통신 시작
        // --------------------------
        public void Start()
        {
            _port.Open();
            _master = ModbusSerialMaster.CreateRtu(_port);

            // 프로그램 시작 시 SP1~3을 1번만 읽어서 UI에 전달
            ReadAllSetpoints();

            // 실시간 부하 읽기용 루프 (200ms)
            Task.Run(() =>
            {
                while (true)
                {
                    try
                    {
                        int netValue = ReadInt32_Input(30);
                        OnNetDisplayChanged?.Invoke(netValue);
                    }
                    catch
                    {
                        // 통신 오류 무시
                    }

                    Task.Delay(200).Wait(); // 200ms 주기
                }
            });
        }

        // --------------------------
        // SP1,2,3 읽어서 UI 전달
        // --------------------------
        public void ReadAllSetpoints()
        {
            try
            {
                int sp1 = ReadInt32_Holding(1);
                int sp2 = ReadInt32_Holding(3);
                int sp3 = ReadInt32_Holding(5);

                OnSetpointRead?.Invoke(1, sp1);
                OnSetpointRead?.Invoke(2, sp2);
                OnSetpointRead?.Invoke(3, sp3);
            }
            catch
            {
            }
        }

        // --------------------------
        // INT32 읽기 (Input Register 30 = Net Load) 현재 Load 
        // --------------------------
        private int ReadInt32_Input(ushort deviceAddr)
        {
            ushort[] raw = _master.ReadInputRegisters(_slaveId, deviceAddr, 2);
            return ConvertInt32(raw);
        }

        // --------------------------
        // INT32 읽기 (Holding Register = Setpoints) 
        // --------------------------
        private int ReadInt32_Holding(ushort deviceAddr)
        {
            ushort[] raw = _master.ReadHoldingRegisters(_slaveId, deviceAddr, 2);
            return ConvertInt32(raw);
        }

        // --------------------------
        // INT32 쓰기 (SP1~3)
        // --------------------------
        public void WriteRelaySetpoint(int index, int value)
        {
            ushort devAddr = 0;

            if (index == 1) devAddr = 1;  // SP1 = 40002–40003
            if (index == 2) devAddr = 3;  // SP2 = 40004–40005
            if (index == 3) devAddr = 5;  // SP3 = 40006–40007

            ushort high = (ushort)((value >> 16) & 0xFFFF);
            ushort low = (ushort)(value & 0xFFFF);

            _master.WriteMultipleRegisters(_slaveId, devAddr, new ushort[] { high, low });

            // 쓰고 나서 다시 읽어서 UI에 전달
            ReadAllSetpoints();
        }

        // --------------------------
        // 16bit x2 → INT32
        // --------------------------
        private int ConvertInt32(ushort[] raw)
        {
            uint combined = ((uint)raw[0] << 16) | raw[1];
            return unchecked((int)combined);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwTools.IO;
using SwTools.IO.WMX3;

namespace SW25
{
    public enum EIo
    {
        #region Input
        X_MAIN_EMO_MAIN = 100,
        X_MAIN_EMO_RIGHT = 101,
        X_MAIN_EMO_REAR = 102,
        X_MAIN_EMO_LEFT = 103,
        X_MAIN_EMO_FRONT = 104,

        X_MAIN_DOOR1_UNLOCK = 105,     
        X_MAIN_DOOR2_UNLOCK = 106,     
        X_MAIN_DOOR3_UNLOCK = 107,     
        X_MAIN_DOOR4_UNLOCK = 108,     
        X_MAIN_DOOR5_UNLOCK = 109,     

        /// <summary>
        /// AUTO모드일때 ON, TEACH모드일때 OFF
        /// </summary>
        X_MAIN_SAFTY_MODE_KEY = 110,
        /// <summary>
        /// DOOR가 다 닫히면 ON, 하나라도열리면 OFF
        /// </summary>
        X_MAIN_SAFTY_GRINDER_DOOR = 111,

        X_MAIN_START_BUTTON = 112,
        X_MAIN_STOP_BUTTON = 113,
        X_MAIN_RESET_BUTTON = 114,

        X_MAIN_CONTROL_POWER_ON = 115,
        X_MAIN_SERVO_POWER_ON = 116,
        X_MAIN_SERVO_CONTROL_POWER_ON = 117,
        X_MAIN_SPINDLE_Z_POWER_ON = 118,
        X_MAIN_SPINDLE_POWER_ON = 119,
        X_MAIN_PUMP_POWER_ON = 120,
        X_MAIN_AIR1 = 141,
        X_MAIN_AIR2 = 142,
        X_MAIN_MANUAL_JIG_DETECT1 = 135,   // B
        X_MAIN_MANUAL_JIG_DETECT2 = 136,   // B
        X_MAIN_ELECTRICAL_BOX_CLOSE = 137,
        X_MAIN_ELECTRICAL_BOX_SMOKE_DETECT = 138,
        X_MAIN_ELECTRICAL_BOX_TEMP_ALARM = 139,

        X_GRIND_PUMP1_RUN = 121,
        X_GRIND_PUMP1_FLOW_LOW = 122,   // B
        X_GRIND_PUMP1_TEMP_HIGH = 123,  // B
        X_GRIND_PUMP1_OVERLOAD = 124,   // B
        X_GRIND_PUMP2_RUN = 125,
        X_GRIND_PUMP2_FLOW_LOW = 126,   // B
        X_GRIND_PUMP2_TEMP_HIGH = 127,  // B
        X_GRIND_PUMP2_OVERLOAD = 128,   // B
        X_GRIND_PUMP_LEAK = 129,
        X_GRIND_PUMP_WATERBOX_LEAK = 170,

        X_GRIND_WATERBOX_LEAK_LEFT = 130,
        X_GRIND_WATERBOX_LEAK_MIDDLE = 131,
        X_GRIND_WATERBOX_LEAK_RIGHT = 132,

        X_GRIND_TABLE_LEAK_FRONT = 133, // [A] Grind #1 Leak Check?
        X_GRIND_TABLE_LEAK_REAR = 134,  // [A] Grind #2 Leak Check?
        X_GRIND_TABLE_FLOW = 147,
        X_GRIND_TABLE_VACUUM1 = 150,
        X_GRIND_TABLE_VACUUM2 = 151,
        X_GRIND_TABLE_VACUUM_VALVE1_OPEN = 166,
        X_GRIND_TABLE_VACUUM_VALVE1_CLOSE = 167,
        X_GRIND_TABLE_VACUUM_VALVE2_OPEN = 168,
        X_GRIND_TABLE_VACUUM_VALVE2_CLOSE = 169,
        X_GRIND_TABLE_TEMP_ALARM = 140,

        X_GRIND_TCLEANER_FLOW = 144,
        X_GRIND_TCLEANER_UP = 162,
        X_GRIND_TCLEANER_DOWN = 163,

        X_GRIND_WHEEL_CLEANER_FLOW = 143,
        X_GRIND_GRINDING_WATER_FLOW = 145,
        X_GRIND_SPINDLE_WATER_FLOW = 146,
        X_GRIND_SPINDLE_COOLANT_FLOW = 149,

        X_GRIND_WHEEL_DETECT = 152, // B.
        X_GRIND_COVER_LEFT_CLOSE = 153,
        X_GRIND_COVER_RIGHT_CLOSE = 154,
        X_GRIND_PROBE_AMPLL = 155,
        X_GRIND_PROBE_AMPHH = 156,
        //X_GRIND_SHUTTER_FRONT_OPEN = 157,
        //X_GRIND_SHUTTER_FRONT_CLOSE = 158,
        //X_GRIND_SHUTTER_REAR_OPEN = 159,
        //X_GRIND_SHUTTER_REAR_CLOSE = 160,
        X_GRIND_WEIGHT_BALANCER_PRESSURE_DETECT = 161, //추가

        X_GRIND_TOOLSETTER_DETECT = 164, // B.
        X_GRIND_TOOLSETTER_OVERLOAD = 165, // B.

        #endregion

        #region Analog Input
        AI_AIR1 = 5000,
        AI_AIR2 = 5001,
        AI_WHEEL_CLEANER_FLOW = 5002,
        AI_TCLEANER_FLOW = 5003,
        AI_IPG_COOLANT_FLOW = 5004,
        AI_GRINDING_FLOW = 5005,
        AI_SPINDLE_FLOW = 5006,
        AI_TABLE_FLOW = 5007,
        AI_SPINDLE_COOLANT_OUT_FLOW = 5009,
        AI_TABLE_VACUUM1 = 5010,
        AI_TABLE_VACUUM2 = 5011,
        AI_WEIGHT_BALANCER_PRESSURE_DETECT = 5012,//추가
        AI_IPG_OUTPUT1 = 5013,
        AI_IPG_OUTPUT2 = 5014,
        #endregion

        #region Output
        Y_MAIN_TLAMP_RED_ON = 10000,
        Y_MAIN_TLAMP_YELLOW_ON = 10001,
        Y_MAIN_TLAMP_GREEN_ON = 10002,
        Y_MAIN_BUZZER_K1_ON = 10003,
        Y_MAIN_BUZZER_K2_ON = 10004,
        Y_MAIN_BUZZER_K3_ON = 10005,
        Y_MAIN_DOOR1_LOCK = 10006,
        Y_MAIN_DOOR2_LOCK = 10007,
        Y_MAIN_DOOR3_LOCK = 10008,
        Y_MAIN_DOOR4_LOCK = 10009,
        Y_MAIN_DOOR5_LOCK = 10010,
        Y_MAIN_SAFTY_KEY_LOCK = 10011,
        Y_MAIN_START_BUTTON_LAMP_ON = 10012,
        Y_MAIN_STOP_BUTTON_LAMP_ON = 10013,
        Y_MAIN_RESET_BUTTON_LAMP_ON = 10014,
        Y_MAIN_ROOM_LAMP_ON = 10015,

        Y_GRIND_PUMP1_RUN = 10016,
        Y_GRIND_PUMP2_RUN = 10017,

        Y_GRIND_TABLE_EJECT_ON = 10018,
        Y_GRIND_TABLE_WATER_ON = 10019,
        Y_GRIND_TABLE_VACUUM_VALVE1_OPEN = 10026,
        Y_GRIND_TABLE_VACUUM_VALVE1_CLOSE = 10027, //추가
        Y_GRIND_TABLE_VACUUM_VALVE2_OPEN = 10028,
        Y_GRIND_TABLE_VACUUM_VALVE2_CLOSE = 10029, //추가

        Y_GRIND_TOPCLEANER_WATER_ON = 10071,
        Y_GRIND_TCLEANER_WATER_BLOWER_ON = 10020,
        Y_GRIND_TCLEANER_DOWN = 10042,
        Y_GRIND_TCLEANER_UP = 10043,
        Y_GRIND_TCLEANER_AIR_BLOWER_ON = 10030, // 여기 이후 추가입니다.
        Y_GRIND_TCLEANER_AIR_BLOWER_OFF = 10031,

        Y_GRIND_GRINDING_WATER_ON = 10022,
        Y_GRIND_GRINDING_WATER_AIR_MIX1_ON = 10032,
        Y_GRIND_GRINDING_WATER_AIR_MIX1_OFF = 10033,
        Y_GRIND_GRINDING_WATER_AIR_MIX2_ON = 10034,
        Y_GRIND_GRINDING_WATER_AIR_MIX2_OFF = 10035,
        Y_GRIND_WHEEL_CLEANER_ON = 10070,
        Y_GRIND_SPINDLE_WATER_ON = 10023,
        Y_GRIND_SPINDLE_COOLANT_IN_ON = 10024,
        Y_GRIND_SPINDLE_COOLANT_OUT_ON = 10025,
        Y_GRIND_SPINDLE_WATER_AIR_ON = 10038,
        Y_GRIND_SPINDLE_WATER_AIR_OFF = 10039,

        Y_GRIND_PROBE_BLOWER_ON = 10040,
        Y_GRIND_PROBE_BLOWER_OFF = 10041,
        //Y_GRIND_PROBE_SHUTTER_OPEN = 10036,
        //Y_GRIND_PROBE_SHUTTER_CLOSE = 10037,

        Y_GRIND_LASER1_AIR_BLOWER1_ON = 10044,
        Y_GRIND_LASER1_AIR_BLOWER1_OFF = 10045,
        Y_GRIND_LASER1_AIR_BLOWER2_ON = 10046,
        Y_GRIND_LASER1_AIR_BLOWER2_OFF = 10047,
        Y_GRIND_LASER1_AIR_BLOWER3_ON = 10048,
        Y_GRIND_LASER1_AIR_BLOWER3_OFF = 10049,
        Y_GRIND_LASER1_AIR_PURGE_ON = 10050,
        Y_GRIND_LASER1_AIR_PURGE_OFF = 10051,
        Y_GRIND_LASER2_AIR_BLOWER1_ON = 10052,
        Y_GRIND_LASER2_AIR_BLOWER1_OFF = 10053,
        Y_GRIND_LASER2_AIR_BLOWER2_ON = 10054,
        Y_GRIND_LASER2_AIR_BLOWER2_OFF = 10055,
        Y_GRIND_LASER2_AIR_BLOWER3_ON = 10056,
        Y_GRIND_LASER2_AIR_BLOWER3_OFF = 10057,
        Y_GRIND_LASER2_AIR_PURGE_ON = 10058,
        Y_GRIND_LASER2_AIR_PURGE_OFF = 10059,
        Y_GRIND_LASER3_AIR_BLOWER1_ON = 10060,
        Y_GRIND_LASER3_AIR_BLOWER1_OFF = 10061,
        Y_GRIND_LASER3_AIR_BLOWER2_ON = 10062,
        Y_GRIND_LASER3_AIR_BLOWER2_OFF = 10063,
        Y_GRIND_LASER3_AIR_BLOWER3_ON = 10064,
        Y_GRIND_LASER3_AIR_BLOWER3_OFF = 10065,
        Y_GRIND_LASER3_AIR_PURGE_ON = 10066,
        Y_GRIND_LASER3_AIR_PURGE_OFF = 10067,
        Y_GRIND_LASER1_STORAGE = 10068,
        //Y_GRIND_LASER2_STORAGE = 10069,

        #endregion
    }

    public static class Io
    {
        private static IIoManager _manager;
        public static IIoManager Manager => _manager;

        public static void Initialize()
        {
            if (Data.IsVirtual)
            {
                _manager = new VrIoManager(Paths.TOOLS_IO, Paths.TOOLS_ANALOG);
                // B접점 초기화
                Set(EIo.X_MAIN_EMO_MAIN, true);
                Set(EIo.X_MAIN_EMO_RIGHT, true);
                Set(EIo.X_MAIN_EMO_REAR, true);
                Set(EIo.X_MAIN_EMO_LEFT, true);
                Set(EIo.X_MAIN_EMO_FRONT, true);
                Set(EIo.X_MAIN_MANUAL_JIG_DETECT1, false);
                Set(EIo.X_MAIN_MANUAL_JIG_DETECT2, false);
                Set(EIo.X_GRIND_WHEEL_DETECT, false);
                Set(EIo.X_GRIND_PUMP1_FLOW_LOW, true);
                Set(EIo.X_GRIND_PUMP1_TEMP_HIGH, true);
                Set(EIo.X_GRIND_PUMP1_OVERLOAD, true);
                Set(EIo.X_GRIND_PUMP2_FLOW_LOW, true);
                Set(EIo.X_GRIND_PUMP2_TEMP_HIGH, true);
                Set(EIo.X_GRIND_PUMP2_OVERLOAD, true);
                Set(EIo.X_GRIND_TOOLSETTER_DETECT, true);
                Set(EIo.X_GRIND_TOOLSETTER_OVERLOAD, true);
                // 상시체크 활성화
                Set(EIo.X_MAIN_AIR1, true);
                Set(EIo.X_MAIN_AIR2, true);
                Set(EIo.X_GRIND_COVER_LEFT_CLOSE, true);
                Set(EIo.X_GRIND_COVER_RIGHT_CLOSE, true);
                Set(EIo.X_MAIN_CONTROL_POWER_ON, true);
                Set(EIo.X_MAIN_SERVO_POWER_ON, true);
                Set(EIo.X_MAIN_SERVO_CONTROL_POWER_ON, true);
                Set(EIo.X_MAIN_SPINDLE_Z_POWER_ON, true);
                Set(EIo.X_MAIN_SPINDLE_POWER_ON, true);
                Set(EIo.X_MAIN_PUMP_POWER_ON, true);
            }
            else
            { _manager = new Wmx3IoManager(Paths.TOOLS_IO, Paths.TOOLS_ANALOG); }

            IoUnitManager.Initialize();
        }

        public static bool Get(EIo io)
        {
            return _manager.Get((int)io);
        }

        public static int GetI(EIo io)
        {
            return Convert.ToInt32(_manager.Get((int)io));
        }

        public static void Set(EIo io, bool val)
        {
            _manager.Set((int)io, val);
        }

        public static void Set(EIo io)
        {
            _manager.Set((int)io);
        }
    }
}

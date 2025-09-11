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

        // System

        X_MAIN_EMO_LD_FRONT1 = 1000,
        X_MAIN_EMO_LD_FRONT2    = 1001,
        X_MAIN_EMO_LD_FRONT3    = 1002,
        X_MAIN_EMO_LD_REAR1     = 1003,

        X_MAIN_EMO_STAGE1_FRONT = 1232,     // X208    [B] EMO#11 (Grinder-1 Front)
        X_MAIN_EMO_STAGE1_EBOX  = 1232,     // X209    [B] EMO#12 (Grinder-1 Elec Box)
        X_MAIN_EMO_STAGE1_SIDE  = 1232,     // X20A    [B] EMO#13 (Grinder-1 Side)


        X_MAIN_DOOR_LD_FRONT1 = 1016,     
        X_MAIN_DOOR_LD_FRONT2   = 1017,
        X_MAIN_DOOR_LD_FRONT3   = 1018,
        X_MAIN_DOOR_LD_FRONT4   = 1019,
        X_MAIN_DOOR_LD_FRONT5   = 1020,
        X_MAIN_DOOR_LD_FRONT6   = 1021,
        X_MAIN_DOOR_LD_FRONT7   = 1022,

        X_MAIN_DOOR_STAGE1_OPEN1 = 1224,     // X200    [A] Door#11 Open Check (Grinder-1 Front1)
        X_MAIN_DOOR_STAGE1_OPEN2 = 1224,     // X201    [A] Door#12 Open Check (Grinder-1 Front2)
        X_MAIN_DOOR_STAGE1_OPEN3 = 1224,     // X202    [A] Door#13 Open Check (Grinder-1 Side)


 

        /// <summary>
        /// AUTO모드일때 ON, TEACH모드일때 OFF
        /// </summary>
        X_MAIN_SAFTY_MODE_KEY = 1032,
        /// <summary>
        /// DOOR가 다 닫히면 ON, 하나라도열리면 OFF
        /// </summary>
        X_MAIN_SAFTY_DOOR_LINE  = 1034,

        X_MAIN_START_BUTTON     = 1036,
        X_MAIN_STOP_BUTTON      = 1037,
        X_MAIN_RESET_BUTTON     = 1038,


        X_MAIN_BOX_SMOKE            = 1160,     // [A] Main Box Smoke Detect Check
        X_MAIN_BOX_TEMP             = 1161,     // [A] Main Box Temp 40℃ Alarm Check
        X_MAIN_BOX_DOOR             = 1162,     // [A] Main Box Door Open Check

        X_MAIN_ITL_BOX_SMOKE        = 1164,     // [A] ITL Box Smoke Detect Check
        X_MAIN_ITL_BOX_TEMP         = 1165,     // [A] ITL Box Temp 40℃ Alarm Check
        X_MAIN_ITL_BOX_DOOR         = 1166,     // [A] ITL Box Door Open Check

        X_MAIN_CBOX1_SMOKE          = 1168,     // [A] C Box1 Smoke Detect Check
        X_MAIN_CBOX1_TEMP           = 1169,     // [A] C Box1 Temp 40℃ Alarm Check
        X_MAIN_CBOX1_DOOR           = 1170,     // [A] C Box1 Door Open Check

        X_MAIN_CBOX2_SMOKE          = 1172,     // [A] C Box2 Smoke Detect Check
        X_MAIN_CBOX2_TEMP           = 1173,     // [A] C Box2 Temp 40℃ Alarm Check
        X_MAIN_CBOX2_DOOR           = 1174,     // [A] C Box2 Door Open Check

        X_MAIN_NCGBOX1_SMOKE        = 1176,     // [A] NCG Box1 Smoke Detect Check
        X_MAIN_NCGBOX1_TEMP         = 1177,     // [A] NCG Box1 Temp 40℃ Alarm Check
        X_MAIN_NCGBOX1_DOOR         = 1178,     // [A] NCG Box1 Door Open Check

        X_MAIN_NCGBOX2_SMOKE        = 1180,     // [A] NCG Box2 Smoke Detect Check
        X_MAIN_NCGBOX2_TEMP         = 1181,     // [A] NCG Box2 Temp 40℃ Alarm Check
        X_MAIN_NCGBOX2_DOOR         = 1182,     // [A] NCG Box2 Door Open Check








        // In Conveyor
        X_INCONV_IN = 1048,     // [A] In Buffer Conveyer In Check
        X_INCONV_ARRIVE             = 1049,     // [A] In Buffer Conveyer Arrive Check


        X_INCONV_IONIZER_ON         = 1144,     // [B] Buffer Conveyer In Ionizer On Check
        X_INCONV_IONIZER_ALARM      = 1145,     // [A] Buffer Conveyer In Ionizer Alarm
        X_INCONV_IONIZER_LEVEL      = 1146,     // [A] Buffer Conveyer In Ionizer Level Error


        X_INCONV_SMEMA_IN1          = 1192,     // In Conveyor SMEMA Input 1
        X_INCONV_SMEMA_IN2          = 1193,     // In Conveyor SMEMA Input 2
        X_INCONV_SMEMA_IN3          = 1194,     // In Conveyor SMEMA Input 3
        X_INCONV_SMEMA_IN4          = 1195,     // In Conveyor SMEMA Input 4
        X_INCONV_SMEMA_IN5          = 1196,     // In Conveyor SMEMA Input 5
        X_INCONV_SMEMA_IN6          = 1197,     // In Conveyor SMEMA Input 6
        X_INCONV_SMEMA_IN7          = 1198,     // In Conveyor SMEMA Input 7
        X_INCONV_SMEMA_IN8          = 1199,     // In Conveyor SMEMA Input 8




        // In Rail
        X_INRAIL_IN_CHECK = 1064,     // [A] Inrail In Check
        X_INRAIL_GRIP_IN            = 1065,     // [A] Inrail Gripper In Check
        X_INRAIL_GRIP_LCLMAP_ON     = 1066,     // [A] Inrail Gripper-L Clamp On Check
        X_INRAIL_GRIP_LCLAMP_OFF    = 1067,     // [A] Inrail Gripper-L Clamp Off Check
        X_INRAIL_GRIP_RCLAMP_ON     = 1068,     // [A] Inrail Gripper-R Clamp On Check
        X_INRAIL_GRIP_RCLAMP_OFF    = 1069,     // [A] Inrail Gripper-R Clamp Off Check
        X_INRAIL_ON_CHECK           = 1070,     // [A] Inrail On Check

        X_INRAIL_AIR                = 1071,     // [A] Inrail Air Press Check
        X_INRAIL_VACUUM             = 1072,     // [A] Inrail Vacuum Press Check
        X_INRAIL_VACBREAK           = 1073,     // [A] Inrail Vacuum Break Press Check





        // Picker 1
        X_PICKER1_AIR               = 1080,     // [A] Picker-L Air Press Check
        X_PICKER1_VACUUM            = 1081,     // [A] Picker-L Vacuum Press Check

        X_PICKER1_LOADCELL_LOW      = 1128,     // [A] Picker-L Loadcell Low Check
        X_PICKER1_LOADCELL_NORMAL   = 1129,     // [A] Picker-L Loadcell Normal Check
        X_PICKER1_LOADCELL_HIGH     = 1130,     // [A] Picker-L Loadcell High Check








        // Picker 2
        X_PICKER2_AIR               = 1088,     // [A] Picker-R Air Press Check
        X_PICKER2_VACUUM            = 1089,     // [A] Picker-R Vacuum Press Check

        X_PICKER2_LOADCELL_LOW      = 1132,     // [A] Picker-R Loadcell Low Check
        X_PICKER2_LOADCELL_NORMAL   = 1133,     // [A] Picker-R Loadcell Normal Check
        X_PICKER2_LOADCELL_HIGH     = 1134,     // [A] Picker-R Loadcell High Check















        // Dryer
        X_DRY_BTMCLEAN_SWING_FWD = 1056, // [A] Bottom Cleaner Nozzle Swing Cylinder FWD Check
        X_DRY_BTMCLEAN_SWING_BWD = 1057, // [A] Bottom Cleaner Nozzle Swing Cylinder BWD Check



        X_DRY_SHUTTER_L_OPEN    = 1096, // [A] Dry Shutter-L Open Check
        X_DRY_SHUTTER_L_CLOSE   = 1097, // [A] Dry Shutter-L Close Check
        X_DRY_SHUTTER_R_OPEN    = 1098, // [A] Dry Shutter-R Open Check
        X_DRY_SHUTTER_R_CLOSE   = 1099, // [A] Dry Shutter-R Close Check
        X_DRY_GUIDE_L_OPEN      = 1100, // [A] Dry Pick Up Guide-L Open Check
        X_DRY_GUIDE_L_CLOSE     = 1101, // [A] Dry Pick Up Guide-L Close Check
        X_DRY_GUIDE_R_OPEN      = 1102, // [A] Dry Pick Up Guide-R Open Check
        X_DRY_GUIDE_R_CLOSE     = 1103, // [A] Dry Pick Up Guide-R Close Check
        X_DRY_PUSHER_OVERLOAD   = 1104, // [A] Dry Overload Check
        X_DRY_OUT_CHECK         = 1105, // [A] Dry Out Check





        // Out Conveyor
        X_OUTCONV_IN                = 1112,     // [A] Out Buffer Conveyer In Check
        X_OUTCONV_OUT               = 1113,     // [A] Out Buffer Conveyer Out Check

        X_OUTCONV_IONIZER_ON        = 1148,     // [B] Buffer Conveyer In Ionizer On Check
        X_OUTCONV_IONIZER_ALARM     = 1149,     // [A] Buffer Conveyer In Ionizer Alarm
        X_OUTCONV_IONIZER_LEVEL     = 1150,     // [A] Buffer Conveyer In Ionizer Level Error


        X_OUTCONV_SMEMA_IN1         = 1200,     // Out Conveyor SMEMA Input 1
        X_OUTCONV_SMEMA_IN2         = 1201,     // Out Conveyor SMEMA Input 2
        X_OUTCONV_SMEMA_IN3         = 1202,     // Out Conveyor SMEMA Input 3
        X_OUTCONV_SMEMA_IN4         = 1203,     // Out Conveyor SMEMA Input 4
        X_OUTCONV_SMEMA_IN5         = 1204,     // Out Conveyor SMEMA Input 5
        X_OUTCONV_SMEMA_IN6         = 1205,     // Out Conveyor SMEMA Input 6
        X_OUTCONV_SMEMA_IN7         = 1206,     // Out Conveyor SMEMA Input 7
        X_OUTCONV_SMEMA_IN8         = 1207,     // Out Conveyor SMEMA Input 8



        // Stage 1


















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

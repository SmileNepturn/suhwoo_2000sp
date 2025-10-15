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

        X_MAIN_EMO_LD_FRONT1        = 1000,     //X100    [B] EMO#01 (LD Front-1)
        X_MAIN_EMO_LD_FRONT2        = 1001,     //X101    [B] EMO#02 (LD Front-2)
        X_MAIN_EMO_LD_FRONT3        = 1002,     //X102    [B] EMO#03 (LD Front-3)
        X_MAIN_EMO_LD_REAR1         = 1003,     //X103    [B] EMO#04 (LD Rear-1)

        X_MAIN_EMO_STAGE1_FRONT     = 1232,     // X208    [B] EMO#11 (Grinder-1 Front)
        X_MAIN_EMO_STAGE1_EBOX      = 1233,     // X209    [B] EMO#12 (Grinder-1 Elec Box)
        X_MAIN_EMO_STAGE1_SIDE      = 1234,     // X20A    [B] EMO#13 (Grinder-1 Side)

        X_MAIN_EMO_STAGE2_FRONT     = 1368,     // X308    [B] EMO#11 (Grinder-2 Front)
        X_MAIN_EMO_STAGE2_EBOX      = 1369,     // X309    [B] EMO#12 (Grinder-2 Elec Box)
        X_MAIN_EMO_STAGE2_SIDE      = 1370,     // X30A    [B] EMO#13 (Grinder-2 Side)

        X_MAIN_DOOR_LD_FRONT1       = 1016,     //X110    [B] Door#1 Open (LD Front-1)
        X_MAIN_DOOR_LD_FRONT2       = 1017,     //X111    [B] Door#2 Open (LD Front-2)
        X_MAIN_DOOR_LD_FRONT3       = 1018,     //X112    [B] Door#3 Open (LD Front-3)
        X_MAIN_DOOR_LD_FRONT4       = 1019,     //X113    [B] Door#4 Open (LD Front-4)
        X_MAIN_DOOR_LD_FRONT5       = 1020,     //X114    [B] Door#5 Open (LD Front-5)
        X_MAIN_DOOR_LD_FRONT6       = 1021,     //X115    [B] Door#6 Open (LD Front-6)
        X_MAIN_DOOR_LD_FRONT7       = 1022,     //X116    [B] Door#7 Open (LD Front-7)

        X_MAIN_DOOR_STAGE1_FRONT1   = 1224,     // X200    [A] Door#11 Open Check (Grinder-1 Front1)
        X_MAIN_DOOR_STAGE1_FRONT2   = 1225,     // X201    [A] Door#12 Open Check (Grinder-1 Front2)
        X_MAIN_DOOR_STAGE1_SIDE     = 1226,     // X202    [A] Door#13 Open Check (Grinder-1 Side)

        X_MAIN_DOOR_STAGE2_FRONT1   = 1376,     // X300    [A] Door#21 Open Check (Grinder-2 Front1)
        X_MAIN_DOOR_STAGE2_FRONT2   = 1377,     // X301    [A] Door#22 Open Check (Grinder-2 Front2)
        X_MAIN_DOOR_STAGE2_SIDE     = 1378,     // X302    [A] Door#23 Open Check (Grinder-2 Side)

        X_MAIN_AUTO_TEACH_KEY       = 1032,     // AUTO모드일때 ON, TEACH모드일때 OFF
        X_MAIN_SAFTY_DOOR_LINE      = 1034,     // DOOR가 다 닫히면 ON, 하나라도열리면 OFF

        X_MAIN_START_BUTTON         = 1036,
        X_MAIN_STOP_BUTTON          = 1037,
        X_MAIN_RESET_BUTTON         = 1038,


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


        X_MAIN_GPS1_CONTROL_POWER   = 1344,     //X278    [A] GPS1 Control Power On Check (G-MC01)
        X_MAIN_GPS1_MOTOR_POWER     = 1345,     //X279    [A] GPS1 Servo Motor Power On Check (G-MC100)
        X_MAIN_GPS1_SERVO_POWER     = 1346,     //X27A    [A] GPS1 Servo Control Power On Check (G-MC200)
        X_MAIN_GPS1_SPINDLEZ_POWER  = 1347,     //X27B    [A] GPS1 Spindle-Z Power On Check (G-MC300)
        X_MAIN_GPS1_LOADER_POWER    = 1348,     //X27C    [A] GPS1 Loader Power On Check (G-MC400)
        X_MAIN_GPS1_LDCONTROL_POWER = 1349,     //X27D    [A] GPS1 Loader Control Power On Check (G-MC500)
        X_MAIN_GPS1_SPINDLE_POWER = 1350,     //X27E [A] GPS1 Stage1 Spindle Power On Check (G-MC600)



       // X_MAIN_GPS2_CONTROL_POWER   = 1488,     //X378    [A] GPS2 Control Power On Check (G-MC01)
        X_MAIN_GPS2_MOTOR_POWER = 1489,     //X379    [A] GPS2 Servo Motor Power On Check (G-MC100)
        X_MAIN_GPS2_SERVO_POWER     = 1490,     //X37A    [A] GPS2 Servo Control Power On Check (G-MC200)
        X_MAIN_GPS2_SPINDLEZ_POWER  = 1491,     //X37B    [A] GPS2 Spindle-Z Power On Check (G-MC300)
        X_MAIN_GPS2_SPINDLE_POWER   = 1492,     //X37C    [A] GPS2 Spindle Power On Check (G-MC600) --> [A] GPS2 Stage2 Spindle Power On Check (G-MC600)
        X_MAIN_GPS2_PUMP_POWER = 1493,     //X37D    [A] GPS2 Pump Power On Check (G-MC700)


        X_MAIN_PUMP1_RUN            = 1512,     //X390    [A] PUMP#1 Run Check
        X_MAIN_PUMP1_FLOW_LOW       = 1513,     //X391    [B] PUMP#1 Flow Low Check
        X_MAIN_PUMP1_TEMP_HIGH      = 1514,     //X392    [B] PUMP#1 Temp. High Check
        X_MAIN_PUMP1_OVERLOAD       = 1515,     //X393    [B] PUMP#1 Overload Check
        X_MAIN_PUMP2_RUN            = 1516,     //X394    [A] PUMP#2 Run Check
        X_MAIN_PUMP2_FLOW_LOW       = 1517,     //X395    [B] PUMP#2 Flow Low Check
        X_MAIN_PUMP2_TEMP_HIGH      = 1518,     //X396    [B] PUMP#2 Temp. High Check
        X_MAIN_PUMP2_OVERLOAD       = 1519,     //X397    [B] PUMP#2 Overload Check
        X_MAIN_PUMP_LEAK            = 1520,     //X398    [A] PUMP Leak Check
        X_MAIN_PUMP_WATERCOVER_LEAK = 1472,     //X368    [A] Vacuum Pump Water Cover Leak Check


        // In Conveyor
        X_INCONV_IN                 = 1048,     // [A] In Buffer Conveyer In Check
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
        X_INRAIL_IN_CHECK           = 1064,     // [A] Inrail In Check
        X_INRAIL_GRIP_IN            = 1065,     // [A] Inrail Gripper In Check
        X_INRAIL_GRIP_LCLAMP_ON     = 1066,     // [A] Inrail Gripper-L Clamp On Check
        X_INRAIL_GRIP_LCLAMP_OFF    = 1067,     // [A] Inrail Gripper-L Clamp Off Check
        X_INRAIL_GRIP_RCLAMP_ON     = 1068,     // [A] Inrail Gripper-R Clamp On Check
        X_INRAIL_GRIP_RCLAMP_OFF    = 1069,     // [A] Inrail Gripper-R Clamp Off Check
        X_INRAIL_ON_CHECK           = 1070,     // [A] Inrail On Check

        X_INRAIL_AIR                = 1072,     // [A] Inrail Air Press Check
        X_INRAIL_VACUUM             = 1073,     // [A] Inrail Vacuum Press Check
        X_INRAIL_VACBREAK           = 1074,     // [A] Inrail Vacuum Break Press Check


 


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

        X_PICKER2_IV_1_OK           = 1136,     //X188    [A] Picker-2 IV-1 All OK
        X_PICKER2_IV_1_BUY          = 1137,     //X189    [A] Picker-2 IV-1 Busy
        X_PICKER2_IV_1_ERROR        = 1138,     //X18A    [A] Picker-2 IV-1 Error

        X_PICKER2_IV_2_OK           = 1140,     //X18C    [A] Picker-2 IV-2 All OK
        X_PICKER2_IV_2_BUY          = 1141,     //X18D    [A] Picker-2 IV-2 Busy
        X_PICKER2_IV_2_ERROR        = 1142,     //X18E    [A] Picker-2 IV-2 Error



        // Dryer
        X_DRY_BTMCLEAN_SWING_FWD    = 1056,     // [A] Bottom Cleaner Nozzle Swing Cylinder FWD Check
        X_DRY_BTMCLEAN_SWING_BWD    = 1057,     // [A] Bottom Cleaner Nozzle Swing Cylinder BWD Check
        X_DRY_BTMCLEAN_WATER_FLOW   = 1423,     //X337	[A] Bottom Cleaner Water Flow Check

        X_DRY_SHUTTER_L_OPEN        = 1096,     // [A] Dry Shutter-L Open Check
        X_DRY_SHUTTER_L_CLOSE       = 1097,     // [A] Dry Shutter-L Close Check
        X_DRY_SHUTTER_R_OPEN        = 1098,     // [A] Dry Shutter-R Open Check
        X_DRY_SHUTTER_R_CLOSE       = 1099,     // [A] Dry Shutter-R Close Check
        X_DRY_GUIDE_L_OPEN          = 1100,     // [A] Dry Pick Up Guide-L Open Check
        X_DRY_GUIDE_L_CLOSE         = 1101,     // [A] Dry Pick Up Guide-L Close Check
        X_DRY_GUIDE_R_OPEN          = 1102,     // [A] Dry Pick Up Guide-R Open Check
        X_DRY_GUIDE_R_CLOSE         = 1103,     // [A] Dry Pick Up Guide-R Close Check
        X_DRY_PUSHER_OVERLOAD       = 1104,     // [A] Dry Overload Check
        X_DRY_OUT_CHECK             = 1105,     // [A] Dry Out Check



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
        X_STAGE1_VSHUTTER_L_OPEN    = 1240,     //[A] Stage-1 Vision Shutter-L Open Check
        X_STAGE1_VSHUTTER_L_CLOSE   = 1241,     //[A] Stage-1 Vision Shutter-L Close Check
        X_STAGE1_VSHUTTER_R_OPEN    = 1242,     //[A] Stage-1 Vision Shutter-R Open Check
        X_STAGE1_VSHUTTER_R_CLOSE   = 1243,     //[A] Stage-1 Vision Shutter-R Close Check

        X_STAGE1_TOP_CLEANER_UP     = 1248,     //[A] Stage-1 Top Cleaner Cylinder Up Check
        X_STAGE1_TOP_CLEANER_DOWN   = 1249,     //[A] Stage-1 Top Cleaner Cylinder Down Check

        X_STAGE1_WATER_COVER_OPEN   = 1256,     //X220    [A] Stage-1 Water Cover Open Check

        X_STAGE1_TABLE_VAC_VALVE_ON = 1260,     //X224    [A] Stage-1 Chuck Table Pilot Vacuum Valve On Check
        X_STAGE1_TABLE_VAC_VALVE_OFF= 1261,     //X225    [A] Stage-1 Chuck Table Pilot Vacuum Valve Off Check

        X_STAGE1_TABLE_VACUUM       = 1264,     //X228    [A] Stage-1 Chuck Table Vacuum Press Check

        X_STAGE1_TABLE_TEMP_ALARM   = 1270,     //X22E    [A] Stage-1 Table #1 Temp' Alarm

        X_STAGE1_WHEEL_CLEAN_WATER_FLOW = 1272, //X230    [A] Stage-1 Wheel Clean Water Flow Check
        X_STAGE1_TOP_CLEANER_FLOW   = 1273,     //X231    [A] Stage-1 Top Cleaner Water Flow Check
        X_STAGE1_IPG_COOLING_FLOW   = 1274,     //X232    [A] Stage-1 IPG Cooling Water Flow Check
        X_STAGE1_GRINDING_WATER_FLOW= 1275,     //X233    [A] Stage-1 Grinding Water Flow Check
        X_STAGE1_SPINDLE_WATER_FLOW = 1276,     //X234    [A] Stage-1 Spindle Water Flow Check
        X_STAGE1_TABLE_CLEAN_FLOW   = 1277,     //X235    [A] Stage-1 Chuck Table Cleaning Flow Check
        X_STAGE1_SPINDLE_PCW_FLOW   = 1278,     //X236    [A] Stage-1 Spindle PCW Water Out Flow Check
        
        X_STAGE1_MAIN_AIR1          = 1280,     //X238    [A] Stage-1 Main Air 1 Press Check
        X_STAGE1_MAIN_AIR2          = 1281,     //X239    [A] Stage-1 Main Air 2 Press Check

        //X_STAGE1_IPG_AMP_ALARM      = 1288,     //X240    [A] Stage-1 IPG Gauge Amplifier Alarm
        X_STAGE1_TOOL_SETTER        = 1296,     //X248    [A] Stage-1 Right Tool Setter Check
        X_STAGE1_TOOL_SETTER_OVER   = 1297,     //X249    [A] Stage-1 Right Tool Setter OVER LOAD Check

        X_STAGE1_PROBE_LL           = 1304,     //X250    [A] Stage-1 AMP 신호 - Probe AMP_LL
        X_STAGE1_PROBE_HH           = 1305,     //X251    [A] Stage-1 AMP 신호 - Probe AMP_HH

        X_STAGE1_Bellows_Check = 1308,   //X254    [A] Stage-1 Z-Axis Bellows Check

        X_STAGE1_BALANCER_HIGH = 1312,     //X258    [A] Stage-1 Weight Balancer Pressure_H
       // X_STAGE1_BALANCER_LOW       = 1313,     //X259    [A] Stage-1 Weight Balancer Pressure_L

        X_STAGE1_JIG_DETECT         = 1316,     //X25C	[A] Stage-1 Jig Detector Check
        X_STAGE1_WHEEL_DETECT       = 1318,     //X25E	[A] Stage-1 Spindle Wheel Detector Check

        X_STAGE1_LEFT_LEAK          = 1320,     //X260    [A] Stage-1 Grind Left Leak Check
        X_STAGE1_RIGHT_LEAK         = 1321,     //X261    [A] Stage-1 Grind Right Leak Check
        X_STAGE1_WATER_COVER_LEAK1  = 1324,     //X264    [A] Stage-1 Water Cover#1 Leak Check
        X_STAGE1_WATER_COVER_LEAK2  = 1325,     //X265    [A] Stage-1 Water Cover#2 Leak Check
        X_STAGE1_WATER_COVER_LEAK3  = 1326,     //X266    [A] Stage-1 Water Cover#3 Leak Check

        X_STAGE1_SMOKE_DETECT       = 1336,     //X270    [A] Stage Box1 Smoke Detect Check
        X_STAGE1_BOX_TEMP = 1337,     //X271    [A] Stage Box1 Temp 40℃ Alarm Check
        X_STAGE1_BOX_DOOR_OPEN      = 1338,     //X272    [A] Stage Box1 Door Open Check




        // Stage 2
        X_STAGE2_VSHUTTER_L_OPEN    = 1384,     //[A] Stage-2 Vision Shutter-L Open Check
        X_STAGE2_VSHUTTER_L_CLOSE   = 1385,     //[A] Stage-2 Vision Shutter-L Close Check
        X_STAGE2_VSHUTTER_R_OPEN    = 1386,     //[A] Stage-2 Vision Shutter-R Open Check
        X_STAGE2_VSHUTTER_R_CLOSE   = 1387,     //[A] Stage-2 Vision Shutter-R Close Check
        X_STAGE2_TOP_CLEANER_UP     = 1392,     //[A] Stage-2 Top Cleaner Cylinder Up Check
        X_STAGE2_TOP_CLEANER_DOWN   = 1393,     //[A] Stage-2 Top Cleaner Cylinder Down Check

        X_STAGE2_WATER_COVER_OPEN   = 1400,     //X320    [A] Stage-2 Water Cover Open Check
        X_STAGE2_TABLE_VAC_VALVE_ON = 1404,     //X324    [A] Stage-2 Chuck Table Pilot Vacuum Valve On Check
        X_STAGE2_TABLE_VAC_VALVE_OFF= 1405,     //X325    [A] Stage-2 Chuck Table Pilot Vacuum Valve Off Check
        X_STAGE2_TABLE_VACUUM       = 1408,     //X328    [A] Stage-2 Chuck Table Vacuum Press Check
        X_STAGE2_TABLE_TEMP_ALARM   = 1414,     //X32E    [A] Stage-2 Table #1 Temp' Alarm

        X_STAGE2_WHEEL_CLEAN_WATER_FLOW   = 1416,//X330   [A] Stage-2 Wheel Clean Water Flow Check
        X_STAGE2_TOP_CLEANER_FLOW   = 1417,     //X331    [A] Stage-2 Top Cleaner Water Flow Check
        X_STAGE2_IPG_COOLING_FLOW   = 1418,     //X332    [A] Stage-2 IPG Cooling Water Flow Check
        X_STAGE2_GRINDING_WATER_FLOW= 1419,     //X333    [A] Stage-2 Grinding Water Flow Check
        X_STAGE2_SPINDLE_WATER_FLOW = 1420,     //X334    [A] Stage-2 Spindle Water Flow Check
        X_STAGE2_TABLE_CLEAN_FLOW   = 1421,     //X335    [A] Stage-2 Chuck Table Cleaning Flow Check
        X_STAGE2_SPINDLE_PCW_FLOW   = 1422,     //X336    [A] Stage-2 Spindle PCW Water Out Flow Check
        
        X_STAGE2_MAIN_AIR1          = 1424,     //X338    [A] Stage-2 Main Air 1 Press Check
        X_STAGE2_MAIN_AIR2          = 1425,     //X339    [A] Stage-2 Main Air 2 Press Check

       // X_STAGE2_IPG_AMP_ALARM      = 1432,     //X340    [A] Stage-2 IPG Gauge Amplifier Alarm
        X_STAGE2_TOOL_SETTER        = 1440,     //X348    [A] Stage-2 Right Tool Setter Check
        X_STAGE2_TOOL_SETTER_OVER   = 1441,     //X349    [A] Stage-2 Right Tool Setter OVER LOAD Check

        X_STAGE2_PROBE_LL           = 1448,     //X350    [A] Stage-2 AMP - Probe AMP_LL
        X_STAGE2_PROBE_HH           = 1449,     //X351    [A] Stage-2 AMP - Probe AMP_HH
        X_STAGE2_Bellows_Check      = 1452,     //X354    [A] Stage-2 Z-Axis Bellows Check
        X_STAGE2_BALANCER_HIGH      = 1456,     //X358    [A] Stage-2 Weight Balancer Pressure_H
       // X_STAGE2_BALANCER_LOW       = 1457,     //X359    [A] Stage-2 Weight Balancer Pressure_L

        X_STAGE2_JIG_DETECT         = 1460,     //X35C	  [A] Stage-2 Jig Detector Check
        X_STAGE2_WHEEL_DETECT       = 1462,     //X35E	  [A] Stage-2 Spindle Wheel Detector Check

        X_STAGE2_LEFT_LEAK          = 1464,     //X360    [A] Stage-2 Grind Left Leak Check
        X_STAGE2_RIGHT_LEAK         = 1465,     //X361    [A] Stage-2 Grind Right Leak Check
        X_STAGE2_WATER_COVER_LEAK1  = 1468,     //X364    [A] Stage-2 Water Cover#1 Leak Check
        X_STAGE2_WATER_COVER_LEAK2  = 1469,     //X365    [A] Stage-2 Water Cover#2 Leak Check
        X_STAGE2_WATER_COVER_LEAK3  = 1470,     //X366    [A] Stage-2 Water Cover#3 Leak Check
        X_STAGE2_SMOKE_DETECT       = 1480,     //X370    [A] Stage Box2 Smoke Detect Check
        X_STAGE2_BOX_TEMP           = 1481,     //X371    [A] Stage Box2 Temp 40℃ Alarm Check
        X_STAGE2_BOX_DOOR_OPEN      = 1482,     //X372    [A] Stage Box2 Door Open Check





        //X_MAIN_CONTROL_POWER_ON = 115,
        //X_MAIN_SERVO_POWER_ON = 116,
        //X_MAIN_SERVO_CONTROL_POWER_ON = 117,
        //X_MAIN_SPINDLE_Z_POWER_ON = 118,
        //X_MAIN_SPINDLE_POWER_ON = 119,
        //X_MAIN_PUMP_POWER_ON = 120,
        //X_MAIN_AIR1 = 141,
        //X_MAIN_AIR2 = 142,
        //X_MAIN_MANUAL_JIG_DETECT1 = 135,   // B
        //X_MAIN_MANUAL_JIG_DETECT2 = 136,   // B
        //X_MAIN_ELECTRICAL_BOX_CLOSE = 137,
        //X_MAIN_ELECTRICAL_BOX_SMOKE_DETECT = 138,
        //X_MAIN_ELECTRICAL_BOX_TEMP_ALARM = 139,

        //X_GRIND_PUMP1_RUN = 121,
        //X_GRIND_PUMP1_FLOW_LOW = 122,   // B
        //X_GRIND_PUMP1_TEMP_HIGH = 123,  // B
        //X_GRIND_PUMP1_OVERLOAD = 124,   // B
        //X_GRIND_PUMP2_RUN = 125,
        //X_GRIND_PUMP2_FLOW_LOW = 126,   // B
        //X_GRIND_PUMP2_TEMP_HIGH = 127,  // B
        //X_GRIND_PUMP2_OVERLOAD = 128,   // B
        //X_GRIND_PUMP_LEAK = 129,
        //X_GRIND_PUMP_WATERBOX_LEAK = 170,

        //X_GRIND_WATERBOX_LEAK_LEFT = 130,
        //X_GRIND_WATERBOX_LEAK_MIDDLE = 131,
        //X_GRIND_WATERBOX_LEAK_RIGHT = 132,

        //X_GRIND_TABLE_LEAK_FRONT = 133, // [A] Grind #1 Leak Check?
        //X_GRIND_TABLE_LEAK_REAR = 134,  // [A] Grind #2 Leak Check?
        //X_STAGE1_TABLE_CLEAN_FLOW = 147,
        //X_STAGE1_TABLE_VAC_VALVE_ON = 150,
        //X_STAGE1_TABLE_VACUUM = 151,
        //X_GRIND_TABLE_VACUUM_VALVE1_OPEN = 166,
        //X_GRIND_TABLE_VACUUM_VALVE1_CLOSE = 167,
        //X_GRIND_TABLE_VACUUM_VALVE2_OPEN = 168,
        //X_GRIND_TABLE_VACUUM_VALVE2_CLOSE = 169,
        //X_GRIND_TABLE_TEMP_ALARM = 140,

        //X_STAGE1_TOP_CLEANER_FLOW = 144,
        //X_STAGE1_TOP_CLEANER_UP = 162,
        //X_STAGE1_TOP_CLEANER_DOWN = 163,

        //X_GRIND_WHEEL_CLEANER_FLOW = 143,
        //X_STAGE1_GRINDING_WATER_FLOW = 145,
        //X_GRIND_SPINDLE_WATER_FLOW = 146,
        //X_STAGE1_SPINDLE_PCW_FLOW = 149,

        //X_GRIND_WHEEL_DETECT = 152, // B.
        //X_GRIND_COVER_LEFT_CLOSE = 153,
        //X_GRIND_COVER_RIGHT_CLOSE = 154,
        //X_GRIND_PROBE_AMPLL = 155,
        //X_GRIND_PROBE_AMPHH = 156,
        ////X_GRIND_SHUTTER_FRONT_OPEN = 157,
        ////X_GRIND_SHUTTER_FRONT_CLOSE = 158,
        ////X_GRIND_SHUTTER_REAR_OPEN = 159,
        ////X_GRIND_SHUTTER_REAR_CLOSE = 160,
        //X_GRIND_WEIGHT_BALANCER_PRESSURE_DETECT = 161, //추가

        //X_GRIND_TOOLSETTER_DETECT = 164, // B.
        //X_GRIND_TOOLSETTER_OVERLOAD = 165, // B.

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

        //Y_MAIN_DOORLOCK_LD_FRONT1 = 10006,
        //Y_MAIN_DOOR2_LOCK = 10007,
        //Y_MAIN_DOOR3_LOCK = 10008,
        //Y_MAIN_DOOR4_LOCK = 10009,
        //Y_MAIN_DOOR5_LOCK = 10010,
        //Y_MAIN_AUTO_TEACH_KEY_LOCK = 10011,
        //Y_MAIN_START_BUTTON_LAMP = 10012,
        //Y_MAIN_STOP_BUTTON_LAMP = 10013,
        //Y_MAIN_RESET_BUTTON_LAMP = 10014,
        // = 10015,



        Y_MAIN_TOWER_LAMP_RED           = 10000,        //Y100    [A] Tower Lamp-Red
        Y_MAIN_TOWER_LAMP_YELLOW        = 10001,        //Y101    [A] Tower Lamp-Yellow
        Y_MAIN_TOWER_LAMP_GREEN         = 10002,        //Y102    [A] Tower Lamp-Green

        Y_MAIN_BUZZER_K1                = 10006,        //Y106    [A] Buzzer-K1
        Y_MAIN_BUZZER_K2                = 10007,        //Y107    [A] Buzzer-K2
        Y_MAIN_BUZZER_K3                = 10008,        //Y108    [A] Buzzer-K3

        Y_MAIN_DOORLOCK_LD_FRONT1       = 10016,        //Y110    [A] Door Lock#01 (LD Front-1)
        Y_MAIN_DOORLOCK_LD_FRONT2       = 10017,        //Y111    [A] Door Lock#02 (LD Front-2)
        Y_MAIN_DOORLOCK_LD_FRONT3       = 10018,        //Y112    [A] Door Lock#03 (LD Front-3)
        Y_MAIN_DOORLOCK_LD_FRONT4       = 10019,        //Y113    [A] Door Lock#04 (LD Front-4)
        Y_MAIN_DOORLOCK_LD_FRONT5       = 10020,        //Y114    [A] Door Lock#05 (LD Front-5)
        Y_MAIN_DOORLOCK_LD_FRONT6       = 10021,        //Y115    [A] Door Lock#06 (LD Front-6)
        Y_MAIN_DOORLOCK_LD_FRONT7       = 10022,        //Y116    [A] Door Lock#07 (LD Front-7)

        Y_MAIN_DOORLOCK_STAGE1_FRONT1   = 10176,        //Y200    [A] Door Lock#11 (Stage-1 Front1)
        Y_MAIN_DOORLOCK_STAGE1_FRONT2   = 10177,        //Y201    [A] Door Lock#12 (Stage-1 Front2)
        Y_MAIN_DOORLOCK_STAGE1_SIDE     = 10178,        //Y202    [A] Door Lock#13 (Stage-1 Side)

        Y_MAIN_DOORLOCK_STAGE2_FRONT1   = 10304,        //Y300    [A] Door Lock#21 (Stage-2 Front1)	
        Y_MAIN_DOORLOCK_STAGE2_FRONT2   = 10305,        //Y301    [A] Door Lock#22 (Stage-2 Front2)	
        Y_MAIN_DOORLOCK_STAGE2_SIDE     = 10306,        //Y302    [A] Door Lock#23 (Stage-2 Side)	


        Y_MAIN_AUTO_TEACH_KEY_LOCK      = 10032,        //Y120    [A] Safety Mode Key Lock
        Y_MAIN_START_BUTTON_LAMP        = 10036,        //Y124    [A] Start Button Lamp On
        Y_MAIN_STOP_BUTTON_LAMP         = 10037,        //Y125    [A] Stop Button Lamp On
        Y_MAIN_RESET_BUTTON_LAMP        = 10038,        //Y126    [A] Reset Button Lamp On
        Y_MAIN_ROOM_LAMP                = 10044,        //Y12C    [A] Room Lamp On

        Y_MAIN_PUMP1_RUN                = 10432,        //Y380    [A] PUMP#1 Run 	
        Y_MAIN_PUMP2_RUN                = 10433,        //Y381    [A] PUMP#2 Run 	


        // In Conveyor -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

        Y_INCONV_IONIZER_STOP           = 10128,        //Y180    [A] Buffer Conveyer In Ionizer Ion Stop
        Y_INCONV_IONIZER_CLEAN          = 10129,        //Y181    [A] Buffer Conveyer In Ionizer Cleaning
        Y_INCONV_IONIZER_EVENT          = 10130,        //Y182    [A] Buffer Conveyer In Ionizer Event Trigger

        Y_INCONV_SMEMA_OUT1             = 10144,        //Y190    In Conveyor SMEMA_OUT01
        Y_INCONV_SMEMA_OUT2             = 10145,        //Y191    In Conveyor SMEMA_OUT02
        Y_INCONV_SMEMA_OUT3             = 10146,        //Y192    In Conveyor SMEMA_OUT03
        Y_INCONV_SMEMA_OUT4             = 10147,        //Y193    In Conveyor SMEMA_OUT04
        Y_INCONV_SMEMA_OUT5             = 10148,        //Y194    In Conveyor SMEMA_OUT05
        Y_INCONV_SMEMA_OUT6             = 10149,        //Y195    In Conveyor SMEMA_OUT06
        Y_INCONV_SMEMA_OUT7             = 10150,        //Y196    In Conveyor SMEMA_OUT07
        Y_INCONV_SMEMA_OUT8             = 10151,        //Y197    In Conveyor SMEMA_OUT08



        // In Rail -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

        Y_INRAIL_GRIP_CYLINDER_ON       = 10048,        //Y130    [A] Inrail Gripper Cylinder On Sol
        Y_INRAIL_GRIP_CYLINDER_OFF      = 10049,        //Y131    [A] Inrail Gripper Cylinder Off Sol

        Y_INRAIL_AIR_ON                 = 10064,        //Y140    [A] Inrail Air On/Off Sol
        Y_INRAIL_PLATE_VACUUM_ON        = 10065,        //Y141    [A] Inrail Plate Vacuum On/Off Sol
        Y_INRAIL_PLATE_VACUUM_BREAK     = 10066,        //Y142    [A] Inrail Plate Vacuum Break On/Off Sol
        Y_INRAIL_PLATE_SUCTION_ON       = 10067,        //Y143    [A] Inrail Plate Suction On/Off Sol



        // Dryer -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

        Y_DRY_SWING_WATER_ON            = 10072,        //Y148    [A] Dry Swing Water On/Off Sol
        Y_DRY_BTM_CLEANER_SPONGE        = 10073,        //Y149    [A] Dry Bottom Cleaner Sponge On/Off Sol
        Y_DRY_BTM_CLEANER_BLOWER        = 10074,        //Y14A    [A] Dry Bottom Cleaner Blower On/Off Sol
        Y_DRY_BTM_CLEANER_WATER         = 10075,        //Y14B    [A] Dry Bottom Cleaner Water On/Off Sol



        Y_DRY_SWING_BLOWER_ON           = 10096,        //Y160    [A] Dry Swing Blower On Sol
        Y_DRY_SWING_BLOWER_OFF          = 10097,        //Y161    [A] Dry Swing Blower Off Sol
        Y_DRY_BTM_AIR_CLEANING_ON       = 10098,        //Y162    [A] Dry Bottom Air Cleaning On Sol
        Y_DRY_BTM_AIR_CLEANING_OFF      = 10099,        //Y163    [A] Dry Bottom Air Cleaning Off Sol
        Y_DRY_BTM_CLEANER_SWING_ON      = 10100,        //Y164    [A] Dry Bottom Cleaner Swing On Sol
        Y_DRY_BTM_CLEANER_SWING_OFF     = 10101,        //Y165    [A] Dry Bottom Cleaner Swing Off Sol
        Y_DRY_PICKUP_GUIDE_ON           = 10102,        //Y166    [A] Dry Pick Up Guide On Sol
        Y_DRY_PICKUP_GUIDE_OFF          = 10103,        //Y167    [A] Dry Pick Up Guide Off Sol
        Y_DRY_SHUTTER_L_ON              = 10104,        //Y168    [A] Dry Shutter-L On Sol
        Y_DRY_SHUTTER_L_OFF             = 10105,        //Y169    [A] Dry Shutter-L Off Sol
        Y_DRY_SHUTTER_R_ON              = 10106,        //Y16A    [A] Dry Shutter-R On Sol
        Y_DRY_SHUTTER_R_OFF             = 10107,        //Y16B    [A] Dry Shutter-R Off Sol




        // Picker 1  -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

        Y_PICKER1_VAC_PUMP_AIR_ON       = 10080,        //Y150    [A] Picker-L Vacuum Pump Air On/Off Sol
        Y_PICKER1_VACUMM_ON             = 10081,        //Y151    [A] Picker-L Vacuum On/Off Sol
        Y_PICKER1_VACUUM_BREAK          = 10082,        //Y152    [A] Picker-L Vacuum Break On/Off Sol

        Y_PICKER1_LOADCELL_HOLD         = 10112,        //Y170    [A] Picker-L Loadcell Hold
        Y_PICKER1_LOADCELL_ZERO         = 10113,        //Y171    [A] Picker-L Loadcell Zero


        // Picker 2  -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

        Y_PICKER2_VAC_PUMP_AIR_ON   = 10088,        //Y158    [A] Picker-R Vacuum Pump Air On/Off Sol
        Y_PICKER2_VACUMM_ON         = 10089,        //Y159    [A] Picker-R Vacuum On/Off Sol
        Y_PICKER2_VACUUM_BREAK      = 10090,        //Y15A    [A] Picker-R Vacuum Break On/Off Sol

        Y_PICKER2_LOADCELL_HOLD     = 10116,        //Y174    [A] Picker-R Loadcell Hold
        Y_PICKER2_LOADCELL_ZERO     = 10117,        //Y175    [A] Picker-R Loadcell Zero

        Y_PICKER2_IV1_TRIGGER       = 10120,        //Y178    [A] Picker 2 IV-1 VISION TRIGGER
        Y_PICKER2_IV1_PG1_PLACE     = 10121,        //Y179    [A] Picker 2 IV-1 VISION PROG1 PLACE CHK#1
        Y_PICKER2_IV1_PG2_PLACE     = 10122,        //Y17A    [A] Picker 2 IV-1 VISION PROG2 PLACE CHK#2
        Y_PICKER2_IV1_PG0_EXIST     = 10123,        //Y17B    [A] Picker 2 IV-1 VISION PROG0 EXIST CHK
        Y_PICKER2_IV2_TRIGGER       = 10124,        //Y17C    [A] Picker 2 IV-2 VISION TRIGGER
        Y_PICKER2_IV2_PG1_PLACE     = 10125,        //Y17D    [A] Picker 2 IV-2 VISION PROG1 PLACE CHK#1
        Y_PICKER2_IV2_PG2_PLACE     = 10126,        //Y17E    [A] Picker 2 IV-2 VISION PROG2 PLACE CHK#2
        Y_PICKER2_IV2_PG0_EXIST     = 10127,        //Y17F    [A] Picker 2 IV-2 VISION PROG0 EXIST CHK


        // Out Conveyor  -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

        Y_OUTCONV_IONIZER_STOP      = 10132,        //Y184    [A] Buffer Conveyer Out Ionizer Ion Stop
        Y_OUTCONV_IONIZER_CLEAN     = 10133,        //Y185    [A] Buffer Conveyer Out Ionizer Cleaning
        Y_OUTCONV_IONIZER_EVENT     = 10134,        //Y186    [A] Buffer Conveyer Out Ionizer Event Trigger

        Y_OUTCONV_SMEMA_OUT1        = 10152,        //Y198    Out Conveyor SMEMA_OUT01
        Y_OUTCONV_SMEMA_OUT2        = 10153,        //Y199    Out Conveyor SMEMA_OUT02
        Y_OUTCONV_SMEMA_OUT3        = 10154,        //Y19A    Out Conveyor SMEMA_OUT03
        Y_OUTCONV_SMEMA_OUT4        = 10155,        //Y19B    Out Conveyor SMEMA_OUT04
        Y_OUTCONV_SMEMA_OUT5        = 10156,        //Y19C    Out Conveyor SMEMA_OUT05
        Y_OUTCONV_SMEMA_OUT6        = 10157,        //Y19D    Out Conveyor SMEMA_OUT06
        Y_OUTCONV_SMEMA_OUT7        = 10158,        //Y19E    Out Conveyor SMEMA_OUT07
        Y_OUTCONV_SMEMA_OUT8        = 10159,        //Y19F    Out Conveyor SMEMA_OUT08


        // Stage 1  -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

        Y_STAGE1_TOP_CLEAN_AIR_ON   = 10192,        //Y210    [A] Stage-1 Top Cleaner Air On Sol
        Y_STAGE1_TOP_CLEAN_AIR_OFF  = 10193,        //Y211    [A] Stage-1 Top Cleaner Air Off Sol
        Y_STAGE1_VSHUTTER_ON        = 10194,        //Y212    [A] Stage-1 Vision Shutter On Sol
        Y_STAGE1_VSHUTTER_OFF       = 10195,        //Y213    [A] Stage-1 Vision Shutter Off Sol

        Y_STAGE1_TOP_CLEAN_SPONGE1   = 10200,        //Y218    [A] Stage-1 Top Cleaner Sponge Water On/Off Sol
        Y_STAGE1_TOP_CLEAN_NOZZLE1   = 10201,        //Y219    [A] Stage-1 Top Cleaner Nozzle Water On/Off Sol

        Y_STAGE1_NCG1_AIR1_ON       = 10208,        //Y220    [A] Stage-1 NCG-1 Air Blower-1 On Sol
        Y_STAGE1_NCG1_AIR1_OFF      = 10209,        //Y221    [A] Stage-1 NCG-1 Air Blower-1 Off Sol
        Y_STAGE1_NCG1_AIR2_ON       = 10210,        //Y222    [A] Stage-1 NCG-1 Air Blower-2 On Sol
        Y_STAGE1_NCG1_AIR2_OFF      = 10211,        //Y223    [A] Stage-1 NCG-1 Air Blower-2 Off Sol
        Y_STAGE1_NCG2_AIR1_ON       = 10212,        //Y224    [A] Stage-1 NCG-2 Air Blower-1 On Sol
        Y_STAGE1_NCG2_AIR1_OFF      = 10213,        //Y225    [A] Stage-1 NCG-2 Air Blower-1 Off Sol
        Y_STAGE1_NCG2_AIR2_ON       = 10214,        //Y226    [A] Stage-1 NCG-2 Air Blower-2 On Sol
        Y_STAGE1_NCG2_AIR2_OFF      = 10215,        //Y227    [A] Stage-1 NCG-2 Air Blower-2 Off Sol
        Y_STAGE1_NCG3_AIR1_ON       = 10216,        //Y228    [A] Stage-1 NCG-3 Air Blower-1 On Sol
        Y_STAGE1_NCG3_AIR1_OFF      = 10217,        //Y229    [A] Stage-1 NCG-3 Air Blower-1 Off Sol
        Y_STAGE1_NCG3_AIR2_ON       = 10218,        //Y22A    [A] Stage-1 NCG-3 Air Blower-2 On Sol
        Y_STAGE1_NCG3_AIR2_OFF      = 10219,        //Y22B    [A] Stage-1 NCG-3 Air Blower-2 Off Sol
        Y_STAGE1_NCG1_LENZ_AIR_ON   = 10220,        //Y22C    [A] Stage-1 NCG-1 Lenz Air Blower-3 On Sol
        Y_STAGE1_NCG2_LENZ_AIR_ON   = 10221,        //Y22D    [A] Stage-1 NCG-2 Lenz Air Blower-3 On Sol
        Y_STAGE1_NCG3_LENZ_AIR_ON   = 10222,        //Y22E    [A] Stage-1 NCG-3 Lenz Air Blower-3 On Sol

        Y_STAGE1_NCG_START         = 10234,        //Y23A    [A] Stage-1 NCG Storage Start/Stop

        Y_STAGE1_PROBE_BLOWER_ON    = 10240,        //Y240    [A] Stage-1 Probe Blower On Sol
        Y_STAGE1_PROBE_BLOWER_OFF   = 10241,        //Y241    [A] Stage-1 Probe Blower Off Sol
        Y_STAGE1_TOP_CLEAN_DOWN     = 10242,        //Y242    [A] Stage-1 Top Cleaner Sponge On Sol
        Y_STAGE1_TOP_CLEAN_UP       = 10243,        //Y243    [A] Stage-1 Top Cleaner Sponge Off Sol

        Y_STAGE1_TOP_CLEAN_SPONGE2  = 10256,        //Y250    [A] Stage-1 Top Cleaner Sponge Water On/Off Sol
        Y_STAGE1_TOP_CLEAN_NOZZLE2  = 10257,        //Y251    [A] Stage-1 Top Cleaner Nozzle Water On/Off Sol

        Y_STAGE1_TABLE_VAC_BREAK    = 10260,        //Y254    [A] Stage-1 Chuck Table Vacuum Break On/Off Sol

        Y_STAGE1_WHEEL_CLEAN_WATER  = 10263,        //Y257    [A] Stage-1 Wheel Clean Water On/Off Sol
        Y_STAGE1_IPG_WATER          = 10264,        //Y258    [A] Stage-1 IPG Cooling Water On/Off Sol
        Y_STAGE1_GRINDING_WATER     = 10265,        //Y259    [A] Stage-1 Grinding Water On/Off Sol
        Y_STAGE1_SPINDLE_WATER      = 10266,        //Y25A    [A] Stage-1 Spindle Water On/Off Sol
        Y_STAGE1_SPINDLE_PCW_IN     = 10267,        //Y25B    [A] Stage-1 Spindle PCW In On/Off Sol
        Y_STAGE1_SPINDLE_PCW_OUT    = 10268,        //Y25C    [A] Stage-1 Spindle PCW Out On/Off Sol

        Y_STAGE1_TABLE_CLEAN_WATER  = 10270,        //Y25E    [A] Stage-1  Chuck Table Cleaning Water On/Off Sol
        Y_STAGE1_Water_Drain_Sol    = 10271,        //Y25F    [A] Water Drain Sol

        Y_STAGE1_SPINDLE_BLOWER_ON  = 10272,        //Y260    [A] Stage-1 Spindle Air Blower On Sol
        Y_STAGE1_SPINDLE_BLOWER_OFF = 10273,        //Y261    [A] Stage-1 Spindle Air Blower Off Sol

        Y_STAGE1_LWATER_AIR_MIX_ON  = 10276,        //Y264    [A] Stage-1 Grinding Water Air Mix-L On Sol
        Y_STAGE1_LWATER_AIR_MIX_OFF = 10277,        //Y265    [A] Stage-1 Grinding Water Air Mix-L Off Sol
        Y_STAGE1_RWATER_AIR_MIX_ON  = 10278,        //Y266    [A] Stage-1 Grinding Water Air Mix-R On Sol
        Y_STAGE1_RWATER_AIR_MIX_OFF = 10279,        //Y267    [A] Stage-1 Grinding Water Air Mix-R Off Sol

        Y_STAGE1_TABLE_VACUUM_ON    = 10282,        //Y26A    [A] Stage-1 Table Vacuum On Sol
        Y_STAGE1_TABLE_VACUUM_OFF   = 10283,        //Y26B    [A] Stage-1 Table Vacuum Off Sol


        // Stage 2  -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- -- --

        Y_STAGE2_TOP_CLEAN_AIR_ON   = 10320,        //Y310    [A] Stage-2 Top Cleaner Air On Sol
        Y_STAGE2_TOP_CLEAN_AIR_OFF  = 10321,        //Y311    [A] Stage-2 Top Cleaner Air Off Sol
        Y_STAGE2_VSHUTTER_ON        = 10322,        //Y312    [A] Stage-2 Vision Shutter On Sol
        Y_STAGE2_VSHUTTER_OFF       = 10323,        //Y313    [A] Stage-2 Vision Shutter Off Sol
               
        Y_STAGE2_TOP_CLEAN_SPONGE1  = 10328,       //Y318    [A] Stage-2 Top Cleaner Sponge Water On/Off Sol
        Y_STAGE2_TOP_CLEAN_NOZZLE1  = 10329,       //Y319    [A] Stage-2 Top Cleaner Nozzle Water On/Off Sol

        Y_STAGE2_NCG1_AIR1_ON       = 10336,        //Y320    [A] Stage-1 NCG-1 Air Blower-1 On Sol
        Y_STAGE2_NCG1_AIR1_OFF      = 10337,        //Y321    [A] Stage-1 NCG-1 Air Blower-1 Off Sol
        Y_STAGE2_NCG1_AIR2_ON       = 10338,        //Y322    [A] Stage-1 NCG-1 Air Blower-2 On Sol
        Y_STAGE2_NCG1_AIR2_OFF      = 10339,        //Y323    [A] Stage-1 NCG-1 Air Blower-2 Off Sol
        Y_STAGE2_NCG2_AIR1_ON       = 10340,        //Y324    [A] Stage-1 NCG-2 Air Blower-1 On Sol
        Y_STAGE2_NCG2_AIR1_OFF      = 10341,        //Y325    [A] Stage-1 NCG-2 Air Blower-1 Off Sol
        Y_STAGE2_NCG2_AIR2_ON       = 10342,        //Y326    [A] Stage-1 NCG-2 Air Blower-2 On Sol
        Y_STAGE2_NCG2_AIR2_OFF      = 10343,        //Y327    [A] Stage-1 NCG-2 Air Blower-2 Off Sol
        Y_STAGE2_NCG3_AIR1_ON       = 10344,        //Y328    [A] Stage-1 NCG-3 Air Blower-1 On Sol
        Y_STAGE2_NCG3_AIR1_OFF      = 10345,        //Y329    [A] Stage-1 NCG-3 Air Blower-1 Off Sol
        Y_STAGE2_NCG3_AIR2_ON       = 10346,        //Y32A    [A] Stage-1 NCG-3 Air Blower-2 On Sol
        Y_STAGE2_NCG3_AIR2_OFF      = 10347,        //Y32B    [A] Stage-1 NCG-3 Air Blower-2 Off Sol
        Y_STAGE2_NCG1_LENZ_AIR_ON   = 10348,        //Y32C    [A] Stage-1 NCG-1 Air Blower-3 On Sol
        Y_STAGE2_NCG2_LENZ_AIR_ON   = 10349,        //Y32D    [A] Stage-1 NCG-2 Lenz Air Blower-3 On Sol
        Y_STAGE2_NCG3_LENZ_AIR_ON   = 10350,        //Y32E    [A] Stage-1 NCG-3 Lenz Air Blower-3 On Sol
                                        
        Y_STAGE2_NCG_START          = 10362,        //Y33A    [A] Stage-2 NCG1 Storage Start/Stop

        Y_STAGE2_PROBE_BLOWER_ON    = 10368,        //Y340    [A] Stage-2 Probe Blower On Sol
        Y_STAGE2_PROBE_BLOWER_OFF   = 10369,        //Y341    [A] Stage-2 Probe Blower Off Sol
        Y_STAGE2_TOP_CLEAN_DOWN     = 10370,        //Y342    [A] Stage-2 Top Cleaner Sponge On Sol
        Y_STAGE2_TOP_CLEAN_UP       = 10371,        //Y343    [A] Stage-2 Top Cleaner Sponge Off Sol
                                        
        Y_STAGE2_TOP_CLEAN_SPONGE2  = 10384,        //Y350    [A] Stage-2 Top Cleaner Sponge Water On/Off Sol
        Y_STAGE2_TOP_CLEAN_NOZZLE2  = 10385,        //Y351    [A] Stage-2 Top Cleaner Nozzle Water On/Off Sol
                                        
        Y_STAGE2_TABLE_VAC_BREAK    = 10388,        //Y354    [A] Stage-2 Chuck Table Vacuum Break On/Off Sol

        Y_STAGE2_WHEEL_CLEAN_WATER = 10391,        //Y357    [A] Stage-2 Wheel Clean Water On/Off Sol
        Y_STAGE2_IPG_WATER          = 10392,        //Y358    [A] Stage-2 IPG Cooling Water On/Off Sol
        Y_STAGE2_GRINDING_WATER     = 10393,        //Y359    [A] Stage-2 Grinding Water On/Off Sol
        Y_STAGE2_SPINDLE_WATER      = 10394,        //Y35A    [A] Stage-2 Spindle Water On/Off Sol
        Y_STAGE2_SPINDLE_PCW_IN     = 10395,        //Y35B    [A] Stage-2 Spindle PCW In On/Off Sol
        Y_STAGE2_SPINDLE_PCW_OUT    = 10396,        //Y35C    [A] Stage-2 Spindle PCW Out On/Off Sol
                                              
        Y_STAGE2_TABLE_CLEAN_WATER  = 10398,        //Y35E    [A] Stage-2  Chuck Table Cleaning Water On/Off Sol
        Y_STAGE2_Water_Drain_Sol = 10399,           //Y35F    [A] Water Drain Sol

        Y_STAGE2_SPINDLE_BLOWER_ON = 10400,        //Y360    [A] Stage-2 Top Cleaner Air Blower On Sol
        Y_STAGE2_SPINDLE_BLOWER_OFF = 10401,        //Y361    [A] Stage-2 Top Cleaner Air Blower Off Sol
                                                  
        Y_STAGE2_LWATER_AIR_MIX_ON  = 10404,        //Y364    [A] Stage-2 Grinding Water Air Mix-L On Sol
        Y_STAGE2_LWATER_AIR_MIX_OFF = 10405,        //Y365    [A] Stage-2 Grinding Water Air Mix-L Off Sol
        Y_STAGE2_RWATER_AIR_MIX_ON  = 10406,        //Y366    [A] Stage-2 Grinding Water Air Mix-R On Sol
        Y_STAGE2_RWATER_AIR_MIX_OFF = 10407,        //Y367    [A] Stage-2 Grinding Water Air Mix-R Off Sol
                                             
        Y_STAGE2_TABLE_VACUUM_ON    = 10410,        //Y36A    [A] Stage-2 Table Vacuum On Sol
        Y_STAGE2_TABLE_VACUUM_OFF   = 10411,        //Y36B    [A] Stage-2 Table Vacuum Off Sol






        //Y_GRIND_PUMP1_RUN = 10016,
        //Y_GRIND_PUMP2_RUN = 10017,

        //Y_GRIND_TABLE_EJECT_ON = 10018,
        //Y_GRIND_TABLE_WATER_ON = 10019,
        //Y_GRIND_TABLE_VACUUM_VALVE1_OPEN = 10026,
        //Y_GRIND_TABLE_VACUUM_VALVE1_CLOSE = 10027, //추가
        //Y_GRIND_TABLE_VACUUM_VALVE2_OPEN = 10028,
        //Y_GRIND_TABLE_VACUUM_VALVE2_CLOSE = 10029, //추가

        //Y_GRIND_TOPCLEANER_WATER_ON = 10071,
        //Y_GRIND_TCLEANER_WATER_BLOWER_ON = 10020,
        //Y_GRIND_TCLEANER_DOWN = 10042,
        //Y_GRIND_TCLEANER_UP = 10043,
        //Y_GRIND_TCLEANER_AIR_BLOWER_ON = 10030, // 여기 이후 추가입니다.
        //Y_GRIND_TCLEANER_AIR_BLOWER_OFF = 10031,

        //Y_GRIND_GRINDING_WATER_ON = 10022,
        //Y_GRIND_GRINDING_WATER_AIR_MIX1_ON = 10032,
        //Y_GRIND_GRINDING_WATER_AIR_MIX1_OFF = 10033,
        //Y_GRIND_GRINDING_WATER_AIR_MIX2_ON = 10034,
        //Y_GRIND_GRINDING_WATER_AIR_MIX2_OFF = 10035,
        //Y_GRIND_WHEEL_CLEANER_ON = 10070,
        //Y_GRIND_SPINDLE_WATER_ON = 10023,
        //Y_GRIND_SPINDLE_COOLANT_IN_ON = 10024,
        //Y_GRIND_SPINDLE_COOLANT_OUT_ON = 10025,
        //Y_GRIND_SPINDLE_WATER_AIR_ON = 10038,
        //Y_GRIND_SPINDLE_WATER_AIR_OFF = 10039,

        //Y_GRIND_PROBE_BLOWER_ON = 10040,
        //Y_GRIND_PROBE_BLOWER_OFF = 10041,
        ////Y_GRIND_PROBE_SHUTTER_OPEN = 10036,
        ////Y_GRIND_PROBE_SHUTTER_CLOSE = 10037,

        //Y_GRIND_LASER1_AIR_BLOWER1_ON = 10044,
        //Y_GRIND_LASER1_AIR_BLOWER1_OFF = 10045,
        //Y_GRIND_LASER1_AIR_BLOWER2_ON = 10046,
        //Y_GRIND_LASER1_AIR_BLOWER2_OFF = 10047,
        //Y_GRIND_LASER1_AIR_BLOWER3_ON = 10048,
        //Y_GRIND_LASER1_AIR_BLOWER3_OFF = 10049,
        //Y_GRIND_LASER1_AIR_PURGE_ON = 10050,
        //Y_GRIND_LASER1_AIR_PURGE_OFF = 10051,
        //Y_GRIND_LASER2_AIR_BLOWER1_ON = 10052,
        //Y_GRIND_LASER2_AIR_BLOWER1_OFF = 10053,
        //Y_GRIND_LASER2_AIR_BLOWER2_ON = 10054,
        //Y_GRIND_LASER2_AIR_BLOWER2_OFF = 10055,
        //Y_GRIND_LASER2_AIR_BLOWER3_ON = 10056,
        //Y_GRIND_LASER2_AIR_BLOWER3_OFF = 10057,
        //Y_GRIND_LASER2_AIR_PURGE_ON = 10058,
        //Y_GRIND_LASER2_AIR_PURGE_OFF = 10059,
        //Y_GRIND_LASER3_AIR_BLOWER1_ON = 10060,
        //Y_GRIND_LASER3_AIR_BLOWER1_OFF = 10061,
        //Y_GRIND_LASER3_AIR_BLOWER2_ON = 10062,
        //Y_GRIND_LASER3_AIR_BLOWER2_OFF = 10063,
        //Y_GRIND_LASER3_AIR_BLOWER3_ON = 10064,
        //Y_GRIND_LASER3_AIR_BLOWER3_OFF = 10065,
        //Y_GRIND_LASER3_AIR_PURGE_ON = 10066,
        //Y_GRIND_LASER3_AIR_PURGE_OFF = 10067,
        //Y_GRIND_LASER1_STORAGE = 10068,
        ////Y_GRIND_LASER2_STORAGE = 10069,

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

                Set(EIo.X_MAIN_EMO_LD_FRONT1, true);
                Set(EIo.X_MAIN_EMO_LD_FRONT2, true);
                Set(EIo.X_MAIN_EMO_LD_FRONT3, true);
                Set(EIo.X_MAIN_EMO_LD_REAR1, true);

                Set(EIo.X_MAIN_EMO_STAGE1_FRONT, true);
                Set(EIo.X_MAIN_EMO_STAGE1_EBOX, true);
                Set(EIo.X_MAIN_EMO_STAGE1_SIDE, true);

                Set(EIo.X_MAIN_EMO_STAGE2_FRONT, true);
                Set(EIo.X_MAIN_EMO_STAGE2_EBOX, true);
                Set(EIo.X_MAIN_EMO_STAGE2_SIDE, true);

                Set(EIo.X_MAIN_DOOR_LD_FRONT1, true);
                Set(EIo.X_MAIN_DOOR_LD_FRONT2, true);
                Set(EIo.X_MAIN_DOOR_LD_FRONT3, true);
                Set(EIo.X_MAIN_DOOR_LD_FRONT4, true);
                Set(EIo.X_MAIN_DOOR_LD_FRONT5, true);
                Set(EIo.X_MAIN_DOOR_LD_FRONT6, true);
                Set(EIo.X_MAIN_DOOR_LD_FRONT7, true);

                Set(EIo.X_INCONV_IONIZER_ON, true);
                Set(EIo.X_OUTCONV_IONIZER_ON, true);

                Set(EIo.X_MAIN_PUMP1_FLOW_LOW, true);
                Set(EIo.X_MAIN_PUMP1_TEMP_HIGH, true);
                Set(EIo.X_MAIN_PUMP1_OVERLOAD, true);

                Set(EIo.X_MAIN_PUMP2_FLOW_LOW, true);
                Set(EIo.X_MAIN_PUMP2_TEMP_HIGH, true);
                Set(EIo.X_MAIN_PUMP2_OVERLOAD, true);


                //Set(EIo.X_MAIN_MANUAL_JIG_DETECT1, false);
                //Set(EIo.X_MAIN_MANUAL_JIG_DETECT2, false);
                //Set(EIo.X_GRIND_WHEEL_DETECT, false);

                Set(EIo.X_STAGE1_TOOL_SETTER,       true);
                Set(EIo.X_STAGE1_TOOL_SETTER_OVER,  true);
                Set(EIo.X_STAGE2_TOOL_SETTER,       true);
                Set(EIo.X_STAGE2_TOOL_SETTER_OVER,  true);


                // A접점 초기화
                Set(EIo.X_STAGE1_MAIN_AIR1, true);
                Set(EIo.X_STAGE1_MAIN_AIR2, true);

                Set(EIo.X_STAGE2_MAIN_AIR1, true);
                Set(EIo.X_STAGE2_MAIN_AIR2, true);

                Set(EIo.X_STAGE1_MAIN_AIR1, true);
                Set(EIo.X_STAGE1_MAIN_AIR2, true);

                Set(EIo.X_MAIN_GPS1_CONTROL_POWER, true);       // = 1344,     //X278    [A] GPS1 Control Power On Check (G-MC01)
                Set(EIo.X_MAIN_GPS1_MOTOR_POWER, true);         // = 1345,     //X279    [A] GPS1 Servo Motor Power On Check (G-MC100)
                Set(EIo.X_MAIN_GPS1_SERVO_POWER, true);         // = 1346,     //X27A    [A] GPS1 Servo Control Power On Check (G-MC200)
                Set(EIo.X_MAIN_GPS1_SPINDLEZ_POWER, true);      // = 1347,     //X27B    [A] GPS1 Spindle-Z Power On Check (G-MC300)
                Set(EIo.X_MAIN_GPS1_LOADER_POWER, true);        // = 1348,     //X27C    [A] GPS1 Loader Power On Check (G-MC400)
                Set(EIo.X_MAIN_GPS1_LDCONTROL_POWER, true);     // = 1349,     //X27D    [A] GPS1 Loader Control Power On Check (G-MC500)


               // Set(EIo.X_MAIN_GPS2_CONTROL_POWER, true);       // = 1488,     //X378    [A] GPS2 Control Power On Check (G-MC01)
                Set(EIo.X_MAIN_GPS2_MOTOR_POWER, true);         // = 1489,     //X379    [A] GPS2 Servo Motor Power On Check (G-MC100)
                Set(EIo.X_MAIN_GPS2_SERVO_POWER, true);         // = 1490,     //X37A    [A] GPS2 Servo Control Power On Check (G-MC200)
                Set(EIo.X_MAIN_GPS2_SPINDLEZ_POWER, true);      // = 1491,     //X37B    [A] GPS2 Spindle-Z Power On Check (G-MC300)
                Set(EIo.X_MAIN_GPS2_SPINDLE_POWER, true);       // = 1492,     //X37C    [A] GPS2 Spindle Power On Check (G-MC600)
                Set(EIo.X_MAIN_GPS2_PUMP_POWER, true);          // = 1493,     //X37D    [A] GPS2 Pump Power On Che


                Set(EIo.X_INRAIL_AIR, true);                    // = 1071,     // [A] Inrail Air Press Check
                Set(EIo.X_PICKER1_AIR, true);                   // = 1080,     // [A] Picker-L Air Press Check
                Set(EIo.X_PICKER2_AIR, true);                   // = 1088,     // [A] Picker-R Air Press Check

            }
            else
            { 
                _manager = new Wmx3IoManager(Paths.TOOLS_IO, Paths.TOOLS_ANALOG); 
            }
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

        public static double GetAnalog(EIo io, int unit = 2)
        {
            return _manager.GetAnalog((int)io, unit);
        }
    }
}

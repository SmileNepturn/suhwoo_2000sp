using SwData;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public enum EErr
    {
        /// <summary>
        /// 아무런 Error가 없다. 초기값으로 지정된 에러가 없는 경우로 지정.
        /// </summary>
        NONE,

        // System and Common
        MAIN_PRESSURE1_ERROR = 10,
        MAIN_PRESSURE2_ERROR,
        MAIN_POWER_CONTROL_OFF,
        MAIN_POWER_SERVO_OFF,
        MAIN_POWER_SERVO_CONTROL_OFF,
        MAIN_POWER_SPINDLE_Z_OFF,
        MAIN_POWER_SPINDLE_OFF,
        MAIN_POWER_PUMP_OFF,
        //MAIN_ELECTRICAL_BOX_SMOKE_DETECT,


        // Stage 1
        STAGE1_ERROR = 1000,
        STAGE1_Y_AXIS_ERROR,
        STAGE1_Z_AXIS_ERROR,
        STAGE1_PX_AXIS_ERROR,
        STAGE1_PZ_AXIS_ERROR,
        STAGE1_DZ_AXIS_ERROR,
        STAGE1_VX_AXIS_ERROR,

        STAGE1_INVALID_SEQUENCE_NUMBER,
        STAGE1_SPINDLE_ERROR,
        STAGE1_PROBE_ERROR,
        STAGE1_PROBE_BLOWER_ERROR,
        STAGE1_TOPCLEANER_ERROR,
        STAGE1_TOPCLEANER_SPONGE_WATER_ERROR,
        STAGE1_TOPCLEANER_WATER_KNIFE_ERROR,
        STAGE1_TOPCLEANER_AIR_KNIFE_ERROR,
        STAGE1_SPINDLE_COOLANT_ERROR,
        STAGE1_SPINDLE_WATER_ERROR,
        STAGE1_WHEEL_CLEANER_ERROR,
        STAGE1_GRINDING_WATER_ERROR,
        STAGE1_TABLE_VACUUM_TIMEOUT,
        STAGE1_TABLE_VACUUM_ERROR,
        STAGE1_TABLE_EJECT_TIMEOUT,
        STAGE1_TABLE_WATER_TIMEOUT,
        STAGE1_PUMP_ERROR,
        STAGE1_PUMP_FLOW_LOW,
        STAGE1_PUMP_TEMP_HIGH,
        STAGE1_PUMP_OVERLOAD,
        STAGE1_TOOLSETTER_OVERLOAD,
        STAGE1_LASER_ERROR,
        STAGE1_LEAK_SENSOR_ERROR,
        STAGE1_WHEEL_NOT_DETECT,
        STAGE1_STRIP_NOT_DETECT,
        STAGE1_STRIP_DETECT,

        STAGE1_PUMP_LEAK,
        STAGE1_PUMP_WATERBOX_LEAK,
        STAGE1_PUMP1_OFF,
        STAGE1_PUMP1_FLOW_LOW,
        STAGE1_PUMP1_TEMP_HIGH,
        STAGE1_PUMP1_OVERLOAD,
        STAGE1_PUMP2_OFF,
        STAGE1_PUMP2_FLOW_LOW,
        STAGE1_PUMP2_TEMP_HIGH,
        STAGE1_PUMP2_OVERLOAD,
        STAGE1_BELLOWS_UP,
        STAGE1_TS_TABLE_GAP_LIMIT_OVER,


        // Stage 2
        STAGE2_ERROR = 2000,
        STAGE2_Y_AXIS_ERROR,
        STAGE2_Z_AXIS_ERROR,
        STAGE2_PX_AXIS_ERROR,
        STAGE2_PZ_AXIS_ERROR,
        STAGE2_DZ_AXIS_ERROR,
        //STAGE2_VX_AXIS_ERROR,
         
        STAGE2_INVALID_SEQUENCE_NUMBER,
        STAGE2_SPINDLE_ERROR,
        STAGE2_PROBE_ERROR,
        STAGE2_PROBE_BLOWER_ERROR,
        STAGE2_TOPCLEANER_ERROR,
        STAGE2_TOPCLEANER_SPONGE_WATER_ERROR,
        STAGE2_TOPCLEANER_WATER_KNIFE_ERROR,
        STAGE2_TOPCLEANER_AIR_KNIFE_ERROR,
        STAGE2_SPINDLE_COOLANT_ERROR,
        STAGE2_SPINDLE_WATER_ERROR,
        STAGE2_WHEEL_CLEANER_ERROR,
        STAGE2_GRINDING_WATER_ERROR,
        STAGE2_TABLE_VACUUM_TIMEOUT,
        STAGE2_TABLE_VACUUM_ERROR,
        STAGE2_TABLE_EJECT_TIMEOUT,
        STAGE2_TABLE_WATER_TIMEOUT,
        STAGE2_PUMP_ERROR,
        STAGE2_PUMP_FLOW_LOW,
        STAGE2_PUMP_TEMP_HIGH,
        STAGE2_PUMP_OVERLOAD,
        STAGE2_TOOLSETTER_OVERLOAD,
        STAGE2_LASER_ERROR,
        STAGE2_LEAK_SENSOR_ERROR,
        STAGE2_WHEEL_NOT_DETECT,
        STAGE2_STRIP_NOT_DETECT,
        STAGE2_STRIP_DETECT,

        STAGE2_PUMP_LEAK,
        STAGE2_PUMP_WATERBOX_LEAK,
        STAGE2_PUMP1_OFF,
        STAGE2_PUMP1_FLOW_LOW,
        STAGE2_PUMP1_TEMP_HIGH,
        STAGE2_PUMP1_OVERLOAD,
        STAGE2_PUMP2_OFF,
        STAGE2_PUMP2_FLOW_LOW,
        STAGE2_PUMP2_TEMP_HIGH,
        STAGE2_PUMP2_OVERLOAD,
        STAGE2_BELLOWS_UP,
        STAGE2_TS_TABLE_GAP_LIMIT_OVER,


        // Handler Alarm 추가

        // In Conveyor
        IN_CONV_ERROR = 3000,
        IN_CONV_R1_AXIS_ERROR,                  // In Conveyor 회전 R축 Master
        IN_CONV_R2_AXIS_ERROR,                  // In Conveyor 회전 R축 Slave
        IN_CONV_Y1_AXIS_ERROR,                  // In Conveyor 폭 조정 Y축
        IN_CONV_Y2_AXIS_ERROR,                  // In Conveyor 위치 이동 Y축
        IN_CONV_BY_AXIS_ERROR,                  // In Conveyor BCR Y축
        IN_CONV_INVALID_SEQUENCE_NUMBER,        // Invaild Sequence step number

        IN_CONV_DETECT_IN_ERROR,                // In 감지 센서가 감지되고 있다. 제품이 존재한다.
        IN_CONV_DETECT_ARRIVE_ERROR,            // Arrive 센서가 감지되고 있다. 제품이 존재한다.
        IN_CONV_LOADING_TIMEOUT,                // 제품 Loading 제한 시간 초과, Arrive 센서 미감지
        IN_CONV_UNLOADING_TIMEOUT,              // 제품 Loading 제한 시간 초과, Arrive 센서 감지 혹은 In-Rail Gripper 센서 미감지
        IN_CONV_BARCODE_READ_ERROR,             // barcode를 정상적으로 읽지 못하였다.




        // In Rail
        IN_RAIL_ERROR = 4000,
        IN_RAIL_Y_AXIS_ERROR,                   // In rail 자재 폭 조절 Y축
        IN_RAIL_X_AXIS_ERROR,                   // In Rail Feeder X축
        IN_RAIL_Z_AXIS_ERROR,                   // In Rail Lifter Z축
        IN_RAIL_INVALID_SEQUENCE_NUMBER,        // Invaild Sequence step number

        IN_RAIL_IN_DETECT_ERROR,                // In Rail의 진입부 IN 센서 감지 에러
        IN_RAIL_STRIP_DETECT_ERROR,             // In Rail의 제품 감지센서 감지 에러
        IN_RAIL_STRIP_NOT_DETECT_ERROR,         // In Rail의 제품 감지센서 미감지 에러
        IN_RAIL_GRIPPER_DETECT,                 // In Rail의 Gripper에 제품이 감지되고 있다.
        IN_RAIL_GRIPPER_NOT_DETECT,             // In Rail의 Gripper에 제품 감지가 되지 않는다.
        IN_RAIL_GRIPPER_CLAMP_ERROR,            // In Rail의 Gripper Clamp 동작 실패
        IN_RAIL_GRIPPER_UNCLAMP_ERROR,          // In Rail의 Gripper UnClamp 동작 실패
        IN_RAIL_LIFTER_VACUUM_ON_ERROR,         // In Rail Lifter Plate의 진공 흡착 실패
        IN_RAIL_LIFTER_VACUUM_OFF_ERROR,        // In Rail Lifter Plate의 진공 파기 실패
        IN_RAIL_CLEANER_ERROR,                  // In Rail의 Suction Cleaner 동작 실패
        IN_RAIL_LOADING_ERROR,                  // In Rail에서 제품 Loading에 실패
        IN_RAIL_ALIGN_ERROR,                    // In Rail에서 제품 정위치 정렬에 실패
        IN_RAIL_BARCODE_READ_ERROR,             // In Rail에서 Barcode 읽기 실패




        // Picker 1 
        PICKER1_ERROR = 5000,
        PICKER1_X_AXIS_ERROR,               // Picker 1 X축
        PICKER1_Z_AXIS_ERROR,               // Picker 1 Z축
        PICKER1_R_AXIS_ERROR,               // Picker 1 R축
        PICKER1_INVALID_SEQUENCE_NUMBER,        // Invaild Sequence step number

        PICKER1_VACUUM_ON_ERROR,            // Picker 1 진공 흡착 실패
        PICKER1_VACUUM_OFF_ERROR,           // Picker 1 진공 파기 실패
        PICKER1_VACUUM_DETECT_ERROR,        // Picker 1 진공이 흡착된 상태 에러, 제품이 없어야 되는데 진공이 흡착되어있다.
        PICKER1_VACUUM_NOT_DETECT_ERROR,    // Picker 1 진공이 파기된된 상태 에러, 제품이 존재하지 않는다.
        PICKER1_DATA_MISSING_ERROR,         // Picker 1 진공이 흡착된 상태와 제품 데이터의 상태와 일치하지 않음
        PICKER1_ROTATE0_ERROR,              // Picker 1 0도 회전 실패
        PICKER1_ROTATE90_ERROR,             // Picker 1 90도 회전 실패

        PICKER1_PICKUP_INRAIL_ERROR,        // Picker 1 In-Rail에서 자재를 집어올리는 동작 실패
        PICKER1_PICKUP_STAGE1_ERROR,        // Picker 1 Stage 1에서 자재를 집어올리는 동작 실패
        PICKER1_PICKUP_STAGE2_ERROR,        // Picker 1 Stage 2에서 자재를 집어올리는 동작 실패
        PICKER1_PLACE_STAGE1_ERROR,         // Picker 1 Stage 1로 자재를 내려놓는 동작 실패
        PICKER1_PLACE_STAGE2_ERROR,         // Picker 1 Stage 2로 자재를 내려놓는 동작 실패


        // Picker 2
        PICKER2_ERROR = 6000,
        PICKER2_X_AXIS_ERROR,          // Picker 2 X축
        PICKER2_Z_AXIS_ERROR,          // Picker 2 Z축
        PICKER2_R_AXIS_ERROR,          // Picker 2 R축
        PICKER2_INVALID_SEQUENCE_NUMBER,        // Invaild Sequence step number

        PICKER2_VACUUM_ON_ERROR,            // Picker 2 진공 흡착 실패
        PICKER2_VACUUM_OFF_ERROR,           // Picker 2 진공 파기 실패
        PICKER2_VACUUM_DETECT_ERROR,        // Picker 1 진공이 흡착된 상태 에러, 제품이 없어야 되는데 진공이 흡착되어있다.
        PICKER2_VACUUM_NOT_DETECT_ERROR,    // Picker 1 진공이 파기된된 상태 에러, 제품이 존재하지 않는다.
        PICKER2_DATA_MISSING_ERROR,         // Picker 1 진공이 흡착된 상태와 제품 데이터의 상태와 일치하지 않음
        PICKER2_ROTATE0_ERROR,              // Picker 2 0도 회전 실패
        PICKER2_ROTATE90_ERROR,             // Picker 2 90도 회전 실패

        PICKER2_PICKUP_STAGE1_ERROR,        // Picker 2 Stage 1에서 자재를 집어올리는 동작 실패
        PICKER2_PICKUP_STAGE2_ERROR,        // Picker 2 Stage 2에서 자재를 집어올리는 동작 실패
        PICKER2_PLACE_STAGE1_ERROR,         // Picker 2 Stage 1로 자재를 내려놓는 동작 실패
        PICKER2_PLACE_STAGE2_ERROR,         // Picker 2 Stage 2로 자재를 내려놓는 동작 실패
        PICKER2_PLACE_DRYER_ERROR,          // Picker 2 Dryer로 자재를 내려놓는 동작 실패

        PICKER2_SPONGE_CLEAN_ERROR,          // Picker 2 Dryer로 자재를 내려놓는 동작 실패
        PICKER2_BOTTOM_CLEAN_ERROR,          // Picker 2 Dryer로 자재를 내려놓는 동작 실패

        PICKER2_VISION_PROGRAM_ERROR,       // Picker 2 IV Vision program 지정 오류
        PICKER2_VISION_BEFORE_CHECK_ERROR,  // Picker 2 Dryer에 자재를 내려놓기전 비전 검사 실패
        PICKER2_VISION_AFTER_CHECK_ERROR,   // Picker 2 Dryer에 자재를 내려놓은 후 비전 검사 실패


        // Drer
        DRYER_ERROR = 7000,
        DRYER_X_AXIS_ERROR,            // Dryer Pusher X축
        DRYER_Z_AXIS_ERROR,            // Dryer Z축
        DRYER_R_AXIS_ERROR,            // Dryer Rotate R축
        DRYER_SR_AXIS_ERROR,           // Dryer Swing R축
        DRYER_INVALID_SEQUENCE_NUMBER,        // Invaild Sequence step number

        DRYER_DATA_MISSING_ERROR,       // Dryer 상황과 자재 데이터간에 일치하지 않는다.
        DRYER_STRIP_EXIST_ERROR,        // Dryer에 제품이 존재한다.
        DRYER_SHUTTER_OPEN_ERROR,       // Dryer Shutter Open 실패
        DRYER_SHUTTER_CLOSE_ERROR,      // Dryer Shutter Close 실패
        DRYER_GUIDE_OPEN_ERROR,         // Dryer Pickup Guide Open 실패
        DRYER_GUIDE_CLOSE_ERROR,        // Dryer Pickup Guide Close 실패
        DRYER_PUSHER_NOT_WAIT_ERROR,     // Dryer Pusher X축이 대기 위치가 아니다.
        DRYER_PUSHER_OVERLOAD_ERROR,     // Dryer Pusher Overload 감지
        DRYER_Z_AXIS_NOT_WAIT_ERROR,     // Dryer Z축이 대기 위치가 아니다.
        DRYER_SWING_NOT_WAIT_ERROR,     // Dryer Swing축이 대기 위치가 아니다.



        // Out Conveyor
        OUT_CONV_ERROR = 8000,
        OUT_CONV_R1_AXIS_ERROR,             // Out Conveyor 회전 R축 Master
        OUT_CONV_R2_AXIS_ERROR,             // Out Conveyor 회전 R축 Slave
        OUT_CONV_Y1_AXIS_ERROR,             // Out Conveyor 폭 조정 Y축
        OUT_CONV_Y2_AXIS_ERROR,             // Out Conveyor 위치 이동 Y축
        OUT_CONV_INVALID_SEQUENCE_NUMBER,   // Out Conveyor Invaild Sequence step number

        OUT_CONV_DATA_MISSING_ERROR,        // Out Conveyor 상황과 자재 데이터간에 일치하지 않는다.
        OUT_CONV_DETECT_IN_ERROR,           // Out Conveyor의 In 감지 센서가 감지되고 있다. 제품이 존재한다.
        OUT_CONV_DETECT_ARRIVE_ERROR,       // Out Conveyor의 Arrive 센서가 감지되고 있다. 제품이 존재한다.
        OUT_CONV_LOADING_TIMEOUT,           // Out Conveyor의 제품 Loading 제한 시간 초과, Arrive 센서 미감지
        OUT_CONV_UNLOADING_TIMEOUT,         // Out Conveyor의 제품 Loading 제한 시간 초과, Arrive 센서 감지 혹은 In-Rail Gripper 센서 미감지




        //LASER_ERROR,
    }

    public struct ErrData
    {
        public int Code;
        public string Name;
        public string Image;                // 알람 화면에 보여줄 이미지 이름
        public string Note;
    }

    public static class Error
    {
        private static string PATH = Paths.ERR_CSV + "err.csv";

        private static ErrorDB _errDB = new ErrorDB(Paths.ERR_DB);
        public static ErrorDB ErrDB => _errDB;
        private static Dictionary<EErr, ErrData> _errMap = new Dictionary<EErr, ErrData>();
        public static Dictionary<EErr, ErrData> ErrMap => _errMap;

        public static EErr CurError = EErr.NONE;
        public static string Curtext = "";
        public static List<ErrData> List => _errMap.Values.OrderBy(e => e.Code).ToList();

        public static void Load()
        {
            var lines = new List<string>();

            // 1. 기존 CSV 로드
            if (File.Exists(PATH))
            {
                lines = File.ReadAllLines(PATH).ToList();

                foreach (var line in lines.Skip(1)) // skip header
                {
                    var parts = line.Split(',');
                    if (parts.Length < 3) continue;

                    if (Enum.TryParse(parts[1], out EErr err))
                    {
                        _errMap[err] = new ErrData
                        {
                            Code = int.Parse(parts[0]),
                            Name = parts[1],
                            Image = parts.Length > 2 ? parts[2] : "",  // 안전한 접근
                            Note = parts.Length > 3 ? parts[3] : ""    // 안전한 접근
                        };
                    }
                }
            }
            else
            {
                // 파일이 없으면 헤더 생성
                lines.Add("Code,Name,Note");
            }

            // 2. Enum 전체와 비교해서 누락 항목 추출
            var added = false;
            foreach (EErr err in Enum.GetValues(typeof(EErr)))
            {
                if (!_errMap.ContainsKey(err))
                {
                    var data = new ErrData
                    {
                        Code = (int)err,
                        Name = err.ToString(),
                        Image = "",
                        Note = ""
                    };

                    _errMap[err] = data;
                    lines.Add($"{data.Code},{data.Name},{data.Image},{data.Note}");
                    added = true;
                }
            }

            // 3. 누락 항목 있었으면 CSV 다시 저장
            if (added)
            {
                File.WriteAllLines(PATH, lines);
            }
        }

        public static void Set(EErr err, string txt)
        {
            if (Data.State == EState.ERROR && CurError == err)
                return;

            Data.State = EState.ERROR;
            CurError = err;
            Curtext = txt;
            int code = (int)err;
            _errDB.Insert(
                        code: code.ToString(),
                        name: _errMap[err].Name,
                        message: txt);
            MessageManager.ShowError();
        }

        public static void Reset()
        {
            CurError = EErr.NONE;
            Curtext = "";
            _errDB.Insert("0", "RESET", "Error cleared");
        }
    }
}

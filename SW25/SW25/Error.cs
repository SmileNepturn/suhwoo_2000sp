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
        NONE,

        MAIN_PRESSURE1_ERROR,
        MAIN_PRESSURE2_ERROR,
        MAIN_POWER_CONTROL_OFF,
        MAIN_POWER_SERVO_OFF,
        MAIN_POWER_SERVO_CONTROL_OFF,
        MAIN_POWER_SPINDLE_Z_OFF,
        MAIN_POWER_SPINDLE_OFF,
        MAIN_POWER_PUMP_OFF,
        MAIN_ELECTRICAL_BOX_SMOKE_DETECT,

        GRIND_Y_AXIS_ERROR,
        GRIND_Z_AXIS_ERROR,
        GRIND_PX_AXIS_ERROR,
        GRIND_PZ_AXIS_ERROR,
        GRIND_DZ_AXIS_ERROR,
        GRIND_VX_AXIS_ERROR,

        GRIND_INVALID_SEQUENCE_NUMBER,
        GRIND_SPINDLE_RUN_TIMEOUT,
        GRIND_PROBE_NOT_OPEN,
        GRIND_PROBE_READ_TIMEOUT,
        GRIND_PROBE_READ_VALUE_FAIL,
        GRIND_PROBE_BLOWER_TIMEOUT,
        GRIND_PROBE_SHUTTER_TIMEOUT,
        GRIND_IPG_MOVE_TIMEOUT,
        GRIND_IPG_COOLANT_TIMEOUT,
        GRIND_TOPCLEANER_MOVE_TIMEOUT,
        GRIND_TOPCLEANER_SPONGE_WATER_TIMEOUT,
        GRIND_TOPCLEANER_WATER_KNIFE_TIMEOUT,
        GRIND_TOPCLEANER_AIR_KNIFE_TIMEOUT,
        GRIND_SPINDLE_COOLANT_TIMEOUT,
        GRIND_SPINDLE_WATER_TIMEOUT,
        GRIND_SPINDLE_WATER_FLOW_ERROR,
        GRIND_WHEEL_CLEANER_TIMEOUT,
        GRIND_WHEEL_CLEANER_FLOW_ERROR,
        GRIND_GRINDING_WATER_TIMEOUT,
        GRIND_GRINDING_WATER_FLOW_ERROR,
        GRIND_TABLE_VACUUM_TIMEOUT,
        GRIND_TABLE_VACUUM_ERROR,
        GRIND_TABLE_EJECT_TIMEOUT,
        GRIND_TABLE_WATER_TIMEOUT,
        GRIND_PUMP_ERROR,
        GRIND_TOOLSETTER_OVERLOAD,
        GRIND_LASER_ERROR,
        GRIND_LEAK_SENSOR_ERROR,
        GRIND_WHEEL_NOT_DETECT,
        GRIND_STRIP_NOT_DETECT,
        GRIND_STRIP_DETECT,

        LASER_ERROR,
    }

    public struct ErrData
    {
        public int Code;
        public string Name;
        public string Note;
    }

    public static class Error
    {
        private static string PATH = Paths.ERR + "err.csv";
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
                            Note = parts[2]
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
                        Note = ""
                    };

                    _errMap[err] = data;
                    lines.Add($"{data.Code},{data.Name},{data.Note}");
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

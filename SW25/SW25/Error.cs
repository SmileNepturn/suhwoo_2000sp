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

        MAIN_PRESSURE1_ERROR = 10,
        MAIN_PRESSURE2_ERROR,
        MAIN_POWER_CONTROL_OFF,
        MAIN_POWER_SERVO_OFF,
        MAIN_POWER_SERVO_CONTROL_OFF,
        MAIN_POWER_SPINDLE_Z_OFF,
        MAIN_POWER_SPINDLE_OFF,
        MAIN_POWER_PUMP_OFF,
        MAIN_ELECTRICAL_BOX_SMOKE_DETECT,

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
        STAGE1_TOOLSETTER_OVERLOAD,
        STAGE1_LASER_ERROR,
        STAGE1_LEAK_SENSOR_ERROR,
        STAGE1_WHEEL_NOT_DETECT,
        STAGE1_STRIP_NOT_DETECT,
        STAGE1_STRIP_DETECT,

        STAGE2_ERROR = 2000,
        STAGE2_Y_AXIS_ERROR,
        STAGE2_Z_AXIS_ERROR,
        STAGE2_PX_AXIS_ERROR,
        STAGE2_PZ_AXIS_ERROR,
        STAGE2_DZ_AXIS_ERROR,
        STAGE2_VX_AXIS_ERROR,
         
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
        STAGE2_TOOLSETTER_OVERLOAD,
        STAGE2_LASER_ERROR,
        STAGE2_LEAK_SENSOR_ERROR,
        STAGE2_WHEEL_NOT_DETECT,
        STAGE2_STRIP_NOT_DETECT,
        STAGE2_STRIP_DETECT,


        //LASER_ERROR,
    }

    public struct ErrData
    {
        public int Code;
        public string Name;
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

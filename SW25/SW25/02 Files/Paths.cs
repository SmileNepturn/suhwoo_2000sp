using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public static class Paths
    {
        public static readonly string BASE = @"D:\Suhwoo\SG2000SP\";
        public static readonly string START = BASE + @"Program\";
        public static readonly string LOG = @"D:\LOG\SG2000SP\";
        public static readonly string SPC = @"D:\LOG\SG2000SP\SPC\";
        public static readonly string ERR = @"D:\LOG\SG2000SP\Error\";
        public static readonly string ERR_DB = BASE + @"Error\error.db";
        public static readonly string ERR_CSV = BASE + @"Error\";
        public static readonly string ERR_IMG = ERR + @"Image\";
        /// <summary>
        /// 레서피 파일 경로
        /// </summary>
        public static readonly string RECIPE = BASE + @"Recipe\";
        public static readonly string CONFIG = BASE + @"Config\";
        public static readonly string CONFIG_LAST = CONFIG + @"last.dat";
        public static readonly string CONFIG_TABLE = CONFIG + @"table.dat";
        public static readonly string PARTS = BASE + @"Parts\";
        public static readonly string WHEEL = PARTS + @"Wheel\";
        //public static readonly string WHEEL_DB = PARTS + @"Wheel\";
        public static readonly string PAD = PARTS + @"Pad\";
        public static readonly string PAD_DB = PAD + @"pad_history.db";
        public static readonly string DRESS = PARTS + @"Dresser\";

        public static readonly string TOOLS = BASE + @"Tools\";
        public static readonly string TOOLS_IO = TOOLS + "io.csv";
        public static readonly string TOOLS_ANALOG = TOOLS + "analog.json";
        public static readonly string TOOLS_SOL = TOOLS + "solenoid.json";
        public static readonly string TOOLS_MOTION = TOOLS + "motion.json";
        public static readonly string TOOLS_SPINDLE = TOOLS + "spindle.json";
        public static readonly string TOOLS_PROBE = TOOLS + "probe.json";
        public static readonly string TOOLS_PROBERE = TOOLS + "probe_repeat.json";
        public static readonly string TOOLS_LASER = TOOLS + "laser.json";
        public static readonly string TOOLS_TLAMP = TOOLS + "towerlamp.json";

        public static void Initialize()
        {
            if (!Directory.Exists(LOG)) Directory.CreateDirectory(LOG);
            if (!Directory.Exists(SPC)) Directory.CreateDirectory(SPC);
            if (!Directory.Exists(ERR)) Directory.CreateDirectory(ERR);
            if (!Directory.Exists(RECIPE)) Directory.CreateDirectory(RECIPE);
            if (!Directory.Exists(CONFIG)) Directory.CreateDirectory(CONFIG);
            if (!Directory.Exists(PARTS)) Directory.CreateDirectory(PARTS);
            if (!Directory.Exists(WHEEL)) Directory.CreateDirectory(WHEEL);
            if (!Directory.Exists(PAD)) Directory.CreateDirectory(PAD);
            if (!Directory.Exists(DRESS)) Directory.CreateDirectory(DRESS);
            if (!Directory.Exists(TOOLS)) Directory.CreateDirectory(TOOLS);
        }

        /// <summary>
        /// 지정된 날짜로 경로 생성. yyyy\\MM\\dd
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static string GetDatePath(DateTime date)
        {
            return Path.Combine(date.Year.ToString(),
                                date.Month.ToString("D2"),
                                date.Day.ToString("D2"));
        }
    }
}

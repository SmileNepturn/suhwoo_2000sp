using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwUtil.Files;

namespace SW25
{
    public class Last
    {
        public string[] Group { get; set; }
        public string[] Recipe { get; set; }
        public string[] Wheel { get; set; }

        public Last()
        {
            Group = new string[Globals.GRIND_COUNT];
            Recipe = new string[Globals.GRIND_COUNT];
            Wheel = new string[Globals.GRIND_COUNT];
        }
    }

    public static class LastConfig
    {
        public static Last Data = new Last();

        public static void Save()
        {
            var json = new JsonFileSerializer<Last>();
            json.Save(Paths.CONFIG_LAST, Data);
        }

        public static void Load()
        {
            var serializer = new JsonFileSerializer<Last>();
            var loaded = serializer.Load(Paths.CONFIG_LAST);
            Data.CopyPropertiesFrom(loaded); // 자동 복사
        }
    }
}

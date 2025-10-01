using SwTools.Probe;
using SwTools.Probe.Keyence;
using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;

namespace SW25
{
    public class PrbRepeat
    {
        public double Table;
        public DateTime Time;
        public double[] Ref = new double[10];
        public double[] Center = new double[10];
        public double[] Thickness = new double[10];
    }

    public static class Probe
    {
        private static IPrbManager _manager;

        public static IPrbManager Manager => _manager;

        public static List<PrbRepeat> Repeats;

        public static void Initialize()
        {
            int cnt = 2;            // Probe는 2개를 사용한다.

            if (Data.IsVirtual)
            { _manager = new VrPrbManager(cnt, Paths.TOOLS_PROBE); }
            else
            { _manager = new KeyencePrbManager(cnt, Paths.TOOLS_PROBE); }

            Repeats = new List<PrbRepeat>();
            for (int i = 0; i < cnt; i++)
            {
                Repeats.Add(new PrbRepeat());
            }
            Load_Repeat();

            for (int i = 0; i < cnt; i++)
            {
                _manager.GetProbe(i).Open();
            }
        }

        public static void Save_Repeat()
        {
            string path = Paths.TOOLS_PROBERE;
            var json = new JsonFileSerializer<List<PrbRepeat>>();
            json.Save(path, Repeats);
        }

        public static void Load_Repeat()
        {
            string path = Paths.TOOLS_PROBERE;
            if (!File.Exists(path))
            {
                Save_Repeat();
                return;
            }

            var serializer = new JsonFileSerializer<List<PrbRepeat>>();
            var loaded = serializer.Load(path);
            Repeats.CopyFieldsAndPropertiesFrom(loaded); // 자동 복사
        }
    }
}

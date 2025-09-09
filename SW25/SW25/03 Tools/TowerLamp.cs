using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25
{
    public static class TowerLamp
    {
        public static List<TLamp> Lamps = new List<TLamp>();

        public static void Initialize()
        {
            foreach (EState state in Enum.GetValues(typeof(EState)))
            {
                Lamps.Add(new TLamp()); 
            }

            Load();
        }

        public static void Save()
        {
            var json = new JsonFileSerializer<List<TLamp>>();
            json.Save(Paths.TOOLS_TLAMP, Lamps);
        }

        public static void Load()
        {
            if (!File.Exists(Paths.TOOLS_TLAMP))
            {
                Save();
                return;
            }

            var serializer = new JsonFileSerializer<List<TLamp>>();
            var loaded = serializer.Load(Paths.TOOLS_TLAMP);
            if (loaded != null && loaded.Count > 0)
            {
                Lamps.CopyFromDeep(loaded);
            }
        }
    }
}

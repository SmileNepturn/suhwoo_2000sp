using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SW25.Files
{
    public class Master
    {
        public bool IsSplLoadContact = false;
        public bool IsVirtualGrinding = false;
        public double VirtualGrindingDepth = 0;

        public void Save()
        {
            string path = $"{Paths.CONFIG}master.json";
            var json = new JsonFileSerializer<Master>();
            json.Save(path, this);
        }

        public void Load()
        {
            string path = $"{Paths.CONFIG}master.json";
            var serializer = new JsonFileSerializer<Master>();
            var loaded = serializer.Load(path);
            this.CopyFieldsAndPropertiesFrom(loaded); // 자동 복사
        }
    }
}

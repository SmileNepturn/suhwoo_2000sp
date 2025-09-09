using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SwUtil.Files;

namespace SW25.Files
{
    public class Table
    {
        public string Name{ get; private set; }

        public double Thickness { get; set; }

        /// <summary>
        /// 테이블 그라인딩 파라메터 5스탭
        /// 0:에어컷  1~:드레싱 스탭
        /// </summary>
        public GrindParm[] GrdParm = new GrindParm[Globals.TGRINDING_PARA_COUNT];

        public Wheel Wheel = new Wheel();
        public double DrsThickness;
        public double DrsWidth;
        public double Startpos;
        public double Endpos;

        public DateTime DateLastDrs;
        public DateTime DateLastGrd;

        public Table()
        {
            for (int i = 0; i < Globals.TGRINDING_PARA_COUNT; i++)
            {
                GrdParm[i] = new GrindParm();
            }
        }

        public void Save()
        {
            var json = new JsonFileSerializer<Table>();
            json.Save(Paths.CONFIG_TABLE, this);
        }

        public void Load()
        {
            var serializer = new JsonFileSerializer<Table>();
            var loaded = serializer.Load(Paths.CONFIG_TABLE);
            this.CopyFieldsAndPropertiesFrom(loaded); // 자동 복사
        }
    }
}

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
        public double VirtualGrindingDepth = 70;

        /// <summary>
        /// 프로브 CSV저장시 좌측부터 1번 열로 저장 할지 판단
        /// 기본값은 우측부터 1번열로 저장 하는것
        /// 장비에서 스트립 바라보는 기준으로 측정순서는 우측 -> 좌측 으로 진행
        /// 파일에서 역순으로 저장하고 싶을때 사용
        /// </summary>
        public bool IsProbeCsvReverse = false;
        public double TsTblGap = 0.4;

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

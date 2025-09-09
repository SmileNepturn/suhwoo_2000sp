using SwUtil;
using SwUtil.Files;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SwTools.IO
{
    public class IoSetting
    {
        public int SwID;
        public int Addr;
        public int Bit;
        public string Label;
        public string Name;
        public string UiName;
        public string UiOnLabel;
        public string UiOffLabel;
        public string Group;
        public bool Reverse;
        public int Size;
    }

    public class AnSetting
    {
        public string Name;
        public int SwID;
        public int Addr;
        public int Size;
        public double OffDigital;
        public double OffAnalog;
        public double OnDigital;
        public double OnAnalog;
    }

    public class IoBase
    {
        protected string PATH;
        protected string PATH_ANALOG;
        protected Dictionary<int, IoSetting> _ioMap = new Dictionary<int, IoSetting>();
        public Dictionary<int, IoSetting> IoMap => _ioMap;
        protected string[] _group;

        protected List<IoSetting> _inList = new List<IoSetting>();
        public List<IoSetting> InList => _inList;

        protected List<IoSetting> _outList = new List<IoSetting>();
        public List<IoSetting> OutList => _outList;

        protected List<string> _aiList = new List<string>();
        public List<string> AiList => _aiList;
        protected Dictionary<int, AnSetting> _anMap = new Dictionary<int, AnSetting>();
        public Dictionary<int, AnSetting> AnMap => _anMap;

        public void SaveAnalog()
        {
            var json = new JsonFileSerializer<Dictionary<int, AnSetting>>();
            json.Save(PATH_ANALOG, _anMap);
        }

        public void LoadAnalog()
        {
            if (!File.Exists(PATH_ANALOG))
            {
                SaveAnalog();
                return;
            }

            var json = new JsonFileSerializer<Dictionary<int, AnSetting>>();
            var loaded = json.Load(PATH_ANALOG);
            if (loaded != null && loaded.Count > 0)
            {
                _anMap.CopyFromDeep(loaded);
            }
        }

        protected void _Load()
        {
            if (!File.Exists(PATH))
            {
                return;
            }

            using (StreamReader reader = new StreamReader(PATH))
            {
                string src = reader.ReadToEnd();
                string[] arrSrc = src.Replace("\r", "").Split("\n".ToCharArray());

                foreach (string val in arrSrc)
                {
                    string[] arrVal = val.ToString().Split(',');

                    if (string.IsNullOrWhiteSpace(arrVal[0]))
                        continue;

                    if (arrVal[0].Contains("#"))
                    {
                        // 주석은 스킵
                        continue;
                    }
                    else if (arrVal[0].Contains("Group"))
                    {
                        // 그룹 종류 획득
                        if (arrVal.Length < 2)
                        {
                            _group = new string[1];
                            _group[0] = "All";
                        }
                        else
                        {
                            // 그룹 배열 초기화
                            _group = new string[arrVal.Length - 1];
                            for (int index = 0; index < _group.Length; index++)
                            {
                                _group[index] = arrVal[index + 1].Trim();
                            }
                        }
                    }
                    else
                    {
                        if (arrVal.Length >= 9)
                        {
                            var setting = new IoSetting
                            {
                                SwID = SwMath.ToInt(arrVal[1]),
                                Label = arrVal[3].Trim(),
                                Name = arrVal[4].Trim(),
                                UiName = arrVal[5].Trim(),
                                UiOnLabel = arrVal[6].Trim(),
                                UiOffLabel = arrVal[7].Trim(),
                                Group = arrVal[8].Trim(),
                                Size = SwMath.ToInt(arrVal[9]),
                            };

                            string[] addrs = arrVal[2].Split('.');
                            if (addrs.Length == 2 &&
                                int.TryParse(addrs[0], out int addr) &&
                                int.TryParse(addrs[1], out int bit))
                            {
                                setting.Addr = addr;
                                setting.Bit = bit;
                            }
                            else
                            {
                                int.TryParse(addrs[0], out setting.Addr);
                                setting.Bit = 0;
                            }

                            // 리스트에 저장
                            if (setting.Label.Contains("AI") && setting.SwID > 0)
                            {
                                _aiList.Add(setting.Name);
                                _anMap[setting.SwID] = new AnSetting
                                {
                                    SwID = setting.SwID,
                                    Name = setting.Name,
                                    Size = setting.Size,
                                    Addr = setting.Addr,
                                };
                            }
                            else
                            {
                                if (setting.Label.Contains("X"))
                                { _inList.Add(setting); }
                                else if (setting.Label.Contains("Y"))
                                { _outList.Add(setting); }

                                if (setting.SwID > 0)
                                {
                                    // 실제 쓰이는 IO는 별도로 저장
                                    _ioMap.Add(setting.SwID, setting);
                                }
                            }
                        }
                    }
                }
            }
        }
    }
}

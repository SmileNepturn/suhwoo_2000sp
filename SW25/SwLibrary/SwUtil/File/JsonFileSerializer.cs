using Newtonsoft.Json;
using System;

namespace SwUtil.Files
{
    public class JsonFileSerializer<T> : FileSerializable<T> where T : class, new()
    {
        public override void Save(string filePath, T data, bool isBackup = false)
        {
            try
            {
                // 기존 파일 백업
                if (isBackup && System.IO.File.Exists(filePath))
                {
                    var backupPath = filePath + ".bak";
                    System.IO.File.Copy(filePath, backupPath, overwrite: true);
                }

                // 직렬화 후 저장
                var json = JsonConvert.SerializeObject(data, Formatting.Indented);
                System.IO.File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Save Error] {ex.Message}");
            }
        }

        public override T Load(string filePath)
        {
            return LoadStatic(filePath);
        }

        public static T LoadStatic(string filePath)
        {
            try
            {
                // 파일 없음 -> 기본값 반환
                if (!System.IO.File.Exists(filePath)) return new T();

                var json = System.IO.File.ReadAllText(filePath);
                return JsonConvert.DeserializeObject<T>(json);//?? new T();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Static Load Error] {ex.Message}");
                return new T();
            }
        }
    }
}

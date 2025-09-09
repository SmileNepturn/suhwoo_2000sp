using System;
using System.IO;
using System.Xml.Serialization;

namespace SwUtil.Files
{
    public class XmlFileSerializer<T> : FileSerializable<T> where T : class, new()
    {
        public override void Save(string filePath, T data, bool isBackup = false)
        {
            try
            {
                if (isBackup && System.IO.File.Exists(filePath))
                    System.IO.File.Copy(filePath, filePath + ".bak", overwrite: true);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    var serializer = new XmlSerializer(typeof(T));
                    serializer.Serialize(stream, data);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[XML Save Error] {ex.Message}");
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
                if (!System.IO.File.Exists(filePath))
                    return new T();

                using (var stream = new FileStream(filePath, FileMode.Open))
                {
                    var serializer = new XmlSerializer(typeof(T));
                    return serializer.Deserialize(stream) as T ?? new T();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[XML Load Error] {ex.Message}");
                return new T();
            }
        }
    }
}

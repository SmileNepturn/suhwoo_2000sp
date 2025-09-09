using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace SwUtil
{
    public static class AesEncryption
    {
        // 키와 IV는 보통 256/128비트 (32/16바이트)
        private static readonly byte[] Key = Encoding.UTF8.GetBytes("SUHWOOTECHNOLYGYSTRIPGRINDERPROG"); // 32 bytes
        private static readonly byte[] IV = Encoding.UTF8.GetBytes("YGYOLONHCETOOWUS"); // 16 bytes

        /// <summary>
        /// 암호화
        /// </summary>
        /// <param name="plainText"></param>
        /// <returns></returns>
        public static string Encrypt(string plainText)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (var encryptor = aes.CreateEncryptor())
                using (var ms = new MemoryStream())
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                using (var writer = new StreamWriter(cs))
                {
                    writer.Write(plainText);

                    return Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        /// <summary>
        /// 복호화
        /// </summary>
        /// <param name="cipherData"></param>
        /// <returns></returns>
        public static string Decrypt(string cipherData)
        {
            using (var aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = IV;

                using (var decryptor = aes.CreateDecryptor())
                using (var ms = new MemoryStream(Convert.FromBase64String(cipherData)))
                using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                using (var reader = new StreamReader(cs))
                {
                    return reader.ReadToEnd();
                }
            }
        }
    }
}

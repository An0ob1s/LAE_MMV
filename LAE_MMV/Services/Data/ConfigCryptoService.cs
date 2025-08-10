using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace LAE_MMV.Services.Data
{
    public class ConfigCryptoService : IConfigCryptoService
    {
        private readonly byte[] _key;
        private readonly byte[] _iv;

        public ConfigCryptoService(string key, string iv)
        {
            _key = Encoding.UTF8.GetBytes(key.PadRight(32).Substring(0, 32));
            _iv = Encoding.UTF8.GetBytes(iv.PadRight(16).Substring(0, 16));
        }

        public string Encrypt(string plainText)
        {
            using (var aes = Aes.Create())
            using (var encryptor = aes.CreateEncryptor(_key, _iv))
            using (var ms = new MemoryStream())
            {
                using (var cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                using (var sw = new StreamWriter(cs))
                {
                    sw.Write(plainText);
                }
                return Convert.ToBase64String(ms.ToArray());
            }
        }

        public string Decrypt(string cipherText)
        {
            using (var aes = Aes.Create())
            using (var decryptor = aes.CreateDecryptor(_key, _iv))
            using (var ms = new MemoryStream(Convert.FromBase64String(cipherText)))
            using (var cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
            using (var sr = new StreamReader(cs))
            {
                return sr.ReadToEnd();
            }
        }
    }
}
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace WebUI
{
    public static class CryptoHelper
    {
        private static readonly string SecretSalt = "YourSuperSecretSalt"; // Store securely

        private static byte[] GetDailyKey()
        {
            // Combine date + salt to generate key
            string keyBase = $"{DateTime.UtcNow:yyyyMMdd}{SecretSalt}";
            using (SHA256 sha = SHA256.Create())
            {
                return sha.ComputeHash(Encoding.UTF8.GetBytes(keyBase));
            }
        }

        public static string Encrypt(string plainText)
        {
            byte[] key = GetDailyKey();
            using (Aes aes = Aes.Create())
            {
                aes.Key = key.Take(32).ToArray(); // AES-256
                aes.GenerateIV();
                using (var encryptor = aes.CreateEncryptor())
                {
                    byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
                    byte[] cipherBytes = encryptor.TransformFinalBlock(plainBytes, 0, plainBytes.Length);

                    // Combine IV + cipher text
                    byte[] combined = aes.IV.Concat(cipherBytes).ToArray();
                    return Convert.ToBase64String(combined);
                }
            }
        }

        public static string Decrypt(string cipherText)
        {
            byte[] key = GetDailyKey();
            byte[] combined = Convert.FromBase64String(cipherText);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key.Take(32).ToArray();
                byte[] iv = combined.Take(16).ToArray();
                byte[] cipherBytes = combined.Skip(16).ToArray();
                aes.IV = iv;

                using (var decryptor = aes.CreateDecryptor())
                {
                    byte[] plainBytes = decryptor.TransformFinalBlock(cipherBytes, 0, cipherBytes.Length);
                    return Encoding.UTF8.GetString(plainBytes);
                }
            }
        }
    }
}






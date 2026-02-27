using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLogic
{
    public class Encryption
    {
        private readonly static SymmetricAlgorithm encryptionAlgorithm = InitializeEncryptionAlgorithm();

        private static SymmetricAlgorithm InitializeEncryptionAlgorithm()
        {
            //SymmetricAlgorithm rijaendel = RijndaelManaged.Create();
            SymmetricAlgorithm rijaendel = Aes.Create();
            rijaendel.Key = new byte[] { 75, 215, 202, 93, 90, 160, 39, 154, 7, 202, 213, 154, 192, 163, 165, 211, 136, 113, 164, 146, 254, 151, 79, 131, 67, 31, 225, 171, 100, 78, 98, 177 };
            rijaendel.IV = new byte[] { 217, 11, 117, 222, 211, 221, 146, 97, 224, 112, 18, 200, 84, 200, 139, 204 };
            return rijaendel;
        }

        /// <summary>
        /// Encrypts the string and returns a base64 encoded encrypted string.
        /// </summary>
        /// <param name="clearText">The clear text.</param>
        /// <returns></returns>
        public static string EncryptString(string clearText)
        {
            byte[] clearTextBytes = Encoding.UTF8.GetBytes(clearText);
            byte[] encrypted = encryptionAlgorithm.CreateEncryptor().TransformFinalBlock(clearTextBytes, 0, clearTextBytes.Length);
            return Convert.ToBase64String(encrypted);
        }

        /// <summary>
        /// Decrypts the base64 encrypted string and returns the cleartext.
        /// </summary>
        /// <param name="encryptedEncodedText">The clear text.</param>
        /// <exception type="System.Security.Cryptography.CryptographicException">Thrown the string to be decrypted
        /// was encrypted using a different encryptor (for example, if we recompile and
        /// receive an old string).</exception>
        /// <returns></returns>
        public static string DecryptString(string encryptedEncodedText)
        {
            byte[] encryptedBytes = Convert.FromBase64String(encryptedEncodedText);
            byte[] decryptedBytes = encryptionAlgorithm.CreateDecryptor().TransformFinalBlock(encryptedBytes, 0, encryptedBytes.Length);
            return Encoding.UTF8.GetString(decryptedBytes);
        }
    }
}

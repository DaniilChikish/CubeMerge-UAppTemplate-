using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace UApp.Core.DataModels.Parsers
{
    public static class CryptographyParser
    {
        public static byte[] Encryption(string ishText, string pass,
            string sol = "doberman", string cryptographicAlgorithm = "SHA1",
            int passIter = 2, string initVec = "a8doSuDitOz1hZe#",
            int keySize = 256)
        {
            if (string.IsNullOrEmpty(ishText))
                return null;

            var initVecB = Encoding.ASCII.GetBytes(initVec);
            var solB = Encoding.ASCII.GetBytes(sol);
            var ishTextB = Encoding.UTF8.GetBytes(ishText);

            var derivPass = new PasswordDeriveBytes(pass, solB, cryptographicAlgorithm, passIter);
            var keyBytes = derivPass.GetBytes(keySize / 8);
            var symmK = new RijndaelManaged {Mode = CipherMode.CBC};

            byte[] cipherTextBytes = null;

            using (var encryptor = symmK.CreateEncryptor(keyBytes, initVecB))
            {
                using (var memStream = new MemoryStream())
                {
                    using (var cryptoStream = new CryptoStream(memStream, encryptor, CryptoStreamMode.Write))
                    {
                        cryptoStream.Write(ishTextB, 0, ishTextB.Length);
                        cryptoStream.FlushFinalBlock();
                        cipherTextBytes = memStream.ToArray();
                        memStream.Close();
                        cryptoStream.Close();
                    }
                }
            }

            symmK.Clear();
            return cipherTextBytes;
        }

        public static string Decryption(byte[] cipherTextBytes, string pass,
            string sol = "doberman", string cryptographicAlgorithm = "SHA1",
            int passIter = 2, string initVec = "a8doSuDitOz1hZe#",
            int keySize = 256)
        {
            if (cipherTextBytes == null)
            {
                return string.Empty;
            }

            var initVecB = Encoding.ASCII.GetBytes(initVec);
            var solB = Encoding.ASCII.GetBytes(sol);

            var derivPass = new PasswordDeriveBytes(pass, solB, cryptographicAlgorithm, passIter);
            var keyBytes = derivPass.GetBytes(keySize / 8);

            var symmK = new RijndaelManaged();
            symmK.Mode = CipherMode.CBC;

            var plainTextBytes = new byte[cipherTextBytes.Length];
            var byteCount = 0;

            using (var decryptor = symmK.CreateDecryptor(keyBytes, initVecB))
            {
                using (var mSt = new MemoryStream(cipherTextBytes))
                {
                    using (var cryptoStream = new CryptoStream(mSt, decryptor, CryptoStreamMode.Read))
                    {
                        byteCount = cryptoStream.Read(plainTextBytes, 0, plainTextBytes.Length);
                        mSt.Close();
                        cryptoStream.Close();
                    }
                }
            }

            symmK.Clear();
            return Encoding.UTF8.GetString(plainTextBytes, 0, byteCount);
        }
    }
}
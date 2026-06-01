using System.Security.Cryptography;

namespace DESImplementation
{
    public class DESService
    {
        public static byte[] GenerateKey()
        {
            byte[] key = new byte[8];
            RandomNumberGenerator.Fill(key);
            return key;
        }

        public static byte[] Encrypt(byte[] data, byte[] key)
        {
            using DES des = DES.Create();

            des.Key = key;
            des.Mode = CipherMode.ECB;
            des.Padding = PaddingMode.PKCS7;

            using var encryptor = des.CreateEncryptor();

            return encryptor.TransformFinalBlock(data, 0, data.Length);
        }

        public static byte[] Decrypt(byte[] data, byte[] key)
        {
            using DES des = DES.Create();

            des.Key = key;
            des.Mode = CipherMode.ECB;
            des.Padding = PaddingMode.PKCS7;

            using var decryptor = des.CreateDecryptor();

            return decryptor.TransformFinalBlock(data, 0, data.Length);
        }
    }
}
using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace WordKlon.Services
{
    public static class CryptoService
    {
        private const string MagicV2 = "[CRYPTED2]";
        private const string MagicV1 = "[CRYPTED]"; // eski sürümle kaydedilmiş dosyalar için
        private const int SaltSize = 16;
        private const int IvSize = 16;
        private const int Iterations = 100_000;

        public static bool IsEncrypted(string text) =>
            text.StartsWith(MagicV2, StringComparison.Ordinal) ||
            text.StartsWith(MagicV1, StringComparison.Ordinal);

        // AES-256 ile kilitler. Her kayıtta rastgele salt ve IV kullanılır,
        // anahtar PBKDF2 ile parolandan türetilir.
        public static string Encrypt(string plainText, string password)
        {
            if (string.IsNullOrEmpty(password)) return plainText;

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] iv = RandomNumberGenerator.GetBytes(IvSize);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);
            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);

            using Aes aes = Aes.Create();
            aes.Key = key;
            aes.IV = iv;
            byte[] cipher = aes.EncryptCbc(plainBytes, iv);

            byte[] all = new byte[SaltSize + IvSize + cipher.Length];
            Buffer.BlockCopy(salt, 0, all, 0, SaltSize);
            Buffer.BlockCopy(iv, 0, all, SaltSize, IvSize);
            Buffer.BlockCopy(cipher, 0, all, SaltSize + IvSize, cipher.Length);
            return MagicV2 + Convert.ToBase64String(all);
        }

        // Şifreli dosyayı çözer
        public static string Decrypt(string cipherText, string password)
        {
            if (!IsEncrypted(cipherText)) return cipherText;

            try
            {
                if (cipherText.StartsWith(MagicV2, StringComparison.Ordinal))
                {
                    byte[] all = Convert.FromBase64String(cipherText.Substring(MagicV2.Length));
                    byte[] salt = all[..SaltSize];
                    byte[] iv = all[SaltSize..(SaltSize + IvSize)];
                    byte[] cipher = all[(SaltSize + IvSize)..];
                    byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, HashAlgorithmName.SHA256, 32);

                    using Aes aes = Aes.Create();
                    aes.Key = key;
                    return Encoding.UTF8.GetString(aes.DecryptCbc(cipher, iv));
                }
                else
                {
                    // Eski biçim (v1): SHA256(parola) anahtar, IV anahtardan türetilmiş
                    byte[] cipher = Convert.FromBase64String(cipherText.Substring(MagicV1.Length));
                    byte[] key = SHA256.HashData(Encoding.UTF8.GetBytes(password));
                    byte[] iv = key[..16];

                    using Aes aes = Aes.Create();
                    aes.Key = key;
                    return Encoding.UTF8.GetString(aes.DecryptCbc(cipher, iv));
                }
            }
            catch
            {
                throw new CryptographicException("Şifre yanlış, belge çözülemedi!");
            }
        }
    }
}

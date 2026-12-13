using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;

namespace WordKlon.Services
{
    public static class CryptoService
    {
        // Dosyaları AES-256 ile kilitler
        public static string Encrypt(string plainText, string password)
        {
            if (string.IsNullOrEmpty(password)) return plainText;

            byte[] plainBytes = Encoding.UTF8.GetBytes(plainText);
            byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
            
            // Güvenlik için şifreyi hashliyoruz (SHA256)
            byte[] key = SHA256.Create().ComputeHash(passwordBytes);
            byte[] iv = new byte[16];
            Array.Copy(key, iv, 16); // Basitlik adına IV'yi key'den türettik

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;
                using (MemoryStream ms = new MemoryStream())
                {
                    using (CryptoStream cs = new CryptoStream(ms, aes.CreateEncryptor(), CryptoStreamMode.Write))
                    {
                        cs.Write(plainBytes, 0, plainBytes.Length);
                        cs.FlushFinalBlock();
                    }
                    // Başına dosyanın şifreli olduğunu anlamamız için bir mühür koyuyoruz: [CRYPTED]
                    return "[CRYPTED]" + Convert.ToBase64String(ms.ToArray());
                }
            }
        }

        // Şifreli dosyayı çözer
        public static string Decrypt(string cipherText, string password)
        {
            if (!cipherText.StartsWith("[CRYPTED]")) return cipherText;
            
            try
            {
                string actualCipher = cipherText.Substring("[CRYPTED]".Length);
                byte[] cipherBytes = Convert.FromBase64String(actualCipher);
                byte[] passwordBytes = Encoding.UTF8.GetBytes(password);
                
                byte[] key = SHA256.Create().ComputeHash(passwordBytes);
                byte[] iv = new byte[16];
                Array.Copy(key, iv, 16);

                using (Aes aes = Aes.Create())
                {
                    aes.Key = key;
                    aes.IV = iv;
                    using (MemoryStream ms = new MemoryStream())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, aes.CreateDecryptor(), CryptoStreamMode.Write))
                        {
                            cs.Write(cipherBytes, 0, cipherBytes.Length);
                            cs.FlushFinalBlock();
                        }
                        return Encoding.UTF8.GetString(ms.ToArray());
                    }
                }
            }
            catch
            {
                throw new CryptographicException("Kanka şifre yanlış, belge çözülemedi!");
            }
        }
    }
}
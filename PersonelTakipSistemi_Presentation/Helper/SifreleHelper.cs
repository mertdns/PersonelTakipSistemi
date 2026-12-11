using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace PersonelTakipSistemi_Business.Helper
{
    public static class SifreleHelper
    {
        // şifre oluştur
        public static string Sha256Hashle(string duzMetin)
        {
            if (string.IsNullOrWhiteSpace(duzMetin))
                return string.Empty;

            using (SHA256 sha256 = SHA256.Create())
            {
                // Metni byte dizisine çevir
                byte[] bytes = Encoding.UTF8.GetBytes(duzMetin);

                // Hash işlemini uygula
                byte[] hashBytes = sha256.ComputeHash(bytes);

                // Byte dizisini okunabilir hexadecimal (onaltılık) metne dönüştür
                StringBuilder builder = new StringBuilder();
                for (int i = 0; i < hashBytes.Length; i++)
                {
                    builder.Append(hashBytes[i].ToString("x2"));
                }

                return builder.ToString();
            }
        }

        // şifre doğrula
        public static bool Dogrula(string girilenDuzMetin, string veritabanindakiHash)
        {
            if (string.IsNullOrWhiteSpace(girilenDuzMetin) || string.IsNullOrWhiteSpace(veritabanindakiHash))
                return false;

            string girilenMetninHashi = Sha256Hashle(girilenDuzMetin);

            // Büyük/küçük harf duyarsız olarak karşılaştır
            return string.Equals(girilenMetninHashi, veritabanindakiHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}

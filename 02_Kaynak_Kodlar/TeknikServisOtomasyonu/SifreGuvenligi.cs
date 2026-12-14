using System;
using System.Security.Cryptography;

namespace TeknikServisOtomasyonu
{
    internal static class SifreGuvenligi
    {
        public const int Iterasyon = 600000;
        public static byte[] SaltOlustur() => RandomNumberGenerator.GetBytes(32);
        public static byte[] HashOlustur(string sifre, byte[] salt, int iterasyon = Iterasyon)
            => Rfc2898DeriveBytes.Pbkdf2(sifre, salt, iterasyon, HashAlgorithmName.SHA256, 32);
        public static bool Dogrula(string sifre, byte[] salt, byte[] hash, int iterasyon)
            => CryptographicOperations.FixedTimeEquals(HashOlustur(sifre, salt, iterasyon), hash);
    }
}

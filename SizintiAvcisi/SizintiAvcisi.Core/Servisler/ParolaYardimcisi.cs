using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace SizintiAvcisi.Core.Servisler
{
    public static class ParolaYardimcisi
    {
        public static string TuzUret()
        {
            byte[] tuz = RandomNumberGenerator.GetBytes(16);
            return Convert.ToBase64String(tuz);
        }

        public static string Ozetle(string parola, string tuz)
        {
            byte[] ozet = Rfc2898DeriveBytes.Pbkdf2(
                parola, Convert.FromBase64String(tuz),
                100000, HashAlgorithmName.SHA256, 32);
            return Convert.ToBase64String(ozet);
        }

        public static bool Dogrula(string parola, string tuz, string ozet)
        {
            return Ozetle(parola, tuz) == ozet;
        }
    }
}

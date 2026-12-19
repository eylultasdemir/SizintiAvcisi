using SizintiAvcisi.Core.Servisler;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace SizintiAvcisi.Core.Kullanicilar
{
    [JsonDerivedType(typeof(Yonetici), "yonetici")]
    [JsonDerivedType(typeof(Gelistirici), "gelistirici")]
    public abstract class Kullanici
    {
        public string KullaniciAdi { get; }
        public string ParolaOzeti { get; }
        public string Tuz { get; }

        public abstract string Rol { get; }
        public virtual bool KullaniciYonetebilirMi => false;

        protected Kullanici(string kullaniciAdi, string parolaOzeti, string tuz)
        {
            KullaniciAdi = kullaniciAdi;
            ParolaOzeti = parolaOzeti;
            Tuz = tuz;
        }

        public bool ParolaDogruMu(string parola)
        {
            return ParolaYardimcisi.Dogrula(parola, Tuz, ParolaOzeti);
        }
    }
}
using SizintiAvcisi.Core.Servisler;
using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Kullanicilar
{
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

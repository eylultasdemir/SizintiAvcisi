using SizintiAvcisi.Core.Kullanicilar;
using SizintiAvcisi.Core.Veri;

namespace SizintiAvcisi.Core.Servisler
{
    public class KullaniciServisi
    {
        private readonly IVeriDeposu depo;

        public KullaniciServisi(IVeriDeposu depo)
        {
            this.depo = depo;
        }

        public bool KullaniciVarMi()
        {
            return depo.KullanicilariOku().Count > 0;
        }

        public Kullanici? GirisYap(string kullaniciAdi, string parola)
        {
            foreach (Kullanici k in depo.KullanicilariOku())
            {
                if (k.KullaniciAdi == kullaniciAdi && k.ParolaDogruMu(parola))
                    return k;
            }
            return null;
        }

        public bool KullaniciEkle(string kullaniciAdi, string parola, bool yoneticiMi)
        {
            if (kullaniciAdi == "" || parola == "")
                return false;

            List<Kullanici> liste = depo.KullanicilariOku();
            foreach (Kullanici k in liste)
            {
                if (k.KullaniciAdi == kullaniciAdi)
                    return false;
            }

            string tuz = ParolaYardimcisi.TuzUret();
            string ozet = ParolaYardimcisi.Ozetle(parola, tuz);

            if (yoneticiMi)
                liste.Add(new Yonetici(kullaniciAdi, ozet, tuz));
            else
                liste.Add(new Gelistirici(kullaniciAdi, ozet, tuz));

            depo.KullanicilariKaydet(liste);
            return true;
        }

        public bool KullaniciSil(string kullaniciAdi)
        {
            List<Kullanici> liste = depo.KullanicilariOku();

            int yoneticiSayisi = 0;
            foreach (Kullanici k in liste)
            {
                if (k.KullaniciYonetebilirMi)
                    yoneticiSayisi++;
            }

            foreach (Kullanici k in liste)
            {
                if (k.KullaniciAdi == kullaniciAdi)
                {
                    if (k.KullaniciYonetebilirMi && yoneticiSayisi == 1)
                        return false;

                    liste.Remove(k);
                    depo.KullanicilariKaydet(liste);
                    return true;
                }
            }
            return false;
        }
    }
}
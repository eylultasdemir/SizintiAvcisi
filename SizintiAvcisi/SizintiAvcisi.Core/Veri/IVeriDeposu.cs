using SizintiAvcisi.Core.Kullanicilar;
using SizintiAvcisi.Core.Modeller;
using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Veri
{
    public interface IVeriDeposu
    {
        List<Kullanici> KullanicilariOku();
        void KullanicilariKaydet(List<Kullanici> kullanicilar);
        List<TaramaKaydi> KayitlariOku();
        void KayitEkle(TaramaKaydi kayit);
    }
}

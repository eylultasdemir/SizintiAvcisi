using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Modeller
{
    public class TaramaKaydi
    {
        public string KullaniciAdi { get; }
        public DateTime Tarih{ get; }   
        public string KlasorAdi { get; }
        public int BulguSayisi { get; }
        public TaramaKaydi(string kullaniciAdi, DateTime tarih, string klasorAdi, int bulguSayisi)
        {
            KullaniciAdi = kullaniciAdi;
            Tarih = tarih;
            KlasorAdi = klasorAdi;
            BulguSayisi = bulguSayisi;
        }
    }
}

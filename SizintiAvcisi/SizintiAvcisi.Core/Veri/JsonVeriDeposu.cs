using System.Text.Json;
using SizintiAvcisi.Core.Kullanicilar;
using SizintiAvcisi.Core.Modeller;

namespace SizintiAvcisi.Core.Veri
{
    public class JsonVeriDeposu : IVeriDeposu
    {
        private readonly string kullaniciDosyasi;
        private readonly string kayitDosyasi;
        private readonly JsonSerializerOptions secenekler =
            new JsonSerializerOptions { WriteIndented = true };

        public JsonVeriDeposu(string klasor)
        {
            Directory.CreateDirectory(klasor);
            kullaniciDosyasi = Path.Combine(klasor, "kullanicilar.json");
            kayitDosyasi = Path.Combine(klasor, "kayitlar.json");
        }

        public List<Kullanici> KullanicilariOku()
        {
            if (!File.Exists(kullaniciDosyasi))
                return new List<Kullanici>();

            string json = File.ReadAllText(kullaniciDosyasi);
            return JsonSerializer.Deserialize<List<Kullanici>>(json) ?? new List<Kullanici>();
        }

        public void KullanicilariKaydet(List<Kullanici> kullanicilar)
        {
            string json = JsonSerializer.Serialize(kullanicilar, secenekler);
            File.WriteAllText(kullaniciDosyasi, json);
        }

        public List<TaramaKaydi> KayitlariOku()
        {
            if (!File.Exists(kayitDosyasi))
                return new List<TaramaKaydi>();

            string json = File.ReadAllText(kayitDosyasi);
            return JsonSerializer.Deserialize<List<TaramaKaydi>>(json) ?? new List<TaramaKaydi>();
        }

        public void KayitEkle(TaramaKaydi kayit)
        {
            List<TaramaKaydi> liste = KayitlariOku();
            liste.Add(kayit);
            string json = JsonSerializer.Serialize(liste, secenekler);
            File.WriteAllText(kayitDosyasi, json);
        }
    }
}
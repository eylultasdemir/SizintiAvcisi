using SizintiAvcisi.Core.Modeller;
using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Raporlama
{
    public class TxtRaporlayici : IRaporlayici
    {
        public string Uzanti => ".txt";

        public void Yaz(List<Bulgu> bulgular, string yol)
        {
            List<string> satirlar = new List<string>();
            satirlar.Add("Sizinti Avcisi Raporu - " + DateTime.Now);
            satirlar.Add("Toplam bulgu: " + bulgular.Count);
            satirlar.Add("");

            foreach (Bulgu b in bulgular)
            {
                satirlar.Add(b.DosyaYolu + " | satir " + b.SatirNo + " | " +
                             b.Tur + " | " + b.Risk + " | " + b.MaskeliDeger);
            }

            File.WriteAllLines(yol, satirlar);
        }
    }
}

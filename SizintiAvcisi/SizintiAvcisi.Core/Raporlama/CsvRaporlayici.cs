using SizintiAvcisi.Core.Modeller;
using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Raporlama
{
    public class CsvRaporlayici : IRaporlayici
    {
        public string Uzanti => ".csv";

        public void Yaz(List<Bulgu> bulgular, string yol)
        {
            List<string> satirlar = new List<string>();
            satirlar.Add("Dosya;Satir;Tur;Risk;Deger");

            foreach (Bulgu b in bulgular)
            {
                satirlar.Add(b.DosyaYolu + ";" + b.SatirNo + ";" +
                             b.Tur + ";" + b.Risk + ";" + b.MaskeliDeger);
            }

            File.WriteAllLines(yol, satirlar, Encoding.UTF8);
        }

    }
}

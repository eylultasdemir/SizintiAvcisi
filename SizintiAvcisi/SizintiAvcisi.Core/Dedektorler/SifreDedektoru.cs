using SizintiAvcisi.Core.Modeller;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SizintiAvcisi.Core.Dedektorler
{
    public  class SifreDedektoru : Dedektor
    {
        public override string Ad => "Sifre";
        public override RiskSeviyesi Risk => RiskSeviyesi.Orta;

        protected override string? Bul(string satir)
        {
            Match eslesme = Regex.Match(satir,
                "(sifre|parola|password|pwd)\\s*[=:]\\s*\"([^\"]+)\"",
                RegexOptions.IgnoreCase);
            if (eslesme.Success)
                return eslesme.Groups[2].Value;
            return null;
        }

        public override string Maskele(string deger)
        {
            return "********";
        }
    }
}

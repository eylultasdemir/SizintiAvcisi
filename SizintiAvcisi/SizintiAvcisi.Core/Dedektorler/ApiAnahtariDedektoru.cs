using SizintiAvcisi.Core.Modeller;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace SizintiAvcisi.Core.Dedektorler
{
    public class ApiAnahtariDedektoru : Dedektor
    {
        public override string Ad => "API Anahtari";
        public override RiskSeviyesi Risk => RiskSeviyesi.Yuksek;

        protected override string? Bul(string satir)
        {
            Match eslesme = Regex.Match(satir, "(sk-|ghp_|AKIA)[A-Za-z0-9_-]{10,}");
            if (eslesme.Success)
                return eslesme.Value;
            return null;
        }
    }
}

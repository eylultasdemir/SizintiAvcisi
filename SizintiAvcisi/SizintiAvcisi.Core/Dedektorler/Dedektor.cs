using SizintiAvcisi.Core.Modeller;
using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Dedektorler
{
    public abstract class Dedektor
    {
        public abstract string Ad { get; }
        public abstract RiskSeviyesi Risk { get; }

        protected abstract string? Bul(string satir);

        public virtual string Maskele(string deger)
        {
            if (deger.Length <= 4)
                return "****";
            return deger.Substring(0, 4) + "****";
        }

        public Bulgu? Incele(string dosyaYolu, int satirNo, string satir)
        {
            string? bulunan = Bul(satir);
            if (bulunan == null)
                return null;
            return new Bulgu(dosyaYolu, satirNo, Ad, Risk, Maskele(bulunan));
        }

    }
}

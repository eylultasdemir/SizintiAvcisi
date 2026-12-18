using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Modeller
{
    public class Bulgu
    {
        private int _satirNo;
        public string DosyaYolu { get; }
        public int SatirNo
        {
            get => _satirNo;
            private set
            {
                if (value < 1)
                    throw new ArgumentOutOfRangeException("Satır numarası 1'den küçük olamaz.");
                _satirNo = value;
            }
        }
        public string Tur { get; }
        public RiskSeviyesi Risk { get; }
        public string MaskeliDeger { get; }
        public Bulgu(string dosyaYolu, int satirNo, string tur,
                     RiskSeviyesi risk, string maskeliDeger)
        {
            DosyaYolu = dosyaYolu;
            SatirNo = satirNo;
            Tur = tur;
            Risk = risk;
            MaskeliDeger = maskeliDeger;
        }

    }
}

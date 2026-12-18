using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Kullanicilar
{
    public class Yonetici : Kullanici
    {
        public Yonetici(string kullaniciAdi, string parolaOzeti, string tuz)
            : base(kullaniciAdi, parolaOzeti, tuz)
        {
        }

        public override string Rol => "Yonetici";
        public override bool KullaniciYonetebilirMi => true;
    }
}

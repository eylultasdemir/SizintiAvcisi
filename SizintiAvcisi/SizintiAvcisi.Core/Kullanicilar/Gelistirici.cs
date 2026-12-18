using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Kullanicilar
{
    public class Gelistirici : Kullanici
    {
        public Gelistirici(string kullaniciAdi, string parolaOzeti, string tuz)
            : base(kullaniciAdi, parolaOzeti, tuz)
        {
        }

        public override string Rol => "Gelistirici";
    }
}

using SizintiAvcisi.Core.Modeller;
using System;
using System.Collections.Generic;
using System.Text;

namespace SizintiAvcisi.Core.Raporlama
{
    public interface IRaporlayici
    {
        string Uzanti { get; }
        void Yaz(List<Bulgu> bulgular, string yol);
    }
}

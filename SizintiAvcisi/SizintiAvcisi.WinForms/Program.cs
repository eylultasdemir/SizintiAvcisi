using SizintiAvcisi.Core.Servisler;
using SizintiAvcisi.Core.Veri;

namespace SizintiAvcisi.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            string klasor = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SizintiAvcisi");

            IVeriDeposu depo = new JsonVeriDeposu(klasor);
            KullaniciServisi servis = new KullaniciServisi(depo);

            GirisForm giris = new GirisForm(servis);
            if (giris.ShowDialog() == DialogResult.OK)
            {
                MessageBox.Show("Hos geldin " + giris.GirisYapan!.KullaniciAdi +
                                " (" + giris.GirisYapan.Rol + ")");
            }
        }
    }
}
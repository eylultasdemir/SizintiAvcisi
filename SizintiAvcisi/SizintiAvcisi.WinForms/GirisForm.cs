using SizintiAvcisi.Core.Kullanicilar;
using SizintiAvcisi.Core.Servisler;

namespace SizintiAvcisi.WinForms
{
    public partial class GirisForm : Form
    {
        private readonly KullaniciServisi servis;

        public Kullanici? GirisYapan { get; private set; }

        public GirisForm(KullaniciServisi servis)
        {
            InitializeComponent();
            this.servis = servis;

            if (!servis.KullaniciVarMi())
            {
                lblBilgi.Text = "Ilk kurulum: yonetici hesabini olusturun.";
                btnGiris.Text = "Yonetici Olustur";
            }
        }

        private void btnGiris_Click(object sender, EventArgs e)
        {
            string ad = txtKullaniciAdi.Text.Trim();
            string parola = txtParola.Text;

            if (!servis.KullaniciVarMi())
            {
                if (!servis.KullaniciEkle(ad, parola, true))
                {
                    lblBilgi.Text = "Ad ve parola bos olamaz.";
                    return;
                }
            }

            Kullanici? k = servis.GirisYap(ad, parola);
            if (k == null)
            {
                lblBilgi.Text = "Kullanici adi veya parola hatali.";
                return;
            }

            GirisYapan = k;
            DialogResult = DialogResult.OK;
        }
    }
}
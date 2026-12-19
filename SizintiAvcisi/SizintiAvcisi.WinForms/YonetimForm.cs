using SizintiAvcisi.Core.Kullanicilar;
using SizintiAvcisi.Core.Modeller;
using SizintiAvcisi.Core.Servisler;
using SizintiAvcisi.Core.Veri;

namespace SizintiAvcisi.WinForms
{
    public partial class YonetimForm : Form
    {
        private readonly KullaniciServisi servis;
        private readonly IVeriDeposu depo;

        public YonetimForm(KullaniciServisi servis, IVeriDeposu depo)
        {
            InitializeComponent();
            this.servis = servis;
            this.depo = depo;

            btnEkle.Click += btnEkle_Click;
            btnSil.Click += btnSil_Click;

            ListeleriYenile();
        }

        private void ListeleriYenile()
        {
            lstKullanicilar.Items.Clear();
            foreach (Kullanici k in depo.KullanicilariOku())
            {
                ListViewItem satir = new ListViewItem(k.KullaniciAdi);
                satir.SubItems.Add(k.Rol);
                lstKullanicilar.Items.Add(satir);
            }

            lstKayitlar.Items.Clear();
            List<TaramaKaydi> kayitlar = depo.KayitlariOku();
            for (int i = kayitlar.Count - 1; i >= 0; i--)
            {
                TaramaKaydi kayit = kayitlar[i];
                ListViewItem satir = new ListViewItem(kayit.KullaniciAdi);
                satir.SubItems.Add(kayit.Tarih.ToString("dd.MM.yyyy HH:mm"));
                satir.SubItems.Add(kayit.KlasorAdi);
                satir.SubItems.Add(kayit.BulguSayisi.ToString());
                lstKayitlar.Items.Add(satir);
            }
        }

        private void btnEkle_Click(object? sender, EventArgs e)
        {
            string ad = txtYeniAd.Text.Trim();

            bool basarili = servis.KullaniciEkle(ad, txtYeniParola.Text, chkYonetici.Checked);
            if (!basarili)
            {
                lblDurum.Text = "Eklenemedi: alanlar dolu olmali, ad daha once alinmamis olmali.";
                return;
            }

            txtYeniAd.Clear();
            txtYeniParola.Clear();
            chkYonetici.Checked = false;
            lblDurum.Text = ad + " eklendi.";
            ListeleriYenile();
        }

        private void btnSil_Click(object? sender, EventArgs e)
        {
            if (lstKullanicilar.SelectedItems.Count == 0)
            {
                lblDurum.Text = "Once listeden bir kullanici secin.";
                return;
            }

            string ad = lstKullanicilar.SelectedItems[0].Text;

            if (servis.KullaniciSil(ad))
            {
                lblDurum.Text = ad + " silindi.";
                ListeleriYenile();
            }
            else
            {
                lblDurum.Text = "Silinemedi: son yonetici silinemez.";
            }
        }
    }
}
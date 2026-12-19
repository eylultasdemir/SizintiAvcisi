using SizintiAvcisi.Core.Dedektorler;
using SizintiAvcisi.Core.Kullanicilar;
using SizintiAvcisi.Core.Modeller;
using SizintiAvcisi.Core.Raporlama;
using SizintiAvcisi.Core.Servisler;
using SizintiAvcisi.Core.Tarama;
using SizintiAvcisi.Core.Veri;

namespace SizintiAvcisi.WinForms
{
    public partial class TaramaForm : Form
    {
        private readonly Kullanici kullanici;
        private readonly IVeriDeposu depo;
        private readonly KullaniciServisi servis;
        private readonly DosyaTarayici tarayici;
        private readonly List<IRaporlayici> raporlayicilar;
        private List<Bulgu> bulgular = new List<Bulgu>();

        public TaramaForm(Kullanici kullanici, IVeriDeposu depo, KullaniciServisi servis)
        {
            InitializeComponent();
            this.kullanici = kullanici;
            this.depo = depo;
            this.servis = servis;

            Text = "Sızıntı Avcısı - " + kullanici.KullaniciAdi + " (" + kullanici.Rol + ")";

            tarayici = new DosyaTarayici(new List<Dedektor>
            {
                new ApiAnahtariDedektoru(),
                new SifreDedektoru()
            });

            raporlayicilar = new List<IRaporlayici>
            {
                new TxtRaporlayici(),
                new CsvRaporlayici()
            };

            foreach (IRaporlayici r in raporlayicilar)
                cmbRapor.Items.Add(r.Uzanti);
            cmbRapor.SelectedIndex = 0;

            btnSec.Click += btnSec_Click;
            btnTara.Click += btnTara_Click;
            btnRaporKaydet.Click += btnRaporKaydet_Click;

            btnYonetim.Visible = kullanici.KullaniciYonetebilirMi;
            btnYonetim.Click += btnYonetim_Click;
        }

        private void btnSec_Click(object? sender, EventArgs e)
        {
            using (FolderBrowserDialog pencere = new FolderBrowserDialog())
            {
                if (pencere.ShowDialog() == DialogResult.OK)
                    txtKlasor.Text = pencere.SelectedPath;
            }
        }

        private void btnTara_Click(object? sender, EventArgs e)
        {
            if (txtKlasor.Text == "")
            {
                lblDurum.Text = "Once bir klasor secin.";
                return;
            }

            try
            {
                bulgular = tarayici.Tara(txtKlasor.Text);
            }
            catch (Exception hata)
            {
                lblDurum.Text = "Tarama hatasi: " + hata.Message;
                return;
            }

            lstBulgular.Items.Clear();
            foreach (Bulgu b in bulgular)
            {
                ListViewItem satir = new ListViewItem(b.DosyaYolu);
                satir.SubItems.Add(b.SatirNo.ToString());
                satir.SubItems.Add(b.Tur);
                satir.SubItems.Add(b.Risk.ToString());
                satir.SubItems.Add(b.MaskeliDeger);

                if (b.Risk == RiskSeviyesi.Yuksek)
                    satir.BackColor = Color.MistyRose;
                else if (b.Risk == RiskSeviyesi.Orta)
                    satir.BackColor = Color.LemonChiffon;

                lstBulgular.Items.Add(satir);
            }

            depo.KayitEkle(new TaramaKaydi(kullanici.KullaniciAdi, DateTime.Now,
                                           txtKlasor.Text, bulgular.Count));
            lblDurum.Text = bulgular.Count + " bulgu bulundu.";
        }

        private void btnRaporKaydet_Click(object? sender, EventArgs e)
        {
            if (bulgular.Count == 0)
            {
                lblDurum.Text = "Kaydedilecek bulgu yok.";
                return;
            }

            IRaporlayici raporlayici = raporlayicilar[cmbRapor.SelectedIndex];

            using (SaveFileDialog pencere = new SaveFileDialog())
            {
                pencere.Filter = "Rapor (*" + raporlayici.Uzanti + ")|*" + raporlayici.Uzanti;
                if (pencere.ShowDialog() == DialogResult.OK)
                {
                    raporlayici.Yaz(bulgular, pencere.FileName);
                    lblDurum.Text = "Rapor kaydedildi.";
                }
            }
        }

        private void btnYonetim_Click(object? sender, EventArgs e)
        {
            using (YonetimForm yonetim = new YonetimForm(servis, depo))
            {
                yonetim.ShowDialog();
            }
        }
    }
}
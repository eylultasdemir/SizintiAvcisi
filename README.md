# Sızıntı Avcısı

Koda gömülü şifre ve API anahtarlarını paylaşılmadan önce bulan bir C# Windows Forms uygulaması.

**Ders:** BSM2035 Nesne Yönelimli Programlama
**Hazırlayan:** Eylül Taşdemir
**Sürdürülebilir Kalkınma Amacı:** 9 - Sanayi, Yenilikçilik ve Altyapı (güvenli dijital altyapı)

## Problem

Geliştiriciler denerken API anahtarını ya da şifreyi koda yazıp unutuyor, kod GitHub'a yüklenince bu bilgiler herkese açık hâle geliyor. Git eski sürümleri sakladığı için sonradan silmek de yetmiyor. Sızıntı Avcısı, kodu paylaşmadan önce klasörü tarayıp bu satırları gösterir.

## Ne yapar?

1. Kullanıcı giriş yapar (ilk açılışta yönetici hesabı oluşturulur).
2. Bir proje klasörü seçip **Tara**'ya basar.
3. Bulgular dosya, satır, tür, risk ve **maskelenmiş** değerle listelenir. Riskli satırlar renklenir.
4. Bulgular TXT veya CSV rapor olarak kaydedilir.
5. Yönetici kullanıcı ekler, siler ve tarama geçmişini görür.

## Yetkiler

| Rol | Yapabildikleri |
|---|---|
| Yönetici | Tarama, rapor, kullanıcı ekleme/silme, tarama geçmişi |
| Geliştirici | Tarama ve rapor |

## Proje yapısı

İki proje var:

- **SizintiAvcisi.Core** (class library): tüm mantık burada, arayüzü bilmez.
- **SizintiAvcisi.WinForms**: giriş, tarama ve yönetim ekranları.

| Klasör | İçerik |
|---|---|
| Modeller | `Bulgu`, `TaramaKaydi`, `RiskSeviyesi` |
| Dedektorler | `Dedektor` (abstract), `ApiAnahtariDedektoru`, `SifreDedektoru` |
| Tarama | `DosyaTarayici` |
| Raporlama | `IRaporlayici`, `TxtRaporlayici`, `CsvRaporlayici` |
| Kullanicilar | `Kullanici` (abstract), `Yonetici`, `Gelistirici` |
| Servisler | `KullaniciServisi`, `ParolaYardimcisi` |
| Veri | `IVeriDeposu`, `JsonVeriDeposu` |

## Kullanılan OOP kavramları

- **Kapsülleme:** `Bulgu` değerleri yalnızca kurucuda verilir, satır numarası `private set` ile korunur.
- **Kurucu metot:** Modeller eksik bilgiyle oluşturulamaz.
- **Kalıtım:** `Dedektor` ve `Kullanici` aileleri.
- **Abstract sınıf ve virtual metot:** `Dedektor.Bul()` abstract, `Maskele()` virtual (`SifreDedektoru` ezer); `Kullanici.KullaniciYonetebilirMi` virtual (`Yonetici` ezer).
- **Interface:** `IRaporlayici`, `IVeriDeposu`.
- **Polimorfizm:** Tarayıcı dedektörlere, form raporlayıcılara ortak türleri üzerinden bakar.
- **Class library:** Mantık ayrı projede.

## Geliştirmeye açıklık

| İstek | Yapılacak |
|---|---|
| Yeni sızıntı türü | `Dedektor`'dan yeni bir sınıf yazıp listeye eklemek |
| Yeni rapor biçimi | `IRaporlayici` uygulayan sınıf yazmak |
| Veritabanı | `IVeriDeposu` uygulayan sınıf yazmak |
| Yeni rol | `Kullanici`'dan yeni bir sınıf türetmek |

## Güvenlik notları

- Parolalar düz saklanmaz; tuzlu PBKDF2 özeti tutulur.
- Raporlarda ve ekranda yalnızca maskelenmiş değerler görünür.
- Kullanıcı verisi `%LocalAppData%\SizintiAvcisi` altında durur, depoya girmez.
- Kodda gömülü varsayılan parola yoktur.

## Sınırlar

Dedektörler kalıplara bakar, bu yüzden bazı sızıntıları kaçırabilir veya yanlış alarm verebilir. Kullanıcı verisi şimdilik JSON dosyasında tutulur.

## Gelecek adımlar

Bağlantı dizesi dedektörü, Git'e commit öncesi otomatik bağlanma, yapay zekâ ile "gerçek anahtar mı, örnek mi" yorumu (anahtar modele maskelenerek gönderilir).

## Çalıştırma

Visual Studio ile `SizintiAvcisi.slnx` dosyasını açın, `SizintiAvcisi.WinForms` başlangıç projesi olarak seçili hâlde çalıştırın. .NET 10 gerekir.

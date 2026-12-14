
# İMT – Teknik Servis ve Cihaz Onarım Takip Sistemi

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET_10-512BD4?style=for-the-badge)
![SQL Server](https://img.shields.io/badge/SQL_Server-CC2927?style=for-the-badge)
![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D4?style=for-the-badge)

## Proje Hakkında

Bu proje, Marmara Üniversitesi Teknoloji Fakültesi Bilgisayar Mühendisliği Bölümü, BLM3001 Veritabanı Yönetim Sistemleri dersi kapsamında geliştirilmiştir.

Teknik servislerde müşteri kayıtlarının, elektronik cihazların, garanti bilgilerinin, onarım süreçlerinin, yedek parçaların ve ödeme işlemlerinin merkezi bir sistem üzerinden yönetilmesini amaçlamaktadır.

## Projenin Özellikleri

- Ana sayfa ve istatistik paneli
- Müşteri yönetimi
- Müşteri iletişim ve adres yönetimi
- Cihaz yönetimi
- Garanti sorgulama
- Servis kabul işlemleri
- Onarım süreçlerinin takibi
- Teknisyen yönetimi
- Yedek parça ve stok yönetimi
- Ödeme ve borç takibi
- Raporlama ve grafikler
- Yazdırılabilir servis fişleri
- Kullanıcı yönetimi
- Rol bazlı yetkilendirme
- Kullanıcı giriş geçmişi

## Kullanılan Teknolojiler

| Teknoloji | Kullanım Amacı |
|---|---|
| C# | Uygulama geliştirme |
| Windows Forms | Masaüstü kullanıcı arayüzü |
| .NET 10 | Uygulama altyapısı |
| Microsoft SQL Server | İlişkisel veri tabanı |
| Microsoft.Data.SqlClient | Veri tabanı bağlantısı |
| Visual Studio | Geliştirme ortamı |
| SSMS | SQL sorguları ve veri tabanı yönetimi |
| Draw.io | ER diyagramı |
| GitHub | Kaynak kod yönetimi |

## Veri Tabanı Mimarisi

| Veri Tabanı Nesnesi | Sayı |
|---|---:|
| Tablo | 14 |
| View | 9 |
| Trigger | 7 |
| Sequence | 6 |
| Stored Procedure | 1 |
| Kullanıcı Rolü | 3 |

Veri bütünlüğünün sağlanması amacıyla Primary Key, Foreign Key, CHECK, UNIQUE, DEFAULT, Index ve Transaction yapıları kullanılmıştır.

Veri erişimi doğrudan parametreli SQL sorguları ile gerçekleştirilmiştir. Entity Framework kullanılmamıştır.

## ER Diyagramı

Veri tabanımızdaki 14 tabloyu, birincil ve yabancı anahtarları ve tablolar arasındaki ilişkileri gösteren ER diyagramı Draw.io kullanılarak hazırlanmıştır.

![ER Diyagramı](03_Dokumantasyon/VTYS_TeknikServis_Proje_ER_Diyagrami.drawio.png)

## Veri Tabanı Tabloları

- Musteriler
- Musteri_Iletisim
- Musteri_Adresleri
- Cihazlar
- Garantiler
- Teknisyenler
- Servis_Kayitlari
- Servis_Durum_Gecmisi
- Servis_Parcalari
- Yedek_Parcalar
- Odemeler
- Roller
- Kullanicilar
- Giris_Gecmisi

## Güvenlik

- PBKDF2-SHA256 parola özetleme algoritması
- Rastgele salt değerleri
- 600.000 iterasyon
- Uygulama seviyesinde rol bazlı yetkilendirme
- Parametreli SQL sorguları
- Başarılı ve başarısız girişlerin kaydedilmesi
- Yönetici, Personel ve Teknisyen rolleri

## Proje Klasör Yapısı

```text
IMT-Technical-Service-Management/
├── 01_SQL/
│   ├── TAM_KURULUM.sql
│   ├── DDL ve DML sorguları
│   ├── View ve Trigger kodları
│   ├── Stored Procedure
│   ├── Transaction örnekleri
│   └── Test ve raporlama sorguları
├── 02_Kaynak_Kodlar/
│   ├── TeknikServisOtomasyonu.slnx
│   └── TeknikServisOtomasyonu/
├── 03_Dokumantasyon/
│   ├── IMT_ER_Diyagrami.drawio
│   └── IMT_ER_Diyagrami.png
└── README.md
```

## Kurulum ve Çalıştırma

### 1. Gereksinimler

- Windows işletim sistemi
- .NET 10 SDK
- .NET 10 destekleyen Visual Studio
- .NET masaüstü geliştirme iş yükü
- Uyumlu Microsoft SQL Server kurulumu
- SQL Server Management Studio

Projenin veri tabanı kurulum testi SQL Server 2025 ortamında gerçekleştirilmiştir.

### 2. Veri Tabanının Kurulması

1. Projeyi bilgisayarınıza indirin.
2. SQL Server Management Studio uygulamasını açın.
3. SQL Server sunucunuza bağlanın.
4. `01_SQL/TAM_KURULUM.sql` dosyasını açın.
5. SQL dosyasının tamamını çalıştırın.

Kurulum sonucunda `TeknikServisDB_Revize1` isimli veri tabanı oluşturulacaktır.

Mevcut bir veri tabanı varsa kurulum betiği üzerine yazmaz.

### 3. Veri Tabanı Bağlantısı

`02_Kaynak_Kodlar/TeknikServisOtomasyonu/baglanti.txt` dosyasını açın.

SQL Server adresinizi aşağıdaki örneğe göre düzenleyin:

```text
Server=localhost;Database=TeknikServisDB_Revize1;Integrated Security=True;TrustServerCertificate=True;Encrypt=True;
```

SQL Server Express kullanılıyorsa sunucu adı kurulumunuza göre `localhost\SQLEXPRESS` olabilir.

Bağlantıda kullanılan Windows hesabının gerekli veri tabanı erişim izinlerine sahip olması gerekmektedir.

### 4. Uygulamanın Çalıştırılması

1. `TeknikServisOtomasyonu.slnx` dosyasını Visual Studio ile açın.
2. Gerekli NuGet paketlerinin yüklenmesini sağlayın.
3. Projeyi derleyin.
4. F5 tuşu ile uygulamayı başlatın.
5. İlk yönetici hesabını oluşturun.
6. Kullanıcı bilgilerinizle giriş yapın.

Güvenlik nedeniyle hazır kullanıcı hesapları teslim veri tabanına dahil edilmemiştir.

## Testler

- Sıfırdan veri tabanı kurulumu
- Müşteri ve cihaz kayıt işlemleri
- Garanti kontrolleri
- Stok ve parça kullanım işlemleri
- Ödeme ve borç kontrolleri
- Servis durum değişiklikleri
- Stored Procedure testi
- İleri seviye SQL sorguları
- Kullanıcı girişi ve yetkilendirme
- Temiz veri tabanı ile C# bağlantı testi

## Projenin Kapsamı

Uygulama eğitim amaçlı geliştirilmiş bir masaüstü otomasyon sistemidir. Parola sıfırlama ve çevrim içi müşteri portalı mevcut proje kapsamı dışındadır.

## Akademik Bilgiler

- Üniversite: Marmara Üniversitesi
- Fakülte: Teknoloji Fakültesi
- Bölüm: Bilgisayar Mühendisliği
- Ders: BLM3001 Veritabanı Yönetim Sistemleri
- Dönem: 2026-2027 Güz Dönemi

## Proje Ekibi

- İdil Şen
- Metehan Aydoğdu
- Tunahan Kavaklı

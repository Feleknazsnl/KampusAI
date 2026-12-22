# KampüsAI - Akıllı Öğrenci Yönetim Sistemi

Fırat Üniversitesi Yazılım Mühendisliği **YMH219 - Nesne Tabanlı Programlama** dönem projesidir. Öğrenci, ders ve not süreçlerini tek bir masaüstü panelinde yönetmek ve **AI Analiz** modülüyle akademik başarı/risk tahmini sunmak amacıyla **4 katmanlı mimari** kullanılarak geliştirilmiştir.

## Öne Çıkan Özellikler

- **Ana Sayfa / Dashboard:** Toplam öğrenci, toplam ders, genel not ortalaması ve başarı oranı (%60 ve üzeri) KPI kartları ile son not/ders kayıtlarının anlık özeti.
- **Öğrenci Yönetimi:** Öğrenci ekleme, düzenleme, silme (CRUD), canlı arama/filtreleme, **Excel (.xlsx)** ve **PDF** dışa aktarım.
- **Ders Yönetimi:** Ders kodu, ders adı, kredi ve öğretim görevlisi bilgileriyle tam CRUD işlemleri, canlı arama, **Excel** ve **PDF** dışa aktarım.
- **Not & Ders Atama:** Öğrenci-ders eşleştirme, vize/final not girişi, otomatik ortalama hesaplama, dinamik renkli **Geçti / Kaldı** durumu ve raporlama.
- **AI Analiz (Yapay Zeka Desteği):** Harici API anahtarı gerektirmeden çalışan, vize notuna göre dersi geçmek için gereken **minimum final notunu** ve **akademik risk seviyesini** hesaplayan karar destek modülü.

## AI Analiz Modülü Nasıl Çalışır?

Seçili öğrencinin vize notuna ($V$) göre, geçme barajı olan **60** ortalamasını sağlamak için gereken minimum final notu ($F_{\text{min}}$) şu formülle hesaplanır:

$$F_{\text{min}} = \frac{60 - (V \times 0.4)}{0.6}$$

Hesaplanan değere göre risk seviyesi belirlenir:
| Gereken Min. Final | Risk Seviyesi |
| :--- | :--- |
| 0 – 40 | Düşük Risk |
| 41 – 65 | Orta Risk |
| 66 – 100 | Yüksek Risk |
| 100+ | Kritik Risk |

## Kullanılan Teknolojiler

- **Dil & Platform:** C#, .NET 10.0, Windows Forms
- **Arayüz (UI):** DevExpress WinForms (v26.2)
- **Veritabanı & ORM:** SQLite (`akilli_ogrenci.db`), Entity Framework Core
- **Raporlama:** DevExpress Grid Export (Excel & PDF)
- **Mimari:** 4 Katmanlı Mimari (`Entities`, `DataAccess`, `Business`, `UI`)

## Proje Yapısı

```text
KampusAI/
├── AkilliOgrenciYonetimSistemi.Entities/     # Veritabanı varlık sınıfları (Ogrenci, Ders, OgrenciDers)
├── AkilliOgrenciYonetimSistemi.DataAccess/   # EF Core DbContext ve SQLite veri erişim katmanı
├── AkilliOgrenciYonetimSistemi.Business/     # İş kuralları, doğrulamalar ve Manager sınıfları
├── killiOgrenciYonetimSistemi.UI/            # DevExpress WinForms arayüz katmanı (Form1, UI)
├── akilli_ogrenci.db                         # Örnek veriler içeren yerel SQLite veritabanı
├── .gitignore                                # Derleme ve yayın çıktıları için yok sayma kuralları
└── README.md                                 # Proje dokümantasyonu
``` 
Gereksinimler
Projeyi kendi bilgisayarınızda çalıştırmak için aşağıdakilerin kurulu olması gerekir:
• Windows 10 / 11 (WinForms arayüzü için)
• .NET 10.0 SDK
• DevExpress WinForms paketleri / deneme veya tam lisans (NuGet / yerel feed üzerinden)
• Visual Studio 2022/2026 (isteğe bağlı, terminalden de çalıştırılabilir)
Kurulum ve Çalıştırma Adımları
Yöntem 1: Terminal (.NET CLI) ile Çalıştırma
1. Depoyu klonlayın:
git clone [https://github.com/Feleknazsnl/KampusAI.git](https://github.com/Feleknazsnl/KampusAI.git)

2. Proje dizinine girin:
cd KampusAI

3. Bağımlılıkları geri yükleyin:
dotnet restore

4. Uygulamayı derleyin ve başlatın:
dotnet run --project killiOgrenciYonetimSistemi.UI

Yöntem 2: Visual Studio ile Çalıştırma
1. AkilliOgrenciYonetimSistemi.slnx çözüm dosyasını Visual Studio ile açın.
2. Çözüm Gezgini'nde killiOgrenciYonetimSistemi.UI projesine sağ tıklayıp Başlangıç Projesi Olarak Ayarla seçeneğini işaretleyin.
3. F5 (veya üstteki yeşil Başlat butonu) ile uygulamayı çalıştırın.
Çalıştırılabilir .exe (Release / Publish) Çıktısı Alma
Uygulamayı kaynak koddan bağımsız olarak tek bir klasörde derlemek için:
dotnet publish killiOgrenciYonetimSistemi.UI -c Release -o ./Yayin

İşlem tamamlandığında Yayin/ klasörü içindeki AkilliOgrenciYonetimSistemi.UI.exe dosyası ile uygulama doğrudan çalıştırılabilir.

Geliştirici : Feleknaz Sanli

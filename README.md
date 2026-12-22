# KampüsAI - Akıllı Öğrenci Yönetim Sistemi

Fırat Üniversitesi Yazılım Mühendisliği **YMH219 - Nesne Tabanlı Programlama** dönem projesidir[span_2](start_span)[span_2](end_span). Öğrenci, ders ve not süreçlerini tek bir masaüstü panelinde yönetmek ve **AI Analiz** modülüyle akademik başarı/risk tahmini sunmak amacıyla geliştirilmiştir[span_3](start_span)[span_3](end_span).

## Özellikler

- **Ana Sayfa / Dashboard:** Toplam öğrenci, toplam ders, genel not ortalaması ve başarı oranı KPI kartları ile son not/ders kayıtları özeti.
- **Öğrenci Yönetimi:** Öğrenci ekleme, düzenleme, silme (CRUD), canlı arama, Excel ve PDF dışa aktarım.
- **Ders Yönetimi:** Ders ekleme, düzenleme, silme (CRUD), canlı arama, Excel ve PDF dışa aktarım.
- **Not & Ders Atama:** Vize/final girişi, otomatik ortalama hesaplama, renkli **Geçti / Kaldı** durumu ve Excel/PDF dışa aktarım.
- **AI Analiz (Yapay Zeka Desteği):** Seçili öğrencinin vize notuna göre dersi geçmek için alması gereken **minimum final notunu** ve **akademik risk seviyesini** (Düşük / Orta / Yüksek / Kritik Risk) hesaplar.

## Kullanılan Teknolojiler

- **Dil & Platform:** C#, .NET 10.0, Windows Forms
- **Arayüz (UI):** DevExpress WinForms
- **Veritabanı & ORM:** SQLite, Entity Framework Core
- **Mimari:** 4 Katmanlı Mimari (`Entities`, `DataAccess`, `Business`, `UI`)

## Proje Yapısı

```text
KampusAI/
├── AkilliOgrenciYonetimSistemi.Entities/     # Veritabanı varlık sınıfları
├── AkilliOgrenciYonetimSistemi.DataAccess/   # EF Core DbContext ve veritabanı işlemleri
├── AkilliOgrenciYonetimSistemi.Business/     # İş kuralları ve Manager sınıfları
└── killiOgrenciYonetimSistemi.UI/            # DevExpress WinForms arayüz katmanı

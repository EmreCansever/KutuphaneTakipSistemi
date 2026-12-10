# Kütüphane Takip Sistemi

Nesne Tabanlı Programlama (YMH 219) dersi **dönem projesi**: kitap, üye ve ödünç işlemlerini yöneten,
DevExpress arayüzlü, veritabanı destekli ve yapay zekâ (ML.NET) özellikli bir Windows Forms uygulaması.

> 🚧 Proje geliştirme aşamasındadır. Bu dosya geliştirme ilerledikçe güncellenecektir.

## Planlanan Teknolojiler

- Visual Studio 2026, C# / .NET 10 (Windows Forms)
- DevExpress WinForms bileşenleri (30 günlük deneme sürümü)
- SQLite + Entity Framework Core
- ML.NET (kitap önerisi ve gecikme riski tahmini)

## Planlanan Mimari (katmanlı yapı)

| Proje | Sorumluluk |
|---|---|
| `KutuphaneTakip.Entities` | Varlık (entity) sınıfları, enum'lar, arayüzler |
| `KutuphaneTakip.DataAccess` | EF Core `DbContext`, generic repository, örnek veri |
| `KutuphaneTakip.Business` | İş kuralları, doğrulama, ödünç politikaları, servisler |
| `KutuphaneTakip.AI` | ML.NET modelleri (öneri, gecikme riski) |
| `KutuphaneTakip.UI` | DevExpress arayüzü (WinForms) |

## Öğrenci

- **Ad Soyad:** Emre Cansever
- **Öğrenci No:** 250541060

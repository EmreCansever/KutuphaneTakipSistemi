# Kütüphane Takip Sistemi

Nesne Tabanlı Programlama (YMH 219) dersi **dönem projesi**. Bir kütüphanenin kitap, üye ve ödünç işlemlerini
yöneten; **DevExpress** arayüzlü, **SQLite + Entity Framework Core** veritabanlı ve **ML.NET** ile yapay zekâ
özellikleri (kişisel kitap önerisi, gecikme riski tahmini) sunan, katmanlı mimaride bir Windows Forms uygulaması.

![Gösterge paneli](docs/ekran-goruntuleri/02_gosterge_paneli.png)

## İçindekiler

- [Özellikler](#özellikler)
- [Kullanılan Teknolojiler](#kullanılan-teknolojiler)
- [Kurulum ve Çalıştırma](#kurulum-ve-çalıştırma)
- [Katmanlı Mimari](#katmanlı-mimari)
- [Veritabanı Tasarımı (ER Diyagramı)](#veritabanı-tasarımı-er-diyagramı)
- [Nesne Tabanlı Programlama Kavramları](#nesne-tabanlı-programlama-kavramları)
- [Yapay Zekâ Özellikleri (ML.NET)](#yapay-zekâ-özellikleri-mlnet)
- [Ekran Görüntüleri](#ekran-görüntüleri)
- [Güvenlik Notları](#güvenlik-notları)
- [Bilinen Sınırlamalar](#bilinen-sınırlamalar)

## Özellikler

| Modül | Yapılabilenler |
|---|---|
| **Giriş** | Personel girişi (PBKDF2 ile özetlenmiş parola), 5 hatalı denemede kilit, parola değiştirme |
| **Gösterge Paneli** | 7 özet kartı (kitap, kopya, ödünçte, gecikmiş, aktif üye, bu ay verilen, bu ay ceza) ve 4 grafik (DevExpress ChartControl) |
| **Kitaplar** | Listeleme, arama, gruplama, ekleme/düzenleme/silme; ISBN-10/13 kontrol hanesi doğrulama; rafta kalmayanlar renkli |
| **Üyeler** | Üye listesi + seçili üyenin ödünç geçmişi (ana/detay), üye ekleme/düzenleme, geçmişi olan üyeyi pasifleştirme |
| **Ödünç İşlemleri** | Kural kontrollü ödünç verme, cezalı iade, bir kez süre uzatma, aktif/gecikmiş/tümü filtresi, durum renklendirme |
| **Tanımlar** | Kategori, yazar, yayınevi CRUD (generic sekme ve form); kullanımdaki kayıt silinemez, tekrar eden ad engellenir |
| **Yapay Zekâ** | Üyeye kişisel kitap önerisi, aktif ödünçler için gecikme riski listesi, model başarı ölçütleri, yeniden eğitme |
| **Raporlama** | Her listeyi **Excel (.xlsx)** veya **PDF** (yatay sayfa, başlık, tarih, sayfa numarası) olarak dışa aktarma, yazdırma önizleme |
| **Görünüm** | DevExpress tema (skin) seçimi, yüksek DPI ekran desteği |

### Ödünç kuralları (üyelik türüne göre — çok biçimlilik)

| Üyelik | En fazla kitap | Ödünç süresi | Günlük ceza | Not |
|---|---|---|---|---|
| Öğrenci | 3 | 15 gün | 2 ₺ | |
| Akademisyen | 10 | 30 gün | 1 ₺ | İlk 3 gün gecikme cezasız (tolerans) |
| Standart | 2 | 14 gün | 3 ₺ | |

Ceza en fazla 150 ₺ ile sınırlıdır. Teslim tarihi geçmiş kitabı olan, sınırına ulaşmış, pasif olan veya kitabın
bir kopyası zaten elinde olan üyeye ödünç verilmez; form bu durumları seçim anında kırmızı yazıyla gösterir.

## Kullanılan Teknolojiler

| Teknoloji | Sürüm | Kullanım |
|---|---|---|
| Visual Studio 2026, C# | .NET 10 | Geliştirme ortamı ve dil |
| Windows Forms | `net10.0-windows` | Masaüstü arayüz |
| **DevExpress WinForms** (`DevExpress.Win.Design`, `DevExpress.Win.Charts`) | 26.1.7 (30 günlük deneme) | RibbonForm, GridControl, LayoutControl, SearchLookUpEdit, ChartControl, dışa aktarma |
| **SQLite** + **Entity Framework Core** (`Microsoft.EntityFrameworkCore.Sqlite`) | EF Core 10.0.0 | Veritabanı, Code First, Fluent API |
| `SQLitePCLRaw.bundle_e_sqlite3` | 2.1.12 | Güvenlik açığı giderilmiş SQLite sürümü |
| **ML.NET** (`Microsoft.ML`, `Microsoft.ML.FastTree`, `Microsoft.ML.Recommender`) | 4.0.0 / 0.22.0 | Öneri ve gecikme riski modelleri |
| Git + GitHub | | Sürüm kontrolü (adım adım commit geçmişi) |

## Kurulum ve Çalıştırma

### Kurulum dosyası ile (setup .exe)

`KutuphaneTakip_Kurulum_1.0.0.exe` .NET 10 çalışma zamanını içinde barındırır (self-contained, win-x64); ayrıca .NET,
veritabanı sunucusu veya DevExpress kurmak gerekmez ve yönetici yetkisi istemez. Sihirbaz uygulamayı
`%LocalAppData%\Programs\KutuphaneTakip` klasörüne kurar, masaüstü ve Başlat menüsü kısayolu ekler; Ayarlar → Uygulamalar
listesinden kaldırılabilir. Adımlar ekran görüntüleriyle [proje raporunun](docs/rapor/KutuphaneTakipSistemi_Proje_Raporu.pdf)
5. bölümündedir.

Kurulum dosyası DevExpress **deneme** sürümüyle derlendiği için repoya eklenmemiştir (deneme lisansı yeniden dağıtıma
izin vermez, dosya ayrıca 100 MB'tan büyüktür). Yeniden üretmek için:

1. Visual Studio'da *KutuphaneTakip.UI → Yayımla →* **Kurulum** profili (`Properties/PublishProfiles/Kurulum.pubxml`,
   Release, win-x64, self-contained → `bin/Yayin`).
2. `makensis Kurulum/KutuphaneTakip.nsi` (NSIS 3) → `Kurulum/KutuphaneTakip_Kurulum_1.0.0.exe`

### Kaynak koddan

1. **Visual Studio 2026** (veya 2022 17.14+) ve **.NET 10 SDK** kurulu olmalıdır ("Masaüstü geliştirme" iş yükü).
2. **DevExpress WinForms** kurulu olmalıdır. Ücretsiz 30 günlük deneme için:
   <https://www.devexpress.com/products/try/> → *Unified Component Installer* ile kurun.
   (Kurulum, NuGet paketlerini yerel bir kaynak olarak Visual Studio'ya ekler.)
3. Depoyu klonlayın ve `KutuphaneTakipSistemi.sln` dosyasını açın. Başlangıç projesi: **KutuphaneTakip.UI**.
4. `Ctrl+F5` ile çalıştırın. İlk açılışta veritabanı otomatik oluşturulur ve örnek verilerle doldurulur
   (44 kitap, 40 üye, 18 aylık sentetik ödünç geçmişi).
5. Demo hesaplarla giriş yapın:

| Kullanıcı adı | Parola | Rol |
|---|---|---|
| `admin` | `admin123` | Yönetici |
| `gorevli` | `gorevli123` | Görevli |

> Bunlar yalnızca örnek veriyle oluşturulan **demo** hesaplarıdır; parolalar veritabanında açık metin olarak değil
> PBKDF2 özeti olarak saklanır.

**Veritabanı konumu:** `%LocalAppData%\KutuphaneTakip\kutuphane.db` (repoya yüklenmez).
Farklı bir konum için `KutuphaneTakip.UI/appsettings.example.json` dosyasını `appsettings.json` adıyla
kopyalayıp `VeritabaniYolu` değerini değiştirin (`appsettings.json` `.gitignore`'dadır).
Örnek verilere dönmek için uygulamayı kapatıp `kutuphane.db` dosyasını silmek yeterlidir.

## Katmanlı Mimari

```
KutuphaneTakipSistemi.sln
├── KutuphaneTakip.Entities    → Varlık sınıfları, enum'lar, IEntity / BaseEntity (hiçbir katmana bağımlı değil)
├── KutuphaneTakip.DataAccess  → KutuphaneDbContext (Fluent API), IRepository<T> / EfRepository<T>, parola özetleme
├── KutuphaneTakip.Business    → Ödünç politikaları, doğrulayıcılar, servisler, örnek veri, KutuphaneUygulamasi
├── KutuphaneTakip.AI          → ML.NET: ModelTemeli, KitapOneriMotoru, GecikmeRiskTahmincisi
└── KutuphaneTakip.UI          → DevExpress arayüzü: AnaForm (Ribbon), modüller, formlar, yardımcılar
```

Bağımlılık yönü: **UI → Business → DataAccess → Entities**, **AI → Entities**. Arayüz veritabanına doğrudan
erişmez; tüm işlemler servisler üzerinden yapılır. `KutuphaneUygulamasi` sınıfı tüm servisleri oluşturan
"kompozisyon kökü"dür.

## Veritabanı Tasarımı (ER Diyagramı)

7 tablo; `Oduncler` tablosu kitap, üye ve personeli birbirine bağlar. Silme kuralları ilişkiye göre seçilmiştir:
kategorisi/yazarı silinmek istenen kitap varsa **Restrict**, yayınevi veya personel silinirse **SetNull**;
ödünç geçmişi olan kitap ve üye silinmez (üye pasifleştirilir).

```mermaid
erDiagram
    KATEGORILER ||--o{ KITAPLAR : "sınıflandırır"
    YAZARLAR ||--o{ KITAPLAR : "yazar"
    YAYINEVLERI |o--o{ KITAPLAR : "yayımlar"
    KITAPLAR ||--o{ ODUNCLER : "ödünç verilir"
    UYELER ||--o{ ODUNCLER : "ödünç alır"
    PERSONELLER |o--o{ ODUNCLER : "işlemi yapar"

    KATEGORILER {
        int Id PK
        string Ad UK
        string Aciklama
    }
    YAZARLAR {
        int Id PK
        string Ad
        string Soyad
        string Ulke
        int DogumYili
    }
    YAYINEVLERI {
        int Id PK
        string Ad UK
        string Sehir
    }
    KITAPLAR {
        int Id PK
        string Isbn UK
        string Ad
        int YayinYili
        int SayfaSayisi
        int StokAdedi
        string RafNo
        string Ozet
        int KategoriId FK
        int YazarId FK
        int YayineviId FK
    }
    UYELER {
        int Id PK
        string UyeNo UK
        string Ad
        string Soyad
        string Telefon
        string Eposta
        int UyelikTuru
        date UyelikBaslangic
        bool AktifMi
    }
    PERSONELLER {
        int Id PK
        string KullaniciAdi UK
        string Ad
        string Soyad
        string ParolaOzeti
        string ParolaTuzu
        int Rol
    }
    ODUNCLER {
        int Id PK
        int KitapId FK
        int UyeId FK
        int PersonelId FK
        date VerilisTarihi
        date SonTeslimTarihi
        date IadeTarihi
        decimal Ceza
        string Not
    }
```

Aynı diyagramın resmi: [docs/diyagramlar/er.png](docs/diyagramlar/er.png)

## Nesne Tabanlı Programlama Kavramları

![Sınıf diyagramı — varlıklar ve politikalar](docs/diyagramlar/siniflar_1_varlik_politika.png)

| Kavram | Projede nerede? |
|---|---|
| **Sınıf / nesne** | Varlıklar (`Kitap`, `Uye`, `Odunc`…), servisler, formlar ve modüller |
| **Kapsülleme** | `Kisi.Ad` setter'ı boş/uzun değeri reddeder; `Kitap.StokAdedi` negatif olamaz; `MevcutAdet` ve `OduncteOlanAdet` yalnızca okunur, hesaplanan özelliklerdir; parola yalnızca özet ve tuz olarak tutulur |
| **Kalıtım** | `BaseEntity` → `Kisi` (soyut) → `Uye`, `Personel`; `EfRepository<T>` → `KitapRepository`, `UyeRepository`, `OduncRepository` |
| **Çok biçimlilik** | `OduncPolitikasi` alt sınıfları farklı süre/ceza uygular, `AkademisyenPolitikasi.CezaHesapla` **override** eder; `ModulTemeli`'nin `Yeni/Duzenle/Sil` sanal metotlarını her modül kendine göre uygular (Ribbon butonları hangi modül açıksa onu çalıştırır) |
| **Soyut sınıf / arayüz** | `IEntity`, `IRepository<T>`, `IOduncPolitikasi`, `IDogrulayici<T>`, `IYapayZekaModeli`; soyut `BaseEntity`, `Kisi`, `OduncPolitikasi`, `ModelTemeli`, `ModulTemeli`, `TanimSekmesi` |
| **Generic / koleksiyonlar** | `IRepository<T>`, `TanimServisi<T>`, `TanimSekmesi<T>`, `TanimForm<T>`; `List<T>`, `Dictionary` (politika fabrikası, modül fabrikaları), LINQ sorguları, `record` liste modelleri |
| **Hata yönetimi (try/catch)** | Özel `IsKuraliHatasi` ve `DogrulamaHatasi` sınıfları; repository veritabanı hatasını yakalayıp değişikliği geri alır; `ModulTemeli.Guvenli()` ve `Mesaj.Goster()` hataları kullanıcıya anlaşılır biçimde gösterir |
| **Tasarım kalıpları** | Repository, Fabrika (`OduncPolitikasiFabrikasi`), Strateji (ödünç politikaları), Kompozisyon kökü (`KutuphaneUygulamasi`) |

![Sınıf diyagramı — depolar, yapay zekâ ve arayüz](docs/diyagramlar/siniflar_2_depo_yz_arayuz.png)

### UML diyagramları

| Kullanım durumu (use-case) | Ödünç verme — aktivite |
|---|---|
| ![Use-case](docs/diyagramlar/usecase.png) | ![Aktivite](docs/diyagramlar/aktivite.png) |

| Ödünç verme — sıralama (sequence) | Etkileşim genel bakış |
|---|---|
| ![Sequence](docs/diyagramlar/sira.png) | ![Etkileşim](docs/diyagramlar/etkilesim.png) |

Geliştirme takvimi (Gantt): [docs/diyagramlar/gantt.png](docs/diyagramlar/gantt.png) ·
Proje raporu: [PDF](docs/rapor/KutuphaneTakipSistemi_Proje_Raporu.pdf) / [Word](docs/rapor/KutuphaneTakipSistemi_Proje_Raporu.docx)

## Yapay Zekâ Özellikleri (ML.NET)

İki model kütüphanenin **kendi ödünç geçmişinden** eğitilir, `%LocalAppData%\KutuphaneTakip\Modeller` klasörüne
kaydedilir ve sonraki açılışlarda diskten yüklenir. "Modelleri Yeniden Eğit" butonu güncel verilerle yeniden eğitir.

**1) Kitap önerisi — Matrix Factorization (one-class, örtük geri bildirim)**
Üye × kitap ödünç matrisinden "benzer okuyucular" ilişkisini öğrenir. Önerilerde model puanı üyenin kategori
eğilimi ve popülerlikle birleştirilir (hibrit: 0,5 × MF + 0,3 × kategori + 0,2 × popülerlik). Geçmişi az olan
yeni üyelere popülerlik önerisi yapılır (soğuk başlangıç).
*Değerlendirme:* her üyenin son okuduğu kitap ayrılır; model kalanlarla eğitilir ve bu kitabın ilk 10 öneride
çıkma oranı (HitRate@10) ölçülür.

**2) Gecikme riski — FastTree (karar ağaçları, ikili sınıflandırma)**
Özellikler: üyelik türü, kategori, sayfa sayısı, ödünç süresi, ay, üyenin o tarihe kadarki ödünç sayısı ve
gecikme oranı (yalnızca o ödünçten **önceki** kayıtlar kullanılır, veri sızıntısı yoktur).
Aktif ödünçler riske göre sıralanır; ödünç verilirken görevliye risk tahmini de gösterilir.
*Değerlendirme:* verinin %20'si test için ayrılır.

| Model | Ölçüt (ayrılmış test verisi) | Değer |
|---|---|---|
| Kitap önerisi | HitRate@10 — hibrit (kullanılan) | 0,45 |
| | HitRate@10 — yalnız Matrix Factorization | 0,375 |
| | HitRate@10 — yalnız popülerlik | 0,30 |
| Gecikme riski | AUC / doğruluk / F1 | 0,58 / 0,67 / 0,44 |

> Ölçütler sentetik örnek veriyle alınmıştır ve olduğu gibi raporlanmıştır. Gecikme modelinin başarısı sınırlıdır
> (az ve rastlantısal veri); gerçek kullanım verisi biriktikçe yeniden eğitilmesi gerekir.

## Ekran Görüntüleri

| Giriş | Kitaplar |
|---|---|
| ![Giriş](docs/ekran-goruntuleri/01_giris.png) | ![Kitaplar](docs/ekran-goruntuleri/03_kitaplar.png) |

| Üyeler (ana/detay) | Ödünç işlemleri |
|---|---|
| ![Üyeler](docs/ekran-goruntuleri/04_uyeler.png) | ![Ödünç](docs/ekran-goruntuleri/05_odunc.png) |

| Kural kontrollü ödünç verme | ISBN doğrulama |
|---|---|
| ![Ödünç kuralı](docs/ekran-goruntuleri/11_odunc_kural.png) | ![Doğrulama](docs/ekran-goruntuleri/10_kitap_dogrulama.png) |

| Tanımlar | Yapay zekâ — kitap önerisi |
|---|---|
| ![Tanımlar](docs/ekran-goruntuleri/06_tanimlar.png) | ![Öneri](docs/ekran-goruntuleri/07_yz_oneri.png) |

| Yapay zekâ — gecikme riski | Yapay zekâ — model başarısı |
|---|---|
| ![Risk](docs/ekran-goruntuleri/08_yz_risk.png) | ![Model](docs/ekran-goruntuleri/09_yz_model.png) |

## Güvenlik Notları

- Repoda **parola, API anahtarı veya bağlantı dizesi yoktur.** Veritabanı yolu varsayılan olarak kullanıcının
  `LocalAppData` klasöründedir; özelleştirme `.gitignore`'daki `appsettings.json` ile yapılır.
- `*.db`, eğitilmiş model dosyaları (`Modeller/*.zip`) ve DevExpress lisans dosyaları `.gitignore` ile hariç tutulur.
- Personel parolaları **PBKDF2-SHA256** (100.000 tekrar, rastgele tuz) ile özetlenir; karşılaştırma sabit sürelidir.
- SQLite bağımlılığındaki bilinen açık (GHSA-2m69-gcr7-jv3q) paket güncellemesiyle giderilmiştir.

## Bilinen Sınırlamalar

- DevExpress deneme sürümüdür; deneme süresi bitince bileşenler lisans uyarısı gösterir. DevExpress'in kendi
  arama kutusu gibi bazı yerleşik metinleri İngilizcedir ("Find", "Yes/No").
- Uygulama tek kullanıcılı yerel SQLite veritabanı kullanır; ağ üzerinden çok kullanıcılı kullanım için
  SQL Server/PostgreSQL'e geçmek gerekir (EF Core sayesinde yalnızca sağlayıcı değişir).
- Yapay zekâ modelleri sentetik örnek veriyle eğitilmiştir; ölçütler gerçek kütüphane verisini temsil etmez.
- Rezervasyon (kitap ayırtma) ve e-posta ile hatırlatma özellikleri yoktur.

## Geliştirme Sürecinde Yapay Zekâ Kullanımı

Projenin geliştirilmesinde kod yazımı, hata ayıklama ve belgeleme için bir yapay zekâ asistanından (Claude)
yardım alınmıştır. Kodun tamamı incelenmiş, her adım derlenip çalıştırılarak test edilmiş ve commit geçmişi
geliştirme sürecini adım adım yansıtacak şekilde tutulmuştur.

---

**Öğrenci:** Emre Cansever — 250541060
**Ders:** Nesne Tabanlı Programlama (YMH 219)

using KutuphaneTakip.Business.Politikalar;
using KutuphaneTakip.DataAccess.Baglam;
using KutuphaneTakip.DataAccess.Guvenlik;
using KutuphaneTakip.Entities.Enumlar;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Servisler
{
    /// <summary>
    /// Boş veritabanını gösterim (demo) amaçlı örnek verilerle doldurur: kategoriler, yazarlar, kitaplar,
    /// kurgusal üyeler, personel ve yaklaşık 18 aylık sentetik ödünç geçmişi.
    /// Ödünç geçmişi ML.NET modellerinin (öneri, gecikme riski) eğitimi için de kullanılır.
    /// Rastgelelik sabit tohumla üretildiği için her kurulumda aynı veri oluşur.
    /// </summary>
    public class OrnekVeriServisi
    {
        private readonly KutuphaneDbContext baglam;
        private readonly Random rnd = new(219);

        public OrnekVeriServisi(KutuphaneDbContext baglam)
        {
            this.baglam = baglam;
        }

        public bool VeriVarMi() => baglam.Kitaplar.Any() || baglam.Personeller.Any();

        public void Olustur()
        {
            if (VeriVarMi())
                return;

            using var islem = baglam.Database.BeginTransaction();

            List<Personel> personeller = PersonelleriOlustur();
            Dictionary<string, Kategori> kategoriler = KategorileriOlustur();
            List<Kitap> kitapListesi = KitaplariOlustur(kategoriler);
            List<Uye> uyeListesi = UyeleriOlustur();
            OduncGecmisiOlustur(kitapListesi, uyeListesi, personeller);

            islem.Commit();
        }

        private List<Personel> PersonelleriOlustur()
        {
            var liste = new List<Personel>
            {
                YeniPersonel("Sistem", "Yöneticisi", "admin", "admin123", PersonelRolu.Yonetici),
                YeniPersonel("Ayşe", "Kaya", "gorevli", "gorevli123", PersonelRolu.Gorevli)
            };
            baglam.Personeller.AddRange(liste);
            baglam.SaveChanges();
            return liste;
        }

        private static Personel YeniPersonel(string ad, string soyad, string kullanici, string parola, PersonelRolu rol)
        {
            (string ozet, string tuz) = ParolaYardimcisi.Ozetle(parola);
            return new Personel { Ad = ad, Soyad = soyad, KullaniciAdi = kullanici, ParolaOzeti = ozet, ParolaTuzu = tuz, Rol = rol };
        }

        private Dictionary<string, Kategori> KategorileriOlustur()
        {
            string[] adlar = { "Roman", "Bilim Kurgu", "Polisiye", "Tarih", "Bilim", "Felsefe", "Şiir", "Çocuk", "Kişisel Gelişim", "Bilgisayar" };
            var sozluk = adlar.ToDictionary(a => a, a => new Kategori { Ad = a });
            baglam.Kategoriler.AddRange(sozluk.Values);
            baglam.SaveChanges();
            return sozluk;
        }

        private List<Kitap> KitaplariOlustur(Dictionary<string, Kategori> kategoriler)
        {
            // (Kitap adı, yazar adı, yazar soyadı, ülke, kategori, yıl, sayfa, yayınevi)
            var veri = new (string Ad, string YAd, string YSoyad, string Ulke, string Kat, int Yil, int Sayfa, string Yayinevi)[]
            {
                ("Kürk Mantolu Madonna", "Sabahattin", "Ali", "Türkiye", "Roman", 1943, 160, "Yapı Kredi Yayınları"),
                ("İçimizdeki Şeytan", "Sabahattin", "Ali", "Türkiye", "Roman", 1940, 190, "Yapı Kredi Yayınları"),
                ("Tutunamayanlar", "Oğuz", "Atay", "Türkiye", "Roman", 1972, 724, "İletişim Yayınları"),
                ("Saatleri Ayarlama Enstitüsü", "Ahmet Hamdi", "Tanpınar", "Türkiye", "Roman", 1961, 382, "Dergâh Yayınları"),
                ("Huzur", "Ahmet Hamdi", "Tanpınar", "Türkiye", "Roman", 1949, 440, "Dergâh Yayınları"),
                ("İnce Memed", "Yaşar", "Kemal", "Türkiye", "Roman", 1955, 436, "Yapı Kredi Yayınları"),
                ("Suç ve Ceza", "Fyodor", "Dostoyevski", "Rusya", "Roman", 1866, 687, "İş Bankası Kültür Yayınları"),
                ("Karamazov Kardeşler", "Fyodor", "Dostoyevski", "Rusya", "Roman", 1880, 1032, "İş Bankası Kültür Yayınları"),
                ("Savaş ve Barış", "Lev", "Tolstoy", "Rusya", "Roman", 1869, 1408, "İş Bankası Kültür Yayınları"),
                ("Sefiller", "Victor", "Hugo", "Fransa", "Roman", 1862, 1724, "İş Bankası Kültür Yayınları"),
                ("Simyacı", "Paulo", "Coelho", "Brezilya", "Roman", 1988, 188, "Can Yayınları"),
                ("Küçük Prens", "Antoine de", "Saint-Exupéry", "Fransa", "Çocuk", 1943, 112, "Can Yayınları"),
                ("Pinokyo", "Carlo", "Collodi", "İtalya", "Çocuk", 1883, 192, "İş Bankası Kültür Yayınları"),
                ("Charlie'nin Çikolata Fabrikası", "Roald", "Dahl", "Birleşik Krallık", "Çocuk", 1964, 176, "Can Yayınları"),
                ("1984", "George", "Orwell", "Birleşik Krallık", "Bilim Kurgu", 1949, 352, "Can Yayınları"),
                ("Hayvan Çiftliği", "George", "Orwell", "Birleşik Krallık", "Roman", 1945, 152, "Can Yayınları"),
                ("Cesur Yeni Dünya", "Aldous", "Huxley", "Birleşik Krallık", "Bilim Kurgu", 1932, 280, "İthaki Yayınları"),
                ("Fahrenheit 451", "Ray", "Bradbury", "ABD", "Bilim Kurgu", 1953, 208, "İthaki Yayınları"),
                ("Vakıf", "Isaac", "Asimov", "ABD", "Bilim Kurgu", 1951, 296, "İthaki Yayınları"),
                ("Ben, Robot", "Isaac", "Asimov", "ABD", "Bilim Kurgu", 1950, 256, "İthaki Yayınları"),
                ("Dune", "Frank", "Herbert", "ABD", "Bilim Kurgu", 1965, 712, "İthaki Yayınları"),
                ("Otostopçunun Galaksi Rehberi", "Douglas", "Adams", "Birleşik Krallık", "Bilim Kurgu", 1979, 216, "Alfa Yayınları"),
                ("Doğu Ekspresinde Cinayet", "Agatha", "Christie", "Birleşik Krallık", "Polisiye", 1934, 256, "Altın Kitaplar"),
                ("On Kişiydiler", "Agatha", "Christie", "Birleşik Krallık", "Polisiye", 1939, 232, "Altın Kitaplar"),
                ("Baskerville'lerin Köpeği", "Arthur Conan", "Doyle", "Birleşik Krallık", "Polisiye", 1902, 248, "Can Yayınları"),
                ("Gülün Adı", "Umberto", "Eco", "İtalya", "Polisiye", 1980, 640, "Can Yayınları"),
                ("Nutuk", "Mustafa Kemal", "Atatürk", "Türkiye", "Tarih", 1927, 600, "İş Bankası Kültür Yayınları"),
                ("Osmanlı İmparatorluğu Klasik Çağ", "Halil", "İnalcık", "Türkiye", "Tarih", 1973, 320, "Yapı Kredi Yayınları"),
                ("Sapiens", "Yuval Noah", "Harari", "İsrail", "Tarih", 2011, 412, "Kolektif Kitap"),
                ("Tüfek, Mikrop ve Çelik", "Jared", "Diamond", "ABD", "Tarih", 1997, 592, "Pegasus Yayınları"),
                ("Zamanın Kısa Tarihi", "Stephen", "Hawking", "Birleşik Krallık", "Bilim", 1988, 224, "Alfa Yayınları"),
                ("Kozmos", "Carl", "Sagan", "ABD", "Bilim", 1980, 432, "Altın Kitaplar"),
                ("Gen Bencildir", "Richard", "Dawkins", "Birleşik Krallık", "Bilim", 1976, 512, "Kuzey Yayınları"),
                ("Devlet", "", "Platon", "Antik Yunan", "Felsefe", -380, 400, "İş Bankası Kültür Yayınları"),
                ("Böyle Buyurdu Zerdüşt", "Friedrich", "Nietzsche", "Almanya", "Felsefe", 1883, 416, "İş Bankası Kültür Yayınları"),
                ("Sofie'nin Dünyası", "Jostein", "Gaarder", "Norveç", "Felsefe", 1991, 568, "Pan Yayıncılık"),
                ("Bütün Şiirleri", "Orhan", "Veli", "Türkiye", "Şiir", 1951, 240, "Yapı Kredi Yayınları"),
                ("Memleketimden İnsan Manzaraları", "Nazım", "Hikmet", "Türkiye", "Şiir", 1966, 480, "Yapı Kredi Yayınları"),
                ("Atomik Alışkanlıklar", "James", "Clear", "ABD", "Kişisel Gelişim", 2018, 352, "Pegasus Yayınları"),
                ("Akış", "Mihaly", "Csikszentmihalyi", "ABD", "Kişisel Gelişim", 1990, 416, "Buzdağı Yayınevi"),
                ("Temiz Kod", "Robert C.", "Martin", "ABD", "Bilgisayar", 2008, 464, "Kodlab Yayınları"),
                ("C# ile Nesne Yönelimli Programlama", "Sefer", "Algan", "Türkiye", "Bilgisayar", 2016, 720, "Pusula Yayıncılık"),
                ("Tasarım Kalıpları", "Erich", "Gamma", "İsviçre", "Bilgisayar", 1994, 416, "Pearson"),
                ("Algoritmalara Giriş", "Thomas H.", "Cormen", "ABD", "Bilgisayar", 1990, 1312, "Palme Yayıncılık")
            };

            var yazarlar = new Dictionary<string, Yazar>();
            var yayinevleri = new Dictionary<string, Yayinevi>();
            var kitaplar = new List<Kitap>();
            int sira = 1;
            foreach (var v in veri)
            {
                string yazarAnahtari = $"{v.YAd}|{v.YSoyad}";
                if (!yazarlar.TryGetValue(yazarAnahtari, out Yazar? yazar))
                    yazarlar[yazarAnahtari] = yazar = new Yazar { Ad = v.YAd, Soyad = v.YSoyad, Ulke = v.Ulke };
                if (!yayinevleri.TryGetValue(v.Yayinevi, out Yayinevi? yayinevi))
                    yayinevleri[v.Yayinevi] = yayinevi = new Yayinevi { Ad = v.Yayinevi, Sehir = "İstanbul" };

                kitaplar.Add(new Kitap
                {
                    Isbn = Isbn13Uret(sira),
                    Ad = v.Ad,
                    Yazar = yazar,
                    Kategori = kategoriler[v.Kat],
                    Yayinevi = yayinevi,
                    YayinYili = v.Yil > 0 ? v.Yil : null,
                    SayfaSayisi = v.Sayfa,
                    StokAdedi = rnd.Next(2, 6),
                    RafNo = $"{kategoriler[v.Kat].Ad[..1].ToUpperInvariant()}-{rnd.Next(1, 20):00}"
                });
                sira++;
            }
            baglam.Kitaplar.AddRange(kitaplar);
            baglam.SaveChanges();
            return kitaplar;
        }

        /// <summary>Kurgusal (gerçek dışı) ISBN-13 numarası üretir; kontrol hanesi geçerlidir.</summary>
        public static string Isbn13Uret(int sira)
        {
            string govde = $"97860521{sira:0000}"; // 12 hane
            int toplam = 0;
            for (int i = 0; i < 12; i++)
                toplam += (govde[i] - '0') * (i % 2 == 0 ? 1 : 3);
            return govde + (10 - toplam % 10) % 10;
        }

        private List<Uye> UyeleriOlustur()
        {
            string[] adlar = { "Ahmet", "Mehmet", "Zeynep", "Elif", "Mustafa", "Emine", "Ali", "Fatma", "Can", "Ece", "Burak", "Selin",
                               "Kerem", "Defne", "Mert", "Nisa", "Yusuf", "Ela", "Emir", "Derin", "Kaan", "Duru", "Berk", "Asya" };
            string[] soyadlar = { "Yılmaz", "Kaya", "Demir", "Şahin", "Çelik", "Yıldız", "Yıldırım", "Öztürk", "Aydın", "Özdemir",
                                  "Arslan", "Doğan", "Kılıç", "Aslan", "Çetin", "Kara", "Koç", "Kurt", "Özkan", "Şimşek" };
            var liste = new List<Uye>();
            for (int i = 1; i <= 40; i++)
            {
                UyelikTuru tur = i % 5 == 0 ? UyelikTuru.Akademisyen : (i % 3 == 0 ? UyelikTuru.Standart : UyelikTuru.Ogrenci);
                string ad = adlar[rnd.Next(adlar.Length)];
                string soyad = soyadlar[rnd.Next(soyadlar.Length)];
                liste.Add(new Uye
                {
                    UyeNo = $"U{i:0000}",
                    Ad = ad,
                    Soyad = soyad,
                    UyelikTuru = tur,
                    Telefon = $"05{rnd.Next(30, 56)}{rnd.Next(1000000, 9999999)}",
                    Eposta = $"{Ascii(ad)}.{Ascii(soyad)}{i}@ornek.edu.tr",
                    UyelikBaslangic = DateTime.Today.AddDays(-rnd.Next(560, 900)),
                    AktifMi = i != 39
                });
            }
            baglam.Uyeler.AddRange(liste);
            baglam.SaveChanges();
            return liste;
        }

        private static string Ascii(string s) => s.ToLowerInvariant()
            .Replace('ı', 'i').Replace('ş', 's').Replace('ğ', 'g').Replace('ü', 'u').Replace('ö', 'o').Replace('ç', 'c');

        private void OduncGecmisiOlustur(List<Kitap> kitaplar, List<Uye> uyeler, List<Personel> personeller)
        {
            DateTime bugun = DateTime.Today;
            var kategoriAdlari = kitaplar.Select(k => k.Kategori!.Ad).Distinct().ToList();
            var kayitlar = new List<Odunc>();

            foreach (Uye uye in uyeler)
            {
                // Her üyenin iki favori kategorisi ve kendine özgü bir gecikme eğilimi vardır
                string[] favoriler = kategoriAdlari.OrderBy(_ => rnd.Next()).Take(2).ToArray();
                double egilim = rnd.NextDouble() * 0.30;
                IOduncPolitikasi politika = OduncPolitikasiFabrikasi.Getir(uye.UyelikTuru);
                int adet = uye.UyelikTuru == UyelikTuru.Akademisyen ? rnd.Next(14, 24) : rnd.Next(8, 20);
                DateTime tarih = bugun.AddDays(-540 + rnd.Next(0, 30));

                for (int i = 0; i < adet && tarih < bugun.AddDays(-35); i++)
                {
                    List<Kitap> havuz = rnd.NextDouble() < 0.75
                        ? kitaplar.Where(k => favoriler.Contains(k.Kategori!.Ad)).ToList()
                        : kitaplar;
                    Kitap kitap = havuz[rnd.Next(havuz.Count)];

                    double gecikmeIhtimali = 0.08 + egilim
                        + (uye.UyelikTuru == UyelikTuru.Ogrenci ? 0.12 : 0)
                        + ((kitap.SayfaSayisi ?? 0) > 450 ? 0.15 : 0)
                        + (tarih.Month is 1 or 6 or 12 ? 0.10 : 0);
                    int gecikme = rnd.NextDouble() < gecikmeIhtimali ? rnd.Next(1, 21) : -rnd.Next(0, politika.OduncGunSayisi / 2);
                    DateTime sonTeslim = tarih.AddDays(politika.OduncGunSayisi);
                    DateTime iade = sonTeslim.AddDays(gecikme);

                    kayitlar.Add(new Odunc
                    {
                        Kitap = kitap,
                        Uye = uye,
                        Personel = personeller[rnd.Next(personeller.Count)],
                        VerilisTarihi = tarih,
                        SonTeslimTarihi = sonTeslim,
                        IadeTarihi = iade,
                        Ceza = politika.CezaHesapla(Math.Max(0, gecikme)),
                        OlusturmaTarihi = tarih
                    });
                    tarih = iade.AddDays(rnd.Next(3, 30));
                }
            }

            // Güncel (iade edilmemiş) ödünçler: bazıları gecikmiş durumda
            var stokKullanimi = new Dictionary<int, int>();
            foreach (Uye uye in uyeler.Where(u => u.AktifMi).OrderBy(_ => rnd.Next()).Take(26))
            {
                IOduncPolitikasi politika = OduncPolitikasiFabrikasi.Getir(uye.UyelikTuru);
                int kac = rnd.Next(1, Math.Min(3, politika.AzamiKitapSayisi) + 1);
                foreach (Kitap kitap in kitaplar.OrderBy(_ => rnd.Next()).Take(kac))
                {
                    int kullanilan = stokKullanimi.GetValueOrDefault(kitap.Id);
                    if (kullanilan >= kitap.StokAdedi)
                        continue;
                    stokKullanimi[kitap.Id] = kullanilan + 1;
                    DateTime verilis = bugun.AddDays(-rnd.Next(1, politika.OduncGunSayisi + 12));
                    kayitlar.Add(new Odunc
                    {
                        Kitap = kitap,
                        Uye = uye,
                        Personel = personeller[rnd.Next(personeller.Count)],
                        VerilisTarihi = verilis,
                        SonTeslimTarihi = verilis.AddDays(politika.OduncGunSayisi),
                        OlusturmaTarihi = verilis
                    });
                }
            }

            baglam.Oduncler.AddRange(kayitlar);
            baglam.SaveChanges();
        }
    }
}

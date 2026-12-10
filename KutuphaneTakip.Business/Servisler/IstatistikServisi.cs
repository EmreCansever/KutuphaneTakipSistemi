using System.Globalization;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.DataAccess.Depolar;
using KutuphaneTakip.Entities.Enumlar;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Servisler
{
    /// <summary>Ana sayfa grafikleri ve özet kartlar için istatistikler (LINQ ile gruplama).</summary>
    public class IstatistikServisi
    {
        private readonly IRepository<Kitap> kitaplar;
        private readonly IRepository<Uye> uyeler;
        private readonly OduncRepository oduncler;

        public IstatistikServisi(IRepository<Kitap> kitaplar, IRepository<Uye> uyeler, OduncRepository oduncler)
        {
            this.kitaplar = kitaplar;
            this.uyeler = uyeler;
            this.oduncler = oduncler;
        }

        public OzetBilgi Ozet()
        {
            DateTime bugun = DateTime.Today;
            DateTime ayBasi = new(bugun.Year, bugun.Month, 1);
            List<Kitap> kitapListesi = kitaplar.TumunuGetir();
            List<Odunc> tum = oduncler.TumunuGetir();
            return new OzetBilgi(
                kitapListesi.Count,
                kitapListesi.Sum(k => k.StokAdedi),
                tum.Count(o => o.IadeTarihi == null),
                tum.Count(o => o.Durum(bugun) == OduncDurumu.Gecikmis),
                uyeler.Say(u => u.AktifMi),
                tum.Count(o => o.VerilisTarihi >= ayBasi),
                tum.Where(o => o.IadeTarihi >= ayBasi).Sum(o => o.Ceza));
        }

        /// <summary>Son N ayın aylık ödünç sayıları (grafik için).</summary>
        public List<AdDeger> AylikOduncSayilari(int aySayisi = 12)
        {
            DateTime ilkAy = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1).AddMonths(-(aySayisi - 1));
            var sayilar = oduncler.TumunuGetir()
                .Where(o => o.VerilisTarihi >= ilkAy)
                .GroupBy(o => new DateTime(o.VerilisTarihi.Year, o.VerilisTarihi.Month, 1))
                .ToDictionary(g => g.Key, g => g.Count());
            var tr = CultureInfo.GetCultureInfo("tr-TR");
            return Enumerable.Range(0, aySayisi)
                .Select(i => ilkAy.AddMonths(i))
                .Select(ay => new AdDeger(ay.ToString("MMM yy", tr), sayilar.GetValueOrDefault(ay)))
                .ToList();
        }

        public List<AdDeger> KategoriDagilimi() =>
            oduncler.TumunuGetir()
                .GroupBy(o => o.Kitap?.Kategori?.Ad ?? "Diğer")
                .Select(g => new AdDeger(g.Key, g.Count()))
                .OrderByDescending(x => x.Deger)
                .ToList();

        public List<AdDeger> EnCokOkunanlar(int adet = 10) =>
            oduncler.TumunuGetir()
                .GroupBy(o => o.Kitap?.Ad ?? "?")
                .Select(g => new AdDeger(g.Key, g.Count()))
                .OrderByDescending(x => x.Deger)
                .Take(adet)
                .ToList();

        public List<AdDeger> UyelikTuruneGoreGecikmeOrani() =>
            oduncler.TumunuGetir()
                .Where(o => o.IadeTarihi != null && o.Uye != null)
                .GroupBy(o => o.Uye!.RolAciklamasi)
                .Select(g => new AdDeger(g.Key, Math.Round(100.0 * g.Count(o => o.GecikmeGunu(DateTime.Today) > 0) / g.Count(), 1)))
                .ToList();
    }
}

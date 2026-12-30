using KutuphaneTakip.Business.Dogrulama;
using KutuphaneTakip.Business.Servisler;
using KutuphaneTakip.DataAccess.Baglam;
using KutuphaneTakip.DataAccess.Depolar;
using KutuphaneTakip.Entities.Varliklar;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneTakip.Business
{
    public sealed class KutuphaneUygulamasi : IDisposable
    {
        private readonly KutuphaneDbContext baglam;

        public KutuphaneUygulamasi(string? baglantiDizesi = null)
        {
            baglam = new KutuphaneDbContext(baglantiDizesi ?? VeritabaniAyarlari.BaglantiDizesi());

            var kitapDeposu = new KitapRepository(baglam);
            var uyeDeposu = new UyeRepository(baglam);
            var oduncDeposu = new OduncRepository(baglam);

            Oturum = new OturumServisi(new EfRepository<Personel>(baglam));
            Kitaplar = new KitapServisi(kitapDeposu, new KitapDogrulayici());
            Uyeler = new UyeServisi(uyeDeposu, new UyeDogrulayici());
            Oduncler = new OduncServisi(oduncDeposu, kitapDeposu, uyeDeposu);
            Istatistik = new IstatistikServisi(kitapDeposu, uyeDeposu, oduncDeposu);
            Kategoriler = new TanimServisi<Kategori>(new EfRepository<Kategori>(baglam), kitapDeposu, "Kategori", x => x.Ad, k => k.KategoriId);
            Yazarlar = new TanimServisi<Yazar>(new EfRepository<Yazar>(baglam), kitapDeposu, "Yazar", x => x.AdSoyad, k => k.YazarId);
            Yayinevleri = new TanimServisi<Yayinevi>(new EfRepository<Yayinevi>(baglam), kitapDeposu, "Yayınevi", x => x.Ad, k => k.YayineviId);
            OrnekVeri = new OrnekVeriServisi(baglam);
        }

        public OturumServisi Oturum { get; }
        public KitapServisi Kitaplar { get; }
        public UyeServisi Uyeler { get; }
        public OduncServisi Oduncler { get; }
        public IstatistikServisi Istatistik { get; }
        public TanimServisi<Kategori> Kategoriler { get; }
        public TanimServisi<Yazar> Yazarlar { get; }
        public TanimServisi<Yayinevi> Yayinevleri { get; }
        public OrnekVeriServisi OrnekVeri { get; }

        public KutuphaneDbContext Baglam => baglam;

        public string VeritabaniKonumu => baglam.Database.GetDbConnection().DataSource;

        public void VeritabaniniHazirla()
        {
            baglam.Database.EnsureCreated();
            OrnekVeri.Olustur();
        }

        public void Dispose() => baglam.Dispose();
    }
}

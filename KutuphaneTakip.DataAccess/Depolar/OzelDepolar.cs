using KutuphaneTakip.DataAccess.Baglam;
using KutuphaneTakip.Entities.Varliklar;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneTakip.DataAccess.Depolar
{
    /// <summary>Kitapları kategori, yazar, yayınevi ve ödünç kayıtlarıyla birlikte getirir.</summary>
    public class KitapRepository : EfRepository<Kitap>
    {
        public KitapRepository(KutuphaneDbContext baglam) : base(baglam) { }

        protected override IQueryable<Kitap> Sorgu() => Tablo
            .Include(k => k.Kategori)
            .Include(k => k.Yazar)
            .Include(k => k.Yayinevi)
            .Include(k => k.Oduncler);
    }

    /// <summary>Üyeleri ödünç geçmişleriyle birlikte getirir.</summary>
    public class UyeRepository : EfRepository<Uye>
    {
        public UyeRepository(KutuphaneDbContext baglam) : base(baglam) { }

        protected override IQueryable<Uye> Sorgu() => Tablo.Include(u => u.Oduncler);
    }

    /// <summary>Ödünç kayıtlarını kitap, üye ve personel bilgileriyle birlikte getirir.</summary>
    public class OduncRepository : EfRepository<Odunc>
    {
        public OduncRepository(KutuphaneDbContext baglam) : base(baglam) { }

        protected override IQueryable<Odunc> Sorgu() => Tablo
            .Include(o => o.Kitap).ThenInclude(k => k!.Yazar)
            .Include(o => o.Kitap).ThenInclude(k => k!.Kategori)
            .Include(o => o.Uye)
            .Include(o => o.Personel);

        public List<Odunc> AktifOduncler() => Sorgu().Where(o => o.IadeTarihi == null).OrderBy(o => o.SonTeslimTarihi).ToList();

        public List<Odunc> UyeninOduncleri(int uyeId) => Sorgu().Where(o => o.UyeId == uyeId).OrderByDescending(o => o.VerilisTarihi).ToList();
    }
}

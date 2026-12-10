using KutuphaneTakip.Business.Dogrulama;
using KutuphaneTakip.Business.Hatalar;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.DataAccess.Depolar;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Servisler
{
    /// <summary>Kitap ekleme/listeleme/güncelleme/silme işlemleri ve kuralları.</summary>
    public class KitapServisi
    {
        private readonly IRepository<Kitap> kitaplar;
        private readonly IDogrulayici<Kitap> dogrulayici;

        public KitapServisi(IRepository<Kitap> kitaplar, IDogrulayici<Kitap> dogrulayici)
        {
            this.kitaplar = kitaplar;
            this.dogrulayici = dogrulayici;
        }

        public List<KitapListeOgesi> Listele(string? arama = null)
        {
            IEnumerable<Kitap> sorgu = kitaplar.TumunuGetir();
            if (!string.IsNullOrWhiteSpace(arama))
            {
                string a = arama.Trim();
                sorgu = sorgu.Where(k =>
                    k.Ad.Contains(a, StringComparison.CurrentCultureIgnoreCase) ||
                    k.Isbn.Contains(a) ||
                    (k.Yazar?.AdSoyad.Contains(a, StringComparison.CurrentCultureIgnoreCase) ?? false));
            }
            return sorgu.OrderBy(k => k.Ad).Select(ListeOgesi).ToList();
        }

        public Kitap? Getir(int id) => kitaplar.IdIleGetir(id);

        public List<Kitap> OduncVerilebilirler() =>
            kitaplar.TumunuGetir().Where(k => k.MevcutAdet > 0).OrderBy(k => k.Ad).ToList();

        public void Ekle(Kitap kitap)
        {
            Duzelt(kitap);
            dogrulayici.DogrulaVeFirlat(kitap);
            if (kitaplar.VarMi(k => k.Isbn == kitap.Isbn))
                throw new IsKuraliHatasi($"{kitap.Isbn} ISBN numaralı bir kitap zaten kayıtlı.");
            kitaplar.Ekle(kitap);
        }

        public void Guncelle(Kitap kitap)
        {
            Duzelt(kitap);
            dogrulayici.DogrulaVeFirlat(kitap);
            if (kitaplar.VarMi(k => k.Isbn == kitap.Isbn && k.Id != kitap.Id))
                throw new IsKuraliHatasi($"{kitap.Isbn} ISBN numarası başka bir kitaba ait.");
            if (kitap.StokAdedi < kitap.OduncteOlanAdet)
                throw new IsKuraliHatasi($"Bu kitabın {kitap.OduncteOlanAdet} kopyası şu an ödünçte; stok bundan az olamaz.");
            kitaplar.Guncelle(kitap);
        }

        /// <summary>Düzenleme penceresi iptal edildiğinde nesnedeki kaydedilmemiş değişiklikleri geri alır.</summary>
        public void GeriAl(Kitap kitap) => kitaplar.DegisiklikleriGeriAl(kitap);

        public void Sil(int id)
        {
            Kitap kitap = kitaplar.IdIleGetir(id) ?? throw new IsKuraliHatasi("Kitap bulunamadı.");
            if (kitap.Oduncler.Count > 0)
                throw new IsKuraliHatasi("Bu kitabın ödünç geçmişi olduğu için silinemez. (Geçmiş kayıtlar korunmalıdır.)");
            kitaplar.Sil(kitap);
        }

        private static void Duzelt(Kitap k)
        {
            k.Ad = k.Ad.Trim();
            k.Isbn = k.Isbn.Replace("-", "").Replace(" ", "").Trim();
            k.RafNo = string.IsNullOrWhiteSpace(k.RafNo) ? null : k.RafNo.Trim().ToUpperInvariant();
        }

        public static KitapListeOgesi ListeOgesi(Kitap k) => new(
            k.Id, k.Isbn, k.Ad, k.Yazar?.AdSoyad ?? "", k.Kategori?.Ad ?? "", k.Yayinevi?.Ad,
            k.YayinYili, k.SayfaSayisi, k.RafNo, k.StokAdedi, k.MevcutAdet, k.Oduncler.Count);
    }
}

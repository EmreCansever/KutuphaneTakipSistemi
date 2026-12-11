using KutuphaneTakip.Business.Dogrulama;
using KutuphaneTakip.Business.Hatalar;
using KutuphaneTakip.DataAccess.Depolar;
using KutuphaneTakip.Entities.Ortak;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Servisler
{
    /// <summary>
    /// Kategori, yazar ve yayınevi gibi basit tanım tablolarının ortak CRUD servisi (generic sınıf).
    /// Bağlı kitabı olan kayıt silinemez.
    /// </summary>
    public class TanimServisi<T> where T : BaseEntity
    {
        private readonly IRepository<T> depo;
        private readonly IRepository<Kitap> kitaplar;
        private readonly Func<T, string> adSecici;
        private readonly Func<Kitap, int?> kitapBaglantisi;
        private readonly string varlikAdi;
        private readonly TanimDogrulayici dogrulayici = new();

        public TanimServisi(IRepository<T> depo, IRepository<Kitap> kitaplar, string varlikAdi,
            Func<T, string> adSecici, Func<Kitap, int?> kitapBaglantisi)
        {
            this.depo = depo;
            this.kitaplar = kitaplar;
            this.varlikAdi = varlikAdi;
            this.adSecici = adSecici;
            this.kitapBaglantisi = kitapBaglantisi;
        }

        public string VarlikAdi => varlikAdi;

        public List<T> Listele() => depo.TumunuGetir().OrderBy(adSecici).ToList();

        /// <summary>Her tanım kaydının kaç kitapta kullanıldığını döndürür (Id → kitap sayısı).</summary>
        public Dictionary<int, int> KitapSayilari() =>
            kitaplar.TumunuGetir()
                .Select(kitapBaglantisi)
                .Where(id => id != null)
                .GroupBy(id => id!.Value)
                .ToDictionary(g => g.Key, g => g.Count());

        /// <summary>Kaydedilemeyen değişiklikleri bellekteki nesneden geri alır.</summary>
        public void GeriAl(T varlik) => depo.DegisiklikleriGeriAl(varlik);

        public void Kaydet(T varlik)
        {
            dogrulayici.DogrulaVeFirlat((adSecici(varlik), varlikAdi));
            string ad = adSecici(varlik).Trim();
            bool ayniAdVar = depo.TumunuGetir().Any(x => x.Id != varlik.Id &&
                string.Equals(adSecici(x).Trim(), ad, StringComparison.CurrentCultureIgnoreCase));
            if (ayniAdVar)
                throw new IsKuraliHatasi($"\"{ad}\" adlı bir {varlikAdi.ToLower()} zaten var.");

            if (varlik.Id == 0)
                depo.Ekle(varlik);
            else
                depo.Guncelle(varlik);
        }

        public void Sil(T varlik)
        {
            int bagliKitap = kitaplar.TumunuGetir().Count(k => kitapBaglantisi(k) == varlik.Id);
            if (bagliKitap > 0)
                throw new IsKuraliHatasi($"Bu {varlikAdi.ToLower()} {bagliKitap} kitapta kullanıldığı için silinemez.");
            depo.Sil(varlik);
        }
    }
}

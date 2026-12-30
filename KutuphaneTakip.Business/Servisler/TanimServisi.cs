using KutuphaneTakip.Business.Dogrulama;
using KutuphaneTakip.Business.Hatalar;
using KutuphaneTakip.DataAccess.Depolar;
using KutuphaneTakip.Entities.Ortak;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Servisler
{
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

        public Dictionary<int, int> KitapSayilari() =>
            kitaplar.TumunuGetir()
                .Select(kitapBaglantisi)
                .Where(id => id != null)
                .GroupBy(id => id!.Value)
                .ToDictionary(g => g.Key, g => g.Count());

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

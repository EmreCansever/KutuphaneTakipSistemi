using KutuphaneTakip.Business.Hatalar;
using KutuphaneTakip.DataAccess.Depolar;
using KutuphaneTakip.DataAccess.Guvenlik;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Servisler
{
    /// <summary>Personel girişi ve oturumdaki kullanıcı bilgisini yönetir.</summary>
    public class OturumServisi
    {
        private const int AzamiHataliDeneme = 5;
        private readonly IRepository<Personel> personeller;
        private int hataliDeneme;

        public OturumServisi(IRepository<Personel> personeller)
        {
            this.personeller = personeller;
        }

        public Personel? AktifPersonel { get; private set; }

        public Personel GirisYap(string kullaniciAdi, string parola)
        {
            if (hataliDeneme >= AzamiHataliDeneme)
                throw new IsKuraliHatasi("Çok fazla hatalı deneme yapıldı. Uygulamayı yeniden başlatın.");
            if (string.IsNullOrWhiteSpace(kullaniciAdi) || string.IsNullOrEmpty(parola))
                throw new IsKuraliHatasi("Kullanıcı adı ve parola girilmelidir.");

            Personel? personel = personeller.Bul(p => p.KullaniciAdi == kullaniciAdi.Trim().ToLower()).FirstOrDefault();
            if (personel == null || !ParolaYardimcisi.Dogrula(parola, personel.ParolaOzeti, personel.ParolaTuzu))
            {
                hataliDeneme++;
                throw new IsKuraliHatasi($"Kullanıcı adı veya parola hatalı. (Kalan deneme: {AzamiHataliDeneme - hataliDeneme})");
            }

            hataliDeneme = 0;
            AktifPersonel = personel;
            return personel;
        }

        public void ParolaDegistir(string eskiParola, string yeniParola)
        {
            if (AktifPersonel == null)
                throw new IsKuraliHatasi("Önce giriş yapılmalıdır.");
            if (!ParolaYardimcisi.Dogrula(eskiParola, AktifPersonel.ParolaOzeti, AktifPersonel.ParolaTuzu))
                throw new IsKuraliHatasi("Mevcut parola hatalı.");
            if (yeniParola.Length < 6)
                throw new IsKuraliHatasi("Yeni parola en az 6 karakter olmalıdır.");

            (AktifPersonel.ParolaOzeti, AktifPersonel.ParolaTuzu) = ParolaYardimcisi.Ozetle(yeniParola);
            personeller.Guncelle(AktifPersonel);
        }

        public void CikisYap() => AktifPersonel = null;
    }
}

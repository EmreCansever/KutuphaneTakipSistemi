using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.Entities.Varliklar
{
    /// <summary>
    /// Üye ve personelin ortak özelliklerini taşıyan soyut temel sınıf (kalıtım).
    /// Ad ve soyad atanırken doğrulanır ve düzeltilir (kapsülleme).
    /// </summary>
    public abstract class Kisi : BaseEntity
    {
        private string ad = "";
        private string soyad = "";

        public string Ad
        {
            get => ad;
            set => ad = MetinDuzelt(value, nameof(Ad));
        }

        public string Soyad
        {
            get => soyad;
            set => soyad = MetinDuzelt(value, nameof(Soyad));
        }

        public string? Telefon { get; set; }
        public string? Eposta { get; set; }

        public string AdSoyad => $"{Ad} {Soyad}";

        /// <summary>Kişinin sistemdeki rolünü açıklayan metin; alt sınıflar kendine göre doldurur (çok biçimlilik).</summary>
        public abstract string RolAciklamasi { get; }

        public override string ToString() => AdSoyad;

        private static string MetinDuzelt(string? deger, string alan)
        {
            string temiz = (deger ?? "").Trim();
            if (temiz.Length > 50)
                throw new ArgumentException($"{alan} en fazla 50 karakter olabilir.");
            return temiz;
        }
    }
}

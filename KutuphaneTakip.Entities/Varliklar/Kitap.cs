using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.Entities.Varliklar
{
    /// <summary>Kütüphanedeki bir kitap başlığı ve o başlığa ait kopya (stok) bilgisi.</summary>
    public class Kitap : BaseEntity
    {
        private int stokAdedi;

        public string Isbn { get; set; } = "";
        public string Ad { get; set; } = "";
        public int? YayinYili { get; set; }
        public int? SayfaSayisi { get; set; }
        public string? RafNo { get; set; }
        public string? Ozet { get; set; }

        /// <summary>Kütüphanedeki toplam kopya sayısı; negatif olamaz.</summary>
        public int StokAdedi
        {
            get => stokAdedi;
            set
            {
                if (value < 0)
                    throw new ArgumentOutOfRangeException(nameof(StokAdedi), "Stok adedi negatif olamaz.");
                stokAdedi = value;
            }
        }

        public int KategoriId { get; set; }
        public Kategori? Kategori { get; set; }

        public int YazarId { get; set; }
        public Yazar? Yazar { get; set; }

        public int? YayineviId { get; set; }
        public Yayinevi? Yayinevi { get; set; }

        public ICollection<Odunc> Oduncler { get; set; } = new List<Odunc>();

        /// <summary>Şu an ödünçte olan kopya sayısı (iade edilmemiş kayıtlar).</summary>
        public int OduncteOlanAdet => Oduncler.Count(o => o.IadeTarihi == null);

        /// <summary>Rafta, ödünç verilebilir kopya sayısı.</summary>
        public int MevcutAdet => Math.Max(0, StokAdedi - OduncteOlanAdet);

        public override string ToString() => $"{Ad} ({Yazar?.AdSoyad})";
    }
}

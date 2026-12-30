using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.Entities.Varliklar
{
    public class Kitap : BaseEntity
    {
        private int stokAdedi;

        public string Isbn { get; set; } = "";
        public string Ad { get; set; } = "";
        public int? YayinYili { get; set; }
        public int? SayfaSayisi { get; set; }
        public string? RafNo { get; set; }
        public string? Ozet { get; set; }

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

        public int OduncteOlanAdet => Oduncler.Count(o => o.IadeTarihi == null);

        public int MevcutAdet => Math.Max(0, StokAdedi - OduncteOlanAdet);

        public override string ToString() => $"{Ad} ({Yazar?.AdSoyad})";
    }
}

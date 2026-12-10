using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.Entities.Varliklar
{
    public class Yazar : BaseEntity
    {
        public string Ad { get; set; } = "";
        public string Soyad { get; set; } = "";
        public string? Ulke { get; set; }
        public int? DogumYili { get; set; }

        public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();

        public string AdSoyad => $"{Ad} {Soyad}".Trim();

        public override string ToString() => AdSoyad;
    }
}

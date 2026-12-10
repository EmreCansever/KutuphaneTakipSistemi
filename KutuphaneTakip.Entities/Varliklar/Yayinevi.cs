using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.Entities.Varliklar
{
    public class Yayinevi : BaseEntity
    {
        public string Ad { get; set; } = "";
        public string? Sehir { get; set; }

        public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();

        public override string ToString() => Ad;
    }
}

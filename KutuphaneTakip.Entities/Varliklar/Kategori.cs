using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.Entities.Varliklar
{
    public class Kategori : BaseEntity
    {
        public string Ad { get; set; } = "";
        public string? Aciklama { get; set; }

        public ICollection<Kitap> Kitaplar { get; set; } = new List<Kitap>();

        public override string ToString() => Ad;
    }
}

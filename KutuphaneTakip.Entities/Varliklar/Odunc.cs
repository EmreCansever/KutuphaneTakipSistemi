using KutuphaneTakip.Entities.Enumlar;
using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.Entities.Varliklar
{
    public class Odunc : BaseEntity
    {
        public int KitapId { get; set; }
        public Kitap? Kitap { get; set; }

        public int UyeId { get; set; }
        public Uye? Uye { get; set; }

        public int? PersonelId { get; set; }
        public Personel? Personel { get; set; }

        public DateTime VerilisTarihi { get; set; } = DateTime.Today;
        public DateTime SonTeslimTarihi { get; set; }
        public DateTime? IadeTarihi { get; set; }

        public decimal Ceza { get; set; }

        public string? Not { get; set; }

        public bool IadeEdildiMi => IadeTarihi != null;

        public int GecikmeGunu(DateTime bugun)
        {
            DateTime karsilastirma = (IadeTarihi ?? bugun).Date;
            int gun = (karsilastirma - SonTeslimTarihi.Date).Days;
            return Math.Max(0, gun);
        }

        public OduncDurumu Durum(DateTime bugun)
        {
            if (IadeTarihi != null)
                return GecikmeGunu(bugun) > 0 ? OduncDurumu.GecIadeEdildi : OduncDurumu.IadeEdildi;
            return bugun.Date > SonTeslimTarihi.Date ? OduncDurumu.Gecikmis : OduncDurumu.Oduncte;
        }
    }
}

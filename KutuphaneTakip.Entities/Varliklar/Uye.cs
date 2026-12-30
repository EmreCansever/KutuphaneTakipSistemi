using KutuphaneTakip.Entities.Enumlar;

namespace KutuphaneTakip.Entities.Varliklar
{
    public class Uye : Kisi
    {
        public string UyeNo { get; set; } = "";

        public UyelikTuru UyelikTuru { get; set; } = UyelikTuru.Standart;

        public DateTime UyelikBaslangic { get; set; } = DateTime.Today;

        public bool AktifMi { get; set; } = true;

        public ICollection<Odunc> Oduncler { get; set; } = new List<Odunc>();

        public override string RolAciklamasi => UyelikTuru switch
        {
            UyelikTuru.Ogrenci => "Öğrenci Üye",
            UyelikTuru.Akademisyen => "Akademisyen Üye",
            _ => "Standart Üye"
        };
    }
}

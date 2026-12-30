using KutuphaneTakip.Entities.Enumlar;

namespace KutuphaneTakip.Entities.Varliklar
{
    public class Personel : Kisi
    {
        public string KullaniciAdi { get; set; } = "";

        public string ParolaOzeti { get; set; } = "";
        public string ParolaTuzu { get; set; } = "";

        public PersonelRolu Rol { get; set; } = PersonelRolu.Gorevli;

        public ICollection<Odunc> VerdigiOduncler { get; set; } = new List<Odunc>();

        public override string RolAciklamasi => Rol == PersonelRolu.Yonetici ? "Yönetici" : "Görevli";
    }
}

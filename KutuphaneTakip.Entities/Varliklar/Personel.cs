using KutuphaneTakip.Entities.Enumlar;

namespace KutuphaneTakip.Entities.Varliklar
{
    /// <summary>Sisteme giriş yapıp işlem yapan kütüphane görevlisi.</summary>
    public class Personel : Kisi
    {
        public string KullaniciAdi { get; set; } = "";

        /// <summary>Parola düz metin olarak saklanmaz; PBKDF2 özeti ve tuzu saklanır.</summary>
        public string ParolaOzeti { get; set; } = "";
        public string ParolaTuzu { get; set; } = "";

        public PersonelRolu Rol { get; set; } = PersonelRolu.Gorevli;

        public ICollection<Odunc> VerdigiOduncler { get; set; } = new List<Odunc>();

        public override string RolAciklamasi => Rol == PersonelRolu.Yonetici ? "Yönetici" : "Görevli";
    }
}

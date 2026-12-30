using KutuphaneTakip.Entities.Enumlar;

namespace KutuphaneTakip.Business.Modeller
{
    public record KitapListeOgesi(
        int Id, string Isbn, string Ad, string Yazar, string Kategori, string? Yayinevi,
        int? YayinYili, int? SayfaSayisi, string? RafNo, int Stok, int Mevcut, int ToplamOdunc);

    public record UyeListeOgesi(
        int Id, string UyeNo, string AdSoyad, UyelikTuru UyelikTuru, string UyelikTuruMetni,
        string? Telefon, string? Eposta, DateTime UyelikBaslangic, bool AktifMi,
        int ElindekiKitap, int GecikmisKitap, int ToplamOdunc, decimal ToplamCeza);

    public record OduncListeOgesi(
        int Id, string KitapAdi, string Yazar, string UyeNo, string UyeAdSoyad, string UyelikTuru,
        DateTime VerilisTarihi, DateTime SonTeslimTarihi, DateTime? IadeTarihi,
        OduncDurumu Durum, string DurumMetni, int GecikmeGunu, decimal Ceza, string? Personel);

    public record OzetBilgi(
        int KitapBasligi, int ToplamKopya, int OduncteOlan, int GecikmisOdunc,
        int AktifUye, int BuAyVerilen, decimal BuAyCeza);

    public record AdDeger(string Ad, double Deger);
}

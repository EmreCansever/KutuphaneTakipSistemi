using KutuphaneTakip.Business.Dogrulama;
using KutuphaneTakip.Business.Hatalar;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.DataAccess.Depolar;
using KutuphaneTakip.Entities.Enumlar;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Servisler
{
    /// <summary>Üye işlemleri: listeleme, ekleme (otomatik üye no), güncelleme, silme/pasifleştirme.</summary>
    public class UyeServisi
    {
        private readonly IRepository<Uye> uyeler;
        private readonly IDogrulayici<Uye> dogrulayici;

        public UyeServisi(IRepository<Uye> uyeler, IDogrulayici<Uye> dogrulayici)
        {
            this.uyeler = uyeler;
            this.dogrulayici = dogrulayici;
        }

        public List<UyeListeOgesi> Listele(bool pasiflerDahil = true)
        {
            DateTime bugun = DateTime.Today;
            return uyeler.TumunuGetir()
                .Where(u => pasiflerDahil || u.AktifMi)
                .OrderBy(u => u.UyeNo)
                .Select(u => new UyeListeOgesi(
                    u.Id, u.UyeNo, u.AdSoyad, u.UyelikTuru, u.RolAciklamasi, u.Telefon, u.Eposta, u.UyelikBaslangic, u.AktifMi,
                    u.Oduncler.Count(o => o.IadeTarihi == null),
                    u.Oduncler.Count(o => o.Durum(bugun) == OduncDurumu.Gecikmis),
                    u.Oduncler.Count,
                    u.Oduncler.Sum(o => o.Ceza)))
                .ToList();
        }

        public List<Uye> AktifUyeler() => uyeler.Bul(u => u.AktifMi).OrderBy(u => u.Ad).ThenBy(u => u.Soyad).ToList();

        public Uye? Getir(int id) => uyeler.IdIleGetir(id);

        public string SonrakiUyeNo()
        {
            int enBuyuk = uyeler.TumunuGetir()
                .Select(u => int.TryParse(u.UyeNo.TrimStart('U'), out int n) ? n : 0)
                .DefaultIfEmpty(0)
                .Max();
            return $"U{enBuyuk + 1:0000}";
        }

        public void Ekle(Uye uye)
        {
            Duzelt(uye);
            if (string.IsNullOrWhiteSpace(uye.UyeNo))
                uye.UyeNo = SonrakiUyeNo();
            dogrulayici.DogrulaVeFirlat(uye);
            if (uyeler.VarMi(u => u.UyeNo == uye.UyeNo))
                throw new IsKuraliHatasi($"{uye.UyeNo} numaralı bir üye zaten var.");
            uyeler.Ekle(uye);
        }

        public void Guncelle(Uye uye)
        {
            Duzelt(uye);
            dogrulayici.DogrulaVeFirlat(uye);
            if (!uye.AktifMi && uye.Oduncler.Any(o => o.IadeTarihi == null))
                throw new IsKuraliHatasi("Elinde iade edilmemiş kitap bulunan üye pasif yapılamaz.");
            uyeler.Guncelle(uye);
        }

        /// <summary>Düzenleme penceresi iptal edildiğinde nesnedeki kaydedilmemiş değişiklikleri geri alır.</summary>
        public void GeriAl(Uye uye) => uyeler.DegisiklikleriGeriAl(uye);

        /// <summary>
        /// Ödünç geçmişi olmayan üye silinir; geçmişi olan üye silinmez, pasif yapılır (kayıtlar korunur).
        /// </summary>
        /// <returns>true: silindi, false: pasifleştirildi.</returns>
        public bool SilVeyaPasiflestir(int id)
        {
            Uye uye = uyeler.IdIleGetir(id) ?? throw new IsKuraliHatasi("Üye bulunamadı.");
            if (uye.Oduncler.Any(o => o.IadeTarihi == null))
                throw new IsKuraliHatasi("Üyenin iade etmediği kitaplar var; önce iade alınmalıdır.");
            if (uye.Oduncler.Count == 0)
            {
                uyeler.Sil(uye);
                return true;
            }
            uye.AktifMi = false;
            uyeler.Guncelle(uye);
            return false;
        }

        private static void Duzelt(Uye u)
        {
            u.Eposta = string.IsNullOrWhiteSpace(u.Eposta) ? null : u.Eposta.Trim().ToLowerInvariant();
            u.Telefon = string.IsNullOrWhiteSpace(u.Telefon) ? null : UyeDogrulayici.TelefonuSadelestir(u.Telefon);
        }
    }
}

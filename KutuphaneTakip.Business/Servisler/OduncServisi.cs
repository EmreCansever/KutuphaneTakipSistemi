using KutuphaneTakip.Business.Hatalar;
using KutuphaneTakip.Business.Modeller;
using KutuphaneTakip.Business.Politikalar;
using KutuphaneTakip.DataAccess.Depolar;
using KutuphaneTakip.Entities.Enumlar;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.Business.Servisler
{
    /// <summary>Ödünç verme, iade alma ve süre uzatma işlemleri; tüm kurallar üyenin politikasına göre uygulanır.</summary>
    public class OduncServisi
    {
        private readonly OduncRepository oduncler;
        private readonly IRepository<Kitap> kitaplar;
        private readonly IRepository<Uye> uyeler;
        private readonly Func<DateTime> saat;

        public OduncServisi(OduncRepository oduncler, IRepository<Kitap> kitaplar, IRepository<Uye> uyeler, Func<DateTime>? saat = null)
        {
            this.oduncler = oduncler;
            this.kitaplar = kitaplar;
            this.uyeler = uyeler;
            this.saat = saat ?? (() => DateTime.Today);
        }

        private DateTime Bugun => saat().Date;

        public List<OduncListeOgesi> Listele(bool sadeceAktifler)
        {
            List<Odunc> liste = sadeceAktifler ? oduncler.AktifOduncler() : oduncler.TumunuGetir();
            return liste.OrderByDescending(o => o.IadeTarihi == null).ThenByDescending(o => o.VerilisTarihi)
                .Select(ListeOgesi).ToList();
        }

        public List<OduncListeOgesi> Gecikmisler() =>
            oduncler.AktifOduncler().Where(o => o.Durum(Bugun) == OduncDurumu.Gecikmis).Select(ListeOgesi).ToList();

        public List<OduncListeOgesi> UyeGecmisi(int uyeId) => oduncler.UyeninOduncleri(uyeId).Select(ListeOgesi).ToList();

        public Odunc? Getir(int id) => oduncler.IdIleGetir(id);

        /// <summary>Tüm ödünç kayıtları (kitap, kategori ve üye bilgisiyle) — yapay zekâ modellerinin eğitim verisi.</summary>
        public List<Odunc> TumKayitlar() => oduncler.TumunuGetir();

        /// <summary>Henüz iade edilmemiş ödünç kayıtları (risk tahmini için).</summary>
        public List<Odunc> AktifKayitlar() => oduncler.AktifOduncler();

        /// <summary>Ödünç vermeden önce kuralları kontrol eder; sorun yoksa boş liste döner (arayüz uyarı göstermek için kullanır).</summary>
        public List<string> OduncVerilebilirMi(int kitapId, int uyeId)
        {
            var sorunlar = new List<string>();
            Uye? uye = uyeler.IdIleGetir(uyeId);
            Kitap? kitap = kitaplar.IdIleGetir(kitapId);
            if (uye == null) { sorunlar.Add("Üye bulunamadı."); return sorunlar; }
            if (kitap == null) { sorunlar.Add("Kitap bulunamadı."); return sorunlar; }

            IOduncPolitikasi politika = OduncPolitikasiFabrikasi.Getir(uye.UyelikTuru);
            List<Odunc> elindekiler = uye.Oduncler.Where(o => o.IadeTarihi == null).ToList();

            if (!uye.AktifMi)
                sorunlar.Add("Üyelik pasif durumda.");
            if (elindekiler.Any(o => o.SonTeslimTarihi.Date < Bugun))
                sorunlar.Add("Üyenin teslim tarihi geçmiş kitabı var; önce iade etmesi gerekir.");
            if (elindekiler.Count >= politika.AzamiKitapSayisi)
                sorunlar.Add($"{politika.Ad} üyeler aynı anda en fazla {politika.AzamiKitapSayisi} kitap alabilir (şu an: {elindekiler.Count}).");
            if (elindekiler.Any(o => o.KitapId == kitapId))
                sorunlar.Add("Üye bu kitabın bir kopyasını zaten ödünç almış.");
            if (kitap.MevcutAdet <= 0)
                sorunlar.Add("Kitabın rafta mevcut kopyası yok.");
            return sorunlar;
        }

        public Odunc OduncVer(int kitapId, int uyeId, int? personelId, string? not = null)
        {
            List<string> sorunlar = OduncVerilebilirMi(kitapId, uyeId);
            if (sorunlar.Count > 0)
                throw new IsKuraliHatasi("Ödünç verilemez:\n• " + string.Join("\n• ", sorunlar));

            Uye uye = uyeler.IdIleGetir(uyeId)!;
            IOduncPolitikasi politika = OduncPolitikasiFabrikasi.Getir(uye.UyelikTuru);
            var odunc = new Odunc
            {
                KitapId = kitapId,
                UyeId = uyeId,
                PersonelId = personelId,
                VerilisTarihi = Bugun,
                SonTeslimTarihi = Bugun.AddDays(politika.OduncGunSayisi),
                Not = string.IsNullOrWhiteSpace(not) ? null : not.Trim()
            };
            oduncler.Ekle(odunc);
            return odunc;
        }

        /// <summary>Kitabı iade alır, gecikme varsa politikaya göre cezayı hesaplayıp kaydeder.</summary>
        public decimal IadeAl(int oduncId)
        {
            Odunc odunc = oduncler.IdIleGetir(oduncId) ?? throw new IsKuraliHatasi("Ödünç kaydı bulunamadı.");
            if (odunc.IadeTarihi != null)
                throw new IsKuraliHatasi("Bu kitap zaten iade alınmış.");

            odunc.IadeTarihi = Bugun;
            odunc.Ceza = TahminiCeza(odunc);
            oduncler.Guncelle(odunc);
            return odunc.Ceza;
        }

        /// <summary>Gecikmemiş bir ödüncün süresini politikadaki gün sayısının yarısı kadar bir kez uzatır.</summary>
        public DateTime SureUzat(int oduncId)
        {
            Odunc odunc = oduncler.IdIleGetir(oduncId) ?? throw new IsKuraliHatasi("Ödünç kaydı bulunamadı.");
            if (odunc.IadeTarihi != null)
                throw new IsKuraliHatasi("İade edilmiş bir ödünç uzatılamaz.");
            if (odunc.Durum(Bugun) == OduncDurumu.Gecikmis)
                throw new IsKuraliHatasi("Gecikmiş ödünç kayıtları uzatılamaz; önce iade alınmalıdır.");
            if (odunc.Not?.Contains("[Uzatıldı]") == true)
                throw new IsKuraliHatasi("Bu ödünç kaydı daha önce uzatılmış; yalnızca bir kez uzatılabilir.");

            IOduncPolitikasi politika = OduncPolitikasiFabrikasi.Getir(odunc.Uye!.UyelikTuru);
            odunc.SonTeslimTarihi = odunc.SonTeslimTarihi.AddDays(Math.Max(1, politika.OduncGunSayisi / 2));
            odunc.Not = ((odunc.Not ?? "") + " [Uzatıldı]").Trim();
            oduncler.Guncelle(odunc);
            return odunc.SonTeslimTarihi;
        }

        public decimal TahminiCeza(Odunc odunc)
        {
            if (odunc.Uye == null)
                return 0m;
            return OduncPolitikasiFabrikasi.Getir(odunc.Uye.UyelikTuru).CezaHesapla(odunc.GecikmeGunu(Bugun));
        }

        private OduncListeOgesi ListeOgesi(Odunc o)
        {
            OduncDurumu durum = o.Durum(Bugun);
            return new OduncListeOgesi(
                o.Id, o.Kitap?.Ad ?? "", o.Kitap?.Yazar?.AdSoyad ?? "", o.Uye?.UyeNo ?? "", o.Uye?.AdSoyad ?? "",
                o.Uye?.RolAciklamasi ?? "", o.VerilisTarihi, o.SonTeslimTarihi, o.IadeTarihi,
                durum, DurumMetni(durum), o.GecikmeGunu(Bugun),
                o.IadeTarihi == null ? TahminiCeza(o) : o.Ceza,
                o.Personel?.AdSoyad);
        }

        public static string DurumMetni(OduncDurumu d) => d switch
        {
            OduncDurumu.Oduncte => "Ödünçte",
            OduncDurumu.Gecikmis => "Gecikmiş",
            OduncDurumu.IadeEdildi => "İade edildi",
            OduncDurumu.GecIadeEdildi => "Geç iade edildi",
            _ => d.ToString()
        };
    }
}

using DevExpress.XtraSplashScreen;
using KutuphaneTakip.AI;
using KutuphaneTakip.AI.Modeller;
using KutuphaneTakip.Business;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.UI.YapayZeka
{
    /// <summary>Aktif bir ödüncün risk tahminiyle birlikte ızgarada gösterilen satırı.</summary>
    public record RiskSatiri(int OduncId, string KitapAdi, string UyeNo, string UyeAdSoyad, string Uyelik,
        DateTime SonTeslimTarihi, int KalanGun, double RiskYuzdesi, string RiskSeviyesi, string Aciklama);

    /// <summary>
    /// İki ML.NET modelini (öneri ve gecikme riski) uygulama boyunca tek yerden yönetir:
    /// diskte kayıtlı model varsa yükler, yoksa ödünç geçmişinden eğitir.
    /// Modeller IYapayZekaModeli arayüzü üzerinden birlikte ele alınır.
    /// </summary>
    public sealed class YapayZekaYoneticisi
    {
        private static YapayZekaYoneticisi? ornek;
        public static YapayZekaYoneticisi Ornek => ornek ??= new YapayZekaYoneticisi();

        public KitapOneriMotoru Oneri { get; } = new();
        public GecikmeRiskTahmincisi Risk { get; } = new();

        private IEnumerable<IYapayZekaModeli> Modeller => new IYapayZekaModeli[] { Oneri, Risk };

        public bool HazirMi => Modeller.All(m => m.HazirMi);

        private YapayZekaYoneticisi() { }

        /// <summary>Modeller hazır değilse önce diskten yüklemeyi, olmazsa eğitmeyi dener.</summary>
        public void Hazirla(KutuphaneUygulamasi uygulama)
        {
            if (HazirMi)
                return;
            bool eksik = Modeller.Where(m => !m.HazirMi).Select(m => m.DiskteVarsaYukle()).ToList().Contains(false);
            if (eksik)
                Egit(uygulama);
        }

        /// <summary>Tüm modelleri güncel ödünç geçmişiyle yeniden eğitir ve ölçütleri döndürür.</summary>
        public List<ModelOlcutleri> Egit(KutuphaneUygulamasi uygulama)
        {
            SplashScreenManager.ShowDefaultWaitForm("Yapay Zekâ", "Modeller ödünç geçmişiyle eğitiliyor...");
            try
            {
                List<Odunc> gecmis = uygulama.Oduncler.TumKayitlar();
                return Modeller.Select(m => m.Egit(gecmis)).ToList();
            }
            finally
            {
                SplashScreenManager.CloseDefaultWaitForm();
            }
        }

        public List<KitapOnerisi> Onerilerini(KutuphaneUygulamasi uygulama, int uyeId, int adet = 8)
        {
            Uye uye = uygulama.Uyeler.Getir(uyeId) ?? throw new InvalidOperationException("Üye bulunamadı.");
            return Oneri.Oner(uye, uygulama.Kitaplar.OduncVerilebilirler(), uygulama.Oduncler.TumKayitlar(), adet);
        }

        /// <summary>İade edilmemiş tüm ödünçler için risk tahmini (en riskli en üstte).</summary>
        public List<RiskSatiri> RiskListesi(KutuphaneUygulamasi uygulama)
        {
            List<Odunc> tumu = uygulama.Oduncler.TumKayitlar();
            var uyeGecmisleri = tumu.GroupBy(o => o.UyeId).ToDictionary(g => g.Key, g => (IReadOnlyList<Odunc>)g.ToList());
            return tumu.Where(o => o.IadeTarihi == null)
                .Select(o => Satir(o, uyeGecmisleri.GetValueOrDefault(o.UyeId) ?? Array.Empty<Odunc>()))
                .OrderByDescending(r => r.RiskYuzdesi)
                .ToList();
        }

        /// <summary>Tek bir ödünç için risk (ödünç verme sonrasında bilgi amaçlı gösterilir).</summary>
        public RiskSatiri? RiskTahmini(KutuphaneUygulamasi uygulama, int oduncId)
        {
            if (!Risk.HazirMi)
                return null;
            List<Odunc> tumu = uygulama.Oduncler.TumKayitlar();
            Odunc? odunc = tumu.FirstOrDefault(o => o.Id == oduncId);
            return odunc == null ? null : Satir(odunc, tumu.Where(o => o.UyeId == odunc.UyeId).ToList());
        }

        private RiskSatiri Satir(Odunc o, IReadOnlyList<Odunc> uyeGecmisi)
        {
            GecikmeRiski r = Risk.Tahmin(o, uyeGecmisi);
            int kalanGun = (int)(o.SonTeslimTarihi.Date - DateTime.Today).TotalDays;
            // Teslim tarihi geçmişse tahmin değil gerçek durum gösterilir
            string seviye = kalanGun < 0 ? "Gecikti" : r.RiskSeviyesi;
            return new RiskSatiri(o.Id, o.Kitap?.Ad ?? "", o.Uye?.UyeNo ?? "", o.Uye?.AdSoyad ?? "", o.Uye?.RolAciklamasi ?? "",
                o.SonTeslimTarihi, kalanGun, Math.Round(r.Olasilik * 100, 1), seviye, r.Aciklama);
        }
    }
}

using KutuphaneTakip.AI.Modeller;
using KutuphaneTakip.Entities.Varliklar;
using Microsoft.ML;
using Microsoft.ML.Trainers;

namespace KutuphaneTakip.AI
{
    /// <summary>
    /// Ödünç geçmişinden "benzer okuyucular" ilişkisini öğrenen öneri motoru.
    /// ML.NET Matrix Factorization (one-class / örtük geri bildirim) kullanır: bir üyenin okuduğu kitaplar 1,
    /// diğerleri bilinmiyor kabul edilir. Geçmişi çok az olan üyelere popülerlik tabanlı öneri yapılır.
    /// </summary>
    public class KitapOneriMotoru : ModelTemeli
    {
        private const int DegerlendirmeListesiBoyu = 10;
        private PredictionEngine<UyeKitapEtkilesimi, OneriSkoru>? motor;

        public override string Ad => "Kitap Önerisi (Matrix Factorization)";
        protected override string DosyaAdi => "kitap_oneri_modeli.zip";

        public override ModelOlcutleri Egit(IReadOnlyList<Odunc> oduncGecmisi)
        {
            List<UyeKitapEtkilesimi> tumu = Etkilesimler(oduncGecmisi);
            if (tumu.Count < 30)
                throw new InvalidOperationException("Öneri modelini eğitmek için en az 30 ödünç kaydı gerekir.");

            // Değerlendirme: her üyenin en son okuduğu kitap ayrılır, model kalanlarla eğitilip
            // bu kitabın ilk 10 öneri arasında çıkıp çıkmadığına bakılır (Hit Rate@10).
            var sonOkunanlar = oduncGecmisi
                .GroupBy(o => o.UyeId)
                .Where(g => g.Select(o => o.KitapId).Distinct().Count() >= 3)
                .Select(g => g.OrderByDescending(o => o.VerilisTarihi).First())
                .ToDictionary(o => o.UyeId, o => o.KitapId);
            var egitimKumesi = tumu.Where(e => !(sonOkunanlar.TryGetValue((int)e.UyeId, out int k) && k == e.KitapId)).ToList();

            Egit(egitimKumesi);
            var kitapIdleri = tumu.Select(e => (int)e.KitapId).Distinct().ToList();
            var populerlik = tumu.GroupBy(e => (int)e.KitapId).ToDictionary(g => g.Key, g => g.Count());
            int isabet = 0, populerIsabet = 0;
            foreach (var (uyeId, hedefKitap) in sonOkunanlar)
            {
                var okunan = egitimKumesi.Where(e => e.UyeId == uyeId).Select(e => (int)e.KitapId).ToHashSet();
                var adaylar = kitapIdleri.Where(k => !okunan.Contains(k)).ToList();
                if (adaylar.OrderByDescending(k => Puanla(uyeId, k)).Take(DegerlendirmeListesiBoyu).Contains(hedefKitap))
                    isabet++;
                if (adaylar.OrderByDescending(k => populerlik.GetValueOrDefault(k)).Take(DegerlendirmeListesiBoyu).Contains(hedefKitap))
                    populerIsabet++;
            }

            // Son model tüm verilerle eğitilir
            Egit(tumu);
            Kaydet();

            int testSayisi = Math.Max(1, sonOkunanlar.Count);
            SonOlcutler = new ModelOlcutleri(Ad, egitimKumesi.Count, sonOkunanlar.Count,
                new Dictionary<string, double>
                {
                    ["HitRate@10"] = (double)isabet / testSayisi,
                    ["HitRate@10 (sadece popülerlik)"] = (double)populerIsabet / testSayisi
                }, DateTime.Now);
            return SonOlcutler;
        }

        private void Egit(List<UyeKitapEtkilesimi> veri)
        {
            IDataView egitimVerisi = Ml.Data.LoadFromEnumerable(veri);
            var secenekler = new MatrixFactorizationTrainer.Options
            {
                MatrixColumnIndexColumnName = nameof(UyeKitapEtkilesimi.UyeId),
                MatrixRowIndexColumnName = nameof(UyeKitapEtkilesimi.KitapId),
                LabelColumnName = nameof(UyeKitapEtkilesimi.Label),
                LossFunction = MatrixFactorizationTrainer.LossFunctionType.SquareLossOneClass,
                Alpha = 0.01,
                Lambda = 0.025,
                C = 0.00001,
                ApproximationRank = 16,
                NumberOfIterations = 60,
                Quiet = true
            };
            Model = Ml.Recommendation().Trainers.MatrixFactorization(secenekler).Fit(egitimVerisi);
            Sema = egitimVerisi.Schema;
            ModelHazir();
        }

        protected override void ModelHazir()
        {
            motor?.Dispose();
            motor = Ml.Model.CreatePredictionEngine<UyeKitapEtkilesimi, OneriSkoru>(Model!);
        }

        private float Puanla(int uyeId, int kitapId)
        {
            if (motor == null)
                return 0f;
            float skor = motor.Predict(new UyeKitapEtkilesimi { UyeId = (uint)uyeId, KitapId = (uint)kitapId }).Score;
            return float.IsNaN(skor) ? 0f : skor;
        }

        /// <summary>Üyenin henüz okumadığı ve rafta bulunan kitaplar arasından en uygun olanları önerir.</summary>
        public List<KitapOnerisi> Oner(Uye uye, IReadOnlyList<Kitap> kitaplar, IReadOnlyList<Odunc> oduncGecmisi, int adet = 5)
        {
            var uyeninOduncleri = oduncGecmisi.Where(o => o.UyeId == uye.Id).ToList();
            var okunanlar = uyeninOduncleri.Select(o => o.KitapId).ToHashSet();
            var favoriKategoriler = uyeninOduncleri
                .GroupBy(o => o.Kitap?.Kategori?.Ad ?? "")
                .OrderByDescending(g => g.Count())
                .Take(2)
                .Select(g => g.Key)
                .ToList();
            var populerlik = oduncGecmisi.GroupBy(o => o.KitapId).ToDictionary(g => g.Key, g => g.Count());
            float azamiPopulerlik = Math.Max(1, populerlik.Values.DefaultIfEmpty(1).Max());

            var adaylar = kitaplar.Where(k => !okunanlar.Contains(k.Id) && k.MevcutAdet > 0).ToList();
            bool sogukBaslangic = !HazirMi || okunanlar.Count < 2;

            return adaylar
                .Select(k =>
                {
                    float puan = sogukBaslangic
                        ? populerlik.GetValueOrDefault(k.Id) / azamiPopulerlik
                        : Puanla(uye.Id, k.Id);
                    string kategori = k.Kategori?.Ad ?? "";
                    string neden = sogukBaslangic
                        ? "Kütüphanede en çok okunan kitaplardan (yeni üye: popülerlik önerisi)"
                        : favoriKategoriler.Contains(kategori)
                            ? $"Sık okuduğunuz \"{kategori}\" kategorisinde; benzer okuyucular tarafından seçildi"
                            : "Sizinle benzer kitapları okuyan üyeler bu kitabı da okudu";
                    return new KitapOnerisi(k.Id, k.Ad, k.Yazar?.AdSoyad ?? "", kategori, puan, neden);
                })
                .OrderByDescending(o => o.Puan)
                .Take(adet)
                .ToList();
        }

        private static List<UyeKitapEtkilesimi> Etkilesimler(IEnumerable<Odunc> oduncler) =>
            oduncler
                .Select(o => (o.UyeId, o.KitapId))
                .Distinct()
                .Select(x => new UyeKitapEtkilesimi { UyeId = (uint)x.UyeId, KitapId = (uint)x.KitapId, Label = 1f })
                .ToList();
    }
}

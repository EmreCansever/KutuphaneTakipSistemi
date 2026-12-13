using KutuphaneTakip.AI.Modeller;
using KutuphaneTakip.Entities.Varliklar;
using Microsoft.ML;

namespace KutuphaneTakip.AI
{
    /// <summary>
    /// Bir ödünç kaydının geç iade edilme olasılığını tahmin eden ikili sınıflandırma modeli (ML.NET FastTree).
    /// Özellikler: üyelik türü, kategori, sayfa sayısı, ödünç süresi, ay, üyenin geçmiş ödünç sayısı ve gecikme oranı.
    /// Üyenin geçmişi yalnızca ilgili ödünçten ÖNCEKİ kayıtlardan hesaplanır (geleceği görme / veri sızıntısı olmaz).
    /// </summary>
    public class GecikmeRiskTahmincisi : ModelTemeli
    {
        private PredictionEngine<GecikmeGirdisi, GecikmeTahmini>? motor;

        public override string Ad => "Gecikme Riski (FastTree ikili sınıflandırma)";
        protected override string DosyaAdi => "gecikme_risk_modeli.zip";

        public override ModelOlcutleri Egit(IReadOnlyList<Odunc> oduncGecmisi)
        {
            List<GecikmeGirdisi> veri = EgitimVerisi(oduncGecmisi);
            if (veri.Count < 50)
                throw new InvalidOperationException("Gecikme modelini eğitmek için en az 50 iade edilmiş ödünç kaydı gerekir.");

            IDataView tumu = Ml.Data.LoadFromEnumerable(veri);
            DataOperationsCatalog.TrainTestData bolme = Ml.Data.TrainTestSplit(tumu, testFraction: 0.2, seed: 219);

            var pipeline = Ml.Transforms.Categorical.OneHotEncoding(new[]
                {
                    new InputOutputColumnPair("UyelikTuruKod", nameof(GecikmeGirdisi.UyelikTuru)),
                    new InputOutputColumnPair("KategoriKod", nameof(GecikmeGirdisi.Kategori))
                })
                .Append(Ml.Transforms.Concatenate("Features", "UyelikTuruKod", "KategoriKod",
                    nameof(GecikmeGirdisi.SayfaSayisi), nameof(GecikmeGirdisi.OduncGunSayisi), nameof(GecikmeGirdisi.VerilisAyi),
                    nameof(GecikmeGirdisi.UyeGecmisOdunc), nameof(GecikmeGirdisi.UyeGecikmeOrani)))
                .Append(Ml.BinaryClassification.Trainers.FastTree(
                    labelColumnName: nameof(GecikmeGirdisi.Label), featureColumnName: "Features",
                    numberOfLeaves: 12, numberOfTrees: 120, minimumExampleCountPerLeaf: 8, learningRate: 0.1));

            // 1) %80 ile eğit, ayrılmış %20 üzerinde ölç
            ITransformer degerlendirmeModeli = pipeline.Fit(bolme.TrainSet);
            var olcum = Ml.BinaryClassification.Evaluate(degerlendirmeModeli.Transform(bolme.TestSet), labelColumnName: nameof(GecikmeGirdisi.Label));
            // Bölünmüş veri görünümü satır sayısını önceden bilmez; etiket sütunu sayılarak bulunur
            int testSayisi = Ml.Data.CreateEnumerable<GecikmeGirdisi>(bolme.TestSet, reuseRowObject: true).Count();

            // 2) Son modeli tüm verilerle eğit ve kaydet
            Model = pipeline.Fit(tumu);
            Sema = tumu.Schema;
            ModelHazir();
            Kaydet();

            SonOlcutler = new ModelOlcutleri(Ad, veri.Count - testSayisi, testSayisi,
                new Dictionary<string, double>
                {
                    ["AUC"] = olcum.AreaUnderRocCurve,
                    ["Doğruluk"] = olcum.Accuracy,
                    ["F1"] = olcum.F1Score,
                    ["Gecikenleri yakalama (recall)"] = olcum.PositiveRecall
                }, DateTime.Now);
            return SonOlcutler;
        }

        protected override void ModelHazir()
        {
            motor?.Dispose();
            motor = Ml.Model.CreatePredictionEngine<GecikmeGirdisi, GecikmeTahmini>(Model!);
        }

        /// <summary>Henüz iade edilmemiş bir ödünç için geç iade riskini tahmin eder.</summary>
        public GecikmeRiski Tahmin(Odunc odunc, IReadOnlyList<Odunc> uyeninGecmisi)
        {
            if (motor == null)
                throw new InvalidOperationException("Gecikme modeli henüz eğitilmedi.");

            var oncekiler = uyeninGecmisi.Where(o => o.IadeTarihi != null && o.VerilisTarihi < odunc.VerilisTarihi).ToList();
            GecikmeGirdisi girdi = Ozellikler(odunc, oncekiler);
            float olasilik = motor.Predict(girdi).Probability;

            string seviye = olasilik >= 0.6f ? "Yüksek" : olasilik >= 0.3f ? "Orta" : "Düşük";
            var nedenler = new List<string>();
            if (girdi.UyeGecmisOdunc > 0)
                nedenler.Add($"geçmiş gecikme oranı %{girdi.UyeGecikmeOrani * 100:0}");
            else
                nedenler.Add("üyenin önceki ödünç kaydı yok");
            if (girdi.SayfaSayisi > 450)
                nedenler.Add($"kalın kitap ({girdi.SayfaSayisi:0} sayfa)");
            if (girdi.VerilisAyi is 1 or 6 or 12)
                nedenler.Add("sınav dönemi");
            return new GecikmeRiski(odunc.Id, olasilik, seviye, string.Join(", ", nedenler));
        }

        private static List<GecikmeGirdisi> EgitimVerisi(IReadOnlyList<Odunc> oduncGecmisi)
        {
            var liste = new List<GecikmeGirdisi>();
            foreach (var uyeGrubu in oduncGecmisi.Where(o => o.IadeTarihi != null).GroupBy(o => o.UyeId))
            {
                var sirali = uyeGrubu.OrderBy(o => o.VerilisTarihi).ToList();
                for (int i = 0; i < sirali.Count; i++)
                {
                    GecikmeGirdisi g = Ozellikler(sirali[i], sirali.Take(i).ToList());
                    g.Label = sirali[i].IadeTarihi!.Value.Date > sirali[i].SonTeslimTarihi.Date;
                    liste.Add(g);
                }
            }
            return liste;
        }

        private static GecikmeGirdisi Ozellikler(Odunc odunc, List<Odunc> oncekiIadeler)
        {
            int gecikenler = oncekiIadeler.Count(o => o.IadeTarihi!.Value.Date > o.SonTeslimTarihi.Date);
            return new GecikmeGirdisi
            {
                UyelikTuru = odunc.Uye?.UyelikTuru.ToString() ?? "Bilinmiyor",
                Kategori = odunc.Kitap?.Kategori?.Ad ?? "Bilinmiyor",
                SayfaSayisi = odunc.Kitap?.SayfaSayisi ?? 250,
                OduncGunSayisi = (float)(odunc.SonTeslimTarihi.Date - odunc.VerilisTarihi.Date).TotalDays,
                VerilisAyi = odunc.VerilisTarihi.Month,
                UyeGecmisOdunc = oncekiIadeler.Count,
                UyeGecikmeOrani = oncekiIadeler.Count == 0 ? 0f : (float)gecikenler / oncekiIadeler.Count
            };
        }
    }
}

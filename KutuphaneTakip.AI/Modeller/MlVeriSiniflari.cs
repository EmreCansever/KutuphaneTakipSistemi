using Microsoft.ML.Data;

namespace KutuphaneTakip.AI.Modeller
{
    /// <summary>Öneri modeli için bir (üye, kitap) etkileşimi. Label: üye kitabı okuduysa 1.</summary>
    public class UyeKitapEtkilesimi
    {
        [KeyType(count: 100_000)]
        public uint UyeId { get; set; }

        [KeyType(count: 100_000)]
        public uint KitapId { get; set; }

        public float Label { get; set; }
    }

    public class OneriSkoru
    {
        public float Score { get; set; }
    }

    /// <summary>Gecikme riski modeli için bir ödünç kaydının özellikleri.</summary>
    public class GecikmeGirdisi
    {
        public string UyelikTuru { get; set; } = "";
        public string Kategori { get; set; } = "";
        public float SayfaSayisi { get; set; }
        public float OduncGunSayisi { get; set; }
        public float VerilisAyi { get; set; }
        public float UyeGecmisOdunc { get; set; }
        public float UyeGecikmeOrani { get; set; }

        /// <summary>Gerçek sonuç: kitap geç iade edildi mi? (yalnızca eğitimde dolu)</summary>
        public bool Label { get; set; }
    }

    public class GecikmeTahmini
    {
        [ColumnName("PredictedLabel")]
        public bool GecikirMi { get; set; }

        public float Probability { get; set; }

        public float Score { get; set; }
    }
}

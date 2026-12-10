namespace KutuphaneTakip.AI.Modeller
{
    /// <summary>Bir üyeye önerilen kitap ve öneri nedeni.</summary>
    public record KitapOnerisi(int KitapId, string KitapAdi, string Yazar, string Kategori, float Puan, string Neden);

    /// <summary>Bir ödünç kaydı için tahmin edilen gecikme riski.</summary>
    public record GecikmeRiski(int OduncId, float Olasilik, string RiskSeviyesi, string Aciklama);

    /// <summary>Model eğitimi sonrası değerlendirme ölçütleri (ayrı test verisi üzerinde).</summary>
    public record ModelOlcutleri(
        string ModelAdi, int EgitimKayitSayisi, int TestKayitSayisi,
        IReadOnlyDictionary<string, double> Olcutler, DateTime EgitimZamani)
    {
        public override string ToString() =>
            $"{ModelAdi}: {EgitimKayitSayisi} eğitim / {TestKayitSayisi} test kaydı — " +
            string.Join(", ", Olcutler.Select(o => $"{o.Key} {o.Value:0.###}"));
    }
}

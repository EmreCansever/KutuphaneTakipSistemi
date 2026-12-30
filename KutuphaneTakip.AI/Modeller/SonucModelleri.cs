namespace KutuphaneTakip.AI.Modeller
{
    public record KitapOnerisi(int KitapId, string KitapAdi, string Yazar, string Kategori, float Puan, string Neden);

    public record GecikmeRiski(int OduncId, float Olasilik, string RiskSeviyesi, string Aciklama);

    public record ModelOlcutleri(
        string ModelAdi, int EgitimKayitSayisi, int TestKayitSayisi,
        IReadOnlyDictionary<string, double> Olcutler, DateTime EgitimZamani)
    {
        public override string ToString() =>
            $"{ModelAdi}: {EgitimKayitSayisi} eğitim / {TestKayitSayisi} test kaydı — " +
            string.Join(", ", Olcutler.Select(o => $"{o.Key} {o.Value:0.###}"));
    }
}

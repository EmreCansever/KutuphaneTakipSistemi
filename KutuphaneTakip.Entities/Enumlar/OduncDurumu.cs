namespace KutuphaneTakip.Entities.Enumlar
{
    /// <summary>Bir ödünç kaydının o anki durumu (veritabanında saklanmaz, tarihlerden hesaplanır).</summary>
    public enum OduncDurumu
    {
        Oduncte = 1,
        Gecikmis = 2,
        IadeEdildi = 3,
        GecIadeEdildi = 4
    }
}

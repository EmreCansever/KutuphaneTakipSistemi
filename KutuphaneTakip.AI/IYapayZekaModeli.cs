using KutuphaneTakip.AI.Modeller;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.AI
{
    /// <summary>
    /// Uygulamadaki ML.NET modellerinin ortak sözleşmesi: ödünç geçmişinden eğitilir, diske kaydedilir/yüklenir.
    /// </summary>
    public interface IYapayZekaModeli
    {
        string Ad { get; }
        bool HazirMi { get; }
        ModelOlcutleri? SonOlcutler { get; }

        ModelOlcutleri Egit(IReadOnlyList<Odunc> oduncGecmisi);
        bool DiskteVarsaYukle();
    }
}

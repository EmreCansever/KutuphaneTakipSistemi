using KutuphaneTakip.AI.Modeller;
using KutuphaneTakip.Entities.Varliklar;

namespace KutuphaneTakip.AI
{
    public interface IYapayZekaModeli
    {
        string Ad { get; }
        bool HazirMi { get; }
        ModelOlcutleri? SonOlcutler { get; }

        ModelOlcutleri Egit(IReadOnlyList<Odunc> oduncGecmisi);
        bool DiskteVarsaYukle();
    }
}

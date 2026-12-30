using KutuphaneTakip.Entities.Enumlar;

namespace KutuphaneTakip.Business.Politikalar
{
    public interface IOduncPolitikasi
    {
        string Ad { get; }
        int AzamiKitapSayisi { get; }
        int OduncGunSayisi { get; }
        decimal GunlukCeza { get; }

        decimal CezaHesapla(int gecikmeGunu);
    }

    public abstract class OduncPolitikasi : IOduncPolitikasi
    {
        public const decimal AzamiCeza = 150m;

        public abstract string Ad { get; }
        public abstract int AzamiKitapSayisi { get; }
        public abstract int OduncGunSayisi { get; }
        public abstract decimal GunlukCeza { get; }

        public virtual decimal CezaHesapla(int gecikmeGunu)
        {
            if (gecikmeGunu <= 0)
                return 0m;
            return Math.Min(AzamiCeza, gecikmeGunu * GunlukCeza);
        }

        public override string ToString() =>
            $"{Ad}: en fazla {AzamiKitapSayisi} kitap, {OduncGunSayisi} gün, günlük {GunlukCeza:0.##} TL ceza";
    }

    public sealed class OgrenciPolitikasi : OduncPolitikasi
    {
        public override string Ad => "Öğrenci";
        public override int AzamiKitapSayisi => 3;
        public override int OduncGunSayisi => 15;
        public override decimal GunlukCeza => 2m;
    }

    public sealed class AkademisyenPolitikasi : OduncPolitikasi
    {
        public const int TolerasGunu = 3;

        public override string Ad => "Akademisyen";
        public override int AzamiKitapSayisi => 10;
        public override int OduncGunSayisi => 30;
        public override decimal GunlukCeza => 1m;

        public override decimal CezaHesapla(int gecikmeGunu) => base.CezaHesapla(gecikmeGunu - TolerasGunu);
    }

    public sealed class StandartPolitikasi : OduncPolitikasi
    {
        public override string Ad => "Standart";
        public override int AzamiKitapSayisi => 2;
        public override int OduncGunSayisi => 14;
        public override decimal GunlukCeza => 3m;
    }

    public static class OduncPolitikasiFabrikasi
    {
        private static readonly Dictionary<UyelikTuru, IOduncPolitikasi> Politikalar = new()
        {
            [UyelikTuru.Ogrenci] = new OgrenciPolitikasi(),
            [UyelikTuru.Akademisyen] = new AkademisyenPolitikasi(),
            [UyelikTuru.Standart] = new StandartPolitikasi()
        };

        public static IOduncPolitikasi Getir(UyelikTuru tur) =>
            Politikalar.TryGetValue(tur, out IOduncPolitikasi? p) ? p : Politikalar[UyelikTuru.Standart];

        public static IReadOnlyCollection<IOduncPolitikasi> Tumu => Politikalar.Values;
    }
}

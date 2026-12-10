using KutuphaneTakip.Entities.Enumlar;

namespace KutuphaneTakip.Business.Politikalar
{
    /// <summary>Üyelik türüne göre değişen ödünç kurallarının sözleşmesi.</summary>
    public interface IOduncPolitikasi
    {
        string Ad { get; }
        int AzamiKitapSayisi { get; }
        int OduncGunSayisi { get; }
        decimal GunlukCeza { get; }

        /// <summary>Gecikme gün sayısına göre ödenecek ceza.</summary>
        decimal CezaHesapla(int gecikmeGunu);
    }

    /// <summary>
    /// Ortak ceza hesaplamasını içeren soyut temel sınıf. Alt sınıflar değerleri belirler,
    /// gerekirse hesaplamayı geçersiz kılar (çok biçimlilik).
    /// </summary>
    public abstract class OduncPolitikasi : IOduncPolitikasi
    {
        /// <summary>Tek bir gecikme için kesilebilecek en yüksek ceza (TL).</summary>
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
        /// <summary>Akademisyenlere ilk 3 gecikme günü için ceza uygulanmaz.</summary>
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

    /// <summary>Üyelik türüne uygun politika nesnesini verir (Dictionary ile basit fabrika).</summary>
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

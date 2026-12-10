namespace KutuphaneTakip.Entities.Ortak
{
    /// <summary>
    /// Tüm varlıkların ortak temel sınıfı (soyut). Kimlik ve kayıt zamanı bilgilerini tek yerde toplar.
    /// </summary>
    public abstract class BaseEntity : IEntity
    {
        public int Id { get; set; }

        /// <summary>Kaydın oluşturulma zamanı; nesne oluşturulurken otomatik atanır.</summary>
        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }
    }
}

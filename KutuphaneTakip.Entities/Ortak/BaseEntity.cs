namespace KutuphaneTakip.Entities.Ortak
{
    public abstract class BaseEntity : IEntity
    {
        public int Id { get; set; }

        public DateTime OlusturmaTarihi { get; set; } = DateTime.Now;

        public DateTime? GuncellemeTarihi { get; set; }
    }
}

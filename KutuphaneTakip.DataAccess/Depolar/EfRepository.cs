using System.Linq.Expressions;
using KutuphaneTakip.DataAccess.Baglam;
using KutuphaneTakip.Entities.Ortak;
using Microsoft.EntityFrameworkCore;

namespace KutuphaneTakip.DataAccess.Depolar
{
    public class EfRepository<T> : IRepository<T> where T : BaseEntity
    {
        protected readonly KutuphaneDbContext Baglam;
        protected readonly DbSet<T> Tablo;

        public EfRepository(KutuphaneDbContext baglam)
        {
            Baglam = baglam;
            Tablo = baglam.Set<T>();
        }

        protected virtual IQueryable<T> Sorgu() => Tablo;

        public virtual List<T> TumunuGetir() => Sorgu().ToList();

        public List<T> Bul(Expression<Func<T, bool>> kosul) => Sorgu().Where(kosul).ToList();

        public virtual T? IdIleGetir(int id) => Sorgu().FirstOrDefault(x => x.Id == id);

        public bool VarMi(Expression<Func<T, bool>> kosul) => Tablo.Any(kosul);

        public int Say(Expression<Func<T, bool>>? kosul = null) => kosul == null ? Tablo.Count() : Tablo.Count(kosul);

        public void Ekle(T varlik)
        {
            Tablo.Add(varlik);
            Kaydet(varlik);
        }

        public void Guncelle(T varlik)
        {
            if (Baglam.Entry(varlik).State == EntityState.Detached)
                Tablo.Update(varlik);
            Kaydet(varlik);
        }

        public void Sil(T varlik)
        {
            Tablo.Remove(varlik);
            Kaydet(varlik);
        }

        public void DegisiklikleriGeriAl(T varlik)
        {
            var giris = Baglam.Entry(varlik);
            switch (giris.State)
            {
                case EntityState.Added:
                    giris.State = EntityState.Detached;
                    break;
                case EntityState.Modified:
                case EntityState.Deleted:
                    giris.Reload();
                    break;
            }
        }

        private void Kaydet(T varlik)
        {
            try
            {
                Baglam.SaveChanges();
            }
            catch (DbUpdateException ex)
            {
                DegisiklikleriGeriAl(varlik);
                throw new InvalidOperationException("Kayıt veritabanına yazılamadı: " + (ex.InnerException?.Message ?? ex.Message), ex);
            }
        }
    }
}

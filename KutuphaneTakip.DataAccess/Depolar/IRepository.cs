using System.Linq.Expressions;
using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.DataAccess.Depolar
{
    public interface IRepository<T> where T : BaseEntity
    {
        List<T> TumunuGetir();
        List<T> Bul(Expression<Func<T, bool>> kosul);
        T? IdIleGetir(int id);
        bool VarMi(Expression<Func<T, bool>> kosul);
        int Say(Expression<Func<T, bool>>? kosul = null);
        void Ekle(T varlik);
        void Guncelle(T varlik);
        void Sil(T varlik);

        void DegisiklikleriGeriAl(T varlik);
    }
}

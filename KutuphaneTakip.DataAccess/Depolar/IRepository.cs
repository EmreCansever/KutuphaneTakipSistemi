using System.Linq.Expressions;
using KutuphaneTakip.Entities.Ortak;

namespace KutuphaneTakip.DataAccess.Depolar
{
    /// <summary>Tüm varlıklar için ortak veri erişim sözleşmesi (generic arayüz).</summary>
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

        /// <summary>Kaydedilmemiş değişiklikleri geri alır (form iptal edildiğinde / kayıt başarısız olduğunda).</summary>
        void DegisiklikleriGeriAl(T varlik);
    }
}

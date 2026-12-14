using System.Linq.Expressions;

namespace PersonelTakipSistemi_DataAccess.Repoistory
{
    public interface IGenericRepository<T>
    {
        Task<T> EKle(T p);
        Task Sil(Guid id);
        Task<T> Id(Guid id);
        Task<T> Guncelle(T p);
        Task<List<T>> Listele();
        Task<T> TekilFiltre(Expression<Func<T, bool>> kural);
        Task<List<T>> CogulFiltre(Expression<Func<T, bool>> kural);
    }
}

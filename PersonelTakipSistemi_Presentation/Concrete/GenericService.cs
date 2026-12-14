using PersonelTakipSistemi_Business.Abstract;
using PersonelTakipSistemi_DataAccess.Concrete;
using PersonelTakipSistemi_DataAccess.Repoistory;
using System.Linq.Expressions;

namespace PersonelTakipSistemi_Business.Concrete
{
    public class GenericService<T> : IGenericService<T> where T : class
    {
        protected readonly IGenericRepository<T> repository;

        public GenericService() : this(new GenericRepository<T>())
        {
        }

        protected GenericService(IGenericRepository<T> repository)
        {
            this.repository = repository;
        }

        public async Task<T> SEKle(T p)
        {
            return await repository.EKle(p);
        }

        public async Task<T> SGuncelle(T p)
        {
            return await repository.Guncelle(p);
        }

        public async Task<T> SId(Guid id)
        {
            return await repository.Id(id);
        }

        public async Task<List<T>> SListele()
        {
            return await repository.Listele();
        }

        public async Task SSil(Guid id)
        {
            await repository.Sil(id);
        }

        public async Task<T> STekilFiltre(Expression<Func<T, bool>> kural)
        {
            return await repository.TekilFiltre(kural);
        }

        public async Task<List<T>> SCogulFiltre(Expression<Func<T, bool>> kural)
        {
            return await repository.CogulFiltre(kural);
        }
    }
}

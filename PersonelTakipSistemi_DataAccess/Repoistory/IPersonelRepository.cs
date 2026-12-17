using PersonelTakipSistemi_Entites.Model;
using System.Linq.Expressions;

namespace PersonelTakipSistemi_DataAccess.Repoistory
{
    public interface IPersonelRepository : IGenericRepository<Personel>
    {
        Task<List<Personel>> GetPersonellerWithBolumAsync();
        Task<Personel> Id(Guid id);
    }
}

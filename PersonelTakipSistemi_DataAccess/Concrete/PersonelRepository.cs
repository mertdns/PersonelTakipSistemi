using Microsoft.EntityFrameworkCore;
using PersonelTakipSistemi_DataAccess.Repoistory;
using PersonelTakipSistemi_Entites.Model;
using System.Linq.Expressions;

namespace PersonelTakipSistemi_DataAccess.Concrete
{
    public class PersonelRepository : GenericRepository<Personel>, IPersonelRepository
    {
        public async Task<List<Personel>> GetPersonellerWithBolumAsync()
        {
            await using var context = ContextOlustur();
            return await context.Personeller
                .AsNoTracking()
                .Include(x => x.Bolum)
                .AsNoTracking()
                .ToListAsync();
        }

        public async Task<Personel> Id(Guid id)
        {
            await using var context = ContextOlustur();
            return await context.Personeller
                .Include(x => x.Bolum)
                .Include(x => x.Adres)
                .AsNoTracking()
                .SingleAsync(x => x.Id == id);
        }

        public async override Task<List<Personel>> CogulFiltre(Expression<Func<Personel, bool>> kural)
        {
            await using var context = ContextOlustur();
            var data = await context.Personeller.Include(x => x.Bolum).Where(kural).AsNoTracking().ToListAsync();
            return data;
        }
    }
}

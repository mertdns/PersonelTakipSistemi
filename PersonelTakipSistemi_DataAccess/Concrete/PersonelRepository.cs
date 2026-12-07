using Microsoft.EntityFrameworkCore;
using PersonelTakipSistemi_DataAccess.Context;
using PersonelTakipSistemi_DataAccess.Repoistory;
using PersonelTakipSistemi_Entites.Model;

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
                .Include(x => x.Adres)
                .ToListAsync();
        }

        public async override Task<Personel> Id(Guid id)
        {
            await using var context = ContextOlustur();
            return await context.Personeller.Include(x => x.Bolum)
                .Include(x => x.Adres)
                .SingleAsync(x => x.Id == id);
        }
    }
}

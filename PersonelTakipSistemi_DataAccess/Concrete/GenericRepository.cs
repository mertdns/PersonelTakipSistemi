using Microsoft.EntityFrameworkCore;
using PersonelTakipSistemi_DataAccess.Context;
using PersonelTakipSistemi_DataAccess.Repoistory;
using PersonelTakipSistemi_Entites.Model;
using System.Linq.Expressions;

namespace PersonelTakipSistemi_DataAccess.Concrete
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected PersonelDbContext ContextOlustur() => new();
        public async Task<T> EKle(T p)
        {
            await using var context = ContextOlustur();
            await context.Set<T>().AddAsync(p);
            await context.SaveChangesAsync();
            return p;
        }

        public async Task<T> Guncelle(T p)
        {
            await using var context = ContextOlustur();
            var table = context.Set<T>();

            table.Update(p);

            foreach (var entry in context.ChangeTracker.Entries<Base>())
            {
                if (entry.State == EntityState.Modified)
                {
                    entry.Entity.GuncellenmeTarih = DateTime.Now;
                    entry.Property(x => x.OlusturulmaTarih).IsModified = false;
                }
            }

            await context.SaveChangesAsync();
            return p;
        }

        public async Task<T> Id(Guid id)
        {
            await using var context = ContextOlustur();
            return await context.Set<T>().FindAsync(id);
        }

        public async Task<List<T>> Listele()
        {
            await using var context = ContextOlustur();
            return await context.Set<T>().AsNoTracking().ToListAsync();
        }

        public async Task Sil(Guid id)
        {
            await using var context = ContextOlustur();
            var table = context.Set<T>();
            var entity = await table.FindAsync(id);
            if (entity is null)
                return;

            table.Remove(entity);
            await context.SaveChangesAsync();
        }

        public async Task<T> TekilFiltre(Expression<Func<T, bool>> kural)
        {
            await using var context = ContextOlustur();
            var data = await context.Set<T>().AsNoTracking().FirstOrDefaultAsync(kural);
            return data;
        }

        public async virtual Task<List<T>> CogulFiltre(Expression<Func<T, bool>> kural)
        {
            await using var context = ContextOlustur();
            var data = await context.Set<T>().Where(kural).AsNoTracking().ToListAsync();
            return data;
        }
    }
}

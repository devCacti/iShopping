using iShopping.Data;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers.Base
{
    public abstract class CrudController<T>(AppDbContext db) where T : class
    {
        protected readonly AppDbContext Db = db;

        protected abstract DbSet<T> DbSet { get; }

        protected virtual IQueryable<T> Query => DbSet;

        public virtual async Task<IEnumerable<T>> GetAllAsync()
        {
            return await Query.ToListAsync();
        }

        public virtual async Task<T?> GetAsync(Guid id)
        {
            return await Query.FirstOrDefaultAsync(e => EF.Property<Guid>(e, "Id") == id);
        }

        public virtual async Task AddAsync(T entity)
        {
            await DbSet.AddAsync(entity);
            await Db.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
            DbSet.Update(entity);
            await Db.SaveChangesAsync();
        }

        public virtual async Task DeleteAsync(T entity)
        {
            DbSet.Remove(entity);
            await Db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            T? entity = await GetAsync(id);

            if (entity != null)
                await DeleteAsync(entity);
        }
    }
}

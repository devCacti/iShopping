using iShopping.Data;
using iShopping.Data.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers.Base
{
    public abstract class CrudController<T>(AppDbContext db, SessionState session) where T : class
    {
        protected readonly AppDbContext Db = db;

        protected readonly SessionState Session = session;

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
            if (entity is AuditableEntity auditableEntity)
            {
                if (Session.CurrentUser == null)
                    throw new InvalidOperationException($"Must be logged in to add a {typeof(T).Name}.");

                auditableEntity.CreatedAt = DateTime.UtcNow;
                auditableEntity.CreatedBy = Session.CurrentUser;
            }

            await DbSet.AddAsync(entity);
            await Db.SaveChangesAsync();
        }

        public virtual async Task UpdateAsync(T entity)
        {
            if (entity is AuditableEntity auditableEntity)
            {
                if (Session.CurrentUser == null)
                    throw new InvalidOperationException($"Must be logged in to update a {typeof(T).Name}.");

                auditableEntity.UpdatedAt = DateTime.UtcNow;
                auditableEntity.UpdatedBy = Session.CurrentUser;
            }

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

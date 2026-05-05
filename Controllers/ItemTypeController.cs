using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ItemTypeController(AppDbContext db)
    {
        private readonly AppDbContext _db = db;

        public async Task<IEnumerable<ItemType>> GetAllAsync()
        {
            return await _db.ItemTypes.ToListAsync();
        }

        public async Task AddAsync(ItemType itemType)
        {
            await _db.ItemTypes.AddAsync(itemType);
            await _db.SaveChangesAsync();
        }

        public async Task<ItemType?> GetAsync(Guid id)
        {
            return await _db.ItemTypes.FindAsync(id);
        }

        public async Task UpdateAsync(ItemType itemType)
        {
            _db.ItemTypes.Update(itemType);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(ItemType itemType)
        {
            _db.ItemTypes.Remove(itemType);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            ItemType? itemType = await GetAsync(id);

            if (itemType != null)
                await DeleteAsync(itemType);
        }
    }
}
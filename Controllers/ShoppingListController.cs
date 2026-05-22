using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using iShopping.Data.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ShoppingListController(AppDbContext db, SessionState session) : CrudController<ShoppingList>(db, session)
    {
        protected override DbSet<ShoppingList> DbSet => Db.ShoppingLists;

        public IQueryable<ShoppingList> QueryClosed()
        {
            return Db.ShoppingLists.Where(s => s.ClosedAt != null);
        }

        public async Task<List<IItem>> GetItemsByListAsync(ShoppingList? list)
        {
            if (list == null) return new List<IItem>();

            var items = await Db.PlannedItems.Where(i => i.ShoppingListId == list.Id).ToListAsync<IItem>();
            return items;
        }

        public async Task<bool> ListExistsWithName(string name, CancellationToken cancellationToken = default)
        {
            return await Db.ShoppingLists.AnyAsync(s => s.Name == name, cancellationToken);
        }

        public async Task<ShoppingList> CreateNewListAsync(string name, SessionState state)
        {
            ShoppingList newList = new() { Name = name, CreatedAt = DateTime.Now, CreatedBy = state.CurrentUser! };
            Db.ShoppingLists.Add(newList);
            await Db.SaveChangesAsync();
            return newList;
        }

        public List<ShoppingList> GetAllLists()
        {
            return DbSet.ToList();
        }
    }
}
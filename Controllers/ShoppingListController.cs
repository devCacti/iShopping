using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ShoppingListController(AppDbContext db, SessionState session) : CrudController<ShoppingList>(db, session)
    {
        protected override DbSet<ShoppingList> DbSet => Db.ShoppingLists;

        public async Task<List<ShoppingList>> GetClosedShoppingLists(User user)
        {
            return await Db.ShoppingLists
                .Where(s => s.ClosedBy == user && s.ClosedAt != null)
                .Include(s => s.PlannedItems).ThenInclude(p => p.Product)
                .Include(s => s.UnplannedItems).ThenInclude(u => u.Product)
                .ToListAsync();
        }
    }
}
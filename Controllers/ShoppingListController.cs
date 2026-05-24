using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using iShopping.Data.Models.Base;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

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

            try
            {
                return await Db.PlannedItems.Where(i => i.ShoppingListId == list.Id).Include(i => i.Product).ToListAsync<IItem>() ?? throw new InvalidOperationException("Failed to retrieve planned items for the shopping list.");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while retrieving items for the shopping list: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return new List<IItem>();
            }
        }

        public static List<IItem> GetItemsFromList(ShoppingList shoppingList)
        {
            List<IItem> items = new List<IItem>();
            items.AddRange(shoppingList.PlannedItems);
            items.AddRange(shoppingList.UnplannedItems);
            return items;
        }

        public async Task<bool> ListExistsWithName(string name, CancellationToken cancellationToken = default)
        {
            try
            {
                return await Db.ShoppingLists.AnyAsync(s => s.Name == name, cancellationToken);
            } catch {
                return false;
            }
        }

        public async Task<ShoppingList> CreateNewListAsync(string name, SessionState state)
        {
            ShoppingList newList = new() { Name = name, CreatedAt = DateTime.Now, CreatedBy = state.CurrentUser! };
            Db.ShoppingLists.Add(newList);
            await Db.SaveChangesAsync();
            return newList;
        }

        public async Task<IItem?> AddItemToListAsync(ShoppingList list, IItem item, AppDbContext db)
        {
            ShoppingList? existingList = await db.ShoppingLists.FirstOrDefaultAsync(s => s.Id == list.Id);

            if (existingList == null)
                return null;

            if (item is PlannedItem plannedItem)
            {
                db.PlannedItems.Add(plannedItem);
                existingList.PlannedItems.Add(plannedItem);
            }
            else if (item is UnplannedItem unplannedItem)
            {
                db.UnplannedItems.Add(unplannedItem);
                existingList.UnplannedItems.Add(unplannedItem);
            }

            await db.SaveChangesAsync();
            return item;
        }

        public List<ShoppingList> GetAllLists()
        {
            return DbSet.Include(s => s.PlannedItems).Include(s => s.UnplannedItems).ToList();
        }
    }
}
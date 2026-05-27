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

        public static List<IItem> GetItemsByList(ShoppingList? list)
        {
            return list?.PlannedItems.Cast<IItem>().Concat(list.UnplannedItems).ToList() ?? [];
        }

        public static List<IItem> GetItemsFromList(ShoppingList shoppingList)
        {
            List<IItem> items = [];
            items.AddRange(shoppingList.PlannedItems);
            items.AddRange(shoppingList.UnplannedItems);
            return items;
        }

        public async Task<bool> ListExistsWithName(string name) => Db.ShoppingLists.Any(s => s.Name == name);

        public async Task<ShoppingList> CreateNewListAsync(string name, SessionState state)
        {
            ShoppingList newList = new() { Name = name, CreatedAt = DateTime.Now, CreatedBy = state.CurrentUser! };
            Db.ShoppingLists.Add(newList);
            await Db.SaveChangesAsync();
            return newList;
        }

        public async Task<IItem?> AddItemToListAsync(ShoppingList list, IItem item)
        {
            ShoppingList? existingList = await Db.ShoppingLists.FirstOrDefaultAsync(s => s.Id == list.Id);

            if (existingList == null)
                return null;

            if (item is PlannedItem plannedItem)
            {
                Db.PlannedItems.Add(plannedItem);
                existingList.PlannedItems.Add(plannedItem);
            }
            else if (item is UnplannedItem unplannedItem)
            {
                Db.UnplannedItems.Add(unplannedItem);
                existingList.UnplannedItems.Add(unplannedItem);
            }

            await Db.SaveChangesAsync();
            return item;
        }

        public List<ShoppingList> AllLists => [.. DbSet.Include(s => s.PlannedItems).Include(s => s.UnplannedItems)];
    }
}
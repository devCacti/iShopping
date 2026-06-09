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
            return DbSet.Where(s => s.ClosedAt != null || s.ClosedById != null);
        }

        public bool Exists(string name)
        {
            return Db.ShoppingLists.Any(s => s.Name == name);
        }

        public async Task<ShoppingList> CreateNewListAsync(string name)
        {
            if (Exists(name))
                throw new InvalidOperationException("A shopping list with the same name already exists.");

            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Name cannot be empty.", nameof(name));

            if (Session.CurrentUser == null)
                throw new InvalidOperationException("No user is currently logged in.");

            return await AddAsync(new ShoppingList()
            {
                Name = name,
            });
        }

        public async Task AddItemAsync(ShoppingList list, Item item)
        {
            ShoppingList? existingList = await Db.ShoppingLists.FirstOrDefaultAsync(s => s.Id == list.Id) ?? throw new InvalidOperationException("Shopping list not found.");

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
        }

        public List<ShoppingList> GetAllShoppingLists()
        {
            return [.. Db.ShoppingLists
                .Include(s => s.PlannedItems)
                .Include(s => s.UnplannedItems)];
        }

        public async Task RemoveItemAsync(ShoppingList list, Item item)
        {
            ShoppingList? existingList = await Db.ShoppingLists.FirstOrDefaultAsync(s => s.Id == list.Id) ?? throw new InvalidOperationException("Shopping list not found.");

            if (item is PlannedItem plannedItem)
            {
                existingList.PlannedItems.Remove(plannedItem);
                Db.PlannedItems.Remove(plannedItem);
            }
            else if (item is UnplannedItem unplannedItem)
            {
                existingList.UnplannedItems.Remove(unplannedItem);
                Db.UnplannedItems.Remove(unplannedItem);
            }

            await Db.SaveChangesAsync();
        }

        /// <summary>
        /// Obtém o valor total gasto numa lista de compras,
        /// considerando os itens planeados adquiridos e todos os itens não planeados.
        /// </summary>
        /// <param name="list">A lista de compras a calcular.</param>
        /// <returns>O valor total gasto na lista de compras.</returns>
        public async Task<decimal> GetSpentAmountAsync(ShoppingList list)
        {
            ShoppingList existingList = await Db.ShoppingLists
                .Include(s => s.PlannedItems)
                .Include(s => s.UnplannedItems)
                .FirstOrDefaultAsync(s => s.Id == list.Id)
                ?? throw new InvalidOperationException("Shopping list not found.");

            decimal plannedSpent = existingList.PlannedItems
                .Where(i => i.Acquired)
                .Sum(i => i.Quantity * i.UnitPrice);

            decimal unplannedSpent = existingList.UnplannedItems
                .Sum(i => i.Quantity * i.UnitPrice);

            return plannedSpent + unplannedSpent;
        }

        /// <summary>
        /// Obtém o valor total gasto em todas as listas de compras criadas num determinado mês e ano,
        /// considerando os itens planeados adquiridos e todos os itens não planeados.
        /// </summary>
        /// <param name="date">A data a filtrar.</param>
        /// <returns>O valor total gasto em todas as listas do mês e ano indicados.</returns>
        public async Task<decimal> GetMonthlySpentAmountAsync(DateTime date)
        {
            List<ShoppingList> lists = await Db.ShoppingLists
                .Include(s => s.PlannedItems)
                .Include(s => s.UnplannedItems)
                .Where(s => s.CreatedAt.Month == date.Month && s.CreatedAt.Year == date.Year)
                .ToListAsync();

            return lists.Sum(list =>
            {
                decimal plannedSpent = list.PlannedItems
                    .Where(i => i.Acquired)
                    .Sum(i => i.Quantity * i.UnitPrice);

                decimal unplannedSpent = list.UnplannedItems
                    .Sum(i => i.Quantity * i.UnitPrice);

                return plannedSpent + unplannedSpent;
            });
        }
    }
}
using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ItemController(AppDbContext db) : CrudController<Item>(db)
    {
        protected override DbSet<Item> DbSet => Db.Items;

        protected override IQueryable<Item> Query => DbSet.Include(i => i.ItemType);
    }
}
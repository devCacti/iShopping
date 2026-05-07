using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ItemTypeController(AppDbContext db) : CrudController<ItemType>(db)
    {
        protected override DbSet<ItemType> DbSet => Db.ItemTypes;
    }
}
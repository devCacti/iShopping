using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ProductTypeController(AppDbContext db) : CrudController<ProductType>(db)
    {
        protected override DbSet<ProductType> DbSet => Db.ProductTypes;
    }
}
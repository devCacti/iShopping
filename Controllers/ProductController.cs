using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ProductController(AppDbContext db, SessionState sessionState) : CrudController<Product>(db, sessionState)
    {
        protected override DbSet<Product> DbSet => Db.Products;

        protected override IQueryable<Product> Query => DbSet.Include(i => i.ProductType);
    }
}
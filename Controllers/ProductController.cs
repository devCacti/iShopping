using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ProductController(AppDbContext db, SessionState sessionState) : CrudController<Product>(db, sessionState)
    {
        protected override DbSet<Product> DbSet => Db.Products;

        public override IQueryable<Product> QueryAll() => DbSet.Include(i => i.ProductType);
    }
}
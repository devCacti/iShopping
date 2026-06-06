using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class ProductTypeController(AppDbContext db, SessionState session) : CrudController<ProductType>(db, session)
    {
        protected override DbSet<ProductType> DbSet => Db.ProductTypes;

        public override IQueryable<ProductType> QueryAll() => DbSet;
    }
}
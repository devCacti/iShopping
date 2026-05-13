using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class BudgetController(AppDbContext db, SessionState sessionState) : CrudController<Budget>(db, sessionState)
    {
        protected override DbSet<Budget> DbSet => Db.Budgets;
    }
}

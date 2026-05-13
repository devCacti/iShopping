using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class BudgetController(AppDbContext db, SessionState sessionState) : CrudController<Budget>(db)
    {
        protected override DbSet<Budget> DbSet => Db.Budgets;

        public override async Task AddAsync(Budget budget)
        {
            User user = sessionState.CurrentUser ?? throw new InvalidOperationException("User not logged in.");

            budget.CreatedBy = user;
            budget.CreatedAt = DateTime.UtcNow;

            await base.AddAsync(budget);
        }

        public override async Task UpdateAsync(Budget budget)
        {
            User user = sessionState.CurrentUser ?? throw new InvalidOperationException("User not logged in.");

            budget.UpdatedBy = user;
            budget.UpdatedAt = DateTime.UtcNow;

            await base.UpdateAsync(budget);
        }
    }
}

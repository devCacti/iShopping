using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class BudgetController(AppDbContext db, SessionState sessionState)
    {
        private readonly AppDbContext _db = db;

        private readonly SessionState _sessionState = sessionState;

        public async Task<IEnumerable<Budget>> GetAllAsync()
        {
            return await _db.Budgets.ToListAsync();
        }

        public async Task AddAsync(Budget budget)
        {
            User? user = _sessionState.CurrentUser;
            DateTime now = DateTime.UtcNow;

            if (user == null)
                throw new InvalidOperationException("User not logged in.");

            budget.CreatedById = user.Id;
            budget.UpdatedById = user.Id;
            budget.CreatedAt = now;
            budget.UpdatedAt = now;

            await _db.Budgets.AddAsync(budget);
            await _db.SaveChangesAsync();
        }

        public async Task<Budget?> GetAsync(Guid id)
        {
            return await _db.Budgets.FindAsync(id);
        }

        public async Task UpdateAsync(Budget budget)
        {
            User? user = _sessionState.CurrentUser;
            DateTime now = DateTime.UtcNow;

            if (user == null)
                throw new InvalidOperationException("User not logged in.");

            budget.UpdatedById = user.Id;
            budget.UpdatedAt = now;

            _db.Budgets.Update(budget);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Budget budget)
        {
            _db.Budgets.Remove(budget);
            await _db.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            Budget? Budget = await GetAsync(id);

            if (Budget != null)
                await DeleteAsync(Budget);
        }
    }
}

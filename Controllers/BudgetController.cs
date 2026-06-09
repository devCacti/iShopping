using iShopping.Controllers.Base;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Controllers
{
    public sealed class BudgetController(AppDbContext db, SessionState sessionState) : CrudController<Budget>(db, sessionState)
    {
        protected override DbSet<Budget> DbSet => Db.Budgets;

        /// <summary>
        /// Devolve o orçamento para um mês e ano específicos. Se não houver orçamento para o mês, retorna null.
        /// </summary>
        /// <param name="date">A data a filtrar.</param>
        /// <returns>O orçamento para o mês e ano especificados, ou null se não houver orçamento.</returns>
        public Task<Budget?> GetBudgetAsync(DateTime date)
        {
            return DbSet.FirstOrDefaultAsync(b => b.Month == date.Month && b.Year == date.Year);
        }
    }
}

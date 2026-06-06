using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Forms
{
    partial class ReportsForm
    {
        private Label _suggestedBudgetLabel = null!;

        private DataGridView _suggestedListGridView = null!;

        private void SetupSuggestionsTab()
        {
            Panel suggestionsPanel = new() { Dock = DockStyle.Fill, Padding = new Padding(12) };

            _suggestedBudgetLabel = new Label()
            {
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10, FontStyle.Regular),
                AutoSize = false,
                Height = 32,
                Text = "Orçamento sugerido: —"
            };

            Label suggestionsTitle = new()
            {
                Text = "Lista de Compras Sugerida",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = false,
                Height = 28,
                Padding = new Padding(0, 8, 0, 0)
            };

            Label budgetTitle = new()
            {
                Text = "Orçamento Sugerido para o Próximo Mês",
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                AutoSize = false,
                Height = 28,
            };

            _suggestedListGridView = new DataGridView()
            {
                Dock = DockStyle.Fill,
                ReadOnly = true,
                AutoGenerateColumns = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
            };

            _suggestedListGridView.Columns.AddRange([
                new DataGridViewTextBoxColumn { Name = "Product",   HeaderText = "Artigo"     },
                new DataGridViewTextBoxColumn { Name = "Frequency", HeaderText = "Frequência" },
                new DataGridViewTextBoxColumn { Name = "AvgQty",    HeaderText = "Quantidade Média" },
            ]);

            Button generateButton = new()
            {
                Text = "Gerar Sugestões",
                Dock = DockStyle.Top,
                Height = 36,
            };
            generateButton.Click += async (s, e) => await GenerateSuggestions();

            suggestionsPanel.Controls.Add(_suggestedListGridView);
            suggestionsPanel.Controls.Add(suggestionsTitle);
            suggestionsPanel.Controls.Add(_suggestedBudgetLabel);
            suggestionsPanel.Controls.Add(budgetTitle);
            suggestionsPanel.Controls.Add(generateButton);

            _suggestionsTabPage.Controls.Add(suggestionsPanel);
        }

        private static int GetWeekOfMonth(DateTime date)
        {
            return (int)Math.Ceiling(date.Day / 7.0);
        }

        private async Task GenerateSuggestions()
        {
            await GenerateBudgetSuggestion();
            await GenerateShoppingListSuggestion();
        }

        private async Task GenerateBudgetSuggestion()
        {
            List<Budget> budgets = await _budgetController.QueryAll().ToListAsync();

            if (budgets.Count == 0)
            {
                _suggestedBudgetLabel.Text = "Orçamento sugerido: sem dados suficientes";
                return;
            }

            decimal average = budgets.Sum(b => b.MaxValue) / budgets.Count;

            DateTime nextMonth = DateTime.Now.AddMonths(1);
            _suggestedBudgetLabel.Text = $"Orçamento sugerido para {nextMonth.Month:00}/{nextMonth.Year}: {average:C}";
        }

        private async Task GenerateShoppingListSuggestion()
        {
            int currentWeek = GetWeekOfMonth(DateTime.Now);

            List<ShoppingList> previousLists = await _shoppingListController.QueryClosed()
                .Include(s => s.PlannedItems).ThenInclude(p => p.Product)
                .Include(s => s.UnplannedItems).ThenInclude(u => u.Product)
                .ToListAsync();

            // Filter to same week of month, excluding current month
            List<ShoppingList> sameWeekLists = [];

            foreach (ShoppingList list in previousLists)
            {
                bool sameWeek = GetWeekOfMonth(list.CreatedAt) == currentWeek;
                bool notCurrentMonth = !(list.CreatedAt.Month == DateTime.Now.Month && list.CreatedAt.Year == DateTime.Now.Year);

                if (sameWeek && notCurrentMonth)
                    sameWeekLists.Add(list);
            }

            // Count frequency and average quantity per product
            Dictionary<string, ProductStats> productStats = [];

            foreach (ShoppingList list in sameWeekLists)
            {
                foreach (PlannedItem item in list.PlannedItems ?? [])
                {
                    string name = item.Product.Name;

                    if (!productStats.TryGetValue(name, out ProductStats? stats))
                        stats = new ProductStats(0, 0);

                    productStats[name] = new ProductStats(stats.Frequency + 1, stats.TotalQuantity + item.Quantity);
                }

                foreach (UnplannedItem item in list.UnplannedItems ?? [])
                {
                    string name = item.Product.Name;

                    if (!productStats.TryGetValue(name, out ProductStats? stats))
                        stats = new ProductStats(0, 0);

                    productStats[name] = new ProductStats(stats.Frequency + 1, stats.TotalQuantity + item.Quantity);
                }
            }

            _suggestedListGridView.Rows.Clear();

            // Sort by frequency descending
            foreach (KeyValuePair<string, ProductStats> kvp in productStats.OrderByDescending(x => x.Value.Frequency))
            {
                decimal averageQuantity = kvp.Value.TotalQuantity / kvp.Value.Frequency;
                _suggestedListGridView.Rows.Add(kvp.Key, kvp.Value.Frequency, $"{averageQuantity:F1}");
            }

            if (_suggestedListGridView.Rows.Count == 0)
                _suggestedListGridView.Rows.Add("—", "Sem dados para esta semana", "—");
        }
        private record ProductStats(int Frequency, decimal TotalQuantity);
    }
}
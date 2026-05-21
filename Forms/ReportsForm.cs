using iShopping.Controllers;
using iShopping.Data.Models;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Forms
{
    /// <summary>
    /// Apresentação das listagens pedidas nos requisitos.
    /// Nesta janela devem existir dois separadores, um para as primeiras duas estatísticas e
    /// outro para gerar as sugestões de orçamento e de lista de compras.
    /// </summary>
    public partial class ReportsForm : Form
    {
        private readonly BudgetController _budgetController;

        private readonly ShoppingListController _shoppingListController;

        public ReportsForm(BudgetController budgetController, ShoppingListController shoppingListController)
        {
            _budgetController = budgetController;
            _shoppingListController = shoppingListController;

            InitializeComponent();
            SetupDataGridViewColumns();
            SetupDynamicResizing();

            _ = LoadData();
        }

        private void SetupDataGridViewColumns()
        {
            _budgetsGridView.ReadOnly = true;
            _budgetsGridView.AutoGenerateColumns = false;
            _budgetsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _budgetsGridView.Columns.AddRange([
                new DataGridViewTextBoxColumn { Name = "Month",      HeaderText = "Mês/Ano"      },
                new DataGridViewTextBoxColumn { Name = "Budget",     HeaderText = "Orçamento"    },
                new DataGridViewTextBoxColumn { Name = "Total",      HeaderText = "Total Gasto"  },
                new DataGridViewTextBoxColumn { Name = "Balance",    HeaderText = "Saldo"    },
            ]);

            _shoppingListsGridView.ReadOnly = true;
            _shoppingListsGridView.AutoGenerateColumns = false;
            _shoppingListsGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            _shoppingListsGridView.Columns.AddRange([
                new DataGridViewTextBoxColumn { Name = "Name",             HeaderText = "Nome"            },
                new DataGridViewTextBoxColumn { Name = "ClosedAt",         HeaderText = "Data Fecho"      },
                new DataGridViewTextBoxColumn { Name = "PlannedPercent",   HeaderText = "Previstos (%)"     },
                new DataGridViewTextBoxColumn { Name = "UnplannedPercent", HeaderText = "Não Previstos (%)" },
            ]);
        }

        private void SetupDynamicResizing()
        {
            _tabControl.Dock = DockStyle.Fill;
            _budgetsGridView.Dock = DockStyle.Fill;
            _shoppingListsGridView.Dock = DockStyle.Fill;

            SplitContainer split = new()
            {
                Dock = DockStyle.Fill,
                Orientation = Orientation.Vertical,
                SplitterDistance = (int)(ClientSize.Width * 0.1),
            };

            _budgetsGridView.Dock = DockStyle.Fill;
            _shoppingListsGridView.Dock = DockStyle.Fill;

            split.Panel1.Controls.Add(CreatePanelWithTitle(_budgetsGridView, "Orçamentos por Mês"));
            split.Panel2.Controls.Add(CreatePanelWithTitle(_shoppingListsGridView, "Compras Fechadas"));

            _statisticsTabPage.Controls.Add(split);
        }

        private static Panel CreatePanelWithTitle(DataGridView grid, string title)
        {
            Label label = new()
            {
                Text = title,
                Dock = DockStyle.Top,
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                Padding = new Padding(4),
                AutoSize = false,
                Height = 28,
            };

            grid.Dock = DockStyle.Fill;

            Panel panel = new() { Dock = DockStyle.Fill };
            panel.Controls.Add(grid);
            panel.Controls.Add(label);

            return panel;
        }

        private async Task<List<BudgetReportRow>> GetBudgetReport()
        {
            List<Budget> budgets = await _budgetController.Query().ToListAsync();

            List<ShoppingList> closedLists = await _shoppingListController.QueryClosed()
                .Include(s => s.PlannedItems)
                .Include(s => s.UnplannedItems)
                .ToListAsync();

            List<BudgetReportRow> rows = [];

            foreach (Budget budget in budgets)
            {
                decimal total = 0;

                foreach (ShoppingList list in closedLists)
                {
                    // Skip lists that were closed outside the budget's year/month.
                    if (list.CreatedAt.Year != budget.Year || list.CreatedAt.Month != budget.Month)
                        continue;

                    foreach (PlannedItem item in list.PlannedItems)
                        total += item.Quantity * item.UnitPrice;

                    foreach (UnplannedItem item in list.UnplannedItems)
                        total += item.Quantity * item.UnitPrice;
                }

                rows.Add(new BudgetReportRow(
                   Month: $"{budget.Month:00}/{budget.Year}",
                   Budget: budget.MaxValue,
                   Total: total,
                   Balance: budget.MaxValue - total
               ));
            }

            return rows;
        }

        private async Task<List<ShoppingListReportRow>> GetShoppingListReport()
        {
            List<ShoppingList> closedLists = await _shoppingListController.QueryClosed()
                .Include(s => s.PlannedItems)
                .Include(s => s.UnplannedItems)
                .ToListAsync();

            List<ShoppingListReportRow> rows = [];

            foreach (ShoppingList list in closedLists)
            {
                int plannedItemsCount = list.PlannedItems?.Count ?? 0;
                int unplannedItemsCount = list.UnplannedItems?.Count ?? 0;

                int total = plannedItemsCount + unplannedItemsCount;

                double plannedPercent = total == 0 ? 0 : (plannedItemsCount * 100.0 / total);
                double unplannedPercent = total == 0 ? 0 : (unplannedItemsCount * 100.0 / total);

                rows.Add(new ShoppingListReportRow(
                    Name: list.Name,
                    ClosedAt: list.ClosedAt!.Value.ToString("yyyy-MM-dd HH:mm"),
                    PlannedPercent: $"{plannedPercent:F1}%",
                    UnplannedPercent: $"{unplannedPercent:F1}%"
                ));
            }

            return rows;
        }

        private async Task LoadData()
        {
            List<BudgetReportRow> budgetRows = await GetBudgetReport();

            foreach (BudgetReportRow row in budgetRows)
                _budgetsGridView.Rows.Add(row.Month, row.Budget, row.Total, row.Balance);

            List<ShoppingListReportRow> listRows = await GetShoppingListReport();

            foreach (ShoppingListReportRow row in listRows)
                _shoppingListsGridView.Rows.Add(row.Name, row.ClosedAt, row.PlannedPercent, row.UnplannedPercent);
        }

        public record BudgetReportRow(string Month, decimal Budget, decimal Total, decimal Balance);

        public record ShoppingListReportRow(string Name, string ClosedAt, string PlannedPercent, string UnplannedPercent);
    }
}
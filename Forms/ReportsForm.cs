using iShopping.Controllers;

namespace iShopping.Forms
{
    /// <summary>
    /// Apresentação das listagens pedidas nos requisitos.
    /// Nesta janela devem existir dois separadores, um para as primeiras duas estatísticas e
    /// outro para gerar as sugestões de orçamento e de lista de compras.
    /// </summary>
    public partial class ReportsForm : Form
    {
        private readonly IServiceProvider _provider;

        private readonly BudgetController _budgetController;

        private readonly ShoppingListController _shoppingListController;

        public ReportsForm(BudgetController budgetController, ShoppingListController shoppingListController, IServiceProvider provider)
        {
            _budgetController = budgetController;
            _shoppingListController = shoppingListController;
            _provider = provider;

            InitializeComponent();
            SetupDataGridViewColumns();

            _tabControl.Dock = DockStyle.Fill;
            SetupStatisticsTab();
            SetupSuggestionsTab();

            _ = LoadData();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            Program.NavigateTo<MainForm>(_provider);
        }
    }
}
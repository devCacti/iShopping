using System.Linq;
using iShopping.Controllers;
using iShopping.Data.Models;

namespace iShopping.Forms
{
    /// <summary>
    /// Será a janela principal de trabalho com o menu de acesso às restantes janelas. 
    /// Deverá apresentar uma lista das compras em aberto e permitir o acesso ao formulário do modo Compra.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _provider;
        private readonly SessionState _session;
        private readonly ShoppingListController _shoppingListController;

        public MainForm(IServiceProvider provider, SessionState session, ShoppingListController shoppingListController)
        {
            InitializeComponent();

            _provider = provider;
            _session = session;
            _shoppingListController = shoppingListController;
        }

        // Carregar os dados do utilizador aqui
        private void MainForm_Load(object sender, EventArgs e)
        {
            string username;
            User user;

            if (_session.IsLoggedIn)
            {
                user = _session.CurrentUser!;

                if (string.IsNullOrEmpty(user.Name))
                    username = user.Username;
                else
                    username = user.Name;

                _usernameLabel.Text = username;
            }
            else
            {
                // Volta ao Login
                Program.NavigateTo<LoginForm>(_provider);
            }

            _openListsListView.Items.Clear();

            // Ensure the ListView shows columns and details
            _openListsListView.View = View.Details;
            _openListsListView.Columns.Clear();
            _openListsListView.Columns.Add("Nome", 150);
            _openListsListView.Columns.Add("Planeado", 100, HorizontalAlignment.Right);
            _openListsListView.Columns.Add("Não Planeado", 120, HorizontalAlignment.Right);
            _openListsListView.Columns.Add("Total", 75, HorizontalAlignment.Right);

            var openLists = _shoppingListController.GetAllShoppingLists().Where(s => s.ClosedAt == null).ToList();

            _openListsListView.Items.AddRange([.. openLists
                .Select(s =>
                {
                    var plannedCount = s.PlannedItems?.Count ?? 0;
                    var unplannedCount = s.UnplannedItems?.Count ?? 0;
                    var plannedTotal = s.PlannedItems?.Sum(pi => pi.Quantity * pi.UnitPrice) ?? 0m;
                    var unplannedTotal = s.UnplannedItems?.Sum(ui => ui.Quantity * ui.UnitPrice) ?? 0m;
                    var totalValue = plannedTotal + unplannedTotal;

                    return new ListViewItem(
                    [
                        s.Name,
                        plannedCount.ToString(),
                        unplannedCount.ToString(),
                        totalValue.ToString("C")
                    ]) { Tag = s };
                })]);
        }

        // Os varios botões de acesso às outras funcionalidades do projeto.
        private void ProductTypesButton_Click(object sender, EventArgs e)
        {
            Program.NavigateTo<ProductTypesForm>(_provider);
        }

        private void LogOutButton_Click(object sender, EventArgs e)
        {
            _session.Logout();
            Program.NavigateTo<LoginForm>(_provider);
        }

        private void ManageShoppingListsButton_Click(object sender, EventArgs e)
        {
            Program.NavigateTo<ShoppingListForm>(_provider);
        }

        private void ManageProductsButton_Click(object sender, EventArgs e)
        {
            Program.NavigateTo<ProductsForm>(_provider);
        }

        private void ManageUsersButton_Click(object sender, EventArgs e)
        {
            Program.NavigateTo<UsersManagementForm>(_provider);
        }

        private void ManageBudgetButton_Click(object sender, EventArgs e)
        {
            Program.NavigateTo<BudgetsForm>(_provider);
        }

        private void ViewReports_Click(object sender, EventArgs e)
        {
            Program.NavigateTo<ReportsForm>(_provider);
        }
    }
}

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

        public MainForm(IServiceProvider provider, SessionState session)
        {
            InitializeComponent();

            _provider = provider;
            _session = session;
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

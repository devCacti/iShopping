using iShopping.Controllers;
using iShopping.Data;
using iShopping.Data.Models;
using Microsoft.Identity.Client;

namespace iShopping.Forms
{
    /// <summary>
    /// Neste formulário o utilizador acede aos dados de uma compra em aberto, 
    /// onde pode ir indicando os itens adquiridos, a quantidade e preço unitário. 
    /// Pode ainda adicionar produtos não previstos. 
    /// Concluída a compra, deve fechar a mesma ainda nesta janela.
    /// </summary>
    public partial class UsersManagementForm : Form
    {
        private readonly IServiceProvider _provider;
        private readonly SessionState _sessionState;
        private readonly AppDbContext _db;
        private readonly UserController _usersController;

        private User _currentUser = null!;
        private List<User> _users = null!;

        private bool SafeToDelete => _currentUser != _sessionState.CurrentUser;


        public UsersManagementForm(IServiceProvider provider, AppDbContext db, SessionState sessionState, UserController userController)
        {
            _db = db;
            _provider = provider;
            _sessionState = sessionState;
            _usersController = userController;

            _currentUser = _sessionState.CurrentUser ?? throw new InvalidOperationException("Sem utilizador iniciado.");


            InitializeComponent();
        }


        private void UsersManagementForm_Load(object sender, EventArgs e)
        {
            GetUsers();
        }
        
        /// <summary>
        /// Helper method para obter os dados e atulizar a interface.
        /// </summary>
        private void GetUsers()
        {
            _users = [.. _db.Users];

            _usersComboBox.DisplayMember = "Username";
            _usersComboBox.DataSource = _users;
            _usersComboBox.SelectedItem = _currentUser;
        }

        /// <summary>
        /// Atualiza os campos de texto com os dados do utilizador selecionado.
        /// </summary>
        /// <exception cref="InvalidOperationException">
        /// Caso por algum motivo ao selecionar um utilizador, o valor seja nulo, o objetivo é lançar mesmo a exceção para evitar problemas além deste ponto.
        /// </exception>
        private void UserSelected(object sender, EventArgs e)
        {
            _currentUser = _usersComboBox.SelectedItem as User ?? throw new InvalidOperationException("Utilizador inválido selecionado.");
            _userNameTextBox.Focus();
            _userNameTextBox.Text = _currentUser.Username;
            _nameTextBox.Text = _currentUser.Name;
        }

        private void UsersManagementForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.NavigateTo<MainForm>(_provider);
        }

        /// <summary>
        /// Guarda as alterações feitas ao utilizador selecionado.
        /// </summary>
        private async void SaveUserButton_Click(object sender, EventArgs e)
        {
            _currentUser.Username = _userNameTextBox.Text;
            _currentUser.Name = _nameTextBox.Text;

            await _usersController.UpdateAsync(_currentUser);

            GetUsers();
        }

        /// <summary>
        /// Se o utilizador selecionado for o mesmo que o atual em sessão, não será possível eliminar, caso contrário, é apagado
        /// </summary>
        private async void DeleteUserButton_Click(object sender, EventArgs e)
        {
            if (!SafeToDelete)
            {
                MessageBox.Show("Não é possível eliminar o utilizador atualmente em sessão.", "Atenção", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Remove da bd e da lista local
            await _usersController.DeleteAsync(_currentUser);
            _users.Remove(_currentUser);
            _usersComboBox.Items.Remove(_currentUser);

            // Escolhe o primeiro da lista para ser o atual
            _currentUser = _users.FirstOrDefault() ?? throw new InvalidOperationException("Não existem mais utilizadores disponíveis.");
            _userNameTextBox.Text = _currentUser.Username;
            _nameTextBox.Text = _currentUser.Name;
            _usersComboBox.SelectedItem = _currentUser;
        }
    }
}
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
        private readonly AppDbContext _db;

        public UsersManagementForm(IServiceProvider provider, AppDbContext db)
        {
            _db = db;
            _provider = provider;

            InitializeComponent();
        }
        private void UsersManagementForm_Load(object sender, EventArgs e)
        {
            List<User> users = _db.Users.ToList();

            _usersComboBox.DisplayMember = "Username";
            _usersComboBox.DataSource = users;
        }

        private void UserSelected(object sender, EventArgs e)
        {

        }

        private void CreateUserButton_Click(object sender, EventArgs e)
        {
            _usersComboBox.Items.Add(
                new User
                {
                    Username = "New User",
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("NewUserPassword")
                });
        }

        private void UsersManagementForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.NavigateTo<MainForm>(_provider);
        }
    }
}
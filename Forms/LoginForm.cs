using iShopping.Controllers;

namespace iShopping.Forms
{
    /// <summary>
    /// Primeira janela a aparecer para identificar o utilizador através das suas credenciais de login. 
    /// O Id do utilizador deve ser guardado durante a execução da aplicação.
    /// Deve de ser possível registar novos utilizadores a partir deste formulário.
    /// </summary>
    public partial class LoginForm : Form
    {
        private readonly UserController _userController;

        private readonly SessionState _session;

        private readonly IServiceProvider _provider;

        public LoginForm(UserController userController, SessionState session, IServiceProvider provider)
        {
            InitializeComponent();

            _userController = userController;
            _session = session;
            _provider = provider;
        }

        private async void LoginButton_Click(object sender, EventArgs e)
        {
            string username = _usernameTextBox.Text;
            string password = _passwordTextBox.Text;

            try
            {
                _loginButton.Enabled = false;
                _session.Login(await _userController.LoginAsync(username, password));

                Program.NavigateTo<MainForm>(_provider);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _loginButton.Enabled = true;
            }
        }

        private void CreateAccountLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Program.NavigateTo<RegisterForm>(_provider);
        }
    }
}

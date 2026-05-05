using iShopping.Controllers;

namespace iShopping.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserController _userController;

        private readonly IServiceProvider _provider;

        public RegisterForm(UserController userController, IServiceProvider provider)
        {
            InitializeComponent();

            _userController = userController;
            _provider = provider;
        }

        private async void RegisterButton_Click(object sender, EventArgs e)
        {
            string username = _usernameTextBox.Text;
            string name = _nameTextBox.Text;

            string password = _passwordTextBox.Text;
            string confirmPassword = _confirmPasswordTextBox.Text;

            if (password != confirmPassword)
            {
                MessageBox.Show("Passwords do not match.", "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                _registerButton.Enabled = false;
                await _userController.RegisterAsync(username, name, password);

                Program.NavigateTo<MainForm>(_provider);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Registration Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _registerButton.Enabled = true;
            }
        }

        private void HaveAnAccountLink_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Program.NavigateTo<LoginForm>(_provider);
        }
    }
}

using iShopping.Controllers;

namespace iShopping.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly UserController _userController;

        private readonly SessionState _session;

        private readonly IServiceProvider _provider;

        public RegisterForm(UserController userController, SessionState session, IServiceProvider provider)
        {
            InitializeComponent();

            _userController = userController;
            _session = session;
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
                _session.Login(await _userController.RegisterAsync(username, password, name));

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

        private void SeePasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _passwordTextBox.UseSystemPasswordChar = !_seePasswordCheckBox.Checked;
        }

        private void SeeConfirmPasswordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _confirmPasswordTextBox.UseSystemPasswordChar = !_seeConfirmPasswordCheckBox.Checked;
        }
    }
}

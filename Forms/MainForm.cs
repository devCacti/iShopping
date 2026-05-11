namespace iShopping.Forms
{
    /// <summary>
    /// Será a janela principal de trabalho com o menu de acesso às restantes janelas. 
    /// Deverá apresentar uma lista das compras em aberto e permitir o acesso ao formulário do modo Compra.
    /// </summary>
    public partial class MainForm : Form
    {
        private readonly IServiceProvider _provider;

        public MainForm(IServiceProvider provider)
        {
            InitializeComponent();

            _provider = provider;
        }

        private void ItemTypesButton_Click(object sender, EventArgs e)
        {
            Program.NavigateTo<ProductTypesForm>(_provider);
        }
    }
}

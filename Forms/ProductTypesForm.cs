using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;

namespace iShopping.Forms
{
    public partial class ProductTypesForm : Form, ICrudForm<ProductType>
    {
        private readonly CrudFormHelper<ProductType, ProductTypeController> _crud;

        public Button NewButton => _newButton;

        public Button SaveButton => _saveButton;

        public Button EditButton => _editButton;

        public Button DeleteButton => _deleteButton;

        public DataGridView DataGridView => _productTypes;

        private readonly IServiceProvider _provider;

        public ProductTypesForm(ProductTypeController itemTypeController, IServiceProvider provider)
        {
            InitializeComponent();
            SetupGridView();

            _crud = new(this, itemTypeController);

            _crud.SelectedItem.ForceNotify();
            _crud.IsEditing.ForceNotify();
            _provider = provider;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await _crud.RefreshAsync();
        }

        private void SetupGridView()
        {
            _productTypes.AutoGenerateColumns = false;
            _productTypes.Columns.Clear();
            _productTypes.Columns.AddRange([
                new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill }
            ]);
        }

        public ProductType BuildEntity()
        {
            return new()
            {
                Name = _nameTextBox.Text.Trim(),
                Description = _descriptionTextBox.Text.Trim()
            };
        }

        public void ApplyFields(ProductType item)
        {
            item.Name = _nameTextBox.Text.Trim();
            item.Description = _descriptionTextBox.Text.Trim();
        }

        public void PopulateFields(ProductType item)
        {
            _nameTextBox.Text = item.Name;
            _descriptionTextBox.Text = item.Description;
        }

        public bool ValidateInput()
        {
            string name = _nameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de produto é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public void ClearFields()
        {
            _nameTextBox.Clear();
            _descriptionTextBox.Clear();
            _nameTextBox.Focus();

            _crud.IsEditing.Value = false;
            _crud.SelectedItem.Value = null;
        }

        private void ProductTypesForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Program.NavigateTo<MainForm>(_provider);
        }
    }
}
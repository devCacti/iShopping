using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Forms
{
    public partial class ProductsForm : Form, ICrudForm<Product>
    {
        private readonly CrudFormHelper<Product, ProductController> _crud;

        private readonly ProductTypeController _productTypeController;

        private readonly IServiceProvider _service;

        public Button NewButton => _newButton;

        public Button SaveButton => _saveButton;

        public Button EditButton => _editButton;

        public Button DeleteButton => _deleteButton;

        public DataGridView DataGridView => _products;

        public ProductsForm(ProductController productController, ProductTypeController productTypeController, IServiceProvider service)
        {
            InitializeComponent();
            SetupGridView();

            _crud = new(this, productController);
            _productTypeController = productTypeController;
            _service = service;

            _crud.Filter = FilterProduct;

            _crud.SelectedItem.ForceNotify();
            _crud.IsEditing.ForceNotify();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            await _crud.RefreshAsync();
            await LoadItemTypesAsync();
        }

        private void SetupGridView()
        {
            _products.AutoGenerateColumns = false;
            _products.Columns.Clear();
            _products.Columns.AddRange([
                new DataGridViewTextBoxColumn { HeaderText = "Nome", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Descrição", DataPropertyName = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Unidade de Medida", DataPropertyName = "MeasurementUnit", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Tipo de Produto", DataPropertyName = "ProductTypeName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill }
            ]);
        }

        private async Task LoadItemTypesAsync()
        {
            IEnumerable<ProductType> productTypes = await _productTypeController.QueryAll().ToListAsync();

            _productTypeComboBox.DataSource = productTypes;
            _productTypeComboBox.DisplayMember = "Name";
            _productTypeComboBox.ValueMember = "Id";
            _productTypeComboBox.SelectedIndex = -1;

            List<ProductTypeFilter> filters = [new("Todos", null), .. productTypes.Select(t => new ProductTypeFilter(t.Name, t))];

            _filterComboBox.DataSource = filters;
            _filterComboBox.DisplayMember = "Label";
            _filterComboBox.SelectedIndex = 0;
        }

        private bool FilterProduct(Product product)
        {
            if (_filterComboBox.SelectedItem is ProductTypeFilter filter && filter.ProductType != null)
                return product.ProductType == filter.ProductType;

            return true;
        }

        private async void FilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            await _crud.RefreshAsync();
        }

        public Product BuildEntity()
        {
            string name = _nameTextBox.Text.Trim();
            string measuringUnit = _measuringUnitTextBox.Text.Trim() ?? "unid.";

            if (_productTypeComboBox.SelectedItem is not ProductType productType)
                throw new InvalidOperationException("O tipo de produto é obrigatório.");

            return new()
            {
                Name = name,
                ProductType = productType,
                MeasurementUnit = measuringUnit
            };
        }

        public void ApplyFields(Product product)
        {
            string name = _nameTextBox.Text.Trim();
            string measuringUnit = _measuringUnitTextBox.Text.Trim() ?? "unid.";

            if (_productTypeComboBox.SelectedItem is not ProductType productType)
                throw new InvalidOperationException("O tipo de produto é obrigatório.");

            product.Name = name;
            product.ProductType = productType;
            product.MeasurementUnit = measuringUnit;
        }

        public void PopulateFields(Product product)
        {
            _nameTextBox.Text = product.Name;
            _productTypeComboBox.SelectedValue = product.ProductType;
            _measuringUnitTextBox.Text = product.MeasurementUnit;
        }

        public bool ValidateInput()
        {
            string name = _nameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de produto é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (_productTypeComboBox.SelectedItem is not ProductType)
            {
                MessageBox.Show("O tipo de produto é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public void ClearFields()
        {
            _nameTextBox.Clear();
            _productTypeComboBox.SelectedIndex = -1;
            _nameTextBox.Focus();
            _measuringUnitTextBox.Clear();

            _crud.IsEditing.Value = false;
            _crud.SelectedItem.Value = null;
        }

        private void ProductTypesButton_Click(object sender, EventArgs e)
        {
            Program.NavigateTo<ProductTypesForm>(_service);
        }

        private void ProductsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.NavigateTo<MainForm>(_service);
        }

        private record ProductTypeFilter(string Label, ProductType? ProductType);
    }
}
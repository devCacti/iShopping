using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;

namespace iShopping.Forms
{
    public partial class ItemsForm : Form, ICrudForm<Product>
    {
        private readonly CrudFormHelper<Product, ProductController> _crud;

        private readonly ProductTypeController _productTypeController;

        public Button NewButton => _newButton;
        public Button SaveButton => _saveButton;
        public Button EditButton => _editButton;
        public Button DeleteButton => _deleteButton;

        public DataGridView DataGridView => _items;

        public ItemsForm(ProductController productController, ProductTypeController productTypeController)
        {
            InitializeComponent();
            SetupGridView();

            _crud = new(this, productController);
            _productTypeController = productTypeController;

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
            _items.AutoGenerateColumns = false;
            _items.Columns.Clear();
            _items.Columns.AddRange([
                new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Item Type", DataPropertyName = "ItemTypeName", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill }
            ]);
        }

        private async Task LoadItemTypesAsync()
        {
            IEnumerable<ProductType> productTypes = await _productTypeController.GetAllAsync();

            _productTypeComboBox.DataSource = productTypes;
            _productTypeComboBox.DisplayMember = "Name";
            _productTypeComboBox.ValueMember = "Id";
            _productTypeComboBox.SelectedIndex = -1;

            List<ProductTypeFilter> filters = new List<ProductTypeFilter> { new("Todos", null) }
                .Concat(productTypes.Select(t => new ProductTypeFilter(t.Name, t)))
                .ToList();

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
            ProductType? itemType = _productTypeComboBox.SelectedItem as ProductType ?? new ProductType();

            return new()
            {
                Name = name,
                ProductType = itemType
            };
        }

        public void ApplyFields(Product product)
        {
            string name = _nameTextBox.Text.Trim();
            ProductType? itemType = _productTypeComboBox.SelectedItem as ProductType ?? new ProductType();

            product.Name = name;
            product.ProductType = itemType;
        }

        public void PopulateFields(Product product)
        {
            _nameTextBox.Text = product.Name;
            _productTypeComboBox.SelectedValue = product.ProductType;
        }

        public bool ValidateInput()
        {
            string name = _nameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (_productTypeComboBox.SelectedItem is not ProductType)
            {
                MessageBox.Show("O tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public void ClearFields()
        {
            _nameTextBox.Clear();
            _productTypeComboBox.SelectedIndex = -1;
            _nameTextBox.Focus();

            _crud.IsEditing.Value = false;
            _crud.SelectedItem.Value = null;
        }

        private record ProductTypeFilter(string Label, ProductType? ProductType);
    }
}
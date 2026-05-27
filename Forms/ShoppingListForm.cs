using iShopping.Controllers;
using iShopping.Data;
using iShopping.Data.Models;
using iShopping.Data.Models.Base;
using Microsoft.EntityFrameworkCore;
using System.Runtime.CompilerServices;

namespace iShopping.Forms
{
    /// <summary>
    /// Neste formulário o utilizador acede aos dados de uma compra em aberto, 
    /// onde pode ir indicando os itens adquiridos, a quantidade e preço unitário. 
    /// Pode ainda adicionar produtos não previstos. 
    /// Concluída a compra, deve fechar a mesma ainda nesta janela.
    /// </summary
    public partial class ShoppingListForm : Form
    {
        private readonly IServiceProvider _provider;
        private readonly SessionState _session;
        private readonly AppDbContext _db;
        private readonly ShoppingListController _shoppingListController;

        private List<IItem> _items = new();
        private ShoppingList _currentShoppingList = new ShoppingList { Name = "New List" };
        private ShoppingListFormMode _mode = ShoppingListFormMode.Edit;


        private CancellationTokenSource? _debounceToken;


        public ShoppingListForm(AppDbContext db, ShoppingListController shoppingListController, SessionState session, IServiceProvider provider)
        {
            InitializeComponent();

            _provider = provider;
            _session = session;
            _db = db;
            _shoppingListController = shoppingListController;

            if (_session.CurrentUser == null) Program.NavigateTo<LoginForm>(_provider);
        }
        private async void ShoppingListForm_Load(object sender, EventArgs e)
        {
            try
            {
                _currentShoppingList = await _db.ShoppingLists.FirstOrDefaultAsync() ?? new ShoppingList { Name = "New List" };

                _newAndSaveListButton.Enabled = false;

                LoadProductTypes();
                LoadProducts(_productTypesComboBox.SelectedItem as ProductType);
                LoadShoppingLists();
            }
            catch
            {
                Console.WriteLine("An Error Occurred while loading the shopping list.");
            }
        }

        private void LoadShoppingLists(bool keepSelection = true)
        {
            ShoppingList currentShoppingList = _currentShoppingList;

            var shoppingLists = _shoppingListController.GetAllLists();
            shoppingLists.Add(new ShoppingList { Name = "New List" });
            _shoppingListsComboBox.DataSource = shoppingLists; // Da trigger do SelectedIndexChanged, por isso é importante definir o DataSource antes de tentar manter a seleção
            _shoppingListsComboBox.DisplayMember = nameof(ShoppingList.Name);

            _currentShoppingList = currentShoppingList;

            if (keepSelection && _currentShoppingList != null)
            {
                _shoppingListsComboBox.SelectedItem = _shoppingListsComboBox.Items.Cast<ShoppingList>()
                    .FirstOrDefault(sl => sl.Name == _currentShoppingList.Name)
                    ?? _shoppingListsComboBox.Items.Cast<ShoppingList>().FirstOrDefault(sl => sl.Name == "New List");
            }
        }

        private void LoadProducts(ProductType? productType)
        {
            // Se não tiver valor, sai da função
            if (productType == null) return;

            // Carrega todos os produtos consoante o tipo de produto escolhido
            var products = _db.Products.Where(p => p.ProductTypeId == productType.Id).ToList();
            _productsComboBox.DataSource = products;
            _productsComboBox.DisplayMember = nameof(Product.Name);
            _productsComboBox.SelectedIndex = 0;
        }

        private void LoadProductTypes()
        {
            // Carrega todos os tipos de produtos
            var productTypes = _db.ProductTypes.ToList();
            _productTypesComboBox.DataSource = productTypes;
            _productTypesComboBox.DisplayMember = nameof(ProductType.Name);
        }

        private void LoadItems(List<IItem> items)
        {
            // Limpa o flowLayoutPanel
            _listItemsFLP.Controls.Clear();

            // Nova lista do product item control
            List<ProductItemControl> products = new();

            // Para cada item, criar uma instancia do product item control
            foreach (var item in items)
            {
                var productItemControl = new ProductItemControl(item, _db);
                productItemControl.ItemChanged += ItemChanged;
                productItemControl.DeleteItem += ItemDeleted;
                products.Add(productItemControl);
            }

            // Adicionar todos os product item controls ao flow layout panel
            _listItemsFLP.Controls.AddRange(products.ToArray());

            // Configurar a barra de progresso
            _listCompletionProgressBar.Maximum = items.Count(i => i is PlannedItem);
            _listCompletionProgressBar.Value = products.Count(p => p.IsChecked);
        }

        private async void ItemChanged(object? sender, EventArgs e)
        {
            ProductItemControl? senderControl = sender as ProductItemControl;

            if (senderControl == null || senderControl.Item == null)
            {
                MessageBox.Show("An error occurred while trying to update the item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int controlCount = 0;
            int numberOfCheckedItems = 0;

            if (senderControl.Item is PlannedItem plannedItem)
            {
                PlannedItem dbItem = await _db.PlannedItems.FirstOrDefaultAsync(pi => pi.Id == plannedItem.Id) ?? throw new InvalidOperationException("Item not found in the database.");
                dbItem.Acquired = senderControl.IsChecked;
                _db.Update(plannedItem);
                _db.SaveChanges();
            }

            foreach (Control control in _listItemsFLP.Controls)
            {
                if (control is ProductItemControl productItemControl)
                {
                    if (productItemControl.Item is PlannedItem)
                        controlCount++;

                    if (productItemControl.IsChecked)
                        numberOfCheckedItems++;
                }
            }

            _listCompletionProgressBar.Maximum = controlCount;
            _listCompletionProgressBar.Value = numberOfCheckedItems;
        }

        private async void ItemDeleted(object? sender, EventArgs e)
        {
            ProductItemControl? control = sender as ProductItemControl;

            if (control == null || control.Item == null)
            {
                MessageBox.Show("An error occurred while trying to delete the item.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _listItemsFLP.Controls.Remove(control);

            _db.Remove(control.Item);
            _db.SaveChanges();
        }

        private void ProductsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_productsComboBox.SelectedItem is Product selectedProduct)
            {
                _productMeasuringUnitLabel.Text = selectedProduct.MeasurementUnit;
                _itemPricePerProductUnitLabel.Text = $"€ / {selectedProduct.MeasurementUnit}";
            }
            else
            {
                _productMeasuringUnitLabel.Text = "???";
                _itemPricePerProductUnitLabel.Text = "€ / ???";
            }
        }

        private async void AddItemButton_Click(object sender, EventArgs e)
        {
            Product itemProduct = await _db.Products.FirstOrDefaultAsync(p => p.Id == ((Product)_productsComboBox.SelectedValue!).Id) ?? throw new InvalidOperationException("Selected product not found in the database.");

            IItem newItem;

            if (_mode == ShoppingListFormMode.Shop)
            {
                newItem = new UnplannedItem
                {
                    Product = itemProduct,
                    Quantity = _itemQuantityNUpDown.Value,
                    UnitPrice = _itemPricePerMeasureUnitNUpDown.Value,
                };
            }
            else
            {
                newItem = new PlannedItem
                {
                    Product = itemProduct,
                    Quantity = _itemQuantityNUpDown.Value,
                    PlannedQuantity = _itemQuantityNUpDown.Value,
                    UnitPrice = _itemPricePerMeasureUnitNUpDown.Value,
                    Acquired = false
                };
            }

            _items.Add(newItem);
            if (await _shoppingListController.AddItemToListAsync(_currentShoppingList, newItem, _db) == null)
            {
                MessageBox.Show("An error occurred while adding the item to the shopping list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            var productItemControl = new ProductItemControl(newItem, _db);
            productItemControl.ItemChanged += ItemChanged;
            productItemControl.DeleteItem += ItemDeleted;

            _listItemsFLP.Controls.Add(productItemControl);
        }

        private void ShoppingListForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.NavigateTo<MainForm>(_provider);
        }

        private async void NewAndSaveListButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_shoppingListsComboBox.Text))
            {
                if (_currentShoppingList.Name == "New List" && _shoppingListsComboBox.Text != "New List")
                {
                    _currentShoppingList = await _shoppingListController.CreateNewListAsync(_shoppingListsComboBox.Text, _session);
                }
                else if (_currentShoppingList.Name != "New List")
                {
                    _currentShoppingList.Name = _shoppingListsComboBox.Text;
                    await _shoppingListController.UpdateAsync(_currentShoppingList);
                }
            }
            LoadShoppingLists();
        }

        private async void ShoppingListsComboBox_TextChanged(object sender, EventArgs e)
        {
            ConfigureNewAndSaveButton();
        }

        private async void ShoppingListsComboBox_IndexChanged(object sender, EventArgs e)
        {
            _currentShoppingList = _shoppingListsComboBox.SelectedItem as ShoppingList ?? throw new InvalidOperationException("Selected item is not a valid shopping list.");

            _items = ShoppingListController.GetItemsFromList(_currentShoppingList);

            LoadItems(_items);
            ConfigureNewAndSaveButton();
        }

        private async void ConfigureNewAndSaveButton()
        {
            _debounceToken?.Cancel();
            _debounceToken = new CancellationTokenSource();
            CancellationToken token = _debounceToken.Token;

            bool isNameEmpty = string.IsNullOrWhiteSpace(_shoppingListsComboBox.Text);
            bool nameExists = await _shoppingListController.ListExistsWithName(_shoppingListsComboBox.Text, token);
            bool isCurrentListNull = _shoppingListsComboBox.Text == "New List";
            bool enabled = !isNameEmpty && !nameExists;

            _newAndSaveListButton.Enabled = enabled && !isCurrentListNull;
            _newAndSaveListButton.Text = enabled && _currentShoppingList.Name == "New List" ? "New List" : "Save List";
        }

        private void ShopModeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _mode = _shopModeCheckBox.Checked ? ShoppingListFormMode.Shop : ShoppingListFormMode.Edit;
            _shoppingListsComboBox.Enabled = _mode == ShoppingListFormMode.Edit;

            foreach (Control control in _listItemsFLP.Controls)
            {
                if (control is ProductItemControl productItemControl)
                {
                    productItemControl.Mode = _mode;
                }
            }
        }

        private void ProductTypesComboBox_IndexChanged(object sender, EventArgs e)
        {
            var productType = _productTypesComboBox.SelectedItem as ProductType;

            LoadProducts(productType);
        }
    }

    public enum ShoppingListFormMode
    {
        Edit,
        Shop
    }
}
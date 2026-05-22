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
    /// </summary>
    public partial class ShoppingListForm : Form
    {
        private readonly IServiceProvider _provider;
        private readonly SessionState _session;
        private readonly AppDbContext _db;
        private readonly ShoppingListController _shoppingListController;

        private List<IItem>? _items;
        private ShoppingList? _currentShoppingList;
        private readonly User _currentUser;

        private CancellationTokenSource? _debounceToken;


        public ShoppingListForm(AppDbContext db, ShoppingListController shoppingListController, SessionState session, IServiceProvider provider)
        {
            InitializeComponent();

            _provider = provider;
            _session = session;
            _db = db;
            _shoppingListController = shoppingListController;

            try
            {
                _currentUser = _session.CurrentUser!;
            }
            catch
            {
                _currentUser = new User { Username = "NoName", PasswordHash = "NoHash" };
                Program.NavigateTo<LoginForm>(_provider);
            }
        }
        private async void ShoppingListForm_Load(object sender, EventArgs e)
        {
            try
            {
                _currentShoppingList = await _db.ShoppingLists.FirstOrDefaultAsync();

                _newAndSaveListButton.Enabled = false;

                _items = await _shoppingListController.GetItemsByListAsync(_currentShoppingList);
                LoadItems(_items);
                LoadProductsToProductsComboBox();
                LoadShoppingListsToShoppingListsComboBox();
            }
            catch
            {
                Console.WriteLine("An Error Occurred while loading the shopping list.");
            }
        }

        private void LoadShoppingListsToShoppingListsComboBox(bool keepSelection = true)
        {
            var shoppingLists = _shoppingListController.GetAllLists();
            shoppingLists.Add(new ShoppingList { Name = "New List" });
            _shoppingListsComboBox.DataSource = shoppingLists;
            _shoppingListsComboBox.DisplayMember = nameof(ShoppingList.Name);

            if (keepSelection && _currentShoppingList != null)
            {
                _shoppingListsComboBox.SelectedItem = shoppingLists.FirstOrDefault(sl => sl.Id == _currentShoppingList.Id);
            }
        }

        private void LoadProductsToProductsComboBox()
        {
            var products = _db.Products.ToList();
            _productsComboBox.DataSource = products;
            _productsComboBox.DisplayMember = nameof(Product.Name);
        }

        private void LoadItems(List<IItem> items)
        {
            _listItemsfLP.Controls.Clear();

            foreach (var item in items)
            {
                if (item is not PlannedItem) continue;

                var productItemControl = new ProductItemControl(ItemChanged!, (PlannedItem)item);
                _listItemsfLP.Controls.Add(productItemControl);
            }
        }

        private void ItemChanged(object sender, EventArgs e)
        {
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

        private void AddItemButton_Click(object sender, EventArgs e)
        {
            PlannedItem newItem = new PlannedItem
            {
                Product = (Product)_productsComboBox.SelectedValue!,
                Quantity = _itemQuantityNUpDown.Value,
                PlannedQuantity = _itemQuantityNUpDown.Value,
                UnitPrice = _itemPricePerMeasureUnitNUpDown.Value,
                Acquired = false
            };
        }

        private void ShoppingListForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.NavigateTo<MainForm>(_provider);
        }

        private async void NewAndSaveListButton_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(_shoppingListsComboBox.Text))
            {
                if (_currentShoppingList != null)
                {
                    _currentShoppingList.Name = _shoppingListsComboBox.Text;
                    await _shoppingListController.UpdateAsync(_currentShoppingList);
                }
                else if (_shoppingListsComboBox.Text != "New List")
                    _currentShoppingList = await _shoppingListController.CreateNewListAsync(_shoppingListsComboBox.Text, _session);
            }
            LoadShoppingListsToShoppingListsComboBox();
        }

        private async void ShoppingListsComboBox_TextChanged(object sender, EventArgs e)
        {
            ConfigureNewAndSaveButton();
        }

        private void ShoppingListsComboBox_IndexChanged(object sender, EventArgs e)
        {
            _currentShoppingList = _shoppingListsComboBox.SelectedItem as ShoppingList;
        }

        private async void ConfigureNewAndSaveButton()
        {
            _debounceToken?.Cancel();
            _debounceToken = new CancellationTokenSource();
            CancellationToken token = _debounceToken.Token;

            bool isNameEmpty = string.IsNullOrWhiteSpace(_shoppingListsComboBox.Text);
            bool nameExists = await _shoppingListController.ListExistsWithName(_shoppingListsComboBox.Text, token);
            bool isCurrentListNull = !await _shoppingListController.ListExistsWithName(_currentShoppingList!.Name ?? string.Empty, token);
            bool enabled = !isNameEmpty && !nameExists;

            _newAndSaveListButton.Enabled = enabled;
            _newAndSaveListButton.Text = enabled && isCurrentListNull ? "New List" : "Save List";
        }
    }
}
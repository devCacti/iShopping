using iShopping.Controllers;
using iShopping.Data;
using iShopping.Data.Models;
using iShopping.Data.Models.Base;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Forms
{
    public partial class ShoppingListForm : Form
    {
        private readonly IServiceProvider _provider;

        private readonly SessionState _session;

        private readonly ShoppingListController _shoppingListController;

        private readonly BudgetController _budgetController;

        private readonly ProductTypeController _productTypeController;

        private readonly ProductController _productController;

        private readonly CsvExporter _csvExporter;

        private readonly AppDbContext _db;

        private ShoppingList? _currentShoppingList;

        private Mode _mode = Mode.Plan;

        public ShoppingListForm(
            IServiceProvider provider,
            SessionState session,
            ShoppingListController shoppingListController,
            BudgetController budgetController,
            ProductTypeController productTypeController,
            ProductController productController,
            CsvExporter csvExporter,
            AppDbContext db)
        {
            InitializeComponent();

            _provider = provider;
            _session = session;
            _shoppingListController = shoppingListController;
            _budgetController = budgetController;
            _productTypeController = productTypeController;
            _productController = productController;
            _csvExporter = csvExporter;
            _db = db;
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            try
            {
                LoadShoppingLists();
                LoadProductTypes();

                if (_productTypesComboBox.SelectedItem is ProductType selectedProductType)
                {
                    LoadProducts(selectedProductType);
                }
            }
            catch (Exception)
            {
                MessageBox.Show($"Um erro ocorreu ao carregar as listas de compras.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);

            Program.NavigateTo<MainForm>(_provider);
        }

        private async void AddItemButton_Click(object sender, EventArgs e)
        {
            if (!TryValidateItemInput(out string errorMessage, out ShoppingList list, out Product selectedProduct))
            {
                MessageBox.Show(errorMessage, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Item newItem = CreateItem(selectedProduct);

            try
            {
                await _shoppingListController.AddItemAsync(list, newItem);
            }
            catch (Exception)
            {
                MessageBox.Show("An error occurred while adding the item to the shopping list.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AddItemControl(newItem);
        }

        private async void ItemRemoveButtonClicked(ProductItemControl sender, Item item)
        {
            if (_currentShoppingList == null)
            {
                throw new InvalidOperationException("No shopping list is currently selected.");
            }

            try
            {
                await _shoppingListController.RemoveItemAsync(_currentShoppingList, item);

                if (item is PlannedItem)
                {
                    _plannedItemsPanel.Controls.Remove(sender);

                    RefreshProgressBar(_currentShoppingList.PlannedItems);
                }
                else if (item is UnplannedItem)
                {
                    _unplannedItemsPanel.Controls.Remove(sender);
                }
            }
            catch (Exception)
            {
                MessageBox.Show("Um erro ocorreu ao tentar apagar o item da lista de compras.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ItemAcquiredChanged(ProductItemControl sender, Item item, bool acquired)
        {
            if (item is not PlannedItem plannedItem)
            {
                throw new InvalidOperationException("Only planned items can have their acquired status changed. " +
                    $"This should not have been called. If it did the issue is in the {nameof(ProductItemControl)}");
            }

            if (_currentShoppingList == null)
            {
                throw new ArgumentNullException(nameof(_currentShoppingList));
            }

            try
            {
                plannedItem.Acquired = acquired;

                _db.Update(plannedItem);

                // SaveChanges should not be async, it will cause race conditions if Async
                // because this method is called at every "ProductItemControl" constructor.
                _db.SaveChanges();

                RefreshProgressBar(_currentShoppingList.PlannedItems);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao obter o estado de compra do item. {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ProductTypesComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_productTypesComboBox.SelectedItem is ProductType selectedProductType)
            {
                LoadProducts(selectedProductType);
            }
        }

        private void ProductsComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_productsComboBox.SelectedItem is Product selectedProduct)
            {
                _unitLabel.Text = selectedProduct.MeasurementUnit;
                _pricePerUnitLabel.Text = $"€ / {selectedProduct.MeasurementUnit}";
            }
            else
            {
                _unitLabel.Text = "N/A";
                _pricePerUnitLabel.Text = "€ / N/A";
            }
        }

        private async void ShoppingListsListView_SelectedIndexChanged(object sender, EventArgs e)
        {
            ShoppingList? selectedList = _shoppingListsListView.SelectedItems.Count > 0
                ? _shoppingListsListView.SelectedItems[0].Tag as ShoppingList
                : null;

            _currentShoppingList = selectedList;

            if (selectedList == null)
            {
                return;
            }

            LoadItems(selectedList.PlannedItems, selectedList.UnplannedItems);
            UpdateControls(selectedList.IsClosed);

            // Atualiza as labels e o textbox com as informações da lista selecionada.
            _shoppingListNameLabel.Text = selectedList.Name;
            _listStatusLabel.Text = $"Estado: {(selectedList.IsClosed ? "Fechada" : "Aberta")}";
            _listCreatedAtLabel.Text = $"Criada a: {selectedList.CreatedAt:g}";
            _listNameTextBox.Text = selectedList.Name;

            _updateListButton.Enabled = false;

            // Ativa as labels de "Fechada a" e "Fechada por" apenas se a lista estiver fechada.
            _closedAtLabel.Visible = selectedList.IsClosed;
            _closedByLabel.Visible = selectedList.IsClosed;

            if (selectedList.IsClosed)
            {
                _closedAtLabel.Text = $"Fechada a: {selectedList.ClosedAt:g}";
                _closedByLabel.Text = $"Fechada por: {selectedList.ClosedBy?.Name ?? "Desconecido"}";
            }
            else
            {
                _closedAtLabel.Text = string.Empty;
                _closedByLabel.Text = string.Empty;
            }

            // Atualiza o valor gasto e orçamento da lista.

            decimal spentAmount = await _shoppingListController.GetSpentAmountAsync(selectedList);
            decimal monthlySpentAmount = await _shoppingListController.GetMonthlySpentAmountAsync(selectedList.CreatedAt);

            Budget? budget = await _budgetController.GetBudgetAsync(selectedList.CreatedAt);

            _spentAmountLabel.Text = $"Total: €{spentAmount:F2}";

            if (budget != null)
            {
                _monthlySpentLabel.Text = $"Orçamento: {monthlySpentAmount:F2}€/{budget.MaxValue:F2}€";
                _monthlySpentLabel.ForeColor = monthlySpentAmount > budget.MaxValue ? Color.Red : SystemColors.ControlText;

                _budgetLeftLabel.Text = $"Orçamento restante: €{budget.MaxValue - monthlySpentAmount:F2}";
                _budgetLeftLabel.ForeColor = monthlySpentAmount > budget.MaxValue ? Color.Red : SystemColors.ControlText;
            }
            else
            {
                _monthlySpentLabel.Text = "Orçamento: Não definido";
                _monthlySpentLabel.ForeColor = SystemColors.ControlText;

                _budgetLeftLabel.Text = "Orçamento restante: N/A";
                _budgetLeftLabel.ForeColor = SystemColors.ControlText;
            }
        }

        private void CloseListButton_Click(object sender, EventArgs e)
        {
            if (_currentShoppingList != null)
            {
                try
                {
                    _currentShoppingList.ClosedAt = DateTime.Now;
                    _currentShoppingList.ClosedBy = _session.CurrentUser;

                    _db.Update(_currentShoppingList);
                    _db.SaveChanges();

                    // This is to refresh the "ListView" control and update the "status" column for the closed list.
                    LoadShoppingLists();

                    // Refresh the controls to reflect the fact that the list is now closed.
                    UpdateControls(readOnly: true);
                }
                catch (Exception)
                {
                    MessageBox.Show("Ocorreu um erro ao fechar a lista.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void ShopModeCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            _mode = _shopModeCheckBox.Checked ? Mode.Shop : Mode.Plan;
            _shopModeCheckBox.Text = _shopModeCheckBox.Checked ? "Modo Compra" : "Modo Planeamento";

            // This makes it so that when switching to "Plan Mode" the planned items will show the
            // "Acquired" checkbox and when switching back to "Shop Mode" the checkbox will be hidden.
            foreach (Control control in _plannedItemsPanel.Controls)
            {
                if (control is ProductItemControl itemControl)
                {
                    itemControl.Mode = _mode;
                }
            }
        }

        private void ListNameTextBox_TextChanged(object sender, EventArgs e)
        {
            _updateListButton.Enabled = true;
        }

        private async void UpdateListButton_Click(object sender, EventArgs e)
        {
            if (_currentShoppingList == null)
            {
                MessageBox.Show("Nenhuma lista de compras selecionada para atualizar.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = _currentShoppingList.Name.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome não pode estar vazio.");
                return;
            }

            _currentShoppingList.Name = name;

            await _shoppingListController.UpdateAsync(_currentShoppingList);
        }

        private async void AddListButton_Click(object sender, EventArgs e)
        {
            string name = _listNameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome da lista não pode estar vazio.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            ShoppingList newList = await _shoppingListController.CreateNewListAsync(name);

            LoadShoppingLists();

            // Select the newly created list in the ListView.

            int newListIndex = _shoppingListsListView.Items.Cast<ListViewItem>().ToList().FindIndex(item => item.Tag == newList);

            if (newListIndex != -1)
            {
                _shoppingListsListView.Items[newListIndex].Selected = true;
                _shoppingListsListView.Select();
            }
        }

        private async void ExportButton_Click(object sender, EventArgs e)
        {
            if (_session.CurrentUser == null)
            {
                MessageBox.Show("Nenhum utilizador autenticado. Por favor, faça login para exportar as listas de compras.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            await _csvExporter.ExportButton_Click(_session.CurrentUser);
        }

        #region Helper Methods

        private void LoadShoppingLists()
        {
            List<ShoppingList> allLists = [.. _shoppingListController.QueryAll()
                .Include(s => s.PlannedItems).ThenInclude(i => i.Product)
                .Include(s => s.UnplannedItems).ThenInclude(i => i.Product)
                .Include(s => s.ClosedBy)];

            _shoppingListsListView.Clear();

            // Configure columns.
            _shoppingListsListView.View = View.Details;
            _shoppingListsListView.Columns.Add("Name", 150);
            _shoppingListsListView.Columns.Add("Status", 80);

            foreach (ShoppingList list in allLists)
            {
                ListViewItem item = new(list.Name);

                item.SubItems.Add(list.IsClosed ? "Closed" : "Open");

                // Store object reference
                item.Tag = list;

                _shoppingListsListView.Items.Add(item);
            }

            // Select first item, this will then trigger the SelectedIndexChanged event and load the items for that list
            if (_shoppingListsListView.Items.Count > 0)
            {
                _shoppingListsListView.Items[0].Selected = true;
            }
        }

        private void LoadProductTypes()
        {
            List<ProductType> productTypes = [.. _productTypeController.QueryAll()];

            _productTypesComboBox.DataSource = productTypes;
            _productTypesComboBox.DisplayMember = nameof(ProductType.Name);
            _productTypesComboBox.SelectedIndex = 0;
        }

        private void LoadProducts(ProductType type)
        {
            List<Product> products = [.. _productController.QueryAll().Where(p => p.ProductType == type)];

            _productsComboBox.DataSource = products;
            _productsComboBox.DisplayMember = nameof(Product.Name);
            _productsComboBox.SelectedIndex = -1;
        }

        private void LoadItems(IEnumerable<PlannedItem> plannedItems, IEnumerable<UnplannedItem> unplannedItems)
        {
            _plannedItemsPanel.Controls.Clear();
            _unplannedItemsPanel.Controls.Clear();

            foreach (PlannedItem item in plannedItems)
            {
                ProductItemControl control = new(item, _mode, readOnly: item.ShoppingList.IsClosed);
                control.AcquiredChanged += ItemAcquiredChanged;
                control.RemoveButtonClicked += ItemRemoveButtonClicked;

                _plannedItemsPanel.Controls.Add(control);
            }

            foreach (UnplannedItem item in unplannedItems)
            {
                ProductItemControl control = new(item, _mode, readOnly: item.ShoppingList.IsClosed);
                control.RemoveButtonClicked += ItemRemoveButtonClicked;

                _unplannedItemsPanel.Controls.Add(control);
            }

            RefreshProgressBar(plannedItems);
        }

        private bool TryValidateItemInput(out string errorMessage, out ShoppingList list, out Product selectedProduct)
        {
            selectedProduct = (Product)_productsComboBox.SelectedItem!;
            list = _currentShoppingList!;

            if (_productsComboBox.SelectedItem is not Product)
            {
                errorMessage = "Selecione um produto válido antes de adicionar um item.";
                return false;
            }

            if (_currentShoppingList == null)
            {
                errorMessage = "Selecione uma lista de compras antes de adicionar um item.";
                return false;
            }

            if (_quantityUpDown.Value <= 0)
            {
                errorMessage = "Selecione uma quantidade maior que 0.";
                return false;
            }

            if (_priceUpDown.Value <= 0)
            {
                errorMessage = "Selecione um preço unitário maior que 0.";
                return false;
            }

            errorMessage = string.Empty;
            return true;
        }

        private Item CreateItem(Product selectedProduct)
        {
            if (_mode == Mode.Shop)
            {
                return new UnplannedItem
                {
                    Product = selectedProduct,
                    Quantity = _quantityUpDown.Value,
                    UnitPrice = _priceUpDown.Value,
                    Notes = _notesTextBox.Text
                };
            }

            // TODO: Review - Why does a planned item have a "Quantity" and a "PlannedQuantity"?

            return new PlannedItem
            {
                Product = selectedProduct,
                Quantity = _quantityUpDown.Value,
                PlannedQuantity = _quantityUpDown.Value,
                UnitPrice = _priceUpDown.Value,
                Acquired = false
            };
        }

        private void AddItemControl(Item item)
        {
            ProductItemControl control = new(item, _mode, readOnly: false);

            if (item is PlannedItem)
            {
                control.AcquiredChanged += ItemAcquiredChanged;
                control.RemoveButtonClicked += ItemRemoveButtonClicked;

                _plannedItemsPanel.Controls.Add(control);
            }
            else if (item is UnplannedItem)
            {
                control.RemoveButtonClicked += ItemRemoveButtonClicked;

                _unplannedItemsPanel.Controls.Add(control);
            }
        }

        private void RefreshProgressBar(IEnumerable<PlannedItem> plannedItems)
        {
            _listCompletionProgressBar.Maximum = plannedItems.Count();
            _listCompletionProgressBar.Value = plannedItems.Count(i => i.Acquired);
        }

        private void UpdateControls(bool readOnly)
        {
            _closeListButton.Enabled = !readOnly;
            _shopModeCheckBox.Enabled = !readOnly;

            _addItemButton.Enabled = !readOnly;
            _notesTextBox.Enabled = !readOnly;

            _productTypesComboBox.Enabled = !readOnly;
            _productsComboBox.Enabled = !readOnly;

            _priceUpDown.Enabled = !readOnly;
            _quantityUpDown.Enabled = !readOnly;
        }

        #endregion

        public enum Mode
        {
            // This mode is for when the user is creating or editing a shopping list. 
            // In this mode the user can add planned items.
            Plan,

            // This mode is for when the user is shopping. 
            // In this mode the user can view the items in the list, mark them as acquired and add unplanned items.
            Shop
        }
    }
}
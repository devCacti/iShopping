using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;

namespace iShopping.Forms
{
    public partial class ItemsForm : Form, ICrudForm<Item>
    {
        private readonly CrudFormHelper<Item, ItemController> _crud;

        private readonly ItemTypeController _itemTypeController;

        public Button NewButton => _newButton;

        public Button SaveButton => _saveButton;

        public Button EditButton => _editButton;

        public Button DeleteButton => _deleteButton;

        public DataGridView DataGridView => _items;

        public ItemsForm(ItemController itemController, ItemTypeController itemTypeController)
        {
            InitializeComponent();
            SetupGridView();

            _crud = new(this, itemController);
            _itemTypeController = itemTypeController;

            _crud.Filter = FilterItem;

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
            IEnumerable<ItemType> itemTypes = await _itemTypeController.GetAllAsync();

            _itemTypeComboBox.DataSource = itemTypes;
            _itemTypeComboBox.DisplayMember = "Name";
            _itemTypeComboBox.ValueMember = "Id";
            _itemTypeComboBox.SelectedIndex = -1;

            List<ItemTypeFilter> filters = new List<ItemTypeFilter> { new("Todos", null) }
                .Concat(itemTypes.Select(t => new ItemTypeFilter(t.Name, t)))
                .ToList();

            _filterComboBox.DataSource = filters;
            _filterComboBox.DisplayMember = "Label";
            _filterComboBox.SelectedIndex = 0;
        }

        private bool FilterItem(Item item)
        {
            if (_filterComboBox.SelectedItem is ItemTypeFilter filter && filter.ItemType != null)
                return item.ItemTypeId == filter.ItemType.Id;

            return true;
        }

        private async void FilterComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            await _crud.RefreshAsync();
        }

        public Item BuildEntity()
        {
            string name = _nameTextBox.Text.Trim();
            ItemType? itemType = _itemTypeComboBox.SelectedItem as ItemType;

            return new()
            {
                Name = name,
                ItemTypeId = itemType!.Id,
            };
        }

        public void ApplyFields(Item item)
        {
            string name = _nameTextBox.Text.Trim();
            ItemType? itemType = _itemTypeComboBox.SelectedItem as ItemType;

            item.Name = name;
            item.ItemTypeId = itemType!.Id;
        }

        public void PopulateFields(Item item)
        {
            _nameTextBox.Text = item.Name;
            _itemTypeComboBox.SelectedValue = item.ItemTypeId;
        }

        public bool ValidateInput()
        {
            string name = _nameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (_itemTypeComboBox.SelectedItem is not ItemType)
            {
                MessageBox.Show("O tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public void ClearFields()
        {
            _nameTextBox.Clear();
            _itemTypeComboBox.SelectedIndex = -1;
            _nameTextBox.Focus();

            _crud.IsEditing.Value = false;
            _crud.SelectedItem.Value = null;
        }

        private record ItemTypeFilter(string Label, ItemType? ItemType);
    }
}
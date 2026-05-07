using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;

namespace iShopping.Forms
{
    public partial class ItemTypesForm : Form, ICrudForm<ItemType>
    {
        private readonly ItemTypeController _itemTypeController;

        private readonly CrudFormHelper<ItemType> _crud;

        public Button NewButton => _newButton;

        public Button SaveButton => _saveButton;

        public Button EditButton => _editButton;

        public Button DeleteButton => _deleteButton;

        public DataGridView DataGridView => _itemTypes;

        public ItemTypesForm(ItemTypeController itemTypeController)
        {
            InitializeComponent();
            SetupGridView();

            _itemTypeController = itemTypeController;
            _crud = new(this);

            _crud.SelectedItem.ForceNotify();
            _crud.IsEditing.ForceNotify();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await RefreshAsync();
        }

        #region Helpers

        private void SetupGridView()
        {
            _itemTypes.AutoGenerateColumns = false;
            _itemTypes.Columns.Clear();
            _itemTypes.Columns.AddRange([
                new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill }
            ]);
        }

        public async Task AddAsync()
        {
            string name = _nameTextBox.Text.Trim();
            string description = _descriptionTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            await _itemTypeController.AddAsync(new ItemType
            {
                Name = name,
                Description = description,
            });
        }

        public async Task UpdateAsync(ItemType item)
        {
            string name = _nameTextBox.Text.Trim();
            string description = _descriptionTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            item.Name = name;
            item.Description = description;

            await _itemTypeController.UpdateAsync(item);
        }

        public async Task DeleteAsync(ItemType item)
        {
            await _itemTypeController.DeleteAsync(item.Id);
        }

        public async Task RefreshAsync()
        {
            _itemTypes.DataSource = await _itemTypeController.GetAllAsync();
            _itemTypes.Refresh();
        }

        public void PopulateFields(ItemType item)
        {
            _nameTextBox.Text = item.Name;
            _descriptionTextBox.Text = item.Description;
        }

        public void ClearFields()
        {
            _nameTextBox.Clear();
            _descriptionTextBox.Clear();
            _nameTextBox.Focus();

            _crud.IsEditing.Value = false;
            _crud.SelectedItem.Value = null;
        }

        #endregion
    }
}

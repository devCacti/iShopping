using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;

namespace iShopping.Forms
{
    public partial class ItemTypesForm : Form, ICrudForm<ItemType>
    {
        private readonly CrudFormHelper<ItemType, ItemTypeController> _crud;

        public Button NewButton => _newButton;

        public Button SaveButton => _saveButton;

        public Button EditButton => _editButton;

        public Button DeleteButton => _deleteButton;

        public DataGridView DataGridView => _itemTypes;

        public ItemTypesForm(ItemTypeController itemTypeController)
        {
            InitializeComponent();
            SetupGridView();

            _crud = new(this, itemTypeController);

            _crud.SelectedItem.ForceNotify();
            _crud.IsEditing.ForceNotify();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await _crud.RefreshAsync();
        }

        private void SetupGridView()
        {
            _itemTypes.AutoGenerateColumns = false;
            _itemTypes.Columns.Clear();
            _itemTypes.Columns.AddRange([
                new DataGridViewTextBoxColumn { HeaderText = "Name", DataPropertyName = "Name", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill },
                new DataGridViewTextBoxColumn { HeaderText = "Description", DataPropertyName = "Description", AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill }
            ]);
        }

        public ItemType BuildEntity()
        {
            return new()
            {
                Name = _nameTextBox.Text.Trim(),
                Description = _descriptionTextBox.Text.Trim()
            };
        }

        public void ApplyFields(ItemType item)
        {
            item.Name = _nameTextBox.Text.Trim();
            item.Description = _descriptionTextBox.Text.Trim();
        }

        public void PopulateFields(ItemType item)
        {
            _nameTextBox.Text = item.Name;
            _descriptionTextBox.Text = item.Description;
        }

        public bool ValidateInput()
        {
            string name = _nameTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
    }
}
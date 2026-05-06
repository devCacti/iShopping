using iShopping.Controllers;
using iShopping.Data.Models;

namespace iShopping.Forms
{
    public partial class ItemTypesForm : Form
    {
        private readonly ItemTypeController _itemTypeController;

        private readonly ObservableValue<ItemType?> _selectedItemType;

        private readonly ObservableValue<bool> _isEditing;

        public ItemTypesForm(ItemTypeController itemTypeController)
        {
            InitializeComponent();
            SetupGridView();

            _itemTypeController = itemTypeController;

            _selectedItemType = new(null);
            _isEditing = new(false);

            _selectedItemType.ValueChanged += OnSelectedItemTypeChanged;
            _isEditing.ValueChanged += OnIsEditingChanged;

            _selectedItemType.ForceNotify();
            _isEditing.ForceNotify();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await RefreshItemTypes();
        }

        #region Control Event Handlers

        private async void NewButton_Click(object sender, EventArgs e)
        {
            string name = _nameTextBox.Text.Trim();
            string description = _descriptionTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                await _itemTypeController.AddAsync(new ItemType()
                {
                    Name = name,
                    Description = description
                });

                await RefreshItemTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao adicionar o tipo de artigo. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ClearFields();
            }
        }

        private async void SaveButton_Click(object sender, EventArgs e)
        {
            if (_selectedItemType.Value == null)
            {
                MessageBox.Show("Nenhum tipo de artigo selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = _nameTextBox.Text.Trim();
            string description = _descriptionTextBox.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do tipo de artigo é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string oldName = _selectedItemType.Value.Name;
            string? oldDescription = _selectedItemType.Value.Description;

            _selectedItemType.Value.Name = name;
            _selectedItemType.Value.Description = description;

            try
            {
                await _itemTypeController.UpdateAsync(_selectedItemType.Value);
                await RefreshItemTypes();
            }
            catch (Exception ex)
            {
                _selectedItemType.Value.Name = oldName;
                _selectedItemType.Value.Description = oldDescription;

                MessageBox.Show($"Ocorreu um erro ao atualizar o tipo de artigo. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ClearFields();
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (_selectedItemType.Value == null)
            {
                MessageBox.Show("Nenhum tipo de artigo selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _nameTextBox.Text = _selectedItemType.Value.Name;
            _descriptionTextBox.Text = _selectedItemType.Value.Description;

            _isEditing.Value = true;
        }

        private async void DeleteButton_Click(object sender, EventArgs e)
        {
            if (_selectedItemType.Value == null)
            {
                MessageBox.Show("Nenhum tipo de artigo selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show("Tem a certeza?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                await _itemTypeController.DeleteAsync(_selectedItemType.Value.Id);
                await RefreshItemTypes();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao eliminar o tipo de artigo. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _selectedItemType.Value = null;
            }
        }

        private void ItemTypes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;

            if (index < 0)
            {
                _selectedItemType.Value = null;
                return;
            }

            if (_itemTypes.Rows[index].DataBoundItem is not ItemType itemType)
            {
                MessageBox.Show("Não foi possível obter o tipo de artigo selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _selectedItemType.Value = itemType;
        }

        #endregion

        #region Event Handlers

        private void OnSelectedItemTypeChanged(ItemType? itemType)
        {
            bool hasSelection = itemType != null;

            _editButton.Enabled = hasSelection && !_isEditing.Value;
            _deleteButton.Enabled = hasSelection && !_isEditing.Value;
        }

        private void OnIsEditingChanged(bool isEditing)
        {
            bool hasSelection = _selectedItemType.Value != null;

            _newButton.Enabled = !isEditing;
            _editButton.Enabled = !isEditing && hasSelection;
            _deleteButton.Enabled = !isEditing && hasSelection;
            _saveButton.Enabled = isEditing;
        }

        #endregion

        #region Helpers

        private void ClearFields()
        {
            _nameTextBox.Clear();
            _descriptionTextBox.Clear();

            _nameTextBox.Focus();

            _isEditing.Value = false;
            _selectedItemType.Value = null;
        }

        private async Task RefreshItemTypes()
        {
            _itemTypes.DataSource = await _itemTypeController.GetAllAsync();
            _itemTypes.Refresh();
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

        #endregion
    }
}

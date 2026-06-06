using iShopping.Controllers.Base;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Forms.Base
{
    public class CrudFormHelper<T, TController> where T : class where TController : CrudController<T>
    {
        private readonly ICrudForm<T> _form;

        private readonly TController _controller;

        public ObservableValue<T?> SelectedItem { get; } = new(default);

        public ObservableValue<bool> IsEditing { get; } = new(false);

        public Func<T, bool>? Filter { get; set; }

        public CrudFormHelper(ICrudForm<T> form, TController controller)
        {
            _form = form;
            _controller = controller;

            SelectedItem.ValueChanged += OnSelectedItemChanged;
            IsEditing.ValueChanged += OnIsEditingChanged;

            _form.NewButton.Click += NewButton_Click;
            _form.SaveButton.Click += SaveButton_Click;
            _form.EditButton.Click += EditButton_Click;
            _form.DeleteButton.Click += DeleteButton_Click;
            _form.DataGridView.CellClick += DataGridView_CellClick;
        }

        private void OnSelectedItemChanged(T? item)
        {
            bool hasSelection = item != null;
            _form.EditButton.Enabled = hasSelection && !IsEditing.Value;
            _form.DeleteButton.Enabled = hasSelection && !IsEditing.Value;
        }

        private void OnIsEditingChanged(bool isEditing)
        {
            bool hasSelection = SelectedItem.Value != null;
            _form.NewButton.Enabled = !isEditing;
            _form.EditButton.Enabled = !isEditing && hasSelection;
            _form.DeleteButton.Enabled = !isEditing && hasSelection;
            _form.SaveButton.Enabled = isEditing;
        }

        private async void NewButton_Click(object? sender, EventArgs e)
        {
            if (!_form.ValidateInput())
                return;

            try
            {
                await _controller.AddAsync(_form.BuildEntity());
                await RefreshAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao adicionar. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _form.ClearFields();
            }
        }

        private async void SaveButton_Click(object? sender, EventArgs e)
        {
            if (SelectedItem.Value == null)
            {
                MessageBox.Show("Nenhum item selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _form.ApplyFields(SelectedItem.Value);

            try
            {
                await _controller.UpdateAsync(SelectedItem.Value);
                await RefreshAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao atualizar. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _form.ClearFields();
            }
        }

        private void EditButton_Click(object? sender, EventArgs e)
        {
            if (SelectedItem.Value == null)
            {
                MessageBox.Show("Nenhum item selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _form.PopulateFields(SelectedItem.Value);
            IsEditing.Value = true;
        }

        private async void DeleteButton_Click(object? sender, EventArgs e)
        {
            if (SelectedItem.Value == null)
            {
                MessageBox.Show("Nenhum item selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show("Tem a certeza?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                return;

            try
            {
                await _controller.DeleteAsync(SelectedItem.Value);
                await RefreshAsync();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro ao eliminar. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _form.ClearFields();
            }
        }

        private void DataGridView_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;

            if (index < 0)
            {
                SelectedItem.Value = default;
                return;
            }

            if (_form.DataGridView.Rows[index].DataBoundItem is not T item)
            {
                MessageBox.Show("Erro ao selecionar item.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SelectedItem.Value = item;
        }

        public async Task RefreshAsync()
        {
            IEnumerable<T> all = await _controller.QueryAll().ToListAsync();

            _form.DataGridView.DataSource = Filter != null
                ? all.Where(Filter).ToList()
                : all.ToList();

            _form.DataGridView.Refresh();
        }
    }
}

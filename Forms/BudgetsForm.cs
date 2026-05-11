using iShopping.Controllers;
using iShopping.Data.Models;

namespace iShopping.Forms
{
    public partial class BudgetsForm : Form
    {
        private readonly BudgetController _budgetController;

        private readonly ObservableValue<Budget?> _selectedBudget;

        private readonly ObservableValue<bool> _isEditing;

        public BudgetsForm(BudgetController budgetController)
        {
            InitializeComponent();
            SetupGridView();
            SetupControls();

            _budgetController = budgetController;

            _selectedBudget = new(null);
            _isEditing = new(false);

            _selectedBudget.ValueChanged += OnSelectedBudgetChanged;
            _isEditing.ValueChanged += OnIsEditingChanged;

            _selectedBudget.ForceNotify();
            _isEditing.ForceNotify();
        }

        protected override async void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            await RefreshBudgets();
        }

        #region Control Event Handlers

        private async void NewButton_Click(object sender, EventArgs e)
        {
            string name = _nameTextBox.Text.Trim();
            int month = _monthComboBox.SelectedIndex + 1;
            int year = (int)_yearNumericUpDown.Value;
            int maxValue = (int)_maxValueNumericUpDown.Value;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do orçamento é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (month == -1)
            {
                MessageBox.Show("O mês do orçamento é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                await _budgetController.AddAsync(new Budget()
                {
                    Name = name,
                    Month = month,
                    Year = year,
                    MaxValue = maxValue,
                });

                await RefreshBudgets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao criar o orçamento. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ClearFields();
            }
        }

        private async void SaveButton_Click(object sender, EventArgs e)
        {
            if (_selectedBudget.Value == null)
            {
                MessageBox.Show("Nenhum tipo de artigo selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = _nameTextBox.Text.Trim();
            int month = _monthComboBox.SelectedIndex + 1;
            int year = (int)_yearNumericUpDown.Value;
            int maxValue = (int)_maxValueNumericUpDown.Value;

            ValidateInput(name, month, year, maxValue);

            string oldName = _selectedBudget.Value.Name;
            int oldMonth = _selectedBudget.Value.Month;
            int oldYear = _selectedBudget.Value.Year;
            decimal oldMaxValue = _selectedBudget.Value.MaxValue;

            _selectedBudget.Value.Name = name;
            _selectedBudget.Value.Month = month;
            _selectedBudget.Value.Year = year;
            _selectedBudget.Value.MaxValue = maxValue;

            try
            {
                await _budgetController.UpdateAsync(_selectedBudget.Value);
                await RefreshBudgets();
            }
            catch (Exception ex)
            {
                _selectedBudget.Value.Name = oldName;
                _selectedBudget.Value.Month = oldMonth;
                _selectedBudget.Value.Year = oldYear;
                _selectedBudget.Value.MaxValue = oldMaxValue;

                MessageBox.Show($"Ocorreu um erro ao atualizar o orçamento. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                ClearFields();
            }
        }

        private void EditButton_Click(object sender, EventArgs e)
        {
            if (_selectedBudget.Value == null)
            {
                MessageBox.Show("Nenhum tipo de artigo selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _nameTextBox.Text = _selectedBudget.Value.Name;
            _monthComboBox.SelectedIndex = _selectedBudget.Value.Month - 1;
            _yearNumericUpDown.Value = _selectedBudget.Value.Year;
            _maxValueNumericUpDown.Value = _selectedBudget.Value.MaxValue;

            _isEditing.Value = true;
        }

        private async void DeleteButton_Click(object sender, EventArgs e)
        {
            if (_selectedBudget.Value == null)
            {
                MessageBox.Show("Nenhum tipo de artigo selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult confirm = MessageBox.Show("Tem a certeza?", "Confirmar", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (confirm != DialogResult.Yes)
                return;

            try
            {
                await _budgetController.DeleteAsync(_selectedBudget.Value.Id);
                await RefreshBudgets();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ocorreu um erro ao eliminar o tipo de artigo. \n {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _selectedBudget.Value = null;
            }
        }

        private void Budgets_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;

            if (index < 0)
            {
                _selectedBudget.Value = null;
                return;
            }

            if (_budgets.Rows[index].DataBoundItem is not Budget budget)
            {
                MessageBox.Show("Não foi possível obter o tipo de artigo selecionado.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _selectedBudget.Value = budget;
        }

        #endregion

        #region Event Handlers

        private void OnSelectedBudgetChanged(Budget? budget)
        {
            bool hasSelection = budget != null;

            _editButton.Enabled = hasSelection && !_isEditing.Value;
            _deleteButton.Enabled = hasSelection && !_isEditing.Value;
        }

        private void OnIsEditingChanged(bool isEditing)
        {
            bool hasSelection = _selectedBudget.Value != null;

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
            _nameTextBox.Focus();

            _isEditing.Value = false;
            _selectedBudget.Value = null;
        }

        private async Task RefreshBudgets()
        {
            _budgets.DataSource = await _budgetController.GetAllAsync();
            _budgets.Refresh();
        }

        private void SetupGridView()
        {
            _budgets.AutoGenerateColumns = false;
            _budgets.Columns.Clear();

            var nameColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Name",
                DataPropertyName = "Name",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };

            var monthColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Month",
                DataPropertyName = "Month",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };

            var yearColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Year",
                DataPropertyName = "Year",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };

            var maxValueColumn = new DataGridViewTextBoxColumn
            {
                HeaderText = "Max Value",
                DataPropertyName = "MaxValue",
                AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill
            };

            _budgets.Columns.AddRange([nameColumn, monthColumn, yearColumn, maxValueColumn]);

            _budgets.CellFormatting += (sender, e) =>
            {
                if (e.ColumnIndex == monthColumn.Index && e.Value is int month)
                {
                    e.Value = new DateTime(2000, month, 1).ToString("MMMM");
                    e.FormattingApplied = true;
                }
            };
        }

        private void SetupControls()
        {
            _yearNumericUpDown.Minimum = 2000;
            _yearNumericUpDown.Maximum = 2100;
            _yearNumericUpDown.Value = DateTime.Now.Year;

            _monthComboBox.DataSource = Enumerable.Range(1, 12)
                .Select(m => new { Value = m, Label = new DateTime(2000, m, 1).ToString("MMMM") })
                .ToList();

            _monthComboBox.DisplayMember = "Label";
            _monthComboBox.ValueMember = "Value";
        }

        private static void ValidateInput(string name, int month, int year, int maxValue)
        {
            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do orçamento é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (month < 1 || month > 12)
            {
                MessageBox.Show("O mês do orçamento é inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (year < 2000 || year > 2100)
            {
                MessageBox.Show("O ano do orçamento é inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (maxValue < 0)
            {
                MessageBox.Show("O valor máximo do orçamento não pode ser negativo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        #endregion
    }
}

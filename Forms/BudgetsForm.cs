using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;

namespace iShopping.Forms
{
    public partial class BudgetsForm : Form, ICrudForm<Budget>
    {
        private readonly CrudFormHelper<Budget, BudgetController> _crud;

        public Button NewButton => _newButton;

        public Button SaveButton => _saveButton;

        public Button EditButton => _editButton;

        public Button DeleteButton => _deleteButton;

        public DataGridView DataGridView => _budgets;

        public BudgetsForm(BudgetController budgetController)
        {
            InitializeComponent();
            SetupGridView();
            SetupControls();

            _crud = new(this, budgetController);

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

        public Budget BuildEntity()
        {
            string name = _nameTextBox.Text.Trim();
            int month = _monthComboBox.SelectedIndex + 1;
            int year = (int)_yearNumericUpDown.Value;
            decimal maxValue = (int)_maxValueNumericUpDown.Value;

            return new()
            {
                Name = name,
                Month = month,
                Year = year,
                MaxValue = maxValue
            };
        }

        public void ApplyFields(Budget item)
        {
            string name = _nameTextBox.Text.Trim();
            int month = _monthComboBox.SelectedIndex + 1;
            int year = (int)_yearNumericUpDown.Value;
            decimal maxValue = (int)_maxValueNumericUpDown.Value;

            item.Name = name;
            item.Month = month;
            item.Year = year;
            item.MaxValue = maxValue;
        }

        public void PopulateFields(Budget item)
        {
            _nameTextBox.Text = item.Name;
            _monthComboBox.SelectedIndex = item.Month - 1;
            _yearNumericUpDown.Value = item.Year;
            _maxValueNumericUpDown.Value = item.MaxValue;
        }

        public bool ValidateInput()
        {
            string name = _nameTextBox.Text.Trim();
            int month = _monthComboBox.SelectedIndex + 1;
            int year = (int)_yearNumericUpDown.Value;
            decimal maxValue = (int)_maxValueNumericUpDown.Value;

            if (string.IsNullOrEmpty(name))
            {
                MessageBox.Show("O nome do orçamento é obrigatório.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (month < 1 || month > 12)
            {
                MessageBox.Show("O mês do orçamento é inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (year < 2000 || year > 2100)
            {
                MessageBox.Show("O ano do orçamento é inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            if (maxValue < 0)
            {
                MessageBox.Show("O valor máximo do orçamento não pode ser negativo.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }

            return true;
        }

        public void ClearFields()
        {
            _nameTextBox.Clear();
            _nameTextBox.Focus();

            _crud.IsEditing.Value = false;
            _crud.SelectedItem.Value = null;
        }
    }
}
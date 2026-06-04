using iShopping.Controllers.Base;
using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;
using iShopping.Data;

namespace iShopping.Forms
{
    public partial class BudgetsForm : Form
    {
        private readonly BudgetController _budgetController;
        private readonly AppDbContext _db;
        private readonly IServiceProvider _provider;
        private Budget? _currentBudget;
        private bool _isCreatingNewBudget = false;
        private readonly DateOnly _currentDate = DateOnly.FromDateTime(DateTime.Now);

        private int CurrentMonth => _currentDate.Month;
        private int CurrentYear => _currentDate.Year;


        public BudgetsForm(BudgetController budgetController, IServiceProvider provider, AppDbContext db)
        {
            InitializeComponent();
            _budgetController = budgetController;
            _provider = provider;
            _db = db;

            _currentBudget = _budgetController.QueryAll().FirstOrDefault(b => b.Month == CurrentMonth && b.Year == CurrentYear);
        }

        private void BudgetsForm_Load(object sender, EventArgs e)
        {
            bool hasBudget = _currentBudget != null;

            progressBar1.Visible = hasBudget;
            label1.Visible = hasBudget;
            _nameTextBox.Visible = hasBudget;
            _monthcombobox.Visible = hasBudget;
            _yearComboBox.Visible = hasBudget;
            label3.Visible = hasBudget;
            label4.Visible = hasBudget;
            _maxValueNumericUpDown.Visible = hasBudget;
            label2.Visible = hasBudget;
            button.Visible = hasBudget;

            NullBudgetMessage.Visible = !hasBudget;
            CreateBudgetButton.Visible = !hasBudget;

            NullBudgetMessage.Text = "Não existe nenhum orçamento para " + _currentDate.ToString("MMMM/yyyy") + ". \n Clique no Botão para criar um Orçamento";
            label3.Text = $"Mês atual( {CurrentMonth}/{CurrentYear} )";


            // Se já existe um orçamento, preenche os campos com os dados atuais
            if (hasBudget && _currentBudget != null)
            {
                _nameTextBox.Text = _currentBudget.Name;
                _maxValueNumericUpDown.Value = _currentBudget.MaxValue;
                _monthcombobox.SelectedIndex = Math.Clamp(_currentBudget.Month - 1, 0, _monthcombobox.Items.Count - 1);
                _yearComboBox.SelectedIndex = Math.Clamp(_currentBudget.Year - 2020, 0, _yearComboBox.Items.Count - 1);

                label2.Text = _currentBudget.MaxValue.ToString("F2") + "€";
                _isCreatingNewBudget = false;
            }

            UpdateBudgetProgress();

        }

        private void UpdateBudgetProgress()
        {
            // 1. Filtrar as listas do mês atual diretamente na base de dados
            var listasDoMes = _db.ShoppingLists
                .Where(s => s.CreatedAt.Month == CurrentMonth && s.CreatedAt.Year == CurrentYear)
                .ToList(); // Puxa apenas as listas necessárias

            decimal totalGeralMês = 0;

            // 2. Calcular o acumulado de todas as listas
            foreach (var lista in listasDoMes)
            {
                decimal itensPlaneadosAdquiridos = lista.PlannedItems
                    .Where(i => i.Acquired)
                    .Sum(i => i.UnitPrice * i.Quantity);

                decimal itensNaoPlaneados = lista.UnplannedItems
                    .Sum(i => i.UnitPrice * i.Quantity);

                totalGeralMês += (itensPlaneadosAdquiridos + itensNaoPlaneados);
            }

            // 3. Atualizar a Interface Gráfica apenas UMA vez com o total acumulado
            if (_currentBudget != null)
            {
                // Evita divisão por zero e calcula a percentagem
                decimal percentage = _currentBudget.MaxValue > 0
                    ? (totalGeralMês / _currentBudget.MaxValue) * 100
                    : 0;

                // O Math.Clamp que vimos antes, garantindo que a barra fica entre 0% e 100%
                progressBar1.Value = (int)Math.Clamp(percentage, 0, 100);

                // Atualiza o texto formatado em Euros
                label3.Text = $"Gasto: {totalGeralMês:F2}€ / {_currentBudget.MaxValue:F2}€ ({percentage:F1}%)";
            }
        }

        private async void SaveBudget_Click(object sender, EventArgs e)
        {
            // Valida o nome do orçamento
            if (string.IsNullOrWhiteSpace(_nameTextBox.Text))
            {
                MessageBox.Show("Nome inválido.", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_isCreatingNewBudget || _currentBudget == null)
            {
                var newBudget = new Budget
                {
                    Name = _nameTextBox.Text,
                    Month = CurrentMonth,
                    Year = CurrentYear,
                    MaxValue = _maxValueNumericUpDown.Value
                };

                await _budgetController.AddAsync(newBudget);
                _currentBudget = newBudget;
                _isCreatingNewBudget = false;
            }
            else
            {
                _currentBudget.Name = _nameTextBox.Text;
                _currentBudget.MaxValue = _maxValueNumericUpDown.Value;
                await _budgetController.UpdateAsync(_currentBudget);
            }

            MessageBox.Show("Orçamento guardado.", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void CreateBudgetButton_Click(object sender, EventArgs e)
        {
            // Show the form fields to create a new budget
            _isCreatingNewBudget = true;

            progressBar1.Visible = true;
            label1.Visible = true;
            _nameTextBox.Visible = true;
            _monthcombobox.Visible = true;
            _yearComboBox.Visible = true;
            label3.Visible = true;
            label4.Visible = true;
            _maxValueNumericUpDown.Visible = true;
            label2.Visible = true;
            button.Visible = true;

            NullBudgetMessage.Visible = false;
            CreateBudgetButton.Visible = false;

            // Pre-fill default values
            _nameTextBox.Text = $"Budget {CurrentMonth}/{CurrentYear}";
            _maxValueNumericUpDown.Value = 0;
            _monthcombobox.SelectedIndex = Math.Clamp(CurrentMonth - 1, 0, _monthcombobox.Items.Count - 1);
            _yearComboBox.SelectedIndex = Math.Clamp(CurrentYear - 2020, 0, _yearComboBox.Items.Count - 1);
        }

        private void BudgetsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.NavigateTo<MainForm>(_provider);
        }

        private void MonthComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBudgetProgress();
        }

        private void YearComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateBudgetProgress();
        }
    }
}
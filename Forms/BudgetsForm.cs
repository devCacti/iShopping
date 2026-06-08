using iShopping.Controllers.Base;
using iShopping.Controllers;
using iShopping.Data.Models;
using iShopping.Forms.Base;
using iShopping.Data;
using Microsoft.EntityFrameworkCore;

namespace iShopping.Forms
{
    public partial class BudgetsForm : Form
    {
        private readonly BudgetController _budgetController;
        private readonly AppDbContext _db;
        private readonly IServiceProvider _provider;
        private Budget? _currentBudget;
        private bool _isCreatingNewBudget = false;

        private DateOnly _currentDate;

        private int CurrentMonth { get; set; }
        private int CurrentYear { get; set; }

        public BudgetsForm(BudgetController budgetController, IServiceProvider provider, AppDbContext db)
        {
            InitializeComponent(); // CORREÇÃO: InitializeComponent fica APENAS aqui.
            _budgetController = budgetController;
            _provider = provider;
            _db = db;

            _currentBudget = _budgetController.QueryAll().FirstOrDefault(b => b.Month == CurrentMonth && b.Year == CurrentYear);
        }

        private void BudgetsForm_Load(object sender, EventArgs e)
        {

            // 1. Definir o tempo atual imediatamente
            _currentDate = DateOnly.FromDateTime(DateTime.Now);
            CurrentMonth = _currentDate.Month;
            CurrentYear = _currentDate.Year;

            // 2. Procurar na BD o orçamento real com o mês e ano já definidos
            _currentBudget = _db.Budgets.FirstOrDefault(b => b.Month == CurrentMonth && b.Year == CurrentYear);

            bool hasBudget = _currentBudget != null;

            // 3. Controlar os estados da Interface Gráfica
            AlterarVisibilidadeInterface(hasBudget);

            NullBudgetMessage.Text = "Não existe nenhum orçamento para " + _currentDate.ToString("MMMM/yyyy") + ". \n Clique no Botão para criar um Orçamento";
            label3.Text = $"Mês atual( {CurrentMonth}/{CurrentYear} )";

            _monthcombobox.SelectedIndex = Math.Clamp(CurrentMonth - 1, 0, _monthcombobox.Items.Count - 1);
            _yearComboBox.SelectedIndex = Math.Clamp(CurrentYear - 2020, 0, _yearComboBox.Items.Count - 1);

            // Se já existe um orçamento, preenche os campos com os dados atuais
            if (hasBudget && _currentBudget != null)
            {
                _nameTextBox.Text = _currentBudget.Name;
                _maxValueNumericUpDown.Value = _currentBudget.MaxValue;


                _isCreatingNewBudget = false;
            }

            UpdateBudgetProgress();
        }

        private void UpdateBudgetProgress()
        {
            _currentBudget = _db.Budgets.FirstOrDefault(b => b.Month == CurrentMonth && b.Year == CurrentYear);

            // 1. Filtrar as listas do mês atual trazendo os sub-itens agarrados (Include)
            var listasDoMes = _db.ShoppingLists
                .Include(s => s.PlannedItems)
                .Include(s => s.UnplannedItems)
                .Where(s => s.CreatedAt.Month == CurrentMonth && s.CreatedAt.Year == CurrentYear)
                .ToList();

            decimal totalGeralMês = 0;

            // 2. Calcular o acumulado seguro de todas as listas
            foreach (var lista in listasDoMes)
            {
                decimal itensPlaneadosAdquiridos = lista.PlannedItems != null
                    ? lista.PlannedItems.Where(i => i.Acquired).Sum(i => i.UnitPrice * i.Quantity)
                    : 0;

                decimal itensNaoPlaneados = lista.UnplannedItems != null
                    ? lista.UnplannedItems.Sum(i => i.UnitPrice * i.Quantity)
                    : 0;

                totalGeralMês += (itensPlaneadosAdquiridos + itensNaoPlaneados);
            }

            // 3. Atualizar a Interface Gráfica baseada no orçamento encontrado
            if (_currentBudget != null)
            {
                decimal percentage = _currentBudget.MaxValue > 0
                    ? (totalGeralMês / _currentBudget.MaxValue) * 100
                    : 0;

                progressBar1.Value = (int)Math.Clamp(percentage, 0, 100);
                label2.Text = $"Gasto: {totalGeralMês:F2}€ / {_currentBudget.MaxValue:F2}€ ({percentage:F1}%)";
            }
            else
            {
                // Se mudares de mês nas ComboBoxes e não houver orçamento, faz reset à barra
                progressBar1.Value = 0;
                label2.Text = $"Gasto: {totalGeralMês:F2}€ / 0.00€ (0.0%)";
            }

            AlterarVisibilidadeInterface(_currentBudget != null);
        }

        private async void SaveBudget_Click(object sender, EventArgs e)
        {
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

            // Recarrega o progresso após guardar
            UpdateBudgetProgress();
        }

        private void CreateBudgetButton_Click(object sender, EventArgs e)
        {
            _isCreatingNewBudget = true;

            // Ativa a exibição dos controlos
            AlterarVisibilidadeInterface(true);

            // Preenchimento de valores padrão inteligentes
            _nameTextBox.Text = $"Budget {CurrentMonth}/{CurrentYear}";
            _maxValueNumericUpDown.Value = 0;
            _monthcombobox.SelectedIndex = Math.Clamp(CurrentMonth - 1, 0, _monthcombobox.Items.Count - 1);
            _yearComboBox.SelectedIndex = Math.Clamp(CurrentYear - 2020, 0, _yearComboBox.Items.Count - 1);
        }

        // Função auxiliar criada para evitar teres código repetido de Visible = true/false
        private void AlterarVisibilidadeInterface(bool hasBudget)
        {
            progressBar1.Visible = hasBudget;
            label1.Visible = hasBudget;
            _nameTextBox.Visible = hasBudget;
            label3.Visible = hasBudget;
            label4.Visible = hasBudget;
            _maxValueNumericUpDown.Visible = hasBudget;
            label2.Visible = hasBudget;
            button.Visible = hasBudget;
            button1.Visible = hasBudget;

            NullBudgetMessage.Visible = !hasBudget;
            CreateBudgetButton.Visible = !hasBudget;
        }

        private void BudgetsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            Program.NavigateTo<MainForm>(_provider);
        }

        private void MonthComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_monthcombobox.SelectedIndex == -1) return;

            CurrentMonth = _monthcombobox.SelectedIndex + 1;
            UpdateBudgetProgress();
        }

        private void YearComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_yearComboBox.SelectedIndex == -1) return;

            CurrentYear = 2020 + _yearComboBox.SelectedIndex;
            UpdateBudgetProgress();
        }

        private async void DeleteBudget_Click(object sender, EventArgs e)
        {
            if (_currentBudget == null) return;

            var result = MessageBox.Show("Tem a certeza que deseja eliminar este orçamento?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                await _budgetController.DeleteAsync(_currentBudget);
                _currentBudget = null;
                _isCreatingNewBudget = true;
                UpdateBudgetProgress();
            }
        }
    }
}
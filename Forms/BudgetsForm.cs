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

        private readonly Budget? _currentBudget;
        private readonly DateOnly _currentDate = DateOnly.FromDateTime(DateTime.Now);

        private int CurrentMonth => _currentDate.Month;
        private int CurrentYear => _currentDate.Year;


        public BudgetsForm(BudgetController budgetController)
        {
            InitializeComponent();
            _budgetController = budgetController;

            _currentBudget = _budgetController.Query().FirstOrDefault(b => b.Month == CurrentMonth && b.Year == CurrentYear);
        }

        private void BudgetsForm_Load(object sender, EventArgs e)
        {
            if (_currentBudget == null)
            {

            }
        }

        private void SaveBudget_Click(object sender, EventArgs e)
        {

        }
    }
}
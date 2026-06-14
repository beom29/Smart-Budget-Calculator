using System;
using System.Windows.Forms;

namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public partial class ExpenseAddForm : Form
    {
        private BudgetData budgetData;

        public ExpenseAddForm(BudgetData data)
        {
            InitializeComponent();

            budgetData = data;

            InitializeControls();
            ConnectEvents();
        }

        private void InitializeControls()
        {
            dtpExpenseDate.Value = DateTime.Today;

            cmbCategory.Items.Clear();
            cmbCategory.Items.Add("외식");
            cmbCategory.Items.Add("식비");
            cmbCategory.Items.Add("카페");
            cmbCategory.Items.Add("교통");
            cmbCategory.Items.Add("쇼핑");
            cmbCategory.Items.Add("생활");
            cmbCategory.Items.Add("기타");

            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.SelectedIndex = 0;

            numAmount.Minimum = 0;
            numAmount.Maximum = 100000000;
            numAmount.DecimalPlaces = 0;
            numAmount.Increment = 100;
            numAmount.ThousandsSeparator = true;
        }

        private void ConnectEvents()
        {
            btnAdd.Click += btnAdd_Click;
            btnCancel.Click += btnCancel_Click;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (numAmount.Value <= 0)
            {
                MessageBox.Show("지출 금액은 0보다 커야 합니다.");
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("카테고리를 선택하세요.");
                return;
            }

            DateTime date = dtpExpenseDate.Value.Date;

            MonthlyBudget budget = budgetData.GetOrCreateBudget(date.Year, date.Month);

            Expense expense = new Expense
            {
                Date = date,
                Category = cmbCategory.SelectedItem.ToString(),
                Memo = txtMemo.Text.Trim(),
                Amount = numAmount.Value
            };

            budget.Expenses.Add(expense);

            MessageBox.Show("지출이 추가되었습니다.", "추가 완료",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
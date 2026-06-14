using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public partial class ExpenseRecordForm : Form
    {
        private BudgetData budgetData;
        private MonthlyBudget selectedBudget;
        private List<Expense> currentExpenseList = new List<Expense>();

        public ExpenseRecordForm(BudgetData data)
        {
            InitializeComponent();

            budgetData = data;

            InitializeControls();
            ConnectEvents();

            DateTime today = DateTime.Today;
            numRecordYear.Value = today.Year;
            numRecordMonth.Value = today.Month;

            LoadSelectedMonth();
            RefreshExpenseGrid();
        }

        private void InitializeControls()
        {
            numRecordYear.Minimum = 2020;
            numRecordYear.Maximum = 2100;

            numRecordMonth.Minimum = 1;
            numRecordMonth.Maximum = 12;

            numAmount.Minimum = 0;
            numAmount.Maximum = 100000000;
            numAmount.DecimalPlaces = 0;
            numAmount.Increment = 100;
            numAmount.ThousandsSeparator = true;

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

            dgvExpenses.ReadOnly = true;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.MultiSelect = false;
            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.AllowUserToAddRows = false;
        }

        private void ConnectEvents()
        {
            btnSearchRecord.Click += btnSearchRecord_Click;
            dgvExpenses.CellClick += dgvExpenses_CellClick;

            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClose.Click += btnClose_Click;
        }

        private void LoadSelectedMonth()
        {
            int year = (int)numRecordYear.Value;
            int month = (int)numRecordMonth.Value;

            selectedBudget = budgetData.GetOrCreateBudget(year, month);
        }

        private void RefreshExpenseGrid()
        {
            if (selectedBudget == null)
            {
                return;
            }

            currentExpenseList = selectedBudget.Expenses
                .OrderBy(x => x.Date)
                .ToList();

            var list = currentExpenseList.Select(x => new
            {
                날짜 = x.Date.ToString("yyyy-MM-dd"),
                카테고리 = x.Category,
                내용 = x.Memo,
                금액 = x.Amount
            }).ToList();

            dgvExpenses.DataSource = null;
            dgvExpenses.DataSource = list;

            ClearInput();
        }

        private void ClearInput()
        {
            dtpExpenseDate.Value = DateTime.Today;

            if (cmbCategory.Items.Count > 0)
            {
                cmbCategory.SelectedIndex = 0;
            }

            txtMemo.Clear();
            numAmount.Value = 0;
        }

        private void btnSearchRecord_Click(object sender, EventArgs e)
        {
            LoadSelectedMonth();
            RefreshExpenseGrid();
        }

        private void dgvExpenses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= currentExpenseList.Count)
            {
                return;
            }

            Expense expense = currentExpenseList[e.RowIndex];

            dtpExpenseDate.Value = expense.Date;

            if (cmbCategory.Items.Contains(expense.Category))
            {
                cmbCategory.SelectedItem = expense.Category;
            }
            else
            {
                cmbCategory.SelectedIndex = 0;
            }

            txtMemo.Text = expense.Memo;
            numAmount.Value = expense.Amount;
        }

        private Expense GetSelectedExpense()
        {
            if (dgvExpenses.CurrentRow == null)
            {
                return null;
            }

            int index = dgvExpenses.CurrentRow.Index;

            if (index < 0 || index >= currentExpenseList.Count)
            {
                return null;
            }

            return currentExpenseList[index];
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            Expense expense = GetSelectedExpense();

            if (expense == null)
            {
                MessageBox.Show("수정할 소비 내역을 선택하세요.");
                return;
            }

            if (numAmount.Value <= 0)
            {
                MessageBox.Show("금액은 0보다 커야 합니다.");
                return;
            }

            if (cmbCategory.SelectedItem == null)
            {
                MessageBox.Show("카테고리를 선택하세요.");
                return;
            }

            DateTime newDate = dtpExpenseDate.Value.Date;

            // 날짜를 다른 달로 바꾼 경우, 해당 월 데이터로 이동
            if (newDate.Year != selectedBudget.Year || newDate.Month != selectedBudget.Month)
            {
                selectedBudget.Expenses.Remove(expense);

                MonthlyBudget newBudget = budgetData.GetOrCreateBudget(newDate.Year, newDate.Month);

                expense.Date = newDate;
                expense.Category = cmbCategory.SelectedItem.ToString();
                expense.Memo = txtMemo.Text.Trim();
                expense.Amount = numAmount.Value;

                newBudget.Expenses.Add(expense);

                MessageBox.Show("소비 내역이 수정되었고, 변경된 날짜의 월로 이동되었습니다.");
            }
            else
            {
                expense.Date = newDate;
                expense.Category = cmbCategory.SelectedItem.ToString();
                expense.Memo = txtMemo.Text.Trim();
                expense.Amount = numAmount.Value;

                MessageBox.Show("소비 내역이 수정되었습니다.");
            }

            LoadSelectedMonth();
            RefreshExpenseGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            Expense expense = GetSelectedExpense();

            if (expense == null)
            {
                MessageBox.Show("삭제할 소비 내역을 선택하세요.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "선택한 소비 내역을 삭제하시겠습니까?",
                "삭제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                selectedBudget.Expenses.Remove(expense);
                RefreshExpenseGrid();

                MessageBox.Show("소비 내역이 삭제되었습니다.");
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void 설명ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "년도, 월을 선택하여 소비 기록을 조회할 수 있습니다.\n" +
        "수정하고 싶은 내용이 있다면,\n" +
        "그 부분을 선택하고, 수정 혹은 삭제하시면 됩니다.\n",
        "사용 방법",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }
    }
}                
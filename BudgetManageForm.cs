using System;
using System.Linq;
using System.Windows.Forms;
using System.Collections.Generic;

namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public partial class BudgetManageForm : Form
    {
        private BudgetData budgetData;
        private MonthlyBudget currentBudget;
        private List<ExcludedDate> currentExcludedDateList = new List<ExcludedDate>();

        public BudgetManageForm(BudgetData data, int year, int month)
        {
            InitializeComponent();

            budgetData = data;
            currentBudget = budgetData.GetOrCreateBudget(year, month);

            InitializeControlValues();
            LoadBudgetToControls();
            RefreshRegularGrid();
            RefreshExcludedDateGrid();

            ConnectEvents();
        }

        private void ConnectEvents()
        {
            btnSaveMonthlySetting.Click += btnSaveMonthlySetting_Click;

            btnAddRegular.Click += btnAddRegular_Click;
            btnUpdateRegular.Click += btnUpdateRegular_Click;
            btnDeleteRegular.Click += btnDeleteRegular_Click;
            dgvRegularExpenses.CellClick += dgvRegularExpenses_CellClick;

            btnAddExcludedDate.Click += btnAddExcludedDate_Click;
            btnDeleteExcludedDate.Click += btnDeleteExcludedDate_Click;
            chkUseExcludedDates.CheckedChanged += chkUseExcludedDates_CheckedChanged;
        }

        private void InitializeControlValues()
        {
            numYear.Minimum = 2020;
            numYear.Maximum = 2100;

            numMonth.Minimum = 1;
            numMonth.Maximum = 12;

            numStartYear.Minimum = 2020;
            numStartYear.Maximum = 2100;

            numEndYear.Minimum = 2020;
            numEndYear.Maximum = 2100;

            numStartMonth.Minimum = 1;
            numStartMonth.Maximum = 12;

            numEndMonth.Minimum = 1;
            numEndMonth.Maximum = 12;

            numMonthlyIncome.Maximum = 100000000;
            numEatingOutBudget.Maximum = 10000000;
            numRegularAmount.Maximum = 100000000;

            numMonthlyIncome.ThousandsSeparator = true;
            numEatingOutBudget.ThousandsSeparator = true;
            numRegularAmount.ThousandsSeparator = true;

            rdoMonthlyAmount.Checked = true;

            dgvRegularExpenses.ReadOnly = true;
            dgvRegularExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRegularExpenses.MultiSelect = false;
            dgvRegularExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRegularExpenses.AllowUserToAddRows = false;

            dgvExcludedDates.ReadOnly = true;
            dgvExcludedDates.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExcludedDates.MultiSelect = false;
            dgvExcludedDates.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExcludedDates.AllowUserToAddRows = false;
        }

        private void LoadBudgetToControls()
        {
            numYear.Value = currentBudget.Year;
            numMonth.Value = currentBudget.Month;
            numMonthlyIncome.Value = currentBudget.MonthlyIncome;
            numEatingOutBudget.Value = currentBudget.EatingOutBudgetPerTime;

            chkMon.Checked = currentBudget.EatingOutDays.Contains(DayOfWeek.Monday);
            chkTue.Checked = currentBudget.EatingOutDays.Contains(DayOfWeek.Tuesday);
            chkWed.Checked = currentBudget.EatingOutDays.Contains(DayOfWeek.Wednesday);
            chkThu.Checked = currentBudget.EatingOutDays.Contains(DayOfWeek.Thursday);
            chkFri.Checked = currentBudget.EatingOutDays.Contains(DayOfWeek.Friday);
            chkSat.Checked = currentBudget.EatingOutDays.Contains(DayOfWeek.Saturday);
            chkSun.Checked = currentBudget.EatingOutDays.Contains(DayOfWeek.Sunday);

            chkUseExcludedDates.Checked = currentBudget.UseExcludedDates;
        }

        private void btnSaveMonthlySetting_Click(object sender, EventArgs e)
        {
            int year = (int)numYear.Value;
            int month = (int)numMonth.Value;

            currentBudget = budgetData.GetOrCreateBudget(year, month);

            currentBudget.MonthlyIncome = numMonthlyIncome.Value;
            currentBudget.EatingOutBudgetPerTime = numEatingOutBudget.Value;
            currentBudget.UseExcludedDates = chkUseExcludedDates.Checked;

            currentBudget.EatingOutDays.Clear();

            if (chkMon.Checked) currentBudget.EatingOutDays.Add(DayOfWeek.Monday);
            if (chkTue.Checked) currentBudget.EatingOutDays.Add(DayOfWeek.Tuesday);
            if (chkWed.Checked) currentBudget.EatingOutDays.Add(DayOfWeek.Wednesday);
            if (chkThu.Checked) currentBudget.EatingOutDays.Add(DayOfWeek.Thursday);
            if (chkFri.Checked) currentBudget.EatingOutDays.Add(DayOfWeek.Friday);
            if (chkSat.Checked) currentBudget.EatingOutDays.Add(DayOfWeek.Saturday);
            if (chkSun.Checked) currentBudget.EatingOutDays.Add(DayOfWeek.Sunday);

            RefreshRegularGrid();
            RefreshExcludedDateGrid();
            MessageBox.Show("월 설정이 저장되었습니다.", "저장 완료",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnAddRegular_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRegularName.Text))
            {
                MessageBox.Show("정기 지출 항목명을 입력하세요.");
                return;
            }

            if (numRegularAmount.Value <= 0)
            {
                MessageBox.Show("금액은 0보다 커야 합니다.");
                return;
            }

            int startYear = (int)numStartYear.Value;
            int startMonth = (int)numStartMonth.Value;
            int endYear = (int)numEndYear.Value;
            int endMonth = (int)numEndMonth.Value;

            int start = startYear * 12 + startMonth;
            int end = endYear * 12 + endMonth;

            if (start > end)
            {
                MessageBox.Show("시작 월은 종료 월보다 늦을 수 없습니다.");
                return;
            }

            RegularExpense expense = new RegularExpense
            {
                Name = txtRegularName.Text.Trim(),
                StartYear = startYear,
                StartMonth = startMonth,
                EndYear = endYear,
                EndMonth = endMonth,
                Amount = numRegularAmount.Value,
                IsTotalAmount = rdoTotalAmount.Checked
            };

            budgetData.RegularExpenses.Add(expense);

            ClearRegularInput();
            RefreshRegularGrid();
        }

        private void btnUpdateRegular_Click(object sender, EventArgs e)
        {
            if (dgvRegularExpenses.CurrentRow == null)
            {
                MessageBox.Show("수정할 정기 지출을 선택하세요.");
                return;
            }

            int index = dgvRegularExpenses.CurrentRow.Index;

            if (index < 0 || index >= budgetData.RegularExpenses.Count)
            {
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRegularName.Text))
            {
                MessageBox.Show("정기 지출 항목명을 입력하세요.");
                return;
            }

            int startYear = (int)numStartYear.Value;
            int startMonth = (int)numStartMonth.Value;
            int endYear = (int)numEndYear.Value;
            int endMonth = (int)numEndMonth.Value;

            int start = startYear * 12 + startMonth;
            int end = endYear * 12 + endMonth;

            if (start > end)
            {
                MessageBox.Show("시작 월은 종료 월보다 늦을 수 없습니다.");
                return;
            }

            RegularExpense expense = budgetData.RegularExpenses[index];

            expense.Name = txtRegularName.Text.Trim();
            expense.StartYear = startYear;
            expense.StartMonth = startMonth;
            expense.EndYear = endYear;
            expense.EndMonth = endMonth;
            expense.Amount = numRegularAmount.Value;
            expense.IsTotalAmount = rdoTotalAmount.Checked;

            ClearRegularInput();
            RefreshRegularGrid();
        }

        private void btnDeleteRegular_Click(object sender, EventArgs e)
        {
            if (dgvRegularExpenses.CurrentRow == null)
            {
                MessageBox.Show("삭제할 정기 지출을 선택하세요.");
                return;
            }

            int index = dgvRegularExpenses.CurrentRow.Index;

            if (index < 0 || index >= budgetData.RegularExpenses.Count)
            {
                return;
            }

            DialogResult result = MessageBox.Show(
                "선택한 정기 지출을 삭제하시겠습니까?",
                "삭제 확인",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                budgetData.RegularExpenses.RemoveAt(index);
                ClearRegularInput();
                RefreshRegularGrid();
            }
        }

        private void dgvRegularExpenses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= budgetData.RegularExpenses.Count)
            {
                return;
            }

            RegularExpense expense = budgetData.RegularExpenses[e.RowIndex];

            txtRegularName.Text = expense.Name;
            numStartYear.Value = expense.StartYear;
            numStartMonth.Value = expense.StartMonth;
            numEndYear.Value = expense.EndYear;
            numEndMonth.Value = expense.EndMonth;
            numRegularAmount.Value = expense.Amount;

            rdoTotalAmount.Checked = expense.IsTotalAmount;
            rdoMonthlyAmount.Checked = !expense.IsTotalAmount;
        }

        private void RefreshRegularGrid()
        {
            BudgetManager manager = new BudgetManager(budgetData, currentBudget);

            var list = budgetData.RegularExpenses.Select(x => new
            {
                항목명 = x.Name,
                시작월 = x.StartYear + "-" + x.StartMonth.ToString("00"),
                종료월 = x.EndYear + "-" + x.EndMonth.ToString("00"),
                입력금액 = x.Amount,
                유형 = x.IsTotalAmount ? "기간 전체 금액" : "월별 금액",
                월반영액 = manager.GetMonthlyRegularAmount(x)
            }).ToList();

            dgvRegularExpenses.DataSource = null;
            dgvRegularExpenses.DataSource = list;
        }

        private void ClearRegularInput()
        {
            txtRegularName.Clear();
            numRegularAmount.Value = 0;
            rdoMonthlyAmount.Checked = true;
        }

        private void chkUseExcludedDates_CheckedChanged(object sender, EventArgs e)
        {
            currentBudget.UseExcludedDates = chkUseExcludedDates.Checked;
        }

        private void btnAddExcludedDate_Click(object sender, EventArgs e)
        {
            currentBudget.UseExcludedDates = chkUseExcludedDates.Checked;

            DateTime selectedDate = dtpExcludedDate.Value.Date;

            if (selectedDate.Year != currentBudget.Year || selectedDate.Month != currentBudget.Month)
            {
                MessageBox.Show("제외일은 현재 설정된 월 안에서만 추가할 수 있습니다.");
                return;
            }

            bool exists = currentBudget.ExcludedDates.Any(x => x.Date.Date == selectedDate);

            if (exists)
            {
                MessageBox.Show("이미 등록된 제외일입니다.");
                return;
            }

            ExcludedDate excludedDate = new ExcludedDate
            {
                Date = selectedDate,
                Reason = txtExcludedReason.Text.Trim()
            };

            currentBudget.ExcludedDates.Add(excludedDate);

            txtExcludedReason.Clear();
            RefreshExcludedDateGrid();
        }

        private void btnDeleteExcludedDate_Click(object sender, EventArgs e)
        {
            if (dgvExcludedDates.CurrentRow == null)
            {
                MessageBox.Show("삭제할 제외일을 선택하세요.");
                return;
            }

            int index = dgvExcludedDates.CurrentRow.Index;

            if (index < 0 || index >= currentExcludedDateList.Count)
            {
                return;
            }

            ExcludedDate selectedDate = currentExcludedDateList[index];
            currentBudget.ExcludedDates.Remove(selectedDate);

            RefreshExcludedDateGrid();
        }

        private void RefreshExcludedDateGrid()
        {
            currentExcludedDateList = currentBudget.ExcludedDates
                .OrderBy(x => x.Date)
                .ToList();

            var list = currentExcludedDateList
                .Select(x => new
                {
                    날짜 = x.Date.ToString("yyyy-MM-dd"),
                    사유 = x.Reason
                })
                .ToList();

            dgvExcludedDates.DataSource = null;
            dgvExcludedDates.DataSource = list;
        }

        private void 설명ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "해당　탭은　공휴일이나　개인　사정으로　인하여\n" +
        "정기적인　외식을　하지　않을　때　사용합니다．\n" +
        "외식　제외　일을　적용하게　되면　그　날　사용하지　않은　식비가　가용　예산에　추가됩니다．\n",
        "사용 방법",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "해당　탭은　직장인이나 학생들이 필수적으로 외부에서 점심이나 저녁을 먹는 날을 설정합니다.\n" +
        "월-금 점심을 꼭 밖에서 먹어야한다면 월-금 체크박스를 클릭하고,\n" +
        "한 끼 예산을 입력하시면 해당 금액은 정기 소비로 할당되어 가용예산에서 제외됩니다.\n" +
        "단, 그 외식비를 설정 금액보다 적게 소비하면 가용예산에 플러스, 반대의 경우 마이너스가 실시간 적용됩니다. \n",
        "사용 방법",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        }

        private void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
        "해당　탭은　월세, 통신비같은 정기적인 비용을 등록합니다.\n" +
        "수정은 원하는 지출을 클릭하여 수정할 수 있습니다.\n" +
        "추가로 다개월 결제가 많은 헬스장 같은 경우도 3개월 9만원을 설정하면 각 달에 자동으로 3만원씩 고정지출이 추가됩니다.,\n",
        "사용 방법",
        MessageBoxButtons.OK,
        MessageBoxIcon.Information);
        
    }
    }
    
}
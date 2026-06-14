using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public partial class MainForm : Form
    {
        private BudgetData budgetData;
        private MonthlyBudget currentBudget;
        private JsonStorage storage;
        public MainForm()
        {
            InitializeComponent();
            storage = new JsonStorage();
            budgetData = storage.Load();

            DateTime today = DateTime.Today;
            currentBudget = budgetData.GetOrCreateBudget(today.Year, today.Month);

            UpdateSummary();
        }
        private void UpdateSummary()
        {
            DateTime today = DateTime.Today;

            BudgetManager manager = new BudgetManager(budgetData, currentBudget);

            decimal monthlyIncome = currentBudget.MonthlyIncome;
            decimal regularTotal = manager.GetRegularExpenseTotal();
            decimal livingBudget = manager.GetPlannedLivingBudget();
            decimal totalEatingOutBudget = manager.GetTotalEatingOutBudget();
            decimal expenseTotal = manager.GetExpenseTotal();
            decimal remainingEatingOut = manager.GetRemainingEatingOutBudget(today);
            decimal remainingLivingBudget = manager.GetRemainingLivingBudget(today);
            decimal dailyAvailable = manager.GetDailyAvailableAmount(today);

            double usageRate = manager.GetLivingBudgetUsageRate(today);
            double monthProgress = manager.GetMonthProgressRate(today);

            lblMonthlyIncome.Text = "이번 달 수입: " + monthlyIncome.ToString("N0") + "원";
            lblRegularTotal.Text = "정기 지출 합계: " + regularTotal.ToString("N0") + "원";
            lblLivingBudget.Text = "생활 예산: " + livingBudget.ToString("N0") + "원";
            lblTotalEatingOutBudget.Text = "전체 예상 외식비: " + totalEatingOutBudget.ToString("N0") + "원";
            lblExpenseTotal.Text = "현재까지 실제 소비: " + expenseTotal.ToString("N0") + "원";
            lblRemainingEatingOut.Text = "남은 외식 예정 예산: " + remainingEatingOut.ToString("N0") + "원";
            lblRemainingLivingBudget.Text = "남은 생활 예산: " + remainingLivingBudget.ToString("N0") + "원";
            lblDailyAvailable.Text = "오늘 기준 하루 사용 가능 금액: " + dailyAvailable.ToString("N0") + "원";

            lblUsageRate.Text = "가용 예산 사용률: " + usageRate.ToString("0.0") + "%";
            lblMonthProgress.Text = "오늘까지 권장 소비율: " + monthProgress.ToString("0.0") + "%";
            lblStatus.Text = manager.GetStatusMessage(today);

            int progressValue = (int)Math.Round(usageRate);

            if (progressValue < 0)
            {
                progressValue = 0;
            }

            if (progressValue > 100)
            {
                progressValue = 100;
            }

            progressBudget.Value = progressValue;
            if (lblStatus.Text.Contains("절약"))
            {
                lblStatusIcon.Text = "😊";
                lblStatus.ForeColor = Color.Blue;
            }
            else if (lblStatus.Text.Contains("정상"))
            {
                lblStatusIcon.Text = "🙂";
                lblStatus.ForeColor = Color.Green;
            }
            else if (lblStatus.Text.Contains("주의"))
            {
                lblStatusIcon.Text = "⚠️";
                lblStatus.ForeColor = Color.DarkOrange;
            }
            else if (lblStatus.Text.Contains("위험"))
            {
                lblStatusIcon.Text = "😡";
                lblStatus.ForeColor = Color.Red;
            }
            else if (lblStatus.Text.Contains("초과")|| lblStatus.Text.Contains("부족"))
            {
                lblStatusIcon.Text = "🚨";
                lblStatus.ForeColor = Color.Red;
            }
            else
            {
                lblStatusIcon.Text = "ℹ️";
                lblStatus.ForeColor = Color.Black;
            }
        }

        private void 사용방법ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
         "이 프로그램은 이번 달 수입에서 정기 지출과 예정 외식비를 반영하여\n" +
        "실제로 사용할 수 있는 생활 예산을 계산하고,\n" +
        "남은 날짜 기준 하루 사용 가능 금액과 현재 소비 속도를 시각적으로 보여주는 프로그램입니다.\n\n" +

         "1. 메인 화면의 [월 예산 관리] 버튼을 클릭합니다.\n" +
         "   - [월 설정] 탭에서 이번 달 수입, 외식 요일,\n" +
         "     외식 1회 예상 금액을 입력합니다.\n\n" +

         "2. [월 예산 관리] 화면의 [정기 지출] 탭에서\n" +
         "   월세, 통신비, 헬스장처럼 반복적으로 나가는 지출을 등록합니다.\n" +
         "   - 월별 금액은 매월 그대로 반영됩니다.\n" +
         "   - 기간 전체 금액은 설정한 기간의 개월 수로 나누어 반영됩니다.\n\n" +

         "3. [월 예산 관리] 화면의 [외식 제외일] 탭에서\n" +
         "   공휴일이나 개인 일정으로 외식하지 않는 날짜를 등록할 수 있습니다.\n" +
         "   등록된 제외일은 외식 예정 예산 계산에서 제외됩니다.\n\n" +

         "4. 메인 화면의 [지출 추가] 버튼을 클릭하면\n" +
         "   날짜, 카테고리, 내용, 금액을 입력하여 실제 소비를 빠르게 추가할 수 있습니다.\n\n" +

         "5. 메인 화면의 [소비 기록] 버튼을 클릭하면\n" +
         "   월별 소비 내역을 조회할 수 있습니다.\n" +
         "   이 화면에서 잘못 입력한 소비 내역을 수정하거나 삭제할 수 있습니다.\n\n" +

         "6. 메인 화면에서는 생활 예산, 남은 생활 예산,\n" +
         "   하루 사용 가능 금액, 가용 예산 사용률, 오늘까지 권장 소비율을 확인할 수 있습니다.\n\n" +

         "※ 데이터는 JSON 파일로 자동 저장되며,\n" +
         "   프로그램을 다시 실행하면 기존 데이터가 자동으로 불러와집니다.",
         "사용 방법",
         MessageBoxButtons.OK,
         MessageBoxIcon.Information);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void btnManageBudget_Click(object sender, EventArgs e)
        {
            DateTime today = DateTime.Today;

            BudgetManageForm form = new BudgetManageForm(
                budgetData,
                today.Year,
                today.Month
            );

            form.ShowDialog();

            currentBudget = budgetData.GetOrCreateBudget(today.Year, today.Month);
            storage.Save(budgetData);
            UpdateSummary();
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            ExpenseAddForm form = new ExpenseAddForm(budgetData);

            if (form.ShowDialog() == DialogResult.OK)
            {
                DateTime today = DateTime.Today;
                currentBudget = budgetData.GetOrCreateBudget(today.Year, today.Month);

                storage.Save(budgetData);
                UpdateSummary();
            }
        }

        private void btnExpenseRecord_Click(object sender, EventArgs e)
        {
            ExpenseRecordForm form = new ExpenseRecordForm(budgetData);
            form.ShowDialog();

            DateTime today = DateTime.Today;
            currentBudget = budgetData.GetOrCreateBudget(today.Year, today.Month);

            storage.Save(budgetData);
            UpdateSummary();
        }
    }
}

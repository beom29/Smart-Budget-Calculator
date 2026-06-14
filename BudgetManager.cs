using System;
using System.Linq;

namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public class BudgetManager
    {
        private BudgetData data;
        private MonthlyBudget budget;

        public BudgetManager(BudgetData data, MonthlyBudget budget)
        {
            this.data = data;
            this.budget = budget;
        }

        // 정기 지출이 현재 월에 포함되는지 확인
        private bool IsInPeriod(RegularExpense expense, int year, int month)
        {
            int target = year * 12 + month;
            int start = expense.StartYear * 12 + expense.StartMonth;
            int end = expense.EndYear * 12 + expense.EndMonth;

            return target >= start && target <= end;
        }

        // 정기 지출 기간이 총 몇 개월인지 계산
        private int GetMonthCount(RegularExpense expense)
        {
            int start = expense.StartYear * 12 + expense.StartMonth;
            int end = expense.EndYear * 12 + expense.EndMonth;

            return end - start + 1;
        }

        // 정기 지출의 월 반영 금액 계산
        public decimal GetMonthlyRegularAmount(RegularExpense expense)
        {
            if (expense.IsTotalAmount)
            {
                int monthCount = GetMonthCount(expense);

                if (monthCount <= 0)
                {
                    return 0;
                }

                return Math.Round(expense.Amount / monthCount, 0, MidpointRounding.AwayFromZero);
            }

            return expense.Amount;
        }

        // 현재 월에 반영되는 정기 지출 합계
        public decimal GetRegularExpenseTotal()
        {
            decimal total = 0;

            foreach (RegularExpense expense in data.RegularExpenses)
            {
                if (IsInPeriod(expense, budget.Year, budget.Month))
                {
                    total += GetMonthlyRegularAmount(expense);
                }
            }

            return total;
        }

        // 생활 가용 예산 = 이번 달 수입 - 정기 지출
        public decimal GetLivingBudget()
        {
            return budget.MonthlyIncome - GetRegularExpenseTotal();
        }
        public decimal GetPlannedLivingBudget()
        {
            return GetLivingBudget() - GetTotalEatingOutBudget();
        }

        // 실제 소비 합계
        public decimal GetExpenseTotal()
        {
            return budget.Expenses.Sum(x => x.Amount);
        }

        // 외식 제외일인지 확인
        private bool IsExcludedDate(DateTime date)
        {
            if (!budget.UseExcludedDates)
            {
                return false;
            }

            return budget.ExcludedDates.Any(x => x.Date.Date == date.Date);
        }

        // 해당 날짜에 이미 외식 소비가 입력되어 있는지 확인
        private bool HasEatingOutExpenseOnDate(DateTime date)
        {
            return budget.Expenses.Any(x =>
                x.Date.Date == date.Date &&
                x.Category != null &&
                x.Category.Trim() == "외식");
        }

        // 이번 달 전체 외식 예정 횟수
        public int CountTotalEatingOutDays()
        {
            int count = 0;

            int year = budget.Year;
            int month = budget.Month;
            int lastDay = DateTime.DaysInMonth(year, month);

            DateTime startDate = new DateTime(year, month, 1);
            DateTime endDate = new DateTime(year, month, lastDay);

            for (DateTime date = startDate; date <= endDate; date = date.AddDays(1))
            {
                if (budget.EatingOutDays.Contains(date.DayOfWeek) && !IsExcludedDate(date))
                {
                    count++;
                }
            }

            return count;
        }

        // 이번 달 전체 예상 외식비
        public decimal GetTotalEatingOutBudget()
        {
            return CountTotalEatingOutDays() * budget.EatingOutBudgetPerTime;
        }

        // 오늘 이후 남은 외식 예정 횟수
        public int CountRemainingEatingOutDays(DateTime today)
        {
            int year = budget.Year;
            int month = budget.Month;

            DateTime monthStart = new DateTime(year, month, 1);
            DateTime monthEnd = new DateTime(year, month, DateTime.DaysInMonth(year, month));

            if (today.Date > monthEnd)
            {
                return 0;
            }

            DateTime startDate;

            if (today.Date < monthStart)
            {
                startDate = monthStart;
            }
            else
            {
                startDate = today.Date;
            }

            int count = 0;

            for (DateTime date = startDate; date <= monthEnd; date = date.AddDays(1))
            {
                if (budget.EatingOutDays.Contains(date.DayOfWeek)
                    && !IsExcludedDate(date)
                    && !HasEatingOutExpenseOnDate(date))
                {
                    count++;
                }
            }

            return count;
        }

        // 오늘 이후 남은 외식 예정 예산
        public decimal GetRemainingEatingOutBudget(DateTime today)
        {
            return CountRemainingEatingOutDays(today) * budget.EatingOutBudgetPerTime;
        }

        // 남은 생활 예산
        public decimal GetRemainingLivingBudget(DateTime today)
        {
            return GetLivingBudget()
                   - GetExpenseTotal()
                   - GetRemainingEatingOutBudget(today);
        }

        // 오늘 포함 남은 날짜 수
        public int GetRemainingDays(DateTime today)
        {
            int year = budget.Year;
            int month = budget.Month;

            DateTime monthStart = new DateTime(year, month, 1);
            DateTime monthEnd = new DateTime(year, month, DateTime.DaysInMonth(year, month));

            if (today.Date > monthEnd)
            {
                return 0;
            }

            if (today.Date < monthStart)
            {
                return DateTime.DaysInMonth(year, month);
            }

            return (monthEnd - today.Date).Days + 1;
        }

        // 하루 사용 가능 금액
        public decimal GetDailyAvailableAmount(DateTime today)
        {
            int remainingDays = GetRemainingDays(today);

            if (remainingDays <= 0)
            {
                return 0;
            }

            return Math.Round(GetRemainingLivingBudget(today) / remainingDays, 0, MidpointRounding.AwayFromZero);
        }

        // 생활 가용 예산 사용률
        public decimal GetAdjustedUsedAmount(DateTime today)
        {
            decimal plannedLivingBudget = GetPlannedLivingBudget();
            decimal remainingLivingBudget = GetRemainingLivingBudget(today);

            decimal usedAmount = plannedLivingBudget - remainingLivingBudget;

            if (usedAmount < 0)
            {
                return 0;
            }

            return usedAmount;
        }

        public double GetLivingBudgetUsageRate(DateTime today)
        {
            decimal plannedLivingBudget = GetPlannedLivingBudget();

            if (plannedLivingBudget <= 0)
            {
                return 0;
            }

            decimal usedAmount = GetAdjustedUsedAmount(today);

            double rate = (double)(usedAmount / plannedLivingBudget * 100);

            if (rate < 0)
            {
                return 0;
            }

            if (rate > 100)
            {
                return 100;
            }

            return Math.Round(rate, 1);
        }

        // 월 진행률
        public double GetMonthProgressRate(DateTime today)
        {
            int year = budget.Year;
            int month = budget.Month;
            int lastDay = DateTime.DaysInMonth(year, month);

            DateTime monthStart = new DateTime(year, month, 1);
            DateTime monthEnd = new DateTime(year, month, lastDay);

            if (today.Date < monthStart)
            {
                return 0;
            }

            if (today.Date > monthEnd)
            {
                return 100;
            }

            return Math.Round((double)today.Day / lastDay * 100, 1);
        }

        // 상태 메시지
        public string GetStatusMessage(DateTime today)
        {
            if (budget.MonthlyIncome <= 0)
            {
                return "상태: 이번 달 수입을 먼저 입력해주세요.";
            }

            decimal livingBudget = GetPlannedLivingBudget();

            if (livingBudget <= 0)
            {
                return "생활 예산 부족 - 정기 지출과 예정 외식비가 수입보다 큽니다.";
            }

            decimal remaining = GetRemainingLivingBudget(today);

            if (remaining < 0)
            {
                return "예산 초과 - 남은 생활 예산이 없습니다.";
            }

            double usageRate = GetLivingBudgetUsageRate(today);
            double monthProgress = GetMonthProgressRate(today);
            double difference = usageRate - monthProgress;

            if (difference <= -10)
            {
                return "절약 중 - 현재 날짜 기준 소비가 적습니다.";
            }

            if (difference <= 10)
            {
                return "정상 - 현재 날짜 기준 적정 소비입니다.";
            }

            if (difference <= 20)
            {
                return "주의 - 현재 날짜보다 소비가 조금 빠릅니다.";
            }

            return "위험 - 현재 날짜 기준 소비가 많이 빠릅니다.";
        }
    }
}
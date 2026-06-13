using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public class MonthlyBudget
    {
        public int Year { get; set; }
        public int Month { get; set; }

        // 이번 달 수입
        public decimal MonthlyIncome { get; set; }

        // 외식 1회 예상 금액
        public decimal EatingOutBudgetPerTime { get; set; }

        // 외식 예산 계산 시 제외일 적용 여부
        public bool UseExcludedDates { get; set; }

        // 외식 요일 목록
        public List<DayOfWeek> EatingOutDays { get; set; } = new List<DayOfWeek>();

        // 실제 소비 내역
        public List<Expense> Expenses { get; set; } = new List<Expense>();

        // 외식 제외일 목록
        public List<ExcludedDate> ExcludedDates { get; set; } = new List<ExcludedDate>();
    }
}

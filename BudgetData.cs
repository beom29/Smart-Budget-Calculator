using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public class BudgetData
    {
        public List<MonthlyBudget> MonthlyBudgets { get; set; } = new List<MonthlyBudget>();
        public List<RegularExpense> RegularExpenses { get; set; } = new List<RegularExpense>();

        public MonthlyBudget FindBudget(int year, int month)
        {
            return MonthlyBudgets.FirstOrDefault(b => b.Year == year && b.Month == month);
        }

        public MonthlyBudget GetOrCreateBudget(int year, int month)
        {
            MonthlyBudget budget = FindBudget(year, month);

            if (budget == null)
            {
                budget = new MonthlyBudget
                {
                    Year = year,
                    Month = month,
                    MonthlyIncome = 0,
                    EatingOutBudgetPerTime = 0,
                    UseExcludedDates = false
                };

                MonthlyBudgets.Add(budget);
            }

            return budget;
        }
    }
}


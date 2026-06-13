using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace _2022245132_LeeShinBeom_Winprog_Final
{
    public class JsonStorage
    {
        private string filePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "budget_data.json");

        public void Save(BudgetData data)
        {
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(filePath, json);
        }

        public BudgetData Load()
        {
            if (!File.Exists(filePath))
            {
                return new BudgetData();
            }

            try
            {
                string json = File.ReadAllText(filePath);
                BudgetData data = JsonConvert.DeserializeObject<BudgetData>(json);

                if (data == null)
                {
                    return new BudgetData();
                }

                FixNullLists(data);

                return data;
            }
            catch
            {
                return new BudgetData();
            }
        }

        private void FixNullLists(BudgetData data)
        {
            if (data.MonthlyBudgets == null)
            {
                data.MonthlyBudgets = new List<MonthlyBudget>();
            }

            if (data.RegularExpenses == null)
            {
                data.RegularExpenses = new List<RegularExpense>();
            }

            foreach (MonthlyBudget budget in data.MonthlyBudgets)
            {
                if (budget.EatingOutDays == null)
                {
                    budget.EatingOutDays = new List<DayOfWeek>();
                }

                if (budget.Expenses == null)
                {
                    budget.Expenses = new List<Expense>();
                }

                if (budget.ExcludedDates == null)
                {
                    budget.ExcludedDates = new List<ExcludedDate>();
                }
            }
        }
    }
}
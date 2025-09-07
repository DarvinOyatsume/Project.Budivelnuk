using System.Collections.Generic;

namespace Project1
{
    public static class BudgetService
    {
        public static decimal CalculateBudget(List<TaskItem> tasks)
        {
            decimal total = 0;
            foreach (var task in tasks)
            {
                total += task.DurationDays * task.Contractor.DailyRate;
            }
            return total;
        }
    }
}
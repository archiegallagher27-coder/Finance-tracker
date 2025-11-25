using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Services
{
    public class SummaryService
    {
        public Summary GenerateSummary(List<Transaction> transactions)
        {
            var summary = new Summary
            {
                TotalIncome = transactions
                    .Where(t => t.IsIncome)
                    .Sum(t => t.Amount),

                TotalExpenses = transactions
                    .Where(t => !t.IsIncome)
                    .Sum(t => t.Amount)
            };

            return summary;
        }

        public Summary GenerateMonthlySummary(List<Transaction> transactions, int year, int month)
        {
            var monthTransactions = transactions
                .Where(t => t.Date.Year == year && t.Date.Month == month)
                .ToList();

            return GenerateSummary(monthTransactions);
        }
    }
}
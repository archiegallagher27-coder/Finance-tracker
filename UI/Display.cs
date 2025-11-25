using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.UI
{
    public static class Display
    {
        public static void ShowTransactions(List<Transaction> transactions)
        {
            if (transactions.Count == 0)
            {
                Console.WriteLine("\nNo transactions found.\n");
                return;
            }

            Console.WriteLine("\n==== Transactions ====");

            foreach (var t in transactions)
            {
                Console.WriteLine(
                    $"ID: {t.Id} | {(t.IsIncome ? "+" : "-")}{t.Amount:C} | {t.Category} | {t.Date:yyyy-MM-dd} | {t.Description}"
                );
            }

            Console.WriteLine();
        }

        public static void ShowSummary(Summary summary)
        {
            Console.WriteLine("\n==== Summary ====");
            Console.WriteLine($"Total Income:   {summary.TotalIncome:C}");
            Console.WriteLine($"Total Expenses: {summary.TotalExpenses:C}");
            Console.WriteLine($"Net Balance:    {summary.NetBalance:C}\n");
        }
    }
}

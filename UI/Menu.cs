using PersonalFinanceTracker.Models;
using PersonalFinanceTracker.Services;
using PersonalFinanceTracker.UI;

namespace PersonalFinanceTracker.UI
{
    public class Menu
    {
        private readonly TransactionService _transactionService;
        private readonly SummaryService _summaryService;

        public Menu(TransactionService transactionService, SummaryService summaryService)
        {
            _transactionService = transactionService;
            _summaryService = summaryService;
        }

        public void Show()
        {
            while (true)
            {
                Console.WriteLine("==== Personal Finance Tracker ====");
                Console.WriteLine("1. Add Transaction");
                Console.WriteLine("2. View All Transactions");
                Console.WriteLine("3. Search Transactions");
                Console.WriteLine("4. Monthly Summary");
                Console.WriteLine("5. Delete Transaction");
                Console.WriteLine("0. Exit");
                Console.Write("Select an option: ");

                string? choice = Console.ReadLine();
                Console.Clear();

                switch (choice)
                {
                    case "1": AddTransaction(); break;
                    case "2": ViewAll(); break;
                    case "3": SearchTransactions(); break;
                    case "4": MonthlySummary(); break;
                    case "5": DeleteTransaction(); break;
                    case "0": return;
                    default:
                        Console.WriteLine("❌ Invalid option.");
                        break;
                }
            }
        }

        private void AddTransaction()
        {
            Console.WriteLine("=== Add Transaction ===");

            bool isIncome = InputHandler.GetString("Income or Expense (i/e): ").ToLower() == "i";

            decimal amount = InputHandler.GetDecimal("Amount: ");
            string category = InputHandler.GetString("Category: ");
            string description = InputHandler.GetString("Description: ");
            DateTime date = InputHandler.GetDate("Date (yyyy-mm-dd): ");

            var transaction = new Transaction
            {
                Amount = amount,
                Category = category,
                Description = description,
                Date = date,
                IsIncome = isIncome
            };

            _transactionService.Add(transaction);
            Console.WriteLine("\n✔ Transaction added!\n");
        }

        private void ViewAll()
        {
            var transactions = _transactionService.GetAll();
            Display.ShowTransactions(transactions);
        }

        private void SearchTransactions()
        {
            string keyword = InputHandler.GetString("Keyword: ");
            var results = _transactionService.Search(keyword);

            Display.ShowTransactions(results);
        }

        private void MonthlySummary()
        {
            int year = InputHandler.GetInt("Year: ");
            int month = InputHandler.GetInt("Month: ");

            var transactions = _transactionService.GetAll()
                .Where(t => t.Date.Year == year && t.Date.Month == month)
                .ToList();

            var summary = _summaryService.GenerateSummary(transactions);

            Display.ShowSummary(summary);
        }

        private void DeleteTransaction()
        {
            int id = InputHandler.GetInt("Transaction ID to delete: ");
            _transactionService.Delete(id);

            Console.WriteLine("✔ Transaction deleted!\n");
        }
    }
}

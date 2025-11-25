using PersonalFinanceTracker.Models;
using PersonalFinanceTracker.Data;

namespace PersonalFinanceTracker.Services
{
    public class TransactionService
    {
        private readonly IDataStore _dataStore;
        private List<Transaction> _transactions;

        public TransactionService(IDataStore dataStore)
        {
            _dataStore = dataStore;
            _transactions = _dataStore.LoadTransactions();
        }

        public List<Transaction> GetAll()
        {
            return _transactions.OrderByDescending(t => t.Date).ToList();
        }

        public void Add(Transaction transaction)
        {
            transaction.Id = _transactions.Count > 0
                ? _transactions.Max(t => t.Id) + 1
                : 1;

            _transactions.Add(transaction);
            _dataStore.SaveTransactions(_transactions);
        }

        public void Delete(int id)
        {
            var existing = _transactions.FirstOrDefault(t => t.Id == id);
            if (existing != null)
            {
                _transactions.Remove(existing);
                _dataStore.SaveTransactions(_transactions);
            }
        }

        public Transaction? GetById(int id)
        {
            return _transactions.FirstOrDefault(t => t.Id == id);
        }

        public void Update(Transaction updated)
        {
            var existing = GetById(updated.Id);
            if (existing != null)
            {
                existing.Amount = updated.Amount;
                existing.Category = updated.Category;
                existing.Description = updated.Description;
                existing.Date = updated.Date;
                existing.IsIncome = updated.IsIncome;

                _dataStore.SaveTransactions(_transactions);
            }
        }

        public List<Transaction> FilterByCategory(string category)
        {
            return _transactions
                .Where(t => t.Category.Equals(category, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(t => t.Date)
                .ToList();
        }

        public List<Transaction> Search(string keyword)
        {
            return _transactions
                .Where(t => t.Description.Contains(keyword, StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(t => t.Date)
                .ToList();
        }

        public List<Transaction> FilterByDateRange(DateTime start, DateTime end)
        {
            return _transactions
                .Where(t => t.Date >= start && t.Date <= end)
                .OrderByDescending(t => t.Date)
                .ToList();
        }
    }
}
using System.Collections.Generic;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Data
{
    public interface IDataStore
    {
        List<Transaction> LoadTransactions();
        void SaveTransactions(List<Transaction> transactions);
    }
}

using System.Text.Json;
using PersonalFinanceTracker.Models;

namespace PersonalFinanceTracker.Data
{
    public class JsonDataStore : IDataStore
    {
        private readonly string _filePath = "transactions.json";

        public List<Transaction> LoadTransactions()
        {
            if (!File.Exists(_filePath))
            {
                SaveTransactions(new List<Transaction>());
                return new List<Transaction>();
            }

            string json = File.ReadAllText(_filePath);
            return JsonSerializer.Deserialize<List<Transaction>>(json)
                   ?? new List<Transaction>();
        }

        public void SaveTransactions(List<Transaction> transactions)
        {
            string json = JsonSerializer.Serialize(
                transactions,
                new JsonSerializerOptions { WriteIndented = true }
            );

            File.WriteAllText(_filePath, json);
        }
    }
}

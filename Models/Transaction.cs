namespace PersonalFinanceTracker.Models
{
    public class Transaction
    {
        public int Id {get; set; }
        public decimal Amount {get; set; }
        public string Category {get; set; } = string.Empty;
        public string Description {get; set;} = string.Empty;
        public DateTime Date {get; set; }
        public bool IsIncome {get; set; }
    }
}
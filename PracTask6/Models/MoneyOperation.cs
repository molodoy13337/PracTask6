namespace PracTask6.Models
{
    public class MoneyOperation
    {
        public string Description { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public bool IsIncome { get; set; }
    }
}

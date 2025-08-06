namespace BankingSystem.Application.DTOs
{
    public class TransactionDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public string Type { get; set; } = null!;
        public DateTime Timestamp { get; set; }
    }
}

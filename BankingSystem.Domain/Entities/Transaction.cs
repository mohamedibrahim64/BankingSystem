using BankingSystem.Domain.Enums;


namespace BankingSystem.Domain.Entities
{
    public class Transaction
    {
        
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; } // deposit, withdraw, transfer
        public DateTime Timestamp { get; set; }

        public int AccountId { get; set; }
        public Account Account { get; set; }
    }
}

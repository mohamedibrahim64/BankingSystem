using BankingSystem.Domain.Enums;

namespace BankingSystem.Application.DTOs
{
    public class TransactionRequest
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
        public TransactionType Type { get; set; } // "deposit" or "withdraw"
    }
}

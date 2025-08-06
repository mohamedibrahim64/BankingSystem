using BankingSystem.Domain.Enums;

namespace BankingSystem.Application.DTOs
{
    public class AccountSummaryDto
    {
        public int Id { get; set; }
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        public string Type { get; set; }
        public AccountRank Rank { get; set; }
        
    }
}

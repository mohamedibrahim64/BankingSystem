
using BankingSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Domain.Entities
{
    public class Account
    {
        public int Id { get; set; }
        //[Required]
        public string AccountNumber { get; set; }
        public decimal Balance { get; set; }
        //[Required]
        public AccountType Type { get; set; } // "checking" or "savings"
        /*public AccountRank Rank
        {
            get
            {
                if (Balance < 1000) return AccountRank.Bronze;
                if (Balance < 1000000) return AccountRank.Silver;
                return AccountRank.Emerald;
            }
        }*/

        public ICollection<Transaction>? Transactions { get; set; } = new List<Transaction>();

    }
}

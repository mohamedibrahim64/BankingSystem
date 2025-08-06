namespace BankingSystem.Application.Transactions.Commands.Deposit
{
    public class DepositCommand
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
    }
}

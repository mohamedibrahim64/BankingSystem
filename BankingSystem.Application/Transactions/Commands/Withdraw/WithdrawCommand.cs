namespace BankingSystem.Application.Transactions.Commands.Withdraw
{
    public class WithdrawCommand
    {
        public int AccountId { get; set; }
        public decimal Amount { get; set; }
    }
}

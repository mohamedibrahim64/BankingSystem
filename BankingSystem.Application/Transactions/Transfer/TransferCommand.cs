namespace BankingSystem.Application.Transactions.Commands.Transfer
{
    public class TransferCommand
    {
        public int FromAccountId { get; set; }
        public int ToAccountId { get; set; }
        public decimal Amount { get; set; }
    }
}

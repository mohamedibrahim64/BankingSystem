namespace BankingSystem.Application.Accounts.Queries.GetAccountBalance
{
    public class GetAccountBalanceQuery
    {
        public int AccountId { get; }

        public GetAccountBalanceQuery(int accountId)
        {
            AccountId = accountId;
        }
    }
}

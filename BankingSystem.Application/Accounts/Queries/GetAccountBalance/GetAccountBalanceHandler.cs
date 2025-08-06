using BankingSystem.Application.Interfaces;

namespace BankingSystem.Application.Accounts.Queries.GetAccountBalance
{
    public class GetAccountBalanceHandler
    {
        private readonly IAccountRepository _repository;

        public GetAccountBalanceHandler(IAccountRepository repository)
        {
            _repository = repository;
        }

        public decimal? Handle(GetAccountBalanceQuery query)
        {
            return _repository.GetBalance(query.AccountId);
        }
    }
}

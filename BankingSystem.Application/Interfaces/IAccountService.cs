
using BankingSystem.Application.Accounts.Commands.CreateAccount;
using BankingSystem.Application.DTOs;
using BankingSystem.Domain.Entities;


namespace BankingSystem.Application.Interfaces
{
    public interface IAccountService
    {
        IEnumerable<Account> GetAll(int page, int pageSize);
        IEnumerable<AccountSummaryDto> GetAccountSummaries(int page, int pageSize);
        AccountSummaryDto? GetById(int id);
        decimal? GetBalance(int id);
        AccountSummaryDto Create(CreateAccountCommand command);
    }
}

using BankingSystem.Domain.Entities;

namespace BankingSystem.Application.Interfaces
{
    public interface IAccountRepository
    {
        IEnumerable<Account> GetAll(int page,int pageSize);
        Account? GetById(int id);
        decimal? GetBalance(int id);
        bool Exists (string accountNumber);
        void add(Account account);
        void save();
    }
}

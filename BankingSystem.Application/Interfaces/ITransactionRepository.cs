
using BankingSystem.Domain.Entities;

namespace BankingSystem.Application.Interfaces
{
    public interface ITransactionRepository
    {
        void add(Transaction transaction);
        void Save();
    }
}

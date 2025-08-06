using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using BankingSystem.Infrastructure.Data;

namespace BankingSystem.Repositories
{
    public class TransactionRepository : Application.Interfaces.ITransactionRepository
    {
        private readonly BankDbContext _context;

        public TransactionRepository(BankDbContext context)
        {
            _context = context;
        }

        public void add(Transaction transaction)
        {
            _context.Transactions.Add(transaction);
        }

        public void Save()
        {
            _context.SaveChanges();
        }
    }
}

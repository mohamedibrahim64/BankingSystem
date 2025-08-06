using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using BankingSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BankingSystem.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private readonly BankDbContext _context;

        public AccountRepository(BankDbContext context)
        {
            _context = context;
        }
        public IEnumerable<Account> GetAll(int page,int pageSize)
        {
            return _context.Accounts
         .OrderBy(a => a.Id)
         .Skip((page - 1) * pageSize)
         .Take(pageSize)
         .ToList();
        }

        public Account? GetById(int id)
        {
            return _context.Accounts
                .Include(a => a.Transactions)
                .FirstOrDefault(a => a.Id == id);
        }

        public decimal? GetBalance(int id)
        {
            return _context.Accounts
                .Where(a => a.Id == id)
                .Select(a => (decimal?)a.Balance)
                .FirstOrDefault();

        }
        public bool Exists(string accountNumber)
        {
            return _context.Accounts.Any(a => a.AccountNumber == accountNumber);
        }
        public void add(Account account)
        {
            _context.Accounts.Add(account);
        }
        public void save()
        {
            _context.SaveChanges();
        }
    }
    }

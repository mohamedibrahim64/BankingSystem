using BankingSystem.Domain.Entities;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;


namespace BankingSystem.Infrastructure.Data
{
    public class BankDbContext : IdentityDbContext<User>
    {
        public BankDbContext(DbContextOptions<BankDbContext> options) : base(options) { }

        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Account>()
               
                .HasIndex(a => a.AccountNumber)
                .IsUnique();

            modelBuilder.Entity<Transaction>()
                .HasOne(x => x.Account)
                .WithMany(x => x.Transactions)
                .HasForeignKey(x => x.AccountId);

            modelBuilder.Entity<Account>()
                .Property(a => a.Type)
                .HasConversion<string>();
            modelBuilder.Entity<Transaction>()
                .Property(t => t.Type)
                .HasConversion<string>();
            modelBuilder.Entity<Account>()
    .Property(a => a.Balance)
    .HasPrecision(18, 2); // or whatever precision you need

            modelBuilder.Entity<Transaction>()
                .Property(t => t.Amount)
                .HasPrecision(18, 2);



        }
    }
}

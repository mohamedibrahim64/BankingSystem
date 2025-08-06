using Microsoft.Extensions.DependencyInjection;
using Microsoft.EntityFrameworkCore;
using BankingSystem.Application.Interfaces;
using Microsoft.Extensions.Configuration;

using BankingSystem.Repositories;
using BankingSystem.Infrastructure.Data;


namespace BankingSystem.Infrastructure.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<BankDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

            services.AddScoped<IAccountRepository, AccountRepository>();
            services.AddScoped<ITransactionRepository, TransactionRepository>();

            return services;
        }
    }
}

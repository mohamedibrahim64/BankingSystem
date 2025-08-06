using AutoMapper;
using BankingSystem.Application.Interfaces;
using BankingSystem.Application.Mappings;
using BankingSystem.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace BankingSystem.Application.DependencyInjection
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddScoped<IAccountService, AccountService>();
            services.AddScoped<ITransactionService, TransactionService>();
            




            return services;
        }
    }
}

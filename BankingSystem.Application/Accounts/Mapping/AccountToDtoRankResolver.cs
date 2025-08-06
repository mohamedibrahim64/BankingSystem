using AutoMapper;
using BankingSystem.Application.DTOs;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Enums;


namespace BankingSystem.Application.Accounts.Mapping
{
    public class AccountToDtoRankResolver : IValueResolver<Account, AccountSummaryDto, AccountRank>
    {
        public AccountRank Resolve(Account source, AccountSummaryDto destination, AccountRank destMember, ResolutionContext context)
        {
            if (source.Balance >= 1_000_000)
                return AccountRank.Emerald;
            if (source.Balance >= 100_000)
                return AccountRank.Silver;
            return AccountRank.Bronze;
        }
    }
}

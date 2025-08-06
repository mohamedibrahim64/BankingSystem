using AutoMapper;
using BankingSystem.Application.Accounts.Commands.CreateAccount;
using BankingSystem.Application.DTOs;
using BankingSystem.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem.Application.Accounts.Mapping
{
    public class MappingProfile: Profile
    {
        public MappingProfile()
        {
            CreateMap<Account, AccountSummaryDto>()
            .ForMember(dest => dest.Rank, opt =>
                opt.MapFrom<AccountToDtoRankResolver>());
            CreateMap<CreateAccountCommand, Account>();






        }

    }
}

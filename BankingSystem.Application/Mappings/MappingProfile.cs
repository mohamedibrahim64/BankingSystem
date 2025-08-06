using AutoMapper;
using BankingSystem.Application.Accounts.Commands.CreateAccount;
using BankingSystem.Application.Accounts.Mapping;
using BankingSystem.Application.DTOs;
using BankingSystem.Application.Transactions.Commands.Deposit;
using BankingSystem.Application.Transactions.Commands.Transfer;
using BankingSystem.Application.Transactions.Commands.Withdraw;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Enums;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace BankingSystem.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            
            CreateMap<TransactionRequest, Transaction>();
            CreateMap<TransferRequest, Transaction>();

            CreateMap<Transaction, TransactionDto>()
    .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()));

            CreateMap<Account, AccountSummaryDto>()
    .ForMember(dest => dest.Type, opt => opt.MapFrom(src => src.Type.ToString()))
    .ForMember(dest => dest.Rank, opt => opt.MapFrom<AccountToDtoRankResolver>());

            CreateMap<Account, AccountDetailsDto>()
                .IncludeBase<Account, AccountSummaryDto>()
                .ForMember(dest => dest.Transactions, opt => opt.MapFrom(src => src.Transactions));



            CreateMap<DepositCommand, Transaction>()
            .ForMember(dest => dest.Type, opt => opt.MapFrom(src => TransactionType.Deposit))
            .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(_ => DateTime.UtcNow));
            CreateMap<WithdrawCommand, Transaction>()
           .ForMember(dest => dest.Type, opt => opt.MapFrom(_ => TransactionType.Withdraw)) 
           .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(_ => DateTime.UtcNow));
            CreateMap<TransferCommand, Transaction>()
     .ForMember(dest => dest.Timestamp, opt => opt.MapFrom(_ => DateTime.UtcNow))
     .ForMember(dest => dest.Amount, opt => opt.MapFrom(src => src.Amount));

            CreateMap<CreateAccountCommand, Account>();


        }
    }
}

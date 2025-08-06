using AutoMapper;
using BankingSystem.Application.DTOs;
using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;

namespace BankingSystem.Application.Accounts.Queries.GetAccountById
{
    public class GetAccountByIdHandler
    {
        private readonly IAccountRepository _repository;
        private readonly IMapper _mapper;

        public GetAccountByIdHandler(IAccountRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public AccountSummaryDto? Handle(GetAccountByIdQuery query)
        {
            var account = _repository.GetById(query.Id);
            return account == null ? null : _mapper.Map<AccountDetailsDto>(account);
        }
    }
}

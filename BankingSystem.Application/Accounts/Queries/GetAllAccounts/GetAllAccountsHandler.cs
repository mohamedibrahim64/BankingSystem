using AutoMapper;
using BankingSystem.Application.DTOs;
using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;

namespace BankingSystem.Application.Accounts.Queries.GetAllAccounts
{
    public class GetAllAccountsHandler
    {
        private readonly IAccountRepository _repository;
        private readonly IMapper _mapper;

        public GetAllAccountsHandler(IAccountRepository repository, IMapper mapper)
        {
            _repository = repository;
            _mapper = mapper;
        }

        public IEnumerable<AccountSummaryDto> Handle(GetAllAccountsQuery query)
        {
            var accounts = _repository.GetAll(query.Page, query.PageSize);
            return _mapper.Map<IEnumerable<AccountSummaryDto>>(accounts);
        }
    }
}

using AutoMapper;
using BankingSystem.Application.Accounts.Commands.CreateAccount;
using BankingSystem.Application.Accounts.Queries.GetAccountBalance;
using BankingSystem.Application.Accounts.Queries.GetAccountById;
using BankingSystem.Application.Accounts.Queries.GetAllAccounts;
using BankingSystem.Application.DTOs;
using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using Microsoft.Extensions.Logging;



namespace BankingSystem.Application.Services

{
    public class AccountService : IAccountService
    {
        private readonly IAccountRepository _repository;
        private readonly IMapper _mapper;
        private readonly ILogger<AccountService> _logger;
        private readonly CreateAccountHandler _createAccountHandler;
        public AccountService (IAccountRepository repository, IMapper mapper, ILogger<AccountService> logger, CreateAccountHandler createAccountHandler)
        {
            _repository = repository;
            _mapper = mapper;
            _logger = logger;
            _createAccountHandler = createAccountHandler;
        }
        public IEnumerable<Account> GetAll(int page,int pageSize)
        {
            return _repository.GetAll(page,pageSize); 
        }
        public IEnumerable<AccountSummaryDto> GetAccountSummaries(int page,int pageSize)
        {
            var query = new GetAllAccountsQuery { Page = page, PageSize = pageSize };
            var handler = new GetAllAccountsHandler(_repository, _mapper);
            return handler.Handle(query);
        }

        public AccountSummaryDto? GetById(int id)
        {
            var query = new GetAccountByIdQuery(id);
            var handler = new GetAccountByIdHandler(_repository, _mapper);
            return handler.Handle(query);
        }
        public decimal? GetBalance(int id)
        {
            var query = new GetAccountBalanceQuery(id);
            var handler = new GetAccountBalanceHandler(_repository);
            return handler.Handle(query);
        }
        public AccountSummaryDto Create(CreateAccountCommand command)
        {
            return _createAccountHandler.Handle(command);
        }
    
    }
}

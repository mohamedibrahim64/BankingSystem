using AutoMapper;
using BankingSystem.Application.DTOs;
using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankingSystem.Application.Accounts.Commands.CreateAccount
{
    public class CreateAccountHandler
    {
            private readonly IAccountRepository _repository;
            private readonly IMapper _mapper;
            private readonly ILogger<CreateAccountHandler> _logger;

        public CreateAccountHandler(IAccountRepository repository, IMapper mapper, ILogger<CreateAccountHandler> logger)
            {
                _repository = repository;
                _mapper = mapper;
                _logger = logger;
            }

            public AccountSummaryDto Handle(CreateAccountCommand command)
        {
            _logger.LogInformation("Starting account creation for AccountNumber: {AccountNumber}", command.AccountNumber);
            var account = _mapper.Map<Account>(command);

            if (_repository.Exists(account.AccountNumber))
            {
                _logger.LogWarning("Account creation failed: Duplicate AccountNumber: {AccountNumber}", command.AccountNumber);
                throw new Exception("Account number already exists.");
            }

            _repository.add(account);
            _repository.save();
            _logger.LogInformation("Account created successfully with ID: {AccountId}", account.Id);

            return _mapper.Map<AccountSummaryDto>(account);
        }

    }
}

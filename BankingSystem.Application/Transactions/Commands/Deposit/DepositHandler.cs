using AutoMapper;
using BankingSystem.Application.Accounts.Commands.CreateAccount;
using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Enums;
using Microsoft.Extensions.Logging;


namespace BankingSystem.Application.Transactions.Commands.Deposit
{
    public class DepositHandler
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly ILogger<DepositHandler> _logger;


        private readonly IMapper _mapper;

        

        public DepositHandler(
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository,
            IMapper mapper,ILogger<DepositHandler> logger)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _mapper = mapper;
            _logger = logger;
        }


        public decimal Handle(DepositCommand command)
        {
            _logger.LogInformation("Attempting deposit for AccountId: {AccountId}, Amount: {Amount}", command.AccountId, command.Amount);
            var account = _accountRepository.GetById(command.AccountId);
            if (account == null)
            {
                _logger.LogError("Account not found: {AccountId}", command.AccountId);
                throw new Exception("Account not found.");
            }
            account.Balance += command.Amount;

            var transaction = _mapper.Map<Transaction>(command);
            transaction.AccountId = account.Id;


            _transactionRepository.add(transaction);
            _accountRepository.save();
            _logger.LogInformation("Deposit successful. New Balance: {Balance}", account.Balance);
            return account.Balance;
        }
    }
}

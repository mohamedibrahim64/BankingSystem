using AutoMapper;
using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Enums;
using Microsoft.Extensions.Logging;


namespace BankingSystem.Application.Transactions.Commands.Withdraw
{
    public class WithdrawHandler
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<WithdrawHandler> _logger;
        private readonly int OverdraftLimit = 500;

       

        public WithdrawHandler(
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository,
            IMapper mapper,
            ILogger<WithdrawHandler>logger)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public decimal Handle(WithdrawCommand command)
        {
            _logger.LogInformation("Attempting withdrawal for AccountId: {AccountId}, Amount: {Amount}", command.AccountId, command.Amount);
            var account = _accountRepository.GetById(command.AccountId);
            if (account == null)
            {
                _logger.LogError("Account not found: {AccountId}", command.AccountId);
                throw new Exception("Account not found.");
            }
            if (account.Type == AccountType.Savings && account.Balance < command.Amount)
            {
                _logger.LogWarning("Savings account cannot be overdrawn. AccountId: {AccountId}", command.AccountId);
                throw new Exception("Savings accounts cannot be overdrawn.");
            }

            if (account.Type == AccountType.Checking && account.Balance + OverdraftLimit < command.Amount)
            {
                _logger.LogWarning("Checking account overdraft exceeded. AccountId: {AccountId}", command.AccountId);
                throw new Exception("Checking accounts cannot be overdrawn by more than " + OverdraftLimit);
            }
            account.Balance -= command.Amount;

            var transaction = _mapper.Map<Transaction>(command);
            transaction.AccountId = account.Id;

            _transactionRepository.add(transaction);
            _accountRepository.save();
            _logger.LogInformation("Withdrawal successful. New Balance: {Balance}", account.Balance);
            return account.Balance;
        }
    }
}

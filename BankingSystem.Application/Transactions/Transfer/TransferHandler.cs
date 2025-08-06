using AutoMapper;
using BankingSystem.Application.Interfaces;
using BankingSystem.Domain.Entities;
using BankingSystem.Domain.Enums;
using Microsoft.Extensions.Logging;


namespace BankingSystem.Application.Transactions.Commands.Transfer
{
    public class TransferHandler
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<TransferHandler> _logger;
        private readonly int OverdraftLimit = 500;

        public TransferHandler(
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository,
            IMapper mapper,
            ILogger<TransferHandler> logger)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _mapper = mapper;
            _logger = logger;
        }

        public void Handle(TransferCommand command)
        {
            _logger.LogInformation("Starting transfer: FromAccountId={From}, ToAccountId={To}, Amount={Amount}",
                command.FromAccountId, command.ToAccountId, command.Amount);
            var fromAccount = _accountRepository.GetById(command.FromAccountId);
            var toAccount = _accountRepository.GetById(command.ToAccountId);

            if (fromAccount == null || toAccount == null) {
                _logger.LogError("Transfer failed. One or both accounts not found: FromAccountId={From}, ToAccountId={To}",
                     command.FromAccountId, command.ToAccountId);
                throw new Exception("One or both accounts not found."); }

            if (fromAccount.Type == AccountType.Savings && fromAccount.Balance < command.Amount) { 
                _logger.LogWarning("Savings account can't transfer more than balance. AccountId={From}", fromAccount.Id);
            throw new Exception("Savings accounts cannot be overdrawn.");
            }

            if (fromAccount.Type == AccountType.Checking && fromAccount.Balance + OverdraftLimit < command.Amount) {
                _logger.LogWarning("Checking overdraft exceeded on transfer. AccountId={From}", fromAccount.Id);
                throw new Exception("Checking account overdraft limit exceeded.");
            }
            // 1. Withdraw from source
            fromAccount.Balance -= command.Amount;

            // 2. Deposit to target
            toAccount.Balance += command.Amount;

            // 3. Record both transactions
            // Withdraw from source
            var withdrawTransaction = _mapper.Map<Transaction>(command);
            withdrawTransaction.Type = TransactionType.Withdraw;
            withdrawTransaction.AccountId = fromAccount.Id;

            // Deposit to target
            var depositTransaction = _mapper.Map<Transaction>(command);
            depositTransaction.Type = TransactionType.Deposit;
            depositTransaction.AccountId = toAccount.Id;


            _transactionRepository.add(withdrawTransaction);
            _transactionRepository.add(depositTransaction);
            _accountRepository.save();
            _logger.LogInformation("Transfer successful. FromAccount NewBalance={FromBalance}, ToAccount NewBalance={ToBalance}",
                fromAccount.Balance, toAccount.Balance);
        }
    }
}

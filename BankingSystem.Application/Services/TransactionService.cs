using AutoMapper;
using BankingSystem.Application.Interfaces;
using BankingSystem.Application.Transactions.Commands.Deposit;
using BankingSystem.Application.Transactions.Commands.Transfer;
using BankingSystem.Application.Transactions.Commands.Withdraw;
using Microsoft.Extensions.Logging;


namespace BankingSystem.Application.Services
{
    public class TransactionService : ITransactionService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<DepositHandler> _logger;
        private readonly ILogger<WithdrawHandler> _logger1;
        private readonly ILogger<TransferHandler> _logger2;


        public TransactionService(
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository,
            IMapper mapper,
            ILogger<DepositHandler> logger,
            ILogger<WithdrawHandler> logger1,
            ILogger<TransferHandler> logger2)
        {
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
            _mapper = mapper;
            _logger = logger;
            _logger1 = logger1;
            _logger2 = logger2;
        }

        public decimal Deposit(DepositCommand command)
        {
            var handler = new DepositHandler(_accountRepository, _transactionRepository, _mapper,_logger);
            return handler.Handle(command);
        }

        public decimal Withdraw(WithdrawCommand command)
        {
            var handler = new WithdrawHandler(_accountRepository, _transactionRepository, _mapper,_logger1);
            return handler.Handle(command);
        }

        public void Transfer(TransferCommand command)
        {
            var handler = new TransferHandler(_accountRepository, _transactionRepository, _mapper,_logger2);
            handler.Handle(command);
        }
    }
}

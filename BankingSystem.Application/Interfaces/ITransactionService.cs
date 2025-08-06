using BankingSystem.Application.Transactions.Commands.Deposit;
using BankingSystem.Application.Transactions.Commands.Withdraw;
using BankingSystem.Application.Transactions.Commands.Transfer;

namespace BankingSystem.Application.Interfaces
{
    public interface ITransactionService
    {
        decimal Deposit(DepositCommand command);
        decimal Withdraw(WithdrawCommand command);
        void Transfer(TransferCommand command);
    }
}

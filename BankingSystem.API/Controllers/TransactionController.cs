using BankingSystem.Application.Interfaces;
using BankingSystem.Application.Transactions.Commands.Deposit;
using BankingSystem.Application.Transactions.Commands.Transfer;
using BankingSystem.Application.Transactions.Commands.Withdraw;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BankingSystem.API.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class TransactionController : ControllerBase
    {
        private readonly ITransactionService _transactionService;

        public TransactionController(ITransactionService transactionService)
        {
            _transactionService = transactionService;
        }
        [Authorize(Roles = "Admin")]
        [HttpPost("deposit")]
        public IActionResult Deposit([FromBody] DepositCommand command)
        {
            try
            {
                var balance = _transactionService.Deposit(command);
                return Ok(new { message = "Deposit successful", balance });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("withdraw")]
        public IActionResult Withdraw([FromBody] WithdrawCommand command)
        {
            try
            {
                var balance = _transactionService.Withdraw(command);
                return Ok(new { message = "Withdrawal successful", balance });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("transfer")]
        public IActionResult Transfer([FromBody] TransferCommand command)
        {
            try
            {
                _transactionService.Transfer(command);
                return Ok(new { message = "Transfer successful" });
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}

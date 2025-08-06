using BankingSystem.Application.Accounts.Commands.CreateAccount;
using BankingSystem.Application.Interfaces;

using BankingSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BankingSystem.API.Controllers
{

    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly IAccountService _service;

        public AccountController(IAccountService service)
        {
            _service = service;
        }

        //[AllowAnonymous]
        //[Authorize]
        [HttpGet]
        public IActionResult GetAllAccounts([FromQuery] int page = 1, [FromQuery] int pageSize = 10)
        {
            var loggedUser = User.Claims.ToList();
            var summaries = _service.GetAccountSummaries(page, pageSize);
            return Ok(summaries);
        }

        
        [HttpPost]
        public IActionResult CreateAccount([FromBody] CreateAccountCommand command)
        {
            try
            {
                var created = _service.Create(command);
                return CreatedAtAction(nameof(GetAllAccounts), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
        
        [HttpGet("check-auth")]
        public IActionResult CheckAuth()
        {
            var username = User.Identity?.Name;
            var role = User.Claims.FirstOrDefault(c => c.Type == ClaimTypes.Role)?.Value;
            return Ok(new { username, role });
        }
        [HttpGet("{id}")]
        public IActionResult GetAccountByID(int id)
        {
            Console.WriteLine($"[DEBUG] User.Identity.IsAuthenticated: {User.Identity?.IsAuthenticated}");
            Console.WriteLine($"[DEBUG] User.Identity.Name: {User.Identity?.Name}");

            foreach (var claim in User.Claims)
            {
                Console.WriteLine($"[DEBUG] Claim: {claim.Type} = {claim.Value}");
            }

            var account = _service.GetById(id);
            if (account == null)
            {
                Console.WriteLine($"[DEBUG] No account found with ID: {id}");
                return NotFound();
            }

            Console.WriteLine($"[DEBUG] Account found: {account.AccountNumber}");
            return Ok(account);
        }


        [HttpGet("{id}/balance")]
        public IActionResult GetAccountBalance(int id)
        {
            var balance = _service.GetBalance(id);

            if (balance == null)
            {
                return NotFound("Account not found.");
            }

            return Ok(new { balance });
        }


    }
}

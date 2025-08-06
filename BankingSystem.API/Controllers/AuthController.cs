using BankingSystem.Application.DTOs;
using BankingSystem.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;

namespace BankingSystem.API.Controllers
{
    [ApiController]

    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        //[Authorize(Roles = "Admin")]
        [AllowAnonymous]
        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            var result = await _authService.RegisterAsync(dto);
            if (!result.Success)
                return BadRequest(result);
            return Ok(result);
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            var result = await _authService.LoginAsync(dto);
            if (!result.Success)
                return Unauthorized(result);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("check-auth")]
        public IActionResult CheckAuth()
        {
            var username = User.Identity?.Name;
            var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();

            return Ok(new
            {
                Username = username,
                IsAuthenticated = User.Identity?.IsAuthenticated,
                ClaimsCount = claims.Count,
                Claims = claims
            });
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("promote-to-admin")]
        public async Task<IActionResult> PromoteToAdmin([FromBody] PromoteUserDto dto,
            [FromServices] UserManager<BankingSystem.Domain.Entities.User> userManager)
        {
            if (string.IsNullOrWhiteSpace(dto.UserNameOrEmail))
                return BadRequest(new { error = "Username or email is required." });

            var user = await userManager.FindByNameAsync(dto.UserNameOrEmail)
                ?? await userManager.FindByEmailAsync(dto.UserNameOrEmail);
            if (user == null)
                return NotFound(new { error = "User not found." });

            var result = await userManager.AddToRoleAsync(user, "Admin");
            if (!result.Succeeded)
                return BadRequest(new { error = "Failed to promote user.", details = result.Errors });

            return Ok(new { message = $"User '{user.UserName}' promoted to Admin." });
        }
    }
}

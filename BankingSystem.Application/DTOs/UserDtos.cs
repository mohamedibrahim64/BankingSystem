using System.ComponentModel.DataAnnotations;

namespace BankingSystem.Application.DTOs
{
    public class RegisterDto
    {
        [Required]
        public string UserName { get; set; } = null!;
        [Required]
        public string Email { get; set; } = null!;
        [Required]
        public string Password { get; set; } = null!;
    }

    public class LoginDto
    {
        public string UserName { get; set; } = null!;
        public string Password { get; set; } = null!;
    }

    public class AuthResultDto
    {
        public bool Success { get; set; }
        public string Token { get; set; } = string.Empty;
        public IEnumerable<string>? Errors { get; set; }
    }
    public class PromoteUserDto
    {
        public string UserNameOrEmail { get; set; } = string.Empty;
    }
}

// IAuthService.cs
using BankingSystem.Application.DTOs;
using System.Threading.Tasks;

namespace BankingSystem.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResultDto> RegisterAsync(RegisterDto model);
        Task<AuthResultDto> LoginAsync(LoginDto model);
    }
}

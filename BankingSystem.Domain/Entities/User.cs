using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;

namespace BankingSystem.Domain.Entities
{
    public class User : IdentityUser
    {
        public string Role { get; set; } = "User";
    }
}

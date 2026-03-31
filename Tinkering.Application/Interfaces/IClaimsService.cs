using Tinkering.Infrastructure.Models;

namespace Tinkering.Application.Services
{
    public interface IClaimsService
    {
        Task<List<System.Security.Claims.Claim>> GetUserClaimsAsync(ApplicationUser user);
    }
}

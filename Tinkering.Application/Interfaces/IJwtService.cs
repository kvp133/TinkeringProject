using System.Security.Claims;
using Tinkering.Infrastructure.Models;

namespace Tinkering.Application.Services
{
    public interface IJwtService
    {
        string GenerateJwtToken(ApplicationUser user, IList<string> roles, IEnumerable<Claim>? additionalClaims = null);
        string GenerateRefreshToken();
        bool ValidateRefreshToken(string refreshToken);
    }
}

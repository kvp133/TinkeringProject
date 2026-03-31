using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using System.Security.Claims;
using Tinkering.Constants;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Services
{
    public class ClaimsService : IClaimsService
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationContextDB _context;

        public ClaimsService(UserManager<ApplicationUser> userManager, ApplicationContextDB context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<List<Claim>> GetUserClaimsAsync(ApplicationUser user)
        {
            var claims = new List<Claim>();

            // Get user roles
            var roles = await _userManager.GetRolesAsync(user);
            foreach (var role in roles)
            {
                claims.Add(new Claim(ClaimTypes.Role, role));
            }

            // Admin flag: treat role "Admin" as admin
            var isAdmin = roles.Any(r => r.Equals("Admin", StringComparison.OrdinalIgnoreCase));
            if (isAdmin)
            {
                claims.Add(new Claim(JwtClaimTypes.FlagAdmin, "1"));
            }

            // Load role-based permissions into claims
            if (roles.Any())
            {
                var roleIds = await _context.Roles
                    .Where(r => roles.Contains(r.Name!))
                    .Select(r => r.Id)
                    .ToListAsync();

                var permissions = await _context.Sys_RolePermissions
                    .Where(rp => roleIds.Contains(rp.RoleId) && rp.FlagActive)
                    .Join(_context.Sys_Permissions.Where(p => p.FlagActive),
                          rp => rp.PermissionCode,
                          p => p.PermissionCode,
                          (rp, p) => p.PermissionCode)
                    .Distinct()
                    .ToListAsync();

                foreach (var permission in permissions)
                {
                    claims.Add(new Claim(JwtClaimTypes.Permission, permission));
                }
            }

            return claims;
        }

    }
}

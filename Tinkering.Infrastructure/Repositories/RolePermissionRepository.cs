using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure;

namespace Tinkering.Infrastructure.Repositories
{
    public interface IRolePermissionRepository
    {
        /// <summary>
        /// Gets active role-permission mappings by role id.
        /// </summary>
        Task<List<Sys_RolePermission>> GetByRoleIdAsync(string roleId, CancellationToken cancellationToken = default);
        /// <summary>
        /// Gets active role-permission mappings by permission code.
        /// </summary>
        Task<List<Sys_RolePermission>> GetByPermissionCodeAsync(string permissionCode, CancellationToken cancellationToken = default);
        /// <summary>
        /// Replaces all permissions of the specified role with the provided set.
        /// </summary>
        Task ReplaceRolePermissionsAsync(string roleId, List<string> permissionCodes, string createBy, CancellationToken cancellationToken = default);
        /// <summary>
        /// Checks whether a role currently has a specific permission (active mapping).
        /// </summary>
        Task<bool> RoleHasPermissionAsync(string roleId, string permissionCode, CancellationToken cancellationToken = default);
    }

    public class RolePermissionRepository : IRolePermissionRepository
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Sys_RolePermission> _rolePermissions;

        public RolePermissionRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _rolePermissions = _dbContext.Set<Sys_RolePermission>();
        }

        /// <summary>
        /// Gets active role-permission mappings by role id.
        /// </summary>
        public async Task<List<Sys_RolePermission>> GetByRoleIdAsync(string roleId, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _rolePermissions
                    .Where(rp => rp.RoleId == roleId && rp.FlagActive)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get permissions for role {roleId}.", ex);
            }
        }

        /// <summary>
        /// Gets active role-permission mappings by permission code.
        /// </summary>
        public async Task<List<Sys_RolePermission>> GetByPermissionCodeAsync(string permissionCode, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _rolePermissions
                    .Where(rp => rp.PermissionCode == permissionCode && rp.FlagActive)
                    .ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to get roles for permission {permissionCode}.", ex);
            }
        }

        /// <summary>
        /// Replaces all permissions of the specified role with the provided set.
        /// </summary>
        public async Task ReplaceRolePermissionsAsync(string roleId, List<string> permissionCodes, string createBy, CancellationToken cancellationToken = default)
        {
            try
            {
                using var transaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
                
                // Get all existing permissions for this role (both active and inactive)
                var allExisting = await _rolePermissions
                    .Where(rp => rp.RoleId == roleId)
                    .ToListAsync(cancellationToken);

                var distinctCodes = permissionCodes.Distinct().ToList();
                var now = DateTime.UtcNow;

                // Process each existing permission
                foreach (var existing in allExisting)
                {
                    if (distinctCodes.Contains(existing.PermissionCode))
                    {
                        // Permission is in new list - activate if inactive
                        if (!existing.FlagActive)
                        {
                            existing.FlagActive = true;
                            existing.LogUpdBy = createBy;
                            existing.LogUpdDTime = now;
                        }
                    }
                    else
                    {
                        // Permission is not in new list - deactivate if active
                        if (existing.FlagActive)
                        {
                            existing.FlagActive = false;
                            existing.LogUpdBy = createBy;
                            existing.LogUpdDTime = now;
                        }
                    }
                }

                // Add new permissions that don't exist yet
                var existingCodes = allExisting.Select(e => e.PermissionCode).ToList();
                foreach (var permissionCode in distinctCodes)
                {
                    if (!existingCodes.Contains(permissionCode))
                    {
                        var newRolePermission = new Sys_RolePermission
                        {
                            RoleId = roleId,
                            PermissionCode = permissionCode,
                            CreateBy = createBy,
                            CreateDTime = now,
                            FlagActive = true
                        };
                        await _rolePermissions.AddAsync(newRolePermission, cancellationToken);
                    }
                }

                await _dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to replace permissions for role {roleId}.", ex);
            }
        }

        /// <summary>
        /// Checks whether a role currently has a specific permission (active mapping).
        /// </summary>
        public async Task<bool> RoleHasPermissionAsync(string roleId, string permissionCode, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _rolePermissions
                    .AnyAsync(rp => rp.RoleId == roleId && 
                                   rp.PermissionCode == permissionCode && 
                                   rp.FlagActive, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to check if role has permission.", ex);
            }
        }
    }
}


using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Models;

namespace Tinkering.Infrastructure.Repositories
{
    public class SysUserRepository : IBaseRepository<ApplicationUser>
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ApplicationContextDB _dbContext;

        public SysUserRepository(UserManager<ApplicationUser> userManager, ApplicationContextDB dbContext)
        {
            _userManager = userManager;
            _dbContext = dbContext;
        }
        public async Task<ApplicationUser> AddAsync(ApplicationUser entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check duplicate by email before creating
                var exists = await _userManager.Users.AnyAsync(x => x.Email == entity.Email, cancellationToken);
                if (exists)
                {
                    throw new InvalidOperationException($"Email '{entity.Email}' already exists.");
                }

                var result = await _userManager.CreateAsync(entity);
                if (!result.Succeeded)
                {
                    var errorDescriptions = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to add Sys_User: {errorDescriptions}");
                }
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Sys_User due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Sys_User.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<ApplicationUser> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var names = entities.Select(e => e.Email).ToList();
                var duplicateInput = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate Email '{duplicateInput}' found in input.");
                }

                var existingNames = await _userManager.Users.Where(x => names.Contains(x.Email))
                    .Select(x => x.Email)
                    .ToListAsync(cancellationToken);
                if (existingNames.Any())
                {
                    throw new InvalidOperationException($"Email (s) already exist: {string.Join(", ", existingNames)}");
                }

                foreach (var entity in entities)
                {
                    var result = await _userManager.CreateAsync(entity);
                    if (!result.Succeeded)
                    {
                        var errorDescriptions = string.Join(", ", result.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Failed to add Sys_User '{entity.Email}': {errorDescriptions}");
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Sys_User range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Sys_User range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<ApplicationUser, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _userManager.Users.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Sys_User.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<ApplicationUser, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _userManager.Users.CountAsync(cancellationToken)
                    : await _userManager.Users.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Sys_User records.", ex);
            }
        }

        public async Task<List<ApplicationUser>> FindAsync(Expression<Func<ApplicationUser, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _userManager.Users.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Sys_User records.", ex);
            }
        }

        public async Task<List<ApplicationUser>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _userManager.Users.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Sys_User records.", ex);
            }
        }

        public async Task<ApplicationUser?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _userManager.FindByIdAsync(id.ToString()!);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Sys_User with id {id}.", ex);
            }
        }

        public async Task<PagedResult<ApplicationUser>> GetPagedAsync(PagedRequest request, Expression<Func<ApplicationUser, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            throw new NotImplementedException();
        }

        public IQueryable<ApplicationUser> Query()
        {
            try
            {
                return _userManager.Users.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to excute query for Sys_User.", ex);
            }
        }

        public async Task RemoveAsync(ApplicationUser entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _userManager.FindByIdAsync(entity.Id);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Sys_User with id {entity.Id} was not found.");
                }
                var result = await _userManager.DeleteAsync(tracked);
                if (!result.Succeeded)
                {
                    var errorDescriptions = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to remove Sys_User: {errorDescriptions}");
                }
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_User due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Sys_User.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<ApplicationUser> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.Id).ToList();
                var existing = await _userManager.Users.Where(x => ids.Contains(x.Id)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.Id)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_Level id(s) not found: {string.Join(", ", missingIds)}");
                }
                foreach (var user in existing)
                {
                    var result = await _userManager.DeleteAsync(user);
                    if (!result.Succeeded)
                    {
                        var errorDescriptions = string.Join(", ", result.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Failed to remove Sys_User '{user.Id}': {errorDescriptions}");
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Level range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_Level range.", ex);
            }
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                // Not required when using UserManager operations which save immediately
                return Task.FromResult(0);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to save changes for Sys_User due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Sys_User.", ex);
            }
        }

        public async Task<ApplicationUser> UpdateAsync(ApplicationUser entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _userManager.FindByIdAsync(entity.Id);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Sys_User with id {entity.Id} was not found.");
                }

                // Prevent duplicate name on other records
                var nameTaken = await _userManager.Users.AnyAsync(x => x.Email == entity.Email && x.Id != entity.Id, cancellationToken);
                if (nameTaken)
                {
                    throw new InvalidOperationException($"User '{entity.Id}' already exists.");
                }

                var result = await _userManager.UpdateAsync(entity);
                if (!result.Succeeded)
                {
                    var errorDescriptions = string.Join(", ", result.Errors.Select(e => e.Description));
                    throw new InvalidOperationException($"Failed to update Sys_User: {errorDescriptions}");
                }
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Sys_User due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Sys_User.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<ApplicationUser> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.Id).ToList();
                var emails = entities.Select(e => e.Email).ToList();

                var duplicateInputName = emails
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInputName != null)
                {
                    throw new InvalidOperationException($"Duplicate Email '{duplicateInputName}' found in input.");
                }

                // Check existence for all ids
                var existingIds = await _userManager.Users.Where(x => ids.Contains(x.Id)).Select(x => x.Id).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Sys_User id(s) not found: {string.Join(", ", missingIds)}");
                }

                // Check duplicate names with others
                var takenNames = await _userManager.Users
                    .Where(x => emails.Contains(x.Email) && !ids.Contains(x.Id))
                    .Select(x => x.Email)
                    .ToListAsync(cancellationToken);
                if (takenNames.Any())
                {
                    throw new InvalidOperationException($"Email(s) already exist: {string.Join(", ", takenNames)}");
                }

                foreach (var entity in entities)
                {
                    var result = await _userManager.UpdateAsync(entity);
                    if (!result.Succeeded)
                    {
                        var errorDescriptions = string.Join(", ", result.Errors.Select(e => e.Description));
                        throw new InvalidOperationException($"Failed to update Sys_User '{entity.Id}': {errorDescriptions}");
                    }
                }
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Sys_User range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Sys_User range.", ex);
            }
        }
        public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.BeginTransactionAsync(cancellationToken);
        }
        public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.CommitTransactionAsync(cancellationToken);
        }
        public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
        {
            await _dbContext.Database.RollbackTransactionAsync(cancellationToken);
        }
    }
}

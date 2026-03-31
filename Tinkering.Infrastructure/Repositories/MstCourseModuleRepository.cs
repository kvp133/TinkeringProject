using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Infrastructure.Repositories
{
    public class MstCourseModuleRepository : IBaseRepository<Mst_CourseModule>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Mst_CourseModule> _courseModule;

        public MstCourseModuleRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _courseModule = _dbContext.Set<Mst_CourseModule>();
        }

        public IQueryable<Mst_CourseModule> Query()
        {
            try
            {
                return _courseModule.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Mst_CourseModule.", ex);
            }
        }

        public async Task<List<Mst_CourseModule>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _courseModule.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Mst_CourseModule records.", ex);
            }
        }

        public async Task<List<Mst_CourseModule>> FindAsync(Expression<Func<Mst_CourseModule, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _courseModule.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Mst_CourseModule records.", ex);
            }
        }

        public async Task<Mst_CourseModule?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _courseModule.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Mst_CourseModule with id {id}.", ex);
            }
        }

        public async Task<Mst_CourseModule> AddAsync(Mst_CourseModule entity, CancellationToken cancellationToken = default)
        {
            try
            {
            //    // Check duplicate by LevelName before creating
            //    var exists = await _courseModule.AnyAsync(x => x.CourseModuleTitle == entity.CourseModuleTitle, cancellationToken);
            //    if (exists)
            //    {
            //        throw new InvalidOperationException($"Course Module with name '{entity.CourseModuleTitle}' already exists.");
            //    }

                await _courseModule.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_CourseModule due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_CourseModule.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Mst_CourseModule> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var names = entities.Select(e => e.CourseModuleTitle).ToList();
                var duplicateInput = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != null)
                {
                    throw new InvalidOperationException($"Duplicate Course Module Title '{duplicateInput}' found in input.");
                }

                var existingNames = await _courseModule.Where(x => names.Contains(x.CourseModuleTitle))
                    .Select(x => x.CourseModuleTitle)
                    .ToListAsync(cancellationToken);
                if (existingNames.Any())
                {
                    throw new InvalidOperationException($"Course Module Title(s) already exist: {string.Join(", ", existingNames)}");
                }

                await _courseModule.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Mst_CourseModule range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Mst_CourseModule range.", ex);
            }
        }

        public async Task<Mst_CourseModule> UpdateAsync(Mst_CourseModule entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _courseModule.AsNoTracking().FirstOrDefaultAsync(x => x.CourseModuleID == entity.CourseModuleID, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Mst_CourseModule with id {entity.CourseModuleID} was not found.");
                }

                // Prevent duplicate name on other records
                //var nameTaken = await _courseModule.AnyAsync(x => x.CourseModuleTitle == entity.CourseModuleTitle && x.CourseModuleID != entity.CourseModuleID, cancellationToken);
                //if (nameTaken)
                //{
                //    throw new InvalidOperationException($"Course Module with title '{entity.CourseModuleTitle}' already exists.");
                //}

                _courseModule.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_CourseModule due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_CourseModule.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Mst_CourseModule> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.CourseModuleID).ToList();
                var names = entities.Select(e => e.CourseModuleTitle).ToList();

                var duplicateInputName = names
                    .GroupBy(n => n)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInputName != null)
                {
                    throw new InvalidOperationException($"Duplicate Course Module Title '{duplicateInputName}' found in input.");
                }

                // Check existence for all ids
                var existingIds = await _courseModule.Where(x => ids.Contains(x.CourseModuleID)).Select(x => x.CourseModuleID).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_CourseModule id(s) not found: {string.Join(", ", missingIds)}");
                }

                // Check duplicate names with others
                var takenNames = await _courseModule
                    .Where(x => names.Contains(x.CourseModuleTitle) && !ids.Contains(x.CourseModuleID))
                    .Select(x => x.CourseModuleTitle)
                    .ToListAsync(cancellationToken);
                if (takenNames.Any())
                {
                    throw new InvalidOperationException($"Course Module Title(s) already exist: {string.Join(", ", takenNames)}");
                }

                _courseModule.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Mst_CourseModule range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Mst_CourseModule range.", ex);
            }
        }

        public async Task RemoveAsync(Mst_CourseModule entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _courseModule.FirstOrDefaultAsync(x => x.CourseModuleID == entity.CourseModuleID, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Mst_CourseModule with id {entity.CourseModuleID} was not found.");
                }
                _courseModule.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_CourseModule due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_CourseModule.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Mst_CourseModule> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.CourseModuleID).ToList();
                var existing = await _courseModule.Where(x => ids.Contains(x.CourseModuleID)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.CourseModuleID)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Mst_CourseModule id(s) not found: {string.Join(", ", missingIds)}");
                }
                _courseModule.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_CourseModule range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Mst_CourseModule range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Mst_CourseModule, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _courseModule.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Mst_CourseModule.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Mst_CourseModule, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _courseModule.CountAsync(cancellationToken)
                    : await _courseModule.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Mst_CourseModule records.", ex);
            }
        }

        public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to save changes for Mst_CourseModule due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Mst_CourseModule.", ex);
            }
        }

        public async Task<PagedResult<Mst_CourseModule>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Mst_CourseModule, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _courseModule.AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.CourseModuleTitle.Contains(request.SearchTerm));
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "levelname":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.CourseModuleTitle)
                                : query.OrderBy(x => x.CourseModuleTitle);
                            break;
                        case "orderidx":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.OrderIdx)
                                : query.OrderBy(x => x.OrderIdx);
                            break;
                        case "createdtime":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.CreateDTime)
                                : query.OrderBy(x => x.CreateDTime);
                            break;
                        case "flagactive":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.FlagActive)
                                : query.OrderBy(x => x.FlagActive);
                            break;
                        default:
                            query = query.OrderBy(x => x.CourseModuleID);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.CourseModuleID);
                }

                // Apply pagination
                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Mst_CourseModule>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Mst_CourseModule records.", ex);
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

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
    public class CorLessonPartCodeTestCaseRepository : IBaseRepository<Cor_LessonPartCodeTestCase>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Cor_LessonPartCodeTestCase> _lessonPartCodeTestCases;

        public CorLessonPartCodeTestCaseRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _lessonPartCodeTestCases = _dbContext.Set<Cor_LessonPartCodeTestCase>();
        }

        public IQueryable<Cor_LessonPartCodeTestCase> Query()
        {
            try
            {
                return _lessonPartCodeTestCases.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Cor_LessonPartCodeTestCase.", ex);
            }
        }

        public async Task<List<Cor_LessonPartCodeTestCase>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartCodeTestCases.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Cor_LessonPartCodeTestCase records.", ex);
            }
        }

        public async Task<List<Cor_LessonPartCodeTestCase>> FindAsync(Expression<Func<Cor_LessonPartCodeTestCase, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartCodeTestCases.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Cor_LessonPartCodeTestCase records.", ex);
            }
        }

        public async Task<Cor_LessonPartCodeTestCase?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartCodeTestCases.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Cor_LessonPartCodeTestCase with id {id}.", ex);
            }
        }

        public async Task<Cor_LessonPartCodeTestCase> AddAsync(Cor_LessonPartCodeTestCase entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Chỉ kiểm tra duplicate nếu entity đã có ID (không phải entity mới tạo)
                if (entity.TestCaseId > 0)
                {
                    var exists = await _lessonPartCodeTestCases.AnyAsync(x => x.TestCaseId == entity.TestCaseId, cancellationToken);
                    if (exists)
                    {
                        throw new InvalidOperationException($"Cor_LessonPartCodeTestCase with id '{entity.TestCaseId}' already exists.");
                    }
                }

                await _lessonPartCodeTestCases.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartCodeTestCase due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartCodeTestCase.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Cor_LessonPartCodeTestCase> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                // Chỉ kiểm tra duplicate cho các entity đã có ID (không phải entity mới tạo)
                var entitiesWithId = entities.Where(e => e.TestCaseId > 0).ToList();
                if (entitiesWithId.Any())
                {
                    var testCaseIds = entitiesWithId.Select(e => e.TestCaseId).ToList();
                    var duplicateGroups = testCaseIds
                        .GroupBy(t => t)
                        .Where(g => g.Count() > 1)
                        .ToList();
                    if (duplicateGroups.Any())
                    {
                        var duplicateId = duplicateGroups.First().Key;
                        throw new InvalidOperationException($"Duplicate Cor_LessonPartCodeTestCase Id '{duplicateId}' found in input.");
                    }

                    // Kiểm tra xem các ID này đã tồn tại trong database chưa
                    var existingIds = await _lessonPartCodeTestCases
                        .Where(x => testCaseIds.Contains(x.TestCaseId))
                        .Select(x => x.TestCaseId)
                        .ToListAsync(cancellationToken);
                    if (existingIds.Any())
                    {
                        var list = string.Join(", ", existingIds);
                        throw new InvalidOperationException($"Cor_LessonPartCodeTestCase with id(s) already exist: {list}");
                    }
                }

                await _lessonPartCodeTestCases.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }   
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartCodeTestCase range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartCodeTestCase range.", ex);
            }
        }

        public async Task<Cor_LessonPartCodeTestCase> UpdateAsync(Cor_LessonPartCodeTestCase entity, CancellationToken cancellationToken = default)
        {
            try
            {
                // Ensure target exists
                var existing = await _lessonPartCodeTestCases.AsNoTracking().FirstOrDefaultAsync(x => x.TestCaseId == entity.TestCaseId, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPartCodeTestCase with id {entity.TestCaseId} was not found.");
                }

                _lessonPartCodeTestCases.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartCodeTestCase due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartCodeTestCase.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Cor_LessonPartCodeTestCase> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.TestCaseId).ToList();
                var existingIds = await _lessonPartCodeTestCases.Where(x => ids.Contains(x.TestCaseId)).Select(x => x.TestCaseId).ToListAsync(cancellationToken);
                var missing = ids.Except(existingIds).ToList();
                if (missing.Any())
                {
                    var list = string.Join(", ", missing);
                    throw new KeyNotFoundException($"Cor_LessonPartCodeTestCase id(s) not found: {list}");
                }

                _lessonPartCodeTestCases.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartCodeTestCase range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartCodeTestCase range.", ex);
            }
        }

        public async Task RemoveAsync(Cor_LessonPartCodeTestCase entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _lessonPartCodeTestCases.FirstOrDefaultAsync(x => x.TestCaseId == entity.TestCaseId, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPartCodeTestCase with id {entity.TestCaseId} was not found.");
                }
                _lessonPartCodeTestCases.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartCodeTestCase due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartCodeTestCase.", ex);
            }   
        }

        public async Task RemoveRangeAsync(IEnumerable<Cor_LessonPartCodeTestCase> entities, CancellationToken cancellationToken = default)
        {   
            try
            {
                var ids = entities.Select(e => e.TestCaseId).ToList();
                var existing = await _lessonPartCodeTestCases.Where(x => ids.Contains(x.TestCaseId)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.TestCaseId)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Cor_LessonPartCodeTestCase id(s) not found: {string.Join(", ", missingIds)}");
                }
                _lessonPartCodeTestCases.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartCodeTestCase range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartCodeTestCase range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Cor_LessonPartCodeTestCase, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _lessonPartCodeTestCases.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Cor_LessonPartCodeTestCase.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Cor_LessonPartCodeTestCase, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _lessonPartCodeTestCases.CountAsync(cancellationToken)
                    : await _lessonPartCodeTestCases.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Cor_LessonPartCodeTestCase records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartCodeTestCase due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartCodeTestCase.", ex);
            }
        }

        public async Task<PagedResult<Cor_LessonPartCodeTestCase>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Cor_LessonPartCodeTestCase, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _lessonPartCodeTestCases.AsQueryable();

                // Apply predicate filter if provided
                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                // Apply search term if provided
                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => 
                        x.TestCaseId.ToString().Contains(request.SearchTerm) ||
                        x.LessonPartId.ToString().Contains(request.SearchTerm) ||
                        x.Input.Contains(request.SearchTerm) ||
                        x.ExpectedOutput.Contains(request.SearchTerm));
                }

                // Get total count before pagination
                var totalCount = await query.CountAsync(cancellationToken);

                // Apply sorting
                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "testcaseid":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.TestCaseId)
                                : query.OrderBy(x => x.TestCaseId);
                            break;
                        case "lessonpartid":
                            query = request.SortDescending 
                                ? query.OrderByDescending(x => x.LessonPartId)
                                : query.OrderBy(x => x.LessonPartId);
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
                            query = query.OrderBy(x => x.OrderIdx);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.OrderIdx);
                }

                // Apply pagination
                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query
                    .Skip(skip)
                    .Take(request.PageSize)
                    .ToListAsync(cancellationToken);

                return new PagedResult<Cor_LessonPartCodeTestCase>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Cor_LessonPartCodeTestCase records.", ex);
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

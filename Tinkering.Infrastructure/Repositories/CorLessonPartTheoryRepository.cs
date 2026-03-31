using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Infrastructure.Repositories
{
    public class CorLessonPartTheoryRepository : IBaseRepository<Cor_LessonPartTheory>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Cor_LessonPartTheory> _theories;

        public CorLessonPartTheoryRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _theories = _dbContext.Set<Cor_LessonPartTheory>();
        }

        public IQueryable<Cor_LessonPartTheory> Query()
        {
            try
            {
                return _theories.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Cor_LessonPartTheory.", ex);
            }
        }

        public async Task<List<Cor_LessonPartTheory>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _theories.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Cor_LessonPartTheory records.", ex);
            }
        }

        public async Task<List<Cor_LessonPartTheory>> FindAsync(Expression<Func<Cor_LessonPartTheory, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _theories.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Cor_LessonPartTheory records.", ex);
            }
        }

        public async Task<Cor_LessonPartTheory?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _theories.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Cor_LessonPartTheory with id {id}.", ex);
            }
        }

        public async Task<Cor_LessonPartTheory> AddAsync(Cor_LessonPartTheory entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var existsForLesson = await _theories.AnyAsync(x => x.LessonPartId == entity.LessonPartId, cancellationToken);
                if (existsForLesson)
                {
                    throw new InvalidOperationException("Lesson already has a Theory part.");
                }

                await _theories.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartTheory due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartTheory.", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Cor_LessonPartTheory> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var lessonIds = entities.Select(e => e.LessonPartId).ToList();
                var duplicateInput = lessonIds
                    .GroupBy(id => id)
                    .Where(g => g.Count() > 1)
                    .Select(g => g.Key)
                    .FirstOrDefault();
                if (duplicateInput != 0)
                {
                    throw new InvalidOperationException($"Duplicate Theory entries for LessonPartId={duplicateInput} in input.");
                }

                var existingLessonIds = await _theories.Where(x => lessonIds.Contains(x.LessonPartId))
                    .Select(x => x.LessonPartId)
                    .ToListAsync(cancellationToken);
                if (existingLessonIds.Any())
                {
                    throw new InvalidOperationException($"Theory already exists for LessonPartId(s): {string.Join(", ", existingLessonIds)}");
                }

                await _theories.AddRangeAsync(entities, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartTheory range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartTheory range.", ex);
            }
        }

        public async Task<Cor_LessonPartTheory> UpdateAsync(Cor_LessonPartTheory entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _theories.AsNoTracking().FirstOrDefaultAsync(x => x.LessonPartTheoryId == entity.LessonPartTheoryId, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPartTheory with id {entity.LessonPartTheoryId} was not found.");
                }

                var conflict = await _theories.AnyAsync(x => x.LessonPartId == entity.LessonPartId && x.LessonPartTheoryId != entity.LessonPartTheoryId, cancellationToken);
                if (conflict)
                {
                    throw new InvalidOperationException("Another Theory entry already exists for this LessonPart.");
                }

                _theories.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartTheory due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartTheory.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Cor_LessonPartTheory> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LessonPartTheoryId).ToList();
                var lessonIds = entities.Select(e => e.LessonPartId).ToList();

                var existingIds = await _theories.Where(x => ids.Contains(x.LessonPartTheoryId)).Select(x => x.LessonPartTheoryId).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Cor_LessonPartTheory id(s) not found: {string.Join(", ", missingIds)}");
                }

                var conflicts = await _theories
                    .Where(x => lessonIds.Contains(x.LessonPartId) && !ids.Contains(x.LessonPartTheoryId))
                    .Select(x => x.LessonPartId)
                    .ToListAsync(cancellationToken);
                if (conflicts.Any())
                {
                    throw new InvalidOperationException($"Theory already exists for LessonPartId(s): {string.Join(", ", conflicts)}");
                }

                _theories.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartTheory range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartTheory range.", ex);
            }
        }

        public async Task RemoveAsync(Cor_LessonPartTheory entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _theories.FirstOrDefaultAsync(x => x.LessonPartTheoryId == entity.LessonPartTheoryId, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPartTheory with id {entity.LessonPartTheoryId} was not found.");
                }
                _theories.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartTheory due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartTheory.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Cor_LessonPartTheory> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LessonPartTheoryId).ToList();
                var existing = await _theories.Where(x => ids.Contains(x.LessonPartTheoryId)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.LessonPartTheoryId)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Cor_LessonPartTheory id(s) not found: {string.Join(", ", missingIds)}");
                }
                _theories.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartTheory range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartTheory range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Cor_LessonPartTheory, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _theories.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Cor_LessonPartTheory.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Cor_LessonPartTheory, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _theories.CountAsync(cancellationToken)
                    : await _theories.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Cor_LessonPartTheory records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartTheory due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartTheory.", ex);
            }
        }

        public async Task<PagedResult<Cor_LessonPartTheory>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Cor_LessonPartTheory, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _theories.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.Title.Contains(request.SearchTerm));
                }

                var totalCount = await query.CountAsync(cancellationToken);

                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "title":
                            query = request.SortDescending ? query.OrderByDescending(x => x.Title) : query.OrderBy(x => x.Title);
                            break;
                        case "createdtime":
                            query = request.SortDescending ? query.OrderByDescending(x => x.CreateDTime) : query.OrderBy(x => x.CreateDTime);
                            break;
                        default:
                            query = query.OrderBy(x => x.LessonPartTheoryId);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.LessonPartTheoryId);
                }

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query.Skip(skip).Take(request.PageSize).ToListAsync(cancellationToken);

                return new PagedResult<Cor_LessonPartTheory>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Cor_LessonPartTheory records.", ex);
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



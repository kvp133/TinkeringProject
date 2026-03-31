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
    public class CorLessonPartQuizRepository : IBaseRepository<Cor_LessonPartQuiz>
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly DbSet<Cor_LessonPartQuiz> _quizzes;

        public CorLessonPartQuizRepository(ApplicationContextDB dbContext)
        {
            _dbContext = dbContext;
            _quizzes = _dbContext.Set<Cor_LessonPartQuiz>();
        }

        public IQueryable<Cor_LessonPartQuiz> Query()
        {
            try
            {
                return _quizzes.AsQueryable();
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to create query for Cor_LessonPartQuiz.", ex);
            }
        }

        public async Task<List<Cor_LessonPartQuiz>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizzes.ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve all Cor_LessonPartQuiz records.", ex);
            }
        }

        public async Task<List<Cor_LessonPartQuiz>> FindAsync(Expression<Func<Cor_LessonPartQuiz, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizzes.Where(predicate).ToListAsync(cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to find Cor_LessonPartQuiz records.", ex);
            }
        }

        public async Task<Cor_LessonPartQuiz?> GetByIdAsync(object id, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizzes.FindAsync(new object[] { id }, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to retrieve Cor_LessonPartQuiz with id {id}.", ex);
            }
        }

        public async Task<Cor_LessonPartQuiz> AddAsync(Cor_LessonPartQuiz entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _quizzes.AddAsync(entity, cancellationToken);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuiz due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuiz.", ex);
            }
        }

        /// <summary>
        /// Add a single quiz and ensure ID is populated after save
        /// This method ensures the entity's ID is populated even in transaction scenarios
        /// </summary>
        public async Task<Cor_LessonPartQuiz> AddAndEnsureIdAsync(Cor_LessonPartQuiz entity, CancellationToken cancellationToken = default)
        {
            try
            {
                await _quizzes.AddAsync(entity, cancellationToken);
                
                // Save changes - Entity Framework should populate ID after this
                await _dbContext.SaveChangesAsync(cancellationToken);
                
                // Immediately check and populate ID from entry property
                // This is critical for PostgreSQL with identity columns in transactions
                var entry = _dbContext.Entry(entity);
                var property = entry.Property(nameof(Cor_LessonPartQuiz.LessonPartQuizId));
                if (property?.CurrentValue != null)
                {
                    var idValue = Convert.ToInt64(property.CurrentValue);
                    if (idValue > 0)
                    {
                        // Force populate ID into entity object
                        entity.LessonPartQuizId = idValue;
                    }
                }
                
                // Entity Framework should populate ID after SaveChangesAsync
                // But we need to verify it's populated
                if (entity.LessonPartQuizId <= 0)
                {
                    // Try to get ID from the entry's property again (Entity Framework stores it here)
                    if (property?.CurrentValue != null)
                    {
                        var idValue = Convert.ToInt64(property.CurrentValue);
                        if (idValue > 0)
                        {
                            entity.LessonPartQuizId = idValue;
                        }
                    }
                }
                
                // If still not populated, try to reload entry (this works in same transaction)
                if (entity.LessonPartQuizId <= 0)
                {
                    try
                    {
                        // Reload from database - this should work in same transaction
                        await entry.ReloadAsync(cancellationToken);
                    }
                    catch
                    {
                        // Reload might fail in transaction, try query instead
                    }
                }
                
                // Last resort: Query from database if ID is still not populated
                if (entity.LessonPartQuizId <= 0)
                {
                    // Query using unique combination to find the just-inserted record
                    // In PostgreSQL transaction, we can query the same transaction's data
                    var savedQuiz = await _quizzes
                        .Where(q => q.LessonPartId == entity.LessonPartId 
                            && q.QuestionText == entity.QuestionText 
                            && q.CreateBy == entity.CreateBy
                            && q.CreateDTime == entity.CreateDTime) // Exact match on CreateDTime
                        .OrderByDescending(q => q.LessonPartQuizId)
                        .FirstOrDefaultAsync(cancellationToken);
                    
                    if (savedQuiz != null)
                    {
                        entity.LessonPartQuizId = savedQuiz.LessonPartQuizId;
                    }
                    else
                    {
                        // Try with time window if exact match fails
                        savedQuiz = await _quizzes
                            .Where(q => q.LessonPartId == entity.LessonPartId 
                                && q.QuestionText == entity.QuestionText 
                                && q.CreateBy == entity.CreateBy
                                && Math.Abs((q.CreateDTime - entity.CreateDTime).TotalSeconds) < 5)
                            .OrderByDescending(q => q.LessonPartQuizId)
                            .FirstOrDefaultAsync(cancellationToken);
                        
                        if (savedQuiz != null)
                        {
                            entity.LessonPartQuizId = savedQuiz.LessonPartQuizId;
                        }
                        else
                        {
                            throw new InvalidOperationException(
                                $"Failed to retrieve generated ID for quiz after save. " +
                                $"LessonPartId={entity.LessonPartId}, QuestionText='{entity.QuestionText}', " +
                                $"CreateDTime={entity.CreateDTime}, EntryState={entry.State}");
                        }
                    }
                }
                
                return entity;
            }
            catch (DbUpdateException ex)
            {
                var innerEx = ex.InnerException?.Message ?? "";
                throw new InvalidOperationException(
                    $"Failed to add Cor_LessonPartQuiz due to a database update error. " +
                    $"Inner: {innerEx}", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException($"Failed to add Cor_LessonPartQuiz: {ex.Message}", ex);
            }
        }

        public async Task AddRangeAsync(IEnumerable<Cor_LessonPartQuiz> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                await _quizzes.AddRangeAsync(entities, cancellationToken);
                // Don't call SaveChangesAsync here - let caller manage transaction
                // SaveChangesAsync will be called by the service layer after all entities are added
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuiz range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuiz range.", ex);
            }
        }

        /// <summary>
        /// Add range and return the entities list for mapping IDs after SaveChangesAsync
        /// </summary>
        public async Task<List<Cor_LessonPartQuiz>> AddRangeWithResultAsync(IEnumerable<Cor_LessonPartQuiz> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var entityList = entities.ToList();
                await _quizzes.AddRangeAsync(entityList, cancellationToken);
                // Don't call SaveChangesAsync here - let caller manage transaction
                // SaveChangesAsync will be called by the service layer after all entities are added
                // Return the entity list so caller can use it after SaveChangesAsync populates IDs
                return entityList;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuiz range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to add Cor_LessonPartQuiz range.", ex);
            }
        }

        public async Task<Cor_LessonPartQuiz> UpdateAsync(Cor_LessonPartQuiz entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _quizzes.AsNoTracking().FirstOrDefaultAsync(x => x.LessonPartQuizId == entity.LessonPartQuizId, cancellationToken);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPartQuiz with id {entity.LessonPartQuizId} was not found.");
                }

                _quizzes.Update(entity);
                await _dbContext.SaveChangesAsync(cancellationToken);
                return entity;
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartQuiz due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartQuiz.", ex);
            }
        }

        public async Task UpdateRangeAsync(IEnumerable<Cor_LessonPartQuiz> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LessonPartQuizId).ToList();

                var existingIds = await _quizzes.Where(x => ids.Contains(x.LessonPartQuizId)).Select(x => x.LessonPartQuizId).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existingIds).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Cor_LessonPartQuiz id(s) not found: {string.Join(", ", missingIds)}");
                }

                _quizzes.UpdateRange(entities);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartQuiz range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to update Cor_LessonPartQuiz range.", ex);
            }
        }

        public async Task RemoveAsync(Cor_LessonPartQuiz entity, CancellationToken cancellationToken = default)
        {
            try
            {
                var tracked = await _quizzes.FirstOrDefaultAsync(x => x.LessonPartQuizId == entity.LessonPartQuizId, cancellationToken);
                if (tracked == null)
                {
                    throw new KeyNotFoundException($"Cor_LessonPartQuiz with id {entity.LessonPartQuizId} was not found.");
                }
                _quizzes.Remove(tracked);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartQuiz due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartQuiz.", ex);
            }
        }

        public async Task RemoveRangeAsync(IEnumerable<Cor_LessonPartQuiz> entities, CancellationToken cancellationToken = default)
        {
            try
            {
                var ids = entities.Select(e => e.LessonPartQuizId).ToList();
                var existing = await _quizzes.Where(x => ids.Contains(x.LessonPartQuizId)).ToListAsync(cancellationToken);
                var missingIds = ids.Except(existing.Select(x => x.LessonPartQuizId)).ToList();
                if (missingIds.Any())
                {
                    throw new KeyNotFoundException($"Cor_LessonPartQuiz id(s) not found: {string.Join(", ", missingIds)}");
                }
                _quizzes.RemoveRange(existing);
                await _dbContext.SaveChangesAsync(cancellationToken);
            }
            catch (DbUpdateException ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartQuiz range due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to remove Cor_LessonPartQuiz range.", ex);
            }
        }

        public async Task<bool> AnyAsync(Expression<Func<Cor_LessonPartQuiz, bool>> predicate, CancellationToken cancellationToken = default)
        {
            try
            {
                return await _quizzes.AnyAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to evaluate AnyAsync for Cor_LessonPartQuiz.", ex);
            }
        }

        public async Task<int> CountAsync(Expression<Func<Cor_LessonPartQuiz, bool>>? predicate = null, CancellationToken cancellationToken = default)
        {
            try
            {
                return predicate == null
                    ? await _quizzes.CountAsync(cancellationToken)
                    : await _quizzes.CountAsync(predicate, cancellationToken);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to count Cor_LessonPartQuiz records.", ex);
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
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartQuiz due to a database update error.", ex);
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save changes for Cor_LessonPartQuiz.", ex);
            }
        }

        public async Task<PagedResult<Cor_LessonPartQuiz>> GetPagedAsync(
            PagedRequest request,
            Expression<Func<Cor_LessonPartQuiz, bool>>? predicate = null,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var query = _quizzes.AsQueryable();

                if (predicate != null)
                {
                    query = query.Where(predicate);
                }

                if (!string.IsNullOrEmpty(request.SearchTerm))
                {
                    query = query.Where(x => x.QuestionText.Contains(request.SearchTerm));
                }

                var totalCount = await query.CountAsync(cancellationToken);

                if (!string.IsNullOrEmpty(request.SortBy))
                {
                    switch (request.SortBy.ToLower())
                    {
                        case "questiontext":
                            query = request.SortDescending ? query.OrderByDescending(x => x.QuestionText) : query.OrderBy(x => x.QuestionText);
                            break;
                        case "createdtime":
                            query = request.SortDescending ? query.OrderByDescending(x => x.CreateDTime) : query.OrderBy(x => x.CreateDTime);
                            break;
                        default:
                            query = query.OrderBy(x => x.LessonPartQuizId);
                            break;
                    }
                }
                else
                {
                    query = query.OrderBy(x => x.LessonPartQuizId);
                }

                var skip = (request.PageNumber - 1) * request.PageSize;
                var data = await query.Skip(skip).Take(request.PageSize).ToListAsync(cancellationToken);

                return new PagedResult<Cor_LessonPartQuiz>
                {
                    Data = data,
                    TotalCount = totalCount,
                    PageNumber = request.PageNumber,
                    PageSize = request.PageSize
                };
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to retrieve paged Cor_LessonPartQuiz records.", ex);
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



using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Models.Elastic;
using Tinkering.Domain.Models;
using Tinkering.Domain.Models.Common;
using Tinkering.Infrastructure.Repositories;
using Nest;
using Microsoft.AspNetCore.Identity;
using Tinkering.Infrastructure.Models;

namespace Tinkering.Application.Services
{
    public class ElasticService : IElasticService
    {
        private readonly IElasticClient _elasticClient;
        private readonly ILogger<ElasticService> _logger;
        private readonly string _indexName;
        private readonly string _behaviorIndexName;
        private readonly IElasticQueueService? _queueService;
        private readonly IMstCourseRepository _courseRepository;
        private readonly IBaseRepository<Stu_CourseEnrollment> _courseEnrollmentRepository;
        private readonly UserManager<ApplicationUser>? _userManager;

        public ElasticService(
            IConfiguration configuration, 
            ILogger<ElasticService> logger,
            IMstCourseRepository courseRepository,
            IBaseRepository<Stu_CourseEnrollment> courseEnrollmentRepository,
            IElasticQueueService? queueService = null,
            UserManager<ApplicationUser>? userManager = null)
        {
            _logger = logger;
            _courseRepository = courseRepository;
            _courseEnrollmentRepository = courseEnrollmentRepository;
            _queueService = queueService;
            _userManager = userManager;
            _indexName = configuration["Elasticsearch:IndexName"] ?? "courses";
            _behaviorIndexName = configuration["Elasticsearch:UserBehaviorIndexName"] ?? "user_behavior";

            var node = new Uri(configuration["Elasticsearch:Url"] ?? "http://localhost:9200");
            var settings = new ConnectionSettings(node)
                .DefaultIndex(_indexName)
                .EnableApiVersioningHeader()
                .DisableDirectStreaming();

            // Thêm authentication nếu có
            var username = configuration["Elasticsearch:Username"];
            var password = configuration["Elasticsearch:Password"];
            if (!string.IsNullOrEmpty(username) && !string.IsNullOrEmpty(password))
            {
                settings.BasicAuthentication(username, password);
            }

            _elasticClient = new ElasticClient(settings);
        }

        public async Task<bool> RecordUserBehaviorAsync(UserBehaviorEventDto behaviorEvent, CancellationToken cancellationToken = default)
        {
            if (behaviorEvent == null)
            {
                _logger.LogWarning("behaviorEvent null, bỏ qua ghi nhận hành vi");
                return false;
            }

            if (string.IsNullOrWhiteSpace(behaviorEvent.UserId))
            {
                _logger.LogWarning("UserId rỗng khi ghi nhận hành vi");
                return false;
            }

            await EnsureBehaviorIndexAsync(cancellationToken);

            var document = new UserBehaviorDocument
            {
                UserId = behaviorEvent.UserId,
                Action = behaviorEvent.Action.ToString(),
                Keyword = behaviorEvent.Keyword,
                CourseId = behaviorEvent.CourseId,
                CategoryId = behaviorEvent.CategoryId,
                LevelId = behaviorEvent.LevelId,
                Timestamp = behaviorEvent.Timestamp == default ? DateTime.UtcNow : behaviorEvent.Timestamp.ToUniversalTime()
            };

            var response = await _elasticClient.IndexAsync(
                document,
                idx => idx.Index(_behaviorIndexName)
                          .Id($"{document.UserId}-{document.Action}-{document.Timestamp.Ticks}"),
                cancellationToken);

            if (!response.IsValid)
            {
                _logger.LogError("Không thể ghi nhận hành vi user {UserId}: {Error}", behaviorEvent.UserId, response.DebugInformation);
                return false;
            }

            return true;
        }

        public async Task<List<long>> RecommendCoursesForUserAsync(string userId, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogWarning("UserId rỗng khi lấy recommendation");
                return new List<long>();
            }

            pageSize = Math.Max(1, Math.Min(pageSize, 20));

            var preference = await BuildUserBehaviorPreferenceAsync(userId, cancellationToken);
            if (preference == null)
            {
                _logger.LogInformation("User {UserId} chưa có đủ dữ liệu hành vi để gợi ý", userId);
                return new List<long>();
            }

            var shouldQueries = BuildBehaviorShouldQueries(preference);
            if (!shouldQueries.Any())
            {
                return new List<long>();
            }

            var mustNotQueries = new List<Func<QueryContainerDescriptor<object>, QueryContainer>>();
            if (preference.RegisteredCourseIds.Any())
            {
                var registeredTerms = preference.RegisteredCourseIds.Select(x => (object)x).ToList();
                mustNotQueries.Add(q => q.Terms(t => t.Field("courseId").Terms(registeredTerms)));
            }

            var recommendationResponse = await _elasticClient.SearchAsync<object>(s => s
                .Index(_indexName)
                .Size(pageSize)
                .Source(src => src.Includes(i => i.Field("courseId")))
                .Query(q => q
                    .Bool(b =>
                    {
                        b = b.Should(shouldQueries.ToArray()).MinimumShouldMatch(1);

                        if (mustNotQueries.Any())
                        {
                            b = b.MustNot(mustNotQueries.ToArray());
                        }

                        b = b.Filter(f => f.Term(t => t.Field("flagActive").Value(true)));

                        return b;
                    })
                )
                .Sort(sort => sort.Field(f => f.Field("_score").Order(SortOrder.Descending))),
                cancellationToken);

            if (!recommendationResponse.IsValid)
            {
                _logger.LogError("Không thể search recommendation cho user {UserId}: {Error}", userId, recommendationResponse.DebugInformation);
                return new List<long>();
            }

            var recommendedCourseIds = new List<long>();
            foreach (var hit in recommendationResponse.Hits)
            {
                if (long.TryParse(hit.Id, out var courseId))
                {
                    recommendedCourseIds.Add(courseId);
                }
                else if (hit.Source is IDictionary<string, object> sourceDict &&
                         sourceDict.TryGetValue("courseId", out var idValue) &&
                         long.TryParse(idValue?.ToString(), out var courseIdFromSource))
                {
                    recommendedCourseIds.Add(courseIdFromSource);
                }
            }

            _logger.LogInformation("Đề xuất {Count} khóa học cho user {UserId}", recommendedCourseIds.Count, userId);
            return recommendedCourseIds;
        }

        public async Task<PagedResult<Mst_Course>> SearchCoursesByBehaviorAsync(string userId, GetCoursesRequest request, CancellationToken cancellationToken = default)
        {
            request ??= new GetCoursesRequest();

            var pageNumber = request.PageNumber <= 0 ? 1 : request.PageNumber;
            var pageSize = request.PageSize <= 0 ? 10 : request.PageSize;
            pageSize = Math.Clamp(pageSize, 1, 50);

            var pagedResult = new PagedResult<Mst_Course>
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Data = new List<Mst_Course>()
            };

            if (string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogWarning("UserId rỗng khi search courses theo hành vi");
                return pagedResult;
            }

            var preference = await BuildUserBehaviorPreferenceAsync(userId, cancellationToken);
            if (preference == null)
            {
                _logger.LogInformation("User {UserId} chưa có đủ dữ liệu hành vi để search recommendation chi tiết", userId);
                return pagedResult;
            }

            var shouldQueries = BuildBehaviorShouldQueries(preference);
            if (!string.IsNullOrWhiteSpace(request.SearchTerm))
            {
                var keyword = request.SearchTerm.Trim();
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    shouldQueries.Add(q => q.MultiMatch(mm => mm
                        .Query(keyword)
                        .Fields(f => f
                            .Field("courseTitle", boost: 4.0)
                            .Field("hook", boost: 3.0)
                            .Field("authorName", boost: 2.5)
                            .Field("summary", boost: 2.0)
                            .Field("description", boost: 1.0)
                            .Field("skillJson", boost: 1.0)
                        )
                        .Type(TextQueryType.BestFields)
                        .Operator(Operator.Or)
                        // .Fuzziness(Fuzziness.Auto)
                    ));
                }
            }

            if (!shouldQueries.Any())
            {
                return pagedResult;
            }

            var filterQueries = BuildFilterQueries(request);

            var mustNotQueries = new List<Func<QueryContainerDescriptor<object>, QueryContainer>>();
            if (preference.RegisteredCourseIds.Any())
            {
                var registeredTerms = preference.RegisteredCourseIds.Select(x => (object)x).ToList();
                mustNotQueries.Add(q => q.Terms(t => t.Field("courseId").Terms(registeredTerms)));
            }

            var from = (pageNumber - 1) * pageSize;

            var searchResponse = await _elasticClient.SearchAsync<object>(s => s
                .Index(_indexName)
                .From(from)
                .Size(pageSize)
                .Source(src => src.Includes(i => i.Field("courseId")))
                .Query(q => q.Bool(b =>
                {
                    b = b.Should(shouldQueries.ToArray()).MinimumShouldMatch(1);
                    if (filterQueries.Any())
                    {
                        b = b.Filter(filterQueries.ToArray());
                    }
                    if (mustNotQueries.Any())
                    {
                        b = b.MustNot(mustNotQueries.ToArray());
                    }
                    return b;
                }))
                .Sort(sort => sort.Field(f => f.Field("_score").Order(SortOrder.Descending))),
                cancellationToken);

            if (!searchResponse.IsValid)
            {
                _logger.LogError("Không thể search courses theo hành vi cho user {UserId}: {Error}", userId, searchResponse.DebugInformation);
                return pagedResult;
            }

            pagedResult.TotalCount = (int)searchResponse.Total;

            var courseScores = new List<(long CourseId, double Score)>();
            foreach (var hit in searchResponse.Hits)
            {
                if (long.TryParse(hit.Id, out var courseId))
                {
                    courseScores.Add((courseId, hit.Score ?? 0));
                }
                else if (hit.Source is IDictionary<string, object> sourceDict &&
                         sourceDict.TryGetValue("courseId", out var idValue) &&
                         long.TryParse(idValue?.ToString(), out var courseIdFromSource))
                {
                    courseScores.Add((courseIdFromSource, hit.Score ?? 0));
                }
            }

            if (!courseScores.Any())
            {
                return pagedResult;
            }

            var courseIds = courseScores.Select(x => x.CourseId).ToList();

            var queryable = await _courseRepository.Query();
            var courses = await queryable
                .Include(c => c.Category)
                .Include(c => c.Level)
                .Where(c => courseIds.Contains(c.CourseID))
                .ToListAsync(cancellationToken);

            var courseDict = courses.ToDictionary(c => c.CourseID);
            var orderedCourses = new List<Mst_Course>();
            foreach (var pair in courseScores)
            {
                if (courseDict.TryGetValue(pair.CourseId, out var course))
                {
                    orderedCourses.Add(course);
                }
            }

            var processedCourses = await PostProcessBehaviorCoursesAsync(
                orderedCourses,
                request,
                userId,
                cancellationToken);

            pagedResult.Data = processedCourses;
            pagedResult.TotalCount = processedCourses.Count;

            return pagedResult;
        }

        public async Task<bool> IndexCourseAsync(Mst_Course course, CancellationToken cancellationToken = default)
        {
            try
            {
                // Kiểm tra index có tồn tại không, nếu không thì tạo
                var indexExists = await _elasticClient.Indices.ExistsAsync(_indexName, ct: cancellationToken);
                if (!indexExists.Exists)
                {
                    await CreateIndexAsync(cancellationToken);
                }

                // Lấy tên tác giả từ CreateBy
                string authorName = string.Empty;
                if (!string.IsNullOrEmpty(course.CreateBy) && _userManager != null)
                {
                    try
                    {
                        var author = await _userManager.FindByIdAsync(course.CreateBy);
                        if (author != null)
                        {
                            var fullName = string.Join(" ", new[] { author.FirstName, author.LastName }.Where(s => !string.IsNullOrWhiteSpace(s)));
                            authorName = !string.IsNullOrWhiteSpace(fullName) ? fullName : author.UserName ?? string.Empty;
                        }
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, $"Không thể lấy tên tác giả cho course {course.CourseID}: {ex.Message}");
                    }
                }

                // Tạo document để index
                var courseDocument = new
                {
                    courseId = course.CourseID,
                    slug = course.Slug,
                    courseTitle = course.CourseTitle,
                    stockPrice = course.StockPrice,
                    salePrice = course.SalePrice,
                    summary = course.Summary,
                    description = course.Description,
                    duration = course.Duration,
                    categoryId = course.CategoryID,
                    levelId = course.LevelID,
                    layoutType = course.LayoutType,
                    rating = course.Rating,
                    totalStudent = course.TotalStudent,
                    imageUrl = course.ImageUrl,
                    skillJson = course.SkillJson,
                    hook = course.Hook,
                    status = course.Status.ToString(),
                    flagActive = course.FlagActive,
                    createDTime = course.CreateDTime,
                    logUpdDTime = course.LogUpdDTime,
                    // Thêm thông tin category và level nếu có
                    categoryName = course.Category?.CategoryName,
                    levelName = course.Level?.LevelName,
                    // Thêm tên tác giả
                    authorName = authorName
                };

                // Index hoặc update document (sử dụng CourseID làm id)
                var response = await _elasticClient.IndexAsync(
                    courseDocument,
                    idx => idx.Index(_indexName).Id(course.CourseID),
                    cancellationToken
                );

                if (response.IsValid)
                {
                    _logger.LogInformation($"Đã index course {course.CourseID} ({course.CourseTitle}) vào Elasticsearch thành công");
                    return true;
                }
                else
                {
                    _logger.LogError($"Lỗi khi index course {course.CourseID} vào Elasticsearch: {response.DebugInformation}");
                    // Thêm vào queue để retry
                    _queueService?.EnqueueCourse(course.CourseID);
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception khi index course {course.CourseID} vào Elasticsearch: {ex.Message}");
                // Thêm vào queue để retry
                _queueService?.EnqueueCourse(course.CourseID);
                return false;
            }
        }

        public async Task<bool> DeleteCourseAsync(long courseId, CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _elasticClient.DeleteAsync<object>(
                    courseId,
                    idx => idx.Index(_indexName),
                    cancellationToken
                );

                if (response.IsValid)
                {
                    _logger.LogInformation($"Đã xóa course {courseId} khỏi Elasticsearch thành công");
                    return true;
                }
                else
                {
                    _logger.LogWarning($"Không tìm thấy course {courseId} trong Elasticsearch để xóa");
                    return false;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception khi xóa course {courseId} khỏi Elasticsearch: {ex.Message}");
                return false;
            }
        }

        public async Task<(List<long> CourseIds, long TotalCount)> SearchCourseIdsAsync(
            string keyword,
            int pageNumber = 1,
            int pageSize = 10,
            CancellationToken cancellationToken = default)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(keyword))
                {
                    _logger.LogWarning("Keyword tìm kiếm rỗng");
                    return (new List<long>(), 0);
                }

                // Tính toán từ và size cho pagination
                var from = (pageNumber - 1) * pageSize;

                // Tạo multi_match query với boost ưu tiên:
                var searchResponse = await _elasticClient.SearchAsync<object>(s => s
                    .Index(_indexName)
                    .Query(q => q
                        .MultiMatch(mm => mm
                            .Query(keyword)
                            .Fields(f => f
                                .Field("courseTitle", boost: 4.0)
                                .Field("hook", boost: 3.0)
                                .Field("authorName", boost: 2.5)
                                .Field("summary", boost: 2.0)
                                .Field("description", boost: 1.0)
                                .Field("skillJson", boost: 1.0)
                            )
                            .Type(TextQueryType.BestFields)
                            .Operator(Operator.Or)
                            //.Fuzziness(Fuzziness.Auto)
                        )
                    )
                    .Source(src => src
                        .Includes(i => i
                            .Field("courseId") // Chỉ lấy courseId
                        )
                    )
                    .From(from)
                    .Size(pageSize)
                    .Sort(sort => sort
                        .Field(f => f
                            .Field("_score")
                            .Order(SortOrder.Descending)
                        )
                    ),
                    cancellationToken
                );

                if (!searchResponse.IsValid)
                {
                    _logger.LogError($"Lỗi khi search trong Elasticsearch: {searchResponse.DebugInformation}");
                    return (new List<long>(), 0);
                }

                var courseIds = new List<long>();
                foreach (var hit in searchResponse.Hits)
                {
                    // Lấy courseId từ document ID (vì ta đã index với CourseID làm id)
                    if (long.TryParse(hit.Id, out long courseId))
                    {
                        courseIds.Add(courseId);
                    }
                    else
                    {
                        // Fallback: lấy từ source nếu không parse được từ ID
                        if (hit.Source != null)
                        {
                            var sourceDict = hit.Source as System.Collections.Generic.IDictionary<string, object>;
                            if (sourceDict != null && sourceDict.ContainsKey("courseId"))
                            {
                                var courseIdValue = sourceDict["courseId"];
                                if (courseIdValue != null && long.TryParse(courseIdValue.ToString(), out long courseIdFromSource))
                                {
                                    courseIds.Add(courseIdFromSource);
                                }
                            }
                        }
                    }
                }

                _logger.LogInformation($"Tìm thấy {searchResponse.Total} courses với keyword '{keyword}', trả về {courseIds.Count} courses");
                return (courseIds, searchResponse.Total);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception khi search courses trong Elasticsearch với keyword '{keyword}': {ex.Message}");
                return (new List<long>(), 0);
            }
        }

        public async Task<ReindexResult> ReindexAllCoursesAsync(bool recreateIndex = false, int batchSize = 100, CancellationToken cancellationToken = default)
        {
            var startTime = DateTime.UtcNow;
            var result = new ReindexResult
            {
                FailedCourseIds = new List<long>()
            };

            try
            {
                _logger.LogInformation("Bắt đầu migration/reindex tất cả courses vào Elasticsearch. RecreateIndex: {RecreateIndex}, BatchSize: {BatchSize}", recreateIndex, batchSize);

                // Xóa và tạo lại index nếu cần
                if (recreateIndex)
                {
                    _logger.LogInformation("Đang xóa index cũ {IndexName}...", _indexName);
                    try
                    {
                        var deleteResponse = await _elasticClient.Indices.DeleteAsync(_indexName, ct: cancellationToken);
                        if (deleteResponse.IsValid)
                        {
                            _logger.LogInformation("Đã xóa index cũ thành công");
                        }
                        else
                        {
                            // Index có thể không tồn tại, đó là điều bình thường
                            _logger.LogInformation("Index không tồn tại hoặc đã được xóa: {Error}", deleteResponse.DebugInformation);
                        }
                    }
                    catch (Exception ex)
                    {
                        // Index có thể không tồn tại, đó là điều bình thường
                        _logger.LogInformation("Không thể xóa index (có thể index không tồn tại): {Message}", ex.Message);
                    }

                    _logger.LogInformation("Đang tạo lại index {IndexName}...", _indexName);
                    await CreateIndexAsync(cancellationToken);
                }
                else
                {
                    // Đảm bảo index tồn tại
                    var indexExists = await _elasticClient.Indices.ExistsAsync(_indexName, ct: cancellationToken);
                    if (!indexExists.Exists)
                    {
                        _logger.LogInformation("Index không tồn tại, đang tạo mới...");
                        await CreateIndexAsync(cancellationToken);
                    }
                }

                // Lấy tất cả courses từ database
                _logger.LogInformation("Đang lấy danh sách courses từ database...");
                var queryable = await _courseRepository.Query();
                var allCourses = await queryable
                    .Include(c => c.Category)
                    .Include(c => c.Level)
                    .ToListAsync(cancellationToken);

                result.TotalCourses = allCourses.Count;
                _logger.LogInformation("Tìm thấy {Count} courses trong database", result.TotalCourses);

                if (allCourses.Count == 0)
                {
                    _logger.LogWarning("Không có course nào trong database để index");
                    result.IsCompleted = true;
                    result.Duration = DateTime.UtcNow - startTime;
                    return result;
                }

                // Xử lý theo batch để tránh quá tải
                var processedCount = 0;
                var totalBatches = (int)Math.Ceiling((double)allCourses.Count / batchSize);

                for (int i = 0; i < allCourses.Count; i += batchSize)
                {
                    var batch = allCourses.Skip(i).Take(batchSize).ToList();
                    var currentBatch = (i / batchSize) + 1;

                    _logger.LogInformation("Đang xử lý batch {CurrentBatch}/{TotalBatches} ({ProcessedCount}/{TotalCount} courses)...", 
                        currentBatch, totalBatches, processedCount, result.TotalCourses);

                    foreach (var course in batch)
                    {
                        try
                        {
                            var success = await IndexCourseAsync(course, cancellationToken);
                            if (success)
                            {
                                result.SuccessCount++;
                            }
                            else
                            {
                                result.FailedCount++;
                                result.FailedCourseIds.Add(course.CourseID);
                                _logger.LogWarning("Không thể index course {CourseId} ({CourseTitle})", course.CourseID, course.CourseTitle);
                            }
                        }
                        catch (Exception ex)
                        {
                            result.FailedCount++;
                            result.FailedCourseIds.Add(course.CourseID);
                            _logger.LogError(ex, "Exception khi index course {CourseId} ({CourseTitle}): {Message}", 
                                course.CourseID, course.CourseTitle, ex.Message);
                        }

                        processedCount++;
                    }

                    // Log tiến độ
                    var progressPercent = (double)processedCount / result.TotalCourses * 100;
                    _logger.LogInformation("Đã xử lý {ProcessedCount}/{TotalCount} courses ({ProgressPercent:F1}%). Thành công: {SuccessCount}, Thất bại: {FailedCount}", 
                        processedCount, result.TotalCourses, progressPercent, result.SuccessCount, result.FailedCount);

                    // Refresh index sau mỗi batch để dữ liệu có thể search được ngay
                    try
                    {
                        await _elasticClient.Indices.RefreshAsync(_indexName, ct: cancellationToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Không thể refresh index sau batch {CurrentBatch}: {Message}", currentBatch, ex.Message);
                    }
                }

                // Refresh index lần cuối
                try
                {
                    await _elasticClient.Indices.RefreshAsync(_indexName, ct: cancellationToken);
                }
                catch (Exception ex)
                {
                    _logger.LogWarning(ex, "Không thể refresh index lần cuối: {Message}", ex.Message);
                }

                result.IsCompleted = true;
                result.Duration = DateTime.UtcNow - startTime;

                _logger.LogInformation(
                    "Hoàn thành migration/reindex courses. Tổng: {Total}, Thành công: {SuccessCount}, Thất bại: {FailedCount}, Thời gian: {Duration}",
                    result.TotalCourses, result.SuccessCount, result.FailedCount, result.Duration);

                if (result.FailedCount > 0)
                {
                    _logger.LogWarning("Danh sách CourseIds thất bại: {FailedIds}", string.Join(", ", result.FailedCourseIds));
                }

                return result;
            }
            catch (Exception ex)
            {
                result.IsCompleted = false;
                result.ErrorMessage = ex.Message;
                result.Duration = DateTime.UtcNow - startTime;

                _logger.LogError(ex, "Exception khi migration/reindex courses: {Message}", ex.Message);
                return result;
            }
        }

        private async Task EnsureBehaviorIndexAsync(CancellationToken cancellationToken)
        {
            var exists = await _elasticClient.Indices.ExistsAsync(_behaviorIndexName, ct: cancellationToken);
            if (!exists.Exists)
            {
                await CreateBehaviorIndexAsync(cancellationToken);
            }
        }

        private async Task CreateIndexAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var createIndexResponse = await _elasticClient.Indices.CreateAsync(_indexName, c => c
                    .Settings(s => s
                        .Analysis(a => a
                            .Analyzers(an => an
                                .Custom("vietnamese_analyzer", ca => ca
                                    .Tokenizer("standard")
                                    .Filters("lowercase", "asciifolding")
                                )
                            )
                        )
                    )
                    .Map<object>(m => m
                        .Properties(p => p
                            .Text(t => t.Name("courseTitle").Analyzer("vietnamese_analyzer"))
                            .Text(t => t.Name("summary").Analyzer("vietnamese_analyzer"))
                            .Text(t => t.Name("description").Analyzer("vietnamese_analyzer"))
                            .Keyword(k => k.Name("slug"))
                            .Number(n => n.Name("courseId").Type(NumberType.Long))
                            .Number(n => n.Name("stockPrice").Type(NumberType.Integer))
                            .Number(n => n.Name("salePrice").Type(NumberType.Integer))
                            .Number(n => n.Name("duration").Type(NumberType.Integer))
                            .Number(n => n.Name("categoryId").Type(NumberType.Long))
                            .Number(n => n.Name("levelId").Type(NumberType.Long))
                            .Keyword(k => k.Name("layoutType"))
                            .Number(n => n.Name("rating").Type(NumberType.Double))
                            .Number(n => n.Name("totalStudent").Type(NumberType.Integer))
                            .Keyword(k => k.Name("imageUrl"))
                            .Text(t => t.Name("skillJson").Analyzer("vietnamese_analyzer"))
                            .Text(t => t.Name("hook").Analyzer("vietnamese_analyzer"))
                            .Keyword(k => k.Name("status"))
                            .Boolean(b => b.Name("flagActive"))
                            .Date(d => d.Name("createDTime"))
                            .Date(d => d.Name("logUpdDTime"))
                            .Keyword(k => k.Name("categoryName"))
                            .Keyword(k => k.Name("levelName"))
                            .Text(t => t.Name("authorName").Analyzer("vietnamese_analyzer"))
                        )
                    ),
                    cancellationToken
                );

                if (createIndexResponse.IsValid)
                {
                    _logger.LogInformation($"Đã tạo index {_indexName} trong Elasticsearch thành công với vietnamese_analyzer");
                }
                else
                {
                    _logger.LogWarning($"Không thể tạo index {_indexName}: {createIndexResponse.DebugInformation}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Exception khi tạo index {_indexName}: {ex.Message}");
            }
        }

        private async Task CreateBehaviorIndexAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var response = await _elasticClient.Indices.CreateAsync(_behaviorIndexName, c => c
                    .Settings(s => s
                        .Analysis(a => a
                            .Analyzers(an => an
                                .Custom("vietnamese_analyzer", ca => ca
                                    .Tokenizer("standard")
                                    .Filters("lowercase", "asciifolding")
                                )
                            )
                        )
                    )
                    .Map<UserBehaviorDocument>(m => m
                        .Properties(p => p
                            .Keyword(k => k.Name(doc => doc.UserId))
                            .Keyword(k => k.Name(doc => doc.Action))
                            .Text(t => t
                                .Name(doc => doc.Keyword)
                                .Analyzer("vietnamese_analyzer")
                                .Fields(f => f.Keyword(k => k.Name("raw").IgnoreAbove(256)))
                            )
                            .Number(n => n.Name(doc => doc.CourseId).Type(NumberType.Long))
                            .Number(n => n.Name(doc => doc.CategoryId).Type(NumberType.Long))
                            .Number(n => n.Name(doc => doc.LevelId).Type(NumberType.Long))
                            .Date(d => d.Name(doc => doc.Timestamp))
                        )
                    ),
                    cancellationToken);

                if (response.IsValid)
                {
                    _logger.LogInformation("Đã tạo index hành vi người dùng {Index} với vietnamese_analyzer", _behaviorIndexName);
                }
                else
                {
                    _logger.LogWarning("Không thể tạo index hành vi người dùng {Index}: {Error}", _behaviorIndexName, response.DebugInformation);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception khi tạo index hành vi người dùng {Index}: {Message}", _behaviorIndexName, ex.Message);
            }
        }

        private List<Func<QueryContainerDescriptor<object>, QueryContainer>> BuildFilterQueries(GetCoursesRequest request)
        {
            var filters = new List<Func<QueryContainerDescriptor<object>, QueryContainer>>();

            var flagActive = request.FlagActive ?? true;
            filters.Add(q => q.Term(t => t.Field("flagActive").Value(flagActive)));
            filters.Add(q => q.Term(t => t.Field("status").Value(Mst_Course.CourseStatus.Published.ToString())));

            if (request.CategoryID.HasValue && request.CategoryID.Value > 0)
            {
                var categoryId = request.CategoryID.Value;
                filters.Add(q => q.Term(t => t.Field("categoryId").Value(categoryId)));
            }

            if (request.LevelID.HasValue && request.LevelID.Value > 0)
            {
                var levelId = request.LevelID.Value;
                filters.Add(q => q.Term(t => t.Field("levelId").Value(levelId)));
            }

            return filters;
        }

        private async Task<UserBehaviorPreference?> BuildUserBehaviorPreferenceAsync(string userId, CancellationToken cancellationToken)
        {
            var behaviorIndexExists = await _elasticClient.Indices.ExistsAsync(_behaviorIndexName, ct: cancellationToken);
            if (!behaviorIndexExists.Exists)
            {
                _logger.LogInformation("Chưa có index hành vi người dùng, trả về rỗng");
                return null;
            }

            var behaviorResponse = await _elasticClient.SearchAsync<UserBehaviorDocument>(s => s
                .Index(_behaviorIndexName)
                .Size(0)
                .Query(q => q.Term(t => t.Field(f => f.UserId).Value(userId)))
                .Aggregations(a => a
                    .Terms("top_categories", t => t.Field(f => f.CategoryId).Size(5))
                    .Terms("top_levels", t => t.Field(f => f.LevelId).Size(5))
                    .Terms("top_keywords", t => t.Field("keyword.raw").Size(5))
                    .Terms("registered_courses", t => t.Field(f => f.CourseId).Size(20))
                ),
                cancellationToken);

            if (!behaviorResponse.IsValid)
            {
                _logger.LogError("Không thể lấy hành vi user {UserId}: {Error}", userId, behaviorResponse.DebugInformation);
                return null;
            }

            var preference = new UserBehaviorPreference();

            var topCategoryIds = behaviorResponse.Aggregations.Terms<long>("top_categories")?.Buckets
                .Where(b => b.Key > 0)
                .Select(b => b.Key)
                .ToList() ?? new List<long>();
            preference.TopCategoryIds.AddRange(topCategoryIds);

            var topLevelIds = behaviorResponse.Aggregations.Terms<long>("top_levels")?.Buckets
                .Where(b => b.Key > 0)
                .Select(b => b.Key)
                .ToList() ?? new List<long>();
            preference.TopLevelIds.AddRange(topLevelIds);

            var topKeywords = behaviorResponse.Aggregations.Terms<string>("top_keywords")?.Buckets
                .Where(b => !string.IsNullOrWhiteSpace(b.Key))
                .Select(b => b.Key!)
                .ToList() ?? new List<string>();
            preference.TopKeywords.AddRange(topKeywords);

            var registeredCourses = behaviorResponse.Aggregations.Terms<long>("registered_courses")?.Buckets
                .Where(b => b.Key > 0)
                .Select(b => b.Key)
                .ToList() ?? new List<long>();
            preference.RegisteredCourseIds.AddRange(registeredCourses);

            if (!preference.HasSignals)
            {
                return null;
            }

            return preference;
        }

        private async Task<List<Mst_Course>> PostProcessBehaviorCoursesAsync(
            List<Mst_Course> courses,
            GetCoursesRequest request,
            string userId,
            CancellationToken cancellationToken)
        {
            if (courses == null || courses.Count == 0)
            {
                return new List<Mst_Course>();
            }

            var enrolledCourseIds = await GetEnrolledCourseIdsAsync(userId, cancellationToken);

            var normalizedSearch = request.SearchTerm?.Trim();
            var categoryId = request.CategoryID.HasValue && request.CategoryID.Value > 0 ? request.CategoryID.Value : (long?)null;
            var levelId = request.LevelID.HasValue && request.LevelID.Value > 0 ? request.LevelID.Value : (long?)null;

            var orderedMeta = courses
                .Where(course => !enrolledCourseIds.Contains(course.CourseID))
                .Select(course => new
                {
                    Course = course,
                    MatchesSearch = HasSearchMatch(course, normalizedSearch),
                    MatchesCategory = categoryId.HasValue && course.CategoryID == categoryId.Value,
                    MatchesLevel = levelId.HasValue && course.LevelID == levelId.Value,
                    IsFree = IsFreeCourse(course),
                    EffectivePrice = course.SalePrice > 0 ? course.SalePrice : course.StockPrice
                })
                .ToList();

            var orderedPaid = orderedMeta
                .Where(meta => !meta.IsFree)
                .OrderByDescending(meta => meta.MatchesSearch)
                .ThenByDescending(meta => meta.MatchesCategory)
                .ThenByDescending(meta => meta.MatchesLevel)
                .ThenBy(meta => meta.EffectivePrice)
                .ThenByDescending(meta => meta.Course.CreateDTime);

            var orderedFree = orderedMeta
                .Where(meta => meta.IsFree)
                .OrderByDescending(meta => meta.MatchesSearch)
                .ThenByDescending(meta => meta.MatchesCategory)
                .ThenByDescending(meta => meta.MatchesLevel)
                .ThenBy(meta => meta.Course.CreateDTime);

            return orderedPaid
                .Concat(orderedFree)
                .Select(meta => meta.Course)
                .ToList();
        }

        private async Task<HashSet<long>> GetEnrolledCourseIdsAsync(string userId, CancellationToken cancellationToken)
        {
            if (string.IsNullOrWhiteSpace(userId))
            {
                return new HashSet<long>();
            }

            var enrollments = await _courseEnrollmentRepository.FindAsync(
                x => x.UserId == userId && x.FlagActive,
                cancellationToken);

            return enrollments.Select(e => e.CourseID).ToHashSet();
        }

        private static bool HasSearchMatch(Mst_Course course, string? searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return false;
            }

            return ContainsIgnoreCase(course.CourseTitle, searchTerm)
                || ContainsIgnoreCase(course.Hook, searchTerm)
                || ContainsIgnoreCase(course.Summary, searchTerm)
                || ContainsIgnoreCase(course.Description, searchTerm)
                || ContainsIgnoreCase(course.SkillJson, searchTerm);
        }

        private static bool ContainsIgnoreCase(string? source, string searchTerm)
        {
            return !string.IsNullOrWhiteSpace(source)
                && source.Contains(searchTerm, StringComparison.OrdinalIgnoreCase);
        }

        private static bool IsFreeCourse(Mst_Course course)
        {
            var effectivePrice = course.SalePrice > 0 ? course.SalePrice : course.StockPrice;
            return effectivePrice <= 0;
        }

        private List<Func<QueryContainerDescriptor<object>, QueryContainer>> BuildBehaviorShouldQueries(UserBehaviorPreference preference)
        {
            var shouldQueries = new List<Func<QueryContainerDescriptor<object>, QueryContainer>>();

            if (preference.TopCategoryIds.Any())
            {
                var categoryTerms = preference.TopCategoryIds.Select(x => (object)x).ToList();
                shouldQueries.Add(q => q.Terms(t => t.Field("categoryId").Terms(categoryTerms)));
            }

            if (preference.TopLevelIds.Any())
            {
                var levelTerms = preference.TopLevelIds.Select(x => (object)x).ToList();
                shouldQueries.Add(q => q.Terms(t => t.Field("levelId").Terms(levelTerms)));
            }

            if (preference.TopKeywords.Any())
            {
                var keywordQuery = string.Join(" ", preference.TopKeywords.Where(k => !string.IsNullOrWhiteSpace(k)).Take(5));
                if (!string.IsNullOrWhiteSpace(keywordQuery))
                {
                    shouldQueries.Add(q => q.MultiMatch(mm => mm
                        .Query(keywordQuery)
                        .Fields(f => f
                            .Field("courseTitle", boost: 4.0)
                            .Field("hook", boost: 3.0)
                            .Field("authorName", boost: 2.5)
                            .Field("summary", boost: 2.0)
                            .Field("description", boost: 1.0)
                            .Field("skillJson", boost: 1.0)
                        )
                        .Type(TextQueryType.BestFields)
                        .Operator(Operator.Or)
                        .Fuzziness(Fuzziness.Auto)
                    ));
                }
            }

            return shouldQueries;
        }
    }
}


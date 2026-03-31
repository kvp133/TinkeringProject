using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using Tinkering.Application.Interfaces;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;

namespace Tinkering.Application.Services
{
    /// <summary>
    /// Background service để xử lý queue index course vào Elasticsearch
    /// </summary>
    public class ElasticIndexBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ElasticIndexBackgroundService> _logger;
        private readonly IConfiguration _configuration;
        private readonly TimeSpan _delayBetweenRetries;
        private readonly int _maxRetries;
        private readonly TimeSpan _delayWhenEmpty;

        public ElasticIndexBackgroundService(
            IServiceProvider serviceProvider,
            ILogger<ElasticIndexBackgroundService> logger,
            IConfiguration configuration)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
            _configuration = configuration;
            
            // Cấu hình từ appsettings hoặc dùng giá trị mặc định
            _delayBetweenRetries = TimeSpan.FromSeconds(
                _configuration.GetValue<int>("Elasticsearch:RetryDelaySeconds", 30));
            _maxRetries = _configuration.GetValue<int>("Elasticsearch:MaxRetries", 3);
            _delayWhenEmpty = TimeSpan.FromSeconds(
                _configuration.GetValue<int>("Elasticsearch:EmptyQueueDelaySeconds", 10));
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("ElasticIndexBackgroundService đã khởi động");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    // Tạo scope để lấy services
                    using var scope = _serviceProvider.CreateScope();
                    var queueService = scope.ServiceProvider.GetRequiredService<IElasticQueueService>();
                    var elasticService = scope.ServiceProvider.GetRequiredService<IElasticService>();
                    var courseRepo = scope.ServiceProvider.GetRequiredService<IMstCourseRepository>();

                    // Lấy course ID từ queue
                    var courseId = await queueService.DequeueCourseAsync(stoppingToken);

                    if (courseId.HasValue)
                    {
                        await ProcessCourseIndexingAsync(
                            courseId.Value,
                            elasticService,
                            courseRepo,
                            queueService,
                            stoppingToken);
                    }
                    else
                    {
                        // Nếu queue rỗng, đợi một chút trước khi kiểm tra lại
                        await Task.Delay(_delayWhenEmpty, stoppingToken);
                    }
                }
                catch (OperationCanceledException)
                {
                    // Ứng dụng đang shutdown
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Lỗi trong ElasticIndexBackgroundService: {Message}", ex.Message);
                    // Đợi một chút trước khi thử lại
                    await Task.Delay(_delayBetweenRetries, stoppingToken);
                }
            }

            _logger.LogInformation("ElasticIndexBackgroundService đã dừng");
        }

        private async Task ProcessCourseIndexingAsync(
            long courseId,
            IElasticService elasticService,
            IMstCourseRepository courseRepo,
            IElasticQueueService queueService,
            CancellationToken cancellationToken)
        {
            int retryCount = 0;
            bool success = false;

            while (retryCount < _maxRetries && !success)
            {
                try
                {
                    // Lấy course từ database với navigation properties
                    var course = await courseRepo.GetByIdAsync(courseId, cancellationToken);

                    if (course == null)
                    {
                        _logger.LogWarning($"Course {courseId} không tồn tại trong database, bỏ qua");
                        return;
                    }

                    // Thử index vào Elasticsearch
                    success = await elasticService.IndexCourseAsync(course, cancellationToken);

                    if (success)
                    {
                        _logger.LogInformation($"Đã index course {courseId} ({course.CourseTitle}) vào Elasticsearch thành công sau {retryCount} lần thử");
                    }
                    else
                    {
                        retryCount++;
                        if (retryCount < _maxRetries)
                        {
                            _logger.LogWarning($"Lỗi khi index course {courseId}, thử lại lần {retryCount}/{_maxRetries} sau {_delayBetweenRetries.TotalSeconds} giây");
                            await Task.Delay(_delayBetweenRetries, cancellationToken);
                        }
                    }
                }
                catch (Exception ex)
                {
                    retryCount++;
                    _logger.LogError(ex, $"Exception khi index course {courseId}, lần thử {retryCount}/{_maxRetries}");

                    if (retryCount < _maxRetries)
                    {
                        await Task.Delay(_delayBetweenRetries, cancellationToken);
                    }
                }
            }

            // Nếu vẫn thất bại sau tất cả các lần thử, thêm lại vào queue để xử lý sau
            if (!success)
            {
                _logger.LogError($"Không thể index course {courseId} sau {_maxRetries} lần thử, thêm lại vào queue");
                queueService.EnqueueCourse(courseId);
            }
        }
    }
}


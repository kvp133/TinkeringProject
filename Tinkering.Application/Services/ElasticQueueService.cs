using System.Collections.Concurrent;
using Tinkering.Application.Interfaces;

namespace Tinkering.Application.Services
{
    /// <summary>
    /// Service quản lý queue các course cần index vào Elasticsearch
    /// </summary>
    public class ElasticQueueService : IElasticQueueService
    {
        private readonly ConcurrentQueue<long> _queue = new();
        private readonly SemaphoreSlim _semaphore = new(0);

        public bool IsEmpty => _queue.IsEmpty;

        public int Count => _queue.Count;

        public void EnqueueCourse(long courseId)
        {
            _queue.Enqueue(courseId);
            _semaphore.Release(); // Signal để background service biết có item mới
        }

        public async Task<long?> DequeueCourseAsync(CancellationToken cancellationToken = default)
        {
            // Đợi cho đến khi có item trong queue hoặc bị cancel
            await _semaphore.WaitAsync(cancellationToken);

            if (_queue.TryDequeue(out long courseId))
            {
                return courseId;
            }

            return null;
        }
    }
}


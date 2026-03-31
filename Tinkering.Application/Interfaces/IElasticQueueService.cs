namespace Tinkering.Application.Interfaces
{
    /// <summary>
    /// Service để quản lý queue các course cần index vào Elasticsearch
    /// </summary>
    public interface IElasticQueueService
    {
        /// <summary>
        /// Thêm course ID vào queue để index lại
        /// </summary>
        /// <param name="courseId">ID của course cần index</param>
        void EnqueueCourse(long courseId);

        /// <summary>
        /// Lấy course ID từ queue để xử lý
        /// </summary>
        /// <param name="cancellationToken">Token hủy</param>
        /// <returns>Course ID nếu có, null nếu queue rỗng</returns>
        Task<long?> DequeueCourseAsync(CancellationToken cancellationToken = default);

        /// <summary>
        /// Kiểm tra queue có rỗng không
        /// </summary>
        bool IsEmpty { get; }

        /// <summary>
        /// Số lượng course đang trong queue
        /// </summary>
        int Count { get; }
    }
}


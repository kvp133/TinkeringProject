namespace Tinkering.Application.Interfaces
{
    /// <summary>
    /// Service để quản lý danh sách người dùng đang active theo thời gian thực qua SignalR
    /// </summary>
    public interface IActiveUserService
    {
        /// <summary>
        /// Thêm user vào danh sách active khi có SignalR connection
        /// </summary>
        void AddActiveUser(string userId, string connectionId);

        /// <summary>
        /// Xóa user khỏi danh sách active khi disconnect SignalR
        /// </summary>
        void RemoveActiveUser(string userId, string connectionId);

        /// <summary>
        /// Kiểm tra user có đang active không
        /// </summary>
        bool IsUserActive(string userId);

        /// <summary>
        /// Lấy số lượng users đang active
        /// </summary>
        int GetActiveUserCount();

        /// <summary>
        /// Lấy danh sách tất cả user IDs đang active
        /// </summary>
        HashSet<string> GetActiveUserIds();
    }
}


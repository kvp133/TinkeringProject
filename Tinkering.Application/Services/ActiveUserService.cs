using System.Collections.Concurrent;
using Tinkering.Application.Interfaces;

namespace Tinkering.Application.Services
{
    /// <summary>
    /// Service quản lý danh sách người dùng đang active theo thời gian thực
    /// Sử dụng in-memory dictionary để track SignalR connections
    /// </summary>
    public class ActiveUserService : IActiveUserService
    {
        // Dictionary: UserId -> Set of ConnectionIds
        private readonly ConcurrentDictionary<string, HashSet<string>> _activeUsers = new();

        public void AddActiveUser(string userId, string connectionId)
        {
            _activeUsers.AddOrUpdate(
                userId,
                new HashSet<string> { connectionId },
                (key, existingConnections) =>
                {
                    existingConnections.Add(connectionId);
                    return existingConnections;
                });
        }

        public void RemoveActiveUser(string userId, string connectionId)
        {
            if (_activeUsers.TryGetValue(userId, out var connections))
            {
                connections.Remove(connectionId);
                if (connections.Count == 0)
                {
                    _activeUsers.TryRemove(userId, out _);
                }
            }
        }

        public bool IsUserActive(string userId)
        {
            return _activeUsers.ContainsKey(userId) && _activeUsers[userId].Count > 0;
        }

        public int GetActiveUserCount()
        {
            return _activeUsers.Count;
        }

        public HashSet<string> GetActiveUserIds()
        {
            return new HashSet<string>(_activeUsers.Keys);
        }
    }
}


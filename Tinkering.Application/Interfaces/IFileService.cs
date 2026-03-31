using Microsoft.AspNetCore.Http;
using Tinkering.Domain.Models;

namespace Tinkering.Application.Services
{
    public interface IFileService
    {
        Task<Sys_File> UploadAsync(IFormFile file, string ownerUserId, bool isPrivate = true, string? description = null, CancellationToken cancellationToken = default);
        Task<Sys_File?> GetAsync(long fileId, string requesterUserId, bool includePrivateOwned = true, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(long fileId, string requesterUserId, CancellationToken cancellationToken = default);
    }
}



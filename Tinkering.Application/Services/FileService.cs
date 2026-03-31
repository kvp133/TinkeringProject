using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure;

namespace Tinkering.Application.Services
{
    public class FileService : IFileService
    {
        private readonly ApplicationContextDB _dbContext;
        private readonly IWebHostEnvironment _environment;

        public FileService(ApplicationContextDB dbContext, IWebHostEnvironment environment)
        {
            _dbContext = dbContext;
            _environment = environment;
        }

        public async Task<Sys_File> UploadAsync(IFormFile file, string ownerUserId, bool isPrivate = true, string? description = null, CancellationToken cancellationToken = default)
        {
            if (file == null || file.Length == 0) throw new ArgumentException("File rỗng", nameof(file));
            if (string.IsNullOrWhiteSpace(ownerUserId)) throw new ArgumentException("Thiếu ownerUserId", nameof(ownerUserId));

            var rootFolderName = isPrivate ? "private_uploads" : "uploads";
            var targetRoot = Path.Combine(_environment.ContentRootPath, rootFolderName);
            if (!Directory.Exists(targetRoot)) Directory.CreateDirectory(targetRoot);

            var userFolder = Path.Combine(targetRoot, ownerUserId);
            if (!Directory.Exists(userFolder)) Directory.CreateDirectory(userFolder);

            var safeFileName = Path.GetFileNameWithoutExtension(file.FileName);
            var ext = Path.GetExtension(file.FileName);
            var uniqueName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}_{Guid.NewGuid():N}{ext}";
            var storagePath = Path.Combine(userFolder, uniqueName);

            using (var stream = new FileStream(storagePath, FileMode.Create))
            {
                await file.CopyToAsync(stream, cancellationToken);
            }

            var relativePath = Path.GetRelativePath(_environment.ContentRootPath, storagePath).Replace('\\', '/');

            var entity = new Sys_File
            {
                FileName = uniqueName,
                OriginalFileName = file.FileName,
                ContentType = file.ContentType ?? "application/octet-stream",
                SizeBytes = file.Length,
                StoragePath = relativePath,
                Url = isPrivate ? null : $"/uploads/{ownerUserId}/{uniqueName}",
                OwnerUserId = ownerUserId,
                IsPrivate = isPrivate,
                Description = description,
                CreateBy = ownerUserId,
                CreateDTime = DateTime.UtcNow,
                FlagActive = true
            };

            _dbContext.Sys_Files.Add(entity);
            await _dbContext.SaveChangesAsync(cancellationToken);
            return entity;
        }

        public async Task<Sys_File?> GetAsync(long fileId, string requesterUserId, bool includePrivateOwned = true, CancellationToken cancellationToken = default)
        {
            var file = await _dbContext.Sys_Files.AsNoTracking().FirstOrDefaultAsync(x => x.FileId == fileId && x.FlagActive, cancellationToken);
            if (file == null) return null;

            if (!file.IsPrivate) return file;

            if (includePrivateOwned && file.OwnerUserId == requesterUserId) return file;

            return null;
        }

        public async Task<bool> DeleteAsync(long fileId, string requesterUserId, CancellationToken cancellationToken = default)
        {
            var file = await _dbContext.Sys_Files.FirstOrDefaultAsync(x => x.FileId == fileId && x.FlagActive, cancellationToken);
            if (file == null) return false;

            if (file.OwnerUserId != requesterUserId)
            {
                return false;
            }

            file.FlagActive = false;
            file.LogUpdBy = requesterUserId;
            file.LogUpdDTime = DateTime.UtcNow;
            await _dbContext.SaveChangesAsync(cancellationToken);

            try
            {
                var absolutePath = Path.Combine(_environment.ContentRootPath, file.StoragePath);
                if (File.Exists(absolutePath)) File.Delete(absolutePath);
            }
            catch
            {
                // ignore physical delete errors
            }

            return true;
        }
    }
}



using Microsoft.AspNetCore.Http;

namespace Tinkering.Application.Models.DTO
{
    public class UploadFileRequest
    {
        public IFormFile File { get; set; } = null!;
        public bool IsPrivate { get; set; } = true;
        public string? Description { get; set; }
    }
    public class UploadAvatarRequest
    {
        public IFormFile File { get; set; } = null!;
    }
}



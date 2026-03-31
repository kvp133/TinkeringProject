namespace Tinkering.Application.Models.DTO
{
    // Response models for Bunny.net API
    public class BunnyCreateVideoResponse
    {
        public string Guid { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime DateCreated { get; set; }
        public long LibraryId { get; set; }
    }

    public class BunnyVideoDetails
    {
        public string Guid { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string length { get; set; }
        public string Width { get; set; }
        public string Height { get; set; }
        public string Size { get; set; }
        public string DateCreated { get; set; }
        public string DateUpdated { get; set; }
    }
}

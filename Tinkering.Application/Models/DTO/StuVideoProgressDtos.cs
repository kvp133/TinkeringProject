using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.DTO
{
    public class StuVideoProgressDto
    {
        public long VideoProgressId { get; set; }
        public long LessonPartVideoId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int PositionSeconds { get; set; }
        public int DurationSeconds { get; set; }
        public bool Completed { get; set; }
    }
    public class StuVideoProgressRequest
    {
        public long LessonPartVideoId { get; set; }
        public int PositionSeconds { get; set; } 
    }
}
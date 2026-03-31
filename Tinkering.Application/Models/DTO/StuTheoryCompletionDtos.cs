using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.DTO
{
    public class StuTheoryCompletionDto
    {
        public long TheoryCompletionId { get; set; }
        public long LessonPartTheoryId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
    public class StuTheoryCompletionRequest
    {
        public long LessonPartTheoryId { get; set; }
    }
}
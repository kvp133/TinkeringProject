using System;
using System.ComponentModel.DataAnnotations;

namespace Tinkering.Application.Models.DTO
{
    public class UserBehaviorEventDto
    {
        [Required]
        public string UserId { get; set; } = default!;

        [Required]
        public UserBehaviorAction Action { get; set; }

        public string? Keyword { get; set; }

        public long? CourseId { get; set; }

        public long? CategoryId { get; set; }

        public long? LevelId { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public enum UserBehaviorAction
    {
        SearchCourseKeyword = 1,
        ViewCourseDetail = 2,
        RegisterCourse = 3,
        FavoriteCategory = 4,
        CompletedLevel = 5
    }
}



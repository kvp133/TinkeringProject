using System.Collections.Generic;

namespace Tinkering.Application.Models.DTO
{
    public class InstructorProfileResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? AvatarUrl { get; set; }
        public string AvatarInitials { get; set; } = string.Empty;
        public bool IsOnline { get; set; }
        public InstructorProfileStats Stats { get; set; } = new();
        public List<string> About { get; set; } = new();
        public List<string> Skills { get; set; } = new();
        public List<InstructorProfileCourseItem> Courses { get; set; } = new();
        public InstructorProfileSocialLinks SocialLinks { get; set; } = new();
    }

    public class InstructorProfileStats
    {
        public int Learners { get; set; }
        public int Courses { get; set; }
        public double Rating { get; set; }
    }

    public class InstructorProfileCourseItem
    {
        public long Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Duration { get; set; } = string.Empty;
        public string Slug { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? Badge { get; set; }
        public string? Icon { get; set; }
        public string Hook { get; set; } = string.Empty;
        public int Price { get; set; }
        public double? AverageRating { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string LevelName { get; set; } = string.Empty;
    }

    public class InstructorProfileSocialLinks
    {
        public string? Facebook { get; set; }
        public string? Twitter { get; set; }
        public string? LinkedIn { get; set; }
        public string? GitHub { get; set; }
    }
}



using System;
using System.Collections.Generic;
using System.Linq;

namespace Tinkering.Application.Models.Elastic
{
    public class UserBehaviorDocument
    {
        public string UserId { get; set; } = default!;
        public string Action { get; set; } = default!;
        public string? Keyword { get; set; }
        public long? CourseId { get; set; }
        public long? CategoryId { get; set; }
        public long? LevelId { get; set; }
        public DateTime Timestamp { get; set; }
    }

    public class UserBehaviorPreference
    {
        public List<long> TopCategoryIds { get; } = new();
        public List<long> TopLevelIds { get; } = new();
        public List<string> TopKeywords { get; } = new();
        public List<long> RegisteredCourseIds { get; } = new();
        public bool HasSignals => TopCategoryIds.Any() || TopLevelIds.Any() || TopKeywords.Any();
    }
}



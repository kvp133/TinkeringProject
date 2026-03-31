using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.DTO
{
    public class CorLessonPartDto
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
        public LessonPartType Type { get; set; }
        public string TypeName { get; set; } = string.Empty;
        public bool IsCompleted { get; set; }
    }
    public class CorLessonPartRequest
    {
        public long LessonId { get; set; }
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
        public LessonPartType Type { get; set; }
        
    }
    public class CorLessonPartResponse
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public int OrderIdx { get; set; }
        public string Title { get; set; } = string.Empty;
        public LessonPartType Type { get; set; }
        public List<CorLessonPartVideoDto> Videos { get; set; } = new List<CorLessonPartVideoDto>();
        public List<CorLessonPartTheoryDto> Theories { get; set; } = new List<CorLessonPartTheoryDto>();
        public List<CorLessonPartCodeDto> Codes { get; set; } = new List<CorLessonPartCodeDto>();
        public List<CorLessonPartQuizDto> Quizzes { get; set; } = new List<CorLessonPartQuizDto>();

    }
    public class CorLessonPartVideoDto
    {
        public long LessonPartVideoId { get; set; } // Primary key
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public long VideoId { get; set; }
        public string Title { get; set; } = string.Empty;
        public int OrderIdx { get; set; }
        public bool AllowSeek { get; set; }
        public bool RequireCompleteWatch { get; set; }
        public bool IsCompleted { get; set; }
        public int PositionSeconds { get; set; }
        public int DurationSeconds { get; set; }


    }
    public class CorLessonPartTheoryDto
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public long LessonPartTheoryId { get; set; }
        public string Title { get; set; } = string.Empty;
        public long FileId { get; set; }
        public string? FileUrl { get; set; }
        public int OrderIdx { get; set; }
        public bool IsCompleted { get; set; }
    }
    public class CorLessonPartCodeDto
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public long LessonPartCodeId { get; set; } // Primary key (part of composite key)
        public string LanguageCode { get; set; } = string.Empty; // Primary key (part of composite key)
        public string LanguageName { get; set; } = string.Empty; // Display name of the language
        public string Description { get; set; } = string.Empty;
        public string StarterCode { get; set; } = string.Empty;
        public string SolutionTemplate { get; set; } = string.Empty;
        public int TimeLimitMs { get; set; }
        public int MemoryLimitMb { get; set; }
        public int OrderIdx { get; set; }
        public bool IsCompleted { get; set; }
        public List<CorLessonPartCodeTestCaseDto> CodeTestCases { get; set; } = new List<CorLessonPartCodeTestCaseDto>();
    }
    public class CorLessonPartCodeTestCaseDto
    {
        public long LessonPartCodeTestCaseId { get; set; } // Primary key (TestCaseId)
        public long LessonPartId { get; set; }
        public string Input { get; set; } = string.Empty;
        public string ExpectedOutput { get; set; } = string.Empty;
        public bool IsSample { get; set; }
        public int OrderIdx { get; set; }
    }
    public class CorLessonPartQuizDto
    {
        public long LessonPartId { get; set; }
        public long LessonId { get; set; }
        public long LessonPartQuizId { get; set; } // Primary key
        public string QuestionText { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool AllowMultiple { get; set; }
        public int OrderIdx { get; set; }
        public bool IsCompleted { get; set; }
        public int Score { get; set; }
        public List<CorLessonPartQuizOptionDto> QuizOptions { get; set; } = new List<CorLessonPartQuizOptionDto>();
    }
    public class CorLessonPartQuizOptionDto
    {
        public long LessonPartQuizOptionId { get; set; } // Primary key (OptionId)
        public long LessonPartQuizId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public bool IsCorrect { get; set; }
        public int OrderIdx { get; set; }
    }

    /// <summary>
    /// Internal model for test case processing in code execution
    /// </summary>
    internal sealed class LessonPartTestCaseInfo
    {
        public Cor_LessonPartCodeTestCase TestCase { get; set; } = null!;
        public string DecodedInput { get; set; } = string.Empty;
        public string DecodedExpectedOutput { get; set; } = string.Empty;
    }
}
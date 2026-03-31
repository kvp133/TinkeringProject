using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.DTO
{
    public class StuQuizResultDto
    {
        public long QuizResultId { get; set; }
        public long LessonPartQuizId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public int Score { get; set; } // Số câu đúng
        public double ScoreOutOf10 { get; set; } // Điểm trên thang 10
        public int TotalQuestions { get; set; } // Tổng số câu hỏi
        public bool IsCorrect { get; set; } // True nếu >= 70%, false nếu < 70%
        public List<long> IncorrectQuestionIds { get; set; } = new List<long>(); // Danh sách ID các câu hỏi sai
    }
    public class StuQuizResultRequest
    {
        public long LessonPartId { get; set; }
        public List<QuizQuestionAnswer> Questions { get; set; } = new List<QuizQuestionAnswer>();
    }

    public class QuizQuestionAnswer
    {
        public long LessonPartQuizId { get; set; }
        public List<long> OptionIds { get; set; } = new List<long>();
    }

    public class StuQuizResultOptionDto
    {
        public long QuizResultOptionId { get; set; }
        public long QuizResultId { get; set; }
        public long OptionId { get; set; }
        public bool IsCorrectAtSubmission { get; set; }
    }
    public class StuQuizResultOptionRequest
    {
        public long QuizResultId { get; set; }    
        public long OptionId { get; set; }
    }

    // DTO cho lịch sử quiz
    public class StuQuizResultHistoryDto
    {
        public long QuizResultId { get; set; }
        public long LessonPartQuizId { get; set; }
        public string QuestionText { get; set; } = string.Empty;
        public string? Explanation { get; set; }
        public bool AllowMultiple { get; set; }
        public bool IsCorrect { get; set; } // Câu hỏi này user trả lời đúng hay sai
        public List<StuQuizResultHistoryOptionDto> Options { get; set; } = new List<StuQuizResultHistoryOptionDto>();
        public DateTime? SubmittedAt { get; set; }
    }

    public class StuQuizResultHistoryOptionDto
    {
        public long OptionId { get; set; }
        public string OptionText { get; set; } = string.Empty;
        public bool IsSelected { get; set; } // User có chọn option này không
        public bool? IsCorrect { get; set; } // Chỉ hiển thị khi user đã chọn option này (true = đúng, false = sai, null = không chọn)
    }

    // DTO cho tổng hợp lịch sử quiz của một LessonPart
    public class StuQuizHistorySummaryDto
    {
        public long LessonPartId { get; set; }
        public DateTime? SubmittedAt { get; set; }
        public int Score { get; set; } // Số câu đúng
        public double ScoreOutOf10 { get; set; } // Điểm trên thang 10
        public int TotalQuestions { get; set; } // Tổng số câu hỏi
        public bool IsPassed { get; set; } // True nếu >= 70%, false nếu < 70%
        public List<StuQuizResultHistoryDto> Questions { get; set; } = new List<StuQuizResultHistoryDto>();
    }
}
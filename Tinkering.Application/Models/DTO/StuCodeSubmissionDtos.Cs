using Tinkering.Domain.Models;

namespace Tinkering.Application.Models.DTO
{
    public class StuCodeSubmissionDto
    {
        public long CodeSubmissionId { get; set; }
        public long LessonPartCodeId { get; set; }
        public string UserId { get; set; } = string.Empty;
        public string Language { get; set; } = string.Empty;
        public string SourceCode { get; set; } = string.Empty;
        public string? Stderr { get; set; }
        public string? Stdout { get; set; }
        public string? CompileOutput { get; set; }
        public int ExitCode { get; set; }
        public int ExecutionTimeMs { get; set; }
        public int MemoryKb { get; set; }

        public bool IsSuccess { get; set; }
        public string? Judge0Token { get; set; }
        public List<TestCaseResultDto> TestCaseResults { get; set; } = new List<TestCaseResultDto>(); // Chỉ chứa testcase public (IsSample = true)
        public int TotalTestCases { get; set; } // Tổng số testcase public
        public int PassedTestCases { get; set; } // Số lượng testcase đã passed
        public DateTime? SubmittedAt { get; set; } // Thời gian submit
    }

    public class TestCaseResultDto
    {
        public long TestCaseId { get; set; }
        public int OrderIdx { get; set; }
        public bool IsPassed { get; set; }
        public bool IsPublic { get; set; }
        public string? Input { get; set; } // Chỉ hiển thị cho testcase public
        public string? ExpectedOutput { get; set; } // Chỉ hiển thị cho testcase public
        public string? ActualOutput { get; set; } // Chỉ hiển thị cho testcase public khi fail
        public string? ErrorMessage { get; set; } // Chỉ hiển thị khi fail
    }

    public class StuCodeSubmissionRequest
    {
        public long LessonPartCodeId { get; set; }
        public string Language { get; set; } = string.Empty;
        public string SourceCode { get; set; } = string.Empty;
    }
}
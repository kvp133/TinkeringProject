using Microsoft.AspNetCore.Http;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;

namespace Tinkering.Application.Interfaces
{
    public interface ICorLessonPartService
    {
        Task<ApiResponse<List<CorLessonPartDto>>> GetCorLessonPartByLessonIdAsync(long lessonId, CancellationToken cancellationToken = default);
        Task<ApiResponse<CorLessonPartResponse>> GetCorLessonPartByIdAsync(long LessonPartId, CancellationToken cancellationToken = default);
        Task<ApiResponse<StuTheoryCompletionDto>> MarkTheoryCompletionAsync(StuTheoryCompletionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<StuVideoProgressDto>> UpdateVideoProgressAsync(StuVideoProgressRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<StuQuizResultDto>> SubmitQuizAsync(StuQuizResultRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<StuCodeSubmissionDto>> SubmitCodeAsync(StuCodeSubmissionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<StuCodeSubmissionDto>> RunCodeAsync(StuCodeSubmissionRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<StuCodeSubmissionDto>>> GetCodeSubmissionHistoryAsync(long lessonPartCodeId, CancellationToken cancellationToken = default);
        Task<ApiResponse<StuQuizHistorySummaryDto>> GetQuizResultHistoryAsync(long lessonPartId, CancellationToken cancellationToken = default);
    }
}
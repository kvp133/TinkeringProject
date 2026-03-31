using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Interfaces
{
    public interface IStuCourseCertificateService
    {
        Task<ApiResponse<StuCourseCertificateResponse>> GenerateCertificateAsync(string userId, long courseId, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResult<StuCourseCertificateResponse>>> GetPagedAsync(PagedRequest request, string? userId = null, long? courseId = null, CertificateFilterRequest? filter = null, CancellationToken cancellationToken = default);
    }
}


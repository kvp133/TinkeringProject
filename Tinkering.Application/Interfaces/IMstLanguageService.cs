using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Services
{
    public interface IMstLanguageService
    {
        Task<ApiResponse<List<MstLanguageDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<List<MstLanguageDto>>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<MstLanguageDto>> GetByIdAsync(string languageCode, CancellationToken cancellationToken = default);
        Task<ApiResponse<MstLanguageDto>> CreateAsync(CreateMstLanguageRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<MstLanguageDto>> UpdateAsync(UpdateMstLanguageRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse> DeleteAsync(string languageCode, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResult<MstLanguageDto>>> GetPagedAsync(PagedRequest request, bool? flagActive = null, CancellationToken cancellationToken = default);
        Task<ApiResponse<List<MstLanguageDto>>> SyncFromJudge0Async(CancellationToken cancellationToken = default);
    }
}

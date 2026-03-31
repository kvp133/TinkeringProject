using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.MstLevel;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Services
{
    public interface IMstLevelService
    {
        Task<ApiResponse<List<MstLevelDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<List<MstLevelDto>>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<MstLevelDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<ApiResponse<MstLevelDto>> CreateAsync(CreateMstLevelRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<MstLevelDto>> UpdateAsync(UpdateMstLevelRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse> DeleteAsync(long id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResult<MstLevelDto>>> GetPagedAsync(PagedRequest request, bool? flagActive = null, CancellationToken cancellationToken = default);
    }
}



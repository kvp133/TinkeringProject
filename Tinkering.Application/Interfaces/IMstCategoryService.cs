using System.Threading;
using System.Threading.Tasks;
using System.Collections.Generic;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.MstCategory;
using Tinkering.Domain.Models.Common;

namespace Tinkering.Application.Services
{
    public interface IMstCategoryService
    {
        Task<ApiResponse<List<MstCategoryDto>>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<List<MstCategoryDto>>> GetAllActiveAsync(CancellationToken cancellationToken = default);
        Task<ApiResponse<MstCategoryDto>> GetByIdAsync(long id, CancellationToken cancellationToken = default);
        Task<ApiResponse<MstCategoryDto>> CreateAsync(CreateMstCategoryRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse<MstCategoryDto>> UpdateAsync(UpdateMstCategoryRequest request, CancellationToken cancellationToken = default);
        Task<ApiResponse> DeleteAsync(long id, CancellationToken cancellationToken = default);
        Task<ApiResponse<PagedResult<MstCategoryDto>>> GetPagedAsync(PagedRequest request, bool? flagActive = null, CancellationToken cancellationToken = default);
    }
}

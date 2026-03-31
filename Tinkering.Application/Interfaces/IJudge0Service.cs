using System.Threading;
using System.Threading.Tasks;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;

namespace Tinkering.Application.Services
{
	public interface IJudge0Service
	{
		Task<ApiResponse<Judge0BatchResponse>> SubmitBatchAsync(Judge0BatchRequest request, CancellationToken cancellationToken = default);
		Task<ApiResponse<List<Judge0Language>>> GetAllLanguagesAsync(CancellationToken cancellationToken = default);
		Task<ApiResponse<List<Judge0SubmissionResult>>> GetSubmissionsByTokensAsync(IEnumerable<string> tokens, string? fields = null, bool base64Encoded = true, CancellationToken cancellationToken = default);
	}
}



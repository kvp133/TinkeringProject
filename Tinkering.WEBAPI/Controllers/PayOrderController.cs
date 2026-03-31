using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models.Common;
using Tinkering.WEBAPI.Middleware;

namespace Tinkering.WEBAPI.Controllers
{
    [ApiController]
    [Route("api/pay-orders")]
    public class PayOrderController : ControllerBase
    {
        private readonly IPayOrderService _service;

        public PayOrderController(IPayOrderService service)
        {
            _service = service;
        }

        /// <summary>
        /// Tạo đơn hàng thanh toán mới
        /// </summary>
        /// <param name="request">Thông tin đơn hàng cần tạo</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thông tin đơn hàng đã tạo</returns>
        [HttpPost]
        [RequiredPermission("PAYORDER_CREATE")]
        public async Task<ActionResult<ApiResponse<PayOrderResponse>>> CreatePayOrder(
            [FromBody] CreatePayOrderRequest request,
            CancellationToken cancellationToken = default)
        {
            if (!ModelState.IsValid)
            {
                var errors = ModelState.Values
                    .SelectMany(v => v.Errors)
                    .Select(e => e.ErrorMessage)
                    .ToList();
                return BadRequest(ApiResponse<PayOrderResponse>.BadRequest("Validation failed", errors));
            }

            var result = await _service.CreatePayOrderAsync(request, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy thông tin đơn hàng theo ID
        /// </summary>
        /// <param name="orderId">ID của đơn hàng</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Thông tin đơn hàng</returns>
        [HttpGet("{orderId:long}")]
        [RequiredPermission("PAYORDER_VIEW")]
        public async Task<ActionResult<ApiResponse<PayOrderResponse>>> GetPayOrderById(
            long orderId,
            CancellationToken cancellationToken = default)
        {
            var result = await _service.GetPayOrderByIdAsync(orderId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }

        /// <summary>
        /// Lấy danh sách đơn hàng có phân trang
        /// </summary>
        /// <param name="pageNumber">Số trang (mặc định: 1)</param>
        /// <param name="pageSize">Số lượng items mỗi trang (mặc định: 10)</param>
        /// <param name="searchTerm">Từ khóa tìm kiếm</param>
        /// <param name="sortBy">Trường sắp xếp</param>
        /// <param name="sortDescending">Sắp xếp giảm dần (mặc định: false)</param>
        /// <param name="status">Lọc theo trạng thái đơn hàng</param>
        /// <param name="courseId">Lọc theo ID khóa học</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Danh sách đơn hàng có phân trang</returns>
        [HttpGet("paged")]
        [RequiredPermission("PAYORDER_VIEW")]
        public async Task<ActionResult<ApiResponse<PagedResult<PayOrderResponse>>>> GetPayOrders(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false,
            [FromQuery] string? status = null,
            [FromQuery] long? courseId = null,
            CancellationToken cancellationToken = default)
        {
            var request = new PagedRequest
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var result = await _service.GetPayOrdersAsync(request, status, courseId, cancellationToken);
            return StatusCode(result.StatusCode, result);
        }
    }
}

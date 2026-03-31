using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Tinkering.Constants;
using Tinkering.Application.Models.Common;
using Tinkering.Infrastructure.Models;

namespace Tinkering.WEBAPI.Middleware
{
	public class RolePermissionMiddleware
	{
		private readonly RequestDelegate _next;
		private readonly IConfiguration _configuration;
		private readonly ILogger<RolePermissionMiddleware> _logger;
		private readonly string[] _publicEndpoints;

		public RolePermissionMiddleware(
			RequestDelegate next,
			IConfiguration configuration,
			ILogger<RolePermissionMiddleware> logger)
		{
			_next = next;
			_configuration = configuration;
			_logger = logger;

			_publicEndpoints = _configuration.GetSection("PublicEndpoints").Get<string[]>() ?? new[]
			{
				"/api/auth",
				"/api/location",
				"/api/health",
				"/swagger",
				"/favicon.ico"
			};
		}

	public async Task InvokeAsync(HttpContext context)
	{
		if (_publicEndpoints.Any(endpoint => context.Request.Path.StartsWithSegments(endpoint)))
		{
			await _next(context);
			return;
		}

		var endpoint = context.GetEndpoint();
		var requiredPermission = endpoint?.Metadata.GetMetadata<RequiredPermissionAttribute>()?.PermissionId;

		if (string.IsNullOrEmpty(requiredPermission))
		{
			await _next(context);
			return;
		}

		if (context.User?.Identity == null || !context.User.Identity.IsAuthenticated)
		{
			context.Response.StatusCode = StatusCodes.Status401Unauthorized;
			await context.Response.WriteAsJsonAsync(ApiResponse.Unauthorized("Chưa được xác thực"));
			return;
		}

		try
		{
			// Check if user's roles are active
			var userRoles = context.User.Claims
				.Where(c => c.Type == ClaimTypes.Role)
				.Select(c => c.Value)
				.ToList();

			if (userRoles.Any())
			{
				var roleManager = context.RequestServices.GetRequiredService<RoleManager<ApplicationRole>>();
				var activeRoles = await roleManager.Roles
					.Where(r => userRoles.Contains(r.Name!) && r.FlagActive)
					.ToListAsync();

				if (!activeRoles.Any())
				{
					context.Response.StatusCode = StatusCodes.Status403Forbidden;
					await context.Response.WriteAsJsonAsync(ApiResponse.Forbidden("Vai trò của bạn đã bị dừng hoạt động"));
					return;
				}
			}

			var isAdmin = context.User.HasClaim(c => c.Type == JwtClaimTypes.FlagAdmin && c.Value == "1");
			if (isAdmin)
			{
				await _next(context);
				return;
			}

			var userPermissions = context.User.Claims
				.Where(c => c.Type == JwtClaimTypes.Permission)
				.Select(c => c.Value)
				.ToList();

			if (!userPermissions.Any())
			{
				context.Response.StatusCode = StatusCodes.Status403Forbidden;
				await context.Response.WriteAsJsonAsync(ApiResponse.Forbidden("Không có quyền nào được cấp"));
				return;
			}

			if (!userPermissions.Contains(requiredPermission))
			{
				context.Response.StatusCode = StatusCodes.Status403Forbidden;
				await context.Response.WriteAsJsonAsync(ApiResponse.Forbidden("Không có đủ quyền"));
				return;
			}
		}
		catch (Exception ex)
		{
			_logger.LogError(ex, "Lỗi khi kiểm tra quyền");
			context.Response.StatusCode = StatusCodes.Status500InternalServerError;
			await context.Response.WriteAsJsonAsync(ApiResponse.InternalServerError("Đã xảy ra lỗi khi kiểm tra quyền"));
			return;
		}

		// Gọi next middleware/controller - exception từ đây sẽ không bị catch
		await _next(context);
	}
	}

	[AttributeUsage(AttributeTargets.Method | AttributeTargets.Class, AllowMultiple = false)]
	public class RequiredPermissionAttribute : Attribute
	{
		public string PermissionId { get; }

		public RequiredPermissionAttribute(string permissionId)
		{
			PermissionId = permissionId;
		}
	}

	public static class RolePermissionMiddlewareExtensions
	{
		public static IApplicationBuilder UseRolePermissionMiddleware(this IApplicationBuilder builder)
		{
			return builder.UseMiddleware<RolePermissionMiddleware>();
		}
	}
}



using Microsoft.AspNetCore.Http;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;

namespace Tinkering.Application.Interfaces
{
    public interface IStuCourseEnrollmentService
    {
        Task<bool> IsUserEnrolledInCourseAsync(string userId, long courseId, CancellationToken cancellationToken = default);
        
    }
}
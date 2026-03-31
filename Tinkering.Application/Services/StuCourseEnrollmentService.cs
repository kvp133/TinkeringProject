using Microsoft.EntityFrameworkCore;
using AutoMapper;
using Tinkering.Application.Models.Common;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Interfaces;
using System.Text.Json;
using Tinkering.Utils;
using Tinkering.Domain.Models.Common;
using Microsoft.AspNetCore.Identity;
using Tinkering.Infrastructure.Models;
using System.Linq.Expressions;

namespace Tinkering.Application.Services
{
    public class StuCourseEnrollmentService : IStuCourseEnrollmentService
    {
        private readonly IBaseRepository<Stu_CourseEnrollment> _repoStuCourseEnrollment;
        private readonly IMapper _mapper;
        private readonly ICurrentUserService _currentUser;
        public StuCourseEnrollmentService(IBaseRepository<Stu_CourseEnrollment> repoStuCourseEnrollment, IMapper mapper, ICurrentUserService currentUser)
        {
            _repoStuCourseEnrollment = repoStuCourseEnrollment;
            _mapper = mapper;
            _currentUser = currentUser;
        }
        public async Task<bool> IsUserEnrolledInCourseAsync(string userId, long courseId, CancellationToken cancellationToken = default)
        {
            return await _repoStuCourseEnrollment.AnyAsync(x => x.UserId == userId && x.CourseID == courseId, cancellationToken);
        }
    }
}
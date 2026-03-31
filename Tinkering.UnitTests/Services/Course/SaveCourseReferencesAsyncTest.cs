using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Moq;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Models;
using Tinkering.UnitTests.TestUtilities;
using Xunit;

namespace Tinkering.UnitTests.Services.Course
{
    /// <summary>
    /// UT-SaveCourseReferences: Matrix-based tests for MstCourseService.SaveCourseReferencesAsync.
    /// </summary>
    public class SaveCourseReferencesAsyncTest
    {
        private const long ValidCourseId = 100L;
        private const long NonExistentCourseId = 999L;
        private const long ValidFileId = 50L;
        private const string InstructorUserId = "instructor-1";

        [Fact(DisplayName = "UTCID01 - Normal: Valid request → success(200)")]
        public async Task SaveCourseReferences_UTCID01_Success()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var sysFileRepo = mocks.SysFileRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var mapper = mocks.Mapper;
            var courseRefRepo = mocks.CourseReferenceRepo;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId,
                Status = Mst_Course.CourseStatus.Draft
            };

            var file = new Sys_File
            {
                FileId = ValidFileId,
                FileName = "test.pdf"
            };

            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = ValidFileId, Title = "Reference 1", OrderIdx = 1 }
                }
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
            sysFileRepo.Setup(r => r.GetByIdAsync(ValidFileId, It.IsAny<CancellationToken>())).ReturnsAsync(file);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });
            
            // Setup existing references (empty)
            courseRefRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Cor_CourseReference, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_CourseReference>());
            
            // Setup AddRangeAsync
            courseRefRepo.Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<Cor_CourseReference>>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            
            // Setup Query for final retrieval
            var savedRefs = new List<Cor_CourseReference>
            {
                new Cor_CourseReference
                {
                    CourseID = ValidCourseId,
                    FileId = ValidFileId,
                    Title = "Reference 1",
                    OrderIdx = 1,
                    File = file
                }
            };
            courseRefRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_CourseReference>(savedRefs));
            
            mapper.Setup(m => m.Map<List<CourseReferenceResponse>>(It.IsAny<IEnumerable<Cor_CourseReference>>()))
                .Returns(new List<CourseReferenceResponse>
                {
                    new CourseReferenceResponse { FileId = ValidFileId, Title = "Reference 1", OrderIdx = 1 }
                });

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
            result.Data.Should().NotBeNull();
        }

        [Fact(DisplayName = "UTCID02 - Abnormal: Course not found → error(400)")]
        public async Task SaveCourseReferences_UTCID02_CourseNotFound()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var sysFileRepo = mocks.SysFileRepo;

            var request = new SaveCourseReferencesRequest
            {
                CourseId = NonExistentCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = ValidFileId, Title = "Reference 1", OrderIdx = 1 }
                }
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            var file = new Sys_File { FileId = ValidFileId };
            
            repo.Setup(r => r.GetByIdAsync(NonExistentCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>((Mst_Course?)null));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });
            sysFileRepo.Setup(r => r.GetByIdAsync(ValidFileId, It.IsAny<CancellationToken>())).ReturnsAsync(file);

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Xác thực thất bại");
        }

        [Fact(DisplayName = "UTCID03 - Abnormal: Guest user → error(401)")]
        public async Task SaveCourseReferences_UTCID03_GuestUser()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId
            };

            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = ValidFileId, Title = "Reference 1", OrderIdx = 1 }
                }
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            currentUser.Setup(c => c.GetUserId()).Returns((string?)null);

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(401);
            result.Message.Should().Contain("đăng nhập");
        }

        [Fact(DisplayName = "UTCID04 - Abnormal: Empty references → error(400)")]
        public async Task SaveCourseReferences_UTCID04_EmptyReferences()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId
            };

            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>()
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Xác thực thất bại");
        }

        [Fact(DisplayName = "UTCID05 - Abnormal: Invalid fileId → error(400)")]
        public async Task SaveCourseReferences_UTCID05_InvalidFileId()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var sysFileRepo = mocks.SysFileRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId
            };

            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = 999L, Title = "Reference 1", OrderIdx = 1 }
                }
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            sysFileRepo.Setup(r => r.GetByIdAsync(999L, It.IsAny<CancellationToken>())).ReturnsAsync((Sys_File?)null);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Xác thực thất bại");
        }

        [Fact(DisplayName = "UTCID06 - Abnormal: Duplicate OrderIdx → error(400)")]
        public async Task SaveCourseReferences_UTCID06_DuplicateOrderIdx()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var sysFileRepo = mocks.SysFileRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId
            };

            var file = new Sys_File { FileId = ValidFileId };
            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = ValidFileId, Title = "Reference 1", OrderIdx = 1 },
                    new() { FileId = ValidFileId, Title = "Reference 2", OrderIdx = 1 }
                }
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            sysFileRepo.Setup(r => r.GetByIdAsync(ValidFileId, It.IsAny<CancellationToken>())).ReturnsAsync(file);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Xác thực thất bại");
        }

        [Fact(DisplayName = "UTCID07 - Boundary: Empty title → error(400)")]
        public async Task SaveCourseReferences_UTCID07_EmptyTitle()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var sysFileRepo = mocks.SysFileRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId
            };

            var file = new Sys_File { FileId = ValidFileId };
            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = ValidFileId, Title = "", OrderIdx = 1 }
                }
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.RollbackTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            sysFileRepo.Setup(r => r.GetByIdAsync(ValidFileId, It.IsAny<CancellationToken>())).ReturnsAsync(file);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(400);
            result.Message.Should().Contain("Xác thực thất bại");
        }

        [Fact(DisplayName = "UTCID08 - Normal: Course status not Draft → success(200)")]
        public async Task SaveCourseReferences_UTCID08_CourseNotDraft()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var sysFileRepo = mocks.SysFileRepo;
            var courseRefRepo = mocks.CourseReferenceRepo;
            var mapper = mocks.Mapper;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId,
                Status = Mst_Course.CourseStatus.Pending
            };

            var file = new Sys_File
            {
                FileId = ValidFileId,
                FileName = "test.pdf"
            };

            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = ValidFileId, Title = "Reference 1", OrderIdx = 1 }
                }
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
            sysFileRepo.Setup(r => r.GetByIdAsync(ValidFileId, It.IsAny<CancellationToken>())).ReturnsAsync(file);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });
            
            courseRefRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Cor_CourseReference, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_CourseReference>());
            courseRefRepo.Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<Cor_CourseReference>>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            
            var savedRefs = new List<Cor_CourseReference>
            {
                new Cor_CourseReference
                {
                    CourseID = ValidCourseId,
                    FileId = ValidFileId,
                    Title = "Reference 1",
                    OrderIdx = 1,
                    File = file
                }
            };
            courseRefRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_CourseReference>(savedRefs));
            
            mapper.Setup(m => m.Map<List<CourseReferenceResponse>>(It.IsAny<IEnumerable<Cor_CourseReference>>()))
                .Returns(new List<CourseReferenceResponse>
                {
                    new CourseReferenceResponse { FileId = ValidFileId, Title = "Reference 1", OrderIdx = 1 }
                });

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }

        [Fact(DisplayName = "UTCID09 - Exception: Database failure → error(500)")]
        public async Task SaveCourseReferences_UTCID09_DatabaseFailure()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;

            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = ValidFileId, Title = "Reference 1", OrderIdx = 1 }
                }
            };

            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>()))
                .ThrowsAsync(new Exception("Database connection lost"));

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeFalse();
            result.StatusCode.Should().Be(500);
            result.Message.Should().Contain("Lỗi");
        }

        [Fact(DisplayName = "UTCID10 - Normal: Negative OrderIdx → success(200)")]
        public async Task SaveCourseReferences_UTCID10_NegativeOrderIdx()
        {
            var mocks = CourseServiceTestHelper.Create();
            var svc = mocks.Service;
            var repo = mocks.CourseRepo;
            var sysFileRepo = mocks.SysFileRepo;
            var currentUser = mocks.CurrentUser;
            var userMgr = mocks.UserManager;
            var courseRefRepo = mocks.CourseReferenceRepo;
            var mapper = mocks.Mapper;

            var course = new Mst_Course
            {
                CourseID = ValidCourseId,
                CreateBy = InstructorUserId,
                Status = Mst_Course.CourseStatus.Draft
            };

            var file = new Sys_File { FileId = ValidFileId };
            var request = new SaveCourseReferencesRequest
            {
                CourseId = ValidCourseId,
                References = new List<CourseReferenceItem>
                {
                    new() { FileId = ValidFileId, Title = "Reference 1", OrderIdx = -1 }
                }
            };

            var user = new ApplicationUser { Id = InstructorUserId };
            repo.Setup(r => r.GetByIdAsync(ValidCourseId, It.IsAny<CancellationToken>())).Returns(Task.FromResult<Mst_Course?>(course));
            repo.Setup(r => r.BeginTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.CommitTransactionAsync(It.IsAny<CancellationToken>())).Returns(Task.CompletedTask);
            repo.Setup(r => r.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(0);
            sysFileRepo.Setup(r => r.GetByIdAsync(ValidFileId, It.IsAny<CancellationToken>())).ReturnsAsync(file);
            currentUser.Setup(c => c.GetUserId()).Returns(InstructorUserId);
            userMgr.Setup(u => u.FindByIdAsync(InstructorUserId)).ReturnsAsync(user);
            userMgr.Setup(u => u.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Instructor" });
            
            courseRefRepo.Setup(r => r.FindAsync(It.IsAny<System.Linq.Expressions.Expression<System.Func<Cor_CourseReference, bool>>>(), It.IsAny<CancellationToken>()))
                .ReturnsAsync(new List<Cor_CourseReference>());
            courseRefRepo.Setup(r => r.AddRangeAsync(It.IsAny<IEnumerable<Cor_CourseReference>>(), It.IsAny<CancellationToken>()))
                .Returns(Task.CompletedTask);
            
            var savedRefs = new List<Cor_CourseReference>
            {
                new Cor_CourseReference
                {
                    CourseID = ValidCourseId,
                    FileId = ValidFileId,
                    Title = "Reference 1",
                    OrderIdx = -1,
                    File = file
                }
            };
            courseRefRepo.Setup(r => r.Query()).Returns(new TestAsyncEnumerable<Cor_CourseReference>(savedRefs));
            
            mapper.Setup(m => m.Map<List<CourseReferenceResponse>>(It.IsAny<IEnumerable<Cor_CourseReference>>()))
                .Returns(new List<CourseReferenceResponse>
                {
                    new CourseReferenceResponse { FileId = ValidFileId, Title = "Reference 1", OrderIdx = -1 }
                });

            var result = await svc.SaveCourseReferencesAsync(request, CancellationToken.None);

            result.IsSuccess.Should().BeTrue();
            result.StatusCode.Should().Be(200);
        }
    }
}

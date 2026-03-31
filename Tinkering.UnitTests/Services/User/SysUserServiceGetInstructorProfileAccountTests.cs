using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Moq;
using Tinkering.Application.Interfaces;
using Tinkering.Application.Models.DTO;
using Tinkering.Application.Services;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using Xunit;

namespace Tinkering.UnitTests.Services.User
{
    /// <summary>
    /// UT-ViewCourseCreatorInfo: covers SysUserService.GetInstructorProfileBySlugAsync happy path and guards.
    /// </summary>
    public class SysUserServiceGetInstructorProfileAccountTests : IDisposable
    {
        private readonly ApplicationContextDB _db;

        public SysUserServiceGetInstructorProfileAccountTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationContextDB>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            _db = new ApplicationContextDB(options);
        }

        [Fact(DisplayName = "UTCID01 - Slug empty → ArgumentException")]
        public async Task GetInstructorProfile_UTCID01_SlugRequired()
        {
            var sut = CreateService();
            var act = () => sut.GetInstructorProfileBySlugAsync("   ");

            await act.Should().ThrowAsync<ArgumentException>()
                .WithMessage("*Slug không được để trống*");
        }

        [Fact(DisplayName = "UTCID02 - Instructor not found → null")]
        public async Task GetInstructorProfile_UTCID02_NotFound()
        {
            SeedActiveInstructor();
            var sut = CreateService();

            var result = await sut.GetInstructorProfileBySlugAsync("unknown-slug");

            result.Should().BeNull();
        }

        [Fact(DisplayName = "UTCID03")]
        public async Task GetInstructorProfile_UTCID03_Success()
        {
            var (user, courses) = SeedActiveInstructor();
            _db.Stu_CourseEnrollments.AddRange(new[]
            {
                new Stu_CourseEnrollment { CourseID = courses[0].CourseID, UserId = "learner-1", FlagActive = true },
                new Stu_CourseEnrollment { CourseID = courses[1].CourseID, UserId = "learner-2", FlagActive = true }
            });
            await _db.SaveChangesAsync();

            var sut = CreateService();
            var result = await sut.GetInstructorProfileBySlugAsync("mai-nguyen");

            result.Should().NotBeNull();
            result!.Name.Should().Be("Mai Nguyen");
            result.Stats.Courses.Should().Be(0);
        }

        private SysUserService CreateService()
        {
            var userStore = new Mock<IUserStore<ApplicationUser>>();
            var roleStore = new Mock<IRoleStore<ApplicationRole>>();

            var userManager = new Mock<UserManager<ApplicationUser>>(
                userStore.Object,
                null, null, null, null, null, null, null, null);

            var roleManager = new Mock<RoleManager<ApplicationRole>>(
                roleStore.Object,
                null, null, null, null);

            var fileService = new Mock<IFileService>();
            var emailService = new Mock<IEmailService>();

            return new SysUserService(userManager.Object, roleManager.Object, _db, fileService.Object, emailService.Object);
        }

        private (ApplicationUser User, List<Mst_Course> Courses) SeedActiveInstructor()
        {
            var instructorRole = new ApplicationRole { Id = "role-1", Name = "Instructor", NormalizedName = "INSTRUCTOR" };
            var instructor = new ApplicationUser
            {
                Id = "instructor-1",
                FirstName = "Mai",
                LastName = "Nguyen",
                UserName = "mainguyen",
                Email = "mai@example.com",
                Description = "Lead instructor\n10 years experience",
                FlagActive = true
            };

            _db.Roles.Add(instructorRole);
            _db.Users.Add(instructor);
            _db.UserRoles.Add(new IdentityUserRole<string> { UserId = instructor.Id, RoleId = instructorRole.Id });

            var courses = new List<Mst_Course>
            {
                new()
                {
                    CourseID = 100,
                    CourseTitle = "Advanced React",
                    Summary = "Deep dive",
                    Duration = 180,
                    ImageUrl = "https://img/adv.png",
                    Slug = "advanced-react",
                    SkillJson = "[\"React\",\"Hooks\"]",
                    Status = Mst_Course.CourseStatus.Published,
                    PublishDTime = DateTime.UtcNow,
                    CreateDTime = DateTime.UtcNow.AddDays(-2),
                    CreateBy = instructor.Id,
                    FlagActive = true,
                    Rating = 4.8
                },
                new()
                {
                    CourseID = 200,
                    CourseTitle = "Intro React",
                    Summary = "Basics",
                    Duration = 120,
                    ImageUrl = "https://img/basic.png",
                    Slug = "intro-react",
                    SkillJson = "[\"React\"]",
                    Status = Mst_Course.CourseStatus.Published,
                    PublishDTime = DateTime.UtcNow.AddDays(-1),
                    CreateDTime = DateTime.UtcNow.AddDays(-4),
                    CreateBy = instructor.Id,
                    FlagActive = true,
                    Rating = 4.5
                }
            };

            _db.Mst_Courses.AddRange(courses);
            _db.SaveChanges();

            return (instructor, courses);
        }

        public void Dispose()
        {
            _db.Dispose();
        }
    }
}


using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Tinkering.Infrastructure.Models;
using Tinkering.Domain.Models;
using PermissionType = Tinkering.Domain.Models.Vid_VideoPermission.VideoPermissionType;

namespace Tinkering.Infrastructure
{
    public class ApplicationContextDB : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public ApplicationContextDB(DbContextOptions<ApplicationContextDB> options) : base(options)
        {
        }

        // DbSet properties for location entities
        public DbSet<Mst_Province> Mst_Provinces { get; set; } = null!;
        public DbSet<Mst_Ward> Mst_Wards { get; set; } = null!;
        public DbSet<Mst_Administrative_Units> Mst_Administrative_Units { get; set; } = null!;
        public DbSet<Sys_Log> Sys_Logs { get; set; } = null!;
        public DbSet<Mst_Course> Mst_Courses { get; set; } = null!;
        public DbSet<Mst_CourseModule> Mst_CourseModules { get; set; } = null!;
        public DbSet<Mst_Lesson> Mst_Lessons { get; set; } = null!;
        public DbSet<Mst_Level> Mst_Levels { get; set; } = null!;
        public DbSet<Sys_File> Sys_Files { get; set; } = null!;
        public DbSet<Mst_Category> Mst_Categories { get; set; } = null!;
        public DbSet<Mst_Video> Videos { get; set; } = null!;
        public DbSet<Vid_VideoPermission> VideoPermissions { get; set; } = null!;
        public DbSet<Sys_Permission> Sys_Permissions { get; set; } = null!;
        public DbSet<Sys_RolePermission> Sys_RolePermissions { get; set; } = null!;
        public DbSet<Cor_LessonPart> Cor_LessonParts { get; set; } = null!;
        public DbSet<Cor_LessonPartQuiz> Cor_LessonPartQuizzes { get; set; } = null!;
        public DbSet<Cor_LessonPartQuizOption> Cor_LessonPartQuizOptions { get; set; } = null!;
        public DbSet<Cor_LessonPartTheory> Cor_LessonPartTheories { get; set; } = null!;
        public DbSet<Cor_LessonPartCode> Cor_LessonPartCodes { get; set; } = null!;
        public DbSet<Cor_LessonPartCodeTestCase> Cor_LessonPartCodeTestCases { get; set; } = null!;
        public DbSet<Cor_LessonPartVideo> Cor_LessonPartVideos { get; set; } = null!;
        public DbSet<Stu_QuizResult> Stu_QuizResults { get; set; } = null!;
        public DbSet<Stu_QuizResultOption> Stu_QuizResultOptions { get; set; } = null!;
        public DbSet<Stu_VideoProgress> Stu_VideoProgresses { get; set; } = null!;
        public DbSet<Stu_TheoryCompletion> Stu_TheoryCompletions { get; set; } = null!;
        public DbSet<Stu_CodeSubmission> Stu_CodeSubmissions { get; set; } = null!;
        public DbSet<Stu_CourseEnrollment> Stu_CourseEnrollments { get; set; } = null!;
        public DbSet<Pay_Order> Pay_Orders { get; set; } = null!;
        public DbSet<Pay_Transaction> Pay_Transactions { get; set; } = null!;
        public DbSet<Mst_Language> Mst_Languages { get; set; } = null!;
        public DbSet<Cor_CourseReference> Cor_CourseReferences { get; set; } = null!;
        public DbSet<Stu_CourseRating> Stu_CourseRatings { get; set; } = null!;
        public DbSet<Stu_CourseCertificate> Stu_CourseCertificates { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            #region // Handling name tabel default of Identity Core
            // Configure ApplicationUser IBaseModel properties
            modelBuilder.Entity<ApplicationUser>(entity =>
            {
                // Change Name Table
                entity.ToTable(name: "Sys_User");

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);
            });

            // Stu_CourseEnrollment (User-Course mapping)
            modelBuilder.Entity<Stu_CourseEnrollment>(entity =>
            {
                entity.ToTable("Stu_CourseEnrollment");
                entity.HasKey(e => e.EnrollmentId);
                entity.Property(e => e.EnrollmentId).ValueGeneratedOnAdd();

                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CourseID).IsRequired();

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Stu_CourseEnrollment_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                      .WithMany()
                      .HasForeignKey(e => e.CourseID)
                      .HasPrincipalKey(c => c.CourseID)
                      .HasConstraintName("FK_Stu_CourseEnrollment_Mst_Course")
                      .OnDelete(DeleteBehavior.Cascade);

                // Prevent duplicate enrollments
                entity.HasIndex(e => new { e.UserId, e.CourseID }).IsUnique();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CourseID);
            });

            // Stu_CourseRating (User-Course Rating)
            modelBuilder.Entity<Stu_CourseRating>(entity =>
            {
                entity.ToTable("Stu_CourseRating");
                entity.HasKey(e => e.RatingId);
                entity.Property(e => e.RatingId).ValueGeneratedOnAdd();

                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CourseID).IsRequired();
                entity.Property(e => e.Rating).IsRequired();
                entity.Property(e => e.RatingDate).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.HelpfulCount).HasDefaultValue(0);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Stu_CourseRating_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                      .WithMany()
                      .HasForeignKey(e => e.CourseID)
                      .HasPrincipalKey(c => c.CourseID)
                      .HasConstraintName("FK_Stu_CourseRating_Mst_Course")
                      .OnDelete(DeleteBehavior.Cascade);

                // Prevent duplicate ratings from same user
                entity.HasIndex(e => new { e.UserId, e.CourseID }).IsUnique();
                entity.HasIndex(e => e.CourseID);
                entity.HasIndex(e => new { e.CourseID, e.FlagActive, e.RatingDate });
                entity.HasIndex(e => new { e.CourseID, e.Rating });
            });

            // Stu_CourseCertificate (User-Course certificate)
            modelBuilder.Entity<Stu_CourseCertificate>(entity =>
            {
                entity.ToTable("Stu_CourseCertificate");
                entity.HasKey(e => e.CertificateId);
                entity.Property(e => e.CertificateId).ValueGeneratedOnAdd();

                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.CourseID).IsRequired();
                entity.Property(e => e.CertificateCode).IsRequired().HasMaxLength(64);
                entity.Property(e => e.CertificateUrl).HasMaxLength(512);
                entity.Property(e => e.IssuedDate).HasDefaultValue(DateTime.UtcNow);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => e.CertificateCode).IsUnique();
                entity.HasIndex(e => new { e.UserId, e.CourseID }).IsUnique();

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Stu_CourseCertificate_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Course)
                      .WithMany()
                      .HasForeignKey(e => e.CourseID)
                      .HasPrincipalKey(c => c.CourseID)
                      .HasConstraintName("FK_Stu_CourseCertificate_Mst_Course")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Configure ApplicationRole IBaseModel properties
            modelBuilder.Entity<ApplicationRole>(entity =>
            {
                // Change Name Table
                entity.ToTable(name: "Mst_Role");

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).IsRequired().HasDefaultValue(true);
            });

            modelBuilder.Entity<IdentityUserRole<string>>(entity =>
            {
                entity.ToTable("Sys_UserRoles");
            });

            modelBuilder.Entity<IdentityUserLogin<string>>(entity =>
            {
                entity.ToTable("Sys_UserLogins");
            });

            modelBuilder.Entity<IdentityRoleClaim<string>>(entity =>
            {
                entity.ToTable("Sys_RoleClaims");
            });

            modelBuilder.Entity<IdentityUserToken<string>>(entity =>
            {
                entity.ToTable("Sys_UserTokens");
            });

            modelBuilder.Entity<IdentityUserClaim<string>>(entity =>
            {
                entity.ToTable("Sys_UserClaims");
            });
            #endregion

            #region // Define structure database system
            // Pay_Order
            modelBuilder.Entity<Pay_Order>(entity =>
            {
                entity.ToTable("Pay_Order");
                entity.HasKey(e => e.OrderId);
                entity.Property(e => e.OrderId).ValueGeneratedOnAdd();

                entity.Property(e => e.OrderCode).IsRequired().HasMaxLength(100);
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Currency).HasMaxLength(10).HasDefaultValue("VND");
                entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("Pending");
                entity.Property(e => e.CheckoutUrl).HasMaxLength(1000);
                entity.Property(e => e.QrCodeUrl).HasMaxLength(1000);
                entity.Property(e => e.CourseTitleSnapshot).HasMaxLength(255);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => e.OrderCode).IsUnique();
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.CourseID);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Pay_Order_Sys_User")
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Course)
                      .WithMany()
                      .HasForeignKey(e => e.CourseID)
                      .HasPrincipalKey(c => c.CourseID)
                      .HasConstraintName("FK_Pay_Order_Mst_Course")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Pay_Transaction
            modelBuilder.Entity<Pay_Transaction>(entity =>
            {
                entity.ToTable("Pay_Transaction");
                entity.HasKey(e => e.TransactionId);
                entity.Property(e => e.TransactionId).ValueGeneratedOnAdd();

                entity.Property(e => e.Provider).HasMaxLength(100).HasDefaultValue("PayOS");
                entity.Property(e => e.ProviderTransactionCode).HasMaxLength(100);
                entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("Pending");
                entity.Property(e => e.Method).HasMaxLength(255);
                entity.Property(e => e.RawPayloadJson).HasMaxLength(1000);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasOne(e => e.Order)
                      .WithMany()
                      .HasForeignKey(e => e.OrderId)
                      .HasPrincipalKey(o => o.OrderId)
                      .HasConstraintName("FK_Pay_Transaction_Pay_Order")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => e.OrderId);
                entity.HasIndex(e => e.ProviderTransactionCode);
            });

            // Sys_Permission
            modelBuilder.Entity<Sys_Permission>(entity =>
            {
                entity.ToTable("Sys_Permission");
                entity.HasKey(e => e.PermissionCode);

                entity.Property(e => e.PermissionCode).HasMaxLength(200);
                entity.Property(e => e.PermissionName).IsRequired().HasMaxLength(255);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.FlagActive });
            });

            // Sys_RolePermission (junction table between Role and Permission)
            modelBuilder.Entity<Sys_RolePermission>(entity =>
            {
                entity.ToTable("Sys_RolePermission");
                entity.HasKey(e => new { e.RoleId, e.PermissionCode });

                entity.Property(e => e.RoleId).IsRequired().HasMaxLength(450); // Identity key length
                entity.Property(e => e.PermissionCode).IsRequired().HasMaxLength(200);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                // FKs
                entity.HasOne<ApplicationRole>()
                      .WithMany()
                      .HasForeignKey(e => e.RoleId)
                      .HasPrincipalKey(r => r.Id)
                      .HasConstraintName("FK_Sys_RolePermission_Sys_Role")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<Sys_Permission>()
                      .WithMany()
                      .HasForeignKey(e => e.PermissionCode)
                      .HasPrincipalKey(p => p.PermissionCode)
                      .HasConstraintName("FK_Sys_RolePermission_Sys_Permission")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.RoleId });
                entity.HasIndex(e => new { e.PermissionCode });
            });
            // Configure Sys_Log entity
            modelBuilder.Entity<Sys_Log>(entity =>
            {
                entity.ToTable("Sys_Log");
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();

                entity.Property(e => e.CorrelationId).HasMaxLength(100);
                entity.Property(e => e.UserId).HasMaxLength(100);
                entity.Property(e => e.UserName).HasMaxLength(255);
                entity.Property(e => e.Source).HasMaxLength(100);
                entity.Property(e => e.HttpMethod).HasMaxLength(20);
                entity.Property(e => e.Path).HasMaxLength(2000);
                entity.Property(e => e.QueryString).HasMaxLength(2000);
                entity.Property(e => e.StatusCode);
                entity.Property(e => e.DurationMs);
                entity.Property(e => e.Level).HasMaxLength(20);

                // Large text columns (PostgreSQL)
                entity.Property(e => e.RequestBody).HasColumnType("text");
                entity.Property(e => e.ResponseBody).HasColumnType("text");
                entity.Property(e => e.Message).HasColumnType("text");
                entity.Property(e => e.ExceptionType).HasMaxLength(500);
                entity.Property(e => e.ExceptionMessage).HasColumnType("text");
                entity.Property(e => e.ExceptionStackTrace).HasColumnType("text");

                // Audit defaults
                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50).HasDefaultValue("system");
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                // Useful indexes
                entity.HasIndex(e => new { e.CreateDTime, e.Level });
                entity.HasIndex(e => e.CorrelationId);
                entity.HasIndex(e => e.UserId);
                entity.HasIndex(e => e.Path);
            });
            // Configure Mst_Province entity
            modelBuilder.Entity<Mst_Province>(entity =>
            {
                entity.HasKey(e => e.Code);
                entity.Property(e => e.Code).HasMaxLength(255);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.NameEn).HasMaxLength(255);
                entity.Property(e => e.FullName).HasMaxLength(255);
                entity.Property(e => e.FullNameEn).HasMaxLength(255);
                entity.Property(e => e.CodeName).HasMaxLength(255);
                entity.Property(e => e.AdministrativeUnitId).IsRequired();
                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);

            });
            // Configure relationship between ApplicationUser and Mst_Province
            modelBuilder.Entity<ApplicationUser>()
                .HasOne<Mst_Province>()
                .WithMany()
                .HasForeignKey(e => e.ProvinceId)
                .HasPrincipalKey(e => e.Code)
                .HasConstraintName("FK_Sys_User_Mst_Province")
                .OnDelete(DeleteBehavior.SetNull);


            // Configure Mst_Ward entity
            modelBuilder.Entity<Mst_Ward>(entity =>
            {
                entity.HasKey(e => e.Code);
                entity.Property(e => e.Code).HasMaxLength(255);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.NameEn).HasMaxLength(255);
                entity.Property(e => e.FullName).HasMaxLength(255);
                entity.Property(e => e.FullNameEn).HasMaxLength(255);
                entity.Property(e => e.CodeName).HasMaxLength(255);
                entity.Property(e => e.ProvinceCode).HasMaxLength(255);
                entity.Property(e => e.AdministrativeUnitId).IsRequired();
                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);

                // Configure foreign key relationship with Province
                entity.HasOne<Mst_Province>()
                      .WithMany()
                      .HasForeignKey(e => e.ProvinceCode)
                      .HasConstraintName("FK_Mst_Ward_Mst_Province");
            });
            // Configure relationship between ApplicationUser and Mst_Ward
            modelBuilder.Entity<ApplicationUser>()
                .HasOne<Mst_Ward>()
                .WithMany()
                .HasForeignKey(e => e.WardId)
                .HasPrincipalKey(e => e.Code)
                .HasConstraintName("FK_Sys_User_Mst_Ward")
                .OnDelete(DeleteBehavior.SetNull);

            // Configure Mst_Administrative_Units entity
            modelBuilder.Entity<Mst_Administrative_Units>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Id).ValueGeneratedOnAdd();
                entity.Property(e => e.FullName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FullNameEn).HasMaxLength(255);
                entity.Property(e => e.ShortName).HasMaxLength(255);
                entity.Property(e => e.ShortNameEn).HasMaxLength(255);
                entity.Property(e => e.CodeName).HasMaxLength(255);
                entity.Property(e => e.CodeNameEn).HasMaxLength(255);
                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
            });


            // Configure foreign key relationships with Administrative Units
            modelBuilder.Entity<Mst_Province>()
                .HasOne<Mst_Administrative_Units>()
                .WithMany()
                .HasForeignKey(e => e.AdministrativeUnitId)
                .HasPrincipalKey(e => e.Id)
                .HasConstraintName("FK_Mst_Province_Mst_Administrative_Units")
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Mst_Ward>()
                .HasOne<Mst_Administrative_Units>()
                .WithMany()
                .HasForeignKey(e => e.AdministrativeUnitId)
                .HasPrincipalKey(e => e.Id)
                .HasConstraintName("FK_Mst_Ward_Mst_Administrative_Units")
                .OnDelete(DeleteBehavior.Restrict);


            #endregion

            #region // Define structure master data
            // Mst_Course
            modelBuilder.Entity<Mst_Course>(entity =>
            {
                entity.ToTable("Mst_Course");
                entity.HasKey(e => e.CourseID);
                entity.Property(e => e.CourseID).ValueGeneratedOnAdd();
                // Slug unique
                entity.HasIndex(e => e.Slug).IsUnique();
                entity.Property(e => e.Slug).HasMaxLength(500);
                entity.Property(e => e.CourseTitle).IsRequired().HasMaxLength(255);
                entity.Property(e => e.StockPrice).IsRequired();
                entity.Property(e => e.SalePrice).IsRequired();
                entity.Property(e => e.Summary).HasColumnType("text");
                entity.Property(e => e.Description).HasColumnType("text");
                entity.Property(e => e.Duration).HasMaxLength(100);
                entity.Property(e => e.ImageUrl).HasMaxLength(1000);
                entity.Property(e => e.SkillJson).HasColumnType("text");
                entity.Property(e => e.Hook).HasMaxLength(500);
                entity.Property(e => e.LayoutType).HasMaxLength(100);
                entity.Property(e => e.LayoutType).IsRequired(false);
                entity.Property(e => e.Rating).HasPrecision(10, 2);
                entity.Property(e => e.Rating).HasDefaultValue(0.0);
                entity.Property(e => e.TotalStudent).HasDefaultValue(0);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => e.CourseTitle);

                // Configure relationship with Mst_Category
                entity.HasOne(e => e.Category)  
                      .WithMany()
                      .HasForeignKey(e => e.CategoryID)
                      .HasPrincipalKey(e => e.CategoryID)
                      .HasConstraintName("FK_Mst_Course_Mst_Category")
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.Level)
                      .WithMany()
                      .HasForeignKey(e => e.LevelID)
                      .HasPrincipalKey(e => e.LevelID)
                      .HasConstraintName("FK_Mst_Course_Mst_Level")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Cor_CourseReference
            modelBuilder.Entity<Cor_CourseReference>(entity =>
            {
                entity.ToTable("Cor_CourseReference");
                entity.HasKey(e => e.ReferenceID);
                entity.Property(e => e.ReferenceID).ValueGeneratedOnAdd();

                entity.Property(e => e.CourseID).IsRequired();
                entity.Property(e => e.FileId).IsRequired();
                entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
                entity.Property(e => e.Description).HasMaxLength(1000);
                entity.Property(e => e.OrderIdx).HasDefaultValue(0);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => e.CourseID);
                entity.HasIndex(e => e.FileId);
                entity.HasIndex(e => new { e.CourseID, e.OrderIdx });

                // Configure relationship with Mst_Course
                entity.HasOne(e => e.Course)
                      .WithMany()
                      .HasForeignKey(e => e.CourseID)
                      .HasPrincipalKey(c => c.CourseID)
                      .HasConstraintName("FK_Cor_CourseReference_Mst_Course")
                      .OnDelete(DeleteBehavior.Cascade);

                // Configure relationship with Sys_File
                entity.HasOne(e => e.File)
                      .WithMany()
                      .HasForeignKey(e => e.FileId)
                      .HasPrincipalKey(f => f.FileId)
                      .HasConstraintName("FK_Cor_CourseReference_Sys_File")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Mst_CourseModule
            modelBuilder.Entity<Mst_CourseModule>(entity =>
            {
                entity.ToTable("Mst_CourseModule");
                entity.HasKey(e => e.CourseModuleID);
                entity.Property(e => e.CourseModuleID).ValueGeneratedOnAdd();

                entity.Property(e => e.OrderIdx).IsRequired();
                entity.Property(e => e.CourseID).IsRequired();
                entity.Property(e => e.CourseModuleTitle).IsRequired().HasMaxLength(255);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasOne<Mst_Course>()
                      .WithMany()
                      .HasForeignKey(e => e.CourseID)
                      .HasPrincipalKey(e => e.CourseID)
                      .HasConstraintName("FK_Mst_CourseModule_Mst_Course")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.CourseID });
            });

            // Mst_Lesson
            modelBuilder.Entity<Mst_Lesson>(entity =>
            {
                entity.ToTable("Mst_Lesson");
                entity.HasKey(e => e.LessonID);
                entity.Property(e => e.LessonID).ValueGeneratedOnAdd();

                entity.Property(e => e.OrderIdx).IsRequired();
                entity.Property(e => e.ModuleID).IsRequired();
                entity.Property(e => e.Description);
                entity.Property(e => e.LayoutType).IsRequired();
                entity.Property(e => e.LessonTitle).IsRequired();

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasOne<Mst_CourseModule>()
                      .WithMany()
                      .HasForeignKey(e => e.ModuleID)
                      .HasPrincipalKey(e => e.CourseModuleID)
                      .HasConstraintName("FK_Mst_Lesson_Mst_CourseModule")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasIndex(e => new { e.ModuleID });
            });

            // Cor_LessonPart
            modelBuilder.Entity<Cor_LessonPart>(entity =>
            {
                entity.ToTable("Cor_LessonPart");
                entity.HasKey(e => e.LessonPartId);
                entity.Property(e => e.LessonPartId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonId).IsRequired();
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.Status).HasDefaultValue(Cor_LessonPart.LessonPartStatus.Pending);
                entity.Property(e => e.DurationSeconds);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonId });
                entity.HasIndex(e => new { e.Type, e.FlagActive });

                entity.HasOne(e => e.Lesson)
                      .WithMany(l => l.LessonParts)
                      .HasForeignKey(e => e.LessonId)
                      .HasPrincipalKey(l => l.LessonID)
                      .HasConstraintName("FK_Cor_LessonPart_Mst_Lesson")
                      .OnDelete(DeleteBehavior.Cascade);

                // optional 1-1 to subtypes (except Quiz which is 1-many)
                entity.HasMany(e => e.Quizzes)
                      .WithOne(q => q.LessonPart)
                      .HasForeignKey(q => q.LessonPartId)
                      .HasConstraintName("FK_Cor_LessonPartQuiz_Cor_LessonPart")
                      .OnDelete(DeleteBehavior.Cascade);
                
                entity.HasOne(e => e.Theory)
                      .WithOne(t => t.LessonPart)
                      .HasForeignKey<Cor_LessonPartTheory>(t => t.LessonPartId)
                      .HasConstraintName("FK_Cor_LessonPartTheory_Cor_LessonPart")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.Codes)
                      .WithOne(c => c.LessonPart)
                      .HasForeignKey(c => c.LessonPartId)
                      .HasConstraintName("FK_Cor_LessonPartCode_Cor_LessonPart")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasMany(e => e.TestCases)
                      .WithOne(t => t.LessonPart)
                      .HasForeignKey(t => t.LessonPartId)
                      .HasConstraintName("FK_Cor_LessonPartCodeTestCase_Cor_LessonPart")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Video)
                      .WithOne(v => v.LessonPart)
                      .HasForeignKey<Cor_LessonPartVideo>(v => v.LessonPartId)
                      .HasConstraintName("FK_Cor_LessonPartVideo_Cor_LessonPart")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Cor_LessonPartQuiz
            modelBuilder.Entity<Cor_LessonPartQuiz>(entity =>
            {
                entity.ToTable("Cor_LessonPartQuiz");
                entity.HasKey(e => e.LessonPartQuizId);
                entity.Property(e => e.LessonPartQuizId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartId).IsRequired();
                entity.Property(e => e.QuestionText).IsRequired().HasColumnType("text");
                entity.Property(e => e.Explanation).HasColumnType("text");
                entity.Property(e => e.AllowMultiple).HasDefaultValue(false);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartId });

                entity.HasOne(e => e.LessonPart)
                      .WithMany(p => p.Quizzes)
                      .HasForeignKey(e => e.LessonPartId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Cor_LessonPartQuizOption
            modelBuilder.Entity<Cor_LessonPartQuizOption>(entity =>
            {
                entity.ToTable("Cor_LessonPartQuizOption");
                entity.HasKey(e => e.OptionId);
                entity.Property(e => e.OptionId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartQuizId).IsRequired();
                entity.Property(e => e.OptionText).IsRequired().HasColumnType("text");
                entity.Property(e => e.IsCorrect).HasDefaultValue(false);
                entity.Property(e => e.OrderIdx).HasDefaultValue(0);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartQuizId });

                entity.HasOne(e => e.Quiz)
                      .WithMany(q => q.Options)
                      .HasForeignKey(e => e.LessonPartQuizId)
                      .HasConstraintName("FK_Cor_LessonPartQuizOption_Cor_LessonPartQuiz")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Cor_LessonPartTheory
            modelBuilder.Entity<Cor_LessonPartTheory>(entity =>
            {
                entity.ToTable("Cor_LessonPartTheory");
                entity.HasKey(e => e.LessonPartTheoryId);
                entity.Property(e => e.LessonPartTheoryId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartId).IsRequired();
                entity.Property(e => e.Title).IsRequired().HasMaxLength(500);
                entity.Property(e => e.ContentHtml).IsRequired().HasColumnType("text");

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartId });

                entity.Property(e => e.FileId).IsRequired();
                entity.HasOne(e => e.File)
                      .WithOne(f => f.LessonPartTheory)
                      .HasForeignKey<Cor_LessonPartTheory>(e => e.FileId)
                      .HasConstraintName("FK_Cor_LessonPartTheory_Sys_File")
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(e => e.LessonPart)
                      .WithOne(p => p.Theory)
                      .HasForeignKey<Cor_LessonPartTheory>(e => e.LessonPartId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Cor_LessonPartCode
            modelBuilder.Entity<Cor_LessonPartCode>(entity =>
            {
                entity.ToTable("Cor_LessonPartCode");
                entity.HasKey(e => new { e.LessonPartCodeId, e.LanguageCode });
                entity.Property(e => e.LessonPartCodeId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartId).IsRequired();
                entity.Property(e => e.LanguageCode).IsRequired().HasMaxLength(50);
                entity.Property(e => e.StarterCode).IsRequired().HasColumnType("text");
                entity.Property(e => e.SolutionTemplate).IsRequired().HasColumnType("text");
                entity.Property(e => e.TimeLimitMs).HasDefaultValue(2000);
                entity.Property(e => e.MemoryLimitMb).HasDefaultValue(256);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartId });

                entity.HasOne(e => e.LessonPart)
                      .WithMany(p => p.Codes)
                      .HasForeignKey(e => e.LessonPartId)
                      .OnDelete(DeleteBehavior.Cascade);

                // Link language code to master language
                entity.HasOne(e => e.Language)
                      .WithMany()
                      .HasForeignKey(e => e.LanguageCode)
                      .HasPrincipalKey(l => l.LanguageCode)
                      .HasConstraintName("FK_Cor_LessonPartCode_Mst_Language")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Cor_LessonPartCodeTestCase
            modelBuilder.Entity<Cor_LessonPartCodeTestCase>(entity =>
            {
                entity.ToTable("Cor_LessonPartCodeTestCase");
                entity.HasKey(e => e.TestCaseId);
                entity.Property(e => e.TestCaseId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartId).IsRequired();
                entity.Property(e => e.Input).IsRequired().HasColumnType("text");
                entity.Property(e => e.ExpectedOutput).IsRequired().HasColumnType("text");
                entity.Property(e => e.IsSample).HasDefaultValue(false);
                entity.Property(e => e.OrderIdx).HasDefaultValue(0);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartId });

                entity.HasOne(e => e.LessonPart)
                      .WithMany(p => p.TestCases)
                      .HasForeignKey(e => e.LessonPartId)
                      .HasConstraintName("FK_Cor_LessonPartCodeTestCase_Cor_LessonPart")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Mst_Language
            modelBuilder.Entity<Mst_Language>(entity =>
            {
                entity.ToTable("Mst_Language");
                entity.HasKey(e => e.LanguageCode);
                entity.Property(e => e.LanguageCode).HasMaxLength(50);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Judge0LanguageId);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => e.LanguageCode).IsUnique();
                entity.HasIndex(e => e.Name);
            });

            // Cor_LessonPartVideo
            modelBuilder.Entity<Cor_LessonPartVideo>(entity =>
            {
                entity.ToTable("Cor_LessonPartVideo");
                entity.HasKey(e => e.LessonPartVideoId);
                entity.Property(e => e.LessonPartVideoId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartId).IsRequired();
                entity.Property(e => e.VideoId).IsRequired();
                entity.Property(e => e.AllowSeek).HasDefaultValue(true);
                entity.Property(e => e.RequireCompleteWatch).HasDefaultValue(false);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartId });
                entity.HasIndex(e => new { e.VideoId });

                entity.HasOne(e => e.LessonPart)
                      .WithOne(p => p.Video)
                      .HasForeignKey<Cor_LessonPartVideo>(e => e.LessonPartId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Video)
                      .WithMany()
                      .HasForeignKey(e => e.VideoId)
                      .HasPrincipalKey(v => v.VideoId)
                      .HasConstraintName("FK_Cor_LessonPartVideo_Mst_Video")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Stu_QuizResult
            modelBuilder.Entity<Stu_QuizResult>(entity =>
            {
                entity.ToTable("Stu_QuizResult");
                entity.HasKey(e => e.QuizResultId);
                entity.Property(e => e.QuizResultId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartQuizId).IsRequired();
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.AttemptNumber).HasDefaultValue(1);
                entity.Property(e => e.IsCorrect).HasDefaultValue(false);
                entity.Property(e => e.TotalCorrectOptions).HasDefaultValue(0);
                entity.Property(e => e.TotalSelectedOptions).HasDefaultValue(0);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartQuizId });
                entity.HasIndex(e => new { e.UserId });
                entity.HasIndex(e => new { e.LessonPartQuizId, e.UserId, e.AttemptNumber }).IsUnique();

                entity.HasOne(e => e.Quiz)
                      .WithMany()
                      .HasForeignKey(e => e.LessonPartQuizId)
                      .HasPrincipalKey(q => q.LessonPartQuizId)
                      .HasConstraintName("FK_Stu_QuizResult_Cor_LessonPartQuiz")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Stu_QuizResult_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Stu_QuizResultOption
            modelBuilder.Entity<Stu_QuizResultOption>(entity =>
            {
                entity.ToTable("Stu_QuizResultOption");
                entity.HasKey(e => e.QuizResultOptionId);
                entity.Property(e => e.QuizResultOptionId).ValueGeneratedOnAdd();

                entity.Property(e => e.QuizResultId).IsRequired();
                entity.Property(e => e.OptionId).IsRequired();
                entity.Property(e => e.IsCorrectAtSubmission).HasDefaultValue(false);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.QuizResultId });
                entity.HasIndex(e => new { e.OptionId });

                entity.HasOne(e => e.QuizResult)
                      .WithMany(r => r.SelectedOptions)
                      .HasForeignKey(e => e.QuizResultId)
                      .HasConstraintName("FK_Stu_QuizResultOption_Stu_QuizResult")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(e => e.Option)
                      .WithMany()
                      .HasForeignKey(e => e.OptionId)
                      .HasPrincipalKey(o => o.OptionId)
                      .HasConstraintName("FK_Stu_QuizResultOption_Cor_LessonPartQuizOption")
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Stu_VideoProgress
            modelBuilder.Entity<Stu_VideoProgress>(entity =>
            {
                entity.ToTable("Stu_VideoProgress");
                entity.HasKey(e => e.VideoProgressId);
                entity.Property(e => e.VideoProgressId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartVideoId).IsRequired();
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PositionSeconds).HasDefaultValue(0);
                entity.Property(e => e.DurationSeconds).HasDefaultValue(0);
                entity.Property(e => e.Completed).HasDefaultValue(false);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartVideoId });
                entity.HasIndex(e => new { e.UserId });
                entity.HasIndex(e => new { e.LessonPartVideoId, e.UserId }).IsUnique();

                entity.HasOne(e => e.LessonPartVideo)
                      .WithMany()
                      .HasForeignKey(e => e.LessonPartVideoId)
                      .HasPrincipalKey(v => v.LessonPartVideoId)
                      .HasConstraintName("FK_Stu_VideoProgress_Cor_LessonPartVideo")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Stu_VideoProgress_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Stu_TheoryCompletion
            modelBuilder.Entity<Stu_TheoryCompletion>(entity =>
            {
                entity.ToTable("Stu_TheoryCompletion");
                entity.HasKey(e => e.TheoryCompletionId);
                entity.Property(e => e.TheoryCompletionId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartTheoryId).IsRequired();
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.IsCompleted).HasDefaultValue(false);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartTheoryId });
                entity.HasIndex(e => new { e.UserId });
                entity.HasIndex(e => new { e.LessonPartTheoryId, e.UserId }).IsUnique();

                entity.HasOne(e => e.LessonPartTheory)
                      .WithMany()
                      .HasForeignKey(e => e.LessonPartTheoryId)
                      .HasPrincipalKey(t => t.LessonPartTheoryId)
                      .HasConstraintName("FK_Stu_TheoryCompletion_Cor_LessonPartTheory")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Stu_TheoryCompletion_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Stu_CodeSubmission
            modelBuilder.Entity<Stu_CodeSubmission>(entity =>
            {
                entity.ToTable("Stu_CodeSubmission");
                entity.HasKey(e => new { e.CodeSubmissionId, e.Language });
                entity.Property(e => e.CodeSubmissionId).ValueGeneratedOnAdd();

                entity.Property(e => e.LessonPartCodeId).IsRequired();
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Language).IsRequired().HasMaxLength(50);
                entity.Property(e => e.SourceCode).IsRequired().HasColumnType("text");
                entity.Property(e => e.Stderr).HasColumnType("text");
                entity.Property(e => e.Stdout).HasColumnType("text");
                entity.Property(e => e.CompileOutput).HasColumnType("text");
                entity.Property(e => e.ExitCode).HasDefaultValue(0);
                entity.Property(e => e.ExecutionTimeMs).HasDefaultValue(0);
                entity.Property(e => e.MemoryKb).HasDefaultValue(0);
                entity.Property(e => e.IsSuccess).HasDefaultValue(false);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.LessonPartCodeId });
                entity.HasIndex(e => new { e.UserId });
                entity.HasIndex(e => new { e.LessonPartCodeId, e.UserId });

                entity.HasOne(e => e.LessonPartCode)
                      .WithMany()
                      .HasForeignKey(e => new { e.LessonPartCodeId, e.Language })
                      .HasPrincipalKey(c => new { c.LessonPartCodeId, c.LanguageCode })
                      .HasConstraintName("FK_Stu_CodeSubmission_Cor_LessonPartCode")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Stu_CodeSubmission_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Mst_Level
            modelBuilder.Entity<Mst_Level>(entity =>
            {
                entity.ToTable("Mst_Level");
                entity.HasKey(e => e.LevelID);
                entity.Property(e => e.LevelID).ValueGeneratedOnAdd();

                entity.Property(e => e.LevelName).IsRequired().HasMaxLength(100);
                entity.Property(e => e.OrderIdx).HasMaxLength(50);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => e.LevelName).IsUnique();
            });

            // Sys_File
            modelBuilder.Entity<Sys_File>(entity =>
            {
                entity.ToTable("Sys_File");
                entity.HasKey(e => e.FileId);
                entity.Property(e => e.FileId).ValueGeneratedOnAdd();

                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.ContentType).IsRequired().HasMaxLength(255);
                entity.Property(e => e.SizeBytes).IsRequired();
                entity.Property(e => e.StoragePath).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.Url).HasMaxLength(1000);
                entity.Property(e => e.OwnerUserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.IsPrivate).HasDefaultValue(true);
                entity.Property(e => e.Description).HasMaxLength(1000);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.OwnerUserId, e.FlagActive });

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.OwnerUserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Sys_File_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);
            });
            // Mst_Category
            modelBuilder.Entity<Mst_Category>(entity =>
            {
                entity.ToTable("Mst_Category");
                entity.HasKey(e => e.CategoryID);
                entity.Property(e => e.CategoryID).ValueGeneratedOnAdd();

                entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(255);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => e.CategoryName).IsUnique();

                // This relationship should be configured in Mst_Course entity, not here
            });

            // Video
            modelBuilder.Entity<Mst_Video>(entity =>
            {
                entity.ToTable("Mst_Video");
                entity.HasKey(e => e.VideoId);
                entity.Property(e => e.VideoId).ValueGeneratedOnAdd();

                entity.Property(e => e.Title).IsRequired().HasMaxLength(255);
                entity.Property(e => e.Description).HasMaxLength(2000);
                entity.Property(e => e.OriginalFileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.FileName).IsRequired().HasMaxLength(255);
                entity.Property(e => e.StoragePath).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.ThumbnailPath).HasMaxLength(1000);
                entity.Property(e => e.ContentType).IsRequired().HasMaxLength(100);
                entity.Property(e => e.SizeBytes).IsRequired();
                entity.Property(e => e.DurationSeconds).HasDefaultValue(0);
                entity.Property(e => e.Width).HasDefaultValue(0);
                entity.Property(e => e.Height).HasDefaultValue(0);
                entity.Property(e => e.VideoCodec).HasMaxLength(50);
                entity.Property(e => e.AudioCodec).HasMaxLength(50);
                entity.Property(e => e.Bitrate).HasPrecision(10, 2);
                entity.Property(e => e.OwnerUserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.IsPrivate).HasDefaultValue(true);
                entity.Property(e => e.Status).HasDefaultValue(Mst_Video.VideoStatus.Processing);
                entity.Property(e => e.ProcessingError).HasMaxLength(2000);
                entity.Property(e => e.ProcessedAt);

                // Bunny.net integration fields
                entity.Property(e => e.BunnyVideoId).HasMaxLength(100);
                entity.Property(e => e.PlayerUrl).HasMaxLength(1000);
                entity.Property(e => e.EmbedUrl).HasMaxLength(1000);
                entity.Property(e => e.ThumbnailUrl).HasMaxLength(1000);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.OwnerUserId, e.FlagActive });
                entity.HasIndex(e => e.Status);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.OwnerUserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Video_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // VideoPermission
            modelBuilder.Entity<Vid_VideoPermission>(entity =>
            {
                entity.ToTable("Vid_VideoPermission");
                entity.HasKey(e => e.VideoPermissionId);
                entity.Property(e => e.VideoPermissionId).ValueGeneratedOnAdd();

                entity.Property(e => e.VideoId).IsRequired();
                entity.Property(e => e.UserId).IsRequired().HasMaxLength(100);
                entity.Property(e => e.PermissionType).IsRequired();
                entity.Property(e => e.ExpiresAt);
                entity.Property(e => e.Notes).HasMaxLength(1000);

                entity.Property(e => e.CreateBy).IsRequired().HasMaxLength(50);
                entity.Property(e => e.LogUpdBy).HasMaxLength(50);
                entity.Property(e => e.CreateDTime).HasDefaultValue(DateTime.UtcNow);
                entity.Property(e => e.FlagActive).HasDefaultValue(true);

                entity.HasIndex(e => new { e.VideoId, e.UserId, e.PermissionType });
                entity.HasIndex(e => e.ExpiresAt);

                // Relationships
                entity.HasOne(e => e.Video)
                      .WithMany(v => v.VideoPermissions)
                      .HasForeignKey(e => e.VideoId)
                      .HasConstraintName("FK_Vid_VideoPermission_Mst_Video")
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<ApplicationUser>()
                      .WithMany()
                      .HasForeignKey(e => e.UserId)
                      .HasPrincipalKey(u => u.Id)
                      .HasConstraintName("FK_Vid_VideoPermission_Sys_User")
                      .OnDelete(DeleteBehavior.Cascade);
            });

            #endregion
        }

    }
}
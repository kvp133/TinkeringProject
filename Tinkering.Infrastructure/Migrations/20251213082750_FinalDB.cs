using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace Tinkering.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FinalDB : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Mst_Administrative_Units",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FullName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FullNameEn = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ShortName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ShortNameEn = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CodeName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CodeNameEn = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Administrative_Units", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Category",
                columns: table => new
                {
                    CategoryID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CategoryName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 678, DateTimeKind.Utc).AddTicks(8890)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Category", x => x.CategoryID);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Language",
                columns: table => new
                {
                    LanguageCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Judge0LanguageId = table.Column<int>(type: "integer", nullable: true),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 671, DateTimeKind.Utc).AddTicks(5170)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Language", x => x.LanguageCode);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Level",
                columns: table => new
                {
                    LevelID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LevelName = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    OrderIdx = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 678, DateTimeKind.Utc).AddTicks(618)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Level", x => x.LevelID);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Role",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 657, DateTimeKind.Utc).AddTicks(2125)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Name = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Role", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sys_Log",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CorrelationId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    UserName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Source = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    HttpMethod = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Path = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    QueryString = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    StatusCode = table.Column<int>(type: "integer", nullable: true),
                    DurationMs = table.Column<long>(type: "bigint", nullable: true),
                    RequestBody = table.Column<string>(type: "text", nullable: true),
                    ResponseBody = table.Column<string>(type: "text", nullable: true),
                    Level = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Message = table.Column<string>(type: "text", nullable: true),
                    ExceptionType = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    ExceptionMessage = table.Column<string>(type: "text", nullable: true),
                    ExceptionStackTrace = table.Column<string>(type: "text", nullable: true),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 661, DateTimeKind.Utc).AddTicks(1350)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false, defaultValue: "system"),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_Log", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Sys_Permission",
                columns: table => new
                {
                    PermissionCode = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    PermissionName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 659, DateTimeKind.Utc).AddTicks(7724)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_Permission", x => x.PermissionCode);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Province",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    NameEn = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FullNameEn = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CodeName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    AdministrativeUnitId = table.Column<int>(type: "integer", nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Province", x => x.Code);
                    table.ForeignKey(
                        name: "FK_Mst_Province_Mst_Administrative_Units",
                        column: x => x.AdministrativeUnitId,
                        principalTable: "Mst_Administrative_Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Course",
                columns: table => new
                {
                    CourseID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Slug = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    CourseTitle = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    StockPrice = table.Column<int>(type: "integer", nullable: false),
                    SalePrice = table.Column<int>(type: "integer", nullable: false),
                    Summary = table.Column<string>(type: "text", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    Duration = table.Column<int>(type: "integer", maxLength: 100, nullable: false),
                    CategoryID = table.Column<long>(type: "bigint", nullable: false),
                    LevelID = table.Column<long>(type: "bigint", nullable: false),
                    LayoutType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    Rating = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: true, defaultValue: 0.0),
                    TotalStudent = table.Column<int>(type: "integer", nullable: true, defaultValue: 0),
                    Remark = table.Column<string>(type: "text", nullable: true),
                    PendingDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PendingBy = table.Column<string>(type: "text", nullable: true),
                    PublishDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PublishBy = table.Column<string>(type: "text", nullable: true),
                    UnpublishDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UnpublishBy = table.Column<string>(type: "text", nullable: true),
                    ApproveDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    ApproveBy = table.Column<string>(type: "text", nullable: true),
                    RejectDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RejectBy = table.Column<string>(type: "text", nullable: true),
                    ImageUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    SkillJson = table.Column<string>(type: "text", nullable: false),
                    Hook = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Status = table.Column<int>(type: "integer", nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 663, DateTimeKind.Utc).AddTicks(8154)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Course", x => x.CourseID);
                    table.ForeignKey(
                        name: "FK_Mst_Course_Mst_Category",
                        column: x => x.CategoryID,
                        principalTable: "Mst_Category",
                        principalColumn: "CategoryID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Mst_Course_Mst_Level",
                        column: x => x.LevelID,
                        principalTable: "Mst_Level",
                        principalColumn: "LevelID",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sys_RoleClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    RoleId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_RoleClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sys_RoleClaims_Mst_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Mst_Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sys_RolePermission",
                columns: table => new
                {
                    PermissionCode = table.Column<string>(type: "character varying(200)", maxLength: 200, nullable: false),
                    RoleId = table.Column<string>(type: "character varying(450)", maxLength: 450, nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 660, DateTimeKind.Utc).AddTicks(576)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_RolePermission", x => new { x.RoleId, x.PermissionCode });
                    table.ForeignKey(
                        name: "FK_Sys_RolePermission_Sys_Permission",
                        column: x => x.PermissionCode,
                        principalTable: "Sys_Permission",
                        principalColumn: "PermissionCode",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Sys_RolePermission_Sys_Role",
                        column: x => x.RoleId,
                        principalTable: "Mst_Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Ward",
                columns: table => new
                {
                    Code = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Name = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    NameEn = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FullName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FullNameEn = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    CodeName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ProvinceCode = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    AdministrativeUnitId = table.Column<int>(type: "integer", nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Ward", x => x.Code);
                    table.ForeignKey(
                        name: "FK_Mst_Ward_Mst_Administrative_Units",
                        column: x => x.AdministrativeUnitId,
                        principalTable: "Mst_Administrative_Units",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Mst_Ward_Mst_Province",
                        column: x => x.ProvinceCode,
                        principalTable: "Mst_Province",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Mst_CourseModule",
                columns: table => new
                {
                    CourseModuleID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrderIdx = table.Column<int>(type: "integer", nullable: false),
                    CourseID = table.Column<long>(type: "bigint", nullable: false),
                    CourseModuleTitle = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 665, DateTimeKind.Utc).AddTicks(1250)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_CourseModule", x => x.CourseModuleID);
                    table.ForeignKey(
                        name: "FK_Mst_CourseModule_Mst_Course",
                        column: x => x.CourseID,
                        principalTable: "Mst_Course",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sys_User",
                columns: table => new
                {
                    Id = table.Column<string>(type: "text", nullable: false),
                    FirstName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    LastName = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    WardId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    ProvinceId = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    Address = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    Sex = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: true),
                    GovID = table.Column<string>(type: "character varying(20)", maxLength: 20, nullable: true),
                    Dob = table.Column<DateOnly>(type: "date", nullable: true),
                    Description = table.Column<string>(type: "text", nullable: true),
                    AvatarUrl = table.Column<string>(type: "text", nullable: true),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 652, DateTimeKind.Utc).AddTicks(5641)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    RefreshToken = table.Column<string>(type: "text", nullable: true),
                    RefreshTokenExpiryTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EmailVerificationToken = table.Column<string>(type: "text", nullable: true),
                    EmailVerificationTokenExpiryTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    PasswordResetToken = table.Column<string>(type: "text", nullable: true),
                    PasswordResetTokenExpiryTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedUserName = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    Email = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    NormalizedEmail = table.Column<string>(type: "character varying(256)", maxLength: 256, nullable: true),
                    EmailConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    PasswordHash = table.Column<string>(type: "text", nullable: true),
                    SecurityStamp = table.Column<string>(type: "text", nullable: true),
                    ConcurrencyStamp = table.Column<string>(type: "text", nullable: true),
                    PhoneNumber = table.Column<string>(type: "text", nullable: true),
                    PhoneNumberConfirmed = table.Column<bool>(type: "boolean", nullable: false),
                    TwoFactorEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    LockoutEnd = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                    LockoutEnabled = table.Column<bool>(type: "boolean", nullable: false),
                    AccessFailedCount = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_User", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sys_User_Mst_Province",
                        column: x => x.ProvinceId,
                        principalTable: "Mst_Province",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.SetNull);
                    table.ForeignKey(
                        name: "FK_Sys_User_Mst_Ward",
                        column: x => x.WardId,
                        principalTable: "Mst_Ward",
                        principalColumn: "Code",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Lesson",
                columns: table => new
                {
                    LessonID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrderIdx = table.Column<int>(type: "integer", nullable: false),
                    ModuleID = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    LayoutType = table.Column<string>(type: "text", nullable: false),
                    LessonTitle = table.Column<string>(type: "text", nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 665, DateTimeKind.Utc).AddTicks(6741)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Lesson", x => x.LessonID);
                    table.ForeignKey(
                        name: "FK_Mst_Lesson_Mst_CourseModule",
                        column: x => x.ModuleID,
                        principalTable: "Mst_CourseModule",
                        principalColumn: "CourseModuleID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Mst_Video",
                columns: table => new
                {
                    VideoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Title = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    Description = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    StoragePath = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ThumbnailPath = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Width = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Height = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    VideoCodec = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    AudioCodec = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    Bitrate = table.Column<double>(type: "double precision", precision: 10, scale: 2, nullable: false),
                    OwnerUserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsPrivate = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    ProcessingError = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: true),
                    ProcessedAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Source = table.Column<int>(type: "integer", nullable: false),
                    BunnyVideoId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    PlayerUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    EmbedUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    ThumbnailUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 679, DateTimeKind.Utc).AddTicks(8016)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Mst_Video", x => x.VideoId);
                    table.ForeignKey(
                        name: "FK_Video_Sys_User",
                        column: x => x.OwnerUserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pay_Order",
                columns: table => new
                {
                    OrderId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrderCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    TotalAmount = table.Column<long>(type: "bigint", nullable: false),
                    Currency = table.Column<string>(type: "character varying(10)", maxLength: 10, nullable: false, defaultValue: "VND"),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Pending"),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CheckoutUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    QrCodeUrl = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    QrCodeImage = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    CourseID = table.Column<long>(type: "bigint", nullable: false),
                    CourseTitleSnapshot = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    UnitPrice = table.Column<long>(type: "bigint", nullable: false),
                    Quantity = table.Column<int>(type: "integer", nullable: false),
                    LineTotal = table.Column<long>(type: "bigint", nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 657, DateTimeKind.Utc).AddTicks(4798)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pay_Order", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Pay_Order_Mst_Course",
                        column: x => x.CourseID,
                        principalTable: "Mst_Course",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pay_Order_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Stu_CourseCertificate",
                columns: table => new
                {
                    CertificateId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CourseID = table.Column<long>(type: "bigint", nullable: false),
                    CertificateCode = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                    CertificateUrl = table.Column<string>(type: "character varying(512)", maxLength: 512, nullable: true),
                    IssuedDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 656, DateTimeKind.Utc).AddTicks(973)),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 656, DateTimeKind.Utc).AddTicks(1665)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stu_CourseCertificate", x => x.CertificateId);
                    table.ForeignKey(
                        name: "FK_Stu_CourseCertificate_Mst_Course",
                        column: x => x.CourseID,
                        principalTable: "Mst_Course",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stu_CourseCertificate_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stu_CourseEnrollment",
                columns: table => new
                {
                    EnrollmentId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CourseID = table.Column<long>(type: "bigint", nullable: false),
                    IsFavorite = table.Column<bool>(type: "boolean", nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 652, DateTimeKind.Utc).AddTicks(7514)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stu_CourseEnrollment", x => x.EnrollmentId);
                    table.ForeignKey(
                        name: "FK_Stu_CourseEnrollment_Mst_Course",
                        column: x => x.CourseID,
                        principalTable: "Mst_Course",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stu_CourseEnrollment_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stu_CourseRating",
                columns: table => new
                {
                    RatingId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    CourseID = table.Column<long>(type: "bigint", nullable: false),
                    Rating = table.Column<int>(type: "integer", nullable: false),
                    RatingDate = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 654, DateTimeKind.Utc).AddTicks(8218)),
                    HelpfulCount = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 654, DateTimeKind.Utc).AddTicks(9003)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stu_CourseRating", x => x.RatingId);
                    table.ForeignKey(
                        name: "FK_Stu_CourseRating_Mst_Course",
                        column: x => x.CourseID,
                        principalTable: "Mst_Course",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stu_CourseRating_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sys_File",
                columns: table => new
                {
                    FileId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    FileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    OriginalFileName = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    ContentType = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: false),
                    SizeBytes = table.Column<long>(type: "bigint", nullable: false),
                    StoragePath = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: false),
                    Url = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    OwnerUserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsPrivate = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 678, DateTimeKind.Utc).AddTicks(3666)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_File", x => x.FileId);
                    table.ForeignKey(
                        name: "FK_Sys_File_Sys_User",
                        column: x => x.OwnerUserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sys_UserClaims",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    UserId = table.Column<string>(type: "text", nullable: false),
                    ClaimType = table.Column<string>(type: "text", nullable: true),
                    ClaimValue = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_UserClaims", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sys_UserClaims_Sys_User_UserId",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sys_UserLogins",
                columns: table => new
                {
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    ProviderKey = table.Column<string>(type: "text", nullable: false),
                    ProviderDisplayName = table.Column<string>(type: "text", nullable: true),
                    UserId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_UserLogins", x => new { x.LoginProvider, x.ProviderKey });
                    table.ForeignKey(
                        name: "FK_Sys_UserLogins_Sys_User_UserId",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sys_UserRoles",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    RoleId = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_UserRoles", x => new { x.UserId, x.RoleId });
                    table.ForeignKey(
                        name: "FK_Sys_UserRoles_Mst_Role_RoleId",
                        column: x => x.RoleId,
                        principalTable: "Mst_Role",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Sys_UserRoles_Sys_User_UserId",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sys_UserTokens",
                columns: table => new
                {
                    UserId = table.Column<string>(type: "text", nullable: false),
                    LoginProvider = table.Column<string>(type: "text", nullable: false),
                    Name = table.Column<string>(type: "text", nullable: false),
                    Value = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sys_UserTokens", x => new { x.UserId, x.LoginProvider, x.Name });
                    table.ForeignKey(
                        name: "FK_Sys_UserTokens_Sys_User_UserId",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cor_LessonPart",
                columns: table => new
                {
                    LessonPartId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonId = table.Column<long>(type: "bigint", nullable: false),
                    OrderIdx = table.Column<int>(type: "integer", nullable: false),
                    Title = table.Column<string>(type: "text", nullable: false),
                    Type = table.Column<int>(type: "integer", nullable: false),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: true),
                    Status = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 666, DateTimeKind.Utc).AddTicks(4159)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cor_LessonPart", x => x.LessonPartId);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPart_Mst_Lesson",
                        column: x => x.LessonId,
                        principalTable: "Mst_Lesson",
                        principalColumn: "LessonID",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Vid_VideoPermission",
                columns: table => new
                {
                    VideoPermissionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    VideoId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PermissionType = table.Column<int>(type: "integer", nullable: false),
                    ExpiresAt = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Notes = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 680, DateTimeKind.Utc).AddTicks(4882)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Vid_VideoPermission", x => x.VideoPermissionId);
                    table.ForeignKey(
                        name: "FK_Vid_VideoPermission_Mst_Video",
                        column: x => x.VideoId,
                        principalTable: "Mst_Video",
                        principalColumn: "VideoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Vid_VideoPermission_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Pay_Transaction",
                columns: table => new
                {
                    TransactionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    OrderId = table.Column<long>(type: "bigint", nullable: false),
                    Provider = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false, defaultValue: "PayOS"),
                    ProviderTransactionCode = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    Amount = table.Column<long>(type: "bigint", nullable: false),
                    Status = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false, defaultValue: "Pending"),
                    Method = table.Column<string>(type: "character varying(255)", maxLength: 255, nullable: true),
                    RawPayloadJson = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 659, DateTimeKind.Utc).AddTicks(576)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pay_Transaction", x => x.TransactionId);
                    table.ForeignKey(
                        name: "FK_Pay_Transaction_Pay_Order",
                        column: x => x.OrderId,
                        principalTable: "Pay_Order",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cor_CourseReference",
                columns: table => new
                {
                    ReferenceID = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CourseID = table.Column<long>(type: "bigint", nullable: false),
                    FileId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    Description = table.Column<string>(type: "character varying(1000)", maxLength: 1000, nullable: true),
                    OrderIdx = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 664, DateTimeKind.Utc).AddTicks(7158)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cor_CourseReference", x => x.ReferenceID);
                    table.ForeignKey(
                        name: "FK_Cor_CourseReference_Mst_Course",
                        column: x => x.CourseID,
                        principalTable: "Mst_Course",
                        principalColumn: "CourseID",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cor_CourseReference_Sys_File",
                        column: x => x.FileId,
                        principalTable: "Sys_File",
                        principalColumn: "FileId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cor_LessonPartCode",
                columns: table => new
                {
                    LessonPartCodeId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LanguageCode = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LessonPartId = table.Column<long>(type: "bigint", nullable: false),
                    Description = table.Column<string>(type: "text", nullable: false),
                    StarterCode = table.Column<string>(type: "text", nullable: false),
                    SolutionTemplate = table.Column<string>(type: "text", nullable: false),
                    TimeLimitMs = table.Column<int>(type: "integer", nullable: false, defaultValue: 2000),
                    MemoryLimitMb = table.Column<int>(type: "integer", nullable: false, defaultValue: 256),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 670, DateTimeKind.Utc).AddTicks(2637)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cor_LessonPartCode", x => new { x.LessonPartCodeId, x.LanguageCode });
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartCode_Cor_LessonPart",
                        column: x => x.LessonPartId,
                        principalTable: "Cor_LessonPart",
                        principalColumn: "LessonPartId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartCode_Mst_Language",
                        column: x => x.LanguageCode,
                        principalTable: "Mst_Language",
                        principalColumn: "LanguageCode",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cor_LessonPartCodeTestCase",
                columns: table => new
                {
                    TestCaseId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonPartId = table.Column<long>(type: "bigint", nullable: false),
                    Input = table.Column<string>(type: "text", nullable: false),
                    ExpectedOutput = table.Column<string>(type: "text", nullable: false),
                    IsSample = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    OrderIdx = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 671, DateTimeKind.Utc).AddTicks(412)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cor_LessonPartCodeTestCase", x => x.TestCaseId);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartCodeTestCase_Cor_LessonPart",
                        column: x => x.LessonPartId,
                        principalTable: "Cor_LessonPart",
                        principalColumn: "LessonPartId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cor_LessonPartQuiz",
                columns: table => new
                {
                    LessonPartQuizId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonPartId = table.Column<long>(type: "bigint", nullable: false),
                    QuestionText = table.Column<string>(type: "text", nullable: false),
                    Explanation = table.Column<string>(type: "text", nullable: true),
                    AllowMultiple = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    OrderIdx = table.Column<int>(type: "integer", nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 667, DateTimeKind.Utc).AddTicks(6304)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cor_LessonPartQuiz", x => x.LessonPartQuizId);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartQuiz_Cor_LessonPart",
                        column: x => x.LessonPartId,
                        principalTable: "Cor_LessonPart",
                        principalColumn: "LessonPartId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cor_LessonPartTheory",
                columns: table => new
                {
                    LessonPartTheoryId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonPartId = table.Column<long>(type: "bigint", nullable: false),
                    Title = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                    FileId = table.Column<long>(type: "bigint", nullable: false),
                    ContentHtml = table.Column<string>(type: "text", nullable: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 668, DateTimeKind.Utc).AddTicks(92)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cor_LessonPartTheory", x => x.LessonPartTheoryId);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartTheory_Cor_LessonPart",
                        column: x => x.LessonPartId,
                        principalTable: "Cor_LessonPart",
                        principalColumn: "LessonPartId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartTheory_Sys_File",
                        column: x => x.FileId,
                        principalTable: "Sys_File",
                        principalColumn: "FileId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Cor_LessonPartVideo",
                columns: table => new
                {
                    LessonPartVideoId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonPartId = table.Column<long>(type: "bigint", nullable: false),
                    VideoId = table.Column<long>(type: "bigint", nullable: false),
                    AllowSeek = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true),
                    RequireCompleteWatch = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 671, DateTimeKind.Utc).AddTicks(9509)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cor_LessonPartVideo", x => x.LessonPartVideoId);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartVideo_Cor_LessonPart",
                        column: x => x.LessonPartId,
                        principalTable: "Cor_LessonPart",
                        principalColumn: "LessonPartId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartVideo_Mst_Video",
                        column: x => x.VideoId,
                        principalTable: "Mst_Video",
                        principalColumn: "VideoId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Stu_CodeSubmission",
                columns: table => new
                {
                    CodeSubmissionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Language = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    LessonPartCodeId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    SourceCode = table.Column<string>(type: "text", nullable: false),
                    Stderr = table.Column<string>(type: "text", nullable: true),
                    Stdout = table.Column<string>(type: "text", nullable: true),
                    CompileOutput = table.Column<string>(type: "text", nullable: true),
                    ExitCode = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    ExecutionTimeMs = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    MemoryKb = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    IsSuccess = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    Judge0Token = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: true),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 676, DateTimeKind.Utc).AddTicks(9222)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stu_CodeSubmission", x => new { x.CodeSubmissionId, x.Language });
                    table.ForeignKey(
                        name: "FK_Stu_CodeSubmission_Cor_LessonPartCode",
                        columns: x => new { x.LessonPartCodeId, x.Language },
                        principalTable: "Cor_LessonPartCode",
                        principalColumns: new[] { "LessonPartCodeId", "LanguageCode" },
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stu_CodeSubmission_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Cor_LessonPartQuizOption",
                columns: table => new
                {
                    OptionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonPartQuizId = table.Column<long>(type: "bigint", nullable: false),
                    OptionText = table.Column<string>(type: "text", nullable: false),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    OrderIdx = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 667, DateTimeKind.Utc).AddTicks(8149)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cor_LessonPartQuizOption", x => x.OptionId);
                    table.ForeignKey(
                        name: "FK_Cor_LessonPartQuizOption_Cor_LessonPartQuiz",
                        column: x => x.LessonPartQuizId,
                        principalTable: "Cor_LessonPartQuiz",
                        principalColumn: "LessonPartQuizId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stu_QuizResult",
                columns: table => new
                {
                    QuizResultId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonPartQuizId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    AttemptNumber = table.Column<int>(type: "integer", nullable: false, defaultValue: 1),
                    IsCorrect = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    TotalCorrectOptions = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    TotalSelectedOptions = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 673, DateTimeKind.Utc).AddTicks(2778)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stu_QuizResult", x => x.QuizResultId);
                    table.ForeignKey(
                        name: "FK_Stu_QuizResult_Cor_LessonPartQuiz",
                        column: x => x.LessonPartQuizId,
                        principalTable: "Cor_LessonPartQuiz",
                        principalColumn: "LessonPartQuizId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stu_QuizResult_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stu_TheoryCompletion",
                columns: table => new
                {
                    TheoryCompletionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonPartTheoryId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    IsCompleted = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 675, DateTimeKind.Utc).AddTicks(6794)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stu_TheoryCompletion", x => x.TheoryCompletionId);
                    table.ForeignKey(
                        name: "FK_Stu_TheoryCompletion_Cor_LessonPartTheory",
                        column: x => x.LessonPartTheoryId,
                        principalTable: "Cor_LessonPartTheory",
                        principalColumn: "LessonPartTheoryId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stu_TheoryCompletion_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stu_VideoProgress",
                columns: table => new
                {
                    VideoProgressId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    LessonPartVideoId = table.Column<long>(type: "bigint", nullable: false),
                    UserId = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                    PositionSeconds = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    DurationSeconds = table.Column<int>(type: "integer", nullable: false, defaultValue: 0),
                    Completed = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 674, DateTimeKind.Utc).AddTicks(7099)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stu_VideoProgress", x => x.VideoProgressId);
                    table.ForeignKey(
                        name: "FK_Stu_VideoProgress_Cor_LessonPartVideo",
                        column: x => x.LessonPartVideoId,
                        principalTable: "Cor_LessonPartVideo",
                        principalColumn: "LessonPartVideoId",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Stu_VideoProgress_Sys_User",
                        column: x => x.UserId,
                        principalTable: "Sys_User",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Stu_QuizResultOption",
                columns: table => new
                {
                    QuizResultOptionId = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    QuizResultId = table.Column<long>(type: "bigint", nullable: false),
                    OptionId = table.Column<long>(type: "bigint", nullable: false),
                    IsCorrectAtSubmission = table.Column<bool>(type: "boolean", nullable: false, defaultValue: false),
                    LogUpdDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    LogUpdBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: true),
                    CreateDTime = table.Column<DateTime>(type: "timestamp with time zone", nullable: false, defaultValue: new DateTime(2025, 12, 13, 8, 27, 49, 674, DateTimeKind.Utc).AddTicks(3123)),
                    CreateBy = table.Column<string>(type: "character varying(50)", maxLength: 50, nullable: false),
                    FlagActive = table.Column<bool>(type: "boolean", nullable: false, defaultValue: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Stu_QuizResultOption", x => x.QuizResultOptionId);
                    table.ForeignKey(
                        name: "FK_Stu_QuizResultOption_Cor_LessonPartQuizOption",
                        column: x => x.OptionId,
                        principalTable: "Cor_LessonPartQuizOption",
                        principalColumn: "OptionId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Stu_QuizResultOption_Stu_QuizResult",
                        column: x => x.QuizResultId,
                        principalTable: "Stu_QuizResult",
                        principalColumn: "QuizResultId",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Cor_CourseReference_CourseID",
                table: "Cor_CourseReference",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Cor_CourseReference_CourseID_OrderIdx",
                table: "Cor_CourseReference",
                columns: new[] { "CourseID", "OrderIdx" });

            migrationBuilder.CreateIndex(
                name: "IX_Cor_CourseReference_FileId",
                table: "Cor_CourseReference",
                column: "FileId");

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPart_LessonId",
                table: "Cor_LessonPart",
                column: "LessonId");

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPart_Type_FlagActive",
                table: "Cor_LessonPart",
                columns: new[] { "Type", "FlagActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartCode_LanguageCode",
                table: "Cor_LessonPartCode",
                column: "LanguageCode");

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartCode_LessonPartId",
                table: "Cor_LessonPartCode",
                column: "LessonPartId");

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartCodeTestCase_LessonPartId",
                table: "Cor_LessonPartCodeTestCase",
                column: "LessonPartId");

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartQuiz_LessonPartId",
                table: "Cor_LessonPartQuiz",
                column: "LessonPartId");

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartQuizOption_LessonPartQuizId",
                table: "Cor_LessonPartQuizOption",
                column: "LessonPartQuizId");

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartTheory_FileId",
                table: "Cor_LessonPartTheory",
                column: "FileId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartTheory_LessonPartId",
                table: "Cor_LessonPartTheory",
                column: "LessonPartId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartVideo_LessonPartId",
                table: "Cor_LessonPartVideo",
                column: "LessonPartId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Cor_LessonPartVideo_VideoId",
                table: "Cor_LessonPartVideo",
                column: "VideoId");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Category_CategoryName",
                table: "Mst_Category",
                column: "CategoryName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Course_CategoryID",
                table: "Mst_Course",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Course_CourseTitle",
                table: "Mst_Course",
                column: "CourseTitle");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Course_LevelID",
                table: "Mst_Course",
                column: "LevelID");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Course_Slug",
                table: "Mst_Course",
                column: "Slug",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mst_CourseModule_CourseID",
                table: "Mst_CourseModule",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Language_LanguageCode",
                table: "Mst_Language",
                column: "LanguageCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Language_Name",
                table: "Mst_Language",
                column: "Name");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Lesson_ModuleID",
                table: "Mst_Lesson",
                column: "ModuleID");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Level_LevelName",
                table: "Mst_Level",
                column: "LevelName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Province_AdministrativeUnitId",
                table: "Mst_Province",
                column: "AdministrativeUnitId");

            migrationBuilder.CreateIndex(
                name: "RoleNameIndex",
                table: "Mst_Role",
                column: "NormalizedName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Video_OwnerUserId_FlagActive",
                table: "Mst_Video",
                columns: new[] { "OwnerUserId", "FlagActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Video_Status",
                table: "Mst_Video",
                column: "Status");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Ward_AdministrativeUnitId",
                table: "Mst_Ward",
                column: "AdministrativeUnitId");

            migrationBuilder.CreateIndex(
                name: "IX_Mst_Ward_ProvinceCode",
                table: "Mst_Ward",
                column: "ProvinceCode");

            migrationBuilder.CreateIndex(
                name: "IX_Pay_Order_CourseID",
                table: "Pay_Order",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Pay_Order_OrderCode",
                table: "Pay_Order",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pay_Order_UserId",
                table: "Pay_Order",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Pay_Transaction_OrderId",
                table: "Pay_Transaction",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_Pay_Transaction_ProviderTransactionCode",
                table: "Pay_Transaction",
                column: "ProviderTransactionCode");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CodeSubmission_LessonPartCodeId",
                table: "Stu_CodeSubmission",
                column: "LessonPartCodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CodeSubmission_LessonPartCodeId_Language",
                table: "Stu_CodeSubmission",
                columns: new[] { "LessonPartCodeId", "Language" });

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CodeSubmission_LessonPartCodeId_UserId",
                table: "Stu_CodeSubmission",
                columns: new[] { "LessonPartCodeId", "UserId" });

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CodeSubmission_UserId",
                table: "Stu_CodeSubmission",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseCertificate_CertificateCode",
                table: "Stu_CourseCertificate",
                column: "CertificateCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseCertificate_CourseID",
                table: "Stu_CourseCertificate",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseCertificate_UserId_CourseID",
                table: "Stu_CourseCertificate",
                columns: new[] { "UserId", "CourseID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseEnrollment_CourseID",
                table: "Stu_CourseEnrollment",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseEnrollment_UserId",
                table: "Stu_CourseEnrollment",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseEnrollment_UserId_CourseID",
                table: "Stu_CourseEnrollment",
                columns: new[] { "UserId", "CourseID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseRating_CourseID",
                table: "Stu_CourseRating",
                column: "CourseID");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseRating_CourseID_FlagActive_RatingDate",
                table: "Stu_CourseRating",
                columns: new[] { "CourseID", "FlagActive", "RatingDate" });

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseRating_CourseID_Rating",
                table: "Stu_CourseRating",
                columns: new[] { "CourseID", "Rating" });

            migrationBuilder.CreateIndex(
                name: "IX_Stu_CourseRating_UserId_CourseID",
                table: "Stu_CourseRating",
                columns: new[] { "UserId", "CourseID" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stu_QuizResult_LessonPartQuizId",
                table: "Stu_QuizResult",
                column: "LessonPartQuizId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_QuizResult_LessonPartQuizId_UserId_AttemptNumber",
                table: "Stu_QuizResult",
                columns: new[] { "LessonPartQuizId", "UserId", "AttemptNumber" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stu_QuizResult_UserId",
                table: "Stu_QuizResult",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_QuizResultOption_OptionId",
                table: "Stu_QuizResultOption",
                column: "OptionId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_QuizResultOption_QuizResultId",
                table: "Stu_QuizResultOption",
                column: "QuizResultId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_TheoryCompletion_LessonPartTheoryId",
                table: "Stu_TheoryCompletion",
                column: "LessonPartTheoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_TheoryCompletion_LessonPartTheoryId_UserId",
                table: "Stu_TheoryCompletion",
                columns: new[] { "LessonPartTheoryId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stu_TheoryCompletion_UserId",
                table: "Stu_TheoryCompletion",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_VideoProgress_LessonPartVideoId",
                table: "Stu_VideoProgress",
                column: "LessonPartVideoId");

            migrationBuilder.CreateIndex(
                name: "IX_Stu_VideoProgress_LessonPartVideoId_UserId",
                table: "Stu_VideoProgress",
                columns: new[] { "LessonPartVideoId", "UserId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Stu_VideoProgress_UserId",
                table: "Stu_VideoProgress",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_File_OwnerUserId_FlagActive",
                table: "Sys_File",
                columns: new[] { "OwnerUserId", "FlagActive" });

            migrationBuilder.CreateIndex(
                name: "IX_Sys_Log_CorrelationId",
                table: "Sys_Log",
                column: "CorrelationId");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_Log_CreateDTime_Level",
                table: "Sys_Log",
                columns: new[] { "CreateDTime", "Level" });

            migrationBuilder.CreateIndex(
                name: "IX_Sys_Log_Path",
                table: "Sys_Log",
                column: "Path");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_Log_UserId",
                table: "Sys_Log",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_Permission_FlagActive",
                table: "Sys_Permission",
                column: "FlagActive");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_RoleClaims_RoleId",
                table: "Sys_RoleClaims",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_RolePermission_PermissionCode",
                table: "Sys_RolePermission",
                column: "PermissionCode");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_RolePermission_RoleId",
                table: "Sys_RolePermission",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "EmailIndex",
                table: "Sys_User",
                column: "NormalizedEmail");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_User_ProvinceId",
                table: "Sys_User",
                column: "ProvinceId");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_User_WardId",
                table: "Sys_User",
                column: "WardId");

            migrationBuilder.CreateIndex(
                name: "UserNameIndex",
                table: "Sys_User",
                column: "NormalizedUserName",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Sys_UserClaims_UserId",
                table: "Sys_UserClaims",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_UserLogins_UserId",
                table: "Sys_UserLogins",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Sys_UserRoles_RoleId",
                table: "Sys_UserRoles",
                column: "RoleId");

            migrationBuilder.CreateIndex(
                name: "IX_Vid_VideoPermission_ExpiresAt",
                table: "Vid_VideoPermission",
                column: "ExpiresAt");

            migrationBuilder.CreateIndex(
                name: "IX_Vid_VideoPermission_UserId",
                table: "Vid_VideoPermission",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Vid_VideoPermission_VideoId_UserId_PermissionType",
                table: "Vid_VideoPermission",
                columns: new[] { "VideoId", "UserId", "PermissionType" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Cor_CourseReference");

            migrationBuilder.DropTable(
                name: "Cor_LessonPartCodeTestCase");

            migrationBuilder.DropTable(
                name: "Pay_Transaction");

            migrationBuilder.DropTable(
                name: "Stu_CodeSubmission");

            migrationBuilder.DropTable(
                name: "Stu_CourseCertificate");

            migrationBuilder.DropTable(
                name: "Stu_CourseEnrollment");

            migrationBuilder.DropTable(
                name: "Stu_CourseRating");

            migrationBuilder.DropTable(
                name: "Stu_QuizResultOption");

            migrationBuilder.DropTable(
                name: "Stu_TheoryCompletion");

            migrationBuilder.DropTable(
                name: "Stu_VideoProgress");

            migrationBuilder.DropTable(
                name: "Sys_Log");

            migrationBuilder.DropTable(
                name: "Sys_RoleClaims");

            migrationBuilder.DropTable(
                name: "Sys_RolePermission");

            migrationBuilder.DropTable(
                name: "Sys_UserClaims");

            migrationBuilder.DropTable(
                name: "Sys_UserLogins");

            migrationBuilder.DropTable(
                name: "Sys_UserRoles");

            migrationBuilder.DropTable(
                name: "Sys_UserTokens");

            migrationBuilder.DropTable(
                name: "Vid_VideoPermission");

            migrationBuilder.DropTable(
                name: "Pay_Order");

            migrationBuilder.DropTable(
                name: "Cor_LessonPartCode");

            migrationBuilder.DropTable(
                name: "Cor_LessonPartQuizOption");

            migrationBuilder.DropTable(
                name: "Stu_QuizResult");

            migrationBuilder.DropTable(
                name: "Cor_LessonPartTheory");

            migrationBuilder.DropTable(
                name: "Cor_LessonPartVideo");

            migrationBuilder.DropTable(
                name: "Sys_Permission");

            migrationBuilder.DropTable(
                name: "Mst_Role");

            migrationBuilder.DropTable(
                name: "Mst_Language");

            migrationBuilder.DropTable(
                name: "Cor_LessonPartQuiz");

            migrationBuilder.DropTable(
                name: "Sys_File");

            migrationBuilder.DropTable(
                name: "Mst_Video");

            migrationBuilder.DropTable(
                name: "Cor_LessonPart");

            migrationBuilder.DropTable(
                name: "Sys_User");

            migrationBuilder.DropTable(
                name: "Mst_Lesson");

            migrationBuilder.DropTable(
                name: "Mst_Ward");

            migrationBuilder.DropTable(
                name: "Mst_CourseModule");

            migrationBuilder.DropTable(
                name: "Mst_Province");

            migrationBuilder.DropTable(
                name: "Mst_Course");

            migrationBuilder.DropTable(
                name: "Mst_Administrative_Units");

            migrationBuilder.DropTable(
                name: "Mst_Category");

            migrationBuilder.DropTable(
                name: "Mst_Level");
        }
    }
}

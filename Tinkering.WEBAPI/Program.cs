
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Tinkering.Application.Services;
using Tinkering.Infrastructure;
using Tinkering.Infrastructure.Models;
using Tinkering.WEBAPI.Data;
using Tinkering.WEBAPI.Middleware;
using Tinkering.Domain.Models.Email;
using System.Text;
using Tinkering.Domain.Models;
using Tinkering.Infrastructure.Repositories;
using Microsoft.OpenApi.Models;
using System.Reflection;
using AutoMapper;
using Microsoft.Extensions.FileProviders;
using Tinkering.WEBAPI.Services;
using Microsoft.AspNetCore.Mvc;
using Tinkering.Application.Models.Common;
using Tinkering.Application.Interfaces;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace Tinkering.WEBAPI
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllers();
            
            // Configure multipart form limits for large video uploads
            var uploadLimits = builder.Configuration.GetSection("UploadLimits");
            var maxFileSize = uploadLimits.GetValue<long>("MaxFileSize", 10737418240); // Default 10GB
            
            builder.Services.Configure<FormOptions>(options =>
            {
                options.MultipartBodyLengthLimit = maxFileSize;
                options.ValueLengthLimit = int.MaxValue;
                options.ValueCountLimit = int.MaxValue;
                options.KeyLengthLimit = int.MaxValue;
            });
            
            // Configure Kestrel server limits for large requests
            var maxRequestBodySize = uploadLimits.GetValue<long>("MaxRequestBodySize", 10737418240); // Default 10GB
            builder.Services.Configure<KestrelServerOptions>(options =>
            {
                options.Limits.MaxRequestBodySize = maxRequestBodySize;
            });
            
            // AutoMapper
            builder.Services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());
            builder.Services.AddHttpContextAccessor();
            

            // Configure CORS
            builder.Services.AddCors(options =>
            {
                options.AddPolicy("AllowFrontendApp", policy =>
                {
                    policy
                        .WithOrigins("https://tinkering.vn", "http://localhost:3000", "https://localhost:3000", "http://127.0.0.1:5500")
                        .AllowAnyHeader()
                        .AllowAnyMethod()
                        .AllowCredentials();                     
                });
            });

            // Add Entity Framework DbContext
            var connectionString = Environment.GetEnvironmentVariable("ConnectionStrings__SEP490G36") 
                ?? builder.Configuration.GetConnectionString("SEP490G36");
            builder.Services.AddDbContext<ApplicationContextDB>(options =>
                options.UseNpgsql(connectionString));

            // Add Identity services
            builder.Services.AddIdentity<ApplicationUser, ApplicationRole>(options =>
            {
                // Password settings
                options.Password.RequireDigit = true;
                options.Password.RequireLowercase = true;
                options.Password.RequireNonAlphanumeric = false;
                options.Password.RequireUppercase = true;
                options.Password.RequiredLength = 6;
                options.Password.RequiredUniqueChars = 1;
 

                // Lockout settings
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;

                // User settings
                options.User.AllowedUserNameCharacters = "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
                options.User.RequireUniqueEmail = false ; // Không yêu cầu email phải có
            })
            .AddEntityFrameworkStores<ApplicationContextDB>()
            .AddDefaultTokenProviders();

            // Add JWT Authentication
            var jwtSettings = builder.Configuration.GetSection("Jwt");
            var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyThatIsAtLeast32CharactersLong!";
            var issuer = jwtSettings["Issuer"] ?? "Tinkering";
            var audience = jwtSettings["Audience"] ?? "Tinkering.Users";

            builder.Services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = issuer,
                    ValidAudience = audience,
                    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey)),
                    ClockSkew = TimeSpan.Zero
                };
                options.Events = new JwtBearerEvents
                {
                    OnChallenge = async context =>
                    {
                        context.HandleResponse();
                        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                        await context.Response.WriteAsJsonAsync(ApiResponse.Unauthorized("Unauthorized"));
                    },
                    OnForbidden = async context =>
                    {
                        context.Response.StatusCode = StatusCodes.Status403Forbidden;
                        await context.Response.WriteAsJsonAsync(ApiResponse.Forbidden("Forbidden"));
                    },
                    // SignalR authentication: nhận token từ query string hoặc header
                    OnMessageReceived = context =>
                    {
                        var accessToken = context.Request.Query["access_token"];
                        var path = context.HttpContext.Request.Path;
                        
                        // Nếu request đến SignalR hub
                        if (!string.IsNullOrEmpty(accessToken) && path.StartsWithSegments("/hubs"))
                        {
                            context.Token = accessToken;
                        }
                        return Task.CompletedTask;
                    }
                };
            });

            builder.Services.AddAuthorization();

            // ApiBehavior: return ApiResponse for model validation errors
            builder.Services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errors = context.ModelState
                        .Where(kvp => kvp.Value != null)
                        .SelectMany(kvp => kvp.Value!.Errors)
                        .Select(e => string.IsNullOrWhiteSpace(e.ErrorMessage) ? e.Exception?.Message ?? "Validation error" : e.ErrorMessage)
                        .ToList();

                    var response = ApiResponse.BadRequest("Validation failed", errors);
                    return new BadRequestObjectResult(response);
                };
            });

            // HttpClient
            builder.Services.AddHttpClient();

            // SMTP options
            builder.Services.Configure<SmtpOptions>(builder.Configuration.GetSection("Smtp"));
            builder.Services.AddScoped<IEmailService, SmtpEmailService>();

            // Custom services
            builder.Services.AddScoped<IJwtService, JwtService>();
            builder.Services.AddScoped<IAuthService, AuthService>();
            builder.Services.AddScoped<IClaimsService, ClaimsService>();
            builder.Services.AddScoped<IFileService, FileService>();
            builder.Services.AddScoped<IVideoService, VideoService>();
            builder.Services.AddScoped<IBunnyService, BunnyService>();
            builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
            builder.Services.AddScoped<ISysUserService, SysUserService>();
            builder.Services.AddScoped<IJudge0Service, Judge0Service>();
            builder.Services.AddScoped<IPayOSService, PayOSService>();
            
            // Elasticsearch services
            builder.Services.AddSingleton<IElasticQueueService, ElasticQueueService>();
            builder.Services.AddScoped<IElasticService, ElasticService>();
            builder.Services.AddHostedService<ElasticIndexBackgroundService>();

            // Repository services
            builder.Services.AddScoped<Tinkering.Infrastructure.Repositories.IVideoRepository, Tinkering.Infrastructure.Repositories.VideoRepository>();
            builder.Services.AddScoped<Tinkering.Infrastructure.Repositories.IVideoPermissionRepository, Tinkering.Infrastructure.Repositories.VideoPermissionRepository>();

            // Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
            // Configure Swagger/OpenAPI
            builder.Services.AddEndpointsApiExplorer();
            builder.Services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "Tinkering API",
                    Version = "v1",
                    Description = "API for Tinkering System Bản Mới Nhất 1108",
                    Contact = new OpenApiContact
                    {
                        Name = "Your Name",
                        Email = "your.email@example.com"
                    }
                });

                // Include XML comments
                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }

                // Add JWT Authentication to Swagger
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\"",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
                });

                // Add Timezone header to Swagger
                c.AddSecurityDefinition("Timezone", new OpenApiSecurityScheme
                {
                    Description = "User timezone for converting UTC datetime to local time. Supports: 1) Timezone ID (e.g., \"Asia/Ho_Chi_Minh\", \"SE Asia Standard Time\"), 2) UTC offset (e.g., \"+7\", \"-7\", \"+07:00\", \"-07:00\", \"+7:30\"). If not provided, datetime will be returned in UTC.",
                    Name = "Timezone",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "ApiKeyScheme"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    },
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Timezone"
                            }
                        },
                        Array.Empty<string>()
                    }
                });

                c.CustomSchemaIds(type => type.FullName);

            });


            // Register services and Register repositories here
            builder.Services.AddScoped<IMstLevelService, MstLevelService>();
            builder.Services.AddScoped<IBaseRepository<Mst_Level>, MstLevelRepository>();
            builder.Services.AddScoped<IBaseRepository<ApplicationUser>, SysUserRepository>();
            builder.Services.AddScoped<ISysUserService, SysUserService>();
            builder.Services.AddScoped<IMstCourseService, MstCourseService>();
            builder.Services.AddScoped<IMstCourseRepository, MstCourseRepository>();
            builder.Services.AddScoped<ILocationRepository, LocationRepository>();
            builder.Services.AddScoped<ILocationService, LocationService>();
            builder.Services.AddScoped<IMstCategoryService, MstCategoryService>();
            builder.Services.AddScoped<IBaseRepository<Mst_Category>, MstCategoryRepository>();
            builder.Services.AddScoped<IMstLanguageService, MstLanguageService>();
            builder.Services.AddScoped<IBaseRepository<Mst_Language>, MstLanguageRepository>();
            builder.Services.AddScoped<MstLanguageRepository>();

            // Additional repositories for MstCourseService
            builder.Services.AddScoped<IBaseRepository<Mst_CourseModule>, MstCourseModuleRepository>();
            builder.Services.AddScoped<IBaseRepository<Mst_Lesson>, MstLessonRepository>();
            builder.Services.AddScoped<IBaseRepository<Cor_LessonPart>, CorLessonPartRepository>();
            builder.Services.AddScoped<IBaseRepository<Cor_LessonPartVideo>, CorLessonPartVideoRepository>();
            builder.Services.AddScoped<IBaseRepository<Cor_LessonPartTheory>, CorLessonPartTheoryRepository>();
            builder.Services.AddScoped<IBaseRepository<Cor_LessonPartCode>, CorLessonPartCodeRepository>();
            builder.Services.AddScoped<IBaseRepository<Cor_LessonPartCodeTestCase>, CorLessonPartCodeTestCaseRepository>();
            builder.Services.AddScoped<IBaseRepository<Cor_LessonPartQuiz>, CorLessonPartQuizRepository>();
            builder.Services.AddScoped<IBaseRepository<Cor_LessonPartQuizOption>, CorLessonPartQuizOptionRepository>();
            builder.Services.AddScoped<IBaseRepository<Cor_CourseReference>, CorCourseReferenceRepository>();
            builder.Services.AddScoped<IBaseRepository<Sys_File>, SysFileRepository>();
            builder.Services.AddScoped<IBaseRepository<Mst_Video>, MstVideoRepository>();
            builder.Services.AddScoped<IBaseRepository<Sys_Permission>, PermissionRepository>();
            builder.Services.AddScoped<IPermissionService, PermissionService>();
            builder.Services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
            builder.Services.AddScoped<IRoleService, RoleService>();

            // PayOrder services and repositories
            builder.Services.AddScoped<IPayOrderService, PayOrderService>();
            builder.Services.AddScoped<IBaseRepository<Pay_Order>, PayOrderRepository>();
            builder.Services.AddScoped<IBaseRepository<Pay_Transaction>, PayTransactionRepository>();
            builder.Services.AddScoped<IBaseRepository<Stu_CourseEnrollment>, StuCourseEnrollmentRepository>();
            builder.Services.AddScoped<Tinkering.Application.Interfaces.IPayOrderNotificationService, PayOrderNotificationService>();

            // Student repositories
            builder.Services.AddScoped<IBaseRepository<Stu_CodeSubmission>, StuCodeSubmissionRepository>();
            builder.Services.AddScoped<IBaseRepository<Stu_QuizResult>, StuQuizResultRepository>();
            builder.Services.AddScoped<IBaseRepository<Stu_QuizResultOption>, StuQuizResultOptionRepository>();
            builder.Services.AddScoped<IBaseRepository<Stu_TheoryCompletion>, StuTheoryCompletionRepository>();
            builder.Services.AddScoped<IBaseRepository<Stu_VideoProgress>, StuVideoProgressRepository>();

            // Student services
            builder.Services.AddScoped<IStuCourseEnrollmentService, StuCourseEnrollmentService>();
            builder.Services.AddScoped<IStuCourseRatingService, StuCourseRatingService>();
            builder.Services.AddScoped<IStuCourseCertificateService, StuCourseCertificateService>();
            builder.Services.AddScoped<IBaseRepository<Stu_CourseCertificate>, StuCourseCertificateRepository>();

            // Report service
            builder.Services.AddScoped<IReportService, ReportService>();
            builder.Services.AddScoped<IBaseRepository<Stu_CourseRating>, StuCourseRatingRepository>();
            builder.Services.AddScoped<ICorLessonPartService, CorLessonPartService>();

            // Active User Service (Singleton để share state giữa các requests)
            builder.Services.AddSingleton<Tinkering.Application.Interfaces.IActiveUserService, Tinkering.Application.Services.ActiveUserService>();

            // Add SignalR with JWT authentication
            builder.Services.AddSignalR(options =>
            {
                options.EnableDetailedErrors = true;
                options.MaximumReceiveMessageSize = 102400; // 100 KB
            });

            var app = builder.Build();

            // Ensure public uploads directory exists
            var uploadsRoot = Path.Combine(app.Environment.ContentRootPath, "uploads");
            if (!Directory.Exists(uploadsRoot))
            {
                Directory.CreateDirectory(uploadsRoot);
            }
            // Ensure private uploads directory exists (not exposed)
            var privateUploadsRoot = Path.Combine(app.Environment.ContentRootPath, "private_uploads");
            if (!Directory.Exists(privateUploadsRoot))
            {
                Directory.CreateDirectory(privateUploadsRoot);
            }

            // Seed data
            await SeedData.SeedAsync(app.Services);
            app.UseCors("AllowFrontendApp");

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI();
            }

            app.UseHttpsRedirection();

            // Serve public files under /uploads
            app.UseStaticFiles(new StaticFileOptions
            {
                FileProvider = new PhysicalFileProvider(uploadsRoot),
                RequestPath = "/uploads",
                ServeUnknownFileTypes = true
            });

            app.UseMiddleware<RequestLoggingMiddleware>();
            app.UseMiddleware<TimezoneConversionMiddleware>();

            app.UseAuthentication();
            app.UseAuthorization();
            app.UseRolePermissionMiddleware();

            app.MapControllers();

            // Map SignalR hubs
            app.MapHub<Hubs.PayOrderHub>("/hubs/payorder");
            app.MapHub<Hubs.ActiveUserHub>("/hubs/activeuser");

            app.Run();
        }
    }

    
}

# Tinkering - Backend API

**Hệ thống E-Learning Platform với tích hợp AI và Real-time Communication**

## 📋 Mục lục

- [Giới thiệu](#giới-thiệu)
- [Kiến trúc hệ thống](#kiến-trúc-hệ-thống)
- [Công nghệ sử dụng](#công-nghệ-sử-dụng)
- [Tính năng chính](#tính-năng-chính)
- [Cấu trúc thư mục](#cấu-trúc-thư-mục)
- [Cài đặt và chạy](#cài-đặt-và-chạy)
- [Cấu hình](#cấu-hình)
- [Database Migration](#database-migration)
- [API Documentation](#api-documentation)
- [Testing](#testing)

---

## 🎯 Giới thiệu

**Tinkering Backend API** là hệ thống backend cho nền tảng học trực tuyến (E-Learning), được xây dựng theo kiến trúc Clean Architecture với .NET 8. Hệ thống cung cấp đầy đủ các tính năng cho một nền tảng học tập hiện đại bao gồm:

- 🔐 Xác thực & phân quyền chi tiết (JWT, Claims-based, Role & Permission)
- 🔍 Tìm kiếm full-text với Elasticsearch (hỗ trợ tiếng Việt không dấu)
- 🎥 Xử lý và streaming video với Bunny.net CDN
- 💳 Tích hợp thanh toán PayOS
- 💻 Thực thi code trực tuyến với Judge0
- 🔔 Real-time notifications qua SignalR
- 📧 Email automation
- 📊 Báo cáo và analytics
- 🤖 Gợi ý khóa học dựa trên hành vi người dùng (AI-based)

---

## 🏗️ Kiến trúc hệ thống

Dự án tuân theo **Clean Architecture** với sự phân tách rõ ràng giữa các layer:

```
┌─────────────────────────────────────────────────┐
│          Presentation Layer (WEBAPI)            │
│   Controllers, Middleware, SignalR Hubs         │
└─────────────────┬───────────────────────────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│          Application Layer                       │
│   Services, Interfaces, DTOs, Mappings          │
└─────────────────┬───────────────────────────────┘
                  │
        ┌─────────┴─────────┐
        │                   │
┌───────▼────────┐  ┌──────▼───────────────────────┐
│  Domain Layer  │  │  Infrastructure Layer        │
│  Entities      │  │  EF Core, Repositories       │
│  Models        │  │  Database Context            │
└────────────────┘  └──────────────────────────────┘
        │                   │
        └─────────┬─────────┘
                  │
┌─────────────────▼───────────────────────────────┐
│          Cross-cutting Concerns                  │
│   Constants, Utils                               │
└──────────────────────────────────────────────────┘
```

### Luồng phụ thuộc

```
WEBAPI → Application → Domain
              ↓
        Infrastructure
              ↓
        Database (PostgreSQL)
```

---

## 🛠️ Công nghệ sử dụng

### Core Technologies
- **.NET 8** - Framework chính
- **ASP.NET Core Web API** - RESTful API
- **Entity Framework Core** - ORM
- **PostgreSQL** - Database chính
- **C# 12** - Ngôn ngữ lập trình

### Authentication & Authorization
- **JWT (JSON Web Tokens)** - Xác thực
- **Claims-based Authorization** - Phân quyền
- **Google OAuth 2.0** - Đăng nhập bằng Google
- **Custom Role & Permission System** - Hệ thống phân quyền chi tiết

### Search & Analytics
- **Elasticsearch 8.x** - Full-text search
- **NEST** - Elasticsearch client cho .NET
- **Custom Vietnamese Analyzer** - Tìm kiếm tiếng Việt không phân biệt dấu

### Real-time Communication
- **SignalR** - WebSocket cho real-time updates
- **ActiveUserHub** - Theo dõi người dùng online
- **PayOrderHub** - Thông báo thanh toán real-time

### External Services Integration
- **Bunny.net** - Video hosting & CDN
- **PayOS** - Payment gateway
- **Judge0** - Code execution engine
- **MailerSend** - Email service (SMTP)

### Other Libraries
- **AutoMapper** - Object-to-object mapping
- **Swagger/OpenAPI** - API documentation
- **Docker** - Containerization
- **xUnit** - Unit testing
- **Coverlet** - Code coverage

---

## ✨ Tính năng chính

### 1. Authentication & Authorization Module
- ✅ Đăng ký/Đăng nhập với Email & Password
- ✅ Đăng nhập với Google OAuth
- ✅ Xác thực email qua token
- ✅ Quên mật khẩu & reset password
- ✅ JWT token với refresh mechanism
- ✅ Role-based Access Control (RBAC)
- ✅ Permission-based Authorization (chi tiết đến từng API endpoint)
- ✅ Claims-based identity management

### 2. Course Management Module
- ✅ CRUD khóa học với workflow (Draft → Review → Published)
- ✅ Cấu trúc khóa học: Course → Module → Lesson → LessonPart
- ✅ Nhiều loại nội dung: Video, Theory, Code Challenge, Quiz
- ✅ Upload và quản lý video qua Bunny.net
- ✅ Rating & Review khóa học
- ✅ Enrollment & Certificate generation
- ✅ Theo dõi tiến độ học tập

### 3. Search & Recommendation Module
- ✅ Full-text search với Elasticsearch
- ✅ Tìm kiếm tiếng Việt có dấu/không dấu
- ✅ Search với các filter: Category, Level, Status
- ✅ AI-based course recommendation dựa trên hành vi người dùng
- ✅ Background indexing service
- ✅ Search analytics & user behavior tracking

### 4. Payment Module
- ✅ Tích hợp PayOS payment gateway
- ✅ Tạo và quản lý đơn hàng
- ✅ Webhook xử lý payment callback
- ✅ Real-time payment notification qua SignalR
- ✅ Transaction history

### 5. Code Execution Module
- ✅ Tích hợp Judge0 code execution engine
- ✅ Hỗ trợ nhiều ngôn ngữ lập trình
- ✅ Test case validation
- ✅ Submission history
- ✅ Code result tracking

### 6. User Management Module
- ✅ Profile management
- ✅ Avatar upload & management
- ✅ User roles & permissions
- ✅ Active user tracking
- ✅ Instructor profiles

### 7. File & Video Management
- ✅ File upload với size limit configurable
- ✅ Public/Private file storage
- ✅ Video upload & encoding qua Bunny.net
- ✅ Video streaming với signed URLs
- ✅ Video progress tracking

### 8. Reporting & Analytics
- ✅ Course statistics
- ✅ User engagement reports
- ✅ Revenue reports
- ✅ Instructor performance metrics

---

## 📁 Cấu trúc thư mục

```
Tinkering/
│
├── Tinkering.WEBAPI/                    # 🌐 Presentation Layer
│   ├── Controllers/                      # API Controllers
│   │   ├── AuthController.cs             # Authentication endpoints
│   │   ├── MstCourseController.cs        # Course management
│   │   ├── UserController.cs             # User management
│   │   ├── PayOrderController.cs         # Payment handling
│   │   ├── ElasticController.cs          # Search & indexing
│   │   ├── Judge0Controller.cs           # Code execution
│   │   ├── VideoController.cs            # Video management
│   │   ├── PermissionController.cs       # Permission management
│   │   ├── RoleController.cs             # Role management
│   │   └── ... (19 controllers total)
│   │
│   ├── Middleware/                       # Custom middleware
│   │   ├── RequestLoggingMiddleware.cs   # Request/Response logging
│   │   ├── RolePermissionMiddleware.cs   # Permission checking
│   │   └── TimezoneConversionMiddleware.cs # Timezone handling
│   │
│   ├── Hubs/                             # SignalR hubs
│   │   ├── PayOrderHub.cs                # Payment notifications
│   │   └── ActiveUserHub.cs              # Online users tracking
│   │
│   ├── Services/                         # WEBAPI-specific services
│   │   ├── SmtpEmailService.cs           # Email implementation
│   │   ├── CurrentUserService.cs         # Current user context
│   │   └── PayOrderNotificationService.cs # Payment notifications
│   │
│   ├── Data/
│   │   └── SeedData.cs                   # Database seeding
│   │
│   ├── Program.cs                        # Application entry point
│   ├── appsettings.json                  # Configuration
│   └── Tinkering.WEBAPI.csproj
│
├── Tinkering.Application/               # 📦 Application Layer
│   ├── Services/                         # Business logic services (25 services)
│   │   ├── AuthService.cs                # Authentication logic
│   │   ├── JwtService.cs                 # JWT generation/validation
│   │   ├── SysUserService.cs             # User management
│   │   ├── MstCourseService.cs           # Course management (3700+ lines)
│   │   ├── ElasticService.cs             # Elasticsearch integration
│   │   ├── ElasticQueueService.cs        # Background indexing queue
│   │   ├── BunnyService.cs               # Video CDN integration
│   │   ├── PayOSService.cs               # Payment integration
│   │   ├── Judge0Service.cs              # Code execution
│   │   ├── PermissionService.cs          # Permission management
│   │   ├── RoleService.cs                # Role management
│   │   ├── FileService.cs                # File handling
│   │   └── ... (more services)
│   │
│   ├── Interfaces/                       # Service interfaces (26 interfaces)
│   │   ├── IAuthService.cs
│   │   ├── IJwtService.cs
│   │   ├── IElasticService.cs
│   │   └── ...
│   │
│   ├── Models/                           # DTOs and data models
│   │   ├── Auth/                         # Authentication models
│   │   ├── DTO/                          # Data Transfer Objects (29 files)
│   │   ├── Common/                       # Common models (ApiResponse)
│   │   ├── Elastic/                      # Elasticsearch models
│   │   ├── Email/                        # Email models
│   │   └── Mappings/                     # AutoMapper profiles (15 profiles)
│   │
│   └── Tinkering.Application.csproj
│
├── Tinkering.Domain/                    # 🎯 Domain Layer
│   ├── Models/                           # Domain entities (36 models)
│   │   ├── Common/                       # Base models & pagination
│   │   ├── Email/                        # Email configurations
│   │   └── ... (Business entities)
│   │
│   └── Tinkering.Domain.csproj
│
├── Tinkering.Infrastructure/            # 🔧 Infrastructure Layer
│   ├── ApplicationContextDB.cs           # EF Core DbContext
│   │
│   ├── Models/                           # Database entities
│   │   ├── ApplicationUser.cs            # Extended Identity user
│   │   ├── ApplicationRole.cs            # Extended Identity role
│   │   └── IBaseModel.cs                 # Base model interface
│   │
│   ├── Repositories/                     # Data access layer (32 repositories)
│   │   ├── BaseRepository.cs             # Generic repository
│   │   ├── SysUserRepository.cs
│   │   ├── MstCourseRepository.cs
│   │   ├── PermissionRepository.cs
│   │   ├── RolePermissionRepository.cs
│   │   └── ... (more repositories)
│   │
│   ├── Interfaces/                       # Repository interfaces
│   │   ├── IBaseRepository.cs
│   │   ├── IMstCourseRepository.cs
│   │   └── ...
│   │
│   ├── Migrations/                       # EF Core migrations
│   │
│   └── Tinkering.Infrastructure.csproj
│
├── Tinkering.Constants/                 # 📌 Constants & Configurations
│   ├── AuthConstants.cs                  # Auth-related constants
│   ├── EmailTemplates.cs                 # HTML email templates
│   ├── JwtClaimTypes.cs                  # JWT claim type definitions
│   ├── Judge0Constants.cs                # Code execution constants
│   ├── PayOrderConstants.cs              # Payment constants
│   ├── ReportConstants.cs                # Report constants
│   └── Tinkering.Constants.csproj
│
├── Tinkering.Utils/                     # 🔨 Utility Functions
│   ├── CUtils.cs                         # Common utilities
│   ├── DateTimeHelper.cs                 # Date/Time helpers
│   ├── JsonUtils.cs                      # JSON utilities
│   ├── MathHelper.cs                     # Math utilities
│   └── Tinkering.Utils.csproj
│
├── Tinkering.UnitTests/                 # 🧪 Unit Tests
│   ├── Services/                         # Service tests (112 test files)
│   ├── TestUtilities/                    # Test helpers (23 files)
│   ├── Judge0ServiceTests.cs
│   └── Tinkering.UnitTests.csproj
│
├── docker.yml                           # Docker Compose configuration
├── Dockerfile                           # Docker image definition
├── load_all_wards_data.sql             # Vietnam location data
├── Tinkering.sln                        # Solution file
└── README.md                            # This file
```

---

## 🚀 Cài đặt và chạy

### Yêu cầu hệ thống

- **.NET 8 SDK** hoặc cao hơn
- **PostgreSQL 14+** 
- **Elasticsearch 8.x** (optional, cho tính năng tìm kiếm)
- **Docker** (optional, cho containerization)

### Bước 1: Clone repository

```bash
git clone <repository-url>
cd back-end
```

### Bước 2: Restore dependencies

```bash
dotnet restore
```

### Bước 3: Cấu hình appsettings

Tạo file `appsettings.Development.json` trong `Tinkering.WEBAPI/`:

```json
{
  "ConnectionStrings": {
    "SEP490G36": "Host=localhost;Port=5432;Database=TinkeringDB;Username=postgres;Password=yourpassword;"
  },
  "Jwt": {
    "SecretKey": "YourSuperSecretKeyThatIsAtLeast32CharactersLong!",
    "Issuer": "Tinkering",
    "Audience": "Tinkering.Users",
    "ExpirationMinutes": 60
  },
  "Elasticsearch": {
    "Url": "http://localhost:9200",
    "IndexName": "courses",
    "UserBehaviorIndexName": "user_behavior"
  }
}
```

### Bước 4: Tạo database và chạy migration

```bash
cd Tinkering.Infrastructure
dotnet ef database update --startup-project ../Tinkering.WEBAPI --context ApplicationContextDB
```

### Bước 5: Load dữ liệu địa giới hành chính (optional)

```bash
psql -h localhost -U postgres -d TinkeringDB -f load_all_wards_data.sql
```

### Bước 6: Chạy ứng dụng

```bash
cd ../Tinkering.WEBAPI
dotnet run
```

API sẽ chạy tại: `https://localhost:5001` hoặc `http://localhost:5000`

Swagger UI: `https://localhost:5001/swagger`

---

## ⚙️ Cấu hình

### appsettings.json Structure

```json
{
  "ConnectionStrings": {
    "SEP490G36": "PostgreSQL connection string"
  },
  "Jwt": {
    "SecretKey": "Your JWT secret key (min 32 chars)",
    "Issuer": "Token issuer",
    "Audience": "Token audience",
    "ExpirationMinutes": 60
  },
  "Smtp": {
    "Host": "smtp.mailersend.net",
    "Port": 587,
    "EnableSsl": true,
    "Username": "your-smtp-username",
    "Password": "your-smtp-password",
    "FromEmail": "no-reply@yourdomain.com",
    "FromName": "Your App Name"
  },
  "Google": {
    "ClientId": "Your Google OAuth Client ID",
    "ClientSecret": "Your Google OAuth Client Secret"
  },
  "Judge0": {
    "BaseUrl": "https://judge0-instance.com",
    "AuthToken": "Your Judge0 Auth Token",
    "AuthUser": "Your Judge0 Auth User"
  },
  "Bunny": {
    "LibraryId": "Your Bunny.net Library ID",
    "ApiKey": "Your Bunny.net API Key",
    "CdnUrl": "Your CDN URL",
    "EmbedUrl": "Your Embed URL",
    "TokenSecurityKey": "Your Token Security Key"
  },
  "PayOS": {
    "ClientId": "Your PayOS Client ID",
    "ApiKey": "Your PayOS API Key",
    "ChecksumKey": "Your PayOS Checksum Key"
  },
  "Elasticsearch": {
    "Url": "http://localhost:9200",
    "IndexName": "courses",
    "UserBehaviorIndexName": "user_behavior",
    "Username": "elastic",
    "Password": "your-password",
    "RetryDelaySeconds": 30,
    "MaxRetries": 3
  },
  "UploadLimits": {
    "MaxFileSize": 10737418240,
    "MaxRequestBodySize": 10737418240
  }
}
```

### Environment Variables (Production)

Trong môi trường production, nên sử dụng environment variables cho các giá trị nhạy cảm:

```bash
ConnectionStrings__SEP490G36="..."
Jwt__SecretKey="..."
Smtp__Password="..."
Google__ClientSecret="..."
Elasticsearch__Password="..."
```

---

## 🗄️ Database Migration

### Tạo migration mới

```bash
cd Tinkering.Infrastructure
dotnet ef migrations add MigrationName --startup-project ../Tinkering.WEBAPI --context ApplicationContextDB
```

### Áp dụng migration

```bash
dotnet ef database update --startup-project ../Tinkering.WEBAPI --context ApplicationContextDB
```

### Rollback migration

```bash
dotnet ef database update PreviousMigrationName --startup-project ../Tinkering.WEBAPI --context ApplicationContextDB
```

### Tạo lại database (⚠️ Xóa toàn bộ dữ liệu)

```bash
dotnet ef database drop --startup-project ../Tinkering.WEBAPI --context ApplicationContextDB
dotnet ef database update --startup-project ../Tinkering.WEBAPI --context ApplicationContextDB
```

---

## 📚 API Documentation

### Swagger/OpenAPI

Swagger UI có sẵn tại: `https://localhost:5001/swagger`

### Authentication

Hầu hết các endpoints yêu cầu JWT token trong header:

```
Authorization: Bearer <your-jwt-token>
```

### Timezone Header

API hỗ trợ timezone conversion tự động:

```
Timezone: Asia/Ho_Chi_Minh
```
hoặc
```
Timezone: +7
```

### Public Endpoints (không cần authentication)

- `POST /api/auth/login` - Đăng nhập
- `POST /api/auth/register` - Đăng ký
- `POST /api/auth/google-login` - Đăng nhập Google
- `POST /api/auth/forgot-password` - Quên mật khẩu
- `GET /api/location/*` - Lấy thông tin địa giới hành chính
- `GET /api/mstcourse/public/*` - Xem khóa học công khai

### Protected Endpoints

Các endpoints khác yêu cầu authentication và có thể yêu cầu permission cụ thể.

---

## 🧪 Testing

### Chạy Unit Tests

```bash
cd Tinkering.UnitTests
dotnet test
```

### Chạy với Code Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

### Test Structure

- **Services Tests**: Test business logic trong services (112 test files)
- **TestUtilities**: Mock data, helpers, và test setup utilities (23 files)

---

## 🔐 Security Best Practices

1. **Không commit secrets**: Sử dụng User Secrets hoặc Environment Variables
   ```bash
   dotnet user-secrets init --project Tinkering.WEBAPI
   dotnet user-secrets set "Jwt:SecretKey" "YourSecretKey" --project Tinkering.WEBAPI
   ```

2. **HTTPS**: Luôn sử dụng HTTPS trong production

3. **CORS**: Cấu hình CORS chặt chẽ, chỉ cho phép origins đáng tin cậy

4. **Rate Limiting**: Implement rate limiting cho các endpoints nhạy cảm

5. **Input Validation**: Sử dụng Data Annotations và FluentValidation

6. **SQL Injection**: EF Core tự động parameterize queries

---

## 📝 Coding Conventions

- **Naming**: PascalCase cho classes/methods, camelCase cho variables
- **Async/Await**: Sử dụng async/await cho tất cả I/O operations
- **Dependency Injection**: Register tất cả services trong `Program.cs`
- **Error Handling**: Sử dụng `ApiResponse<T>` wrapper cho tất cả responses
- **Logging**: Sử dụng `ILogger<T>` cho logging
- **Comments**: Tiếng Việt cho business logic, tiếng Anh cho technical comments

---

## 🐳 Docker Support

### Build Docker Image

```bash
docker build -t tinkering-api .
```

### Run with Docker Compose

```bash
docker-compose -f docker.yml up
```

---

## 🤝 Contributing

1. Fork repository
2. Tạo branch mới (`git checkout -b feature/AmazingFeature`)
3. Commit changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to branch (`git push origin feature/AmazingFeature`)
5. Tạo Pull Request

---

## 📄 License

[Specify your license here]

---

## 👥 Team

**Capstone Project 2025 - FPT University**

---

## 📞 Contact

- **Website**: https://tinkering.vn
- **Email**: no-reply@tinkering.vn

---

## 🎉 Acknowledgments

- ASP.NET Core team
- Elasticsearch team  
- Bunny.net
- PayOS
- Judge0
- All contributors

---

**Happy Coding! 🚀**

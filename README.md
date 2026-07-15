# Product REST API Solution

A robust, enterprise-grade RESTful backend API built with **.NET 8** following **Clean Architecture** principles and industry best practices. Designed for scalability, testability, and security, this solution manages Products and nested Items with full CRUD capabilities, JWT authentication, pagination, API versioning, and structured logging.

---

## 🏗 Architecture Overview

The application is structured into four distinct layers according to Clean Architecture guidelines:

```
src/
 ├── Domain/              # Core business domain (Entities, Interfaces, Zero external dependencies)
 │    └── Entities/
 │         ├── Product.cs # Product entity with audit fields (CreatedBy, CreatedOn, ModifiedBy, ModifiedOn)
 │         ├── Item.cs    # Item entity nested under Product with foreign key relationships
 │         └── User.cs    # User entity for secure authentication and token rotation
 ├── Application/         # Business logic layer (Services, DTOs, Mapping, Validation)
 │    ├── DTOs/           # Request/Response Data Transfer Objects & PagedResult wrapper
 │    ├── Interfaces/     # Service contracts, generic repository, and Unit of Work abstractions
 │    ├── Mapping/        # AutoMapper profiles separating internal domain models from API contracts
 │    ├── Services/       # Core domain implementations (ProductService, ItemService, AuthService)
 │    └── Validators/     # FluentValidation rules enforcing data integrity
 ├── Infrastructure/      # Data access layer and external infrastructure implementations
 │    ├── Data/
 │    │    ├── Configurations/ # Fluent API EF Core entity configurations
 │    │    ├── Repositories/   # Generic repository implementation with Include support
 │    │    ├── ApplicationDbContext.cs
 │    │    └── UnitOfWork.cs   # Unit of Work transaction boundary implementation
 │    └── Migrations/
 └── API/                 # Presentation layer (Controllers, Middleware, Versioning, Security)
      ├── Controllers/    # Versioned API controllers (v1)
      ├── Middleware/     # Global exception handling middleware with environment-aware responses
      ├── Program.cs      # DI registrations, pipeline configuration, automated migrations & seeding
      └── appsettings.json
```

---

## 🚀 Key Features & Best Practices

1. **Clean Architecture & Separation of Concerns**:
   - The `Domain` layer is entirely pure and independent of UI, database, or frameworks.
   - The `Application` layer coordinates domain objects to perform use cases, decoupled via interfaces (`IProductService`, `IItemService`, `IAuthService`, `IGenericRepository<T>`, `IUnitOfWork`).

2. **Security & Authentication**:
   - **JWT Bearer Authentication** with access token expiration (`15 minutes`) and secure **Refresh Token Rotation** (`7 days`).
   - Passwords are securely hashed using **BCrypt** (no plaintext storage).
   - **Role-Based Authorization**: Standard endpoints require authenticated `User` or `Admin` tokens. Destructive operations (such as `DELETE`) require the `Admin` role.

3. **Performance & Scalability**:
   - **Pagination**: Collection endpoints return structured, paginated wrappers (`PagedResult<T>`) indicating current page, total pages, and previous/next flags to prevent memory exhaustion on large datasets.
   - **Async/Await & CancellationToken Support**: Fully asynchronous pipeline ensuring non-blocking thread utilization and graceful cancellation propagation under heavy load.
   - **Response Compression**: Gzip/Brotli response compression enabled in the middleware pipeline.
   - **Entity Framework Core AsNoTracking**: Read queries utilize `AsNoTracking()` to reduce memory footprint and context tracking overhead.

4. **API Versioning & OpenAPI / Swagger**:
   - URL segment and header-based API versioning (`/api/v1/...`).
   - Integrated **Swagger UI** with full JWT `Bearer` token authorization support for interactive testing.

5. **Observability & Reliability**:
   - **Serilog Structured Logging**: Rich contextual logging to console and rolling log files (`logs/app-.log`).
   - **Global Exception Handling Middleware**: Intercepts unhandled exceptions uniformly, mapping domain exceptions (`KeyNotFoundException`, `UnauthorizedAccessException`) to appropriate HTTP status codes without leaking sensitive stack traces in production.
   - **Automated Database Migrations with Retry Loop**: On application startup, `Program.cs` checks and applies pending EF Core migrations with automatic retry mechanisms for container orchestration environments.

---

## 🛠 Technology Stack

- **Framework**: .NET 8.0 (ASP.NET Core Web API)
- **Database**: SQL Server 2022 (via Docker / EF Core 8.0)
- **ORM**: Entity Framework Core 8.0
- **Authentication**: JWT Bearer Tokens (`Microsoft.AspNetCore.Authentication.JwtBearer`) + BCrypt
- **Validation**: FluentValidation (`FluentValidation.AspNetCore`)
- **Mapping**: AutoMapper (`AutoMapper.Extensions.Microsoft.DependencyInjection`)
- **Logging**: Serilog (`Serilog.AspNetCore`, `Serilog.Sinks.Console`, `Serilog.Sinks.File`)
- **Testing**: xUnit, Moq, Microsoft.AspNetCore.Mvc.Testing, EF Core InMemory

---

## 🏁 Getting Started

### Prerequisites
- [Docker & Docker Compose](https://www.docker.com/) (Recommended)
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (For local development/testing)

### Option 1: Quick Start with Docker Compose (Recommended)

1. Clone or open the repository:
   ```bash
   cd Product_Assesment
   ```
2. Build and launch the SQL Server database and API services in detached mode:
   ```bash
   docker compose up --build -d
   ```
3. The API and SQL Server containers will spin up. On first run, the API automatically applies EF Core migrations and seeds default admin credentials.
4. **Access the API**:
   - **Swagger UI**: [http://localhost:8080/swagger](http://localhost:8080/swagger)
   - **API Base URL**: `http://localhost:8080/api/v1/`

### Option 2: Local Development Setup

1. Update your SQL Server connection string in `src/API/appsettings.json` if not using Docker SQL Server.
2. Restore NuGet dependencies and build:
   ```bash
   dotnet restore
   dotnet build
   ```
3. Run database migrations:
   ```bash
   dotnet ef database update --project src/Infrastructure --startup-project src/API
   ```
4. Run the application:
   ```bash
   dotnet run --project src/API
   ```

---

## 🔐 Authentication & Seeded Credentials

Upon startup, the database is automatically seeded with a default Administrator account if no users exist:

- **Username**: `admin`
- **Password**: `Admin@123`
- **Role**: `Admin`

### Authentication Flow
1. Obtain an access and refresh token by sending a `POST` request to `/api/v1/auth/login`.
2. Click the **Authorize** button in Swagger UI and enter `Bearer <your_access_token>`.
3. When the access token expires (`15 minutes`), call `POST /api/v1/auth/refresh` with your `accessToken` and `refreshToken` to receive a fresh token pair.

---

## 📡 API Endpoints Reference

### Authentication (`/api/v1/auth`)
| HTTP Method | Endpoint | Description | Auth Required |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/login` | Authenticate user and issue JWT token pair | No |
| `POST` | `/api/v1/auth/refresh` | Refresh expired access token using refresh token | No |

### Products (`/api/v1/products`)
| HTTP Method | Endpoint | Description | Auth Required |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/products?page=1&pageSize=10` | Retrieve paginated list of products | No |
| `GET` | `/api/v1/products/{id}` | Retrieve specific product details + nested items | No |
| `POST` | `/api/v1/products` | Create a new product | **Yes** (`User` / `Admin`) |
| `PUT` | `/api/v1/products/{id}` | Update product information | **Yes** (`User` / `Admin`) |
| `DELETE` | `/api/v1/products/{id}` | Delete a product | **Yes** (`Admin` only) |

### Nested Items (`/api/v1/products/{productId}/items`)
| HTTP Method | Endpoint | Description | Auth Required |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/v1/products/{productId}/items?page=1&pageSize=10` | Retrieve paginated items for a product | No |
| `GET` | `/api/v1/products/{productId}/items/{id}` | Retrieve specific item within a product | No |
| `POST` | `/api/v1/products/{productId}/items` | Create a new item under a product | **Yes** (`User` / `Admin`) |
| `PUT` | `/api/v1/products/{productId}/items/{id}` | Update an item's quantity | **Yes** (`User` / `Admin`) |
| `DELETE` | `/api/v1/products/{productId}/items/{id}` | Remove an item from a product | **Yes** (`Admin` only) |

---

## 🧪 Running the Test Suite

The repository includes a comprehensive set of automated unit tests covering the **Presentation (`API`)**, **Business Logic (`Application`)**, and **Data Access (`Infrastructure`)** layers using **xUnit**, **Moq**, and **EF Core InMemory Database**.

To run all 19 unit tests across all test projects:
```bash
dotnet test --verbosity normal
```

### Test Coverage Highlights:
- **`API.Tests`**: Verifies controller responses (`OkObjectResult`, `NotFoundResult`, `CreatedAtActionResult`, `NoContentResult`) and pagination mappings.
- **`Application.Tests`**: Verifies business rules, validation, BCrypt password hashing, token verification, and mapping behaviors across `ProductService` and `AuthService`.
- **`Infrastructure.Tests`**: Verifies data access, pagination skip/take calculations, `GetByIdWithIncludesAsync` expression evaluation, and `UnitOfWork` repository instance management.

---

## 🗄 Database Schema Specification

The application uses Entity Framework Core to generate tables with exact data type specifications and foreign key constraints:

```sql
-- User Table for Authentication & Refresh Token Storage
CREATE TABLE [User] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [Username] NVARCHAR(100) NOT NULL UNIQUE,
    [PasswordHash] NVARCHAR(MAX) NOT NULL,
    [Role] NVARCHAR(50) NOT NULL,
    [RefreshToken] NVARCHAR(500) NULL,
    [RefreshTokenExpiryTime] DATETIME2 NULL
);

-- Product Table with Complete Audit Tracking Fields
CREATE TABLE [Products] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ProductName] NVARCHAR(200) NOT NULL,
    [CreatedBy] NVARCHAR(100) NOT NULL,
    [CreatedOn] DATETIME2 NOT NULL,
    [ModifiedBy] NVARCHAR(100) NULL,
    [ModifiedOn] DATETIME2 NULL
);

-- Item Table Nested Under Products
CREATE TABLE [Items] (
    [Id] INT IDENTITY(1,1) NOT NULL PRIMARY KEY,
    [ProductId] INT NOT NULL,
    [Quantity] INT NOT NULL CHECK ([Quantity] > 0),
    CONSTRAINT [FK_Items_Products_ProductId] FOREIGN KEY ([ProductId]) REFERENCES [Products] ([Id]) ON DELETE CASCADE
);
```

---

## 🐳 Docker Multi-Stage Optimization

The project includes an optimized multi-stage `Dockerfile` (`d:\Product_Assesment\Dockerfile`) that minimizes production image size and enhances security:
1. **Base**: Uses the lightweight `mcr.microsoft.com/dotnet/aspnet:8.0` runtime image.
2. **Build**: Restores dependencies via `.slnx` and compiles layers in `mcr.microsoft.com/dotnet/sdk:8.0`.
3. **Publish**: Outputs a self-contained release artifact (`dotnet publish -c Release`).
4. **Final**: Copies only compiled binaries to the production image (`EXPOSE 8080`), ensuring source files and build tools are stripped out.

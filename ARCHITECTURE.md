# Architecture Documentation

This document provides an in-depth overview of the HR Management API's architecture, design patterns, and component interactions.

## Table of Contents

1. [Architectural Overview](#architectural-overview)
2. [Layered Architecture](#layered-architecture)
3. [Design Patterns](#design-patterns)
4. [Component Interactions](#component-interactions)
5. [Data Flow](#data-flow)
6. [Dependency Injection](#dependency-injection)
7. [Error Handling](#error-handling)
8. [Security](#security)

## Architectural Overview

The HR Management API follows **Clean Architecture** principles, promoting:

- **Independence of Frameworks**: The business logic isn't tied to any framework
- **Testability**: Business rules can be tested without UI, database, or external services
- **Independence of UI**: The UI can change without affecting the business logic
- **Independence of Database**: Business logic is separate from database implementation
- **Independence of External Agencies**: Business logic doesn't depend on external services

### Architecture Diagram

```
┌─────────────────────────────────────────────────────────────┐
│                    PRESENTATION LAYER                        │
│            (Controllers, Middleware, HTTP Concerns)          │
├─────────────────────────────────────────────────────────────┤
│                   APPLICATION LAYER                          │
│         (Use Cases, Services, DTOs, Business Logic)         │
├─────────────────────────────────────────────────────────────┤
│                    DOMAIN LAYER                              │
│           (Entities, Interfaces, Domain Services)           │
├─────────────────────────────────────────────────────────────┤
│                  INFRASTRUCTURE LAYER                        │
│         (Database, EF Core, External Services)              │
└─────────────────────────────────────────────────────────────┘
```

## Layered Architecture

### 1. Presentation Layer (`HrManagement.Presentation`)

**Responsibilities:**

- HTTP request handling
- Route mapping
- Request/response serialization
- Authorization/Authentication middleware
- API documentation

**Key Components:**

```
HrManagement.Presentation/
├── Controllers/
│   ├── ApiController.cs          # Base controller with common logic
│   ├── AuthController.cs         # Authentication endpoints
│   ├── EmployeeController.cs     # Employee endpoints
│   └── DepartmentController.cs   # Department endpoints
├── Middleware/                   # Custom middleware
├── Program.cs                    # Application startup and DI configuration
└── Properties/                   # Launch settings
```

**Responsibilities of Each Controller:**

- **AuthController**: Handle user registration and login, return JWT tokens
- **EmployeeController**: Manage employee CRUD operations and queries
- **DepartmentController**: Manage department CRUD operations

**Example:** Employee Endpoint Request Flow

```csharp
[HttpGet("{id:guid}")]
public async Task<IActionResult> GetEmployee(
    Guid id,
    CancellationToken cancellationToken)
{
    var result = await _employeeService.GetEmployeeAsync(id, cancellationToken);

    if (result.IsFailure)
        return NotFound(result.Error);

    return Ok(result.Value);
}
```

### 2. Application Layer (`HrManagement.Application`)

**Responsibilities:**

- Business logic orchestration
- Use case implementation
- DTO mapping and validation
- Cross-cutting concerns (logging, caching)

**Key Components:**

```
HrManagement.Application/
├── UseCases/                     # Application services
│   ├── Employees/
│   │   ├── CreateEmployeeUseCase.cs
│   │   ├── GetEmployeeUseCase.cs
│   │   ├── UpdateEmployeeUseCase.cs
│   │   └── DeleteEmployeeUseCase.cs
│   └── Departments/
├── Dtos/                         # Data Transfer Objects
│   ├── EmployeeDto.cs
│   ├── CreateEmployeeRequest.cs
│   └── UpdateEmployeeRequest.cs
├── Mapping/                      # DTO to Entity mapping
│   └── MappingProfile.cs
└── ApplicationModule.cs          # DI container configuration
```

**Design Pattern: Command/Query Pattern**

```csharp
// Query example
public class GetEmployeeByIdQuery
{
    public Guid Id { get; set; }
}

// Command example
public class CreateEmployeeCommand
{
    public string Name { get; set; }
    public string Email { get; set; }
    public Guid DepartmentId { get; set; }
}
```

### 3. Domain Layer (`HrManagement.Domain`)

**Responsibilities:**

- Entity definitions
- Business logic and domain rules
- Repository and service interfaces
- Domain errors and exceptions

**Key Components:**

```
HrManagement.Domain/
├── Entities/
│   ├── Entity.cs                 # Base entity class
│   ├── Employee.cs               # Employee entity
│   ├── Department.cs             # Department entity
│   └── User.cs                   # User entity
├── Repositories/                 # Repository interfaces
│   ├── IEmployeeRepository.cs
│   ├── IDepartmentRepository.cs
│   └── IUnitOfWork.cs
├── Services/                     # Domain service interfaces
│   └── IAuthenticationService.cs
└── Errors/
    └── DomainError.cs            # Domain-specific errors
```

**Entity Example:**

```csharp
public class Employee : Entity
{
    public string Name { get; set; }
    public string Email { get; set; }
    public string Position { get; set; }
    public Guid DepartmentId { get; set; }

    // Navigation property
    public Department Department { get; set; }

    // Domain methods (business logic)
    public void ChangePosition(string newPosition)
    {
        if (string.IsNullOrWhiteSpace(newPosition))
            throw new DomainException("Position cannot be empty");

        Position = newPosition;
    }
}
```

**Base Entity:**

```csharp
public abstract class Entity
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
```

### 4. Infrastructure Layer (`HrManagement.Infrastructure`)

**Responsibilities:**

- Database access via Entity Framework Core
- Repository implementation
- Database migrations
- External service integration

**Key Components:**

```
HrManagement.Infrastructure/
├── Persistence/
│   ├── ApplicationDbContext.cs   # EF Core DbContext
│   ├── Repositories/             # Repository implementations
│   │   ├── EmployeeRepository.cs
│   │   ├── DepartmentRepository.cs
│   │   └── UnitOfWork.cs
│   └── Configurations/           # Entity configurations
├── Migrations/                   # EF Core migrations
└── InfrastructureModule.cs       # DI configuration
```

**DbContext Example:**

```csharp
public class ApplicationDbContext : DbContext
{
    public DbSet<Employee> Employees { get; set; }
    public DbSet<Department> Departments { get; set; }
    public DbSet<User> Users { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Configure Employee entity
        modelBuilder.Entity<Employee>()
            .HasKey(e => e.Id);

        modelBuilder.Entity<Employee>()
            .HasOne(e => e.Department)
            .WithMany(d => d.Employees)
            .HasForeignKey(e => e.DepartmentId);
    }
}
```

**Repository Pattern:**

```csharp
public class EmployeeRepository : IEmployeeRepository
{
    private readonly ApplicationDbContext _context;

    public async Task<Employee?> GetByIdAsync(
        Guid id,
        CancellationToken cancellationToken)
    {
        return await _context.Employees
            .AsNoTracking()
            .Include(e => e.Department)
            .FirstOrDefaultAsync(e => e.Id == id, cancellationToken);
    }
}
```

## Design Patterns

### 1. Repository Pattern

Abstracts data access logic and provides a collection-like interface:

```csharp
public interface IEmployeeRepository
{
    Task<Employee?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<IEnumerable<Employee>> GetAllAsync(CancellationToken cancellationToken);
    Task AddAsync(Employee employee, CancellationToken cancellationToken);
    Task UpdateAsync(Employee employee, CancellationToken cancellationToken);
    Task DeleteAsync(Employee employee, CancellationToken cancellationToken);
}
```

### 2. Dependency Injection

Uses constructor injection throughout the application:

```csharp
public class EmployeeController : ControllerBase
{
    private readonly IEmployeeService _employeeService;

    // DI through constructor
    public EmployeeController(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }
}
```

### 3. DTO (Data Transfer Object) Pattern

Separates internal models from external API contracts:

```csharp
// Internal entity
public class Employee : Entity { }

// External DTO
public class EmployeeDto
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
    public DepartmentDto Department { get; set; }
}
```

### 4. Mapper Pattern

Converts between DTOs and entities:

```csharp
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Employee, EmployeeDto>()
            .ForMember(dest => dest.Department,
                opt => opt.MapFrom(src => src.Department))
            .ReverseMap();
    }
}
```

### 5. Unit of Work Pattern (Optional)

Manages multiple repositories and transactions:

```csharp
public interface IUnitOfWork
{
    IEmployeeRepository Employees { get; }
    IDepartmentRepository Departments { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
```

## Component Interactions

### Request Processing Flow

```
1. HTTP Request arrives
   ↓
2. Controller receives request
   ↓
3. Controller calls Application Service
   ↓
4. Application Service:
   - Validates input
   - Calls Domain Logic
   - Calls Repository
   ↓
5. Repository:
   - Queries/Modifies Database
   ↓
6. Response flows back up
   ↓
7. Controller returns HTTP Response
```

### Example: Create Employee Request

```
POST /api/employees
{
  "name": "John Doe",
  "email": "john@example.com",
  "departmentId": "550e8400-e29b-41d4-a716-446655440000"
}
         ↓
[EmployeeController.CreateEmployee()]
         ↓
[EmployeeService.CreateAsync()]
  - Validate request
  - Create Employee entity
  - Call repository
         ↓
[EmployeeRepository.AddAsync()]
  - Add to DbContext
  - SaveChangesAsync()
         ↓
[Database Transaction Committed]
         ↓
Response: 201 Created with EmployeeDto
```

## Data Flow

### Entity Lifecycle

```
┌─────────────────┐
│  New Entity     │
└────────┬────────┘
         │
         ↓
┌─────────────────────────────┐
│  Call Repository.AddAsync() │
└────────┬────────────────────┘
         │
         ↓
┌─────────────────────────────────────┐
│  Entity added to DbContext          │
│  (In-memory, not persisted yet)     │
└────────┬────────────────────────────┘
         │
         ↓
┌─────────────────────────────────────┐
│  SaveChangesAsync()                 │
│  (Database transaction starts)      │
└────────┬────────────────────────────┘
         │
         ↓
┌─────────────────────────────────────┐
│  Changes written to database        │
│  (Transaction committed)            │
└────────┬────────────────────────────┘
         │
         ↓
┌──────────────────────────────┐
│  Entity persisted successfully│
└──────────────────────────────┘
```

## Dependency Injection

### Configuration in Program.cs

```csharp
var builder = WebApplication.CreateBuilder(args);

// Register infrastructure services
builder.Services.AddInfrastructure(builder.Configuration);

// Register application services
builder.Services.AddApplication();

// Register presentation services
builder.Services.AddControllers();
```

### Module Pattern

**InfrastructureModule.cs:**

```csharp
public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

        services.AddScoped<IEmployeeRepository, EmployeeRepository>();
        services.AddScoped<IDepartmentRepository, DepartmentRepository>();

        return services;
    }
}
```

## Error Handling

### Custom Result Pattern

Instead of throwing exceptions, return Result objects:

```csharp
public abstract class Result
{
    public bool IsSuccess { get; protected set; }
    public bool IsFailure => !IsSuccess;
    public Error Error { get; protected set; }

    public static Result Success() => new SuccessResult();
    public static Result Failure(Error error) => new FailureResult(error);
    public static Result<T> Success<T>(T value) => new SuccessResult<T>(value);
    public static Result<T> Failure<T>(Error error) => new FailureResult<T>(error);
}

public record Error(string Code, string Message);
```

### Usage

```csharp
public async Task<Result<EmployeeDto>> CreateEmployeeAsync(
    CreateEmployeeRequest request,
    CancellationToken cancellationToken)
{
    // Validation
    if (string.IsNullOrWhiteSpace(request.Name))
        return Result.Failure<EmployeeDto>(
            new Error("InvalidName", "Employee name is required"));

    // Create and persist
    var employee = new Employee { /* ... */ };
    await _employeeRepository.AddAsync(employee, cancellationToken);

    return Result.Success(new EmployeeDto { /* ... */ });
}
```

## Security

### 1. Authentication (JWT)

```
User Credentials → Login Endpoint → JWT Token → Authorization Header
```

Token contains:

- User ID (subject)
- Username
- Roles/Claims
- Expiration time
- Signature

### 2. Authorization

Controllers use `[Authorize]` attribute:

```csharp
[Authorize]
[HttpPost]
public async Task<IActionResult> CreateEmployee(
    CreateEmployeeRequest request,
    CancellationToken cancellationToken)
{
    // Only authenticated users can create employees
}
```

### 3. Password Security

Passwords are hashed and salted:

```csharp
public class PasswordHasher
{
    public string HashPassword(string password)
    {
        // Use BCrypt or similar for secure hashing
    }

    public bool VerifyPassword(string password, string hash)
    {
        // Verify password against hash
    }
}
```

### 4. CORS Configuration

Enable cross-origin requests safely:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", builder =>
        builder.WithOrigins("https://example.com")
            .AllowAnyMethod()
            .AllowAnyHeader());
});
```

## Scalability Considerations

### Current Architecture Supports:

1. **Horizontal Scaling**: Stateless services can run on multiple servers
2. **Database Scaling**: Repository pattern allows easy database optimization
3. **Caching**: Application layer can implement caching strategies
4. **Microservices**: Clear boundaries allow future separation into services

### Future Enhancements:

- Implement CQRS (Command Query Responsibility Segregation)
- Add event sourcing for audit trails
- Implement distributed caching (Redis)
- Add message queue for async operations
- Separate read/write databases

---

**For questions or clarifications about the architecture, please open an issue or contact the maintainers.**

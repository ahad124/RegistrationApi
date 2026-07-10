# .NET 8 User Registration API — Full Conversation Log

This document captures three progressively advanced prompts for building a .NET 8 Web API user registration endpoint, along with a tool-comparison table, and Claude's full responses to each.

---

## Prompt 1: Basic Endpoint

**User prompt:**
> Create a .NET 8 Web API endpoint for user registration using Entity Framework Core.

**Response:**

Here's a complete user registration endpoint for a .NET 8 Web API using EF Core, including password hashing and basic validation.

### 1. User Entity

```csharp
// Models/User.cs
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### 2. DbContext

```csharp
// Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Username)
            .IsUnique();
    }
}
```

### 3. DTOs

```csharp
// DTOs/RegisterRequest.cs
using System.ComponentModel.DataAnnotations;

public class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(3), MaxLength(30)]
    public string Username { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;
}

public class RegisterResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
}
```

### 4. Controller

```csharp
// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;

    public AuthController(AppDbContext db)
    {
        _db = db;
    }

    [HttpPost("register")]
    public async Task<ActionResult<RegisterResponse>> Register(RegisterRequest request)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var emailExists = await _db.Users.AnyAsync(u => u.Email == request.Email);
        if (emailExists)
            return Conflict(new { message = "Email is already registered." });

        var usernameExists = await _db.Users.AnyAsync(u => u.Username == request.Username);
        if (usernameExists)
            return Conflict(new { message = "Username is already taken." });

        var user = new User
        {
            Email = request.Email,
            Username = request.Username,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password)
        };

        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        var response = new RegisterResponse
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username
        };

        return CreatedAtAction(nameof(Register), new { id = user.Id }, response);
    }
}
```

### 5. Program.cs setup

```csharp
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

### 6. NuGet packages needed

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package BCrypt.Net-Next
```

### 7. Migration

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**A few notes:**
- Swap `UseSqlServer` for `UseSqlite`/`UseNpgsql` if you're using a different database.
- Passwords are hashed with BCrypt — never store plaintext passwords.
- The unique index constraints on `Email`/`Username` add a DB-level safety net in addition to the app-level checks (handles race conditions where two requests hit at the same time).
- You'll likely want to add JWT-based login/auth next.

---

#

## Prompt 2: Detailed/Advanced Endpoint

**User prompt:**
> Create a .NET 8 Web API endpoint for user registration using ASP.NET Core and Entity Framework Core. Include dependency injection, password hashing, model validation, async methods, proper HTTP status codes, and clean architecture principles.

**Response:**

Here's a more advanced version with proper clean architecture — separating concerns into layers (Domain, Application, Infrastructure, API) rather than putting logic directly in the controller.

### Project structure

```
UserRegistration.Api/
├── Domain/
│   └── Entities/User.cs
├── Application/
│   ├── DTOs/
│   │   ├── RegisterRequest.cs
│   │   └── RegisterResponse.cs
│   ├── Interfaces/
│   │   ├── IUserRepository.cs
│   │   └── IPasswordHasher.cs
│   ├── Services/
│   │   ├── IAuthService.cs
│   │   └── AuthService.cs
│   └── Common/
│       └── Result.cs
├── Infrastructure/
│   ├── Data/AppDbContext.cs
│   ├── Repositories/UserRepository.cs
│   └── Security/PasswordHasher.cs
└── Controllers/
    └── AuthController.cs
```

### 1. Domain layer

```csharp
// Domain/Entities/User.cs
namespace UserRegistration.Api.Domain.Entities;

public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

### 2. Application layer — DTOs

```csharp
// Application/DTOs/RegisterRequest.cs
using System.ComponentModel.DataAnnotations;

namespace UserRegistration.Api.Application.DTOs;

public class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, MinLength(3), MaxLength(30)]
    public string Username { get; set; } = string.Empty;

    [Required, MinLength(8)]
    public string Password { get; set; } = string.Empty;
}
```

```csharp
// Application/DTOs/RegisterResponse.cs
namespace UserRegistration.Api.Application.DTOs;

public class RegisterResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

### 3. Application layer — Result wrapper

```csharp
// Application/Common/Result.cs
namespace UserRegistration.Api.Application.Common;

public class Result<T>
{
    public bool Succeeded { get; }
    public string? Error { get; }
    public ResultErrorType ErrorType { get; }
    public T? Value { get; }

    private Result(bool succeeded, T? value, string? error, ResultErrorType errorType)
    {
        Succeeded = succeeded;
        Value = value;
        Error = error;
        ErrorType = errorType;
    }

    public static Result<T> Success(T value) => new(true, value, null, ResultErrorType.None);

    public static Result<T> Failure(string error, ResultErrorType errorType) =>
        new(false, default, error, errorType);
}

public enum ResultErrorType
{
    None,
    Conflict,
    Validation
}
```

### 4. Application layer — Interfaces

```csharp
// Application/Interfaces/IUserRepository.cs
using UserRegistration.Api.Domain.Entities;

namespace UserRegistration.Api.Application.Interfaces;

public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
```

```csharp
// Application/Interfaces/IPasswordHasher.cs
namespace UserRegistration.Api.Application.Interfaces;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string hash);
}
```

### 5. Application layer — Service (business logic)

```csharp
// Application/Services/IAuthService.cs
using UserRegistration.Api.Application.Common;
using UserRegistration.Api.Application.DTOs;

namespace UserRegistration.Api.Application.Services;

public interface IAuthService
{
    Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
}
```

```csharp
// Application/Services/AuthService.cs
using UserRegistration.Api.Application.Common;
using UserRegistration.Api.Application.DTOs;
using UserRegistration.Api.Application.Interfaces;
using UserRegistration.Api.Domain.Entities;

namespace UserRegistration.Api.Application.Services;

public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task<Result<RegisterResponse>> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _userRepository.EmailExistsAsync(request.Email, ct))
        {
            return Result<RegisterResponse>.Failure(
                "Email is already registered.", ResultErrorType.Conflict);
        }

        if (await _userRepository.UsernameExistsAsync(request.Username, ct))
        {
            return Result<RegisterResponse>.Failure(
                "Username is already taken.", ResultErrorType.Conflict);
        }

        var user = new User
        {
            Email = request.Email,
            Username = request.Username,
            PasswordHash = _passwordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, ct);
        await _userRepository.SaveChangesAsync(ct);

        _logger.LogInformation("New user registered: {UserId}", user.Id);

        var response = new RegisterResponse
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            CreatedAt = user.CreatedAt
        };

        return Result<RegisterResponse>.Success(response);
    }
}
```

### 6. Infrastructure layer — DbContext

```csharp
// Infrastructure/Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using UserRegistration.Api.Domain.Entities;

namespace UserRegistration.Api.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
            entity.Property(u => u.Username).IsRequired().HasMaxLength(30);
            entity.Property(u => u.PasswordHash).IsRequired();
        });
    }
}
```

### 7. Infrastructure layer — Repository

```csharp
// Infrastructure/Repositories/UserRepository.cs
using Microsoft.EntityFrameworkCore;
using UserRegistration.Api.Application.Interfaces;
using UserRegistration.Api.Domain.Entities;
using UserRegistration.Api.Infrastructure.Data;

namespace UserRegistration.Api.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
        _context.Users.AnyAsync(u => u.Email == email, ct);

    public Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default) =>
        _context.Users.AnyAsync(u => u.Username == username, ct);

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await _context.Users.AddAsync(user, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
```

### 8. Infrastructure layer — Password hasher

```csharp
// Infrastructure/Security/PasswordHasher.cs
using UserRegistration.Api.Application.Interfaces;

namespace UserRegistration.Api.Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    public string Hash(string password) =>
        BCrypt.Net.BCrypt.HashPassword(password, workFactor: 12);

    public bool Verify(string password, string hash) =>
        BCrypt.Net.BCrypt.Verify(password, hash);
}
```

### 9. API layer — Controller

```csharp
// Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using UserRegistration.Api.Application.Common;
using UserRegistration.Api.Application.DTOs;
using UserRegistration.Api.Application.Services;

namespace UserRegistration.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService)
    {
        _authService = authService;
    }

    /// <summary>
    /// Registers a new user.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var result = await _authService.RegisterAsync(request, ct);

        if (!result.Succeeded)
        {
            return result.ErrorType switch
            {
                ResultErrorType.Conflict => Conflict(new { message = result.Error }),
                _ => BadRequest(new { message = result.Error })
            };
        }

        return CreatedAtAction(
            nameof(Register),
            new { id = result.Value!.Id },
            result.Value);
    }
}
```

### 10. Program.cs — DI wiring

```csharp
using Microsoft.EntityFrameworkCore;
using UserRegistration.Api.Application.Interfaces;
using UserRegistration.Api.Application.Services;
using UserRegistration.Api.Infrastructure.Data;
using UserRegistration.Api.Infrastructure.Repositories;
using UserRegistration.Api.Infrastructure.Security;

var builder = WebApplication.CreateBuilder(args);

// Controllers
builder.Services.AddControllers();

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency injection — layered registrations
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();
builder.Services.AddScoped<IAuthService, AuthService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

### 11. NuGet packages

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package BCrypt.Net-Next
```

### 12. Migration

```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

### Why this satisfies each requirement

| Requirement | How it's addressed |
|---|---|
| **Dependency injection** | `IUserRepository`, `IPasswordHasher`, `IAuthService` all registered as scoped services and injected via constructors |
| **Password hashing** | `PasswordHasher` uses BCrypt with an explicit work factor, isolated behind `IPasswordHasher` |
| **Model validation** | Data annotations on `RegisterRequest` + `ModelState.IsValid` check, returning `ValidationProblem` |
| **Async methods** | All I/O (`EmailExistsAsync`, `AddAsync`, `SaveChangesAsync`) is async with `CancellationToken` support |
| **Proper HTTP status codes** | `201 Created` on success, `409 Conflict` for duplicates, `400 Bad Request` for validation failures |
| **Clean architecture** | Domain (entities) → Application (business logic, interfaces, DTOs) → Infrastructure (EF Core, hashing) → API (controllers), with dependencies pointing inward |

This structure makes it straightforward to unit test `AuthService` by mocking `IUserRepository` and `IPasswordHasher`, and to swap the database provider or hashing algorithm without touching business logic.

---

## Prompt 3: Production-Ready Endpoint (Clean Architecture + SOLID)

**User prompt:**
> Build a production-ready .NET 8 user registration endpoint following Clean Architecture and SOLID principles. Use Entity Framework Core with SQL Server, FluentValidation, password hashing with ASP.NET Identity, dependency injection, repository pattern, DTOs, global exception handling, logging, unit-testable services, and XML documentation. Explain the design decisions.

**Response:**

Here's a production-ready version building on the previous Clean Architecture layout, now with FluentValidation, ASP.NET Identity for password hashing, global exception handling, structured logging, and full XML docs.

### Project structure

```
UserRegistration.Api/
├── Domain/
│   ├── Entities/User.cs
│   └── Exceptions/
│       ├── DomainException.cs
│       ├── ConflictException.cs
│       └── ValidationFailedException.cs
├── Application/
│   ├── DTOs/
│   │   ├── RegisterRequest.cs
│   │   └── RegisterResponse.cs
│   ├── Validators/RegisterRequestValidator.cs
│   ├── Interfaces/
│   │   ├── IUserRepository.cs
│   │   └── IPasswordHasher.cs
│   └── Services/
│       ├── IAuthService.cs
│       └── AuthService.cs
├── Infrastructure/
│   ├── Data/AppDbContext.cs
│   ├── Repositories/UserRepository.cs
│   └── Security/IdentityPasswordHasher.cs
├── Api/
│   ├── Controllers/AuthController.cs
│   └── Middleware/ExceptionHandlingMiddleware.cs
└── Program.cs
```

### 1. Domain layer

```csharp
// Domain/Entities/User.cs
namespace UserRegistration.Api.Domain.Entities;

/// <summary>
/// Represents a registered application user.
/// </summary>
public class User
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
```

```csharp
// Domain/Exceptions/DomainException.cs
namespace UserRegistration.Api.Domain.Exceptions;

/// <summary>
/// Base type for exceptions representing predictable, business-rule violations.
/// Caught explicitly by the global exception middleware and mapped to appropriate HTTP codes.
/// </summary>
public abstract class DomainException : Exception
{
    protected DomainException(string message) : base(message) { }
}
```

```csharp
// Domain/Exceptions/ConflictException.cs
namespace UserRegistration.Api.Domain.Exceptions;

/// <summary>
/// Thrown when an operation conflicts with existing state (e.g. duplicate email).
/// Maps to HTTP 409.
/// </summary>
public class ConflictException : DomainException
{
    public ConflictException(string message) : base(message) { }
}
```

```csharp
// Domain/Exceptions/ValidationFailedException.cs
namespace UserRegistration.Api.Domain.Exceptions;

/// <summary>
/// Thrown when FluentValidation rules fail outside the automatic pipeline
/// (e.g. inside a service method). Maps to HTTP 400.
/// </summary>
public class ValidationFailedException : DomainException
{
    public IDictionary<string, string[]> Errors { get; }

    public ValidationFailedException(IDictionary<string, string[]> errors)
        : base("One or more validation errors occurred.")
    {
        Errors = errors;
    }
}
```

### 2. Application layer — DTOs & Validation

```csharp
// Application/DTOs/RegisterRequest.cs
namespace UserRegistration.Api.Application.DTOs;

/// <summary>
/// Incoming payload for the user registration endpoint.
/// </summary>
public class RegisterRequest
{
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
```

```csharp
// Application/DTOs/RegisterResponse.cs
namespace UserRegistration.Api.Application.DTOs;

/// <summary>
/// Data returned to the client after successful registration.
/// Deliberately excludes any credential material.
/// </summary>
public class RegisterResponse
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
```

```csharp
// Application/Validators/RegisterRequestValidator.cs
using FluentValidation;
using UserRegistration.Api.Application.DTOs;

namespace UserRegistration.Api.Application.Validators;

/// <summary>
/// Validation rules for <see cref="RegisterRequest"/>, executed automatically
/// by the FluentValidation ASP.NET Core pipeline before the controller action runs.
/// </summary>
public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("Email is required.")
            .EmailAddress().WithMessage("Email format is invalid.")
            .MaximumLength(256);

        RuleFor(x => x.Username)
            .NotEmpty().WithMessage("Username is required.")
            .Length(3, 30).WithMessage("Username must be between 3 and 30 characters.")
            .Matches("^[a-zA-Z0-9_]+$").WithMessage("Username may only contain letters, numbers, and underscores.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("Password is required.")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters.")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
            .Matches("[0-9]").WithMessage("Password must contain at least one digit.")
            .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");
    }
}
```

### 3. Application layer — Interfaces

```csharp
// Application/Interfaces/IUserRepository.cs
using UserRegistration.Api.Domain.Entities;

namespace UserRegistration.Api.Application.Interfaces;

/// <summary>
/// Abstraction over user persistence. Isolates the Application layer
/// from EF Core so services remain unit-testable without a database.
/// </summary>
public interface IUserRepository
{
    Task<bool> EmailExistsAsync(string email, CancellationToken ct = default);
    Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default);
    Task AddAsync(User user, CancellationToken ct = default);
    Task SaveChangesAsync(CancellationToken ct = default);
}
```

```csharp
// Application/Interfaces/IPasswordHasher.cs
namespace UserRegistration.Api.Application.Interfaces;

/// <summary>
/// Abstraction over password hashing so the hashing implementation
/// (ASP.NET Identity's hasher, in this case) can be swapped without
/// touching business logic.
/// </summary>
public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string hashedPassword, string providedPassword);
}
```

### 4. Application layer — Service

```csharp
// Application/Services/IAuthService.cs
using UserRegistration.Api.Application.DTOs;

namespace UserRegistration.Api.Application.Services;

/// <summary>
/// Handles authentication-related business operations.
/// </summary>
public interface IAuthService
{
    /// <summary>
    /// Registers a new user after checking for duplicate email/username.
    /// </summary>
    /// <exception cref="Domain.Exceptions.ConflictException">
    /// Thrown if the email or username is already taken.
    /// </exception>
    Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default);
}
```

```csharp
// Application/Services/AuthService.cs
using Microsoft.Extensions.Logging;
using UserRegistration.Api.Application.DTOs;
using UserRegistration.Api.Application.Interfaces;
using UserRegistration.Api.Domain.Entities;
using UserRegistration.Api.Domain.Exceptions;

namespace UserRegistration.Api.Application.Services;

/// <inheritdoc cref="IAuthService"/>
public class AuthService : IAuthService
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        IUserRepository userRepository,
        IPasswordHasher passwordHasher,
        ILogger<AuthService> logger)
    {
        _userRepository = userRepository;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task<RegisterResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default)
    {
        if (await _userRepository.EmailExistsAsync(request.Email, ct))
        {
            _logger.LogWarning("Registration blocked: email {Email} already exists.", request.Email);
            throw new ConflictException("Email is already registered.");
        }

        if (await _userRepository.UsernameExistsAsync(request.Username, ct))
        {
            _logger.LogWarning("Registration blocked: username {Username} already exists.", request.Username);
            throw new ConflictException("Username is already taken.");
        }

        var user = new User
        {
            Email = request.Email,
            Username = request.Username,
            PasswordHash = _passwordHasher.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.AddAsync(user, ct);
        await _userRepository.SaveChangesAsync(ct);

        _logger.LogInformation("User {UserId} registered successfully.", user.Id);

        return new RegisterResponse
        {
            Id = user.Id,
            Email = user.Email,
            Username = user.Username,
            CreatedAt = user.CreatedAt
        };
    }
}
```

### 5. Infrastructure layer — DbContext

```csharp
// Infrastructure/Data/AppDbContext.cs
using Microsoft.EntityFrameworkCore;
using UserRegistration.Api.Domain.Entities;

namespace UserRegistration.Api.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.HasIndex(u => u.Username).IsUnique();
            entity.Property(u => u.Email).IsRequired().HasMaxLength(256);
            entity.Property(u => u.Username).IsRequired().HasMaxLength(30);
            entity.Property(u => u.PasswordHash).IsRequired();
        });
    }
}
```

### 6. Infrastructure layer — Repository

```csharp
// Infrastructure/Repositories/UserRepository.cs
using Microsoft.EntityFrameworkCore;
using UserRegistration.Api.Application.Interfaces;
using UserRegistration.Api.Domain.Entities;
using UserRegistration.Api.Infrastructure.Data;

namespace UserRegistration.Api.Infrastructure.Repositories;

/// <inheritdoc cref="IUserRepository"/>
public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context) => _context = context;

    public Task<bool> EmailExistsAsync(string email, CancellationToken ct = default) =>
        _context.Users.AnyAsync(u => u.Email == email, ct);

    public Task<bool> UsernameExistsAsync(string username, CancellationToken ct = default) =>
        _context.Users.AnyAsync(u => u.Username == username, ct);

    public async Task AddAsync(User user, CancellationToken ct = default) =>
        await _context.Users.AddAsync(user, ct);

    public Task SaveChangesAsync(CancellationToken ct = default) =>
        _context.SaveChangesAsync(ct);
}
```

### 7. Infrastructure layer — Password hashing via ASP.NET Identity

ASP.NET Identity's `PasswordHasher<TUser>` uses PBKDF2 (or Argon2 in newer configurations) internally — it's battle-tested and actively maintained by Microsoft, which is why it's used here instead of a hand-rolled BCrypt wrapper.

```csharp
// Infrastructure/Security/IdentityPasswordHasher.cs
using Microsoft.AspNetCore.Identity;
using UserRegistration.Api.Application.Interfaces;
using UserRegistration.Api.Domain.Entities;

namespace UserRegistration.Api.Infrastructure.Security;

/// <summary>
/// Wraps ASP.NET Identity's <see cref="PasswordHasher{TUser}"/> behind the
/// <see cref="IPasswordHasher"/> abstraction, so the Application layer
/// doesn't take a direct dependency on Identity.
/// </summary>
public class IdentityPasswordHasher : IPasswordHasher
{
    private readonly PasswordHasher<User> _hasher = new();

    public string Hash(string password) =>
        _hasher.HashPassword(user: null!, password);

    public bool Verify(string hashedPassword, string providedPassword)
    {
        var result = _hasher.VerifyHashedPassword(user: null!, hashedPassword, providedPassword);
        return result is PasswordVerificationResult.Success or PasswordVerificationResult.SuccessRehashNeeded;
    }
}
```

### 8. Global exception handling middleware

```csharp
// Api/Middleware/ExceptionHandlingMiddleware.cs
using System.Net;
using System.Text.Json;
using UserRegistration.Api.Domain.Exceptions;

namespace UserRegistration.Api.Middleware;

/// <summary>
/// Centralizes error-to-HTTP-response mapping so controllers stay free of
/// try/catch blocks. Known <see cref="DomainException"/> subclasses map to
/// specific status codes; anything unhandled is logged and returned as a
/// generic 500 to avoid leaking internal details.
/// </summary>
public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title) = exception switch
        {
            ConflictException => (HttpStatusCode.Conflict, exception.Message),
            ValidationFailedException => (HttpStatusCode.BadRequest, exception.Message),
            DomainException => (HttpStatusCode.BadRequest, exception.Message),
            _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred.")
        };

        if (statusCode == HttpStatusCode.InternalServerError)
        {
            _logger.LogError(exception, "Unhandled exception processing {Path}", context.Request.Path);
        }
        else
        {
            _logger.LogWarning("Handled exception ({StatusCode}): {Message}", statusCode, exception.Message);
        }

        var problemDetails = new
        {
            status = (int)statusCode,
            title,
            traceId = context.TraceIdentifier
        };

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;
        await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails));
    }
}
```

### 9. Controller

```csharp
// Api/Controllers/AuthController.cs
using Microsoft.AspNetCore.Mvc;
using UserRegistration.Api.Application.DTOs;
using UserRegistration.Api.Application.Services;

namespace UserRegistration.Api.Controllers;

/// <summary>
/// Endpoints for user authentication and account creation.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _authService;

    public AuthController(IAuthService authService) => _authService = authService;

    /// <summary>
    /// Registers a new user account.
    /// </summary>
    /// <param name="request">Email, username, and password for the new account.</param>
    /// <param name="ct">Cancellation token.</param>
    /// <returns>The created user's public details.</returns>
    /// <response code="201">User created successfully.</response>
    /// <response code="400">Validation failed (handled automatically by FluentValidation).</response>
    /// <response code="409">Email or username already exists.</response>
    [HttpPost("register")]
    [ProducesResponseType(typeof(RegisterResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<ActionResult<RegisterResponse>> Register(
        [FromBody] RegisterRequest request,
        CancellationToken ct)
    {
        // FluentValidation's auto-validation runs before this point;
        // any thrown ConflictException is caught by ExceptionHandlingMiddleware.
        var response = await _authService.RegisterAsync(request, ct);

        return CreatedAtAction(nameof(Register), new { id = response.Id }, response);
    }
}
```

### 10. Program.cs

```csharp
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.EntityFrameworkCore;
using UserRegistration.Api.Application.Interfaces;
using UserRegistration.Api.Application.Services;
using UserRegistration.Api.Application.Validators;
using UserRegistration.Api.Infrastructure.Data;
using UserRegistration.Api.Infrastructure.Repositories;
using UserRegistration.Api.Infrastructure.Security;
using UserRegistration.Api.Middleware;

var builder = WebApplication.CreateBuilder(args);

// Controllers + FluentValidation auto-validation pipeline
builder.Services.AddControllers();
builder.Services.AddFluentValidationAutoValidation();
builder.Services.AddValidatorsFromAssemblyContaining<RegisterRequestValidator>();

// EF Core
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Dependency injection — each abstraction bound to one concrete implementation
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IPasswordHasher, IdentityPasswordHasher>();
builder.Services.AddScoped<IAuthService, AuthService>();

// Logging (Console by default; swap/add providers like Serilog or Seq as needed)
builder.Services.AddLogging(logging =>
{
    logging.AddConsole();
});

// XML docs in Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
        options.IncludeXmlComments(xmlPath);
});

var app = builder.Build();

// Global exception handling — placed first so it wraps everything downstream
app.UseMiddleware<ExceptionHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.MapControllers();
app.Run();
```

Enable XML doc generation in the `.csproj`:

```xml
<PropertyGroup>
  <GenerateDocumentationFile>true</GenerateDocumentationFile>
  <NoWarn>$(NoWarn);1591</NoWarn>
</PropertyGroup>
```

### 11. Example unit test (for AuthService)

```csharp
// Tests/AuthServiceTests.cs
using Microsoft.Extensions.Logging;
using Moq;
using UserRegistration.Api.Application.DTOs;
using UserRegistration.Api.Application.Interfaces;
using UserRegistration.Api.Application.Services;
using UserRegistration.Api.Domain.Exceptions;
using Xunit;

public class AuthServiceTests
{
    [Fact]
    public async Task RegisterAsync_ThrowsConflict_WhenEmailAlreadyExists()
    {
        // Arrange
        var repoMock = new Mock<IUserRepository>();
        repoMock.Setup(r => r.EmailExistsAsync(It.IsAny<string>(), default)).ReturnsAsync(true);

        var hasherMock = new Mock<IPasswordHasher>();
        var loggerMock = new Mock<ILogger<AuthService>>();

        var service = new AuthService(repoMock.Object, hasherMock.Object, loggerMock.Object);
        var request = new RegisterRequest { Email = "taken@test.com", Username = "user1", Password = "Passw0rd!" };

        // Act & Assert
        await Assert.ThrowsAsync<ConflictException>(() => service.RegisterAsync(request));
    }
}
```

Because `AuthService` depends only on interfaces (`IUserRepository`, `IPasswordHasher`), it can be tested without a database or hashing library — this is the concrete payoff of the repository pattern and DI here.

### 12. NuGet packages

```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Design
dotnet add package Microsoft.AspNetCore.Identity
dotnet add package FluentValidation.AspNetCore
dotnet add package Moq --version 4.20.70
dotnet add package xunit
```

---
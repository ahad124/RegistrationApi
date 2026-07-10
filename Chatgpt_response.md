Prompt 1: Create a .NET 8 Web API endpoint for user registration using Entity Framework Core.

Below is a complete example of a .NET 8 Web API user registration endpoint using ASP.NET Core, Entity Framework Core, and SQL Server.

1. User Entity
using System.ComponentModel.DataAnnotations;

namespace MyApi.Models;

public class User
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
2. Registration DTO
using System.ComponentModel.DataAnnotations;

namespace MyApi.DTOs;

public class RegisterDto
{
    [Required]
    [MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6)]
    public string Password { get; set; } = string.Empty;
}
3. ApplicationDbContext
using Microsoft.EntityFrameworkCore;
using MyApi.Models;

namespace MyApi.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
    }
}
4. UsersController
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MyApi.Data;
using MyApi.DTOs;
using MyApi.Models;

namespace MyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly PasswordHasher<User> _passwordHasher;

    public UsersController(ApplicationDbContext context)
    {
        _context = context;
        _passwordHasher = new PasswordHasher<User>();
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        bool exists = await _context.Users
            .AnyAsync(u => u.Email == dto.Email);

        if (exists)
        {
            return BadRequest(new
            {
                message = "Email is already registered."
            });
        }

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Created("", new
        {
            user.Id,
            user.FullName,
            user.Email
        });
    }
}
5. Program.cs
using Microsoft.EntityFrameworkCore;
using MyApi.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

app.Run();
6. appsettings.json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=UserRegistrationDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
7. Create Migration
dotnet ef migrations add InitialCreate
dotnet ef database update
8. Example Request

POST

POST /api/users/register

Request Body

{
  "fullName": "John Doe",
  "email": "john@example.com",
  "password": "Password123"
}
9. Successful Response (201 Created)
{
  "id": 1,
  "fullName": "John Doe",
  "email": "john@example.com"
}
Best Practices Included
✅ Entity Framework Core with DbContext
✅ DTO to avoid exposing entity directly
✅ Model validation using data annotations
✅ Duplicate email check
✅ Password hashing using PasswordHasher<T> (never store plain-text passwords)
✅ Unique index on the email column
✅ Proper HTTP status codes (400 Bad Request, 201 Created)

Prompt 2:Create a .NET 8 Web API endpoint for user registration using ASP.NET Core and Entity Framework Core. Include dependency injection, password hashing, model validation, async methods, proper HTTP status codes, and clean architecture principles.


A clean architecture keeps the API layer thin by separating responsibilities into Domain, Application, Infrastructure, and Presentation (API) layers.

Solution
│
├── Domain
│   └── Entities
│       └── User.cs
│
├── Application
│   ├── DTOs
│   │   └── RegisterUserRequest.cs
│   ├── Interfaces
│   │   ├── IUserRepository.cs
│   │   └── IPasswordHasher.cs
│   └── Services
│       └── UserService.cs
│
├── Infrastructure
│   ├── Data
│   │   └── AppDbContext.cs
│   ├── Repositories
│   │   └── UserRepository.cs
│   └── Security
│       └── PasswordHasher.cs
│
└── WebApi
    ├── Controllers
    │   └── UsersController.cs
    └── Program.cs
1. Domain Entity
namespace Domain.Entities;

public class User
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
2. Registration DTO
using System.ComponentModel.DataAnnotations;

namespace Application.DTOs;

public class RegisterUserRequest
{
    [Required]
    [StringLength(100)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(8)]
    public string Password { get; set; } = string.Empty;
}
3. Repository Interface
using Domain.Entities;

namespace Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email);

    Task AddAsync(User user);

    Task SaveChangesAsync();
}
4. Password Hasher Interface
namespace Application.Interfaces;

public interface IPasswordHasher
{
    string HashPassword(string password);
}
5. EF Core DbContext
using Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        builder.Entity<User>()
            .HasIndex(x => x.Email)
            .IsUnique();
    }
}
6. Repository Implementation
using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email)
    {
        return await _context.Users
            .FirstOrDefaultAsync(x => x.Email == email);
    }

    public async Task AddAsync(User user)
    {
        await _context.Users.AddAsync(user);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }
}
7. Password Hashing Service
using Application.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Infrastructure.Security;

public class PasswordHasher : IPasswordHasher
{
    private readonly Microsoft.AspNetCore.Identity.PasswordHasher<object> _hasher =
        new();

    public string HashPassword(string password)
    {
        return _hasher.HashPassword(null!, password);
    }
}
8. Application Service
using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;

namespace Application.Services;

public class UserService
{
    private readonly IUserRepository _repository;
    private readonly IPasswordHasher _passwordHasher;

    public UserService(
        IUserRepository repository,
        IPasswordHasher passwordHasher)
    {
        _repository = repository;
        _passwordHasher = passwordHasher;
    }

    public async Task<(bool Success, string Message, Guid? UserId)>
        RegisterAsync(RegisterUserRequest request)
    {
        var existingUser =
            await _repository.GetByEmailAsync(request.Email);

        if (existingUser != null)
        {
            return (false, "Email already exists.", null);
        }

        var user = new User
        {
            Name = request.Name,
            Email = request.Email,
            PasswordHash =
                _passwordHasher.HashPassword(request.Password)
        };

        await _repository.AddAsync(user);
        await _repository.SaveChangesAsync();

        return (true, "User registered successfully.", user.Id);
    }
}
9. API Controller
using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.Controllers;

[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly UserService _service;

    public UsersController(UserService service)
    {
        _service = service;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterUserRequest request)
    {
        if (!ModelState.IsValid)
        {
            return ValidationProblem(ModelState);
        }

        var result = await _service.RegisterAsync(request);

        if (!result.Success)
        {
            return Conflict(new
            {
                message = result.Message
            });
        }

        return CreatedAtAction(
            nameof(Register),
            new { id = result.UserId },
            new
            {
                id = result.UserId,
                message = result.Message
            });
    }
}
10. Dependency Injection (Program.cs)
using Application.Interfaces;
using Application.Services;
using Infrastructure.Data;
using Infrastructure.Repositories;
using Infrastructure.Security;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IPasswordHasher, PasswordHasher>();

builder.Services.AddScoped<UserService>();

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseSwagger();

app.UseSwaggerUI();

app.MapControllers();

app.Run();
Request

POST /api/users/register

{
  "name": "John Doe",
  "email": "john@example.com",
  "password": "Password123!"
}
Success Response (201 Created)
{
  "id": "7d8d2c97-bfb5-48e7-9b66-f4c20cbeb6a4",
  "message": "User registered successfully."
}
Error Responses

400 Bad Request (validation failure)

{
  "errors": {
    "Email": [
      "The Email field is not a valid e-mail address."
    ]
  }
}

409 Conflict (duplicate email)

{
  "message": "Email already exists."
}
Clean Architecture Principles Applied
Separation of concerns: Domain, Application, Infrastructure, and API layers each have a single responsibility.
Dependency inversion: The application depends on abstractions (IUserRepository, IPasswordHasher) rather than concrete implementations.
Dependency injection: Services and repositories are registered through ASP.NET Core's built-in DI container.
Asynchronous operations: All database access uses async/await with Entity Framework Core.
Security: Passwords are securely hashed using ASP.NET Core Identity's PasswordHasher<T> and never stored in plain text.
Model validation: Data annotation attributes combined with the [ApiController] attribute provide automatic request validation.
RESTful responses: The endpoint returns appropriate HTTP status codes such as 201 Created, 400 Bad Request, and 409 Conflict.


Prompt 3 :Build a production-ready .NET 8 user registration endpoint following Clean Architecture and SOLID principles. Use Entity Framework Core with SQL Server, FluentValidation, password hashing with ASP.NET Identity, dependency injection, repository pattern, DTOs, global exception handling, logging, unit-testable services, and XML documentation. Explain the design decisions.

A production-ready implementation is much more than a single controller. It should be structured so that business logic is independent of ASP.NET Core and Entity Framework, making it maintainable, testable, and easy to extend.

Project Structure
src/
│
├── Domain
│   ├── Entities
│   │     User.cs
│   ├── Repositories
│   │     IUserRepository.cs
│   └── Common
│         BaseEntity.cs
│
├── Application
│   ├── DTOs
│   │     RegisterUserRequest.cs
│   ├── Validators
│   │     RegisterUserRequestValidator.cs
│   ├── Interfaces
│   │     IUserService.cs
│   │     IPasswordService.cs
│   ├── Services
│   │     UserService.cs
│   └── Exceptions
│
├── Infrastructure
│   ├── Data
│   │     AppDbContext.cs
│   ├── Repositories
│   │     UserRepository.cs
│   ├── Security
│   │     PasswordService.cs
│   └── DependencyInjection.cs
│
├── WebApi
│   ├── Controllers
│   │     UsersController.cs
│   ├── Middleware
│   │     ExceptionMiddleware.cs
│   ├── Extensions
│   │     ServiceCollectionExtensions.cs
│   ├── Program.cs
│   └── appsettings.json
│
└── Tests
      UserServiceTests.cs
Domain Layer

The domain contains only business entities and contracts.

public class User
{
    public Guid Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }
}

Repository abstraction:

public interface IUserRepository
{
    Task<User?> GetByEmailAsync(string email, CancellationToken ct);

    Task AddAsync(User user, CancellationToken ct);

    Task SaveChangesAsync(CancellationToken ct);
}

Notice that the Domain project knows nothing about EF Core.

Application Layer

DTO:

public sealed record RegisterUserRequest(
    string Name,
    string Email,
    string Password);
FluentValidation
public class RegisterUserRequestValidator
    : AbstractValidator<RegisterUserRequest>
{
    public RegisterUserRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.Email)
            .NotEmpty()
            .EmailAddress();

        RuleFor(x => x.Password)
            .MinimumLength(8)
            .Matches("[A-Z]")
            .Matches("[a-z]")
            .Matches("[0-9]")
            .Matches("[^a-zA-Z0-9]");
    }
}

Validation occurs automatically before reaching the service.

Password Abstraction
public interface IPasswordService
{
    string Hash(string password);

    bool Verify(
        string hash,
        string password);
}
Service Interface
public interface IUserService
{
    Task<Guid> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken cancellationToken);
}
User Service

Business logic belongs here—not in the controller.

public class UserService : IUserService
{
    private readonly IUserRepository _repository;
    private readonly IPasswordService _passwordService;
    private readonly ILogger<UserService> _logger;

    public UserService(
        IUserRepository repository,
        IPasswordService passwordService,
        ILogger<UserService> logger)
    {
        _repository = repository;
        _passwordService = passwordService;
        _logger = logger;
    }

    public async Task<Guid> RegisterAsync(
        RegisterUserRequest request,
        CancellationToken ct)
    {
        var existing =
            await _repository.GetByEmailAsync(request.Email, ct);

        if (existing != null)
            throw new InvalidOperationException(
                "Email already exists.");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email.ToLowerInvariant(),
            PasswordHash =
                _passwordService.Hash(request.Password),
            CreatedAt = DateTime.UtcNow
        };

        await _repository.AddAsync(user, ct);

        await _repository.SaveChangesAsync(ct);

        _logger.LogInformation(
            "User {Email} registered.",
            user.Email);

        return user.Id;
    }
}

Notice:

async everywhere
logging
no EF Core
no ASP.NET references
fully unit-testable
Infrastructure Layer

Repository:

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;

    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public Task<User?> GetByEmailAsync(
        string email,
        CancellationToken ct)
    {
        return _context.Users
            .FirstOrDefaultAsync(
                x => x.Email == email,
                ct);
    }

    public Task AddAsync(
        User user,
        CancellationToken ct)
    {
        return _context.Users.AddAsync(user, ct)
            .AsTask();
    }

    public Task SaveChangesAsync(
        CancellationToken ct)
    {
        return _context.SaveChangesAsync(ct);
    }
}
Password Hashing
public class PasswordService
    : IPasswordService
{
    private readonly PasswordHasher<object> _hasher = new();

    public string Hash(string password)
    {
        return _hasher.HashPassword(
            null!,
            password);
    }

    public bool Verify(
        string hash,
        string password)
    {
        return _hasher.VerifyHashedPassword(
            null!,
            hash,
            password)
            == PasswordVerificationResult.Success;
    }
}

Uses the same secure implementation as ASP.NET Identity.

API Layer

Controller:

/// <summary>
/// User management endpoints.
/// </summary>
[ApiController]
[Route("api/users")]
public class UsersController : ControllerBase
{
    private readonly IUserService _service;

    public UsersController(IUserService service)
    {
        _service = service;
    }

    /// <summary>
    /// Registers a new user.
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Register(
        RegisterUserRequest request,
        CancellationToken cancellationToken)
    {
        var id = await _service.RegisterAsync(
            request,
            cancellationToken);

        return CreatedAtAction(
            nameof(Register),
            new { id },
            new { id });
    }
}

XML documentation improves Swagger documentation automatically.

Global Exception Middleware
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;

    public ExceptionMiddleware(
        RequestDelegate next,
        ILogger<ExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task Invoke(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, ex.Message);

            context.Response.StatusCode = 409;

            await context.Response.WriteAsJsonAsync(
                new
                {
                    error = ex.Message
                });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, ex.Message);

            context.Response.StatusCode = 500;

            await context.Response.WriteAsJsonAsync(
                new
                {
                    error = "Internal Server Error"
                });
        }
    }
}
Dependency Injection
builder.Services.AddDbContext<AppDbContext>(
    options =>
        options.UseSqlServer(connectionString));

builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<IPasswordService, PasswordService>();

builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddValidatorsFromAssemblyContaining<
    RegisterUserRequestValidator>();

builder.Services.AddFluentValidationAutoValidation();

builder.Services.AddLogging();
Unit Testing

Since the service depends only on interfaces:

IUserRepository
IPasswordService
ILogger<UserService>

you can mock them using Moq or NSubstitute without requiring SQL Server or ASP.NET Core. Typical unit tests would verify:

Successful registration persists a new user and returns its ID.
Duplicate email throws an InvalidOperationException.
Passwords are hashed before persistence.
Repository methods are called exactly once.
A log entry is written for successful registration.
Why This Design?

This implementation follows the SOLID principles:

Principle	Application
Single Responsibility	Controllers handle HTTP, services contain business logic, repositories handle persistence, validators perform input validation.
Open/Closed	New registration rules or password strategies can be added without modifying existing consumers.
Liskov Substitution	Any implementation of IUserRepository or IPasswordService can replace another without changing application behavior.
Interface Segregation	Small, focused interfaces (IUserService, IUserRepository, IPasswordService) prevent unnecessary dependencies.
Dependency Inversion	High-level business logic depends on abstractions rather than Entity Framework Core or ASP.NET Core.

Additional production-oriented practices include:

Clean Architecture to isolate business rules from frameworks.
Entity Framework Core with SQL Server for persistence.
FluentValidation for expressive, reusable validation.
ASP.NET Identity's PasswordHasher<T> for secure password hashing.
Dependency Injection via the built-in container.
Repository Pattern to abstract data access.
Global exception handling for consistent error responses.
Structured logging using ILogger<T>.
Asynchronous APIs with CancellationToken support for scalability.
XML documentation to enhance generated OpenAPI/Swagger documentation.
Unit-testable services by avoiding framework-specific dependencies in the application layer.

This separation of concerns results in a codebase that is easier to maintain, test, and evolve as the application grows.

# Claude.md

## Prompt 1: Basic Endpoint

**User prompt:** Create a .NET 8 Web API endpoint for user registration using Entity Framework Core.

### Response overview

A complete user registration endpoint for a .NET 8 Web API using EF Core, including password hashing and basic validation.

### 1. User Entity
```csharp
// Models/User.cs
public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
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
}
```

### 3. DTOs
```csharp
public class RegisterRequest
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
```

### 4. Controller
```csharp
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AppDbContext _db;
    public AuthController(AppDbContext db) => _db = db;

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        if (!ModelState.IsValid) return BadRequest(ModelState);
        // registration logic omitted for brevity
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
app.UseSwagger();
app.UseSwaggerUI();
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

## Prompt 2: Advanced Endpoint

This prompt asks for dependency injection, password hashing, model validation, async methods, proper HTTP status codes, and clean architecture principles.

The response used a layered structure:

- Domain/Entities/User.cs
- Application/DTOs/RegisterUserRequest.cs
- Application/Interfaces/IUserRepository.cs
- Application/Interfaces/IPasswordHasher.cs
- Application/Services/UserService.cs
- Infrastructure/Data/AppDbContext.cs
- Infrastructure/Repositories/UserRepository.cs
- Infrastructure/Security/PasswordHasher.cs
- WebApi/Controllers/UsersController.cs
- Program.cs

Key points:
- Clean Architecture separation of concerns
- Repository abstraction and dependency injection
- Password hashing behind an interface
- Async EF Core usage
- Proper HTTP status codes: 201 Created, 400 Bad Request, 409 Conflict
- The app is unit-testable by mocking interfaces

## Prompt 3: Production-Ready Endpoint

This answer expands the architecture further with:
- FluentValidation
- ASP.NET Identity password hashing
- Global exception handling middleware
- Logging with ILogger<T>
- XML documentation
- Repository pattern and service layer
- Clean Architecture with Domain, Application, Infrastructure, and WebApi layers
- Unit-testable services using interfaces

The design decisions emphasize:
- Single Responsibility per layer
- Dependency inversion through interfaces
- Asynchronous operations throughout
- Secure, framework-backed password hashing
- Clear separation of business logic from EF Core and ASP.NET Core

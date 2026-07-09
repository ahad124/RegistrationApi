# Gemini.md

## Prompt 1: Basic Endpoint

This implementation uses modern .NET 8 practices, including Dependency Injection, asynchronous programming, and secure password hashing.

### Required packages
```bash
dotnet add package Microsoft.EntityFrameworkCore.SqlServer
dotnet add package Microsoft.EntityFrameworkCore.Tools
dotnet add package BCrypt.Net-Next
```

### User Model & DTO
```csharp
public class User
{
    public int Id { get; set; }
    public required string Username { get; set; }
    public required string Email { get; set; }
    public required string PasswordHash { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}

public class RegisterRequest
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [MinLength(6, ErrorMessage = "Password must be at least 6 characters long.")]
    public string Password { get; set; } = string.Empty;
}
```

### Data Context
```csharp
public class DataContext : DbContext
{
    public DataContext(DbContextOptions<DataContext> options) : base(options) { }
    public DbSet<User> Users => Set<User>();
}
```

### Auth Controller
```csharp
[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly DataContext _context;

    public AuthController(DataContext context)
    {
        _context = context;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        // 1. Check if username or email is already taken
        // ...
        return Ok(new { message = "User registered successfully!" });
    }
}
```

### Program.cs
```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();
app.Run();
```

### Database Initialization
```bash
dotnet ef migrations add InitialAuthMigration
dotnet ef database update
```

## Prompt 2: Advanced Clean Architecture

This response structures the code into Domain, Application, Infrastructure, and Presentation layers.

Key pieces:
- Domain entity: `User`
- DTO: `RegisterDto`
- Interface: `IAuthService`
- DataContext with EF Core and unique constraints
- AuthService implementing registration and password hashing
- Controller injecting `IAuthService`
- DI registration in `Program.cs`

It uses clean architecture principles with a focus on separation of concerns.

## Prompt 3: Production-Ready Endpoint

This answer describes a production-ready structure with:
- FluentValidation
- ASP.NET Identity password hashing
- Repository pattern
- DTOs and validators
- Global exception middleware
- Logging and XML documentation
- Unit-testable services
- Clean Architecture with dependency registration in `Program.cs`

### Design choices
- Business logic separated from ASP.NET Core and EF Core
- Interfaces for repository and password hashing
- ASP.NET Identity for secure password hashing
- Global exception handling for consistent error responses
- Logging for operational visibility
- CancellationToken support for async operations
- Unit-testable service layer using dependency inversion

# Chatgpt.md

Prompt 1: Create a .NET 8 Web API endpoint for user registration using Entity Framework Core.

Below is a complete example of a .NET 8 Web API user registration endpoint using ASP.NET Core, Entity Framework Core, and SQL Server.

## 1. User Entity
```csharp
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
```

## 2. Registration DTO
```csharp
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
```

## 3. ApplicationDbContext
```csharp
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
```

## 4. UsersController
```csharp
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
            return BadRequest(new { message = "Email already exists." });
        }

        var user = new User
        {
            FullName = dto.FullName,
            Email = dto.Email
        };

        user.PasswordHash = _passwordHasher.HashPassword(user, dto.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return Created("", new { user.Id, user.FullName, user.Email });
    }
}
```

## 5. Program.cs
```csharp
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
```

## 6. appsettings.json
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=UserRegistrationDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## 7. Create Migration
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

## 8. Example Request
POST /api/users/register

Request Body:
```json
{
  "fullName": "John Doe",
  "email": "john@example.com",
  "password": "Password123"
}
```

## 9. Successful Response
```json
{
  "id": 1,
  "fullName": "John Doe",
  "email": "john@example.com"
}
```

## Best Practices Included
- Entity Framework Core with DbContext
- DTO to avoid exposing entity directly
- Model validation using data annotations
- Duplicate email check
- Password hashing using PasswordHasher<T> (never store plain-text passwords)
- Unique index on the email column
- Proper HTTP status codes (400 Bad Request, 201 Created)

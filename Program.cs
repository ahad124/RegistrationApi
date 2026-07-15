using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using RegistrationApi.Data;
using RegistrationApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Configure Services
builder.Services.AddControllers();

ConfigureDatabase(builder);
ConfigureDependencies(builder);

var app = builder.Build();

// Configure Middleware
app.UseHttpsRedirection();

app.MapControllers();

app.Run();

static void ConfigureDatabase(WebApplicationBuilder builder)
{
    string connectionString = builder.Configuration.GetConnectionString("Default")
        ?? "Data Source=registration.db";

    builder.Services.AddDbContext<AppDbContext>(options =>
        options.UseSqlite(connectionString));
}

static void ConfigureDependencies(WebApplicationBuilder builder)
{
    builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
}
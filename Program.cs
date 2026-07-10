using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using RegistrationApi.Data;
using RegistrationApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

var connectionString = builder.Configuration.GetConnectionString("Default") ?? "Data Source=registration.db";
builder.Services.AddDbContext<AppDbContext>(options => options.UseSqlite(connectionString));
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapControllers();

app.Run();

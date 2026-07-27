using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistrationApi.Controllers;
using RegistrationApi.Data;
using RegistrationApi.DTOs;
using RegistrationApi.Models;
using Xunit;

namespace RegistrationApi.Tests
{
    public class AuthControllerTests
    {
        private AppDbContext CreateDbContext()
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new AppDbContext(options);
        }

        [Fact]
        public async Task Register_ValidRequest_ReturnsCreated()
        {
            // Arrange
            var context = CreateDbContext();
            var hasher = new PasswordHasher<User>();

            var controller = new AuthController(context, hasher);

            var request = new RegisterRequest
            {
                Username = "john",
                Email = "john@test.com",
                Password = "Password123!"
            };

            // Act
            var result = await controller.Register(request);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(AuthController.GetById), createdResult.ActionName);
            Assert.Single(context.Users);
        }

        [Fact]
        public async Task Register_DuplicateUsername_ReturnsConflict()
        {
            // Arrange
            var context = CreateDbContext();

            context.Users.Add(new User
            {
                Username = "john",
                Email = "john@test.com",
                PasswordHash = "hash"
            });

            await context.SaveChangesAsync();

            var controller = new AuthController(
                context,
                new PasswordHasher<User>());

            var request = new RegisterRequest
            {
                Username = "john",
                Email = "another@test.com",
                Password = "Password123!"
            };

            // Act
            var result = await controller.Register(request);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task Register_DuplicateEmail_ReturnsConflict()
        {
            // Arrange
            var context = CreateDbContext();

            context.Users.Add(new User
            {
                Username = "john",
                Email = "john@test.com",
                PasswordHash = "hash"
            });

            await context.SaveChangesAsync();

            var controller = new AuthController(
                context,
                new PasswordHasher<User>());

            var request = new RegisterRequest
            {
                Username = "newuser",
                Email = "john@test.com",
                Password = "Password123!"
            };

            // Act
            var result = await controller.Register(request);

            // Assert
            Assert.IsType<ConflictObjectResult>(result);
        }

        [Fact]
        public async Task GetById_ExistingUser_ReturnsOk()
        {
            // Arrange
            var context = CreateDbContext();

            var user = new User
            {
                Username = "john",
                Email = "john@test.com",
                PasswordHash = "hash"
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();

            var controller = new AuthController(
                context,
                new PasswordHasher<User>());

            // Act
            var result = await controller.GetById(user.Id);

            // Assert
            Assert.IsType<OkObjectResult>(result);
        }

        [Fact]
        public async Task GetById_UserNotFound_ReturnsNotFound()
        {
            // Arrange
            var context = CreateDbContext();

            var controller = new AuthController(
                context,
                new PasswordHasher<User>());

            // Act
            var result = await controller.GetById(Guid.NewGuid());

            // Assert
            Assert.IsType<NotFoundResult>(result);
        }
    }
}

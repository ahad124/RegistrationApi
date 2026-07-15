using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RegistrationApi.Data;
using RegistrationApi.DTOs;
using RegistrationApi.Models;

namespace RegistrationApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _db;
        private readonly IPasswordHasher<User> _hasher;

        private const string DuplicateUserMessage = "Username or email already in use.";

        public AuthController(AppDbContext db, IPasswordHasher<User> hasher)
        {
            _db = db;
            _hasher = hasher;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            bool userExists = await _db.Users.AnyAsync(u =>
                u.Username == request.Username || u.Email == request.Email);

            if (userExists)
            {
                return Conflict(new { message = DuplicateUserMessage });
            }

            User user = CreateUser(request);

            await SaveUserAsync(user);

            UserResponse response = MapToUserResponse(user);

            return CreatedAtAction(nameof(GetById), new { id = user.Id }, response);
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            User? user = await _db.Users.FindAsync(id);

            if (user == null)
            {
                return NotFound();
            }

            UserResponse response = MapToUserResponse(user);

            return Ok(response);
        }

        private User CreateUser(RegisterRequest request)
        {
            var user = new User
            {
                Username = request.Username,
                Email = request.Email
            };

            user.PasswordHash = _hasher.HashPassword(user, request.Password);

            return user;
        }

        private async Task SaveUserAsync(User user)
        {
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        private static UserResponse MapToUserResponse(User user)
        {
            return new UserResponse
            {
                Id = user.Id,
                Username = user.Username,
                Email = user.Email,
                CreatedAt = user.CreatedAt
            };
        }
    }
}
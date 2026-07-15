using System.ComponentModel.DataAnnotations;

namespace RegistrationApi.Models
{
    public class User
    {
        [Key]
        public Guid Id { get; set; } = Guid.NewGuid();

        // User Information
        [Required]
        [MaxLength(100)]
        public string Username { get; set; } = null!;

        [Required]
        [MaxLength(256)]
        public string Email { get; set; } = null!;

        // Security
        [Required]
        public string PasswordHash { get; set; } = null!;

        // Metadata
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
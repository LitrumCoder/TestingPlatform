using System.ComponentModel.DataAnnotations;
using TestingPlatform.Models;
using static TestingPlatform.Enums.Enums;

namespace TestingSystem.Models
{
    public class User
    {
        public int Id { get; set; }

        public string Login { get; set; }


        public string PasswordHash { get; set; }

        public string Email { get; set; }

        public string FirstName { get; set; }

        public string? MiddleName { get; set; }

        public string LastName { get; set; }

        public UserRole Role { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public virtual Student? Student { get; set; }
    }
}

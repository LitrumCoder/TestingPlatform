using TestingSystem.Models;

namespace TestingPlatform.Models
{
    public class Teacher
    {
        public int Id { get; set; }

        public string Phone { get; set; }

        public string VkProfileLink { get; set; }

        public int UserId { get; set; }

        public User User { get; set; }
    }
}

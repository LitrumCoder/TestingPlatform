using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        public string VkProfileLink { get; set; } = string.Empty;

        [Required]
        public int UserId { get; set; }

        public virtual User User { get; set; } = null!;
        public virtual ICollection<StudentGroup> StudentGroups { get; set; } = new List<StudentGroup>();
        public virtual ICollection<TestStudent> TestStudents { get; set; } = new List<TestStudent>();
        public virtual ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
        public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();
    }
}

using System.ComponentModel.DataAnnotations;
using TestingSystem.Models;

namespace TestingPlatform.Models
{
    public class Student
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(30)]
        public string Phone { get; set; }

        [Required]
        public string VkProfileLink { get; set; }

        [Required]
        public int UserId { get; set; }

        public virtual User User { get; set; }
        public virtual ICollection<StudentGroup> StudentGroups { get; set; }
        public virtual ICollection<TestStudent> TestStudents { get; set; }
        public virtual ICollection<Attempt> Attempts { get; set; }
        public virtual ICollection<TestResult> TestResults { get; set; }


    }
}

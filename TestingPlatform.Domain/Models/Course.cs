using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;
        public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
        public virtual ICollection<TestCourse> TestCourses { get; set; } = new List<TestCourse>();

    }
}

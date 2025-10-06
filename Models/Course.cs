using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class Course
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }
        public virtual ICollection<Group> Groups { get; set; }
        public virtual ICollection<TestCourse> TestCourses { get; set; }

    }
}

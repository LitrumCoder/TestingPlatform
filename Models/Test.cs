using System.ComponentModel.DataAnnotations;
using TestingPlatform.Models;
using static TestingPlatform.Enums.Enums;

namespace TestingSystem.Models
{
    public class Test
    {
        public int Id { get; set; }

        public string Title { get; set; }

        public string Description { get; set; }

        public bool IsRepeatable { get; set; } = false;

        public TestType Type { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public DateTimeOffset PublishedAt { get; set; }

        public DateTimeOffset Deadline { get; set; }

        public int? DurationMinutes { get; set; }

        public bool IsPublic { get; set; } = false;

        public int? PassingScore { get; set; }

        public int? MaxAttempts { get; set; }

        public virtual ICollection<Question> Questions { get; set; }
        public virtual ICollection<TestStudent> TestStudents { get; set; }
        public virtual ICollection<TestProject> TestProjects { get; set; }
        public virtual ICollection<TestCourse> TestCourses { get; set; }
        public virtual ICollection<TestGroup> TestGroups { get; set; }
        public virtual ICollection<TestDirection> TestDirections { get; set; }
        public virtual ICollection<Attempt> Attempts { get; set; }
        public virtual ICollection<TestResult> TestResults { get; set; }
    }
}
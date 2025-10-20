using System.ComponentModel.DataAnnotations;
using static TestingPlatform.Enums.Enums;

namespace TestingPlatform.Models
{
    public class Test
    {
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsRepeatable { get; set; } = false;

        public TestType Type { get; set; }

        public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;

        public DateTimeOffset? PublishedAt { get; set; }

        public DateTimeOffset? Deadline { get; set; }

        public int? DurationMinutes { get; set; }

        public bool IsPublic { get; set; } = false;

        public int? PassingScore { get; set; }

        public int? MaxAttempts { get; set; }

        public ICollection<Question> Questions { get; set; } = new List<Question>();
        public ICollection<Attempt> Attempts { get; set; } = new List<Attempt>();
        public ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

        // Явные join-таблицы (адресные назначения)
        public ICollection<TestStudent> TestStudents { get; set; } = new List<TestStudent>();
        public ICollection<TestGroup> TestGroups { get; set; } = new List<TestGroup>();
        public ICollection<TestCourse> TestCourses { get; set; } = new List<TestCourse>();
        public ICollection<TestProject> TestProjects { get; set; } = new List<TestProject>();
        public ICollection<TestDirection> TestDirections { get; set; } = new List<TestDirection>();
    }
}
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

        public DateTimeOffset CreatedAt { get; set; }

        public DateTimeOffset PublishedAt { get; set; }

        public DateTimeOffset Deadline { get; set; }

        public int? DurationMinutes { get; set; }

        public bool IsPublic { get; set; } = false;

        public int? PassingScore { get; set; }

        public int? MaxAttempts { get; set; }

        public  ICollection<Question> Questions { get; set; }
        public ICollection<Attempt> Attempts { get; set; }
        public ICollection<TestResult> TestResults { get; set; }

        // Явные join-таблицы (адресные назначения)
        public ICollection<TestStudent> TestStudents { get; set; }
        public ICollection<TestGroup> TestGroups { get; set; }
        public ICollection<TestCourse> TestCourses { get; set; }
        public ICollection<TestProject> TestProjects { get; set; }
        public ICollection<TestDirection> TestDirections { get; set; }
    }
}
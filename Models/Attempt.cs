using System.ComponentModel.DataAnnotations;
using TestingSystem.Models;

namespace TestingPlatform.Models
{
    public class Attempt
    {
        public int Id { get; set; }

        public DateTimeOffset StartedAt { get; set; } = DateTimeOffset.UtcNow;

        public DateTimeOffset? SubmittedAt { get; set; }

        public int? Score { get; set; }

        public int TestId { get; set; }


        public int StudentId { get; set; }
        public virtual Test Test { get; set; }
        public virtual Student Student { get; set; }
        public virtual ICollection<UserAttemptAnswer> UserAttemptAnswers { get; set; }
        public virtual ICollection<TestResult> TestResults { get; set; }

    }
}

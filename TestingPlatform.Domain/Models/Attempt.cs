using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class Attempt
    {
        public int Id { get; set; }

        public DateTimeOffset StartedAt { get; set; }

        public DateTimeOffset? SubmittedAt { get; set; }

        public int? Score { get; set; }

        public int TestId { get; set; }


        public int StudentId { get; set; }
        public virtual Test Test { get; set; } = null!;
        public virtual Student Student { get; set; } = null!;
        public virtual ICollection<UserAttemptAnswer> UserAttemptAnswers { get; set; } = new List<UserAttemptAnswer>();
        public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

    }
}

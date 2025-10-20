using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class TestResult
    {
        public int Id { get; set; }

        public bool Passed { get; set; }


        public int TestId { get; set; }

        public int AttemptId { get; set; }


        public int StudentId { get; set; }

        public virtual Test Test { get; set; } = null!;
        public virtual Attempt Attempt { get; set; } = null!;
        public virtual Student Student { get; set; } = null!;
    }
}

using TestingSystem.Models;

namespace TestingPlatform.Models
{
    public class TestStudent
    {
        public int TestId { get; set; }
        public int StudentId { get; set; }

        public virtual Test Test { get; set; }
        public virtual Student Student { get; set; }
    }
}

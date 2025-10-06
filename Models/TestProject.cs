using TestingSystem.Models;

namespace TestingPlatform.Models
{
    public class TestProject
    {
        public int TestId { get; set; }
        public int ProjectId { get; set; }

        public virtual Test Test { get; set; }
        public virtual Project Project { get; set; }
    }
}

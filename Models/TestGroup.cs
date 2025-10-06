using TestingSystem.Models;

namespace TestingPlatform.Models
{
    public class TestGroup
    {
        public int TestId { get; set; }
        public int GroupId { get; set; }

        public virtual Test Test { get; set; }
        public virtual Group Group { get; set; }
    }
}

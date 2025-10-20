namespace TestingPlatform.Models
{
    public class TestGroup
    {
        public int TestId { get; set; }
        public int GroupId { get; set; }

        public virtual Test Test { get; set; } = null!;
        public virtual Group Group { get; set; } = null!;
    }
}

namespace TestingPlatform.Models
{
    public class TestDirection
    {
        public int TestId { get; set; }
        public int DirectionId { get; set; }

        public virtual Test Test { get; set; } = null!;
        public virtual Direction Direction { get; set; } = null!;
    }
}

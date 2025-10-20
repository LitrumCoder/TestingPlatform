namespace TestingPlatform.Models
{
    public class TestCourse
    {
        public int TestId { get; set; }
        public int CourseId { get; set; }

        public virtual Test Test { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
    }
}

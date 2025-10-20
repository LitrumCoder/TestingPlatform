namespace TestingPlatform.Models
{
    public class Direction
    {

        public int Id { get; set; }


        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
        public virtual ICollection<TestDirection> TestDirections { get; set; } = new List<TestDirection>();
    }
}

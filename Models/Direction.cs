namespace TestingPlatform.Models
{
    public class Direction
    {

        public int Id { get; set; }


        public string Name { get; set; }

        public virtual ICollection<Group> Groups { get; set; }
        public virtual ICollection<TestDirection> TestDirections { get; set; }
    }
}

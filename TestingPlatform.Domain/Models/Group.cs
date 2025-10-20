
using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class Group
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public int DirectionId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public int ProjectId { get; set; }

        public virtual Direction Direction { get; set; } = null!;
        public virtual Course Course { get; set; } = null!;
        public virtual Project Project { get; set; } = null!;
        public virtual ICollection<StudentGroup> StudentGroups { get; set; } = new List<StudentGroup>();
        public virtual ICollection<TestGroup> Tests { get; set; } = new List<TestGroup>();
    }
}

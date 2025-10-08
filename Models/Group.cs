
using System.ComponentModel.DataAnnotations;
using TestingSystem.Models;

namespace TestingPlatform.Models
{
        public class Group
        {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        [Required]
        public int DirectionId { get; set; }

        [Required]
        public int CourseId { get; set; }

        [Required]
        public int ProjectId { get; set; }

        public virtual Direction Direction { get; set; }
        public virtual Course Course { get; set; }
        public virtual Project Project { get; set; }
        public virtual ICollection<StudentGroup> StudentGroups { get; set; }
        public virtual ICollection<TestGroup>  Tests { get; set; }
    } 
}

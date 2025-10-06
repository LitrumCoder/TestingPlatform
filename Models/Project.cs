using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; }

        public virtual ICollection<Group> Groups { get; set; }
        public virtual ICollection<TestProject> TestProjects { get; set; }
    }
}

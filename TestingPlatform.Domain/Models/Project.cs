using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class Project
    {
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        public virtual ICollection<Group> Groups { get; set; } = new List<Group>();
        public virtual ICollection<TestProject> TestProjects { get; set; } = new List<TestProject>();
    }
}

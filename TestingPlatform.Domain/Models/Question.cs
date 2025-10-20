using System.ComponentModel.DataAnnotations;
using static TestingPlatform.Enums.Enums;

namespace TestingPlatform.Models
{
    public class Question
    {
        public int Id { get; set; }

        [Required]
        public string Text { get; set; } = string.Empty;

        [Required]
        public int Number { get; set; }

        [MaxLength(2000)]
        public string? Description { get; set; }

        public AnswerType AnswerType { get; set; }

        public bool IsScoring { get; set; } = true;

        public int? MaxScore { get; set; }

        [Required]
        public int TestId { get; set; }

        public virtual Test Test { get; set; } = null!;
        public virtual ICollection<UserAttemptAnswer> UserAttemptAnswers { get; set; } = new List<UserAttemptAnswer>();
        public virtual ICollection<Answer> Answers { get; set; } = new List<Answer>();
    }
}

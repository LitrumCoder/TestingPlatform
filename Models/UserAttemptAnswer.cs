using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class UserAttemptAnswer
    {
        public int Id { get; set; }

        public bool IsCorrect { get; set; }

        public int ScoreAwarded { get; set; }

        public int AttemptId { get; set; }


        public int QuestionId { get; set; }

        public virtual Attempt Attempt { get; set; }
        public virtual Question Question { get; set; }
        public virtual ICollection<UserSelectedOption> UserSelectedOptions { get; set; }
        public virtual UserTextAnswer UserTextAnswer { get; set; }

    }
}

using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class UserSelectedOption
    {
        public int Id { get; set; }


        public int UserAttemptAnswerId { get; set; }

        public int AnswerId { get; set; }

        public virtual UserAttemptAnswer UserAttemptAnswer { get; set; }
        public virtual Answer Answer { get; set; }
    }
}

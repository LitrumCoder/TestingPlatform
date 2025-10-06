using System.ComponentModel.DataAnnotations;

namespace TestingPlatform.Models
{
    public class UserTextAnswer
    {
        public int Id { get; set; }


        public string TextAnswer { get; set; }

        public int UserAttemptAnswerId { get; set; }

        public virtual UserAttemptAnswer UserAttemptAnswer { get; set; }
    }
}

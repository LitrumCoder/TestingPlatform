using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TestingPlatform.Application.Dtos
{
    internal class StudentDto
    {
        public string Phone { get; set; }

        public string VkProfileLink { get; set; }

        public int UserID { get; set; }

        public UserDto User { get; set; }

        public int? EducationScore { get; set; }

        public int? AdditionalActitvityScore { get; set; }

        public int? OtherScore { get; set; }
    }
}

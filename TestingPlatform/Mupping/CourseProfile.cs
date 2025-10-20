using AutoMapper;

namespace TestingPlatform.Mupping
{
    public class CourseProfile : Profile
    {
        public CourseProfile()
        {
            CreateMap<Application.Dtos.CourseDto, Responses.Course.CourseResponse>();
        }
    }
}

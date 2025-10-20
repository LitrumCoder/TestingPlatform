using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Responses.Project;
namespace TestingPlatform.Mupping
{
    public class ProjectProfile : Profile
    {
        public ProjectProfile()
        {
            CreateMap<ProjectDto, ProjectResponse>();
        }
    }
}

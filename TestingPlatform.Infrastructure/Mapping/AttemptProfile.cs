using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastructure.Mapping
{
    public class AttemptProfile : Profile
    {
        public AttemptProfile()
        {
            CreateMap<Attempt, AttemptDto>().ReverseMap();
        }
    }
}
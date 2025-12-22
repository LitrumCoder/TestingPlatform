using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Domain.Models;

namespace TestingPlatform.Infrastructure.Mapping
{
    public class UserAttemptAnswerProfile : Profile
    {
        public UserAttemptAnswerProfile()
        {
            CreateMap<UserAttemptAnswer, UserAttemptAnswerDto>().ReverseMap();
        }
    }
}
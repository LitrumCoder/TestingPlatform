using AutoMapper;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Responses.Direction;

namespace TestingPlatform.Mupping
{
    public class DirectionProfile : Profile
    {
        public DirectionProfile()
        {
            CreateMap<DirectionDto, DirectionResponses>();

        }
    }

}

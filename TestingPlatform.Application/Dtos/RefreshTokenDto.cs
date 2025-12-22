using TestingPlatform.Application.Dtos;

namespace TestingPlatform.Application.Dtos;

//TODO: практика
public class RefreshTokenDto
{
    public UserDto User { get; set; }
    public DateTime Expires { get; set; }
}
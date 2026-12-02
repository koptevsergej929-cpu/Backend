using AutoMapper;
using TestingPlatform.API.Requests.Auth;
using TestingPlatform.API.Responses.Auth;
using TestingPlatform.Application.Dtos;

namespace TestingPlatform.API.Mappings
{
    public class AuthProfile : Profile
    {
        public AuthProfile()
        {
            CreateMap<AuthRequest, UserLoginDto>();
            CreateMap<UserDto, AuthResponse>();
        }
    }
}

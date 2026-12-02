using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests.Auth;
using TestingPlatform.API.Responses.Auth;
using TestingPlatform.API.Services;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController(IAuthRepository authRepository, ITokenService tokenService, IMapper mapper) : ControllerBase
    {
        [HttpPost]
        public async Task<IActionResult> Authorize([FromBody] AuthRequest auth)
        {
            var userLoginDto = mapper.Map<UserLoginDto>(auth);
            var user = await authRepository.AuthorizeUser(userLoginDto);
            var response = mapper.Map<AuthResponse>(user);

            var accessToken = tokenService.CreateAccessToken(response);

            return Ok(new { Token = accessToken });
        }
    }
}

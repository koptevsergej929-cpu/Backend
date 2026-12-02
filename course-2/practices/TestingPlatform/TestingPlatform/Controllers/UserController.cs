using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests.User;
using TestingPlatform.API.Responses.User;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController(IUserRepository userRepository, IMapper mapper ) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var users = await userRepository.GetAllAsync();
            return Ok(mapper.Map<IEnumerable<UserResponse>>(users));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await userRepository.GetByIdAsync(id);
            return Ok(mapper.Map<UserResponse>(user));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
        {
            var dto = mapper.Map<UserDto>(request);
            var id = await userRepository.CreateAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserRequest request)
        {
            if (id != request.Id) return BadRequest("Id не совпадают");

            var dto = mapper.Map<UserDto>(request);
            await userRepository.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await userRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}

using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests.Answer;
using TestingPlatform.API.Responses.Answer;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnswerController(IAnswerRepository answerRepository, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var answers = await answerRepository.GetAllAsync();
            return Ok(mapper.Map<IEnumerable<AnswerResponse>>(answers));
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var answer = await answerRepository.GetByIdAsync(id);
            return Ok(mapper.Map<AnswerResponse>(answer));
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAnswerRequest request)
        {
            var dto = mapper.Map<AnswerDto>(request);
            var id = await answerRepository.CreateAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAnswerRequest request)
        {
            if (id != request.Id) return BadRequest("Id не совпадают");

            var dto = mapper.Map<AnswerDto>(request);
            await answerRepository.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await answerRepository.DeleteAsync(id);
            return NoContent();
        }
    }
}

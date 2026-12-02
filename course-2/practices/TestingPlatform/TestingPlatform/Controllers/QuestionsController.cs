using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;

namespace TestingPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuestionsController(IQuestionRepository questionRepository, IMapper mapper) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var questions = await questionRepository.GetAllAsync();
        return Ok(questions);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var question = await questionRepository.GetByIdAsync(id);
        return Ok(question);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] QuestionDto dto)
    {
        var id = await questionRepository.CreateAsync(dto);
        return StatusCode(StatusCodes.Status201Created, new { Id = id });
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] QuestionDto dto)
    {
        if (id != dto.Id) return BadRequest();
        await questionRepository.UpdateAsync(dto);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await questionRepository.DeleteAsync(id);
        return NoContent();
    }
}
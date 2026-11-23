using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TestingPlatform.API.Requests.Test;
using TestingPlatform.Application.Dtos;
using TestingPlatform.Application.Interfaces;
using TestingPlatform.Infrastructure.Repositories;

namespace TestingPlatform.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestsController(ITestRepository testRepository, IMapper mapper) : ControllerBase
    {
        [HttpGet]
        [HttpGet]
        public IActionResult GetAllTests() => Ok("Список тестов");

        [HttpGet("{id}")]
        public IActionResult GetTestById(int id)
        {
            if (id == 1)
                return Ok("Тест 1");
            return NotFound();
        }

        [HttpPost]
        public IActionResult CreateTest() => Created("/api/tests/1", "Создан тест с ID=1");

        [HttpPut("{id}")]
        public IActionResult UpdateTest(int id) => NoContent();

        [HttpDelete("{id}")]
        public IActionResult DeleteTest(int id) => NoContent();

        [HttpGet("stats/count-by-type")]
        public async Task<IActionResult> GetTestCountByType()
        {
            var result = await testRepository.GetTestCountByTypeAsync();
            return Ok(result);
        }

        /// <summary>
        /// Получить статистику по курсам (Average)
        /// </summary>
        [HttpGet("stats/course")]
        public async Task<IActionResult> GetCourseStats()
        {
            var result = await testRepository.GetCourseStatsAsync();
            return Ok(result);
        }

        /// <summary>
        /// Получить средние показатели по направлениям с сортировкой (OrderByDescending)
        /// </summary>
        [HttpGet("stats/direction")]
        public async Task<IActionResult> GetDirectionAverages()
        {
            var result = await testRepository.GetDirectionAveragesAsync();
            return Ok(result);
        }

        /// <summary>
        /// Получить таймлайн публикаций по месяцам (GroupBy + составной ключ)
        /// </summary>
        [HttpGet("stats/timeline")]
        public async Task<IActionResult> GetTestTimeline()
        {
            var result = await testRepository.GetTestTimelineByPublicAsync();
            return Ok(result);
        }

        /// <summary>
        /// Получить ТОП групп по количеству тестов (SelectMany)
        /// </summary>
        /// <param name="top">Количество групп (по умолчанию 10)</param>
        [HttpGet("stats/top-groups")]
        public async Task<IActionResult> GetTopGroups([FromQuery] int top = 10)
        {
            var result = await testRepository.GetTopGroupsByTestCountAsync(top);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTestRequest request)
        {
            var dto = mapper.Map<TestDto>(request);
            var id = await testRepository.CreateAsync(dto);
            return StatusCode(StatusCodes.Status201Created, new { Id = id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTestRequest request)
        {
            if (id != request.Id) return BadRequest("Id не совпадают");

            var dto = mapper.Map<TestDto>(request);
            await testRepository.UpdateAsync(dto);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await testRepository.DeleteAsync(id);
            return NoContent();
        }
    }

}

